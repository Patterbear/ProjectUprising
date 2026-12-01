using System;
using UnityEngine;

// Token: 0x020008E6 RID: 2278
public abstract class BaseStatsComponent : BaseComponent, IEffectReceiverComponent
{
	// Token: 0x140000B7 RID: 183
	// (add) Token: 0x06004412 RID: 17426 RVA: 0x001641D4 File Offset: 0x001623D4
	// (remove) Token: 0x06004413 RID: 17427 RVA: 0x001641F0 File Offset: 0x001623F0
	public event BaseStatsComponent.OnDeath onDeath;

	// Token: 0x17000AEE RID: 2798
	// (get) Token: 0x06004414 RID: 17428
	public abstract HealthResource HealthResource { get; }

	// Token: 0x17000AEF RID: 2799
	// (get) Token: 0x06004415 RID: 17429
	public abstract bool IsAlive { get; }

	// Token: 0x17000AF0 RID: 2800
	// (get) Token: 0x06004416 RID: 17430
	// (set) Token: 0x06004417 RID: 17431
	public abstract eTeamId Team { get; set; }

	// Token: 0x17000AF1 RID: 2801
	// (get) Token: 0x06004418 RID: 17432
	public abstract bool IsCountedAsTarget { get; }

	// Token: 0x17000AF2 RID: 2802
	// (get) Token: 0x06004419 RID: 17433
	public abstract bool CanReceivePrefabEffects { get; }

	// Token: 0x17000AF3 RID: 2803
	// (get) Token: 0x0600441A RID: 17434
	public abstract ReplicationView ReplicationView { get; }

	// Token: 0x17000AF4 RID: 2804
	// (get) Token: 0x0600441B RID: 17435 RVA: 0x0016420C File Offset: 0x0016240C
	// (set) Token: 0x0600441C RID: 17436 RVA: 0x00164214 File Offset: 0x00162414
	public bool LocalOnly { get; set; }

	// Token: 0x17000AF5 RID: 2805
	// (get) Token: 0x0600441D RID: 17437 RVA: 0x00164220 File Offset: 0x00162420
	public long TargetSortValue
	{
		get
		{
			return (long)((!this.IsCountedAsTarget) ? (-(long)((ulong)this.ReplicationView.viewId.n)) : ((ulong)this.ReplicationView.viewId.n));
		}
	}

	// Token: 0x0600441E RID: 17438
	public abstract EffectReceiver GetEffectReceiver();

	// Token: 0x0600441F RID: 17439
	public abstract void DealDamage(float damage, GameObject damageSource, Vector3? direction, EffectContext context, eDamageType damageType = eDamageType.None, eEffectChainType sourceChainType = eEffectChainType.Other);

	// Token: 0x06004420 RID: 17440
	public abstract void Heal(float amount, GameObject source);

	// Token: 0x06004421 RID: 17441
	public abstract void ForceKill();

	// Token: 0x06004422 RID: 17442 RVA: 0x00164268 File Offset: 0x00162468
	protected virtual void FireOnDeathEvent(GameObject killer, bool isForcedKill)
	{
		EventManager.instance.Raise(new OnDeathEvent(killer, base.gameObject));
		if (this.onDeath != null)
		{
			this.onDeath(base.gameObject, killer, isForcedKill);
		}
	}

	// Token: 0x02000B64 RID: 2916
	// (Invoke) Token: 0x060058CC RID: 22732
	public delegate void OnDeath(GameObject gameObject, GameObject killer, bool isForcedKill);
}
