using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000819 RID: 2073
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the network OnPlayerConnected or OnPlayerDisConnected message player info.")]
	public class NetworkGetMessagePlayerProperties : FsmStateAction
	{
		// Token: 0x060036FC RID: 14076 RVA: 0x000E979C File Offset: 0x000E799C
		public override void Reset()
		{
			this.IpAddress = null;
			this.port = null;
			this.guid = null;
			this.externalIPAddress = null;
			this.externalPort = null;
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x000E97C4 File Offset: 0x000E79C4
		public override void OnEnter()
		{
			this.doGetOnPLayerConnectedProperties();
			base.Finish();
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x000E97D4 File Offset: 0x000E79D4
		private void doGetOnPLayerConnectedProperties()
		{
			NetworkPlayer player = Fsm.EventData.Player;
			Debug.Log("hello " + player.ipAddress);
			this.IpAddress.Value = player.ipAddress;
			this.port.Value = player.port;
			this.guid.Value = player.guid;
			this.externalIPAddress.Value = player.externalIP;
			this.externalPort.Value = player.externalPort;
			base.Finish();
		}

		// Token: 0x04002585 RID: 9605
		[Tooltip("Get the IP address of this connected player.")]
		[UIHint(UIHint.Variable)]
		public FsmString IpAddress;

		// Token: 0x04002586 RID: 9606
		[Tooltip("Get the port of this connected player.")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x04002587 RID: 9607
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the GUID for this connected player, used when connecting with NAT punchthrough.")]
		public FsmString guid;

		// Token: 0x04002588 RID: 9608
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the external IP address of the network interface. This will only be populated after some external connection has been made.")]
		public FsmString externalIPAddress;

		// Token: 0x04002589 RID: 9609
		[Tooltip("Get the external port of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmInt externalPort;
	}
}
