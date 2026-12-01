using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000758 RID: 1880
	[Tooltip("Multiplies one Float by another.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatMultiply : FsmStateAction
	{
		// Token: 0x060033FB RID: 13307 RVA: 0x000DF898 File Offset: 0x000DDA98
		public override void Reset()
		{
			this.floatVariable = null;
			this.multiplyBy = null;
			this.everyFrame = false;
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x000DF8B0 File Offset: 0x000DDAB0
		public override void OnEnter()
		{
			this.floatVariable.Value *= this.multiplyBy.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x000DF8EC File Offset: 0x000DDAEC
		public override void OnUpdate()
		{
			this.floatVariable.Value *= this.multiplyBy.Value;
		}

		// Token: 0x04002217 RID: 8727
		[RequiredField]
		[Tooltip("The float variable to multiply.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x04002218 RID: 8728
		[RequiredField]
		[Tooltip("Multiply the float variable by this value.")]
		public FsmFloat multiplyBy;

		// Token: 0x04002219 RID: 8729
		[Tooltip("Repeat every frame. Useful if the variables are changing.")]
		public bool everyFrame;
	}
}
