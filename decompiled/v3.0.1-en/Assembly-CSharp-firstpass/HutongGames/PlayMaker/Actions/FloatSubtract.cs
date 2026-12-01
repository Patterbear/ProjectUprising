using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075C RID: 1884
	[Tooltip("Subtracts a value from a Float Variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatSubtract : FsmStateAction
	{
		// Token: 0x0600340A RID: 13322 RVA: 0x000DFAF8 File Offset: 0x000DDCF8
		public override void Reset()
		{
			this.floatVariable = null;
			this.subtract = null;
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x000DFB18 File Offset: 0x000DDD18
		public override void OnEnter()
		{
			this.DoFloatSubtract();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600340C RID: 13324 RVA: 0x000DFB34 File Offset: 0x000DDD34
		public override void OnUpdate()
		{
			this.DoFloatSubtract();
		}

		// Token: 0x0600340D RID: 13325 RVA: 0x000DFB3C File Offset: 0x000DDD3C
		private void DoFloatSubtract()
		{
			if (!this.perSecond)
			{
				this.floatVariable.Value -= this.subtract.Value;
			}
			else
			{
				this.floatVariable.Value -= this.subtract.Value * Time.deltaTime;
			}
		}

		// Token: 0x0400222A RID: 8746
		[RequiredField]
		[Tooltip("The float variable to subtract from.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x0400222B RID: 8747
		[RequiredField]
		[Tooltip("Value to subtract from the float variable.")]
		public FsmFloat subtract;

		// Token: 0x0400222C RID: 8748
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x0400222D RID: 8749
		[Tooltip("Used with Every Frame. Adds the value over one second to make the operation frame rate independent.")]
		public bool perSecond;
	}
}
