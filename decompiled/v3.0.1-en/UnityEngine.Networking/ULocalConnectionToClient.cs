using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200005B RID: 91
	internal class ULocalConnectionToClient : NetworkConnection
	{
		// Token: 0x06000429 RID: 1065 RVA: 0x00016778 File Offset: 0x00014978
		public ULocalConnectionToClient(LocalClient localClient)
		{
			this.address = "localClient";
			this.m_LocalClient = localClient;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00016794 File Offset: 0x00014994
		public LocalClient localClient
		{
			get
			{
				return this.m_LocalClient;
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001679C File Offset: 0x0001499C
		public override bool Send(short msgType, MessageBase msg)
		{
			this.m_LocalClient.InvokeHandlerOnClient(msgType, msg, 0);
			return true;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000167B0 File Offset: 0x000149B0
		public override bool SendByChannel(short msgType, MessageBase msg, int channelId)
		{
			this.m_LocalClient.InvokeHandlerOnClient(msgType, msg, channelId);
			return true;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000167C4 File Offset: 0x000149C4
		public override bool SendBytes(byte[] bytes, int numBytes, int channelId)
		{
			this.m_LocalClient.InvokeBytesOnClient(bytes, channelId);
			return true;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000167D4 File Offset: 0x000149D4
		public override bool SendWriter(NetworkWriter writer, int channelId)
		{
			this.m_LocalClient.InvokeBytesOnClient(writer.AsArray(), channelId);
			return true;
		}

		// Token: 0x04000224 RID: 548
		private LocalClient m_LocalClient;
	}
}
