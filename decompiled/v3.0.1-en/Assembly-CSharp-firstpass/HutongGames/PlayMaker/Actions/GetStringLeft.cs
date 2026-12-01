using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D9 RID: 2009
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Gets the Left n characters from a String Variable.")]
	public class GetStringLeft : FsmStateAction
	{
		// Token: 0x060035EE RID: 13806 RVA: 0x000E61A8 File Offset: 0x000E43A8
		public override void Reset()
		{
			this.stringVariable = null;
			this.charCount = 0;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x000E61CC File Offset: 0x000E43CC
		public override void OnEnter()
		{
			this.DoGetStringLeft();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x000E61E8 File Offset: 0x000E43E8
		public override void OnUpdate()
		{
			this.DoGetStringLeft();
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x000E61F0 File Offset: 0x000E43F0
		private void DoGetStringLeft()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.stringVariable.Value.Substring(0, this.charCount.Value);
		}

		// Token: 0x04002452 RID: 9298
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002453 RID: 9299
		public FsmInt charCount;

		// Token: 0x04002454 RID: 9300
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString storeResult;

		// Token: 0x04002455 RID: 9301
		public bool everyFrame;
	}
}
