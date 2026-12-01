using System;

// Token: 0x0200053F RID: 1343
[EffectModel(typeof(EffectScaleModifier), typeof(VFXComponent), "Scale Modifier", "Modifies scale values.", "96C8A2")]
[Serializable]
public class EffectScaleModifierModel : EffectModel
{
	// Token: 0x06002B14 RID: 11028 RVA: 0x000FCD4C File Offset: 0x000FAF4C
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType",
			"owner"
		};
	}

	// Token: 0x06002B15 RID: 11029 RVA: 0x000FCD64 File Offset: 0x000FAF64
	public override void SetRequiredParameterValues()
	{
		this.owner = EffectModel.eOwner.Target;
	}

	// Token: 0x040034B9 RID: 13497
	[Parameter("Target Object Name", "")]
	public string targetTransform;

	// Token: 0x040034BA RID: 13498
	[Parameter("Scale", "")]
	public LinkedEffectValueModel scale;

	// Token: 0x040034BB RID: 13499
	[Parameter("Update Every Frame", "")]
	public bool updateEveryFrame;
}
