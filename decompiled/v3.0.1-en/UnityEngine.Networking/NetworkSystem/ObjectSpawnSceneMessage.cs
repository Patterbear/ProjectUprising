using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000044 RID: 68
	internal class ObjectSpawnSceneMessage : MessageBase
	{
		// Token: 0x06000370 RID: 880 RVA: 0x00012CF0 File Offset: 0x00010EF0
		public override void Deserialize(NetworkReader reader)
		{
			this.netId = reader.ReadNetworkId();
			this.sceneId = reader.ReadSceneId();
			this.position = reader.ReadVector3();
			this.payload = reader.ReadBytesAndSize();
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00012D24 File Offset: 0x00010F24
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.netId);
			writer.Write(this.sceneId);
			writer.Write(this.position);
			writer.WriteBytesFull(this.payload);
		}

		// Token: 0x040001AE RID: 430
		public NetworkInstanceId netId;

		// Token: 0x040001AF RID: 431
		public NetworkSceneId sceneId;

		// Token: 0x040001B0 RID: 432
		public Vector3 position;

		// Token: 0x040001B1 RID: 433
		public byte[] payload;
	}
}
