using System;
using HutongGames.PlayMaker;

// Token: 0x0200069E RID: 1694
[ActionCategory("Fusion Quest")]
public class FUSION_QuestObjectiveCompletionStringListener : FUSION_EventListener<QuestObjectiveCompleteEvent>
{
	// Token: 0x0600340D RID: 13325 RVA: 0x00126DC8 File Offset: 0x00124FC8
	protected override void OnEventReceived()
	{
		if (this.evt.QuestObjective.DoesContainCompletionString(this.completionString))
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003C1D RID: 15389
	public string completionString = string.Empty;

	// Token: 0x04003C1E RID: 15390
	public FsmEvent callEvent;
}
