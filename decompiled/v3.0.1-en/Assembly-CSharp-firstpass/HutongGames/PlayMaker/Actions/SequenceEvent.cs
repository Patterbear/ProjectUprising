using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000863 RID: 2147
	[Tooltip("Sends the next event on the state each time the state is entered.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SequenceEvent : FsmStateAction
	{
		// Token: 0x0600382D RID: 14381 RVA: 0x000EDCEC File Offset: 0x000EBEEC
		public override void Reset()
		{
			this.delay = null;
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x000EDCF8 File Offset: 0x000EBEF8
		public override void OnEnter()
		{
			int num = base.State.Transitions.Length;
			if (num > 0)
			{
				FsmEvent fsmEvent = base.State.Transitions[this.eventIndex].FsmEvent;
				if (this.delay.Value < 0.001f)
				{
					base.Fsm.Event(fsmEvent);
					base.Finish();
				}
				else
				{
					this.delayedEvent = base.Fsm.DelayedEvent(fsmEvent, this.delay.Value);
				}
				this.eventIndex++;
				if (this.eventIndex == num)
				{
					this.eventIndex = 0;
				}
			}
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x000EDD9C File Offset: 0x000EBF9C
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x040026C4 RID: 9924
		[HasFloatSlider(0f, 10f)]
		public FsmFloat delay;

		// Token: 0x040026C5 RID: 9925
		private DelayedEvent delayedEvent;

		// Token: 0x040026C6 RID: 9926
		private int eventIndex;
	}
}
