using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001C2 RID: 450
	internal class SecP192R1Curve : AbstractFpCurve
	{
		// Token: 0x06000A94 RID: 2708 RVA: 0x0003CF3C File Offset: 0x0003B13C
		public SecP192R1Curve() : base(SecP192R1Curve.q)
		{
			this.m_infinity = new SecP192R1Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFC")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("64210519E59C80E70FA7E9AB72243049FEB8DEECC146B9B1")));
			this.m_order = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFF99DEF836146BC9B1B4D22831"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0003CFDC File Offset: 0x0003B1DC
		protected override ECCurve CloneCurve()
		{
			return new SecP192R1Curve();
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0003CFE4 File Offset: 0x0003B1E4
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x0003D004 File Offset: 0x0003B204
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x0003D00C File Offset: 0x0003B20C
		public override int FieldSize
		{
			get
			{
				return SecP192R1Curve.q.BitLength;
			}
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0003D018 File Offset: 0x0003B218
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP192R1FieldElement(x);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0003D020 File Offset: 0x0003B220
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP192R1Point(this, x, y, withCompression);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0003D02C File Offset: 0x0003B22C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP192R1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008BF RID: 2239
		private const int SecP192R1_DEFAULT_COORDS = 2;

		// Token: 0x040008C0 RID: 2240
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFF"));

		// Token: 0x040008C1 RID: 2241
		protected readonly SecP192R1Point m_infinity;
	}
}
