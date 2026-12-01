using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200084E RID: 2126
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Resets all Input. After ResetInputAxes all axes return to 0 and all buttons return to 0 for one frame")]
	public class ResetInputAxes : FsmStateAction
	{
		// Token: 0x060037CA RID: 14282 RVA: 0x000EC45C File Offset: 0x000EA65C
		public override void Reset()
		{
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x000EC460 File Offset: 0x000EA660
		public override void OnEnter()
		{
			Input.ResetInputAxes();
			base.Finish();
		}
	}
}
