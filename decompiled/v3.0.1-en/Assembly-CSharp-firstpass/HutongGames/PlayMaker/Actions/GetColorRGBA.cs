using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079F RID: 1951
	[ActionCategory(ActionCategory.Color)]
	[Tooltip("Get the RGBA channels of a Color Variable and store them in Float Variables.")]
	public class GetColorRGBA : FsmStateAction
	{
		// Token: 0x060034F5 RID: 13557 RVA: 0x000E3244 File Offset: 0x000E1444
		public override void Reset()
		{
			this.color = null;
			this.storeRed = null;
			this.storeGreen = null;
			this.storeBlue = null;
			this.storeAlpha = null;
			this.everyFrame = false;
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x000E327C File Offset: 0x000E147C
		public override void OnEnter()
		{
			this.DoGetColorRGBA();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x000E3298 File Offset: 0x000E1498
		public override void OnUpdate()
		{
			this.DoGetColorRGBA();
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x000E32A0 File Offset: 0x000E14A0
		private void DoGetColorRGBA()
		{
			if (this.color.IsNone)
			{
				return;
			}
			this.storeRed.Value = this.color.Value.r;
			this.storeGreen.Value = this.color.Value.g;
			this.storeBlue.Value = this.color.Value.b;
			this.storeAlpha.Value = this.color.Value.a;
		}

		// Token: 0x04002339 RID: 9017
		[RequiredField]
		[Tooltip("The Color variable.")]
		[UIHint(UIHint.Variable)]
		public FsmColor color;

		// Token: 0x0400233A RID: 9018
		[Tooltip("Store the red channel in a float variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeRed;

		// Token: 0x0400233B RID: 9019
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the green channel in a float variable.")]
		public FsmFloat storeGreen;

		// Token: 0x0400233C RID: 9020
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the blue channel in a float variable.")]
		public FsmFloat storeBlue;

		// Token: 0x0400233D RID: 9021
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the alpha channel in a float variable.")]
		public FsmFloat storeAlpha;

		// Token: 0x0400233E RID: 9022
		[Tooltip("Repeat every frame. Useful if the color variable is changing.")]
		public bool everyFrame;
	}
}
