using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DC RID: 2012
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Gets a sub-string from a String Variable.")]
	public class GetSubstring : FsmStateAction
	{
		// Token: 0x060035FD RID: 13821 RVA: 0x000E6370 File Offset: 0x000E4570
		public override void Reset()
		{
			this.stringVariable = null;
			this.startIndex = 0;
			this.length = 1;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x000E63A0 File Offset: 0x000E45A0
		public override void OnEnter()
		{
			this.DoGetSubstring();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x000E63BC File Offset: 0x000E45BC
		public override void OnUpdate()
		{
			this.DoGetSubstring();
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x000E63C4 File Offset: 0x000E45C4
		private void DoGetSubstring()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.stringVariable.Value.Substring(this.startIndex.Value, this.length.Value);
		}

		// Token: 0x0400245D RID: 9309
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x0400245E RID: 9310
		[RequiredField]
		public FsmInt startIndex;

		// Token: 0x0400245F RID: 9311
		[RequiredField]
		public FsmInt length;

		// Token: 0x04002460 RID: 9312
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x04002461 RID: 9313
		public bool everyFrame;
	}
}
