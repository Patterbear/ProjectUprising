using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x0200004B RID: 75
	public class ReconnectMessage : MessageBase
	{
		// Token: 0x06000381 RID: 897 RVA: 0x00013098 File Offset: 0x00011298
		public override void Deserialize(NetworkReader reader)
		{
			this.oldConnectionId = (int)reader.ReadPackedUInt32();
			this.playerControllerId = (short)reader.ReadPackedUInt32();
			this.netId = reader.ReadNetworkId();
			this.msgData = reader.ReadBytesAndSize();
			if (this.msgData == null)
			{
				this.msgSize = 0;
			}
			else
			{
				this.msgSize = this.msgData.Length;
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000130FC File Offset: 0x000112FC
		public override void Serialize(NetworkWriter writer)
		{
			writer.WritePackedUInt32((uint)this.oldConnectionId);
			writer.WritePackedUInt32((uint)this.playerControllerId);
			writer.Write(this.netId);
			writer.WriteBytesAndSize(this.msgData, this.msgSize);
		}

		// Token: 0x040001C1 RID: 449
		public int oldConnectionId;

		// Token: 0x040001C2 RID: 450
		public short playerControllerId;

		// Token: 0x040001C3 RID: 451
		public NetworkInstanceId netId;

		// Token: 0x040001C4 RID: 452
		public int msgSize;

		// Token: 0x040001C5 RID: 453
		public byte[] msgData;
	}
}
