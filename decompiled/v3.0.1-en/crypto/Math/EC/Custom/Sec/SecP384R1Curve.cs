using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001D6 RID: 470
	internal class SecP384R1Curve : AbstractFpCurve
	{
		// Token: 0x06000B9E RID: 2974 RVA: 0x00041D7C File Offset: 0x0003FF7C
		public SecP384R1Curve() : base(SecP384R1Curve.q)
		{
			this.m_infinity = new SecP384R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFF0000000000000000FFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("B3312FA7E23EE7E4988E056BE3F82D19181D9C6EFE8141120314088F5013875AC656398D8A2ED19D2A85C8EDD3EC2AEF")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFC7634D81F4372DDF581A0DB248B0A77AECEC196ACCC52973"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00041E1C File Offset: 0x0004001C
		protected override ECCurve CloneCurve()
		{
			return new SecP384R1Curve();
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00041E24 File Offset: 0x00040024
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00041E44 File Offset: 0x00040044
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00041E4C File Offset: 0x0004004C
		public override int FieldSize
		{
			get
			{
				return SecP384R1Curve.q.BitLength;
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00041E58 File Offset: 0x00040058
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP384R1FieldElement(x);
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00041E60 File Offset: 0x00040060
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP384R1Point(this, x, y, withCompression);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00041E6C File Offset: 0x0004006C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP384R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008F3 RID: 2291
		private const int SecP384R1_DEFAULT_COORDS = 2;

		// Token: 0x040008F4 RID: 2292
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFF0000000000000000FFFFFFFF"));

		// Token: 0x040008F5 RID: 2293
		protected readonly SecP384R1Point m_infinity;
	}
}
