using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D6 RID: 2006
	[Tooltip("Gets the Height of the Screen in pixels.")]
	[ActionCategory(ActionCategory.Application)]
	public class GetScreenHeight : FsmStateAction
	{
		// Token: 0x060035E3 RID: 13795 RVA: 0x000E6080 File Offset: 0x000E4280
		public override void Reset()
		{
			this.storeScreenHeight = null;
		}

		// Token: 0x060035E4 RID: 13796 RVA: 0x000E608C File Offset: 0x000E428C
		public override void OnEnter()
		{
			this.storeScreenHeight.Value = (float)Screen.height;
			base.Finish();
		}

		// Token: 0x0400244D RID: 9293
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeScreenHeight;
	}
}
