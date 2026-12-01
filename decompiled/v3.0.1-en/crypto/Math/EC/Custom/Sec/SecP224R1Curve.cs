using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001CA RID: 458
	internal class SecP224R1Curve : AbstractFpCurve
	{
		// Token: 0x06000AFC RID: 2812 RVA: 0x0003ED44 File Offset: 0x0003CF44
		public SecP224R1Curve() : base(SecP224R1Curve.q)
		{
			this.m_infinity = new SecP224R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFE")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("B4050A850C04B3ABF54132565044B0B7D7BFD8BA270B39432355FFB4")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFF16A2E0B8F03E13DD29455C5C2A3D"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0003EDE4 File Offset: 0x0003CFE4
		protected override ECCurve CloneCurve()
		{
			return new SecP224R1Curve();
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0003EDEC File Offset: 0x0003CFEC
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x0003EE0C File Offset: 0x0003D00C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0003EE14 File Offset: 0x0003D014
		public override int FieldSize
		{
			get
			{
				return SecP224R1Curve.q.BitLength;
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0003EE20 File Offset: 0x0003D020
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP224R1FieldElement(x);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0003EE28 File Offset: 0x0003D028
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP224R1Point(this, x, y, withCompression);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0003EE34 File Offset: 0x0003D034
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP224R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008D5 RID: 2261
		private const int SecP224R1_DEFAULT_COORDS = 2;

		// Token: 0x040008D6 RID: 2262
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF000000000000000000000001"));

		// Token: 0x040008D7 RID: 2263
		protected readonly SecP224R1Point m_infinity;
	}
}
