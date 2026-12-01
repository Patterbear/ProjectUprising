using System;
using System.Collections.Generic;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000047 RID: 71
	public class PeerInfoMessage : MessageBase
	{
		// Token: 0x06000379 RID: 889 RVA: 0x00012DF8 File Offset: 0x00010FF8
		public override void Deserialize(NetworkReader reader)
		{
			this.connectionId = (int)reader.ReadPackedUInt32();
			this.address = reader.ReadString();
			this.port = (int)reader.ReadPackedUInt32();
			this.isHost = reader.ReadBoolean();
			this.isYou = reader.ReadBoolean();
			uint num = reader.ReadPackedUInt32();
			if (num > 0U)
			{
				List<PeerInfoPlayer> list = new List<PeerInfoPlayer>();
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					PeerInfoPlayer item;
					item.netId = reader.ReadNetworkId();
					item.playerControllerId = (short)reader.ReadPackedUInt32();
					list.Add(item);
				}
				this.playerIds = list.ToArray();
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00012E98 File Offset: 0x00011098
		public override void Serialize(NetworkWriter writer)
		{
			writer.WritePackedUInt32((uint)this.connectionId);
			writer.Write(this.address);
			writer.WritePackedUInt32((uint)this.port);
			writer.Write(this.isHost);
			writer.Write(this.isYou);
			if (this.playerIds == null)
			{
				writer.WritePackedUInt32(0U);
			}
			else
			{
				writer.WritePackedUInt32((uint)this.playerIds.Length);
				for (int i = 0; i < this.playerIds.Length; i++)
				{
					writer.Write(this.playerIds[i].netId);
					writer.WritePackedUInt32((uint)this.playerIds[i].playerControllerId);
				}
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00012F50 File Offset: 0x00011150
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"PeerInfo conn:",
				this.connectionId,
				" addr:",
				this.address,
				":",
				this.port,
				" host:",
				this.isHost,
				" isYou:",
				this.isYou
			});
		}

		// Token: 0x040001B7 RID: 439
		public int connectionId;

		// Token: 0x040001B8 RID: 440
		public string address;

		// Token: 0x040001B9 RID: 441
		public int port;

		// Token: 0x040001BA RID: 442
		public bool isHost;

		// Token: 0x040001BB RID: 443
		public bool isYou;

		// Token: 0x040001BC RID: 444
		public PeerInfoPlayer[] playerIds;
	}
}
