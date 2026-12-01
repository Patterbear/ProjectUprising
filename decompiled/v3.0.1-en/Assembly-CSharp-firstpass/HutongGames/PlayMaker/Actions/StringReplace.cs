using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C8 RID: 2248
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Replace a substring with a new String.")]
	public class StringReplace : FsmStateAction
	{
		// Token: 0x060039EE RID: 14830 RVA: 0x000F38BC File Offset: 0x000F1ABC
		public override void Reset()
		{
			this.stringVariable = null;
			this.replace = string.Empty;
			this.with = string.Empty;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x000F38F4 File Offset: 0x000F1AF4
		public override void OnEnter()
		{
			this.DoReplace();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x000F3910 File Offset: 0x000F1B10
		public override void OnUpdate()
		{
			this.DoReplace();
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x000F3918 File Offset: 0x000F1B18
		private void DoReplace()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.stringVariable.Value.Replace(this.replace.Value, this.with.Value);
		}

		// Token: 0x04002869 RID: 10345
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x0400286A RID: 10346
		public FsmString replace;

		// Token: 0x0400286B RID: 10347
		public FsmString with;

		// Token: 0x0400286C RID: 10348
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x0400286D RID: 10349
		public bool everyFrame;
	}
}
