using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F0 RID: 2032
	[Tooltip("Clamp the value of an Integer Variable to a Min/Max range.")]
	[ActionCategory(ActionCategory.Math)]
	public class IntClamp : FsmStateAction
	{
		// Token: 0x06003652 RID: 13906 RVA: 0x000E7230 File Offset: 0x000E5430
		public override void Reset()
		{
			this.intVariable = null;
			this.minValue = null;
			this.maxValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x000E7250 File Offset: 0x000E5450
		public override void OnEnter()
		{
			this.DoClamp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x000E726C File Offset: 0x000E546C
		public override void OnUpdate()
		{
			this.DoClamp();
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x000E7274 File Offset: 0x000E5474
		private void DoClamp()
		{
			this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
		}

		// Token: 0x040024AF RID: 9391
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040024B0 RID: 9392
		[RequiredField]
		public FsmInt minValue;

		// Token: 0x040024B1 RID: 9393
		[RequiredField]
		public FsmInt maxValue;

		// Token: 0x040024B2 RID: 9394
		public bool everyFrame;
	}
}
