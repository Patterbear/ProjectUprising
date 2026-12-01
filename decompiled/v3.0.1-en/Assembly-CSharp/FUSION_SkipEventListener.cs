using System;
using HutongGames.PlayMaker;

// Token: 0x020006AF RID: 1711
[ActionCategory("Fusion")]
public class FUSION_SkipEventListener : FUSION_EventListener<SkipEvent>
{
	// Token: 0x0600343F RID: 13375 RVA: 0x00127AC8 File Offset: 0x00125CC8
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.onSkipEvent);
	}

	// Token: 0x04003C56 RID: 15446
	public FsmEvent onSkipEvent;
}
