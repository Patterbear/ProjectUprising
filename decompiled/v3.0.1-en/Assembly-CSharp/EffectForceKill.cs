using System;
using UnityEngine;

// Token: 0x020004FD RID: 1277
public class EffectForceKill : Effect
{
	// Token: 0x06002A15 RID: 10773 RVA: 0x000F76DC File Offset: 0x000F58DC
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002A16 RID: 10774 RVA: 0x000F76E8 File Offset: 0x000F58E8
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06002A17 RID: 10775 RVA: 0x000F76F0 File Offset: 0x000F58F0
	protected override void ApplyToTarget(GameObject target)
	{
		StatsComponent statsComponent = (!(null != target)) ? null : target.GetComponent<StatsComponent>();
		if (null != statsComponent)
		{
			statsComponent.ForceKill();
		}
	}

	// Token: 0x06002A18 RID: 10776 RVA: 0x000F7728 File Offset: 0x000F5928
	protected override bool IsTargetImmune()
	{
		return false;
	}
}
