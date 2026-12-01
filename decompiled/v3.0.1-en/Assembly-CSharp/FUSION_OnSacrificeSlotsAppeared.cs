using System;
using HutongGames.PlayMaker;

// Token: 0x020006D8 RID: 1752
[ActionCategory("Fusion Tutorial")]
public class FUSION_OnSacrificeSlotsAppeared : FUSION_EventListener<SacrificeSlotsAppearEvent>
{
	// Token: 0x060034AE RID: 13486 RVA: 0x0012946C File Offset: 0x0012766C
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CBE RID: 15550
	public FsmEvent eventToCall;
}
