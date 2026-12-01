using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000811 RID: 2065
	[Tooltip("Disconnect from the server.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkDisconnect : FsmStateAction
	{
		// Token: 0x060036DF RID: 14047 RVA: 0x000E92A8 File Offset: 0x000E74A8
		public override void OnEnter()
		{
			Network.Disconnect();
			base.Finish();
		}
	}
}
