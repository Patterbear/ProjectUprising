using System;

// Token: 0x0200053E RID: 1342
[EffectModel(typeof(EffectResourceChange), typeof(BaseStatsComponent), "Resource Change Effect", "Changes a resource (health, mana, etc.) instantly or over time.", "F54E4E")]
[Serializable]
public class EffectResourceChangeModel : EffectModel
{
	// Token: 0x040034B1 RID: 13489
	[Parameter("Resource Type", "")]
	public eResourceType resourceType;

	// Token: 0x040034B2 RID: 13490
	[Parameter("Amount", "")]
	public LinkedEffectValueModel amount;

	// Token: 0x040034B3 RID: 13491
	[Parameter("Elemental Type", "")]
	public eDamageType elementalType;

	// Token: 0x040034B4 RID: 13492
	[Parameter("Interval", "")]
	public float interval;

	// Token: 0x040034B5 RID: 13493
	[Parameter("Ignore Direction", "")]
	public bool ignoreDirection;

	// Token: 0x040034B6 RID: 13494
	[Parameter("Ignore Destructibles", "")]
	public bool ignoreDestructibles;

	// Token: 0x040034B7 RID: 13495
	[Parameter("Ignore Target with shield", "")]
	public bool ignoreShieldedTarget = true;

	// Token: 0x040034B8 RID: 13496
	[Parameter("Only Effect Targets", "")]
	public bool onlyEffectTargets;
}
