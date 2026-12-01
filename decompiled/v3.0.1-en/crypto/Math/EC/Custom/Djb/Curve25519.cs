using System;
using Org.BouncyCastle.Math.EC.Custom.Sec;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Math.EC.Custom.Djb
{
	// Token: 0x020001B5 RID: 437
	internal class Curve25519 : AbstractFpCurve
	{
		// Token: 0x060009D5 RID: 2517 RVA: 0x000371C4 File Offset: 0x000353C4
		public Curve25519() : base(Curve25519.q)
		{
			this.m_infinity = new Curve25519Point(this, null, null);
			this.m_a = this.FromBigInteger(new BigInteger(1, Hex.Decode("2AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA984914A144")));
			this.m_b = this.FromBigInteger(new BigInteger(1, Hex.Decode("7B425ED097B425ED097B425ED097B425ED097B425ED097B4260B5E9C7710C864")));
			this.m_order = new BigInteger(1, Hex.Decode("1000000000000000000000000000000014DEF9DEA2F79CD65812631A5CF5D3ED"));
			this.m_cofactor = BigInteger.ValueOf(8L);
			this.m_coord = 4;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00037260 File Offset: 0x00035460
		protected override ECCurve CloneCurve()
		{
			return new Curve25519();
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00037268 File Offset: 0x00035468
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 4;
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x00037288 File Offset: 0x00035488
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00037290 File Offset: 0x00035490
		public override int FieldSize
		{
			get
			{
				return Curve25519.q.BitLength;
			}
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0003729C File Offset: 0x0003549C
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new Curve25519FieldElement(x);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000372A4 File Offset: 0x000354A4
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new Curve25519Point(this, x, y, withCompression);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000372B0 File Offset: 0x000354B0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new Curve25519Point(this, x, y, zs, withCompression);
		}

		// Token: 0x040008A7 RID: 2215
		private const int Curve25519_DEFAULT_COORDS = 4;

		// Token: 0x040008A8 RID: 2216
		public static readonly BigInteger q = Nat256.ToBigInteger(Curve25519Field.P);

		// Token: 0x040008A9 RID: 2217
		protected readonly Curve25519Point m_infinity;
	}
}
