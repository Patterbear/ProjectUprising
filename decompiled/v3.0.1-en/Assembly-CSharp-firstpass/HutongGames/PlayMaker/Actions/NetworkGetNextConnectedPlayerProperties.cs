using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081D RID: 2077
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the next connected player properties. \nEach time this action is called it gets the next child of a GameObject.This lets you quickly loop through all the connected player to perform actions on them.")]
	public class NetworkGetNextConnectedPlayerProperties : FsmStateAction
	{
		// Token: 0x0600370B RID: 14091 RVA: 0x000E9C78 File Offset: 0x000E7E78
		public override void Reset()
		{
			this.finishedEvent = null;
			this.loopEvent = null;
			this.index = null;
			this.IpAddress = null;
			this.port = null;
			this.guid = null;
			this.externalIPAddress = null;
			this.externalPort = null;
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x000E9CC0 File Offset: 0x000E7EC0
		public override void OnEnter()
		{
			this.DoGetNextPlayerProperties();
			base.Finish();
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x000E9CD0 File Offset: 0x000E7ED0
		private void DoGetNextPlayerProperties()
		{
			if (this.nextItemIndex >= Network.connections.Length)
			{
				base.Fsm.Event(this.finishedEvent);
				this.nextItemIndex = 0;
				return;
			}
			NetworkPlayer networkPlayer = Network.connections[this.nextItemIndex];
			this.index.Value = this.nextItemIndex;
			this.IpAddress.Value = networkPlayer.ipAddress;
			this.port.Value = networkPlayer.port;
			this.guid.Value = networkPlayer.guid;
			this.externalIPAddress.Value = networkPlayer.externalIP;
			this.externalPort.Value = networkPlayer.externalPort;
			if (this.nextItemIndex >= Network.connections.Length)
			{
				base.Fsm.Event(this.finishedEvent);
				this.nextItemIndex = 0;
				return;
			}
			this.nextItemIndex++;
			if (this.loopEvent != null)
			{
				base.Fsm.Event(this.loopEvent);
			}
		}

		// Token: 0x0400259E RID: 9630
		[Tooltip("Event to send for looping.")]
		[ActionSection("Set up")]
		public FsmEvent loopEvent;

		// Token: 0x0400259F RID: 9631
		[Tooltip("Event to send when there are no more children.")]
		public FsmEvent finishedEvent;

		// Token: 0x040025A0 RID: 9632
		[Tooltip("The player connection index.")]
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		public FsmInt index;

		// Token: 0x040025A1 RID: 9633
		[Tooltip("Get the IP address of this player.")]
		[UIHint(UIHint.Variable)]
		public FsmString IpAddress;

		// Token: 0x040025A2 RID: 9634
		[Tooltip("Get the port of this player.")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x040025A3 RID: 9635
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the GUID for this player, used when connecting with NAT punchthrough.")]
		public FsmString guid;

		// Token: 0x040025A4 RID: 9636
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the external IP address of the network interface. This will only be populated after some external connection has been made.")]
		public FsmString externalIPAddress;

		// Token: 0x040025A5 RID: 9637
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the external port of the network interface. This will only be populated after some external connection has been made.")]
		public FsmInt externalPort;

		// Token: 0x040025A6 RID: 9638
		private int nextItemIndex;
	}
}
