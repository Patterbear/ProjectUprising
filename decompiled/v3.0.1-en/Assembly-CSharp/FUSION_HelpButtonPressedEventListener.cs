using System;
using HutongGames.PlayMaker;

// Token: 0x020006D4 RID: 1748
public class FUSION_HelpButtonPressedEventListener : FUSION_EventListener<HelpButtonPressedEvent>
{
	// Token: 0x060034A5 RID: 13477 RVA: 0x00129384 File Offset: 0x00127584
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.callOnHelpButtonPressed);
	}

	// Token: 0x04003CB9 RID: 15545
	public FsmEvent callOnHelpButtonPressed;
}
