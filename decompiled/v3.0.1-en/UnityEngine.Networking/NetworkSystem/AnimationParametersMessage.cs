using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000037 RID: 55
	internal class AnimationParametersMessage : MessageBase
	{
		// Token: 0x0600034D RID: 845 RVA: 0x000129BC File Offset: 0x00010BBC
		public override void Deserialize(NetworkReader reader)
		{
			this.netId = reader.ReadNetworkId();
			this.parameters = reader.ReadBytesAndSize();
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000129D8 File Offset: 0x00010BD8
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.netId);
			if (this.parameters == null)
			{
				writer.WriteBytesAndSize(this.parameters, 0);
			}
			else
			{
				writer.WriteBytesAndSize(this.parameters, this.parameters.Length);
			}
		}

		// Token: 0x0400019B RID: 411
		public NetworkInstanceId netId;

		// Token: 0x0400019C RID: 412
		public byte[] parameters;
	}
}
