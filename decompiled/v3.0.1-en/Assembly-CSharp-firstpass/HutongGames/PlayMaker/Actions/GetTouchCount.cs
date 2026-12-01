using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E2 RID: 2018
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Gets the number of Touches.")]
	public class GetTouchCount : FsmStateAction
	{
		// Token: 0x06003613 RID: 13843 RVA: 0x000E6704 File Offset: 0x000E4904
		public override void Reset()
		{
			this.storeCount = null;
			this.everyFrame = false;
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x000E6714 File Offset: 0x000E4914
		public override void OnEnter()
		{
			this.DoGetTouchCount();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x000E6730 File Offset: 0x000E4930
		public override void OnUpdate()
		{
			this.DoGetTouchCount();
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x000E6738 File Offset: 0x000E4938
		private void DoGetTouchCount()
		{
			this.storeCount.Value = Input.touchCount;
		}

		// Token: 0x04002476 RID: 9334
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt storeCount;

		// Token: 0x04002477 RID: 9335
		public bool everyFrame;
	}
}
