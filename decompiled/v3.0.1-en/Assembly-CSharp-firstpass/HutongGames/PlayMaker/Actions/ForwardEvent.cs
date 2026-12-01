using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000760 RID: 1888
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Forward an event recieved by this FSM to another target.")]
	public class ForwardEvent : FsmStateAction
	{
		// Token: 0x0600341C RID: 13340 RVA: 0x000DFE00 File Offset: 0x000DE000
		public override void Reset()
		{
			this.forwardTo = new FsmEventTarget
			{
				target = FsmEventTarget.EventTarget.FSMComponent
			};
			this.eventsToForward = null;
			this.eatEvents = true;
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x000DFE30 File Offset: 0x000DE030
		public override bool Event(FsmEvent fsmEvent)
		{
			if (this.eventsToForward != null)
			{
				foreach (FsmEvent fsmEvent2 in this.eventsToForward)
				{
					if (fsmEvent2 == fsmEvent)
					{
						base.Fsm.Event(this.forwardTo, fsmEvent);
						return this.eatEvents;
					}
				}
			}
			return false;
		}

		// Token: 0x0400223A RID: 8762
		[Tooltip("Forward to this target.")]
		public FsmEventTarget forwardTo;

		// Token: 0x0400223B RID: 8763
		[Tooltip("The events to forward.")]
		public FsmEvent[] eventsToForward;

		// Token: 0x0400223C RID: 8764
		[Tooltip("Should this action eat the events or pass them on.")]
		public bool eatEvents;
	}
}
