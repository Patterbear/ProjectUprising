using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B0 RID: 2224
	[ActionCategory(ActionCategory.Rect)]
	[Tooltip("Sets the value of a Rect Variable.")]
	public class SetRectValue : FsmStateAction
	{
		// Token: 0x0600397E RID: 14718 RVA: 0x000F1BAC File Offset: 0x000EFDAC
		public override void Reset()
		{
			this.rectVariable = null;
			this.rectValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x000F1BC4 File Offset: 0x000EFDC4
		public override void OnEnter()
		{
			this.rectVariable.Value = this.rectValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x000F1BF0 File Offset: 0x000EFDF0
		public override void OnUpdate()
		{
			this.rectVariable.Value = this.rectValue.Value;
		}

		// Token: 0x040027EE RID: 10222
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmRect rectVariable;

		// Token: 0x040027EF RID: 10223
		[RequiredField]
		public FsmRect rectValue;

		// Token: 0x040027F0 RID: 10224
		public bool everyFrame;
	}
}
