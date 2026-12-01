using System;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001BF RID: 447
	internal class SecP192K1Field
	{
		// Token: 0x06000A6B RID: 2667 RVA: 0x0003C280 File Offset: 0x0003A480
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat192.Add(x, y, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0003C2C4 File Offset: 0x0003A4C4
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(6, x, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0003C308 File Offset: 0x0003A508
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat192.FromBigInteger(x);
			if (array[5] == 4294967295U && Nat192.Gte(array, SecP192K1Field.P))
			{
				Nat192.SubFrom(SecP192K1Field.P, array);
			}
			return array;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0003C344 File Offset: 0x0003A544
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Mul(x, y, array);
			SecP192K1Field.Reduce(array, z);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0003C368 File Offset: 0x0003A568
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if ((Nat192.MulAddTo(x, y, zz) != 0U || (zz[11] == 4294967295U && Nat.Gte(12, zz, SecP192K1Field.PExt))) && Nat.AddTo(SecP192K1Field.PExtInv.Length, SecP192K1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(12, zz, SecP192K1Field.PExtInv.Length);
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0003C3C8 File Offset: 0x0003A5C8
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat192.IsZero(x))
			{
				Nat192.Zero(z);
			}
			else
			{
				Nat192.Sub(SecP192K1Field.P, x, z);
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0003C3F0 File Offset: 0x0003A5F0
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong y = Nat192.Mul33Add(4553U, xx, 6, xx, 0, z, 0);
			if (Nat192.Mul33DWordAdd(4553U, y, z, 0) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0003C448 File Offset: 0x0003A648
		public static void Reduce32(uint x, uint[] z)
		{
			if ((x != 0U && Nat192.Mul33WordAdd(4553U, x, z, 0) != 0U) || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0003C488 File Offset: 0x0003A688
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Square(x, array);
			SecP192K1Field.Reduce(array, z);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0003C4AC File Offset: 0x0003A6AC
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Square(x, array);
			SecP192K1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat192.Square(z, array);
				SecP192K1Field.Reduce(array, z);
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0003C4EC File Offset: 0x0003A6EC
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat192.Sub(x, y, z);
			if (num != 0)
			{
				Nat.Sub33From(6, 4553U, z);
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0003C518 File Offset: 0x0003A718
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(6, x, 0U, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x040008B7 RID: 2231
		private const uint P5 = 4294967295U;

		// Token: 0x040008B8 RID: 2232
		private const uint PExt11 = 4294967295U;

		// Token: 0x040008B9 RID: 2233
		private const uint PInv33 = 4553U;

		// Token: 0x040008BA RID: 2234
		internal static readonly uint[] P = new uint[]
		{
			4294962743U,
			4294967294U,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue
		};

		// Token: 0x040008BB RID: 2235
		internal static readonly uint[] PExt = new uint[]
		{
			20729809U,
			9106U,
			1U,
			0U,
			0U,
			0U,
			4294958190U,
			4294967293U,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue
		};

		// Token: 0x040008BC RID: 2236
		private static readonly uint[] PExtInv = new uint[]
		{
			4274237487U,
			4294958189U,
			4294967294U,
			uint.MaxValue,
			uint.MaxValue,
			uint.MaxValue,
			9105U,
			2U
		};
	}
}
