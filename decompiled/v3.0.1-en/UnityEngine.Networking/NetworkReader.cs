using System;
using System.Text;

namespace UnityEngine.Networking
{
	// Token: 0x0200002E RID: 46
	public class NetworkReader
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x0000F590 File Offset: 0x0000D790
		public NetworkReader(NetworkWriter writer)
		{
			this.m_buf = new NetBuffer(writer.AsArray());
			NetworkReader.Initialize();
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000F5B0 File Offset: 0x0000D7B0
		public NetworkReader(byte[] buffer)
		{
			this.m_buf = new NetBuffer(buffer);
			NetworkReader.Initialize();
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000F5CC File Offset: 0x0000D7CC
		private static void Initialize()
		{
			if (NetworkReader.s_Encoding == null)
			{
				NetworkReader.s_StringReaderBuffer = new byte[1024];
				NetworkReader.s_Encoding = new UTF8Encoding();
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000F5F4 File Offset: 0x0000D7F4
		public uint Position
		{
			get
			{
				return this.m_buf.Position;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000F604 File Offset: 0x0000D804
		public void SeekZero()
		{
			this.m_buf.SeekZero();
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000F614 File Offset: 0x0000D814
		internal void Replace(byte[] buffer)
		{
			this.m_buf.Replace(buffer);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000F624 File Offset: 0x0000D824
		public uint ReadPackedUInt32()
		{
			byte b = this.ReadByte();
			if (b < 241)
			{
				return (uint)b;
			}
			byte b2 = this.ReadByte();
			if (b >= 241 && b <= 248)
			{
				return 240U + 256U * (uint)(b - 241) + (uint)b2;
			}
			byte b3 = this.ReadByte();
			if (b == 249)
			{
				return 2288U + 256U * (uint)b2 + (uint)b3;
			}
			byte b4 = this.ReadByte();
			if (b == 250)
			{
				return (uint)((int)b2 + ((int)b3 << 8) + ((int)b4 << 16));
			}
			byte b5 = this.ReadByte();
			if (b >= 251)
			{
				return (uint)((int)b2 + ((int)b3 << 8) + ((int)b4 << 16) + ((int)b5 << 24));
			}
			throw new IndexOutOfRangeException("ReadPackedUInt32() failure: " + b);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000F6F0 File Offset: 0x0000D8F0
		public NetworkInstanceId ReadNetworkId()
		{
			return new NetworkInstanceId(this.ReadPackedUInt32());
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000F700 File Offset: 0x0000D900
		public NetworkSceneId ReadSceneId()
		{
			return new NetworkSceneId(this.ReadPackedUInt32());
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000F710 File Offset: 0x0000D910
		public byte ReadByte()
		{
			return this.m_buf.ReadByte();
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000F720 File Offset: 0x0000D920
		public short ReadInt16()
		{
			ushort num = 0;
			num |= (ushort)this.m_buf.ReadByte();
			num |= (ushort)(this.m_buf.ReadByte() << 8);
			return (short)num;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000F754 File Offset: 0x0000D954
		public ushort ReadUInt16()
		{
			ushort num = 0;
			num |= (ushort)this.m_buf.ReadByte();
			return num | (ushort)(this.m_buf.ReadByte() << 8);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000F788 File Offset: 0x0000D988
		public int ReadInt32()
		{
			uint num = 0U;
			num |= (uint)this.m_buf.ReadByte();
			num |= (uint)((uint)this.m_buf.ReadByte() << 8);
			num |= (uint)((uint)this.m_buf.ReadByte() << 16);
			return (int)(num | (uint)((uint)this.m_buf.ReadByte() << 24));
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000F7D8 File Offset: 0x0000D9D8
		public uint ReadUInt32()
		{
			uint num = 0U;
			num |= (uint)this.m_buf.ReadByte();
			num |= (uint)((uint)this.m_buf.ReadByte() << 8);
			num |= (uint)((uint)this.m_buf.ReadByte() << 16);
			return num | (uint)((uint)this.m_buf.ReadByte() << 24);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000F828 File Offset: 0x0000DA28
		public float ReadSingle()
		{
			uint value = this.ReadUInt32();
			return FloatConversion.ToSingle(value);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000F844 File Offset: 0x0000DA44
		public string ReadString()
		{
			ushort num = this.ReadUInt16();
			if (num == 0)
			{
				return string.Empty;
			}
			if (num >= 32768)
			{
				throw new IndexOutOfRangeException("ReadString() too long: " + num);
			}
			while ((int)num > NetworkReader.s_StringReaderBuffer.Length)
			{
				NetworkReader.s_StringReaderBuffer = new byte[NetworkReader.s_StringReaderBuffer.Length * 2];
			}
			this.m_buf.ReadBytes(NetworkReader.s_StringReaderBuffer, (uint)num);
			char[] chars = NetworkReader.s_Encoding.GetChars(NetworkReader.s_StringReaderBuffer, 0, (int)num);
			return new string(chars);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000F8D4 File Offset: 0x0000DAD4
		public bool ReadBoolean()
		{
			int num = (int)this.m_buf.ReadByte();
			return num == 1;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000F8F4 File Offset: 0x0000DAF4
		public byte[] ReadBytes(int count)
		{
			if (count < 0)
			{
				throw new IndexOutOfRangeException("NetworkReader ReadBytes " + count);
			}
			byte[] array = new byte[count];
			this.m_buf.ReadBytes(array, (uint)count);
			return array;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000F934 File Offset: 0x0000DB34
		public byte[] ReadBytesAndSize()
		{
			ushort num = this.ReadUInt16();
			if (num == 0)
			{
				return null;
			}
			return this.ReadBytes((int)num);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000F958 File Offset: 0x0000DB58
		public Vector2 ReadVector2()
		{
			return new Vector2(this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000F96C File Offset: 0x0000DB6C
		public Vector3 ReadVector3()
		{
			return new Vector3(this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000F988 File Offset: 0x0000DB88
		public NetworkHash128 ReadNetworkHash128()
		{
			NetworkHash128 result;
			result.i0 = this.ReadByte();
			result.i1 = this.ReadByte();
			result.i2 = this.ReadByte();
			result.i3 = this.ReadByte();
			result.i4 = this.ReadByte();
			result.i5 = this.ReadByte();
			result.i6 = this.ReadByte();
			result.i7 = this.ReadByte();
			result.i8 = this.ReadByte();
			result.i9 = this.ReadByte();
			result.i10 = this.ReadByte();
			result.i11 = this.ReadByte();
			result.i12 = this.ReadByte();
			result.i13 = this.ReadByte();
			result.i14 = this.ReadByte();
			result.i15 = this.ReadByte();
			return result;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000FA68 File Offset: 0x0000DC68
		public override string ToString()
		{
			return this.m_buf.ToString();
		}

		// Token: 0x0400016D RID: 365
		private const int k_MaxStringLength = 32768;

		// Token: 0x0400016E RID: 366
		private const int k_InitialStringBufferSize = 1024;

		// Token: 0x0400016F RID: 367
		private NetBuffer m_buf;

		// Token: 0x04000170 RID: 368
		private static byte[] s_StringReaderBuffer;

		// Token: 0x04000171 RID: 369
		private static Encoding s_Encoding;
	}
}
