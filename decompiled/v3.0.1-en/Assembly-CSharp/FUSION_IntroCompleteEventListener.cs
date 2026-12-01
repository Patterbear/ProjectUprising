using System;
using HutongGames.PlayMaker;

// Token: 0x0200068A RID: 1674
[ActionCategory("Fusion")]
public class FUSION_IntroCompleteEventListener : FUSION_EventListener<IntroCompleteEvent>
{
	// Token: 0x060033D9 RID: 13273 RVA: 0x001261CC File Offset: 0x001243CC
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003BD9 RID: 15321
	public FsmEvent callEvent;
}
