using System;
using HutongGames.PlayMaker;

// Token: 0x020006F4 RID: 1780
[ActionCategory("Fusion UI")]
public class FUSION_ScreenOpened : FUSION_EventListener<ScreenOpenedEvent>
{
	// Token: 0x060034EF RID: 13551 RVA: 0x00129BE8 File Offset: 0x00127DE8
	protected override void OnEventReceived()
	{
		if (this.screen == eScreens.Any || this.evt.Screen == this.screen)
		{
			base.Fsm.Event(this.onScreenOpenedEvent);
		}
	}

	// Token: 0x04003CE8 RID: 15592
	public eScreens screen;

	// Token: 0x04003CE9 RID: 15593
	public FsmEvent onScreenOpenedEvent;
}
