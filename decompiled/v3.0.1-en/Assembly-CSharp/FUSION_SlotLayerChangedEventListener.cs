using System;
using HutongGames.PlayMaker;

// Token: 0x020006B0 RID: 1712
[ActionCategory("Fusion AI")]
public class FUSION_SlotLayerChangedEventListener : FUSION_EventListener<SlotLayerChangedEvent>
{
	// Token: 0x06003441 RID: 13377 RVA: 0x00127AE4 File Offset: 0x00125CE4
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.callOnEventReceived);
	}

	// Token: 0x04003C57 RID: 15447
	public FsmEvent callOnEventReceived;
}
