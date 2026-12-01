using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006D6 RID: 1750
[ActionCategory("Fusion Tutorial")]
public class FUSION_OnContinueBtnClick : FUSION_EventListener<ContinueBtnClickEvent>
{
	// Token: 0x060034AA RID: 13482 RVA: 0x00129428 File Offset: 0x00127628
	protected override void OnEventReceived()
	{
		Debug.Log("Received continue button click");
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CBC RID: 15548
	public FsmEvent eventToCall;
}
