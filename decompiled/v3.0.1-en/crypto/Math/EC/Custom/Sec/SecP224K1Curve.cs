using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020001C6 RID: 454
	internal class SecP224K1Curve : AbstractFpCurve
	{
		// Token: 0x06000AC9 RID: 2761 RVA: 0x0003DED8 File Offset: 0x0003C0D8
		public SecP224K1Curve() : base(SecP224K1Curve.q)
		{
			this.m_infinity = new SecP224K1Point(this, null, null);
			this.m_a = this.FromBigInteger(BigInteger.Zero);
			this.m_b = this.FromBigInteger(BigInteger.ValueOf(5L));
			this.m_order = new BigInteger(1, Hex.Decode("010000000000000000000000000001DCE8D2EC6184CAF0A971769FB1F7"));
			this.m_cofactor = BigInteger.One;
			this.m_coord = 2;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0003DF64 File Offset: 0x0003C164
		protected override ECCurve CloneCurve()
		{
			return new SecP224K1Curve();
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0003DF6C File Offset: 0x0003C16C
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 2;
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0003DF8C File Offset: 0x0003C18C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x0003DF94 File Offset: 0x0003C194
		public override int FieldSize
		{
			get
			{
				return SecP224K1Curve.q.BitLength;
			}
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0003DFA0 File Offset: 0x0003C1A0
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new SecP224K1FieldElement(x);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0003DFA8 File Offset: 0x0003C1A8
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new SecP224K1Point(this, x, y, withCompression);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0003DFB4 File Offset: 0x0003C1B4
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new SecP224K1Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008C9 RID: 2249
		private const int SECP224K1_DEFAULT_COORDS = 2;

		// Token: 0x040008CA RID: 2250
		public static readonly BigInteger q = new BigInteger(1, Hex.Decode("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFEFFFFE56D"));

		// Token: 0x040008CB RID: 2251
		protected readonly SecP224K1Point m_infinity;
	}
}
