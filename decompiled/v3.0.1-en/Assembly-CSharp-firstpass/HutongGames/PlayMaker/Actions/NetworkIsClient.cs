using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000823 RID: 2083
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Test if your peer type is client.")]
	public class NetworkIsClient : FsmStateAction
	{
		// Token: 0x0600371F RID: 14111 RVA: 0x000EA18C File Offset: 0x000E838C
		public override void Reset()
		{
			this.isClient = null;
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x000EA198 File Offset: 0x000E8398
		public override void OnEnter()
		{
			this.DoCheckIsClient();
			base.Finish();
		}

		// Token: 0x06003721 RID: 14113 RVA: 0x000EA1A8 File Offset: 0x000E83A8
		private void DoCheckIsClient()
		{
			this.isClient.Value = Network.isClient;
			if (Network.isClient && this.isClientEvent != null)
			{
				base.Fsm.Event(this.isClientEvent);
			}
			else if (!Network.isClient && this.isNotClientEvent != null)
			{
				base.Fsm.Event(this.isNotClientEvent);
			}
		}

		// Token: 0x040025BA RID: 9658
		[Tooltip("True if running as client.")]
		[UIHint(UIHint.Variable)]
		public FsmBool isClient;

		// Token: 0x040025BB RID: 9659
		[Tooltip("Event to send if running as client.")]
		public FsmEvent isClientEvent;

		// Token: 0x040025BC RID: 9660
		[Tooltip("Event to send if not running as client.")]
		public FsmEvent isNotClientEvent;
	}
}
