using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001FD RID: 509
	internal abstract class Nat
	{
		// Token: 0x06000D6B RID: 3435 RVA: 0x0004B8D4 File Offset: 0x00049AD4
		public static uint Add(int len, uint[] x, uint[] y, uint[] z)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[i] + (ulong)y[i];
				z[i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0004B910 File Offset: 0x00049B10
		public static uint Add33To(int len, uint x, uint[] z)
		{
			ulong num = (ulong)z[0] + (ulong)x;
			z[0] = (uint)num;
			num >>= 32;
			num += (ulong)z[1] + 1UL;
			z[1] = (uint)num;
			num >>= 32;
			return (num != 0UL) ? Nat.IncAt(len, z, 2) : 0U;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0004B95C File Offset: 0x00049B5C
		public static uint AddBothTo(int len, uint[] x, uint[] y, uint[] z)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[i] + (ulong)y[i] + (ulong)z[i];
				z[i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0004B99C File Offset: 0x00049B9C
		public static uint AddTo(int len, uint[] x, uint[] z)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[i] + (ulong)z[i];
				z[i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0004B9D8 File Offset: 0x00049BD8
		public static uint AddTo(int len, uint[] x, int xOff, uint[] z, int zOff)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[xOff + i] + (ulong)z[zOff + i];
				z[zOff + i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0004BA1C File Offset: 0x00049C1C
		public static uint AddWordAt(int len, uint x, uint[] z, int zPos)
		{
			ulong num = (ulong)x + (ulong)z[zPos];
			z[zPos] = (uint)num;
			num >>= 32;
			return (num != 0UL) ? Nat.IncAt(len, z, zPos + 1) : 0U;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0004BA54 File Offset: 0x00049C54
		public static uint AddWordTo(int len, uint x, uint[] z)
		{
			ulong num = (ulong)x + (ulong)z[0];
			z[0] = (uint)num;
			num >>= 32;
			return (num != 0UL) ? Nat.IncAt(len, z, 1) : 0U;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0004BA8C File Offset: 0x00049C8C
		public static uint[] Copy(int len, uint[] x)
		{
			uint[] array = new uint[len];
			Array.Copy(x, 0, array, 0, len);
			return array;
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0004BAAC File Offset: 0x00049CAC
		public static uint[] Create(int len)
		{
			return new uint[len];
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0004BAB4 File Offset: 0x00049CB4
		public static int Dec(int len, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				if ((z[i] -= 1U) != 4294967295U)
				{
					return 0;
				}
			}
			return -1;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0004BAEC File Offset: 0x00049CEC
		public static int DecAt(int len, uint[] z, int zPos)
		{
			for (int i = zPos; i < len; i++)
			{
				if ((z[i] -= 1U) != 4294967295U)
				{
					return 0;
				}
			}
			return -1;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0004BB24 File Offset: 0x00049D24
		public static bool Eq(int len, uint[] x, uint[] y)
		{
			for (int i = len - 1; i >= 0; i--)
			{
				if (x[i] != y[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0004BB54 File Offset: 0x00049D54
		public static uint[] FromBigInteger(int bits, BigInteger x)
		{
			if (x.SignValue < 0 || x.BitLength > bits)
			{
				throw new ArgumentException();
			}
			int len = bits + 31 >> 5;
			uint[] array = Nat.Create(len);
			int num = 0;
			while (x.SignValue != 0)
			{
				array[num++] = (uint)x.IntValue;
				x = x.ShiftRight(32);
			}
			return array;
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0004BBB8 File Offset: 0x00049DB8
		public static uint GetBit(uint[] x, int bit)
		{
			if (bit == 0)
			{
				return x[0] & 1U;
			}
			int num = bit >> 5;
			if (num < 0 || num >= x.Length)
			{
				return 0U;
			}
			int num2 = bit & 31;
			return x[num] >> num2 & 1U;
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0004BBF8 File Offset: 0x00049DF8
		public static bool Gte(int len, uint[] x, uint[] y)
		{
			for (int i = len - 1; i >= 0; i--)
			{
				uint num = x[i];
				uint num2 = y[i];
				if (num < num2)
				{
					return false;
				}
				if (num > num2)
				{
					return true;
				}
			}
			return true;
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0004BC34 File Offset: 0x00049E34
		public static uint Inc(int len, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				if ((z[i] += 1U) != 0U)
				{
					return 0U;
				}
			}
			return 1U;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0004BC6C File Offset: 0x00049E6C
		public static uint Inc(int len, uint[] x, uint[] z)
		{
			int i = 0;
			while (i < len)
			{
				uint num = x[i] + 1U;
				z[i] = num;
				i++;
				if (num != 0U)
				{
					while (i < len)
					{
						z[i] = x[i];
						i++;
					}
					return 0U;
				}
			}
			return 1U;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0004BCB4 File Offset: 0x00049EB4
		public static uint IncAt(int len, uint[] z, int zPos)
		{
			for (int i = zPos; i < len; i++)
			{
				if ((z[i] += 1U) != 0U)
				{
					return 0U;
				}
			}
			return 1U;
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0004BCEC File Offset: 0x00049EEC
		public static uint IncAt(int len, uint[] z, int zOff, int zPos)
		{
			for (int i = zPos; i < len; i++)
			{
				if ((z[zOff + i] += 1U) != 0U)
				{
					return 0U;
				}
			}
			return 1U;
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0004BD24 File Offset: 0x00049F24
		public static bool IsOne(int len, uint[] x)
		{
			if (x[0] != 1U)
			{
				return false;
			}
			for (int i = 1; i < len; i++)
			{
				if (x[i] != 0U)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0004BD5C File Offset: 0x00049F5C
		public static bool IsZero(int len, uint[] x)
		{
			if (x[0] != 0U)
			{
				return false;
			}
			for (int i = 1; i < len; i++)
			{
				if (x[i] != 0U)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0004BD90 File Offset: 0x00049F90
		public static uint Mul31BothAdd(int len, uint a, uint[] x, uint b, uint[] y, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)a;
			ulong num3 = (ulong)b;
			int num4 = 0;
			do
			{
				num += num2 * (ulong)x[num4] + num3 * (ulong)y[num4] + (ulong)z[zOff + num4];
				z[zOff + num4] = (uint)num;
				num >>= 32;
			}
			while (++num4 < len);
			return (uint)num;
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0004BDE0 File Offset: 0x00049FE0
		public static uint MulWordAddTo(int len, uint x, uint[] y, int yOff, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			int num3 = 0;
			do
			{
				num += num2 * (ulong)y[yOff + num3] + (ulong)z[zOff + num3];
				z[zOff + num3] = (uint)num;
				num >>= 32;
			}
			while (++num3 < len);
			return (uint)num;
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0004BE24 File Offset: 0x0004A024
		public static uint ShiftDownBit(int len, uint[] z, uint c)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = z[num];
				z[num] = (num2 >> 1 | c << 31);
				c = num2;
			}
			return c << 31;
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0004BE5C File Offset: 0x0004A05C
		public static uint ShiftDownBits(int len, uint[] z, int bits, uint c)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = z[num];
				z[num] = (num2 >> bits | c << -bits);
				c = num2;
			}
			return c << -bits;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0004BE9C File Offset: 0x0004A09C
		public static uint ShiftDownBits(int len, uint[] x, int xOff, int bits, uint c, uint[] z, int zOff)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = x[xOff + num];
				z[zOff + num] = (num2 >> bits | c << -bits);
				c = num2;
			}
			return c << -bits;
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0004BEE4 File Offset: 0x0004A0E4
		public static uint ShiftDownWord(int len, uint[] z, uint c)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = z[num];
				z[num] = c;
				c = num2;
			}
			return c;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0004BF10 File Offset: 0x0004A110
		public static uint ShiftUpBit(int len, uint[] x, uint c, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = x[i];
				z[i] = (num << 1 | c >> 31);
				c = num;
			}
			return c >> 31;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0004BF48 File Offset: 0x0004A148
		public static uint ShiftUpBit(int len, uint[] x, int xOff, uint c, uint[] z, int zOff)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = x[xOff + i];
				z[zOff + i] = (num << 1 | c >> 31);
				c = num;
			}
			return c >> 31;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0004BF84 File Offset: 0x0004A184
		public static uint ShiftUpBits(int len, uint[] z, int bits, uint c)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = z[i];
				z[i] = (num << bits | c >> -bits);
				c = num;
			}
			return c >> -bits;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0004BFC4 File Offset: 0x0004A1C4
		public static uint ShiftUpBits(int len, uint[] x, int bits, uint c, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = x[i];
				z[i] = (num << bits | c >> -bits);
				c = num;
			}
			return c >> -bits;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0004C004 File Offset: 0x0004A204
		public static int Sub(int len, uint[] x, uint[] y, uint[] z)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)x[i] - (ulong)y[i]);
				z[i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0004C040 File Offset: 0x0004A240
		public static int Sub33From(int len, uint x, uint[] z)
		{
			long num = (long)((ulong)z[0] - (ulong)x);
			z[0] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[1] - 1UL);
			z[1] = (uint)num;
			num >>= 32;
			return (num != 0L) ? Nat.DecAt(len, z, 2) : 0;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0004C08C File Offset: 0x0004A28C
		public static int SubFrom(int len, uint[] x, uint[] z)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)z[i] - (ulong)x[i]);
				z[i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0004C0C8 File Offset: 0x0004A2C8
		public static int SubFrom(int len, uint[] x, int xOff, uint[] z, int zOff)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)z[zOff + i] - (ulong)x[xOff + i]);
				z[zOff + i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0004C10C File Offset: 0x0004A30C
		public static BigInteger ToBigInteger(int len, uint[] x)
		{
			byte[] array = new byte[len << 2];
			for (int i = 0; i < len; i++)
			{
				uint num = x[i];
				if (num != 0U)
				{
					Pack.UInt32_To_BE(num, array, len - 1 - i << 2);
				}
			}
			return new BigInteger(1, array);
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0004C154 File Offset: 0x0004A354
		public static void Zero(int len, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				z[i] = 0U;
			}
		}

		// Token: 0x04000956 RID: 2390
		private const ulong M = 4294967295UL;
	}
}
