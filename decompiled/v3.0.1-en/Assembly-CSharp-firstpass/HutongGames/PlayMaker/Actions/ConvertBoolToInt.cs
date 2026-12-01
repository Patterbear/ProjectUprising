using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000722 RID: 1826
	[Tooltip("Converts a Bool value to an Integer value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertBoolToInt : FsmStateAction
	{
		// Token: 0x06003328 RID: 13096 RVA: 0x000DD204 File Offset: 0x000DB404
		public override void Reset()
		{
			this.boolVariable = null;
			this.intVariable = null;
			this.falseValue = 0;
			this.trueValue = 1;
			this.everyFrame = false;
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x000DD234 File Offset: 0x000DB434
		public override void OnEnter()
		{
			this.DoConvertBoolToInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x000DD250 File Offset: 0x000DB450
		public override void OnUpdate()
		{
			this.DoConvertBoolToInt();
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x000DD258 File Offset: 0x000DB458
		private void DoConvertBoolToInt()
		{
			this.intVariable.Value = ((!this.boolVariable.Value) ? this.falseValue.Value : this.trueValue.Value);
		}

		// Token: 0x04002155 RID: 8533
		[RequiredField]
		[Tooltip("The Bool variable to test.")]
		[UIHint(UIHint.Variable)]
		public FsmBool boolVariable;

		// Token: 0x04002156 RID: 8534
		[RequiredField]
		[Tooltip("The Integer variable to set based on the Bool variable value.")]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x04002157 RID: 8535
		[Tooltip("Integer value if Bool variable is false.")]
		public FsmInt falseValue;

		// Token: 0x04002158 RID: 8536
		[Tooltip("Integer value if Bool variable is false.")]
		public FsmInt trueValue;

		// Token: 0x04002159 RID: 8537
		[Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
		public bool everyFrame;
	}
}
