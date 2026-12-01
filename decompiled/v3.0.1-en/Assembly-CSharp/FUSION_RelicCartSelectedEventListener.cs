using System;
using HutongGames.PlayMaker;

// Token: 0x020006DD RID: 1757
[ActionCategory("Fusion Tutorial")]
public class FUSION_RelicCartSelectedEventListener : FUSION_EventListener<RelicCartSelectedEvent>
{
	// Token: 0x060034BB RID: 13499 RVA: 0x001295B4 File Offset: 0x001277B4
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CC3 RID: 15555
	public FsmEvent eventToCall;
}
