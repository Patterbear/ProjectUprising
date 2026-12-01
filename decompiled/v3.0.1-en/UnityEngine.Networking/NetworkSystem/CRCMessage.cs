using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x0200003A RID: 58
	internal class CRCMessage : MessageBase
	{
		// Token: 0x06000356 RID: 854 RVA: 0x00012AA0 File Offset: 0x00010CA0
		public override void Deserialize(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			this.scripts = new CRCMessageEntry[num];
			for (int i = 0; i < this.scripts.Length; i++)
			{
				CRCMessageEntry crcmessageEntry = default(CRCMessageEntry);
				crcmessageEntry.name = reader.ReadString();
				crcmessageEntry.channel = reader.ReadByte();
				this.scripts[i] = crcmessageEntry;
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00012B10 File Offset: 0x00010D10
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write((ushort)this.scripts.Length);
			foreach (CRCMessageEntry crcmessageEntry in this.scripts)
			{
				writer.Write(crcmessageEntry.name);
				writer.Write(crcmessageEntry.channel);
			}
		}

		// Token: 0x040001A1 RID: 417
		public CRCMessageEntry[] scripts;
	}
}
