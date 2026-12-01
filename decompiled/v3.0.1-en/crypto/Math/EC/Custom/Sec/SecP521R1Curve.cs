using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001DA RID: 474
	internal class SecP521R1Curve : AbstractFpCurve
	{
		// Token: 0x06000BD3 RID: 3027 RVA: 0x00042F3C File Offset: 0x0004113C
		public SecP521R1Curve() : base(SecP521R1Curve.q)
		{
			this.m_infinity = new SecP521R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("01FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("0051953EB9618E1C9A1F929A21A0B68540EEA2DA725B99B315F3B8B489918EF109E156193951EC7E937B1652C0BD3BB1BF073573DF883D2C34F1EF451FD46B503F00")));
			this.m_order = new BigInteger(1, Hex.Decode("01FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFA51868783BF2F966B7FCC0148F709A5D03BB5C9B8899C47AEBB6FB71E91386409"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00042FDC File Offset: 0x000411DC
		protected override ECCurve CloneCurve()
		{
			return new SecP521R1Curve();
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00042FE4 File Offset: 0x000411E4
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00043004 File Offset: 0x00041204
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x0004300C File Offset: 0x0004120C
		public override int FieldSize
		{
			get
			{
				return SecP521R1Curve.q.BitLength;
			}
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00043018 File Offset: 0x00041218
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP521R1FieldElement(x);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00043020 File Offset: 0x00041220
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP521R1Point(this, x, y, withCompression);
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0004302C File Offset: 0x0004122C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP521R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008FD RID: 2301
		private const int SecP521R1_DEFAULT_COORDS = 2;

		// Token: 0x040008FE RID: 2302
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("01FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF"));

		// Token: 0x040008FF RID: 2303
		protected readonly SecP521R1Point m_infinity;
	}
}
