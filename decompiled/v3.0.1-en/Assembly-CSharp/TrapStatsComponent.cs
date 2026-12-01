using System;
using UnityEngine;

// Token: 0x02000369 RID: 873
public class TrapStatsComponent : StatsComponent, IEffectReceiverComponent
{
	// Token: 0x17000476 RID: 1142
	// (get) Token: 0x06001F2E RID: 7982 RVA: 0x000C9B14 File Offset: 0x000C7D14
	public override HealthResource HealthResource
	{
		get
		{
			return this._healthResource;
		}
	}

	// Token: 0x17000477 RID: 1143
	// (get) Token: 0x06001F2F RID: 7983 RVA: 0x000C9B1C File Offset: 0x000C7D1C
	public override bool IsAlive
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x06001F30 RID: 7984 RVA: 0x000C9B20 File Offset: 0x000C7D20
	// (set) Token: 0x06001F31 RID: 7985 RVA: 0x000C9B28 File Offset: 0x000C7D28
	public override eTeamId Team
	{
		get
		{
			return this.TeamId;
		}
		set
		{
			this.TeamId = value;
		}
	}

	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x06001F32 RID: 7986 RVA: 0x000C9B34 File Offset: 0x000C7D34
	public override bool IsCountedAsTarget
	{
		get
		{
			return this.IsTargetable;
		}
	}

	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x06001F33 RID: 7987 RVA: 0x000C9B3C File Offset: 0x000C7D3C
	public override bool CanReceivePrefabEffects
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x06001F34 RID: 7988 RVA: 0x000C9B40 File Offset: 0x000C7D40
	public override ReplicationView ReplicationView
	{
		get
		{
			return this._viewRPC;
		}
	}

	// Token: 0x06001F35 RID: 7989 RVA: 0x000C9B48 File Offset: 0x000C7D48
	protected override void Awake()
	{
		base.Awake();
		this._receiver = new EffectReceiver(base.gameObject);
		this._procManager = new ProcManager();
	}

	// Token: 0x06001F36 RID: 7990 RVA: 0x000C9B78 File Offset: 0x000C7D78
	private void Start()
	{
		this._healthResource = new HealthResource(1f);
	}

	// Token: 0x06001F37 RID: 7991 RVA: 0x000C9B8C File Offset: 0x000C7D8C
	public override void DealDamage(float damage, GameObject damageSource, Vector3? direction, EffectContext context, eDamageType damageType = eDamageType.None, eEffectChainType sourceChainType = eEffectChainType.Other)
	{
	}

	// Token: 0x06001F38 RID: 7992 RVA: 0x000C9B90 File Offset: 0x000C7D90
	public override void Heal(float amount, GameObject source)
	{
	}

	// Token: 0x06001F39 RID: 7993 RVA: 0x000C9B94 File Offset: 0x000C7D94
	public override void ForceKill()
	{
		this._healthResource.ForceSetValue(0f);
		this.FireOnDeathEvent(null, true);
	}

	// Token: 0x06001F3A RID: 7994 RVA: 0x000C9BB0 File Offset: 0x000C7DB0
	public override EffectReceiver GetEffectReceiver()
	{
		return this._receiver;
	}

	// Token: 0x06001F3B RID: 7995 RVA: 0x000C9BB8 File Offset: 0x000C7DB8
	[FusionRPC]
	private void DealDamageRPC()
	{
		if (this._healthResource != null)
		{
			this._healthResource.ForceSetValue(0f);
		}
		this.FireOnDeathEvent(null, false);
	}

	// Token: 0x040017D5 RID: 6101
	private HealthResource _healthResource;

	// Token: 0x040017D6 RID: 6102
	private EffectReceiver _receiver;

	// Token: 0x040017D7 RID: 6103
	public eTeamId TeamId = eTeamId.NonInteractable;

	// Token: 0x040017D8 RID: 6104
	public bool IsTargetable;
}
