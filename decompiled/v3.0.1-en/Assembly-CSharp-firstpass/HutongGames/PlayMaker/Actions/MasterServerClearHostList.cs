using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000805 RID: 2053
	[Tooltip("Clear the host list which was received by MasterServer Request Host List")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerClearHostList : FsmStateAction
	{
		// Token: 0x060036B4 RID: 14004 RVA: 0x000E8A20 File Offset: 0x000E6C20
		public override void OnEnter()
		{
			MasterServer.ClearHostList();
			base.Finish();
		}
	}
}
