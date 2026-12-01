using System;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001CF RID: 463
	internal class SecP256K1Field
	{
		// Token: 0x06000B40 RID: 2880 RVA: 0x00040050 File Offset: 0x0003E250
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat256.Add(x, y, z) != 0U || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00040094 File Offset: 0x0003E294
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(8, x, z) != 0U || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x000400D8 File Offset: 0x0003E2D8
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat256.FromBigInteger(x);
			if (array[7] == 4294967295U && Nat256.Gte(array, SecP256K1Field.P))
			{
				Nat256.SubFrom(SecP256K1Field.P, array);
			}
			return array;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00040114 File Offset: 0x0003E314
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Mul(x, y, array);
			SecP256K1Field.Reduce(array, z);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x00040138 File Offset: 0x0003E338
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if ((Nat256.MulAddTo(x, y, zz) != 0U || (zz[15] == 4294967295U && Nat.Gte(16, zz, SecP256K1Field.PExt))) && Nat.AddTo(SecP256K1Field.PExtInv.Length, SecP256K1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(16, zz, SecP256K1Field.PExtInv.Length);
			}
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00040198 File Offset: 0x0003E398
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat256.IsZero(x))
			{
				Nat256.Zero(z);
			}
			else
			{
				Nat256.Sub(SecP256K1Field.P, x, z);
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x000401C0 File Offset: 0x0003E3C0
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong y = Nat256.Mul33Add(977U, xx, 8, xx, 0, z, 0);
			if (Nat256.Mul33DWordAdd(977U, y, z, 0) != 0U || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00040218 File Offset: 0x0003E418
		public static void Reduce32(uint x, uint[] z)
		{
			if ((x != 0U && Nat256.Mul33WordAdd(977U, x, z, 0) != 0U) || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x00040258 File Offset: 0x0003E458
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Square(x, array);
			SecP256K1Field.Reduce(array, z);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0004027C File Offset: 0x0003E47C
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Square(x, array);
			SecP256K1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat256.Square(z, array);
				SecP256K1Field.Reduce(array, z);
			}
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x000402BC File Offset: 0x0003E4BC
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat256.Sub(x, y, z);
			if (num != 0)
			{
				Nat.Sub33From(8, 977U, z);
			}
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x000402E8 File Offset: 0x0003E4E8
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(8, x, 0U, z) != 0U || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x040008E2 RID: 2274
		private const uint P7 = 4294967295U;

		// Token: 0x040008E3 RID: 2275
		private const uint PExt15 = 4294967295U;

		// Token: 0x040008E4 RID: 2276
		private const uint PInv33 = 977U;

		// Token: 0x040008E5 RID: 2277
		internal static readonly uint[] P = new uint[]
		{
			4294966319U,
			4294967294U,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue
		};

		// Token: 0x040008E6 RID: 2278
		internal static readonly uint[] PExt = new uint[]
		{
			954529U,
			1954U,
			1U,
			0U,
			0U,
			0U,
			0U,
			0U,
			4294965342U,
			4294967293U,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue
		};

		// Token: 0x040008E7 RID: 2279
		private static readonly uint[] PExtInv = new uint[]
		{
			4294012767U,
			4294965341U,
			4294967294U,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			1953U,
			2U
		};
	}
}
