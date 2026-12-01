using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086E RID: 2158
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Sets the value of a Bool Variable.")]
	public class SetBoolValue : FsmStateAction
	{
		// Token: 0x0600385E RID: 14430 RVA: 0x000EE5AC File Offset: 0x000EC7AC
		public override void Reset()
		{
			this.boolVariable = null;
			this.boolValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x000EE5C4 File Offset: 0x000EC7C4
		public override void OnEnter()
		{
			this.boolVariable.Value = this.boolValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x000EE5F0 File Offset: 0x000EC7F0
		public override void OnUpdate()
		{
			this.boolVariable.Value = this.boolValue.Value;
		}

		// Token: 0x040026E5 RID: 9957
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool boolVariable;

		// Token: 0x040026E6 RID: 9958
		[RequiredField]
		public FsmBool boolValue;

		// Token: 0x040026E7 RID: 9959
		public bool everyFrame;
	}
}
