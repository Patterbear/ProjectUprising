using System;

// Token: 0x0200053A RID: 1338
[EffectModel(typeof(EffectProjectorModifier), typeof(VFXComponent), "Projector Modifier", "Modifies values on a projector.", "96C8A2")]
[Serializable]
public class EffectProjectorModifierModel : EffectModel
{
	// Token: 0x06002B0C RID: 11020 RVA: 0x000FCCE4 File Offset: 0x000FAEE4
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType"
		};
	}

	// Token: 0x06002B0D RID: 11021 RVA: 0x000FCCF4 File Offset: 0x000FAEF4
	public override void SetRequiredParameterValues()
	{
		this.owner = EffectModel.eOwner.Target;
	}

	// Token: 0x040034A3 RID: 13475
	[Parameter("Target Object Name", "")]
	public string targetTransform;

	// Token: 0x040034A4 RID: 13476
	[Parameter("Orthographic Size", "")]
	public LinkedEffectValueModel orthographicSize;

	// Token: 0x040034A5 RID: 13477
	[Parameter("Fill (Requires Shader)", "")]
	public LinkedEffectValueModel fill;

	// Token: 0x040034A6 RID: 13478
	[Parameter("Update Every Frame", "")]
	public bool updateEveryFrame;
}
