using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x0200004D RID: 77
	public class StringMessage : MessageBase
	{
		// Token: 0x06000386 RID: 902 RVA: 0x00013160 File Offset: 0x00011360
		public StringMessage(string v)
		{
			this.value = v;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00013170 File Offset: 0x00011370
		public override void Deserialize(NetworkReader reader)
		{
			this.value = reader.ReadString();
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00013180 File Offset: 0x00011380
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.value);
		}

		// Token: 0x040001C7 RID: 455
		public string value;
	}
}
