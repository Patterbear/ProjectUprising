using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DA RID: 2010
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Gets the Length of a String.")]
	public class GetStringLength : FsmStateAction
	{
		// Token: 0x060035F3 RID: 13811 RVA: 0x000E6244 File Offset: 0x000E4444
		public override void Reset()
		{
			this.stringVariable = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x000E625C File Offset: 0x000E445C
		public override void OnEnter()
		{
			this.DoGetStringLength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x000E6278 File Offset: 0x000E4478
		public override void OnUpdate()
		{
			this.DoGetStringLength();
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x000E6280 File Offset: 0x000E4480
		private void DoGetStringLength()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.stringVariable.Value.Length;
		}

		// Token: 0x04002456 RID: 9302
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002457 RID: 9303
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt storeResult;

		// Token: 0x04002458 RID: 9304
		public bool everyFrame;
	}
}
