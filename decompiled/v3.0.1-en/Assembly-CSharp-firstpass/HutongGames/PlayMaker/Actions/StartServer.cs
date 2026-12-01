using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082F RID: 2095
	[Tooltip("Start a server.")]
	[ActionCategory(ActionCategory.Network)]
	public class StartServer : FsmStateAction
	{
		// Token: 0x0600374D RID: 14157 RVA: 0x000EA6D4 File Offset: 0x000E88D4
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

		// Token: 0x0600374E RID: 14158 RVA: 0x000EA740 File Offset: 0x000E8940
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

		// Token: 0x040025D5 RID: 9685
		[RequiredField]
		[Tooltip("The number of allowed incoming connections/number of players allowed in the game.")]
		public FsmInt connections;

		// Token: 0x040025D6 RID: 9686
		[Tooltip("The port number we want to listen to.")]
		[RequiredField]
		public FsmInt listenPort;

		// Token: 0x040025D7 RID: 9687
		[Tooltip("Sets the password for the server. This must be matched in the NetworkConnect action.")]
		public FsmString incomingPassword;

		// Token: 0x040025D8 RID: 9688
		[Tooltip("Sets the NAT punchthrough functionality.")]
		public FsmBool useNAT;

		// Token: 0x040025D9 RID: 9689
		[Tooltip("Unity handles the network layer by providing secure connections if you wish to use them. \nMost games will want to use secure connections. However, they add up to 15 bytes per packet and take time to compute so you may wish to limit usage to deployed games only.")]
		public FsmBool useSecurityLayer;

		// Token: 0x040025DA RID: 9690
		[Tooltip("Run the server in the background, even if it doesn't have focus.")]
		public FsmBool runInBackground;

		// Token: 0x040025DB RID: 9691
		[ActionSection("Errors")]
		[Tooltip("Event to send in case of an error creating the server.")]
		public FsmEvent errorEvent;

		// Token: 0x040025DC RID: 9692
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the error string in a variable.")]
		public FsmString errorString;
	}
}
