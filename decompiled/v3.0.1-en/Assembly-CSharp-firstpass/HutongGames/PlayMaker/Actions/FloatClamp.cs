using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000754 RID: 1876
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Clamps the value of Float Variable to a Min/Max range.")]
	public class FloatClamp : FsmStateAction
	{
		// Token: 0x060033E8 RID: 13288 RVA: 0x000DF490 File Offset: 0x000DD690
		public override void Reset()
		{
			this.floatVariable = null;
			this.minValue = null;
			this.maxValue = null;
			this.everyFrame = false;
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x000DF4B0 File Offset: 0x000DD6B0
		public override void OnEnter()
		{
			this.DoClamp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000DF4CC File Offset: 0x000DD6CC
		public override void OnUpdate()
		{
			this.DoClamp();
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x000DF4D4 File Offset: 0x000DD6D4
		private void DoClamp()
		{
			this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
		}

		// Token: 0x04002200 RID: 8704
		[Tooltip("Float variable to clamp.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x04002201 RID: 8705
		[Tooltip("The minimum value.")]
		[RequiredField]
		public FsmFloat minValue;

		// Token: 0x04002202 RID: 8706
		[Tooltip("The maximum value.")]
		[RequiredField]
		public FsmFloat maxValue;

		// Token: 0x04002203 RID: 8707
		[Tooltip("Repeate every frame. Useful if the float variable is changing.")]
		public bool everyFrame;
	}
}
