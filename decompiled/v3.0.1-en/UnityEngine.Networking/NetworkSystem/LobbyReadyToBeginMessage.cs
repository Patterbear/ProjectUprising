using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x0200003F RID: 63
	internal class LobbyReadyToBeginMessage : MessageBase
	{
		// Token: 0x06000363 RID: 867 RVA: 0x00012BE8 File Offset: 0x00010DE8
		public override void Deserialize(NetworkReader reader)
		{
			this.slotId = reader.ReadByte();
			this.readyState = reader.ReadBoolean();
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00012C04 File Offset: 0x00010E04
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.slotId);
			writer.Write(this.readyState);
		}

		// Token: 0x040001A6 RID: 422
		public byte slotId;

		// Token: 0x040001A7 RID: 423
		public bool readyState;
	}
}
