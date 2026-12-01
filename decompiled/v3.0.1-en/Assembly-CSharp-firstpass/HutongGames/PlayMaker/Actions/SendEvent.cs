using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085D RID: 2141
	[Tooltip("Sends an Event after an optional delay. NOTE: To send events between FSMs they must be marked as Global in the Events Browser.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SendEvent : FsmStateAction
	{
		// Token: 0x06003819 RID: 14361 RVA: 0x000ED5D8 File Offset: 0x000EB7D8
		public override void Reset()
		{
			this.eventTarget = null;
			this.sendEvent = null;
			this.delay = null;
			this.everyFrame = false;
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x000ED5F8 File Offset: 0x000EB7F8
		public override void OnEnter()
		{
			if (this.delay.Value < 0.001f)
			{
				base.Fsm.Event(this.eventTarget, this.sendEvent);
				base.Finish();
			}
			else
			{
				this.delayedEvent = base.Fsm.DelayedEvent(this.eventTarget, this.sendEvent, this.delay.Value);
			}
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x000ED664 File Offset: 0x000EB864
		public override void OnUpdate()
		{
			if (!this.everyFrame && DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x040026A6 RID: 9894
		[Tooltip("Where to send the event.")]
		public FsmEventTarget eventTarget;

		// Token: 0x040026A7 RID: 9895
		[Tooltip("The event to send. NOTE: Events must be marked Global to send between FSMs.")]
		[RequiredField]
		public FsmEvent sendEvent;

		// Token: 0x040026A8 RID: 9896
		[HasFloatSlider(0f, 10f)]
		[Tooltip("Optional delay in seconds.")]
		public FsmFloat delay;

		// Token: 0x040026A9 RID: 9897
		[Tooltip("Repeat every frame. Rarely needed.")]
		public bool everyFrame;

		// Token: 0x040026AA RID: 9898
		private DelayedEvent delayedEvent;
	}
}
