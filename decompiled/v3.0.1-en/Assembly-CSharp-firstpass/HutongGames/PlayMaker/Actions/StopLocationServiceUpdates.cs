using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C4 RID: 2244
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Stops location service updates. This could be useful for saving battery life.")]
	public class StopLocationServiceUpdates : FsmStateAction
	{
		// Token: 0x060039DD RID: 14813 RVA: 0x000F35FC File Offset: 0x000F17FC
		public override void Reset()
		{
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x000F3600 File Offset: 0x000F1800
		public override void OnEnter()
		{
			base.Finish();
		}
	}
}
