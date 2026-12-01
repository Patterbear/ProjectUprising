using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000039 RID: 57
	internal class ClientAuthorityMessage : MessageBase
	{
		// Token: 0x06000353 RID: 851 RVA: 0x00012A60 File Offset: 0x00010C60
		public override void Deserialize(NetworkReader reader)
		{
			this.netId = reader.ReadNetworkId();
			this.authority = reader.ReadBoolean();
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00012A7C File Offset: 0x00010C7C
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.netId);
			writer.Write(this.authority);
		}

		// Token: 0x0400019F RID: 415
		public NetworkInstanceId netId;

		// Token: 0x040001A0 RID: 416
		public bool authority;
	}
}
