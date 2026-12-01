using System;

// Token: 0x02000543 RID: 1347
[EffectModel(typeof(EffectShurikenModifier), typeof(VFXComponent), "Shuriken Modifier", "Modifies values on a particle system.", "96C8A2")]
[Serializable]
public class EffectShurikenModifierModel : EffectModel
{
	// Token: 0x06002B1E RID: 11038 RVA: 0x000FCDEC File Offset: 0x000FAFEC
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType",
			"owner"
		};
	}

	// Token: 0x06002B1F RID: 11039 RVA: 0x000FCE04 File Offset: 0x000FB004
	public override void SetRequiredParameterValues()
	{
		this.owner = EffectModel.eOwner.Target;
	}

	// Token: 0x040034C2 RID: 13506
	[Parameter("Target Object Name", "")]
	public string targetTransform;

	// Token: 0x040034C3 RID: 13507
	[Parameter("Start Size", "")]
	public LinkedEffectValueModel startSize;

	// Token: 0x040034C4 RID: 13508
	[Parameter("Length", "")]
	public LinkedEffectValueModel length;

	// Token: 0x040034C5 RID: 13509
	[Parameter("Scale", "")]
	public LinkedEffectValueModel scale;

	// Token: 0x040034C6 RID: 13510
	[Parameter("Update Every Frame", "")]
	public bool updateEveryFrame;
}
