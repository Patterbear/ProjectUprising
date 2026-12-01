using System;
using HutongGames.PlayMaker;

// Token: 0x02000658 RID: 1624
[ActionCategory("Fusion Tutorial")]
public class FUSION_FastTravelEventListener : FUSION_EventListener<FastTravelEvent>
{
	// Token: 0x0600335E RID: 13150 RVA: 0x0012477C File Offset: 0x0012297C
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.onEventReceived);
	}

	// Token: 0x04003B57 RID: 15191
	public FsmEvent onEventReceived;
}
