using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000862 RID: 2146
	[Tooltip("Sends a Random Event picked from an array of Events. Optionally set the relative weight of each event.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SendRandomEvent : FsmStateAction
	{
		// Token: 0x06003829 RID: 14377 RVA: 0x000EDBEC File Offset: 0x000EBDEC
		public override void Reset()
		{
			this.events = new FsmEvent[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.delay = null;
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x000EDC40 File Offset: 0x000EBE40
		public override void OnEnter()
		{
			if (this.events.Length > 0)
			{
				int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
				if (randomWeightedIndex != -1)
				{
					if (this.delay.Value < 0.001f)
					{
						base.Fsm.Event(this.events[randomWeightedIndex]);
						base.Finish();
					}
					else
					{
						this.delayedEvent = base.Fsm.DelayedEvent(this.events[randomWeightedIndex], this.delay.Value);
					}
					return;
				}
			}
			base.Finish();
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x000EDCCC File Offset: 0x000EBECC
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x040026C0 RID: 9920
		[CompoundArray("Events", "Event", "Weight")]
		public FsmEvent[] events;

		// Token: 0x040026C1 RID: 9921
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x040026C2 RID: 9922
		public FsmFloat delay;

		// Token: 0x040026C3 RID: 9923
		private DelayedEvent delayedEvent;
	}
}
