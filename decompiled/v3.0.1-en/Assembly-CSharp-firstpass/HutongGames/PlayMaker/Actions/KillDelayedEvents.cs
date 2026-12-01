using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FA RID: 2042
	[Tooltip("Kill all queued delayed events. Delayed events are 'fire and forget', but sometimes this can cause problems.")]
	[ActionCategory(ActionCategory.StateMachine)]
	[Note("Kill all queued delayed events.")]
	public class KillDelayedEvents : FsmStateAction
	{
		// Token: 0x06003680 RID: 13952 RVA: 0x000E7A54 File Offset: 0x000E5C54
		public override void OnEnter()
		{
			base.Fsm.KillDelayedEvents();
			base.Finish();
		}
	}
}
