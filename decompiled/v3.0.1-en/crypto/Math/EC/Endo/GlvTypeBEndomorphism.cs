using System;

namespace Org.BouncyCastle.Math.EC.Endo
{
	// Token: 0x020001E7 RID: 487
	public class GlvTypeBEndomorphism : ECEndomorphism, GlvEndomorphism
	{
		// Token: 0x06000C82 RID: 3202 RVA: 0x000455D4 File Offset: 0x000437D4
		public GlvTypeBEndomorphism(ECCurve curve, GlvTypeBParameters parameters)
		{
			this.m_curve = curve;
			this.m_parameters = parameters;
			this.m_pointMap = new ScaleXPointMap(curve.FromBigInteger(parameters.Beta));
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00045604 File Offset: 0x00043804
		public virtual BigInteger[] DecomposeScalar(BigInteger k)
		{
			int bits = this.m_parameters.Bits;
			BigInteger bigInteger = this.CalculateB(k, this.m_parameters.G1, bits);
			BigInteger bigInteger2 = this.CalculateB(k, this.m_parameters.G2, bits);
			BigInteger[] v = this.m_parameters.V1;
			BigInteger[] v2 = this.m_parameters.V2;
			BigInteger bigInteger3 = k.Subtract(bigInteger.Multiply(v[0]).Add(bigInteger2.Multiply(v2[0])));
			BigInteger bigInteger4 = bigInteger.Multiply(v[1]).Add(bigInteger2.Multiply(v2[1])).Negate();
			return new BigInteger[]
			{
				bigInteger3,
				bigInteger4
			};
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x000456B0 File Offset: 0x000438B0
		public virtual ECPointMap PointMap
		{
			get
			{
				return this.m_pointMap;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x000456B8 File Offset: 0x000438B8
		public virtual bool HasEfficientPointMap
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x000456BC File Offset: 0x000438BC
		protected virtual BigInteger CalculateB(BigInteger k, BigInteger g, int t)
		{
			bool flag = g.SignValue < 0;
			BigInteger bigInteger = k.Multiply(g.Abs());
			bool flag2 = bigInteger.TestBit(t - 1);
			bigInteger = bigInteger.ShiftRight(t);
			if (flag2)
			{
				bigInteger = bigInteger.Add(BigInteger.One);
			}
			return (!flag) ? bigInteger : bigInteger.Negate();
		}

		// Token: 0x0400091F RID: 2335
		protected readonly ECCurve m_curve;

		// Token: 0x04000920 RID: 2336
		protected readonly GlvTypeBParameters m_parameters;

		// Token: 0x04000921 RID: 2337
		protected readonly ECPointMap m_pointMap;
	}
}
