using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000721 RID: 1825
	[Tooltip("Converts a Bool value to a Float value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertBoolToFloat : FsmStateAction
	{
		// Token: 0x06003323 RID: 13091 RVA: 0x000DD15C File Offset: 0x000DB35C
		public override void Reset()
		{
			this.boolVariable = null;
			this.floatVariable = null;
			this.falseValue = 0f;
			this.trueValue = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x000DD194 File Offset: 0x000DB394
		public override void OnEnter()
		{
			this.DoConvertBoolToFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x000DD1B0 File Offset: 0x000DB3B0
		public override void OnUpdate()
		{
			this.DoConvertBoolToFloat();
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x000DD1B8 File Offset: 0x000DB3B8
		private void DoConvertBoolToFloat()
		{
			this.floatVariable.Value = ((!this.boolVariable.Value) ? this.falseValue.Value : this.trueValue.Value);
		}

		// Token: 0x04002150 RID: 8528
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The Bool variable to test.")]
		public FsmBool boolVariable;

		// Token: 0x04002151 RID: 8529
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Float variable to set based on the Bool variable value.")]
		public FsmFloat floatVariable;

		// Token: 0x04002152 RID: 8530
		[Tooltip("Float value if Bool variable is false.")]
		public FsmFloat falseValue;

		// Token: 0x04002153 RID: 8531
		[Tooltip("Float value if Bool variable is true.")]
		public FsmFloat trueValue;

		// Token: 0x04002154 RID: 8532
		[Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
		public bool everyFrame;
	}
}
