using System;
using EB.Replication;
using UnityEngine;

namespace EB
{
	// Token: 0x0200033A RID: 826
	public class BitStream : IDisposable
	{
		// Token: 0x060013A5 RID: 5029 RVA: 0x000510B8 File Offset: 0x0004F2B8
		public BitStream(int capacity)
		{
			this.isReading = false;
			this._buffer = new Buffer(capacity);
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x000510E4 File Offset: 0x0004F2E4
		public BitStream(byte[] data)
		{
			this.isReading = true;
			this._buffer = new Buffer(data, false);
			this._buffer.Reset();
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0005111C File Offset: 0x0004F31C
		public BitStream(Buffer buffer, bool write)
		{
			this.isReading = !write;
			this._buffer = buffer;
			this._bufferStart = buffer.Length;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x00051150 File Offset: 0x0004F350
		// (set) Token: 0x060013A9 RID: 5033 RVA: 0x00051158 File Offset: 0x0004F358
		public bool isReading { get; private set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x00051164 File Offset: 0x0004F364
		public bool isWriting
		{
			get
			{
				return !this.isReading;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x00051170 File Offset: 0x0004F370
		public bool DataAvailable
		{
			get
			{
				return this._buffer.Length < this._buffer.Capacity;
			}
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0005118C File Offset: 0x0004F38C
		public Buffer Slice()
		{
			if (this.isWriting)
			{
				int bufferStart = this._bufferStart;
				this._bufferStart = this._buffer.Length;
				return this._buffer.Slice(bufferStart, this._buffer.Length, true);
			}
			throw new Exception("Can't call to buffer when writing");
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x000511E0 File Offset: 0x0004F3E0
		public void Reset()
		{
			this._buffer.Reset();
			this._bufferStart = this._buffer.Length;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x00051200 File Offset: 0x0004F400
		public int Reserve()
		{
			if (this.isWriting)
			{
				int length = this._buffer.Length;
				this._buffer.WriteByte(0);
				return length;
			}
			throw new Exception("Can't reserve space while reading");
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x0005123C File Offset: 0x0004F43C
		public void Poke(int index, byte data)
		{
			if (this.isWriting)
			{
				this._buffer[index] = data;
				return;
			}
			throw new Exception("Can't poke while reading");
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x00051264 File Offset: 0x0004F464
		public void ResetBoolFlag()
		{
			this._bitIndex = -1;
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00051270 File Offset: 0x0004F470
		public void Serialize(ref bool data)
		{
			if (this.isReading)
			{
				if (this._bitIndex == -1)
				{
					this._bitIndex = this._buffer.Length;
					this._buffer.ReadByte();
					this._bitShift = 0;
				}
				byte b = this._buffer[this._bitIndex];
				int num = 1 << this._bitShift;
				data = (((int)b & num) != 0);
				this._bitShift++;
				if (this._bitShift == 8)
				{
					this._bitIndex = -1;
				}
			}
			else
			{
				if (this._bitIndex == -1)
				{
					this._bitIndex = this._buffer.Length;
					this._buffer.WriteByte(0);
					this._bitShift = 0;
				}
				byte b2 = this._buffer[this._bitIndex];
				if (data)
				{
					b2 |= (byte)(1 << this._bitShift);
				}
				this._buffer[this._bitIndex] = b2;
				this._bitShift++;
				if (this._bitShift == 8)
				{
					this._bitIndex = -1;
				}
			}
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00051394 File Offset: 0x0004F594
		public void Serialize(ref byte data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadByte();
			}
			else
			{
				this._buffer.WriteByte(data);
			}
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x000513CC File Offset: 0x0004F5CC
		public void Serialize(ref SafeInt data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt32LE();
			}
			else
			{
				this._buffer.WriteInt32LE(data);
			}
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00051418 File Offset: 0x0004F618
		public void Serialize(ref SafeFloat data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadFloatLE();
			}
			else
			{
				this._buffer.WriteFloatLE(data);
			}
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00051464 File Offset: 0x0004F664
		public void Serialize(ref byte[] data)
		{
			if (this.isReading)
			{
				int num = (int)this._buffer.ReadByte();
				if (num == 255)
				{
					num = (int)this._buffer.ReadUInt16LE();
				}
				ArraySegment<byte> arraySegment = this._buffer.ReadBytes(num);
				data = new byte[num];
				Array.Copy(arraySegment.Array, arraySegment.Offset, data, 0, num);
			}
			else
			{
				int num2 = data.Length;
				if (num2 >= 65535)
				{
					throw new ArgumentException("Byte array too large for bitstream " + num2);
				}
				if (num2 >= 255)
				{
					this._buffer.WriteByte(byte.MaxValue);
					this._buffer.WriteUInt16LE((ushort)num2);
				}
				else
				{
					this._buffer.WriteByte((byte)num2);
				}
				this._buffer.WriteBytes(data);
			}
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00051540 File Offset: 0x0004F740
		public void Serialize(ref Buffer data)
		{
			if (this.isReading)
			{
				int num = (int)this._buffer.ReadByte();
				if (num == 255)
				{
					num = (int)this._buffer.ReadUInt16LE();
				}
				data = new Buffer(this._buffer.ReadBytes(num), false);
			}
			else
			{
				int length = data.Length;
				if (length >= 65535)
				{
					throw new ArgumentException("Byte array too large for bitstream " + length);
				}
				if (length >= 255)
				{
					this._buffer.WriteByte(byte.MaxValue);
					this._buffer.WriteUInt16LE((ushort)length);
				}
				else
				{
					this._buffer.WriteByte((byte)length);
				}
				this._buffer.WriteBuffer(data);
			}
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00051604 File Offset: 0x0004F804
		public void Serialize(ref ushort data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt16LE();
			}
			else
			{
				this._buffer.WriteUInt16LE(data);
			}
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x0005163C File Offset: 0x0004F83C
		public void Serialize(ref short data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt16LE();
			}
			else
			{
				this._buffer.WriteInt16LE(data);
			}
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00051674 File Offset: 0x0004F874
		public void Serialize(ref uint data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt32LE();
			}
			else
			{
				this._buffer.WriteUInt32LE(data);
			}
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x000516AC File Offset: 0x0004F8AC
		public void Serialize(ref int data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt32LE();
			}
			else
			{
				this._buffer.WriteInt32LE(data);
			}
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x000516E4 File Offset: 0x0004F8E4
		public void Serialize(ref ulong data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt64LE();
			}
			else
			{
				this._buffer.WriteUInt64LE(data);
			}
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0005171C File Offset: 0x0004F91C
		public void Serialize(ref long data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt64LE();
			}
			else
			{
				this._buffer.WriteInt64LE(data);
			}
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x00051754 File Offset: 0x0004F954
		public void Serialize(ref float data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadFloatLE();
			}
			else
			{
				this._buffer.WriteFloatLE(data);
			}
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0005178C File Offset: 0x0004F98C
		public void Serialize(ref double data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadDoubleLE();
			}
			else
			{
				this._buffer.WriteDoubleLE(data);
			}
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x000517C4 File Offset: 0x0004F9C4
		public void Serialize(ref string data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadString();
			}
			else
			{
				this._buffer.WriteString(data);
			}
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x000517FC File Offset: 0x0004F9FC
		public void Serialize(ref Vector2 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x00051818 File Offset: 0x0004FA18
		public void Serialize(ref Vector3 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
			this.Serialize(ref data.z);
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x0005184C File Offset: 0x0004FA4C
		public void Serialize(ref Vector4 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
			this.Serialize(ref data.z);
			this.Serialize(ref data.w);
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x0005188C File Offset: 0x0004FA8C
		public void Serialize(ref Quaternion data)
		{
			if (this.isReading)
			{
				Vector3 euler = default(Vector3);
				this.Serialize(ref euler);
				data = Quaternion.Euler(euler);
			}
			else
			{
				Vector3 eulerAngles = data.eulerAngles;
				this.Serialize(ref eulerAngles);
			}
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x000518D8 File Offset: 0x0004FAD8
		public void Dispose()
		{
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x000518DC File Offset: 0x0004FADC
		public void SerializeFixed8(ref float value, int bits)
		{
			if (this.isReading)
			{
				byte value2 = this._buffer.ReadByte();
				value = Fixed.FromFixed8(value2, bits);
			}
			else
			{
				byte value3 = Fixed.ToFixed8(value, bits);
				this._buffer.WriteByte(value3);
			}
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00051924 File Offset: 0x0004FB24
		public void SerializeFixed16(ref float value, int bits)
		{
			if (this.isReading)
			{
				short value2 = this._buffer.ReadInt16LE();
				value = Fixed.FromFixed16(value2, bits);
			}
			else
			{
				short value3 = Fixed.ToFixed16(value, bits);
				this._buffer.WriteInt16LE(value3);
			}
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0005196C File Offset: 0x0004FB6C
		public void SerializeUInt24(ref uint value)
		{
			if (this.isReading)
			{
				value = 0U;
				value += (uint)((uint)this._buffer.ReadByte() << 16);
				value += (uint)((uint)this._buffer.ReadByte() << 8);
				value += (uint)this._buffer.ReadByte();
			}
			else
			{
				if (value > 16777215U)
				{
					throw new Exception("uint too big to store in 24-bits");
				}
				uint num = (value & 16711680U) >> 16;
				this._buffer.WriteByte((byte)num);
				num = (value & 65280U) >> 8;
				this._buffer.WriteByte((byte)num);
				num = (value & 255U);
				this._buffer.WriteByte((byte)num);
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00051A20 File Offset: 0x0004FC20
		public void Serialize(ref ViewId data)
		{
			this.Serialize(ref data.p);
			this.SerializeUInt24(ref data.n);
		}

		// Token: 0x04000D4F RID: 3407
		private Buffer _buffer;

		// Token: 0x04000D50 RID: 3408
		private int _bufferStart;

		// Token: 0x04000D51 RID: 3409
		private int _bitIndex = -1;

		// Token: 0x04000D52 RID: 3410
		private int _bitShift = -1;
	}
}
