using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081F RID: 2079
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the current network time (seconds).")]
	public class NetworkGetTime : FsmStateAction
	{
		// Token: 0x06003713 RID: 14099 RVA: 0x000E9E20 File Offset: 0x000E8020
		public override void Reset()
		{
			this.time = null;
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x000E9E2C File Offset: 0x000E802C
		public override void OnEnter()
		{
			this.time.Value = (float)Network.time;
			base.Finish();
		}

		// Token: 0x040025A8 RID: 9640
		[UIHint(UIHint.Variable)]
		[Tooltip("The network time.")]
		public FsmFloat time;
	}
}
