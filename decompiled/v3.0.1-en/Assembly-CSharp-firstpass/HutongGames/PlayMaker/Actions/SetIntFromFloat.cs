using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000895 RID: 2197
	[Tooltip("Sets the value of an integer variable using a float value.")]
	[ActionCategory(ActionCategory.Math)]
	public class SetIntFromFloat : FsmStateAction
	{
		// Token: 0x0600390D RID: 14605 RVA: 0x000F0598 File Offset: 0x000EE798
		public override void Reset()
		{
			this.intVariable = null;
			this.floatValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x000F05B0 File Offset: 0x000EE7B0
		public override void OnEnter()
		{
			this.intVariable.Value = (int)this.floatValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x000F05E8 File Offset: 0x000EE7E8
		public override void OnUpdate()
		{
			this.intVariable.Value = (int)this.floatValue.Value;
		}

		// Token: 0x04002795 RID: 10133
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt intVariable;

		// Token: 0x04002796 RID: 10134
		public FsmFloat floatValue;

		// Token: 0x04002797 RID: 10135
		public bool everyFrame;
	}
}
