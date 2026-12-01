using System;
using System.Collections.Generic;

// Token: 0x02000546 RID: 1350
[EffectModel(typeof(EffectStatusSuppression), typeof(ConditionComponent), "Status Suppression Effect", "Mutes a condition from proccing until after suppression is complete", "F6FF7A")]
[Serializable]
public class EffectStatusSuppressionModel : EffectModel
{
	// Token: 0x040034CD RID: 13517
	[Parameter("Condition Suppression", "")]
	public List<ConditionComponent.eCondition> conditionSuppressions = new List<ConditionComponent.eCondition>();

	// Token: 0x040034CE RID: 13518
	[Parameter("DoT Suppression", "")]
	public List<EffectDoT.eType> dotSuppressions = new List<EffectDoT.eType>();

	// Token: 0x040034CF RID: 13519
	[Parameter("Buff Suppression", "")]
	public List<EffectBuff.eEditorBuffType> buffSuppressions = new List<EffectBuff.eEditorBuffType>();
}
