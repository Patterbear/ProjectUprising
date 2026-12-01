using System;

// Token: 0x02000525 RID: 1317
[EffectModel(typeof(EffectDoT), typeof(ConditionComponent), "DoT Effect", "Applies a managed DoT.", "76FF7A")]
[Serializable]
public class EffectDoTModel : EffectModel
{
	// Token: 0x170005F7 RID: 1527
	// (get) Token: 0x06002AE4 RID: 10980 RVA: 0x000FC900 File Offset: 0x000FAB00
	public override bool UseDurationFormula
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04003445 RID: 13381
	[Parameter("DoT Type", "")]
	public EffectDoT.eType dotType;

	// Token: 0x04003446 RID: 13382
	[Parameter("Stacks Formula", "")]
	public LinkedEffectValueModel stacksFormula;
}
