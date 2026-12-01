using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000042 RID: 66
	internal class ObjectSpawnFinishedMessage : MessageBase
	{
		// Token: 0x0600036A RID: 874 RVA: 0x00012C58 File Offset: 0x00010E58
		public override void Deserialize(NetworkReader reader)
		{
			this.state = reader.ReadPackedUInt32();
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00012C68 File Offset: 0x00010E68
		public override void Serialize(NetworkWriter writer)
		{
			writer.WritePackedUInt32(this.state);
		}

		// Token: 0x040001A9 RID: 425
		public uint state;
	}
}
