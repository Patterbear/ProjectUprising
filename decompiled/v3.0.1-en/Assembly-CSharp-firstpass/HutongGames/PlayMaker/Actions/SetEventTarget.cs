using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000874 RID: 2164
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sets the target FSM for all subsequent events sent by this state. The default 'Self' sends events to this FSM.")]
	public class SetEventTarget : FsmStateAction
	{
		// Token: 0x06003879 RID: 14457 RVA: 0x000EEBA0 File Offset: 0x000ECDA0
		public override void Reset()
		{
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x000EEBA4 File Offset: 0x000ECDA4
		public override void OnEnter()
		{
			base.Fsm.EventTarget = this.eventTarget;
			base.Finish();
		}

		// Token: 0x04002705 RID: 9989
		public FsmEventTarget eventTarget;
	}
}
