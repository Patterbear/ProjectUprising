using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x0200003C RID: 60
	public class EmptyMessage : MessageBase
	{
		// Token: 0x06000359 RID: 857 RVA: 0x00012B78 File Offset: 0x00010D78
		public override void Deserialize(NetworkReader reader)
		{
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00012B7C File Offset: 0x00010D7C
		public override void Serialize(NetworkWriter writer)
		{
		}
	}
}
