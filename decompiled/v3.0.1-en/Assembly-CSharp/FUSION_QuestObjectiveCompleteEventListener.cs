using System;
using HutongGames.PlayMaker;

// Token: 0x0200069D RID: 1693
[ActionCategory("Fusion Quest")]
public class FUSION_QuestObjectiveCompleteEventListener : FUSION_EventListener<QuestObjectiveCompleteEvent>
{
	// Token: 0x0600340B RID: 13323 RVA: 0x00126D68 File Offset: 0x00124F68
	protected override void OnEventReceived()
	{
		if (this.questID != -1 && this.questObjectiveID != -1 && this.evt.IsObjectiveBeingCompleted(this.questObjectiveID))
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003C1A RID: 15386
	public int questID = -1;

	// Token: 0x04003C1B RID: 15387
	public int questObjectiveID = -1;

	// Token: 0x04003C1C RID: 15388
	public FsmEvent callEvent;
}
