using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200000F RID: 15
	internal class NetBuffer
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00004428 File Offset: 0x00002628
		public NetBuffer()
		{
			this.m_Buffer = new byte[64];
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004440 File Offset: 0x00002640
		public NetBuffer(byte[] buffer)
		{
			this.m_Buffer = buffer;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00004450 File Offset: 0x00002650
		public uint Position
		{
			get
			{
				return this.m_Pos;
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004458 File Offset: 0x00002658
		public byte ReadByte()
		{
			if ((ulong)this.m_Pos >= (ulong)((long)this.m_Buffer.Length))
			{
				throw new IndexOutOfRangeException("NetworkReader:ReadByte out of range:" + this.ToString());
			}
			return this.m_Buffer[(int)((UIntPtr)(this.m_Pos++))];
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000044AC File Offset: 0x000026AC
		public void ReadBytes(byte[] buffer, uint count)
		{
			if ((ulong)(this.m_Pos + count) > (ulong)((long)this.m_Buffer.Length))
			{
				throw new IndexOutOfRangeException(string.Concat(new object[]
				{
					"NetworkReader:ReadBytes out of range: (",
					count,
					") ",
					this.ToString()
				}));
			}
			ushort num = 0;
			while ((uint)num < count)
			{
				buffer[(int)num] = this.m_Buffer[(int)((UIntPtr)(this.m_Pos + (uint)num))];
				num += 1;
			}
			this.m_Pos += count;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004538 File Offset: 0x00002738
		internal ArraySegment<byte> AsArraySegment()
		{
			return new ArraySegment<byte>(this.m_Buffer, 0, (int)this.m_Pos);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000454C File Offset: 0x0000274C
		public void WriteByte(byte value)
		{
			this.WriteCheckForSpace(1);
			this.m_Buffer[(int)((UIntPtr)this.m_Pos)] = value;
			this.m_Pos += 1U;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004574 File Offset: 0x00002774
		public void WriteByte2(byte value0, byte value1)
		{
			this.WriteCheckForSpace(2);
			this.m_Buffer[(int)((UIntPtr)this.m_Pos)] = value0;
			this.m_Buffer[(int)((UIntPtr)(this.m_Pos + 1U))] = value1;
			this.m_Pos += 2U;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000045AC File Offset: 0x000027AC
		public void WriteByte4(byte value0, byte value1, byte value2, byte value3)
		{
			this.WriteCheckForSpace(4);
			this.m_Buffer[(int)((UIntPtr)this.m_Pos)] = value0;
			this.m_Buffer[(int)((UIntPtr)(this.m_Pos + 1U))] = value1;
			this.m_Buffer[(int)((UIntPtr)(this.m_Pos + 2U))] = value2;
			this.m_Buffer[(int)((UIntPtr)(this.m_Pos + 3U))] = value3;
			this.m_Pos += 4U;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004614 File Offset: 0x00002814
		public void WriteBytes(byte[] buffer, ushort count)
		{
			this.WriteCheckForSpace(count);
			if ((int)count == buffer.Length)
			{
				buffer.CopyTo(this.m_Buffer, (long)((ulong)this.m_Pos));
			}
			else
			{
				for (int i = 0; i < (int)count; i++)
				{
					this.m_Buffer[(int)(checked((IntPtr)(unchecked((ulong)this.m_Pos + (ulong)((long)i)))))] = buffer[i];
				}
			}
			this.m_Pos += (uint)count;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004680 File Offset: 0x00002880
		private void WriteCheckForSpace(ushort count)
		{
			if ((ulong)(this.m_Pos + (uint)count) < (ulong)((long)this.m_Buffer.Length))
			{
				return;
			}
			int num = (int)((float)this.m_Buffer.Length * 1.5f);
			while ((ulong)(this.m_Pos + (uint)count) >= (ulong)((long)num))
			{
				num = (int)((float)num * 1.5f);
				if (num > 134217728)
				{
					Debug.LogWarning("NetworkBuffer size is " + num + " bytes!");
				}
			}
			byte[] array = new byte[num];
			this.m_Buffer.CopyTo(array, 0);
			this.m_Buffer = array;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004718 File Offset: 0x00002918
		public void FinishMessage()
		{
			ushort num = (ushort)(this.m_Pos - 4U);
			this.m_Buffer[0] = (byte)(num & 255);
			this.m_Buffer[1] = (byte)(num >> 8 & 255);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004754 File Offset: 0x00002954
		public void SeekZero()
		{
			this.m_Pos = 0U;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004760 File Offset: 0x00002960
		public void Replace(byte[] buffer)
		{
			this.m_Buffer = buffer;
			this.m_Pos = 0U;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004770 File Offset: 0x00002970
		public override string ToString()
		{
			return string.Format("NetBuf sz:{0} pos:{1}", this.m_Buffer.Length, this.m_Pos);
		}

		// Token: 0x04000071 RID: 113
		private const int k_InitialSize = 64;

		// Token: 0x04000072 RID: 114
		private const float k_GrowthFactor = 1.5f;

		// Token: 0x04000073 RID: 115
		private const int k_BufferSizeWarning = 134217728;

		// Token: 0x04000074 RID: 116
		private byte[] m_Buffer;

		// Token: 0x04000075 RID: 117
		private uint m_Pos;
	}
}
