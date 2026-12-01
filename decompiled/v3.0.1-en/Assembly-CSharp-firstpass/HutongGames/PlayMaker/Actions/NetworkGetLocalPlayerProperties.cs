using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000817 RID: 2071
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the local network player properties")]
	public class NetworkGetLocalPlayerProperties : FsmStateAction
	{
		// Token: 0x060036F6 RID: 14070 RVA: 0x000E96B4 File Offset: 0x000E78B4
		public override void Reset()
		{
			this.IpAddress = null;
			this.port = null;
			this.guid = null;
			this.externalIPAddress = null;
			this.externalPort = null;
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x000E96DC File Offset: 0x000E78DC
		public override void OnEnter()
		{
			this.IpAddress.Value = Network.player.ipAddress;
			this.port.Value = Network.player.port;
			this.guid.Value = Network.player.guid;
			this.externalIPAddress.Value = Network.player.externalIP;
			this.externalPort.Value = Network.player.externalPort;
			base.Finish();
		}

		// Token: 0x0400257F RID: 9599
		[UIHint(UIHint.Variable)]
		[Tooltip("The IP address of this player.")]
		public FsmString IpAddress;

		// Token: 0x04002580 RID: 9600
		[Tooltip("The port of this player.")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x04002581 RID: 9601
		[Tooltip("The GUID for this player, used when connecting with NAT punchthrough.")]
		[UIHint(UIHint.Variable)]
		public FsmString guid;

		// Token: 0x04002582 RID: 9602
		[Tooltip("The external IP address of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmString externalIPAddress;

		// Token: 0x04002583 RID: 9603
		[UIHint(UIHint.Variable)]
		[Tooltip("Returns the external port of the network interface. This will only be populated after some external connection has been made.")]
		public FsmInt externalPort;
	}
}
