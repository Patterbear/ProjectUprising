using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BC RID: 1980
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Gets the event that caused the transition to the current state, and stores it in a String Variable.")]
	public class GetLastEvent : FsmStateAction
	{
		// Token: 0x06003579 RID: 13689 RVA: 0x000E4E94 File Offset: 0x000E3094
		public override void Reset()
		{
			this.storeEvent = null;
		}

		// Token: 0x0600357A RID: 13690 RVA: 0x000E4EA0 File Offset: 0x000E30A0
		public override void OnEnter()
		{
			this.storeEvent.Value = ((base.Fsm.LastTransition != null) ? base.Fsm.LastTransition.EventName : "START");
			base.Finish();
		}

		// Token: 0x040023F3 RID: 9203
		[UIHint(UIHint.Variable)]
		public FsmString storeEvent;
	}
}
