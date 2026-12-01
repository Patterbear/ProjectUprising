using System;
using HutongGames.PlayMaker;

// Token: 0x020006CE RID: 1742
[ActionCategory("Fusion Story Manager")]
public class FUSION_SM_TaskStringListener : FUSION_EventListener<StoryTaskEvent>
{
	// Token: 0x06003496 RID: 13462 RVA: 0x001290B4 File Offset: 0x001272B4
	protected override void OnEventReceived()
	{
		if (this.evt.GetEventType() == this.eventType && this.evt.Task.Id == this.taskId)
		{
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003CAB RID: 15531
	public StoryTaskEvent.EventType eventType;

	// Token: 0x04003CAC RID: 15532
	public string taskId = string.Empty;

	// Token: 0x04003CAD RID: 15533
	public FsmEvent callEvent;
}
