using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000723 RID: 1827
	[Tooltip("Converts a Bool value to a String value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertBoolToString : FsmStateAction
	{
		// Token: 0x0600332D RID: 13101 RVA: 0x000DD2A4 File Offset: 0x000DB4A4
		public override void Reset()
		{
			this.boolVariable = null;
			this.stringVariable = null;
			this.falseString = "False";
			this.trueString = "True";
			this.everyFrame = false;
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x000DD2DC File Offset: 0x000DB4DC
		public override void OnEnter()
		{
			this.DoConvertBoolToString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x000DD2F8 File Offset: 0x000DB4F8
		public override void OnUpdate()
		{
			this.DoConvertBoolToString();
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x000DD300 File Offset: 0x000DB500
		private void DoConvertBoolToString()
		{
			this.stringVariable.Value = ((!this.boolVariable.Value) ? this.falseString.Value : this.trueString.Value);
		}

		// Token: 0x0400215A RID: 8538
		[RequiredField]
		[Tooltip("The Bool variable to test.")]
		[UIHint(UIHint.Variable)]
		public FsmBool boolVariable;

		// Token: 0x0400215B RID: 8539
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The String variable to set based on the Bool variable value.")]
		public FsmString stringVariable;

		// Token: 0x0400215C RID: 8540
		[Tooltip("String value if Bool variable is false.")]
		public FsmString falseString;

		// Token: 0x0400215D RID: 8541
		[Tooltip("String value if Bool variable is true.")]
		public FsmString trueString;

		// Token: 0x0400215E RID: 8542
		[Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
		public bool everyFrame;
	}
}
