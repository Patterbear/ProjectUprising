using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001D2 RID: 466
	internal class SecP256R1Curve : AbstractFpCurve
	{
		// Token: 0x06000B69 RID: 2921 RVA: 0x00040D18 File Offset: 0x0003EF18
		public SecP256R1Curve() : base(SecP256R1Curve.q)
		{
			this.m_infinity = new SecP256R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFF00000001000000000000000000000000FFFFFFFFFFFFFFFFFFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("5AC635D8AA3A93E7B3EBBD55769886BC651D06B0CC53B0F63BCE3C3E27D2604B")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFF00000000FFFFFFFFFFFFFFFFBCE6FAADA7179E84F3B9CAC2FC632551"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00040DB8 File Offset: 0x0003EFB8
		protected override ECCurve CloneCurve()
		{
			return new SecP256R1Curve();
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00040DC0 File Offset: 0x0003EFC0
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x00040DE0 File Offset: 0x0003EFE0
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00040DE8 File Offset: 0x0003EFE8
		public override int FieldSize
		{
			get
			{
				return SecP256R1Curve.q.BitLength;
			}
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00040DF4 File Offset: 0x0003EFF4
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP256R1FieldElement(x);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00040DFC File Offset: 0x0003EFFC
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP256R1Point(this, x, y, withCompression);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00040E08 File Offset: 0x0003F008
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP256R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008EA RID: 2282
		private const int SecP256R1_DEFAULT_COORDS = 2;

		// Token: 0x040008EB RID: 2283
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFF00000001000000000000000000000000FFFFFFFFFFFFFFFFFFFFFFFF"));

		// Token: 0x040008EC RID: 2284
		protected readonly SecP256R1Point m_infinity;
	}
}
