using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.Networking
{
	// Token: 0x02000002 RID: 2
	internal class ChannelBuffer : IDisposable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public ChannelBuffer(NetworkConnection conn, int bufferSize, byte cid, bool isReliable)
		{
			this.m_Connection = conn;
			this.m_MaxPacketSize = bufferSize - 100;
			this.m_CurrentPacket = new ChannelPacket(this.m_MaxPacketSize, isReliable);
			this.m_ChannelId = cid;
			this.m_MaxPendingPacketCount = 16;
			this.m_IsReliable = isReliable;
			if (isReliable)
			{
				this.m_PendingPackets = new Queue<ChannelPacket>();
				if (ChannelBuffer.s_FreePackets == null)
				{
					ChannelBuffer.s_FreePackets = new List<ChannelPacket>();
				}
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020E8 File Offset: 0x000002E8
		// (set) Token: 0x06000004 RID: 4 RVA: 0x000020F0 File Offset: 0x000002F0
		public int numBufferedPerSecond { get; private set; }

		// Token: 0x17000002 RID: 2
		// (set) Token: 0x06000005 RID: 5 RVA: 0x000020FC File Offset: 0x000002FC
		private int lastBufferedPerSecond
		{
			[CompilerGenerated]
			set
			{
				this.<lastBufferedPerSecond>k__BackingField = value;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002108 File Offset: 0x00000308
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002118 File Offset: 0x00000318
		protected virtual void Dispose(bool disposing)
		{
			if (!this.m_Disposed && disposing && this.m_PendingPackets != null)
			{
				while (this.m_PendingPackets.Count > 0)
				{
					ChannelBuffer.pendingPacketCount--;
					ChannelPacket item = this.m_PendingPackets.Dequeue();
					if (ChannelBuffer.s_FreePackets.Count < 512)
					{
						ChannelBuffer.s_FreePackets.Add(item);
					}
				}
				this.m_PendingPackets.Clear();
			}
			this.m_Disposed = true;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021A0 File Offset: 0x000003A0
		public void CheckInternalBuffer()
		{
			if (Time.realtimeSinceStartup - this.m_LastFlushTime > this.maxDelay && !this.m_CurrentPacket.IsEmpty())
			{
				this.SendInternalBuffer();
				this.m_LastFlushTime = Time.realtimeSinceStartup;
			}
			if (Time.realtimeSinceStartup - this.m_LastBufferedMessageCountTimer > 1f)
			{
				this.lastBufferedPerSecond = this.numBufferedPerSecond;
				this.numBufferedPerSecond = 0;
				this.m_LastBufferedMessageCountTimer = Time.realtimeSinceStartup;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000221C File Offset: 0x0000041C
		public bool SendWriter(NetworkWriter writer)
		{
			return this.SendBytes(writer.AsArraySegment().Array, writer.AsArraySegment().Count);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000224C File Offset: 0x0000044C
		internal bool SendBytes(byte[] bytes, int bytesToSend)
		{
			if (bytesToSend <= 0)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ChannelBuffer:SendBytes cannot send zero bytes");
				}
				return false;
			}
			if (bytesToSend > this.m_MaxPacketSize)
			{
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Failed to send big message of ",
						bytesToSend,
						" bytes. The maximum is ",
						this.m_MaxPacketSize,
						" bytes on this channel."
					}));
				}
				return false;
			}
			if (this.m_CurrentPacket.HasSpace(bytesToSend))
			{
				this.m_CurrentPacket.Write(bytes, bytesToSend);
				return this.maxDelay != 0f || this.SendInternalBuffer();
			}
			if (this.m_IsReliable)
			{
				if (this.m_PendingPackets.Count == 0)
				{
					if (!this.m_CurrentPacket.SendToTransport(this.m_Connection, (int)this.m_ChannelId))
					{
						this.QueuePacket();
					}
					this.m_CurrentPacket.Write(bytes, bytesToSend);
					return true;
				}
				if (this.m_PendingPackets.Count >= this.m_MaxPendingPacketCount)
				{
					if (!this.m_IsBroken && LogFilter.logError)
					{
						Debug.LogError("ChannelBuffer buffer limit of " + this.m_PendingPackets.Count + " packets reached.");
					}
					this.m_IsBroken = true;
					return false;
				}
				this.QueuePacket();
				this.m_CurrentPacket.Write(bytes, bytesToSend);
				return true;
			}
			else
			{
				if (!this.m_CurrentPacket.SendToTransport(this.m_Connection, (int)this.m_ChannelId))
				{
					if (LogFilter.logError)
					{
						Debug.Log("ChannelBuffer SendBytes no space on unreliable channel " + this.m_ChannelId);
					}
					return false;
				}
				this.m_CurrentPacket.Write(bytes, bytesToSend);
				return true;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002410 File Offset: 0x00000610
		private void QueuePacket()
		{
			ChannelBuffer.pendingPacketCount++;
			this.m_PendingPackets.Enqueue(this.m_CurrentPacket);
			this.m_CurrentPacket = this.AllocPacket();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000243C File Offset: 0x0000063C
		private ChannelPacket AllocPacket()
		{
			if (ChannelBuffer.s_FreePackets.Count == 0)
			{
				return new ChannelPacket(this.m_MaxPacketSize, this.m_IsReliable);
			}
			ChannelPacket result = ChannelBuffer.s_FreePackets[ChannelBuffer.s_FreePackets.Count - 1];
			ChannelBuffer.s_FreePackets.RemoveAt(ChannelBuffer.s_FreePackets.Count - 1);
			result.Reset();
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000024A0 File Offset: 0x000006A0
		private static void FreePacket(ChannelPacket packet)
		{
			if (ChannelBuffer.s_FreePackets.Count >= 512)
			{
				return;
			}
			ChannelBuffer.s_FreePackets.Add(packet);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000024C4 File Offset: 0x000006C4
		public bool SendInternalBuffer()
		{
			if (this.m_IsReliable && this.m_PendingPackets.Count > 0)
			{
				while (this.m_PendingPackets.Count > 0)
				{
					ChannelPacket channelPacket = this.m_PendingPackets.Dequeue();
					if (!channelPacket.SendToTransport(this.m_Connection, (int)this.m_ChannelId))
					{
						this.m_PendingPackets.Enqueue(channelPacket);
						break;
					}
					ChannelBuffer.pendingPacketCount--;
					ChannelBuffer.FreePacket(channelPacket);
					if (this.m_IsBroken && this.m_PendingPackets.Count < this.m_MaxPendingPacketCount / 2)
					{
						if (LogFilter.logWarn)
						{
							Debug.LogWarning("ChannelBuffer recovered from overflow but data was lost.");
						}
						this.m_IsBroken = false;
					}
				}
				return true;
			}
			return this.m_CurrentPacket.SendToTransport(this.m_Connection, (int)this.m_ChannelId);
		}

		// Token: 0x04000001 RID: 1
		private const int k_MaxFreePacketCount = 512;

		// Token: 0x04000002 RID: 2
		private const int k_MaxPendingPacketCount = 16;

		// Token: 0x04000003 RID: 3
		private const int k_PacketHeaderReserveSize = 100;

		// Token: 0x04000004 RID: 4
		private NetworkConnection m_Connection;

		// Token: 0x04000005 RID: 5
		private ChannelPacket m_CurrentPacket;

		// Token: 0x04000006 RID: 6
		private float m_LastFlushTime;

		// Token: 0x04000007 RID: 7
		private byte m_ChannelId;

		// Token: 0x04000008 RID: 8
		private int m_MaxPacketSize;

		// Token: 0x04000009 RID: 9
		private bool m_IsReliable;

		// Token: 0x0400000A RID: 10
		private bool m_IsBroken;

		// Token: 0x0400000B RID: 11
		private int m_MaxPendingPacketCount;

		// Token: 0x0400000C RID: 12
		private Queue<ChannelPacket> m_PendingPackets;

		// Token: 0x0400000D RID: 13
		private static List<ChannelPacket> s_FreePackets;

		// Token: 0x0400000E RID: 14
		internal static int pendingPacketCount;

		// Token: 0x0400000F RID: 15
		public float maxDelay = 0.01f;

		// Token: 0x04000010 RID: 16
		private float m_LastBufferedMessageCountTimer = Time.realtimeSinceStartup;

		// Token: 0x04000011 RID: 17
		private static NetworkWriter s_SendWriter = new NetworkWriter();

		// Token: 0x04000012 RID: 18
		private bool m_Disposed;
	}
}
