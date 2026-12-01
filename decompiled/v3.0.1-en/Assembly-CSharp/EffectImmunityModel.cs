using System;
using System.Collections.Generic;

// Token: 0x0200052E RID: 1326
[EffectModel(typeof(EffectImmunity), typeof(ConditionComponent), "Immunity Effect", "Applies an immunity to a condition or DoT.", "76FF7A")]
[Serializable]
public class EffectImmunityModel : EffectModel
{
	// Token: 0x04003450 RID: 13392
	[Parameter("Condition Immunities", "")]
	public List<ConditionComponent.eCondition> conditionImmunities = new List<ConditionComponent.eCondition>();

	// Token: 0x04003451 RID: 13393
	[Parameter("DoT Immunities", "")]
	public List<EffectDoT.eType> dotImmunities = new List<EffectDoT.eType>();

	// Token: 0x04003452 RID: 13394
	[Parameter("Buff Immunities", "")]
	public List<EffectBuff.eEditorBuffType> buffImmunities = new List<EffectBuff.eEditorBuffType>();
}
