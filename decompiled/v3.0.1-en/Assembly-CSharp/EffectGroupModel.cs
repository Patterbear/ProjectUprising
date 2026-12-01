using System;
using System.Collections.Generic;

// Token: 0x0200052D RID: 1325
[EffectModel(typeof(EffectGroup), typeof(IEffectReceiverComponent), "Effect Group", "A collection of effects that are run simultaneously.", "427EFF")]
[Serializable]
public class EffectGroupModel : EffectModel
{
	// Token: 0x0400344F RID: 13391
	[Parameter("Effects", "")]
	[AutoEditIgnore]
	public List<EffectModel> effects = new List<EffectModel>();
}
