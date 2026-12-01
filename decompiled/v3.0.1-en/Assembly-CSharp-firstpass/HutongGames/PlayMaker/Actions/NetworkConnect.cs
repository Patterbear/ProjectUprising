using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080F RID: 2063
	[Tooltip("Connect to a server.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkConnect : FsmStateAction
	{
		// Token: 0x060036D8 RID: 14040 RVA: 0x000E913C File Offset: 0x000E733C
		public override void Reset()
		{
			this.remoteIP = "127.0.0.1";
			this.remotePort = 25001;
			this.password = string.Empty;
			this.errorEvent = null;
			this.errorString = null;
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x000E9188 File Offset: 0x000E7388
		public override void OnEnter()
		{
			NetworkConnectionError networkConnectionError = Network.Connect(this.remoteIP.Value, this.remotePort.Value, this.password.Value);
			if (networkConnectionError != NetworkConnectionError.NoError)
			{
				this.errorString.Value = networkConnectionError.ToString();
				this.LogError(this.errorString.Value);
				base.Fsm.Event(this.errorEvent);
			}
			base.Finish();
		}

		// Token: 0x04002561 RID: 9569
		[RequiredField]
		[Tooltip("IP address of the host. Either a dotted IP address or a domain name.")]
		public FsmString remoteIP;

		// Token: 0x04002562 RID: 9570
		[RequiredField]
		[Tooltip("The port on the remote machine to connect to.")]
		public FsmInt remotePort;

		// Token: 0x04002563 RID: 9571
		[Tooltip("Optional password for the server.")]
		public FsmString password;

		// Token: 0x04002564 RID: 9572
		[ActionSection("Errors")]
		[Tooltip("Event to send in case of an error connecting to the server.")]
		public FsmEvent errorEvent;

		// Token: 0x04002565 RID: 9573
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the error string in a variable.")]
		public FsmString errorString;
	}
}
