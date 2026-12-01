using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000041 RID: 65
	internal class ObjectDestroyMessage : MessageBase
	{
		// Token: 0x06000367 RID: 871 RVA: 0x00012C30 File Offset: 0x00010E30
		public override void Deserialize(NetworkReader reader)
		{
			this.netId = reader.ReadNetworkId();
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00012C40 File Offset: 0x00010E40
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.netId);
		}

		// Token: 0x040001A8 RID: 424
		public NetworkInstanceId netId;
	}
}
