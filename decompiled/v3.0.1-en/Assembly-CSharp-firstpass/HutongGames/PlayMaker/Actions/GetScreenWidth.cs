using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D7 RID: 2007
	[Tooltip("Gets the Width of the Screen in pixels.")]
	[ActionCategory(ActionCategory.Application)]
	public class GetScreenWidth : FsmStateAction
	{
		// Token: 0x060035E6 RID: 13798 RVA: 0x000E60B0 File Offset: 0x000E42B0
		public override void Reset()
		{
			this.storeScreenWidth = null;
		}

		// Token: 0x060035E7 RID: 13799 RVA: 0x000E60BC File Offset: 0x000E42BC
		public override void OnEnter()
		{
			this.storeScreenWidth.Value = (float)Screen.width;
			base.Finish();
		}

		// Token: 0x0400244E RID: 9294
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeScreenWidth;
	}
}
