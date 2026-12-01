using System;
using Org.BouncyCastle.Math.EC.Abc;
using Org.BouncyCastle.Math.EC.Multiplier;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001E9 RID: 489
	public class F2mCurve : AbstractF2mCurve
	{
		// Token: 0x06000C8E RID: 3214 RVA: 0x00045788 File Offset: 0x00043988
		public F2mCurve(int m, int k, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor) : this(m, k, 0, 0, a, b, order, cofactor)
		{
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x000457A8 File Offset: 0x000439A8
		public F2mCurve(int m, int k1, int k2, int k3, BigInteger a, BigInteger b) : this(m, k1, k2, k3, a, b, null, null)
		{
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x000457C8 File Offset: 0x000439C8
		public F2mCurve(int m, int k1, int k2, int k3, BigInteger a, BigInteger b, BigInteger order, BigInteger cofactor)
		{
			this.mu = 0;
			this.si = null;
			base..ctor(m, k1, k2, k3);
			this.m = m;
			this.k1 = k1;
			this.k2 = k2;
			this.k3 = k3;
			this.m_order = order;
			this.m_cofactor = cofactor;
			this.m_infinity = new F2mPoint(this, null, null);
			if (k1 == 0)
			{
				throw new ArgumentException("k1 must be > 0");
			}
			if (k2 == 0)
			{
				if (k3 != 0)
				{
					throw new ArgumentException("k3 must be 0 if k2 == 0");
				}
			}
			else
			{
				if (k2 <= k1)
				{
					throw new ArgumentException("k2 must be > k1");
				}
				if (k3 <= k2)
				{
					throw new ArgumentException("k3 must be > k2");
				}
			}
			this.m_a = this.FromBigInteger(a);
			this.m_b = this.FromBigInteger(b);
			this.m_coord = 6;
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x000458A0 File Offset: 0x00043AA0
		protected F2mCurve(int m, int k1, int k2, int k3, ECFieldElement a, ECFieldElement b, BigInteger order, BigInteger cofactor)
		{
			this.mu = 0;
			this.si = null;
			base..ctor(m, k1, k2, k3);
			this.m = m;
			this.k1 = k1;
			this.k2 = k2;
			this.k3 = k3;
			this.m_order = order;
			this.m_cofactor = cofactor;
			this.m_infinity = new F2mPoint(this, null, null);
			this.m_a = a;
			this.m_b = b;
			this.m_coord = 6;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00045918 File Offset: 0x00043B18
		protected override ECCurve CloneCurve()
		{
			return new F2mCurve(this.m, this.k1, this.k2, this.k3, this.m_a, this.m_b, this.m_order, this.m_cofactor);
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0004595C File Offset: 0x00043B5C
		public override bool SupportsCoordinateSystem(int coord)
		{
			return coord == 0 || coord == 1 || coord == 6;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00045988 File Offset: 0x00043B88
		protected override ECMultiplier CreateDefaultMultiplier()
		{
			if (this.IsKoblitz)
			{
				return new WTauNafMultiplier();
			}
			return base.CreateDefaultMultiplier();
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x000459A4 File Offset: 0x00043BA4
		public override int FieldSize
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x000459AC File Offset: 0x00043BAC
		public override ECFieldElement FromBigInteger(BigInteger x)
		{
			return new F2mFieldElement(this.m, this.k1, this.k2, this.k3, x);
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x000459CC File Offset: 0x00043BCC
		[Obsolete("Per-point compression property will be removed")]
		public override ECPoint CreatePoint(BigInteger x, BigInteger y, bool withCompression)
		{
			ECFieldElement ecfieldElement = this.FromBigInteger(x);
			ECFieldElement ecfieldElement2 = this.FromBigInteger(y);
			int coordinateSystem = this.CoordinateSystem;
			if (coordinateSystem == 5 || coordinateSystem == 6)
			{
				if (ecfieldElement.IsZero)
				{
					if (!ecfieldElement2.Square().Equals(this.B))
					{
						throw new ArgumentException();
					}
				}
				else
				{
					ecfieldElement2 = ecfieldElement2.Divide(ecfieldElement).Add(ecfieldElement);
				}
			}
			return this.CreateRawPoint(ecfieldElement, ecfieldElement2, withCompression);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00045A50 File Offset: 0x00043C50
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression)
		{
			return new F2mPoint(this, x, y, withCompression);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00045A5C File Offset: 0x00043C5C
		protected internal override ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			return new F2mPoint(this, x, y, zs, withCompression);
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x00045A6C File Offset: 0x00043C6C
		public override ECPoint Infinity
		{
			get
			{
				return this.m_infinity;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x00045A74 File Offset: 0x00043C74
		public virtual bool IsKoblitz
		{
			get
			{
				return this.m_order != null && this.m_cofactor != null && this.m_b.IsOne && (this.m_a.IsZero || this.m_a.IsOne);
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00045AC8 File Offset: 0x00043CC8
		internal virtual sbyte GetMu()
		{
			if ((int)this.mu == 0)
			{
				lock (this)
				{
					if ((int)this.mu == 0)
					{
						this.mu = Tnaf.GetMu(this);
					}
				}
			}
			return this.mu;
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00045B24 File Offset: 0x00043D24
		internal virtual BigInteger[] GetSi()
		{
			if (this.si == null)
			{
				lock (this)
				{
					if (this.si == null)
					{
						this.si = Tnaf.GetSi(this);
					}
				}
			}
			return this.si;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00045B80 File Offset: 0x00043D80
		protected override ECPoint DecompressPoint(int yTilde, BigInteger X1)
		{
			ECFieldElement ecfieldElement = this.FromBigInteger(X1);
			ECFieldElement ecfieldElement2 = null;
			if (ecfieldElement.IsZero)
			{
				ecfieldElement2 = this.m_b.Sqrt();
			}
			else
			{
				ECFieldElement beta = ecfieldElement.Square().Invert().Multiply(this.B).Add(this.A).Add(ecfieldElement);
				ECFieldElement ecfieldElement3 = this.SolveQuadradicEquation(beta);
				if (ecfieldElement3 != null)
				{
					if (ecfieldElement3.TestBitZero() != (yTilde == 1))
					{
						ecfieldElement3 = ecfieldElement3.AddOne();
					}
					int coordinateSystem = this.CoordinateSystem;
					if (coordinateSystem != 5 && coordinateSystem != 6)
					{
						ecfieldElement2 = ecfieldElement3.Multiply(ecfieldElement);
					}
					else
					{
						ecfieldElement2 = ecfieldElement3.Add(ecfieldElement);
					}
				}
			}
			if (ecfieldElement2 == null)
			{
				throw new ArgumentException("Invalid point compression");
			}
			return this.CreateRawPoint(ecfieldElement, ecfieldElement2, true);
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00045C50 File Offset: 0x00043E50
		private ECFieldElement SolveQuadradicEquation(ECFieldElement beta)
		{
			if (beta.IsZero)
			{
				return beta;
			}
			ECFieldElement ecfieldElement = this.FromBigInteger(BigInteger.Zero);
			Random random = new Random();
			for (;;)
			{
				ECFieldElement b = this.FromBigInteger(new BigInteger(this.m, random));
				ECFieldElement ecfieldElement2 = ecfieldElement;
				ECFieldElement ecfieldElement3 = beta;
				for (int i = 1; i <= this.m - 1; i++)
				{
					ECFieldElement ecfieldElement4 = ecfieldElement3.Square();
					ecfieldElement2 = ecfieldElement2.Square().Add(ecfieldElement4.Multiply(b));
					ecfieldElement3 = ecfieldElement4.Add(beta);
				}
				if (!ecfieldElement3.IsZero)
				{
					break;
				}
				ECFieldElement ecfieldElement5 = ecfieldElement2.Square().Add(ecfieldElement2);
				if (!ecfieldElement5.IsZero)
				{
					return ecfieldElement2;
				}
			}
			return null;
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x00045D08 File Offset: 0x00043F08
		public int M
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x04000929 RID: 2345
		private const int F2M_DEFAULT_COORDS = 6;

		// Token: 0x0400092A RID: 2346
		private readonly int m;

		// Token: 0x0400092B RID: 2347
		private readonly int k1;

		// Token: 0x0400092C RID: 2348
		private readonly int k2;

		// Token: 0x0400092D RID: 2349
		private readonly int k3;

		// Token: 0x0400092E RID: 2350
		protected readonly F2mPoint m_infinity;

		// Token: 0x0400092F RID: 2351
		private sbyte mu;

		// Token: 0x04000930 RID: 2352
		private BigInteger[] si;
	}
}
