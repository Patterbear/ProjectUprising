using System;

namespace UnityEngine.Networking.NetworkSystem
{
	// Token: 0x02000049 RID: 73
	public class PeerListMessage : MessageBase
	{
		// Token: 0x0600037D RID: 893 RVA: 0x00012FDC File Offset: 0x000111DC
		public override void Deserialize(NetworkReader reader)
		{
			this.oldServerConnectionId = (int)reader.ReadPackedUInt32();
			int num = (int)reader.ReadUInt16();
			this.peers = new PeerInfoMessage[num];
			for (int i = 0; i < this.peers.Length; i++)
			{
				PeerInfoMessage peerInfoMessage = new PeerInfoMessage();
				peerInfoMessage.Deserialize(reader);
				this.peers[i] = peerInfoMessage;
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00013038 File Offset: 0x00011238
		public override void Serialize(NetworkWriter writer)
		{
			writer.WritePackedUInt32((uint)this.oldServerConnectionId);
			writer.Write((ushort)this.peers.Length);
			foreach (PeerInfoMessage peerInfoMessage in this.peers)
			{
				peerInfoMessage.Serialize(writer);
			}
		}

		// Token: 0x040001BF RID: 447
		public PeerInfoMessage[] peers;

		// Token: 0x040001C0 RID: 448
		public int oldServerConnectionId;
	}
}
