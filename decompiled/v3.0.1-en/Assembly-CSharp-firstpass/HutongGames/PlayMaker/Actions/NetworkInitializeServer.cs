using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000821 RID: 2081
	[Tooltip("Launch a server.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkInitializeServer : FsmStateAction
	{
		// Token: 0x06003719 RID: 14105 RVA: 0x000E9EE0 File Offset: 0x000E80E0
		public override void Reset()
		{
			this.connections = 32;
			this.listenPort = 25001;
			this.incomingPassword = string.Empty;
			this.errorEvent = null;
			this.errorString = null;
			this.useNAT = false;
			this.useSecurityLayer = false;
			this.runInBackground = true;
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x000E9F4C File Offset: 0x000E814C
		public override void OnEnter()
		{
			Network.incomingPassword = this.incomingPassword.Value;
			if (this.useSecurityLayer.Value)
			{
				Network.InitializeSecurity();
			}
			if (this.runInBackground.Value)
			{
				Application.runInBackground = true;
			}
			NetworkConnectionError networkConnectionError = Network.InitializeServer(this.connections.Value, this.listenPort.Value, this.useNAT.Value);
			if (networkConnectionError != NetworkConnectionError.NoError)
			{
				this.errorString.Value = networkConnectionError.ToString();
				this.LogError(this.errorString.Value);
				base.Fsm.Event(this.errorEvent);
			}
			base.Finish();
		}

		// Token: 0x040025AC RID: 9644
		[RequiredField]
		[Tooltip("The number of allowed incoming connections/number of players allowed in the game.")]
		public FsmInt connections;

		// Token: 0x040025AD RID: 9645
		[Tooltip("The port number we want to listen to.")]
		[RequiredField]
		public FsmInt listenPort;

		// Token: 0x040025AE RID: 9646
		[Tooltip("Sets the password for the server. This must be matched in the NetworkConnect action.")]
		public FsmString incomingPassword;

		// Token: 0x040025AF RID: 9647
		[Tooltip("Sets the NAT punchthrough functionality.")]
		public FsmBool useNAT;

		// Token: 0x040025B0 RID: 9648
		[Tooltip("Unity handles the network layer by providing secure connections if you wish to use them. \nMost games will want to use secure connections. However, they add up to 15 bytes per packet and take time to compute so you may wish to limit usage to deployed games only.")]
		public FsmBool useSecurityLayer;

		// Token: 0x040025B1 RID: 9649
		[Tooltip("Run the server in the background, even if it doesn't have focus.")]
		public FsmBool runInBackground;

		// Token: 0x040025B2 RID: 9650
		[Tooltip("Event to send in case of an error creating the server.")]
		[ActionSection("Errors")]
		public FsmEvent errorEvent;

		// Token: 0x040025B3 RID: 9651
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the error string in a variable.")]
		public FsmString errorString;
	}
}
