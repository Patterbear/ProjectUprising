using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Modes.Gcm
{
	// Token: 0x0200012B RID: 299
	internal abstract class GcmUtilities
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x000246AC File Offset: 0x000228AC
		private static uint[] GenerateLookup()
		{
			uint[] array = new uint[256];
			for (int i = 0; i < 256; i++)
			{
				uint num = 0U;
				for (int j = 7; j >= 0; j--)
				{
					if ((i & 1 << j) != 0)
					{
						num ^= 3774873600U >> 7 - j;
					}
				}
				array[i] = num;
			}
			return array;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00024710 File Offset: 0x00022910
		internal static uint[] OneAsUints()
		{
			uint[] array = new uint[4];
			array[0] = 2147483648U;
			return array;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00024730 File Offset: 0x00022930
		internal static void AsBytes(uint[] x, byte[] z)
		{
			Pack.UInt32_To_BE(x, z, 0);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0002473C File Offset: 0x0002293C
		internal static uint[] AsUints(byte[] bs)
		{
			uint[] array = new uint[4];
			Pack.BE_To_UInt32(bs, 0, array);
			return array;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0002475C File Offset: 0x0002295C
		internal static void Multiply(byte[] x, byte[] y)
		{
			uint[] x2 = GcmUtilities.AsUints(x);
			uint[] y2 = GcmUtilities.AsUints(y);
			GcmUtilities.Multiply(x2, y2);
			GcmUtilities.AsBytes(x2, x);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00024788 File Offset: 0x00022988
		internal static void Multiply(uint[] x, uint[] y)
		{
			uint num = x[0];
			uint num2 = x[1];
			uint num3 = x[2];
			uint num4 = x[3];
			uint num5 = 0U;
			uint num6 = 0U;
			uint num7 = 0U;
			uint num8 = 0U;
			for (int i = 0; i < 4; i++)
			{
				int num9 = (int)y[i];
				for (int j = 0; j < 32; j++)
				{
					uint num10 = (uint)(num9 >> 31);
					num9 <<= 1;
					num5 ^= (num & num10);
					num6 ^= (num2 & num10);
					num7 ^= (num3 & num10);
					num8 ^= (num4 & num10);
					uint num11 = (uint)((int)((int)num4 << 31) >> 8);
					num4 = (num4 >> 1 | num3 << 31);
					num3 = (num3 >> 1 | num2 << 31);
					num2 = (num2 >> 1 | num << 31);
					num = (num >> 1 ^ (num11 & 3774873600U));
				}
			}
			x[0] = num5;
			x[1] = num6;
			x[2] = num7;
			x[3] = num8;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0002485C File Offset: 0x00022A5C
		internal static void MultiplyP(uint[] x)
		{
			uint num = (uint)((int)GcmUtilities.ShiftRight(x) >> 8);
			x[0] ^= (num & 3774873600U);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00024884 File Offset: 0x00022A84
		internal static void MultiplyP8(uint[] x)
		{
			uint num = GcmUtilities.ShiftRightN(x, 8);
			x[0] ^= GcmUtilities.LOOKUP[(int)((UIntPtr)(num >> 24))];
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000248B0 File Offset: 0x00022AB0
		internal static uint ShiftRight(uint[] x)
		{
			uint num = x[0];
			x[0] = num >> 1;
			uint num2 = num << 31;
			num = x[1];
			x[1] = (num >> 1 | num2);
			num2 = num << 31;
			num = x[2];
			x[2] = (num >> 1 | num2);
			num2 = num << 31;
			num = x[3];
			x[3] = (num >> 1 | num2);
			return num << 31;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00024900 File Offset: 0x00022B00
		internal static uint ShiftRightN(uint[] x, int n)
		{
			uint num = x[0];
			int num2 = 32 - n;
			x[0] = num >> n;
			uint num3 = num << num2;
			num = x[1];
			x[1] = (num >> n | num3);
			num3 = num << num2;
			num = x[2];
			x[2] = (num >> n | num3);
			num3 = num << num2;
			num = x[3];
			x[3] = (num >> n | num3);
			return num << num2;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00024968 File Offset: 0x00022B68
		internal static void Xor(byte[] x, byte[] y)
		{
			int num = 0;
			do
			{
				int num2 = num;
				x[num2] ^= y[num];
				num++;
				int num3 = num;
				x[num3] ^= y[num];
				num++;
				int num4 = num;
				x[num4] ^= y[num];
				num++;
				int num5 = num;
				x[num5] ^= y[num];
				num++;
			}
			while (num < 16);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x000249CC File Offset: 0x00022BCC
		internal static void Xor(byte[] x, byte[] y, int yOff, int yLen)
		{
			while (--yLen >= 0)
			{
				int num = yLen;
				x[num] ^= y[yOff + yLen];
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000249F0 File Offset: 0x00022BF0
		internal static void Xor(uint[] x, uint[] y)
		{
			x[0] ^= y[0];
			x[1] ^= y[1];
			x[2] ^= y[2];
			x[3] ^= y[3];
		}

		// Token: 0x040005A8 RID: 1448
		private const uint E1 = 3774873600U;

		// Token: 0x040005A9 RID: 1449
		private const ulong E1L = 16212958658533785600UL;

		// Token: 0x040005AA RID: 1450
		private static readonly uint[] LOOKUP = GcmUtilities.GenerateLookup();
	}
}
