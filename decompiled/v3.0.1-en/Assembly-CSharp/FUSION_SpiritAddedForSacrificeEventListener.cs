using System;
using HutongGames.PlayMaker;

// Token: 0x020006E5 RID: 1765
[ActionCategory("Fusion Tutorial")]
public class FUSION_SpiritAddedForSacrificeEventListener : FUSION_EventListener<SpiritAddedForSacrificeEvent>
{
	// Token: 0x060034CD RID: 13517 RVA: 0x00129834 File Offset: 0x00127A34
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CD4 RID: 15572
	public FsmEvent eventToCall;
}
