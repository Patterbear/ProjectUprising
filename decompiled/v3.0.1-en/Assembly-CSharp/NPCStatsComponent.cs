using System;
using EB.Replication;
using UnityEngine;

// Token: 0x02000324 RID: 804
public class NPCStatsComponent : StatsComponent, IInteractable
{
	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x06001B48 RID: 6984 RVA: 0x000B8014 File Offset: 0x000B6214
	public override bool IsCountedAsTarget
	{
		get
		{
			return this.Team == eTeamId.Enemy || this.Team == eTeamId.Player;
		}
	}

	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x06001B49 RID: 6985 RVA: 0x000B8030 File Offset: 0x000B6230
	public float InteractionRangeSq
	{
		get
		{
			return this.Interactable.interactionRange * this.Interactable.interactionRange;
		}
	}

	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x06001B4A RID: 6986 RVA: 0x000B804C File Offset: 0x000B624C
	public InteractableComponent Interactable
	{
		get
		{
			if (this._interactable == null)
			{
				this._interactable = base.GetComponent<InteractableComponent>();
			}
			return this._interactable;
		}
	}

	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x06001B4B RID: 6987 RVA: 0x000B8074 File Offset: 0x000B6274
	// (set) Token: 0x06001B4C RID: 6988 RVA: 0x000B807C File Offset: 0x000B627C
	public bool ShouldOutline
	{
		get
		{
			return this._shouldOutline;
		}
		set
		{
			this._shouldOutline = value;
		}
	}

	// Token: 0x06001B4D RID: 6989 RVA: 0x000B8088 File Offset: 0x000B6288
	protected override void Awake()
	{
		base.Awake();
	}

	// Token: 0x06001B4E RID: 6990 RVA: 0x000B8090 File Offset: 0x000B6290
	public void OnSpawn()
	{
		this._interactable = base.GetComponent<InteractableComponent>();
		base.LocalOnly = this._interactable.localOnly;
		if (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			this._viewRPC = null;
		}
		else if (!base.LocalOnly && this._viewRPC == null && GameStateManager.HasSparxGame)
		{
			this._viewRPC = base.gameObject.AddComponent<ReplicationView>();
			this._viewRPC.observed = this;
		}
	}

	// Token: 0x06001B4F RID: 6991 RVA: 0x000B811C File Offset: 0x000B631C
	public float GetTriggerRangeSqr()
	{
		return this.InteractionRangeSq;
	}

	// Token: 0x06001B50 RID: 6992 RVA: 0x000B8124 File Offset: 0x000B6324
	public bool IsInRange(Transform character)
	{
		return GameUtils.GetDistSqXZ(this.Interactable.GetClosestInteractionPoint(character.position), character.position) < this.InteractionRangeSq;
	}

	// Token: 0x06001B51 RID: 6993 RVA: 0x000B8158 File Offset: 0x000B6358
	public void ChangeTeamToInteractable()
	{
		this.Team = eTeamId.Interactable;
		base.gameObject.layer = GameEngine.Instance.interactableLayer;
		if (this.Interactable == null)
		{
			this._interactable = base.gameObject.AddComponent<InteractableComponent>();
		}
	}

	// Token: 0x06001B52 RID: 6994 RVA: 0x000B81A4 File Offset: 0x000B63A4
	public void ChangeTeamToEnemy()
	{
		this.Team = eTeamId.Enemy;
		base.gameObject.layer = GameEngine.Instance.enemyLayer;
		if (this.Interactable != null)
		{
			UnityEngine.Object.Destroy(this.Interactable);
		}
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x000B81EC File Offset: 0x000B63EC
	public void Interact(GameObject player)
	{
		if (Time.time - this._lastInteractTimestamp < 0.5f)
		{
			return;
		}
		this._lastInteractTimestamp = Time.time;
		this.InteractFromRPC(player);
		if (!base.LocalOnly && this._viewRPC != null)
		{
			ReplicationView component = player.GetComponent<ReplicationView>();
			if (component != null)
			{
				this._viewRPC.RPC("InteractRPC", RPCMode.Others, new object[]
				{
					component.viewId
				});
			}
		}
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x000B8278 File Offset: 0x000B6478
	[FusionRPC]
	private void InteractRPC(ViewId playerViewId)
	{
		GameObject objectFromViewId = Manager.GetObjectFromViewId(playerViewId);
		this.InteractFromRPC(objectFromViewId);
	}

	// Token: 0x06001B55 RID: 6997 RVA: 0x000B8294 File Offset: 0x000B6494
	private void InteractFromRPC(GameObject player)
	{
		this.Interactable.Interact(player);
	}

	// Token: 0x04001581 RID: 5505
	private InteractableComponent _interactable;

	// Token: 0x04001582 RID: 5506
	private bool _shouldOutline = true;

	// Token: 0x04001583 RID: 5507
	private float _lastInteractTimestamp;
}
