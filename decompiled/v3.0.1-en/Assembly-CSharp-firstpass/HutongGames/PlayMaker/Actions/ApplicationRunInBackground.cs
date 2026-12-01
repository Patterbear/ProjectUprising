using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000703 RID: 1795
	[ActionCategory(ActionCategory.Application)]
	[Tooltip("Sets if the Application should play in the background. Useful for servers or testing network games on one machine.")]
	public class ApplicationRunInBackground : FsmStateAction
	{
		// Token: 0x060032A0 RID: 12960 RVA: 0x000DB0EC File Offset: 0x000D92EC
		public override void Reset()
		{
			this.runInBackground = true;
		}

		// Token: 0x060032A1 RID: 12961 RVA: 0x000DB0FC File Offset: 0x000D92FC
		public override void OnEnter()
		{
			Application.runInBackground = this.runInBackground.Value;
			base.Finish();
		}

		// Token: 0x040020C1 RID: 8385
		public FsmBool runInBackground;
	}
}
