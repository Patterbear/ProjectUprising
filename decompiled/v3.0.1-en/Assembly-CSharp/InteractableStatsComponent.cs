using System;
using EB.Replication;
using UnityEngine;

// Token: 0x020008FB RID: 2299
public class InteractableStatsComponent : BaseStatsComponent, IInteractable, IEffectReceiverComponent
{
	// Token: 0x17000B45 RID: 2885
	// (get) Token: 0x060044FD RID: 17661 RVA: 0x00167044 File Offset: 0x00165244
	public override HealthResource HealthResource
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000B46 RID: 2886
	// (get) Token: 0x060044FE RID: 17662 RVA: 0x00167048 File Offset: 0x00165248
	public override bool IsAlive
	{
		get
		{
			if (this._interactable == null)
			{
				Debug.LogError("Object should not have an interactable stat component without an interactable component.");
				return false;
			}
			return this._interactable.IsAlive();
		}
	}

	// Token: 0x17000B47 RID: 2887
	// (get) Token: 0x060044FF RID: 17663 RVA: 0x00167080 File Offset: 0x00165280
	// (set) Token: 0x06004500 RID: 17664 RVA: 0x00167084 File Offset: 0x00165284
	public override eTeamId Team
	{
		get
		{
			return eTeamId.Interactable;
		}
		set
		{
		}
	}

	// Token: 0x17000B48 RID: 2888
	// (get) Token: 0x06004501 RID: 17665 RVA: 0x00167088 File Offset: 0x00165288
	public override bool IsCountedAsTarget
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000B49 RID: 2889
	// (get) Token: 0x06004502 RID: 17666 RVA: 0x0016708C File Offset: 0x0016528C
	public override bool CanReceivePrefabEffects
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000B4A RID: 2890
	// (get) Token: 0x06004503 RID: 17667 RVA: 0x00167090 File Offset: 0x00165290
	public override ReplicationView ReplicationView
	{
		get
		{
			return this._viewRPC;
		}
	}

	// Token: 0x17000B4B RID: 2891
	// (get) Token: 0x06004504 RID: 17668 RVA: 0x00167098 File Offset: 0x00165298
	public float InteractionRangeSq
	{
		get
		{
			return this.Interactable.interactionRange * this.Interactable.interactionRange;
		}
	}

	// Token: 0x17000B4C RID: 2892
	// (get) Token: 0x06004505 RID: 17669 RVA: 0x001670B4 File Offset: 0x001652B4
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

	// Token: 0x17000B4D RID: 2893
	// (get) Token: 0x06004506 RID: 17670 RVA: 0x001670DC File Offset: 0x001652DC
	// (set) Token: 0x06004507 RID: 17671 RVA: 0x001670E4 File Offset: 0x001652E4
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

	// Token: 0x06004508 RID: 17672 RVA: 0x001670F0 File Offset: 0x001652F0
	private void Start()
	{
		this._interactable = base.GetComponent<InteractableComponent>();
		base.LocalOnly = this._interactable.localOnly;
		if (!base.LocalOnly)
		{
			this._viewRPC = base.FindReplicationViewForComponent<InteractableStatsComponent>();
			if (this._viewRPC == null && GameStateManager.HasSparxGame && GameStateManager.Instance.State == eGameState.Dungeon)
			{
				this._viewRPC = base.gameObject.AddComponent<ReplicationView>();
				this._viewRPC.observed = this;
			}
		}
	}

	// Token: 0x06004509 RID: 17673 RVA: 0x0016717C File Offset: 0x0016537C
	public override void DealDamage(float damage, GameObject damageSource, Vector3? direction, EffectContext context, eDamageType damageType = eDamageType.None, eEffectChainType sourceChainType = eEffectChainType.Other)
	{
	}

	// Token: 0x0600450A RID: 17674 RVA: 0x00167180 File Offset: 0x00165380
	public override void Heal(float amount, GameObject source)
	{
	}

	// Token: 0x0600450B RID: 17675 RVA: 0x00167184 File Offset: 0x00165384
	public override void ForceKill()
	{
	}

	// Token: 0x0600450C RID: 17676 RVA: 0x00167188 File Offset: 0x00165388
	public override EffectReceiver GetEffectReceiver()
	{
		return null;
	}

	// Token: 0x0600450D RID: 17677 RVA: 0x0016718C File Offset: 0x0016538C
	public float GetTriggerRangeSqr()
	{
		return this.InteractionRangeSq;
	}

	// Token: 0x0600450E RID: 17678 RVA: 0x00167194 File Offset: 0x00165394
	public bool IsInRange(Transform character)
	{
		return GameUtils.GetDistSqXZ(this.Interactable.GetClosestInteractionPoint(character.position), character.position) < this.InteractionRangeSq;
	}

	// Token: 0x0600450F RID: 17679 RVA: 0x001671C8 File Offset: 0x001653C8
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

	// Token: 0x06004510 RID: 17680 RVA: 0x00167254 File Offset: 0x00165454
	[FusionRPC]
	private void InteractRPC(ViewId playerViewId)
	{
		GameObject objectFromViewId = Manager.GetObjectFromViewId(playerViewId);
		this.InteractFromRPC(objectFromViewId);
	}

	// Token: 0x06004511 RID: 17681 RVA: 0x00167270 File Offset: 0x00165470
	private void InteractFromRPC(GameObject player)
	{
		if (null != this.Interactable)
		{
			this.Interactable.Interact(player);
		}
	}

	// Token: 0x04004A92 RID: 19090
	private ReplicationView _viewRPC;

	// Token: 0x04004A93 RID: 19091
	private InteractableComponent _interactable;

	// Token: 0x04004A94 RID: 19092
	private bool _shouldOutline = true;

	// Token: 0x04004A95 RID: 19093
	private float _lastInteractTimestamp;
}
