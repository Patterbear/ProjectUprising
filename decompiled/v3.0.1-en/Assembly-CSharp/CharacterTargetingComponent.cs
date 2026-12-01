using System;
using EB.Replication;
using UnityEngine;

// Token: 0x020002A9 RID: 681
public class CharacterTargetingComponent : BaseComponent
{
	// Token: 0x1400001E RID: 30
	// (add) Token: 0x0600165E RID: 5726 RVA: 0x000A1344 File Offset: 0x0009F544
	// (remove) Token: 0x0600165F RID: 5727 RVA: 0x000A1360 File Offset: 0x0009F560
	public event CharacterTargetingComponent.MovementTargetChangeRequestEventHandler OnMovementTargetChangeRequest;

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x06001660 RID: 5728 RVA: 0x000A137C File Offset: 0x0009F57C
	// (remove) Token: 0x06001661 RID: 5729 RVA: 0x000A1398 File Offset: 0x0009F598
	public event CharacterTargetingComponent.MovementTargetChangedEventHandler OnMovementTargetChanged;

	// Token: 0x14000020 RID: 32
	// (add) Token: 0x06001662 RID: 5730 RVA: 0x000A13B4 File Offset: 0x0009F5B4
	// (remove) Token: 0x06001663 RID: 5731 RVA: 0x000A13D0 File Offset: 0x0009F5D0
	public event CharacterTargetingComponent.AttackTargetChangedEventHandler OnAttackTargetChanged;

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x06001664 RID: 5732 RVA: 0x000A13EC File Offset: 0x0009F5EC
	// (remove) Token: 0x06001665 RID: 5733 RVA: 0x000A1408 File Offset: 0x0009F608
	public event CharacterTargetingComponent.AttackTargetDeathEventHandler OnAttackTargetDeath;

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06001666 RID: 5734 RVA: 0x000A1424 File Offset: 0x0009F624
	// (set) Token: 0x06001667 RID: 5735 RVA: 0x000A142C File Offset: 0x0009F62C
	public bool AttackEnabled
	{
		get
		{
			return this._isAttackEnabled;
		}
		set
		{
			this._isAttackEnabled = value;
			this.SetAttackTargetFromRPC(null, true);
		}
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x06001668 RID: 5736 RVA: 0x000A1440 File Offset: 0x0009F640
	public GameObject AttackTarget
	{
		get
		{
			return this._attackTarget;
		}
	}

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x06001669 RID: 5737 RVA: 0x000A1448 File Offset: 0x0009F648
	public Vector3? MovementTarget
	{
		get
		{
			return this._movementTarget;
		}
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x0600166A RID: 5738 RVA: 0x000A1450 File Offset: 0x0009F650
	public Vector3? SelectedLocation
	{
		get
		{
			if (this._attackTarget != null)
			{
				return new Vector3?(this._attackTarget.transform.position);
			}
			return this._movementTarget;
		}
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x000A1480 File Offset: 0x0009F680
	public void Awake()
	{
		this._characterComponent = base.GetComponent<CharacterComponent>();
		this._network = base.GetComponent<NetworkOwnershipComponent>();
		this._viewRPC = base.FindReplicationViewForComponent<CharacterTargetingComponent>();
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x000A14B4 File Offset: 0x0009F6B4
	public void SetMovementEnabled(bool enabled)
	{
		this._isMovementEnabled = enabled;
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x000A14C0 File Offset: 0x0009F6C0
	public void SetAttackTarget(GameObject target, bool shouldIssueCommand = true)
	{
		if (GameStateManager.Instance.State != eGameState.Overworld && !NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		if (target != null)
		{
			BaseStatsComponent component = target.GetComponent<BaseStatsComponent>();
			if (!component.IsAlive)
			{
				return;
			}
			if (!this._isAttackEnabled && component.Team.IsEnemy(base.GetComponent<BaseStatsComponent>().Team))
			{
				return;
			}
			if (this.OnMovementTargetChangeRequest != null)
			{
				this.OnMovementTargetChangeRequest(null);
			}
			if (component.LocalOnly)
			{
				this.SetAttackTargetFromRPC(target, shouldIssueCommand);
			}
			else
			{
				this.SetAttackTargetFromRPC(target, shouldIssueCommand);
				if (this._viewRPC != null)
				{
					ReplicationView component2 = target.GetComponent<ReplicationView>();
					if (component2 != null)
					{
						ViewId viewId = component2.viewId;
						this._viewRPC.RPC("SetAttackTargetRPC", RPCMode.Others, new object[]
						{
							viewId,
							shouldIssueCommand
						});
					}
				}
			}
		}
		else
		{
			this.ClearAttackTargetRPC();
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("ClearAttackTargetRPC", RPCMode.Others, new object[0]);
			}
		}
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x000A1600 File Offset: 0x0009F800
	public void SetMovementTarget(Vector3? target, bool shouldIssueCommand = true, bool forceIssueCommand = false)
	{
		if (GameStateManager.Instance.State != eGameState.Overworld && !NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		if (!this._isMovementEnabled)
		{
			return;
		}
		if (target != null)
		{
			bool flag = this._movementTarget == null;
			if (this._movementTarget != null)
			{
				flag = ((target.Value - this._movementTarget.Value).sqrMagnitude > 2.25f);
			}
			if (flag || forceIssueCommand)
			{
				this.SetMoveTargetRPC(target.Value, shouldIssueCommand);
				if (this._viewRPC != null)
				{
					this._viewRPC.RPC("SetMoveTargetRPC", RPCMode.Others, new object[]
					{
						target.Value,
						shouldIssueCommand
					});
				}
			}
		}
		else
		{
			this.ClearMoveTargetRPC();
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("ClearMoveTargetRPC", RPCMode.Others, new object[0]);
			}
		}
		if (this.OnMovementTargetChangeRequest != null)
		{
			this.OnMovementTargetChangeRequest(target);
		}
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x000A1738 File Offset: 0x0009F938
	public void ClearMovementTarget()
	{
		this._movementTarget = null;
		if (this.OnMovementTargetChanged != null)
		{
			this.OnMovementTargetChanged(null);
		}
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x000A1774 File Offset: 0x0009F974
	public void OnTargetDeath(GameObject gameObject, GameObject killer, bool isForcedKill)
	{
		if (this.OnAttackTargetDeath != null)
		{
			this.OnAttackTargetDeath(killer, isForcedKill);
		}
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x000A1790 File Offset: 0x0009F990
	private void SetAttackTargetFromRPC(GameObject target, bool shouldIssueCommand)
	{
		this._movementTarget = null;
		if (this._attackTarget != null)
		{
			BaseStatsComponent component = this._attackTarget.GetComponent<BaseStatsComponent>();
			if (component != null)
			{
				component.onDeath -= this.OnTargetDeath;
			}
			CombatController component2 = this._attackTarget.GetComponent<CombatController>();
			if (component2 != null)
			{
				component2.OnStopAttack(base.gameObject);
			}
		}
		this._attackTarget = target;
		if (this._attackTarget != null)
		{
			BaseStatsComponent component3 = this._attackTarget.GetComponent<BaseStatsComponent>();
			if (component3 != null)
			{
				component3.onDeath += this.OnTargetDeath;
			}
			CombatController component4 = this._attackTarget.GetComponent<CombatController>();
			if (component4 != null)
			{
				component4.OnStartAttack(base.gameObject);
			}
			if (shouldIssueCommand && this._characterComponent != null)
			{
				this._characterComponent.IssueAttackCommand(target);
			}
		}
		if (this.OnAttackTargetChanged != null)
		{
			this.OnAttackTargetChanged(this._attackTarget);
		}
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x000A18B4 File Offset: 0x0009FAB4
	[FusionRPC]
	private void SetAttackTargetRPC(ViewId viewId, bool shouldIssueCommand)
	{
		GameObject objectFromViewId = Manager.GetObjectFromViewId(viewId);
		this.SetAttackTargetFromRPC(objectFromViewId, shouldIssueCommand);
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x000A18D0 File Offset: 0x0009FAD0
	[FusionRPC]
	private void ClearAttackTargetRPC()
	{
		this.SetAttackTargetFromRPC(null, false);
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x000A18DC File Offset: 0x0009FADC
	[FusionRPC]
	private void SetMoveTargetRPC(Vector3 target, bool shouldIssueCommand)
	{
		this._movementTarget = new Vector3?(target);
		if (shouldIssueCommand)
		{
			Vector3? movementTarget = this._movementTarget;
			if (movementTarget != null)
			{
				this._characterComponent.IssueMoveCommand(this._movementTarget.Value);
			}
		}
		if (this.OnMovementTargetChanged != null)
		{
			this.OnMovementTargetChanged(this._movementTarget);
		}
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x000A1940 File Offset: 0x0009FB40
	[FusionRPC]
	private void ClearMoveTargetRPC()
	{
		this._movementTarget = null;
		if (this._characterComponent.State == eCharacterState.Move || this._characterComponent.State == eCharacterState.ChaseTarget || this._characterComponent.State == eCharacterState.ChaseTargetSlot || this._characterComponent.State == eCharacterState.Dodge)
		{
			this._characterComponent.Stop();
		}
		if (this.OnMovementTargetChanged != null)
		{
			this.OnMovementTargetChanged(this._movementTarget);
		}
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x000A19CC File Offset: 0x0009FBCC
	public void ClearViewRPC()
	{
		this._viewRPC = null;
	}

	// Token: 0x0400126A RID: 4714
	private const float MinDistForNewMovementTargetSq = 2.25f;

	// Token: 0x0400126B RID: 4715
	private GameObject _attackTarget;

	// Token: 0x0400126C RID: 4716
	private Vector3? _movementTarget;

	// Token: 0x0400126D RID: 4717
	private CharacterComponent _characterComponent;

	// Token: 0x0400126E RID: 4718
	private NetworkOwnershipComponent _network;

	// Token: 0x0400126F RID: 4719
	private ReplicationView _viewRPC;

	// Token: 0x04001270 RID: 4720
	private bool _isMovementEnabled = true;

	// Token: 0x04001271 RID: 4721
	private bool _isAttackEnabled = true;

	// Token: 0x02000B55 RID: 2901
	// (Invoke) Token: 0x06005890 RID: 22672
	public delegate void MovementTargetChangeRequestEventHandler(Vector3? requestedTarget);

	// Token: 0x02000B56 RID: 2902
	// (Invoke) Token: 0x06005894 RID: 22676
	public delegate void MovementTargetChangedEventHandler(Vector3? newMovementTarget);

	// Token: 0x02000B57 RID: 2903
	// (Invoke) Token: 0x06005898 RID: 22680
	public delegate void AttackTargetChangedEventHandler(GameObject newAttackTarget);

	// Token: 0x02000B58 RID: 2904
	// (Invoke) Token: 0x0600589C RID: 22684
	public delegate void AttackTargetDeathEventHandler(GameObject killer, bool isForcedKill);
}
