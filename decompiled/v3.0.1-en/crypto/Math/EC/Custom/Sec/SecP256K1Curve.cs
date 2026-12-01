using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001CE RID: 462
	internal class SecP256K1Curve : AbstractFpCurve
	{
		// Token: 0x06000B36 RID: 2870 RVA: 0x0003FF10 File Offset: 0x0003E110
		public SecP256K1Curve() : base(SecP256K1Curve.q)
		{
			this.m_infinity = new SecP256K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.ValueOf(7L));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEBAAEDCE6AF48A03BBFD25E8CD0364141"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0003FF9C File Offset: 0x0003E19C
		protected override ECCurve CloneCurve()
		{
			return new SecP256K1Curve();
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0003FFA4 File Offset: 0x0003E1A4
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x0003FFC4 File Offset: 0x0003E1C4
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0003FFCC File Offset: 0x0003E1CC
		public override int FieldSize
		{
			get
			{
				return SecP256K1Curve.q.BitLength;
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0003FFD8 File Offset: 0x0003E1D8
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP256K1FieldElement(x);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0003FFE0 File Offset: 0x0003E1E0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP256K1Point(this, x, y, withCompression);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0003FFEC File Offset: 0x0003E1EC
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP256K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008DF RID: 2271
		private const int SECP256K1_DEFAULT_COORDS = 2;

		// Token: 0x040008E0 RID: 2272
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFC2F"));

		// Token: 0x040008E1 RID: 2273
		protected readonly SecP256K1Point m_infinity;
	}
}
