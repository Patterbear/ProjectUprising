using System;

// Token: 0x0200052A RID: 1322
[EffectModel(typeof(EffectFireEvent), typeof(IEffectReceiverComponent), "Event Effect", "Fires an event to be captured by Playmaker.", "F64F8A")]
[Serializable]
public class EffectFireEventModel : EffectModel
{
	// Token: 0x0400344E RID: 13390
	[Parameter("Event to Fire", "")]
	public EffectSystemEvent eventToFire;
}
