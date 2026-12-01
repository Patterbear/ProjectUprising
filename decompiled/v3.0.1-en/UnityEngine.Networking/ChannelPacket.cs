using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000003 RID: 3
	internal struct ChannelPacket
	{
		// Token: 0x0600000F RID: 15 RVA: 0x000025A4 File Offset: 0x000007A4
		public ChannelPacket(int packetSize, bool isReliable)
		{
			this.m_Position = 0;
			this.m_Buffer = new byte[packetSize];
			this.m_IsReliable = isReliable;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000025C0 File Offset: 0x000007C0
		public void Reset()
		{
			this.m_Position = 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025CC File Offset: 0x000007CC
		public bool IsEmpty()
		{
			return this.m_Position == 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025D8 File Offset: 0x000007D8
		public void Write(byte[] bytes, int numBytes)
		{
			Array.Copy(bytes, 0, this.m_Buffer, this.m_Position, numBytes);
			this.m_Position += numBytes;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000025FC File Offset: 0x000007FC
		public bool HasSpace(int numBytes)
		{
			return this.m_Position + numBytes <= this.m_Buffer.Length;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002614 File Offset: 0x00000814
		public bool SendToTransport(NetworkConnection conn, int channelId)
		{
			bool result = true;
			byte b;
			if (!conn.TransportSend(this.m_Buffer, (int)((ushort)this.m_Position), channelId, out b))
			{
				if (!this.m_IsReliable || b != 4)
				{
					if (LogFilter.logError)
					{
						Debug.LogError(string.Concat(new object[]
						{
							"Failed to send internal buffer channel:",
							channelId,
							" bytesToSend:",
							this.m_Position
						}));
					}
					result = false;
				}
			}
			if (b != 0)
			{
				if (this.m_IsReliable && b == 4)
				{
					return false;
				}
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Send Error: ",
						b,
						" channel:",
						channelId,
						" bytesToSend:",
						this.m_Position
					}));
				}
				result = false;
			}
			this.m_Position = 0;
			return result;
		}

		// Token: 0x0400001A RID: 26
		private int m_Position;

		// Token: 0x0400001B RID: 27
		private byte[] m_Buffer;

		// Token: 0x0400001C RID: 28
		private bool m_IsReliable;
	}
}
