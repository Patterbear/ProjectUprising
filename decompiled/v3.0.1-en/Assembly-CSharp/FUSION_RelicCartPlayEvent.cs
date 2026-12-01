using System;
using HutongGames.PlayMaker;

// Token: 0x020006DC RID: 1756
[ActionCategory("Fusion Tutorial")]
public class FUSION_RelicCartPlayEvent : FUSION_EventListener<RelicCartPlayEvent>
{
	// Token: 0x060034B9 RID: 13497 RVA: 0x00129598 File Offset: 0x00127798
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CC2 RID: 15554
	public FsmEvent eventToCall;
}
