using System;

// Token: 0x02000522 RID: 1314
[EffectModel(typeof(EffectCondition), typeof(ConditionComponent), "Condition", "Apply a condition to a character", "C418C9")]
[Serializable]
public class EffectConditionModel : EffectModel
{
	// Token: 0x170005F6 RID: 1526
	// (get) Token: 0x06002ADE RID: 10974 RVA: 0x000FC868 File Offset: 0x000FAA68
	public override bool UseDurationFormula
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04003439 RID: 13369
	[Parameter("Condition", "")]
	public ConditionComponent.eCondition condition;

	// Token: 0x0400343A RID: 13370
	[Parameter("Ignore CC Immunity", "")]
	public bool ignoreCCImmunity;

	// Token: 0x0400343B RID: 13371
	[Parameter("Half Duration if Immune", "")]
	public bool halfDurationIfImmune;
}
