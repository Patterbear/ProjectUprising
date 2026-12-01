using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000702 RID: 1794
	[Tooltip("Quits the player application.")]
	[ActionCategory(ActionCategory.Application)]
	public class ApplicationQuit : FsmStateAction
	{
		// Token: 0x0600329D RID: 12957 RVA: 0x000DB0D0 File Offset: 0x000D92D0
		public override void Reset()
		{
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x000DB0D4 File Offset: 0x000D92D4
		public override void OnEnter()
		{
			Application.Quit();
			base.Finish();
		}
	}
}
