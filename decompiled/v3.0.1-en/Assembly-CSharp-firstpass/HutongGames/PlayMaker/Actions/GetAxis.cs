using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000795 RID: 1941
	[Tooltip("Gets the value of the specified Input Axis and stores it in a Float Variable. See Unity Input Manager docs.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetAxis : FsmStateAction
	{
		// Token: 0x060034D1 RID: 13521 RVA: 0x000E2994 File Offset: 0x000E0B94
		public override void Reset()
		{
			this.axisName = string.Empty;
			this.multiplier = 1f;
			this.store = null;
			this.everyFrame = true;
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x000E29D0 File Offset: 0x000E0BD0
		public override void OnEnter()
		{
			this.DoGetAxis();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x000E29EC File Offset: 0x000E0BEC
		public override void OnUpdate()
		{
			this.DoGetAxis();
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x000E29F4 File Offset: 0x000E0BF4
		private void DoGetAxis()
		{
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.store.Value = num;
		}

		// Token: 0x04002312 RID: 8978
		[RequiredField]
		[Tooltip("The name of the axis. Set in the Unity Input Manager.")]
		public FsmString axisName;

		// Token: 0x04002313 RID: 8979
		[Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range.")]
		public FsmFloat multiplier;

		// Token: 0x04002314 RID: 8980
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a float variable.")]
		[RequiredField]
		public FsmFloat store;

		// Token: 0x04002315 RID: 8981
		[Tooltip("Repeat every frame. Typically this would be set to True.")]
		public bool everyFrame;
	}
}
