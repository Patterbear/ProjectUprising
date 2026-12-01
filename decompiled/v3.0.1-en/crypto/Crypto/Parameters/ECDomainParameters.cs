using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000140 RID: 320
	public class ECDomainParameters
	{
		// Token: 0x06000630 RID: 1584 RVA: 0x000262B4 File Offset: 0x000244B4
		public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n) : this(curve, g, n, BigInteger.One)
		{
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x000262C4 File Offset: 0x000244C4
		public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h) : this(curve, g, n, h, null)
		{
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000262D4 File Offset: 0x000244D4
		public ECDomainParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h, byte[] seed)
		{
			if (curve == null)
			{
				throw new ArgumentNullException("curve");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			if (n == null)
			{
				throw new ArgumentNullException("n");
			}
			if (h == null)
			{
				throw new ArgumentNullException("h");
			}
			this.curve = curve;
			this.g = g.Normalize();
			this.n = n;
			this.h = h;
			this.seed = Arrays.Clone(seed);
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0002635C File Offset: 0x0002455C
		public ECCurve Curve
		{
			get
			{
				return this.curve;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00026364 File Offset: 0x00024564
		public ECPoint G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0002636C File Offset: 0x0002456C
		public BigInteger N
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00026374 File Offset: 0x00024574
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ECDomainParameters ecdomainParameters = obj as ECDomainParameters;
			return ecdomainParameters != null && this.Equals(ecdomainParameters);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000263A0 File Offset: 0x000245A0
		protected bool Equals(ECDomainParameters other)
		{
			return this.curve.Equals(other.curve) && this.g.Equals(other.g) && this.n.Equals(other.n) && this.h.Equals(other.h) && Arrays.AreEqual(this.seed, other.seed);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0002641C File Offset: 0x0002461C
		public override int GetHashCode()
		{
			return this.curve.GetHashCode() ^ this.g.GetHashCode() ^ this.n.GetHashCode() ^ this.h.GetHashCode() ^ Arrays.GetHashCode(this.seed);
		}

		// Token: 0x040005E6 RID: 1510
		internal ECCurve curve;

		// Token: 0x040005E7 RID: 1511
		internal byte[] seed;

		// Token: 0x040005E8 RID: 1512
		internal ECPoint g;

		// Token: 0x040005E9 RID: 1513
		internal BigInteger n;

		// Token: 0x040005EA RID: 1514
		internal BigInteger h;
	}
}
