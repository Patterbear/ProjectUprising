using System;

// Token: 0x02000548 RID: 1352
[EffectModel(typeof(EffectTrackTargetPosModifier), typeof(VFXComponent), "Track Target Modifier", "Modifies a prefab to track the casting target position.", "96C8A2")]
[Serializable]
public class EffectTrackTargetPosModifierModel : EffectModel
{
	// Token: 0x06002B2A RID: 11050 RVA: 0x000FCF5C File Offset: 0x000FB15C
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType"
		};
	}

	// Token: 0x06002B2B RID: 11051 RVA: 0x000FCF6C File Offset: 0x000FB16C
	public override void SetRequiredParameterValues()
	{
		this.owner = EffectModel.eOwner.Target;
	}
}
