using System;
using HutongGames.PlayMaker;

// Token: 0x020006EB RID: 1771
[ActionCategory("Fusion Tutorial")]
public class FUSION_TutorialEventListener : FUSION_EventListener<TutorialEvent>
{
	// Token: 0x060034D9 RID: 13529 RVA: 0x00129918 File Offset: 0x00127B18
	protected override void OnEventReceived()
	{
		if (this.evt.TutorialEventType == this.eventType)
		{
			base.Fsm.Event(this.callOnReceived);
		}
	}

	// Token: 0x04003CDC RID: 15580
	public eTutorialEventType eventType;

	// Token: 0x04003CDD RID: 15581
	public FsmEvent callOnReceived;
}
