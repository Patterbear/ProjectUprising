using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000813 RID: 2067
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get connected player properties.")]
	public class NetworkGetConnectedPlayerProperties : FsmStateAction
	{
		// Token: 0x060036E6 RID: 14054 RVA: 0x000E9408 File Offset: 0x000E7608
		public override void Reset()
		{
			this.index = null;
			this.IpAddress = null;
			this.port = null;
			this.guid = null;
			this.externalIPAddress = null;
			this.externalPort = null;
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x000E9440 File Offset: 0x000E7640
		public override void OnEnter()
		{
			this.getPlayerProperties();
			base.Finish();
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x000E9450 File Offset: 0x000E7650
		private void getPlayerProperties()
		{
			int value = this.index.Value;
			if (value < 0 || value >= Network.connections.Length)
			{
				this.LogError("Player index out of range");
				return;
			}
			NetworkPlayer networkPlayer = Network.connections[value];
			this.IpAddress.Value = networkPlayer.ipAddress;
			this.port.Value = networkPlayer.port;
			this.guid.Value = networkPlayer.guid;
			this.externalIPAddress.Value = networkPlayer.externalIP;
			this.externalPort.Value = networkPlayer.externalPort;
		}

		// Token: 0x0400256F RID: 9583
		[Tooltip("The player connection index.")]
		[RequiredField]
		public FsmInt index;

		// Token: 0x04002570 RID: 9584
		[Tooltip("Get the IP address of this player.")]
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		public FsmString IpAddress;

		// Token: 0x04002571 RID: 9585
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the port of this player.")]
		public FsmInt port;

		// Token: 0x04002572 RID: 9586
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the GUID for this player, used when connecting with NAT punchthrough.")]
		public FsmString guid;

		// Token: 0x04002573 RID: 9587
		[Tooltip("Get the external IP address of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmString externalIPAddress;

		// Token: 0x04002574 RID: 9588
		[Tooltip("Get the external port of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmInt externalPort;
	}
}
