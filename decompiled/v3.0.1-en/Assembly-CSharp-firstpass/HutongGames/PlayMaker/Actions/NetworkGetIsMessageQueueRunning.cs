using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000815 RID: 2069
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get if network messages are enabled or disabled.\n\nIf disabled no RPC call execution or network view synchronization takes place")]
	public class NetworkGetIsMessageQueueRunning : FsmStateAction
	{
		// Token: 0x060036EE RID: 14062 RVA: 0x000E9550 File Offset: 0x000E7750
		public override void Reset()
		{
			this.result = null;
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x000E955C File Offset: 0x000E775C
		public override void OnEnter()
		{
			this.result.Value = Network.isMessageQueueRunning;
			base.Finish();
		}

		// Token: 0x04002577 RID: 9591
		[UIHint(UIHint.Variable)]
		[Tooltip("Is Message Queue Running. If this is disabled no RPC call execution or network view synchronization takes place")]
		public FsmBool result;
	}
}
