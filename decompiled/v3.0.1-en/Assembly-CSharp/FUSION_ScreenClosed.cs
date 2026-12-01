using System;
using HutongGames.PlayMaker;

// Token: 0x020006F3 RID: 1779
[ActionCategory("Fusion UI")]
public class FUSION_ScreenClosed : FUSION_EventListener<ScreenClosedEvent>
{
	// Token: 0x060034ED RID: 13549 RVA: 0x00129BA8 File Offset: 0x00127DA8
	protected override void OnEventReceived()
	{
		if (this.screen == eScreens.Any || this.evt.Screen == this.screen)
		{
			base.Fsm.Event(this.onScreenClosedEvent);
		}
	}

	// Token: 0x04003CE6 RID: 15590
	public eScreens screen;

	// Token: 0x04003CE7 RID: 15591
	public FsmEvent onScreenClosedEvent;
}
