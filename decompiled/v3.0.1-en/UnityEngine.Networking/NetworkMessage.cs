using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000025 RID: 37
	public class NetworkMessage
	{
		// Token: 0x06000262 RID: 610 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		public TMsg ReadMessage<TMsg>() where TMsg : MessageBase, new()
		{
			TMsg result = Activator.CreateInstance<TMsg>();
			result.Deserialize(this.reader);
			return result;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000DA20 File Offset: 0x0000BC20
		public void ReadMessage<TMsg>(TMsg msg) where TMsg : MessageBase
		{
			msg.Deserialize(this.reader);
		}

		// Token: 0x04000148 RID: 328
		public const int MaxMessageSize = 65535;

		// Token: 0x04000149 RID: 329
		public short msgType;

		// Token: 0x0400014A RID: 330
		public NetworkConnection conn;

		// Token: 0x0400014B RID: 331
		public NetworkReader reader;

		// Token: 0x0400014C RID: 332
		public int channelId;
	}
}
