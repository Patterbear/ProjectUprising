using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000847 RID: 2119
	[Tooltip("Sends a Random State Event after an optional delay. Use this to transition to a random state from the current state.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class RandomEvent : FsmStateAction
	{
		// Token: 0x060037AF RID: 14255 RVA: 0x000EBCE0 File Offset: 0x000E9EE0
		public override void Reset()
		{
			this.delay = null;
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x000EBCEC File Offset: 0x000E9EEC
		public override void OnEnter()
		{
			if (base.State.Transitions.Length == 0)
			{
				return;
			}
			if (this.lastEventIndex == -1)
			{
				this.lastEventIndex = UnityEngine.Random.Range(0, base.State.Transitions.Length);
			}
			if (this.delay.Value < 0.001f)
			{
				base.Fsm.Event(this.GetRandomEvent());
				base.Finish();
			}
			else
			{
				this.delayedEvent = base.Fsm.DelayedEvent(this.GetRandomEvent(), this.delay.Value);
			}
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x000EBD84 File Offset: 0x000E9F84
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x000EBD9C File Offset: 0x000E9F9C
		private FsmEvent GetRandomEvent()
		{
			do
			{
				this.randomEventIndex = UnityEngine.Random.Range(0, base.State.Transitions.Length);
			}
			while (this.noRepeat.Value && base.State.Transitions.Length > 1 && this.randomEventIndex == this.lastEventIndex);
			this.lastEventIndex = this.randomEventIndex;
			return base.State.Transitions[this.randomEventIndex].FsmEvent;
		}

		// Token: 0x04002637 RID: 9783
		[HasFloatSlider(0f, 10f)]
		[Tooltip("Delay before sending the event.")]
		public FsmFloat delay;

		// Token: 0x04002638 RID: 9784
		[Tooltip("Don't repeat the same event twice in a row.")]
		public FsmBool noRepeat;

		// Token: 0x04002639 RID: 9785
		private DelayedEvent delayedEvent;

		// Token: 0x0400263A RID: 9786
		private int randomEventIndex;

		// Token: 0x0400263B RID: 9787
		private int lastEventIndex = -1;
	}
}
