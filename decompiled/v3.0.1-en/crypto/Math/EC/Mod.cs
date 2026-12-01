using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001F0 RID: 496
	internal abstract class Mod
	{
		// Token: 0x06000D33 RID: 3379 RVA: 0x0004A640 File Offset: 0x00048840
		public static void Invert(uint[] p, uint[] x, uint[] z)
		{
			int num = p.Length;
			if (Nat.IsZero(num, x))
			{
				throw new ArgumentException("cannot be 0", "x");
			}
			if (Nat.IsOne(num, x))
			{
				Array.Copy(x, 0, z, 0, num);
				return;
			}
			uint[] array = Nat.Copy(num, x);
			uint[] array2 = Nat.Create(num);
			array2[0] = 1U;
			int num2 = 0;
			if ((array[0] & 1U) == 0U)
			{
				Mod.InversionStep(p, array, num, array2, ref num2);
			}
			if (Nat.IsOne(num, array))
			{
				Mod.InversionResult(p, num2, array2, z);
				return;
			}
			uint[] array3 = Nat.Copy(num, p);
			uint[] array4 = Nat.Create(num);
			int num3 = 0;
			int num4 = num;
			for (;;)
			{
				while (array[num4 - 1] == 0U && array3[num4 - 1] == 0U)
				{
					num4--;
				}
				if (Nat.Gte(num, array, array3))
				{
					Nat.SubFrom(num, array3, array);
					num2 += Nat.SubFrom(num, array4, array2) - num3;
					Mod.InversionStep(p, array, num4, array2, ref num2);
					if (Nat.IsOne(num, array))
					{
						break;
					}
				}
				else
				{
					Nat.SubFrom(num, array, array3);
					num3 += Nat.SubFrom(num, array2, array4) - num2;
					Mod.InversionStep(p, array3, num4, array4, ref num3);
					if (Nat.IsOne(num, array3))
					{
						goto Block_8;
					}
				}
			}
			Mod.InversionResult(p, num2, array2, z);
			return;
			Block_8:
			Mod.InversionResult(p, num3, array4, z);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0004A798 File Offset: 0x00048998
		public static uint[] Random(uint[] p)
		{
			int num = p.Length;
			Random random = new Random();
			uint[] array = Nat.Create(num);
			uint num2 = p[num - 1];
			num2 |= num2 >> 1;
			num2 |= num2 >> 2;
			num2 |= num2 >> 4;
			num2 |= num2 >> 8;
			num2 |= num2 >> 16;
			do
			{
				byte[] array2 = new byte[num << 2];
				random.NextBytes(array2);
				Pack.BE_To_UInt32(array2, 0, array);
				array[num - 1] &= num2;
			}
			while (Nat.Gte(num, array, p));
			return array;
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0004A814 File Offset: 0x00048A14
		private static void InversionResult(uint[] p, int ac, uint[] a, uint[] z)
		{
			if (ac < 0)
			{
				Nat.Add(p.Length, a, p, z);
			}
			else
			{
				Array.Copy(a, 0, z, 0, p.Length);
			}
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0004A83C File Offset: 0x00048A3C
		private static void InversionStep(uint[] p, uint[] u, int uLen, uint[] x, ref int xc)
		{
			int len = p.Length;
			int num = 0;
			while (u[0] == 0U)
			{
				Nat.ShiftDownWord(uLen, u, 0U);
				num += 32;
			}
			int trailingZeroes = Mod.GetTrailingZeroes(u[0]);
			if (trailingZeroes > 0)
			{
				Nat.ShiftDownBits(uLen, u, trailingZeroes, 0U);
				num += trailingZeroes;
			}
			for (int i = 0; i < num; i++)
			{
				if ((x[0] & 1U) != 0U)
				{
					if (xc < 0)
					{
						xc += (int)Nat.AddTo(len, p, x);
					}
					else
					{
						xc += Nat.SubFrom(len, p, x);
					}
				}
				Nat.ShiftDownBit(len, x, (uint)xc);
			}
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0004A8DC File Offset: 0x00048ADC
		private static int GetTrailingZeroes(uint x)
		{
			int num = 0;
			while ((x & 1U) == 0U)
			{
				x >>= 1;
				num++;
			}
			return num;
		}
	}
}
