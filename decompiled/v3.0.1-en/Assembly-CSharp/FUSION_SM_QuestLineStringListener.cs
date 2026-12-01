using System;
using HutongGames.PlayMaker;

// Token: 0x020006CD RID: 1741
[ActionCategory("Fusion Story Manager")]
public class FUSION_SM_QuestLineStringListener : FUSION_EventListener<StoryQuestEvent>
{
	// Token: 0x06003494 RID: 13460 RVA: 0x0012904C File Offset: 0x0012724C
	protected override void OnEventReceived()
	{
		if (this.evt.GetEventType() == this.eventType && this.evt.Line.Id == this.questLineId)
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003CA8 RID: 15528
	public StoryQuestEvent.EventType eventType;

	// Token: 0x04003CA9 RID: 15529
	public string questLineId = string.Empty;

	// Token: 0x04003CAA RID: 15530
	public FsmEvent callEvent;
}
