using System;
using HutongGames.PlayMaker;

// Token: 0x020006E0 RID: 1760
[ActionCategory("Fusion Tutorial")]
public class FUSION_SellSpiritEventListener : FUSION_EventListener<SellSpiritEvent>
{
	// Token: 0x060034C2 RID: 13506 RVA: 0x00129664 File Offset: 0x00127864
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CCD RID: 15565
	public FsmEvent eventToCall;
}
