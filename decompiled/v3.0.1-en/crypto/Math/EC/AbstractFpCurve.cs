using System;
using Org.BouncyCastle.Math.Field;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001B3 RID: 435
	public abstract class AbstractFpCurve : ECCurve
	{
		// Token: 0x060009CF RID: 2511 RVA: 0x00036FE8 File Offset: 0x000351E8
		protected AbstractFpCurve(BigInteger q) : base(FiniteFields.GetPrimeField(q))
		{
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00036FF8 File Offset: 0x000351F8
		protected override ECPoint DecompressPoint(int yTilde, BigInteger X1)
		{
			ECFieldElement ecfieldElement = this.FromBigInteger(X1);
			ECFieldElement ecfieldElement2 = ecfieldElement.Square().Add(this.A).Multiply(ecfieldElement).Add(this.B);
			ECFieldElement ecfieldElement3 = ecfieldElement2.Sqrt();
			if (ecfieldElement3 == null)
			{
				throw new ArgumentException("Invalid point compression");
			}
			if (ecfieldElement3.TestBitZero() != (yTilde == 1))
			{
				ecfieldElement3 = ecfieldElement3.Negate();
			}
			return this.CreateRawPoint(ecfieldElement, ecfieldElement3, true);
		}
	}
}
