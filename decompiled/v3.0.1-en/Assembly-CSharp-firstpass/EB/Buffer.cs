using System;

namespace EB
{
	// Token: 0x0200033C RID: 828
	public class Buffer
	{
		// Token: 0x060013D7 RID: 5079 RVA: 0x00051FE8 File Offset: 0x000501E8
		public Buffer(int capacity)
		{
			this._buffer = new byte[capacity];
			this._offset = 0;
			this._capacity = capacity;
			this._length = 0;
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00052014 File Offset: 0x00050214
		public Buffer(byte[] bytes, bool setLength)
		{
			this._buffer = bytes;
			this._offset = 0;
			this._capacity = bytes.Length;
			this._length = ((!setLength) ? 0 : this._capacity);
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x0005204C File Offset: 0x0005024C
		public Buffer(ArraySegment<byte> segment, bool setLength)
		{
			this._buffer = segment.Array;
			this._offset = segment.Offset;
			this._capacity = segment.Count;
			this._length = ((!setLength) ? 0 : this._capacity);
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x000520A0 File Offset: 0x000502A0
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x000520A8 File Offset: 0x000502A8
		public int Capacity
		{
			get
			{
				return this._capacity;
			}
		}

		// Token: 0x1700021F RID: 543
		public byte this[int index]
		{
			get
			{
				return this._buffer[this._offset + index];
			}
			set
			{
				if (index >= this._capacity)
				{
					throw new IndexOutOfRangeException("Buffer Overflow");
				}
				this._buffer[this._offset + index] = value;
			}
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x000520F0 File Offset: 0x000502F0
		public void Reset()
		{
			this._length = 0;
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x000520FC File Offset: 0x000502FC
		public byte ReadByte()
		{
			return this[this._length++];
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x00052120 File Offset: 0x00050320
		public int Digest()
		{
			return Hash.FNV32(this._buffer, this._offset, this._length, (int)Hash.HASH_INIT_32);
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x00052140 File Offset: 0x00050340
		public void WriteBuffer(Buffer other)
		{
			for (int i = 0; i < other.Length; i++)
			{
				this.WriteByte(other[i]);
			}
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x00052174 File Offset: 0x00050374
		public void WriteByte(byte value)
		{
			this[this._length++] = value;
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x0005219C File Offset: 0x0005039C
		public void Sign(Hmac hmac)
		{
			hmac.Update(this._buffer, this._offset, this.Length);
			byte[] array = hmac.Final();
			this.WriteBytes(array);
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x000521D0 File Offset: 0x000503D0
		public bool Verify(Hmac hmac)
		{
			int digestSize = hmac.DigestSize;
			if (this._capacity < digestSize)
			{
				return false;
			}
			hmac.Update(this._buffer, this._offset, this._capacity - digestSize);
			byte[] array = hmac.Final();
			int num = this._offset + this._capacity - array.Length;
			int i = 0;
			while (i < array.Length)
			{
				if (this._buffer[num] != array[i])
				{
					return false;
				}
				i++;
				num++;
			}
			this._capacity -= array.Length;
			return true;
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x00052264 File Offset: 0x00050464
		public void WriteBytes(byte[] array)
		{
			int num = array.Length;
			if (num + this._length > this._capacity)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[]
				{
					"WriteBytes buffer overflow length: ",
					this.Length,
					" count:",
					num,
					" capacity",
					this._capacity
				}));
			}
			int num2 = this._offset + this._length;
			for (int i = 0; i < num; i++)
			{
				this._buffer[num2++] = array[i];
			}
			this._length += array.Length;
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x00052318 File Offset: 0x00050518
		public ArraySegment<byte> ReadBytes(int count)
		{
			if (count + this.Length > this._capacity)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[]
				{
					"ReadBytes buffer underun length: ",
					this.Length,
					" count:",
					count,
					" capacity",
					this._capacity
				}));
			}
			ArraySegment<byte> result = new ArraySegment<byte>(this._buffer, this._offset + this._length, count);
			this._length += count;
			return result;
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x000523B0 File Offset: 0x000505B0
		public Buffer Slice(int start, int end, bool setLength)
		{
			return new Buffer(new ArraySegment<byte>(this._buffer, this._offset + start, end - start), setLength);
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x000523D0 File Offset: 0x000505D0
		public Buffer Slice(int start)
		{
			return this.Slice(start, this.Length, true);
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x000523E0 File Offset: 0x000505E0
		public Buffer Slice()
		{
			return this.Slice(0, this.Length, true);
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x000523F0 File Offset: 0x000505F0
		public Buffer Clone()
		{
			return this.Slice(0, this.Length, false);
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x00052400 File Offset: 0x00050600
		public Buffer Remaining()
		{
			return this.Slice(this.Length, this.Capacity, false);
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x00052420 File Offset: 0x00050620
		public ArraySegment<byte> ToArraySegment(bool all)
		{
			return new ArraySegment<byte>(this._buffer, this._offset, (!all) ? this._length : this._capacity);
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x00052458 File Offset: 0x00050658
		public ushort ReadUInt16LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			ushort result = BitConverter.ToUInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return result;
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x000524B0 File Offset: 0x000506B0
		public ushort ReadUInt16BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			ushort result = BitConverter.ToUInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return result;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x00052508 File Offset: 0x00050708
		public void WriteUInt16LE(ushort value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x00052534 File Offset: 0x00050734
		public void WriteUInt16BE(ushort value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00052560 File Offset: 0x00050760
		public short ReadInt16LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			short result = BitConverter.ToInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return result;
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x000525B8 File Offset: 0x000507B8
		public short ReadInt16BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			short result = BitConverter.ToInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return result;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x00052610 File Offset: 0x00050810
		public void WriteInt16LE(short value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x0005263C File Offset: 0x0005083C
		public void WriteInt16BE(short value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x00052668 File Offset: 0x00050868
		public uint ReadUInt32LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			uint result = BitConverter.ToUInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return result;
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x000526C0 File Offset: 0x000508C0
		public uint ReadUInt32BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			uint result = BitConverter.ToUInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return result;
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x00052718 File Offset: 0x00050918
		public void WriteUInt32LE(uint value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x00052744 File Offset: 0x00050944
		public void WriteUInt32BE(uint value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x00052770 File Offset: 0x00050970
		public int ReadInt32LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			int result = BitConverter.ToInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return result;
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x000527C8 File Offset: 0x000509C8
		public int ReadInt32BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			int result = BitConverter.ToInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return result;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x00052820 File Offset: 0x00050A20
		public void WriteInt32LE(int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x0005284C File Offset: 0x00050A4C
		public void WriteInt32BE(int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x00052878 File Offset: 0x00050A78
		public ulong ReadUInt64LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			ulong result = BitConverter.ToUInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return result;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x000528D0 File Offset: 0x00050AD0
		public ulong ReadUInt64BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			ulong result = BitConverter.ToUInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return result;
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x00052928 File Offset: 0x00050B28
		public void WriteUInt64LE(ulong value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x00052954 File Offset: 0x00050B54
		public void WriteUInt64BE(ulong value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x00052980 File Offset: 0x00050B80
		public long ReadInt64LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			long result = BitConverter.ToInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return result;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x000529D8 File Offset: 0x00050BD8
		public long ReadInt64BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			long result = BitConverter.ToInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return result;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x00052A30 File Offset: 0x00050C30
		public void WriteInt64LE(long value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00052A5C File Offset: 0x00050C5C
		public void WriteInt64BE(long value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x00052A88 File Offset: 0x00050C88
		public float ReadFloatLE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			float result = BitConverter.ToSingle(this._buffer, this._offset + this._length);
			this._length += 4;
			return result;
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x00052AE0 File Offset: 0x00050CE0
		public float ReadFloatBE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			float result = BitConverter.ToSingle(this._buffer, this._offset + this._length);
			this._length += 4;
			return result;
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x00052B38 File Offset: 0x00050D38
		public void WriteFloatLE(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x00052B64 File Offset: 0x00050D64
		public void WriteFloatBE(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x00052B90 File Offset: 0x00050D90
		public double ReadDoubleLE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			double result = BitConverter.ToDouble(this._buffer, this._offset + this._length);
			this._length += 8;
			return result;
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x00052BE8 File Offset: 0x00050DE8
		public double ReadDoubleBE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			double result = BitConverter.ToDouble(this._buffer, this._offset + this._length);
			this._length += 8;
			return result;
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x00052C40 File Offset: 0x00050E40
		public void WriteDoubleLE(double value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x00052C6C File Offset: 0x00050E6C
		public void WriteDoubleBE(double value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x00052C98 File Offset: 0x00050E98
		public void WriteString(string value)
		{
			byte[] bytes = Encoding.GetBytes(value);
			this.WriteBytes(bytes);
			this.WriteByte(0);
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x00052CBC File Offset: 0x00050EBC
		public string ReadString()
		{
			int length = this._length;
			while (this._length < this._capacity)
			{
				if (this[this._length] == 0)
				{
					break;
				}
				this._length++;
			}
			string @string = Encoding.GetString(this._buffer, this._offset + length, this._length - length);
			this._length++;
			return @string;
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x00052D38 File Offset: 0x00050F38
		public string ToHexString()
		{
			return Encoding.ToHexString(this._buffer, this._offset, this.Length, 0);
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x00052D54 File Offset: 0x00050F54
		public override string ToString()
		{
			return string.Format("[Buffer: Length={0}, Capacity={1}, Offset={2}]", this.Length, this.Capacity, this._offset);
		}

		// Token: 0x04000D63 RID: 3427
		private byte[] _buffer;

		// Token: 0x04000D64 RID: 3428
		private int _offset;

		// Token: 0x04000D65 RID: 3429
		private int _capacity;

		// Token: 0x04000D66 RID: 3430
		private int _length;
	}
}
