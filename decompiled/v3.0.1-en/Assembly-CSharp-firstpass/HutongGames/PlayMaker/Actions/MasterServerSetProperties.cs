using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080C RID: 2060
	[Tooltip("Set the IP address, port, update rate and dedicated server flag of the master server.")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerSetProperties : FsmStateAction
	{
		// Token: 0x060036CE RID: 14030 RVA: 0x000E8F64 File Offset: 0x000E7164
		public override void Reset()
		{
			this.ipAddress = "127.0.0.1";
			this.port = 10002;
			this.updateRate = 60;
			this.dedicatedServer = false;
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x000E8FA0 File Offset: 0x000E71A0
		public override void OnEnter()
		{
			this.SetMasterServerProperties();
			base.Finish();
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x000E8FB0 File Offset: 0x000E71B0
		private void SetMasterServerProperties()
		{
			MasterServer.ipAddress = this.ipAddress.Value;
			MasterServer.port = this.port.Value;
			MasterServer.updateRate = this.updateRate.Value;
			MasterServer.dedicatedServer = this.dedicatedServer.Value;
		}

		// Token: 0x0400255A RID: 9562
		[Tooltip("Set the IP address of the master server.")]
		public FsmString ipAddress;

		// Token: 0x0400255B RID: 9563
		[Tooltip("Set the connection port of the master server.")]
		public FsmInt port;

		// Token: 0x0400255C RID: 9564
		[Tooltip("Set the minimum update rate for master server host information update. Default is 60 seconds.")]
		public FsmInt updateRate;

		// Token: 0x0400255D RID: 9565
		[Tooltip("Set if this machine is a dedicated server.")]
		public FsmBool dedicatedServer;
	}
}
