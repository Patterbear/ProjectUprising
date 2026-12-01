using System;
using System.Text;

namespace UnityEngine.Networking
{
	// Token: 0x02000056 RID: 86
	public class NetworkWriter
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x00016090 File Offset: 0x00014290
		public NetworkWriter()
		{
			this.m_Buffer = new NetBuffer();
			if (NetworkWriter.s_Encoding == null)
			{
				NetworkWriter.s_Encoding = new UTF8Encoding();
				NetworkWriter.s_StringWriteBuffer = new byte[32768];
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000160C8 File Offset: 0x000142C8
		public NetworkWriter(byte[] buffer)
		{
			this.m_Buffer = new NetBuffer(buffer);
			if (NetworkWriter.s_Encoding == null)
			{
				NetworkWriter.s_Encoding = new UTF8Encoding();
				NetworkWriter.s_StringWriteBuffer = new byte[32768];
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00016100 File Offset: 0x00014300
		public short Position
		{
			get
			{
				return (short)this.m_Buffer.Position;
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00016110 File Offset: 0x00014310
		public byte[] ToArray()
		{
			byte[] array = new byte[this.m_Buffer.AsArraySegment().Count];
			Array.Copy(this.m_Buffer.AsArraySegment().Array, array, this.m_Buffer.AsArraySegment().Count);
			return array;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00016164 File Offset: 0x00014364
		public byte[] AsArray()
		{
			return this.AsArraySegment().Array;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00016180 File Offset: 0x00014380
		internal ArraySegment<byte> AsArraySegment()
		{
			return this.m_Buffer.AsArraySegment();
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00016190 File Offset: 0x00014390
		public void WritePackedUInt32(uint value)
		{
			if (value <= 240U)
			{
				this.Write((byte)value);
				return;
			}
			if (value <= 2287U)
			{
				this.Write((byte)((value - 240U) / 256U + 241U));
				this.Write((byte)((value - 240U) % 256U));
				return;
			}
			if (value <= 67823U)
			{
				this.Write(249);
				this.Write((byte)((value - 2288U) / 256U));
				this.Write((byte)((value - 2288U) % 256U));
				return;
			}
			if (value <= 16777215U)
			{
				this.Write(250);
				this.Write((byte)(value & 255U));
				this.Write((byte)(value >> 8 & 255U));
				this.Write((byte)(value >> 16 & 255U));
				return;
			}
			this.Write(251);
			this.Write((byte)(value & 255U));
			this.Write((byte)(value >> 8 & 255U));
			this.Write((byte)(value >> 16 & 255U));
			this.Write((byte)(value >> 24 & 255U));
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000162BC File Offset: 0x000144BC
		public void Write(NetworkInstanceId value)
		{
			this.WritePackedUInt32(value.Value);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000162CC File Offset: 0x000144CC
		public void Write(NetworkSceneId value)
		{
			this.WritePackedUInt32(value.Value);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000162DC File Offset: 0x000144DC
		public void Write(byte value)
		{
			this.m_Buffer.WriteByte(value);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000162EC File Offset: 0x000144EC
		public void Write(short value)
		{
			this.m_Buffer.WriteByte2((byte)(value & 255), (byte)(value >> 8 & 255));
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001630C File Offset: 0x0001450C
		public void Write(ushort value)
		{
			this.m_Buffer.WriteByte2((byte)(value & 255), (byte)(value >> 8 & 255));
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001632C File Offset: 0x0001452C
		public void Write(int value)
		{
			this.m_Buffer.WriteByte4((byte)(value & 255), (byte)(value >> 8 & 255), (byte)(value >> 16 & 255), (byte)(value >> 24 & 255));
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00016364 File Offset: 0x00014564
		public void Write(uint value)
		{
			this.m_Buffer.WriteByte4((byte)(value & 255U), (byte)(value >> 8 & 255U), (byte)(value >> 16 & 255U), (byte)(value >> 24 & 255U));
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001639C File Offset: 0x0001459C
		public void Write(float value)
		{
			NetworkWriter.s_FloatConverter.floatValue = value;
			this.Write(NetworkWriter.s_FloatConverter.intValue);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x000163BC File Offset: 0x000145BC
		public void Write(string value)
		{
			if (value == null)
			{
				this.m_Buffer.WriteByte2(0, 0);
				return;
			}
			int byteCount = NetworkWriter.s_Encoding.GetByteCount(value);
			if (byteCount >= 32768)
			{
				throw new IndexOutOfRangeException("Serialize(string) too long: " + value.Length);
			}
			this.Write((ushort)byteCount);
			int bytes = NetworkWriter.s_Encoding.GetBytes(value, 0, value.Length, NetworkWriter.s_StringWriteBuffer, 0);
			this.m_Buffer.WriteBytes(NetworkWriter.s_StringWriteBuffer, (ushort)bytes);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00016444 File Offset: 0x00014644
		public void Write(bool value)
		{
			if (value)
			{
				this.m_Buffer.WriteByte(1);
			}
			else
			{
				this.m_Buffer.WriteByte(0);
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0001646C File Offset: 0x0001466C
		public void WriteBytesAndSize(byte[] buffer, int count)
		{
			if (buffer == null || count == 0)
			{
				this.Write(0);
				return;
			}
			if (count > 65535)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkWriter WriteBytesAndSize: buffer is too large (" + count + ") bytes. The maximum buffer size is 64K bytes.");
				}
				return;
			}
			this.Write((ushort)count);
			this.m_Buffer.WriteBytes(buffer, (ushort)count);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000164D4 File Offset: 0x000146D4
		public void WriteBytesFull(byte[] buffer)
		{
			if (buffer == null)
			{
				this.Write(0);
				return;
			}
			if (buffer.Length > 65535)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkWriter WriteBytes: buffer is too large (" + buffer.Length + ") bytes. The maximum buffer size is 64K bytes.");
				}
				return;
			}
			this.Write((ushort)buffer.Length);
			this.m_Buffer.WriteBytes(buffer, (ushort)buffer.Length);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00016540 File Offset: 0x00014740
		public void Write(Vector2 value)
		{
			this.Write(value.x);
			this.Write(value.y);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0001655C File Offset: 0x0001475C
		public void Write(Vector3 value)
		{
			this.Write(value.x);
			this.Write(value.y);
			this.Write(value.z);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00016588 File Offset: 0x00014788
		public void Write(NetworkHash128 value)
		{
			this.Write(value.i0);
			this.Write(value.i1);
			this.Write(value.i2);
			this.Write(value.i3);
			this.Write(value.i4);
			this.Write(value.i5);
			this.Write(value.i6);
			this.Write(value.i7);
			this.Write(value.i8);
			this.Write(value.i9);
			this.Write(value.i10);
			this.Write(value.i11);
			this.Write(value.i12);
			this.Write(value.i13);
			this.Write(value.i14);
			this.Write(value.i15);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00016668 File Offset: 0x00014868
		public void SeekZero()
		{
			this.m_Buffer.SeekZero();
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00016678 File Offset: 0x00014878
		public void StartMessage(short msgType)
		{
			this.SeekZero();
			this.m_Buffer.WriteByte2(0, 0);
			this.Write(msgType);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00016694 File Offset: 0x00014894
		public void FinishMessage()
		{
			this.m_Buffer.FinishMessage();
		}

		// Token: 0x04000213 RID: 531
		private const int k_MaxStringLength = 32768;

		// Token: 0x04000214 RID: 532
		private NetBuffer m_Buffer;

		// Token: 0x04000215 RID: 533
		private static Encoding s_Encoding;

		// Token: 0x04000216 RID: 534
		private static byte[] s_StringWriteBuffer;

		// Token: 0x04000217 RID: 535
		private static UIntFloat s_FloatConverter;
	}
}
