using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x0200004C RID: 76
	public class RemovePlayerMessage : MessageBase
	{
		// Token: 0x06000384 RID: 900 RVA: 0x00013140 File Offset: 0x00011340
		public override void Deserialize(NetworkReader reader)
		{
			this.playerControllerId = (short)reader.ReadUInt16();
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00013150 File Offset: 0x00011350
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write((ushort)this.playerControllerId);
		}

		// Token: 0x040001C6 RID: 454
		public short playerControllerId;
	}
}
