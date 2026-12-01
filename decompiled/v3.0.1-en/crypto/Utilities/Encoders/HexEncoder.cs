using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x0200021B RID: 539
	public class HexEncoder : IEncoder
	{
		// Token: 0x06000DFD RID: 3581 RVA: 0x0004ECC0 File Offset: 0x0004CEC0
		public HexEncoder()
		{
			this.InitialiseDecodingTable();
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0004ECF8 File Offset: 0x0004CEF8
		protected void InitialiseDecodingTable()
		{
			Arrays.Fill(this.decodingTable, byte.MaxValue);
			for (int i = 0; i < this.encodingTable.Length; i++)
			{
				this.decodingTable[(int)this.encodingTable[i]] = (byte)i;
			}
			this.decodingTable[65] = this.decodingTable[97];
			this.decodingTable[66] = this.decodingTable[98];
			this.decodingTable[67] = this.decodingTable[99];
			this.decodingTable[68] = this.decodingTable[100];
			this.decodingTable[69] = this.decodingTable[101];
			this.decodingTable[70] = this.decodingTable[102];
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0004EDAC File Offset: 0x0004CFAC
		public int Encode(byte[] data, int off, int length, Stream outStream)
		{
			for (int i = off; i < off + length; i++)
			{
				int num = (int)data[i];
				outStream.WriteByte(this.encodingTable[num >> 4]);
				outStream.WriteByte(this.encodingTable[num & 15]);
			}
			return length * 2;
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0004EDF8 File Offset: 0x0004CFF8
		private static bool Ignore(char c)
		{
			return c == '\n' || c == '\r' || c == '\t' || c == ' ';
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0004EE1C File Offset: 0x0004D01C
		public int DecodeString(string data, Stream outStream)
		{
			int num = 0;
			int i;
			for (i = data.Length; i > 0; i--)
			{
				if (!HexEncoder.Ignore(data[i - 1]))
				{
					break;
				}
			}
			int j = 0;
			while (j < i)
			{
				while (j < i && HexEncoder.Ignore(data[j]))
				{
					j++;
				}
				byte b = this.decodingTable[(int)data[j++]];
				while (j < i && HexEncoder.Ignore(data[j]))
				{
					j++;
				}
				byte b2 = this.decodingTable[(int)data[j++]];
				if ((b | b2) >= 128)
				{
					throw new IOException("invalid characters encountered in Hex data");
				}
				outStream.WriteByte((byte)((int)b << 4 | (int)b2));
				num++;
			}
			return num;
		}

		// Token: 0x04000981 RID: 2433
		protected readonly byte[] encodingTable = new byte[]
		{
			48,
			49,
			50,
			51,
			52,
			53,
			54,
			55,
			56,
			57,
			97,
			98,
			99,
			100,
			101,
			102
		};

		// Token: 0x04000982 RID: 2434
		protected readonly byte[] decodingTable = new byte[128];
	}
}
