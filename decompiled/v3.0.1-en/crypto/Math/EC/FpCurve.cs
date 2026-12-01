using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001EC RID: 492
	public class FpCurve : AbstractFpCurve
	{
		// Token: 0x06000CC8 RID: 3272 RVA: 0x00047184 File Offset: 0x00045384
		public FpCurve(BigInteger q, BigInteger a, BigInteger b) : this(q, a, b, null, null)
		{
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00047194 File Offset: 0x00045394
		public FpCurve(BigInteger q, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor) : base(q)
		{
			this.m_q = q;
			this.m_r = FpFieldElement.CalculateResidue(q);
			this.m_infinity = new FpPoint(this, null, null);
			this.m_a = this.FromBigInteger(a);
			this.m_b = this.FromBigInteger(b);
			this.m_order = order;
			this.m_cofactor = cofactor;
			this.m_coord = 4;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x000471FC File Offset: 0x000453FC
		protected FpCurve(BigInteger q, BigInteger r, ECFieldElement a, ECFieldElement b, BigInteger order, BigInteger cofactor) : base(q)
		{
			this.m_q = q;
			this.m_r = r;
			this.m_infinity = new FpPoint(this, null, null);
			this.m_a = a;
			this.m_b = b;
			this.m_order = order;
			this.m_cofactor = cofactor;
			this.m_coord = 4;
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00047254 File Offset: 0x00045454
		protected override ECCurve CloneCurve()
		{
			return new FpCurve(this.m_q, this.m_r, this.m_a, this.m_b, this.m_order, this.m_cofactor);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00047280 File Offset: 0x00045480
		public override bool SupportsCoordinateSystem(int coord)
		{
			switch (coord)
			{
			case 0:
			case 1:
			case 2:
			case 4:
				return true;
			}
			return false;
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x000472B4 File Offset: 0x000454B4
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x000472BC File Offset: 0x000454BC
		public override int FieldSize
		{
			get
			{
				return this.m_q.BitLength;
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x000472CC File Offset: 0x000454CC
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new FpFieldElement(this.m_q, this.m_r, x);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x000472E0 File Offset: 0x000454E0
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new FpPoint(this, x, y, withCompression);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000472EC File Offset: 0x000454EC
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new FpPoint(this, x, y, zs, withCompression);
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x000472FC File Offset: 0x000454FC
		public override ECPoint ImportPoint(ECPoint p)
		{
			if (this != p.Curve && this.CoordinateSystem == 2 && !p.IsInfinity)
			{
				switch (p.Curve.CoordinateSystem)
				{
				case 2:
				case 3:
				case 4:
					return new FpPoint(this, this.FromBigInteger(p.RawXCoord.ToBigInteger()), this.FromBigInteger(p.RawYCoord.ToBigInteger()), new ECFieldElement[]
					{
						this.FromBigInteger(p.GetZCoord(0).ToBigInteger())
					}, p.IsCompressed);
				}
			}
			return base.ImportPoint(p);
		}

		// Token: 0x04000938 RID: 2360
		private const int FP_DEFAULT_COORDS = 4;

		// Token: 0x04000939 RID: 2361
		protected readonly BigInteger m_q;

		// Token: 0x0400093A RID: 2362
		protected readonly BigInteger m_r;

		// Token: 0x0400093B RID: 2363
		protected readonly FpPoint m_infinity;
	}
}
