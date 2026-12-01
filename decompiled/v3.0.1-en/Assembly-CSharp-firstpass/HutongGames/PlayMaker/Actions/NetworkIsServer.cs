using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000824 RID: 2084
	[Tooltip("Test if your peer type is server.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkIsServer : FsmStateAction
	{
		// Token: 0x06003723 RID: 14115 RVA: 0x000EA220 File Offset: 0x000E8420
		public override void Reset()
		{
			this.isServer = null;
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x000EA22C File Offset: 0x000E842C
		public override void OnEnter()
		{
			this.DoCheckIsServer();
			base.Finish();
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x000EA23C File Offset: 0x000E843C
		private void DoCheckIsServer()
		{
			this.isServer.Value = Network.isServer;
			if (Network.isServer && this.isServerEvent != null)
			{
				base.Fsm.Event(this.isServerEvent);
			}
			else if (!Network.isServer && this.isNotServerEvent != null)
			{
				base.Fsm.Event(this.isNotServerEvent);
			}
		}

		// Token: 0x040025BD RID: 9661
		[UIHint(UIHint.Variable)]
		[Tooltip("True if running as server.")]
		public FsmBool isServer;

		// Token: 0x040025BE RID: 9662
		[Tooltip("Event to send if running as server.")]
		public FsmEvent isServerEvent;

		// Token: 0x040025BF RID: 9663
		[Tooltip("Event to send if not running as server.")]
		public FsmEvent isNotServerEvent;
	}
}
