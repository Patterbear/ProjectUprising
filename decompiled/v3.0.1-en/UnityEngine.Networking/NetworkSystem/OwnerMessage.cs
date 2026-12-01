using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000045 RID: 69
	internal class OwnerMessage : MessageBase
	{
		// Token: 0x06000373 RID: 883 RVA: 0x00012D60 File Offset: 0x00010F60
		public override void Deserialize(NetworkReader reader)
		{
			this.netId = reader.ReadNetworkId();
			this.playerControllerId = (short)reader.ReadPackedUInt32();
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00012D7C File Offset: 0x00010F7C
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.netId);
			writer.WritePackedUInt32((uint)this.playerControllerId);
		}

		// Token: 0x040001B2 RID: 434
		public NetworkInstanceId netId;

		// Token: 0x040001B3 RID: 435
		public short playerControllerId;
	}
}
