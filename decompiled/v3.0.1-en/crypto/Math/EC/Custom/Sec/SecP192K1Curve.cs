using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001BE RID: 446
	internal class SecP192K1Curve : AbstractFpCurve
	{
		// Token: 0x06000A61 RID: 2657 RVA: 0x0003C144 File Offset: 0x0003A344
		public SecP192K1Curve() : base(SecP192K1Curve.q)
		{
			this.m_infinity = new SecP192K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.ValueOf(3L));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFE26F2FC170F69466A74DEFD8D"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0003C1D0 File Offset: 0x0003A3D0
		protected override ECCurve CloneCurve()
		{
			return new SecP192K1Curve();
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0003C1D8 File Offset: 0x0003A3D8
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0003C1F8 File Offset: 0x0003A3F8
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0003C200 File Offset: 0x0003A400
		public override int FieldSize
		{
			get
			{
				return SecP192K1Curve.q.BitLength;
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0003C20C File Offset: 0x0003A40C
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP192K1FieldElement(x);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0003C214 File Offset: 0x0003A414
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP192K1Point(this, x, y, withCompression);
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0003C220 File Offset: 0x0003A420
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP192K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008B4 RID: 2228
		private const int SECP192K1_DEFAULT_COORDS = 2;

		// Token: 0x040008B5 RID: 2229
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFEE37"));

		// Token: 0x040008B6 RID: 2230
		protected readonly SecP192K1Point m_infinity;
	}
}
