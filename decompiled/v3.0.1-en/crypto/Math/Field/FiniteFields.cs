using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x020001FF RID: 511
	public abstract class FiniteFields
	{
		// Token: 0x06000D93 RID: 3475 RVA: 0x0004C1BC File Offset: 0x0004A3BC
		public static IPolynomialExtensionField GetBinaryExtensionField(int[] exponents)
		{
			if (exponents[0] != 0)
			{
				throw new ArgumentException("Irreducible polynomials in GF(2) must have constant term", "exponents");
			}
			for (int i = 1; i < exponents.Length; i++)
			{
				if (exponents[i] <= exponents[i - 1])
				{
					throw new ArgumentException("Polynomial exponents must be montonically increasing", "exponents");
				}
			}
			return new GenericPolynomialExtensionField(FiniteFields.GF_2, new GF2Polynomial(exponents));
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0004C224 File Offset: 0x0004A424
		public static IFiniteField GetPrimeField(BigInteger characteristic)
		{
			int bitLength = characteristic.BitLength;
			if (characteristic.SignValue <= 0 || bitLength < 2)
			{
				throw new ArgumentException("Must be >= 2", "characteristic");
			}
			if (bitLength < 3)
			{
				int intValue = characteristic.IntValue;
				if (intValue == 2)
				{
					return FiniteFields.GF_2;
				}
				if (intValue == 3)
				{
					return FiniteFields.GF_3;
				}
			}
			return new PrimeField(characteristic);
		}

		// Token: 0x04000958 RID: 2392
		internal static readonly IFiniteField GF_2 = new PrimeField(BigInteger.ValueOf(2L));

		// Token: 0x04000959 RID: 2393
		internal static readonly IFiniteField GF_3 = new PrimeField(BigInteger.ValueOf(3L));
	}
}
