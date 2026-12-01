using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200005C RID: 92
	internal class ULocalConnectionToServer : NetworkConnection
	{
		// Token: 0x0600042F RID: 1071 RVA: 0x000167EC File Offset: 0x000149EC
		public ULocalConnectionToServer(NetworkServer localServer)
		{
			this.address = "localServer";
			this.m_LocalServer = localServer;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00016808 File Offset: 0x00014A08
		public override bool Send(short msgType, MessageBase msg)
		{
			return this.m_LocalServer.InvokeHandlerOnServer(this, msgType, msg, 0);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001681C File Offset: 0x00014A1C
		public override bool SendByChannel(short msgType, MessageBase msg, int channelId)
		{
			return this.m_LocalServer.InvokeHandlerOnServer(this, msgType, msg, channelId);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00016830 File Offset: 0x00014A30
		public override bool SendBytes(byte[] bytes, int numBytes, int channelId)
		{
			if (numBytes <= 0)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("LocalConnection:SendBytes cannot send zero bytes");
				}
				return false;
			}
			return this.m_LocalServer.InvokeBytes(this, bytes, numBytes, channelId);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00016860 File Offset: 0x00014A60
		public override bool SendWriter(NetworkWriter writer, int channelId)
		{
			return this.m_LocalServer.InvokeBytes(this, writer.AsArray(), (int)((short)writer.AsArray().Length), channelId);
		}

		// Token: 0x04000225 RID: 549
		private NetworkServer m_LocalServer;
	}
}
