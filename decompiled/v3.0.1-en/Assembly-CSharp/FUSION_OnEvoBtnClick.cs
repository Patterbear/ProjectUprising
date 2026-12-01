using System;
using HutongGames.PlayMaker;

// Token: 0x020006D7 RID: 1751
[ActionCategory("Fusion Tutorial")]
public class FUSION_OnEvoBtnClick : FUSION_EventListener<EvoBtnClickEvent>
{
	// Token: 0x060034AC RID: 13484 RVA: 0x00129450 File Offset: 0x00127650
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CBD RID: 15549
	public FsmEvent eventToCall;
}
