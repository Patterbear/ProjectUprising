using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DB RID: 2011
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Gets the Right n characters from a String.")]
	public class GetStringRight : FsmStateAction
	{
		// Token: 0x060035F8 RID: 13816 RVA: 0x000E62C0 File Offset: 0x000E44C0
		public override void Reset()
		{
			this.stringVariable = null;
			this.charCount = 0;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x000E62E4 File Offset: 0x000E44E4
		public override void OnEnter()
		{
			this.DoGetStringRight();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x000E6300 File Offset: 0x000E4500
		public override void OnUpdate()
		{
			this.DoGetStringRight();
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x000E6308 File Offset: 0x000E4508
		private void DoGetStringRight()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.storeResult == null)
			{
				return;
			}
			string value = this.stringVariable.Value;
			this.storeResult.Value = value.Substring(value.Length - this.charCount.Value, this.charCount.Value);
		}

		// Token: 0x04002459 RID: 9305
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x0400245A RID: 9306
		public FsmInt charCount;

		// Token: 0x0400245B RID: 9307
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x0400245C RID: 9308
		public bool everyFrame;
	}
}
