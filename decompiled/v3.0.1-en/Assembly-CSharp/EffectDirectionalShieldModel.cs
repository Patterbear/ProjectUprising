using System;

// Token: 0x02000524 RID: 1316
[EffectModel(typeof(EffectDirectionalShield), typeof(StatsComponent), "Directional Shield", "Reduces damage from one direction.", "D19FE8")]
[Serializable]
public class EffectDirectionalShieldModel : EffectModel
{
	// Token: 0x04003442 RID: 13378
	[Parameter("Facing (deg)", "")]
	public float facing;

	// Token: 0x04003443 RID: 13379
	[Parameter("Cone Angle", "")]
	public float coneAngle;

	// Token: 0x04003444 RID: 13380
	[Parameter("Dmg Reduction (.xx)", "")]
	public float reductionAmount;
}
