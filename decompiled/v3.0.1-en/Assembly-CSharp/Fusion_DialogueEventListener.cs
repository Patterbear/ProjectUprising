using System;
using HutongGames.PlayMaker;

// Token: 0x02000669 RID: 1641
[ActionCategory("Fusion")]
public class Fusion_DialogueEventListener : FUSION_EventListener<DialogueEvent>
{
	// Token: 0x06003385 RID: 13189 RVA: 0x00124E58 File Offset: 0x00123058
	protected override void OnEventReceived()
	{
		if (this.dialogueID != 0 && this.evt.GetConversationID() != this.dialogueID)
		{
			return;
		}
		if (this.eventToListenFor == this.evt.GetEventType())
		{
			if (this.eventToListenFor == DialogueEvent.EventType.actionEvent)
			{
				if ((string.IsNullOrEmpty(this.actionIDToListenFor) && string.IsNullOrEmpty(this.evt.GetActionEventID())) || string.Equals(this.actionIDToListenFor, this.evt.GetActionEventID()))
				{
					base.Fsm.Event(this.callEvent);
				}
			}
			else
			{
				base.Fsm.Event(this.callEvent);
			}
		}
	}

	// Token: 0x04003B7D RID: 15229
	public DialogueEvent.EventType eventToListenFor;

	// Token: 0x04003B7E RID: 15230
	public string actionIDToListenFor = string.Empty;

	// Token: 0x04003B7F RID: 15231
	public FsmEvent callEvent;

	// Token: 0x04003B80 RID: 15232
	public int dialogueID;
}
