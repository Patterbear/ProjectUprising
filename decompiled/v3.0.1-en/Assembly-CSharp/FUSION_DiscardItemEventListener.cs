using System;
using HutongGames.PlayMaker;

// Token: 0x020006D1 RID: 1745
[ActionCategory("Fusion Tutorial")]
public class FUSION_DiscardItemEventListener : FUSION_EventListener<DiscardItemEvent>
{
	// Token: 0x0600349C RID: 13468 RVA: 0x001291D0 File Offset: 0x001273D0
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CB4 RID: 15540
	public FsmEvent eventToCall;
}
