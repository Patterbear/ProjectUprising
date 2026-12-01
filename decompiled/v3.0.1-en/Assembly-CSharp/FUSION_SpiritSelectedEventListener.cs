using System;
using HutongGames.PlayMaker;

// Token: 0x020006E7 RID: 1767
[ActionCategory("Fusion Tutorial")]
public class FUSION_SpiritSelectedEventListener : FUSION_EventListener<OnSpiritSelectedEvent>
{
	// Token: 0x060034D1 RID: 13521 RVA: 0x00129884 File Offset: 0x00127A84
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CD7 RID: 15575
	public FsmEvent eventToCall;
}
