using System;

// Token: 0x0200051F RID: 1311
[EffectModel(typeof(EffectBuff), typeof(ConditionComponent), "Buff Effect", "Applies a managed buff/debuff.", "FF9933")]
[Serializable]
public class EffectBuffModel : EffectModel
{
	// Token: 0x170005F5 RID: 1525
	// (get) Token: 0x06002AD9 RID: 10969 RVA: 0x000FC804 File Offset: 0x000FAA04
	public override bool UseDurationFormula
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04003432 RID: 13362
	[Parameter("Buff Type", "")]
	public EffectBuff.eEditorBuffType buffType;

	// Token: 0x04003433 RID: 13363
	[Parameter("Stacks", "")]
	public LinkedEffectValueModel stacksFormula;
}
