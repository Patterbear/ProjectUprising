using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000720 RID: 1824
	[ActionCategory(ActionCategory.Convert)]
	[Tooltip("Converts a Bool value to a Color.")]
	public class ConvertBoolToColor : FsmStateAction
	{
		// Token: 0x0600331E RID: 13086 RVA: 0x000DD0B4 File Offset: 0x000DB2B4
		public override void Reset()
		{
			this.boolVariable = null;
			this.colorVariable = null;
			this.falseColor = Color.black;
			this.trueColor = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x000DD0EC File Offset: 0x000DB2EC
		public override void OnEnter()
		{
			this.DoConvertBoolToColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x000DD108 File Offset: 0x000DB308
		public override void OnUpdate()
		{
			this.DoConvertBoolToColor();
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x000DD110 File Offset: 0x000DB310
		private void DoConvertBoolToColor()
		{
			this.colorVariable.Value = ((!this.boolVariable.Value) ? this.falseColor.Value : this.trueColor.Value);
		}

		// Token: 0x0400214B RID: 8523
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variable to test.")]
		public FsmBool boolVariable;

		// Token: 0x0400214C RID: 8524
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Color variable to set based on the bool variable value.")]
		public FsmColor colorVariable;

		// Token: 0x0400214D RID: 8525
		[Tooltip("Color if Bool variable is false.")]
		public FsmColor falseColor;

		// Token: 0x0400214E RID: 8526
		[Tooltip("Color if Bool variable is true.")]
		public FsmColor trueColor;

		// Token: 0x0400214F RID: 8527
		[Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
		public bool everyFrame;
	}
}
