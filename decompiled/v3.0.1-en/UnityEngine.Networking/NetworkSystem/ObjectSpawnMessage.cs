using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000043 RID: 67
	internal class ObjectSpawnMessage : MessageBase
	{
		// Token: 0x0600036D RID: 877 RVA: 0x00012C80 File Offset: 0x00010E80
		public override void Deserialize(NetworkReader reader)
		{
			this.netId = reader.ReadNetworkId();
			this.assetId = reader.ReadNetworkHash128();
			this.position = reader.ReadVector3();
			this.payload = reader.ReadBytesAndSize();
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00012CB4 File Offset: 0x00010EB4
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.netId);
			writer.Write(this.assetId);
			writer.Write(this.position);
			writer.WriteBytesFull(this.payload);
		}

		// Token: 0x040001AA RID: 426
		public NetworkInstanceId netId;

		// Token: 0x040001AB RID: 427
		public NetworkHash128 assetId;

		// Token: 0x040001AC RID: 428
		public Vector3 position;

		// Token: 0x040001AD RID: 429
		public byte[] payload;
	}
}
