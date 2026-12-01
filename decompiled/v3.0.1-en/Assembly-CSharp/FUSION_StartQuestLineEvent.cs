using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006E9 RID: 1769
[ActionCategory("Fusion Tutorial")]
public class FUSION_StartQuestLineEvent : FUSION_EventListener<StartQuestLineEvent>
{
	// Token: 0x060034D5 RID: 13525 RVA: 0x001298D4 File Offset: 0x00127AD4
	protected override void OnEventReceived()
	{
		Debug.Log("Received StartQuestLineEVent");
		base.Fsm.Event(this.eventToCall);
	}

	// Token: 0x04003CDA RID: 15578
	public FsmEvent eventToCall;
}
