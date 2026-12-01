using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000809 RID: 2057
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the IP address, port, update rate and dedicated server flag of the master server and store in variables.")]
	public class MasterServerGetProperties : FsmStateAction
	{
		// Token: 0x060036C0 RID: 14016 RVA: 0x000E8DB4 File Offset: 0x000E6FB4
		public override void Reset()
		{
			this.ipAddress = null;
			this.port = null;
			this.updateRate = null;
			this.dedicatedServer = null;
			this.isDedicatedServerEvent = null;
			this.isNotDedicatedServerEvent = null;
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x000E8DEC File Offset: 0x000E6FEC
		public override void OnEnter()
		{
			this.GetMasterServerProperties();
			base.Finish();
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x000E8DFC File Offset: 0x000E6FFC
		private void GetMasterServerProperties()
		{
			this.ipAddress.Value = MasterServer.ipAddress;
			this.port.Value = MasterServer.port;
			this.updateRate.Value = MasterServer.updateRate;
			bool flag = MasterServer.dedicatedServer;
			this.dedicatedServer.Value = flag;
			if (flag && this.isDedicatedServerEvent != null)
			{
				base.Fsm.Event(this.isDedicatedServerEvent);
			}
			if (!flag && this.isNotDedicatedServerEvent != null)
			{
				base.Fsm.Event(this.isNotDedicatedServerEvent);
			}
		}

		// Token: 0x0400254F RID: 9551
		[UIHint(UIHint.Variable)]
		[Tooltip("The IP address of the master server.")]
		public FsmString ipAddress;

		// Token: 0x04002550 RID: 9552
		[Tooltip("The connection port of the master server.")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x04002551 RID: 9553
		[UIHint(UIHint.Variable)]
		[Tooltip("The minimum update rate for master server host information update. Default is 60 seconds")]
		public FsmInt updateRate;

		// Token: 0x04002552 RID: 9554
		[Tooltip("Flag to report if this machine is a dedicated server.")]
		[UIHint(UIHint.Variable)]
		public FsmBool dedicatedServer;

		// Token: 0x04002553 RID: 9555
		[Tooltip("Event sent if this machine is a dedicated server")]
		public FsmEvent isDedicatedServerEvent;

		// Token: 0x04002554 RID: 9556
		[Tooltip("Event sent if this machine is not a dedicated server")]
		public FsmEvent isNotDedicatedServerEvent;
	}
}
