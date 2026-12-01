using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081B RID: 2075
	[Tooltip("Get the network OnDisconnectedFromServer.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetNetworkDisconnectionInfos : FsmStateAction
	{
		// Token: 0x06003703 RID: 14083 RVA: 0x000E9898 File Offset: 0x000E7A98
		public override void Reset()
		{
			this.disconnectionLabel = null;
			this.lostConnectionEvent = null;
			this.disConnectedEvent = null;
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x000E98B0 File Offset: 0x000E7AB0
		public override void OnEnter()
		{
			this.doGetNetworkDisconnectionInfo();
			base.Finish();
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x000E98C0 File Offset: 0x000E7AC0
		private void doGetNetworkDisconnectionInfo()
		{
			NetworkDisconnection disconnectionInfo = Fsm.EventData.DisconnectionInfo;
			this.disconnectionLabel.Value = disconnectionInfo.ToString();
			NetworkDisconnection networkDisconnection = disconnectionInfo;
			if (networkDisconnection != NetworkDisconnection.Disconnected)
			{
				if (networkDisconnection == NetworkDisconnection.LostConnection)
				{
					if (this.lostConnectionEvent != null)
					{
						base.Fsm.Event(this.lostConnectionEvent);
					}
				}
			}
			else if (this.disConnectedEvent != null)
			{
				base.Fsm.Event(this.disConnectedEvent);
			}
		}

		// Token: 0x0400258B RID: 9611
		[UIHint(UIHint.Variable)]
		[Tooltip("Disconnection label")]
		public FsmString disconnectionLabel;

		// Token: 0x0400258C RID: 9612
		[Tooltip("The connection to the system has been lost, no reliable packets could be delivered.")]
		public FsmEvent lostConnectionEvent;

		// Token: 0x0400258D RID: 9613
		[Tooltip("The connection to the system has been closed.")]
		public FsmEvent disConnectedEvent;
	}
}
