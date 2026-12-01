using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EF RID: 2031
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if the value of an integer variable changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
	public class IntChanged : FsmStateAction
	{
		// Token: 0x0600364E RID: 13902 RVA: 0x000E7178 File Offset: 0x000E5378
		public override void Reset()
		{
			this.intVariable = null;
			this.changedEvent = null;
			this.storeResult = null;
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x000E7190 File Offset: 0x000E5390
		public override void OnEnter()
		{
			if (this.intVariable.IsNone)
			{
				base.Finish();
				return;
			}
			this.previousValue = this.intVariable.Value;
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x000E71C8 File Offset: 0x000E53C8
		public override void OnUpdate()
		{
			this.storeResult.Value = false;
			if (this.intVariable.Value != this.previousValue)
			{
				this.previousValue = this.intVariable.Value;
				this.storeResult.Value = true;
				base.Fsm.Event(this.changedEvent);
			}
		}

		// Token: 0x040024AB RID: 9387
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040024AC RID: 9388
		public FsmEvent changedEvent;

		// Token: 0x040024AD RID: 9389
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040024AE RID: 9390
		private int previousValue;
	}
}
