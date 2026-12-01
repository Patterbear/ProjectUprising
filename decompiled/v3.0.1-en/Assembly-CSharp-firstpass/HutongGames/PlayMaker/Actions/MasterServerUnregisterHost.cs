using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080D RID: 2061
	[Tooltip("Unregister this server from the master server.\n\nDoes nothing if the server is not registered or has already unregistered.")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerUnregisterHost : FsmStateAction
	{
		// Token: 0x060036D2 RID: 14034 RVA: 0x000E9008 File Offset: 0x000E7208
		public override void OnEnter()
		{
			MasterServer.UnregisterHost();
			base.Finish();
		}
	}
}
