using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B5 RID: 2229
	[Tooltip("Sets the value of a String Variable.")]
	[ActionCategory(ActionCategory.String)]
	public class SetStringValue : FsmStateAction
	{
		// Token: 0x06003997 RID: 14743 RVA: 0x000F20C0 File Offset: 0x000F02C0
		public override void Reset()
		{
			this.stringVariable = null;
			this.stringValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x000F20D8 File Offset: 0x000F02D8
		public override void OnEnter()
		{
			this.DoSetStringValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003999 RID: 14745 RVA: 0x000F20F4 File Offset: 0x000F02F4
		public override void OnUpdate()
		{
			this.DoSetStringValue();
		}

		// Token: 0x0600399A RID: 14746 RVA: 0x000F20FC File Offset: 0x000F02FC
		private void DoSetStringValue()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.stringValue == null)
			{
				return;
			}
			this.stringVariable.Value = this.stringValue.Value;
		}

		// Token: 0x04002806 RID: 10246
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002807 RID: 10247
		[RequiredField]
		public FsmString stringValue;

		// Token: 0x04002808 RID: 10248
		public bool everyFrame;
	}
}
