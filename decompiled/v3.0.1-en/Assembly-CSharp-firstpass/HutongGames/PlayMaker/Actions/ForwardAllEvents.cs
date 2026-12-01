using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075F RID: 1887
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Forwards all event recieved by this FSM to another target. Optionally specify a list of events to ignore.")]
	public class ForwardAllEvents : FsmStateAction
	{
		// Token: 0x06003419 RID: 13337 RVA: 0x000DFD64 File Offset: 0x000DDF64
		public override void Reset()
		{
			this.forwardTo = new FsmEventTarget
			{
				target = FsmEventTarget.EventTarget.FSMComponent
			};
			this.exceptThese = new FsmEvent[]
			{
				FsmEvent.Finished
			};
			this.eatEvents = true;
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x000DFDA0 File Offset: 0x000DDFA0
		public override bool Event(FsmEvent fsmEvent)
		{
			if (this.exceptThese != null)
			{
				foreach (FsmEvent fsmEvent2 in this.exceptThese)
				{
					if (fsmEvent2 == fsmEvent)
					{
						return false;
					}
				}
			}
			base.Fsm.Event(this.forwardTo, fsmEvent);
			return this.eatEvents;
		}

		// Token: 0x04002237 RID: 8759
		[Tooltip("Forward to this target.")]
		public FsmEventTarget forwardTo;

		// Token: 0x04002238 RID: 8760
		[Tooltip("Don't forward these events.")]
		public FsmEvent[] exceptThese;

		// Token: 0x04002239 RID: 8761
		[Tooltip("Should this action eat the events or pass them on.")]
		public bool eatEvents;
	}
}
