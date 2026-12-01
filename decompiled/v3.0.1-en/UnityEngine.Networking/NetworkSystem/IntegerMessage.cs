using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x0200003E RID: 62
	public class IntegerMessage : MessageBase
	{
		// Token: 0x0600035E RID: 862 RVA: 0x00012BA8 File Offset: 0x00010DA8
		public IntegerMessage()
		{
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00012BB0 File Offset: 0x00010DB0
		public IntegerMessage(int v)
		{
			this.value = v;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00012BC0 File Offset: 0x00010DC0
		public override void Deserialize(NetworkReader reader)
		{
			this.value = (int)reader.ReadPackedUInt32();
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00012BD0 File Offset: 0x00010DD0
		public override void Serialize(NetworkWriter writer)
		{
			writer.WritePackedUInt32((uint)this.value);
		}

		// Token: 0x040001A5 RID: 421
		public int value;
	}
}
