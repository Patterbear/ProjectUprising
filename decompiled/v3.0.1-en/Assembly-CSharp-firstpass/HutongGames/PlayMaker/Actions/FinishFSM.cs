using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074F RID: 1871
	[ActionCategory(ActionCategory.StateMachine)]
	[Note("Stop this FSM. If this FSM was launched by a Run FSM action, it will trigger a Finish event in that state.")]
	[Tooltip("Stop this FSM. If this FSM was launched by a Run FSM action, it will trigger a Finish event in that state.")]
	public class FinishFSM : FsmStateAction
	{
		// Token: 0x060033D4 RID: 13268 RVA: 0x000DF180 File Offset: 0x000DD380
		public override void OnEnter()
		{
			base.Fsm.Stop();
		}
	}
}
