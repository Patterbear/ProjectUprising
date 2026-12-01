using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000876 RID: 2166
	[Tooltip("Sets the value of a Float Variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class SetFloatValue : FsmStateAction
	{
		// Token: 0x06003881 RID: 14465 RVA: 0x000EEC24 File Offset: 0x000ECE24
		public override void Reset()
		{
			this.floatVariable = null;
			this.floatValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x000EEC3C File Offset: 0x000ECE3C
		public override void OnEnter()
		{
			this.floatVariable.Value = this.floatValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x000EEC68 File Offset: 0x000ECE68
		public override void OnUpdate()
		{
			this.floatVariable.Value = this.floatValue.Value;
		}

		// Token: 0x04002708 RID: 9992
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x04002709 RID: 9993
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x0400270A RID: 9994
		public bool everyFrame;
	}
}
