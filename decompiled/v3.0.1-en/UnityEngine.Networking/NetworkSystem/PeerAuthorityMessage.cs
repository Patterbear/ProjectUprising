using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000046 RID: 70
	public class PeerAuthorityMessage : MessageBase
	{
		// Token: 0x06000376 RID: 886 RVA: 0x00012DA0 File Offset: 0x00010FA0
		public override void Deserialize(NetworkReader reader)
		{
			this.connectionId = (int)reader.ReadPackedUInt32();
			this.netId = reader.ReadNetworkId();
			this.authorityState = reader.ReadBoolean();
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00012DC8 File Offset: 0x00010FC8
		public override void Serialize(NetworkWriter writer)
		{
			writer.WritePackedUInt32((uint)this.connectionId);
			writer.Write(this.netId);
			writer.Write(this.authorityState);
		}

		// Token: 0x040001B4 RID: 436
		public int connectionId;

		// Token: 0x040001B5 RID: 437
		public NetworkInstanceId netId;

		// Token: 0x040001B6 RID: 438
		public bool authorityState;
	}
}
