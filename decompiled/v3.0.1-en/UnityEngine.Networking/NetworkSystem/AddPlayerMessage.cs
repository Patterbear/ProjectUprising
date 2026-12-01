using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000035 RID: 53
	public class AddPlayerMessage : MessageBase
	{
		// Token: 0x06000347 RID: 839 RVA: 0x000128B0 File Offset: 0x00010AB0
		public override void Deserialize(NetworkReader reader)
		{
			this.playerControllerId = (short)reader.ReadUInt16();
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

		// Token: 0x06000348 RID: 840 RVA: 0x000128F0 File Offset: 0x00010AF0
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write((ushort)this.playerControllerId);
			writer.WriteBytesAndSize(this.msgData, this.msgSize);
		}

		// Token: 0x04000194 RID: 404
		public short playerControllerId;

		// Token: 0x04000195 RID: 405
		public int msgSize;

		// Token: 0x04000196 RID: 406
		public byte[] msgData;
	}
}
