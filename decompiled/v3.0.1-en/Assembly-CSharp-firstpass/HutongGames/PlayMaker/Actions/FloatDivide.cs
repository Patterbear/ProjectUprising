using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000756 RID: 1878
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Divides one Float by another.")]
	public class FloatDivide : FsmStateAction
	{
		// Token: 0x060033F3 RID: 13299 RVA: 0x000DF688 File Offset: 0x000DD888
		public override void Reset()
		{
			this.floatVariable = null;
			this.divideBy = null;
			this.everyFrame = false;
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000DF6A0 File Offset: 0x000DD8A0
		public override void OnEnter()
		{
			this.floatVariable.Value /= this.divideBy.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x000DF6DC File Offset: 0x000DD8DC
		public override void OnUpdate()
		{
			this.floatVariable.Value /= this.divideBy.Value;
		}

		// Token: 0x0400220B RID: 8715
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The float variable to divide.")]
		public FsmFloat floatVariable;

		// Token: 0x0400220C RID: 8716
		[RequiredField]
		[Tooltip("Divide the float variable by this value.")]
		public FsmFloat divideBy;

		// Token: 0x0400220D RID: 8717
		[Tooltip("Repeate every frame. Useful if the variables are changing.")]
		public bool everyFrame;
	}
}
