using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000038 RID: 56
	internal class AnimationTriggerMessage : MessageBase
	{
		// Token: 0x06000350 RID: 848 RVA: 0x00012A20 File Offset: 0x00010C20
		public override void Deserialize(NetworkReader reader)
		{
			this.netId = reader.ReadNetworkId();
			this.hash = (int)reader.ReadPackedUInt32();
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00012A3C File Offset: 0x00010C3C
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.netId);
			writer.WritePackedUInt32((uint)this.hash);
		}

		// Token: 0x0400019D RID: 413
		public NetworkInstanceId netId;

		// Token: 0x0400019E RID: 414
		public int hash;
	}
}
