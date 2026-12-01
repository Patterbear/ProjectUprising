using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D2 RID: 2002
	[ActionCategory(ActionCategory.Rect)]
	[Tooltip("Get the individual fields of a Rect Variable and store them in Float Variables.")]
	public class GetRectFields : FsmStateAction
	{
		// Token: 0x060035D0 RID: 13776 RVA: 0x000E5CA8 File Offset: 0x000E3EA8
		public override void Reset()
		{
			this.rectVariable = null;
			this.storeX = null;
			this.storeY = null;
			this.storeWidth = null;
			this.storeHeight = null;
			this.everyFrame = false;
		}

		// Token: 0x060035D1 RID: 13777 RVA: 0x000E5CE0 File Offset: 0x000E3EE0
		public override void OnEnter()
		{
			this.DoGetRectFields();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035D2 RID: 13778 RVA: 0x000E5CFC File Offset: 0x000E3EFC
		public override void OnUpdate()
		{
			this.DoGetRectFields();
		}

		// Token: 0x060035D3 RID: 13779 RVA: 0x000E5D04 File Offset: 0x000E3F04
		private void DoGetRectFields()
		{
			if (this.rectVariable.IsNone)
			{
				return;
			}
			this.storeX.Value = this.rectVariable.Value.x;
			this.storeY.Value = this.rectVariable.Value.y;
			this.storeWidth.Value = this.rectVariable.Value.width;
			this.storeHeight.Value = this.rectVariable.Value.height;
		}

		// Token: 0x04002436 RID: 9270
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmRect rectVariable;

		// Token: 0x04002437 RID: 9271
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x04002438 RID: 9272
		[UIHint(UIHint.Variable)]
		public FsmFloat storeY;

		// Token: 0x04002439 RID: 9273
		[UIHint(UIHint.Variable)]
		public FsmFloat storeWidth;

		// Token: 0x0400243A RID: 9274
		[UIHint(UIHint.Variable)]
		public FsmFloat storeHeight;

		// Token: 0x0400243B RID: 9275
		public bool everyFrame;
	}
}
