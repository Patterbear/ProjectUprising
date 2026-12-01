using System;

// Token: 0x0200053C RID: 1340
[EffectModel(typeof(EffectRaycastRangeLimiter), typeof(CharacterComponent), "Effect LOS Range Limiter", "Limits the range of later effects by a raycast.", "96C8A2")]
[Serializable]
public class EffectRaycastRangeLimiterModel : EffectModel
{
	// Token: 0x040034AC RID: 13484
	[Parameter("Effect", "")]
	[AutoEditIgnore]
	public EffectModel effect;

	// Token: 0x040034AD RID: 13485
	[Parameter("Max Range", "")]
	public LinkedEffectValueModel range;

	// Token: 0x040034AE RID: 13486
	[Parameter("End Offset", "")]
	public float endOffset;

	// Token: 0x040034AF RID: 13487
	[Parameter("Directional", "")]
	public bool isDirectional;

	// Token: 0x040034B0 RID: 13488
	[Parameter("Source Bone (Optional)", "")]
	public string sourceBone;
}
