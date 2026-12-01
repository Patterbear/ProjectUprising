using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x0200003D RID: 61
	public class ErrorMessage : MessageBase
	{
		// Token: 0x0600035C RID: 860 RVA: 0x00012B88 File Offset: 0x00010D88
		public override void Deserialize(NetworkReader reader)
		{
			this.errorCode = (int)reader.ReadUInt16();
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00012B98 File Offset: 0x00010D98
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write((ushort)this.errorCode);
		}

		// Token: 0x040001A4 RID: 420
		public int errorCode;
	}
}
