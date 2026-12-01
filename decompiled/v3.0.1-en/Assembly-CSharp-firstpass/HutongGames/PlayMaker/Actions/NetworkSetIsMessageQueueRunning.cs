using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000826 RID: 2086
	[Tooltip("Enable or disable the processing of network messages.\n\nIf this is disabled no RPC call execution or network view synchronization takes place.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkSetIsMessageQueueRunning : FsmStateAction
	{
		// Token: 0x0600372C RID: 14124 RVA: 0x000EA390 File Offset: 0x000E8590
		public override void Reset()
		{
			this.isMessageQueueRunning = null;
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x000EA39C File Offset: 0x000E859C
		public override void OnEnter()
		{
			Network.isMessageQueueRunning = this.isMessageQueueRunning.Value;
			base.Finish();
		}

		// Token: 0x040025C5 RID: 9669
		[Tooltip("Is Message Queue Running. If this is disabled no RPC call execution or network view synchronization takes place")]
		public FsmBool isMessageQueueRunning;
	}
}
