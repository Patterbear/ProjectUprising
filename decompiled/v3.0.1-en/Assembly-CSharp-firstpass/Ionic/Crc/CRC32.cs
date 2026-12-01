using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Ionic.Crc
{
	// Token: 0x02000286 RID: 646
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000C")]
	[ComVisible(true)]
	public class CRC32
	{
		// Token: 0x06000CF0 RID: 3312 RVA: 0x0002D90C File Offset: 0x0002BB0C
		public CRC32() : this(false)
		{
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0002D918 File Offset: 0x0002BB18
		public CRC32(bool reverseBits) : this(-306674912, reverseBits)
		{
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0002D928 File Offset: 0x0002BB28
		public CRC32(int polynomial, bool reverseBits)
		{
			this.reverseBits = reverseBits;
			this.dwPolynomial = (uint)polynomial;
			this.GenerateLookupTable();
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x0002D94C File Offset: 0x0002BB4C
		public long TotalBytesRead
		{
			get
			{
				return this._TotalBytesRead;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0002D954 File Offset: 0x0002BB54
		public int Crc32Result
		{
			get
			{
				return (int)(~(int)this._register);
			}
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0002D960 File Offset: 0x0002BB60
		public int GetCrc32(Stream input)
		{
			return this.GetCrc32AndCopy(input, null);
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0002D96C File Offset: 0x0002BB6C
		public int GetCrc32AndCopy(Stream input, Stream output)
		{
			if (input == null)
			{
				throw new Exception("The input stream must not be null.");
			}
			byte[] array = new byte[8192];
			int count = 8192;
			this._TotalBytesRead = 0L;
			int i = input.Read(array, 0, count);
			if (output != null)
			{
				output.Write(array, 0, i);
			}
			this._TotalBytesRead += (long)i;
			while (i > 0)
			{
				this.SlurpBlock(array, 0, i);
				i = input.Read(array, 0, count);
				if (output != null)
				{
					output.Write(array, 0, i);
				}
				this._TotalBytesRead += (long)i;
			}
			return (int)(~(int)this._register);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0002DA10 File Offset: 0x0002BC10
		public int ComputeCrc32(int W, byte B)
		{
			return this._InternalComputeCrc32((uint)W, B);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0002DA1C File Offset: 0x0002BC1C
		internal int _InternalComputeCrc32(uint W, byte B)
		{
			return (int)(this.crc32Table[(int)((UIntPtr)((W ^ (uint)B) & 255U))] ^ W >> 8);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0002DA34 File Offset: 0x0002BC34
		public void SlurpBlock(byte[] block, int offset, int count)
		{
			if (block == null)
			{
				throw new Exception("The data buffer must not be null.");
			}
			for (int i = 0; i < count; i++)
			{
				int num = offset + i;
				byte b = block[num];
				if (this.reverseBits)
				{
					uint num2 = this._register >> 24 ^ (uint)b;
					this._register = (this._register << 8 ^ this.crc32Table[(int)((UIntPtr)num2)]);
				}
				else
				{
					uint num3 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8 ^ this.crc32Table[(int)((UIntPtr)num3)]);
				}
			}
			this._TotalBytesRead += (long)count;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0002DAD8 File Offset: 0x0002BCD8
		public void UpdateCRC(byte b)
		{
			if (this.reverseBits)
			{
				uint num = this._register >> 24 ^ (uint)b;
				this._register = (this._register << 8 ^ this.crc32Table[(int)((UIntPtr)num)]);
			}
			else
			{
				uint num2 = (this._register & 255U) ^ (uint)b;
				this._register = (this._register >> 8 ^ this.crc32Table[(int)((UIntPtr)num2)]);
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0002DB40 File Offset: 0x0002BD40
		public void UpdateCRC(byte b, int n)
		{
			while (n-- > 0)
			{
				if (this.reverseBits)
				{
					uint num = this._register >> 24 ^ (uint)b;
					this._register = (this._register << 8 ^ this.crc32Table[(int)((UIntPtr)((num < 0U) ? (num + 256U) : num))]);
				}
				else
				{
					uint num2 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8 ^ this.crc32Table[(int)((UIntPtr)((num2 < 0U) ? (num2 + 256U) : num2))]);
				}
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0002DBE0 File Offset: 0x0002BDE0
		private static uint ReverseBits(uint data)
		{
			uint num = (data & 1431655765U) << 1 | (data >> 1 & 1431655765U);
			num = ((num & 858993459U) << 2 | (num >> 2 & 858993459U));
			num = ((num & 252645135U) << 4 | (num >> 4 & 252645135U));
			return num << 24 | (num & 65280U) << 8 | (num >> 8 & 65280U) | num >> 24;
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0002DC4C File Offset: 0x0002BE4C
		private static byte ReverseBits(byte data)
		{
			uint num = (uint)data * 131586U;
			uint num2 = 17055760U;
			uint num3 = num & num2;
			uint num4 = num << 2 & num2 << 1;
			return (byte)(16781313U * (num3 + num4) >> 24);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0002DC80 File Offset: 0x0002BE80
		private void GenerateLookupTable()
		{
			this.crc32Table = new uint[256];
			byte b = 0;
			do
			{
				uint num = (uint)b;
				for (byte b2 = 8; b2 > 0; b2 -= 1)
				{
					if ((num & 1U) == 1U)
					{
						num = (num >> 1 ^ this.dwPolynomial);
					}
					else
					{
						num >>= 1;
					}
				}
				if (this.reverseBits)
				{
					this.crc32Table[(int)CRC32.ReverseBits(b)] = CRC32.ReverseBits(num);
				}
				else
				{
					this.crc32Table[(int)b] = num;
				}
				b += 1;
			}
			while (b != 0);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0002DD08 File Offset: 0x0002BF08
		private uint gf2_matrix_times(uint[] matrix, uint vec)
		{
			uint num = 0U;
			int num2 = 0;
			while (vec != 0U)
			{
				if ((vec & 1U) == 1U)
				{
					num ^= matrix[num2];
				}
				vec >>= 1;
				num2++;
			}
			return num;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0002DD40 File Offset: 0x0002BF40
		private void gf2_matrix_square(uint[] square, uint[] mat)
		{
			for (int i = 0; i < 32; i++)
			{
				square[i] = this.gf2_matrix_times(mat, mat[i]);
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0002DD70 File Offset: 0x0002BF70
		public void Combine(int crc, int length)
		{
			uint[] array = new uint[32];
			uint[] array2 = new uint[32];
			if (length == 0)
			{
				return;
			}
			uint num = ~this._register;
			array2[0] = this.dwPolynomial;
			uint num2 = 1U;
			for (int i = 1; i < 32; i++)
			{
				array2[i] = num2;
				num2 <<= 1;
			}
			this.gf2_matrix_square(array, array2);
			this.gf2_matrix_square(array2, array);
			uint num3 = (uint)length;
			do
			{
				this.gf2_matrix_square(array, array2);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array, num);
				}
				num3 >>= 1;
				if (num3 == 0U)
				{
					break;
				}
				this.gf2_matrix_square(array2, array);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array2, num);
				}
				num3 >>= 1;
			}
			while (num3 != 0U);
			num ^= (uint)crc;
			this._register = ~num;
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0002DE44 File Offset: 0x0002C044
		public void Reset()
		{
			this._register = uint.MaxValue;
		}

		// Token: 0x0400092E RID: 2350
		private const int BUFFER_SIZE = 8192;

		// Token: 0x0400092F RID: 2351
		private uint dwPolynomial;

		// Token: 0x04000930 RID: 2352
		private long _TotalBytesRead;

		// Token: 0x04000931 RID: 2353
		private bool reverseBits;

		// Token: 0x04000932 RID: 2354
		private uint[] crc32Table;

		// Token: 0x04000933 RID: 2355
		private uint _register = uint.MaxValue;
	}
}
