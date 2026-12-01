using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C5 RID: 2245
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if the value of a string variable has changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
	public class StringChanged : FsmStateAction
	{
		// Token: 0x060039E0 RID: 14816 RVA: 0x000F3610 File Offset: 0x000F1810
		public override void Reset()
		{
			this.stringVariable = null;
			this.changedEvent = null;
			this.storeResult = null;
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x000F3628 File Offset: 0x000F1828
		public override void OnEnter()
		{
			if (this.stringVariable.IsNone)
			{
				base.Finish();
				return;
			}
			this.previousValue = this.stringVariable.Value;
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x000F3660 File Offset: 0x000F1860
		public override void OnUpdate()
		{
			if (this.stringVariable.Value != this.previousValue)
			{
				this.storeResult.Value = true;
				base.Fsm.Event(this.changedEvent);
			}
		}

		// Token: 0x04002859 RID: 10329
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x0400285A RID: 10330
		public FsmEvent changedEvent;

		// Token: 0x0400285B RID: 10331
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x0400285C RID: 10332
		private string previousValue;
	}
}
