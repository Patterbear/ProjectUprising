using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000036 RID: 54
	internal class AnimationMessage : MessageBase
	{
		// Token: 0x0600034A RID: 842 RVA: 0x0001291C File Offset: 0x00010B1C
		public override void Deserialize(NetworkReader reader)
		{
			this.netId = reader.ReadNetworkId();
			this.stateHash = (int)reader.ReadPackedUInt32();
			this.normalizedTime = reader.ReadSingle();
			this.parameters = reader.ReadBytesAndSize();
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00012950 File Offset: 0x00010B50
		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(this.netId);
			writer.WritePackedUInt32((uint)this.stateHash);
			writer.Write(this.normalizedTime);
			if (this.parameters == null)
			{
				writer.WriteBytesAndSize(this.parameters, 0);
			}
			else
			{
				writer.WriteBytesAndSize(this.parameters, this.parameters.Length);
			}
		}

		// Token: 0x04000197 RID: 407
		public NetworkInstanceId netId;

		// Token: 0x04000198 RID: 408
		public int stateHash;

		// Token: 0x04000199 RID: 409
		public float normalizedTime;

		// Token: 0x0400019A RID: 410
		public byte[] parameters;
	}
}
