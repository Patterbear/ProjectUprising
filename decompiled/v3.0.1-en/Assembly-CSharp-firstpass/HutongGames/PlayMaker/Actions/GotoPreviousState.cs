using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EB RID: 2027
	[Tooltip("Immediately return to the previously active state.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GotoPreviousState : FsmStateAction
	{
		// Token: 0x0600363E RID: 13886 RVA: 0x000E6F34 File Offset: 0x000E5134
		public override void Reset()
		{
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000E6F38 File Offset: 0x000E5138
		public override void OnEnter()
		{
			if (base.Fsm.PreviousActiveState != null)
			{
				this.Log("Goto Previous State: " + base.Fsm.PreviousActiveState.Name);
				base.Fsm.GotoPreviousState();
			}
			base.Finish();
		}
	}
}
