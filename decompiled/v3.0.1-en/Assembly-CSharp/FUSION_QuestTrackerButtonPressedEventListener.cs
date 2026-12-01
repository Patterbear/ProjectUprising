using System;
using HutongGames.PlayMaker;

// Token: 0x020006DB RID: 1755
[ActionCategory("Fusion Tutorial")]
public class FUSION_QuestTrackerButtonPressedEventListener : FUSION_EventListener<QuestTrackerButtonPressedEvent>
{
	// Token: 0x060034B7 RID: 13495 RVA: 0x0012957C File Offset: 0x0012777C
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.onButtonPressed);
	}

	// Token: 0x04003CC1 RID: 15553
	public FsmEvent onButtonPressed;
}
