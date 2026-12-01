using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000825 RID: 2085
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Send Events based on the status of the network interface peer type: Disconneced, Server, Client, Connecting.")]
	public class NetworkPeerTypeSwitch : FsmStateAction
	{
		// Token: 0x06003727 RID: 14119 RVA: 0x000EA2B4 File Offset: 0x000E84B4
		public override void Reset()
		{
			this.isDisconnected = null;
			this.isServer = null;
			this.isClient = null;
			this.isConnecting = null;
			this.everyFrame = false;
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x000EA2DC File Offset: 0x000E84DC
		public override void OnEnter()
		{
			this.DoNetworkPeerTypeSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x000EA2F8 File Offset: 0x000E84F8
		public override void OnUpdate()
		{
			this.DoNetworkPeerTypeSwitch();
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x000EA300 File Offset: 0x000E8500
		private void DoNetworkPeerTypeSwitch()
		{
			switch (Network.peerType)
			{
			case NetworkPeerType.Disconnected:
				base.Fsm.Event(this.isDisconnected);
				break;
			case NetworkPeerType.Server:
				base.Fsm.Event(this.isServer);
				break;
			case NetworkPeerType.Client:
				base.Fsm.Event(this.isClient);
				break;
			case NetworkPeerType.Connecting:
				base.Fsm.Event(this.isConnecting);
				break;
			}
		}

		// Token: 0x040025C0 RID: 9664
		[Tooltip("Event to send if no client connection running. Server not initialized.")]
		public FsmEvent isDisconnected;

		// Token: 0x040025C1 RID: 9665
		[Tooltip("Event to send if running as server.")]
		public FsmEvent isServer;

		// Token: 0x040025C2 RID: 9666
		[Tooltip("Event to send if running as client.")]
		public FsmEvent isClient;

		// Token: 0x040025C3 RID: 9667
		[Tooltip("Event to send attempting to connect to a server.")]
		public FsmEvent isConnecting;

		// Token: 0x040025C4 RID: 9668
		[Tooltip("Repeat every frame. Useful if you're waiting for a particular network state.")]
		public bool everyFrame;
	}
}
