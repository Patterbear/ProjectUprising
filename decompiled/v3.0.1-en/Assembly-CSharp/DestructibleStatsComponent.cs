using System;
using UnityEngine;

// Token: 0x020002C8 RID: 712
public class DestructibleStatsComponent : BaseStatsComponent, IEffectReceiverComponent
{
	// Token: 0x17000352 RID: 850
	// (get) Token: 0x060017DE RID: 6110 RVA: 0x000A73A4 File Offset: 0x000A55A4
	public override HealthResource HealthResource
	{
		get
		{
			return this._healthResource;
		}
	}

	// Token: 0x17000353 RID: 851
	// (get) Token: 0x060017DF RID: 6111 RVA: 0x000A73AC File Offset: 0x000A55AC
	public override bool IsAlive
	{
		get
		{
			return this._healthResource.Value > 0f;
		}
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x060017E0 RID: 6112 RVA: 0x000A73C0 File Offset: 0x000A55C0
	// (set) Token: 0x060017E1 RID: 6113 RVA: 0x000A73C4 File Offset: 0x000A55C4
	public override eTeamId Team
	{
		get
		{
			return eTeamId.Destructible;
		}
		set
		{
		}
	}

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x060017E2 RID: 6114 RVA: 0x000A73C8 File Offset: 0x000A55C8
	public override bool IsCountedAsTarget
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x060017E3 RID: 6115 RVA: 0x000A73CC File Offset: 0x000A55CC
	public override bool CanReceivePrefabEffects
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000357 RID: 855
	// (get) Token: 0x060017E4 RID: 6116 RVA: 0x000A73D0 File Offset: 0x000A55D0
	public override ReplicationView ReplicationView
	{
		get
		{
			return this._viewRPC;
		}
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x000A73D8 File Offset: 0x000A55D8
	private void Awake()
	{
		this._viewRPC = base.FindReplicationViewForComponent<DestructibleStatsComponent>();
		if (this._viewRPC == null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			this._viewRPC = base.gameObject.AddComponent<ReplicationView>();
			this._viewRPC.observed = this;
		}
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x000A7430 File Offset: 0x000A5630
	private void Start()
	{
		this._healthResource = new HealthResource(1f);
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x000A7444 File Offset: 0x000A5644
	public override void DealDamage(float damage, GameObject damageSource, Vector3? direction, EffectContext context, eDamageType damageType = eDamageType.None, eEffectChainType sourceChainType = eEffectChainType.Other)
	{
		if (base.gameObject == null)
		{
			return;
		}
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			return;
		}
		this.DealDamageRPC();
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("DealDamageRPC", RPCMode.Others, new object[0]);
		}
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x000A74A4 File Offset: 0x000A56A4
	public override void Heal(float amount, GameObject source)
	{
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x000A74A8 File Offset: 0x000A56A8
	public override void ForceKill()
	{
		this._healthResource.ForceSetValue(0f);
		this.FireOnDeathEvent(null, true);
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x000A74C4 File Offset: 0x000A56C4
	public override EffectReceiver GetEffectReceiver()
	{
		return null;
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x000A74C8 File Offset: 0x000A56C8
	[FusionRPC]
	private void DealDamageRPC()
	{
		if (this._healthResource != null)
		{
			this._healthResource.ForceSetValue(0f);
		}
		this.FireOnDeathEvent(null, false);
	}

	// Token: 0x0400133A RID: 4922
	private HealthResource _healthResource;

	// Token: 0x0400133B RID: 4923
	private ReplicationView _viewRPC;

	// Token: 0x0400133C RID: 4924
	public bool indestructible;
}
