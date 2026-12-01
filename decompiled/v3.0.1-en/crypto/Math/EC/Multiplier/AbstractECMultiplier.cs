using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001F1 RID: 497
	public abstract class AbstractECMultiplier : ECMultiplier
	{
		// Token: 0x06000D39 RID: 3385 RVA: 0x0004A90C File Offset: 0x00048B0C
		public virtual ECPoint Multiply(ECPoint p, BigInteger k)
		{
			int signValue = k.SignValue;
			if (signValue == 0 || p.IsInfinity)
			{
				return p.Curve.Infinity;
			}
			ECPoint ecpoint = this.MultiplyPositive(p, k.Abs());
			ECPoint p2 = (signValue <= 0) ? ecpoint.Negate() : ecpoint;
			return ECAlgorithms.ValidatePoint(p2);
		}

		// Token: 0x06000D3A RID: 3386
		protected abstract ECPoint MultiplyPositive(ECPoint p, BigInteger k);
	}
}
