using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000896 RID: 2198
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Sets the value of an Integer Variable.")]
	public class SetIntValue : FsmStateAction
	{
		// Token: 0x06003911 RID: 14609 RVA: 0x000F060C File Offset: 0x000EE80C
		public override void Reset()
		{
			this.intVariable = null;
			this.intValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x000F0624 File Offset: 0x000EE824
		public override void OnEnter()
		{
			this.intVariable.Value = this.intValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x000F0650 File Offset: 0x000EE850
		public override void OnUpdate()
		{
			this.intVariable.Value = this.intValue.Value;
		}

		// Token: 0x04002798 RID: 10136
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt intVariable;

		// Token: 0x04002799 RID: 10137
		[RequiredField]
		public FsmInt intValue;

		// Token: 0x0400279A RID: 10138
		public bool everyFrame;
	}
}
