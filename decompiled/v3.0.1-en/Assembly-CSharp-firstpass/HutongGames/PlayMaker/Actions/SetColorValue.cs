using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000872 RID: 2162
	[ActionCategory(ActionCategory.Color)]
	[Tooltip("Sets the value of a Color Variable.")]
	public class SetColorValue : FsmStateAction
	{
		// Token: 0x06003871 RID: 14449 RVA: 0x000EE8E0 File Offset: 0x000ECAE0
		public override void Reset()
		{
			this.colorVariable = null;
			this.color = null;
			this.everyFrame = false;
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000EE8F8 File Offset: 0x000ECAF8
		public override void OnEnter()
		{
			this.DoSetColorValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000EE914 File Offset: 0x000ECB14
		public override void OnUpdate()
		{
			this.DoSetColorValue();
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000EE91C File Offset: 0x000ECB1C
		private void DoSetColorValue()
		{
			if (this.colorVariable != null)
			{
				this.colorVariable.Value = this.color.Value;
			}
		}

		// Token: 0x040026F5 RID: 9973
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor colorVariable;

		// Token: 0x040026F6 RID: 9974
		[RequiredField]
		public FsmColor color;

		// Token: 0x040026F7 RID: 9975
		public bool everyFrame;
	}
}
