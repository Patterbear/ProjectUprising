using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CD RID: 1997
	[Tooltip("Gets the name of the previously active state and stores it in a String Variable.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetPreviousStateName : FsmStateAction
	{
		// Token: 0x060035BB RID: 13755 RVA: 0x000E5998 File Offset: 0x000E3B98
		public override void Reset()
		{
			this.storeName = null;
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x000E59A4 File Offset: 0x000E3BA4
		public override void OnEnter()
		{
			this.storeName.Value = ((base.Fsm.PreviousActiveState != null) ? base.Fsm.PreviousActiveState.Name : null);
			base.Finish();
		}

		// Token: 0x04002429 RID: 9257
		[UIHint(UIHint.Variable)]
		public FsmString storeName;
	}
}
