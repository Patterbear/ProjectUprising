using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000149 RID: 329
	public class Gost3410Parameters : ICipherParameters
	{
		// Token: 0x06000662 RID: 1634 RVA: 0x00026A68 File Offset: 0x00024C68
		public Gost3410Parameters(BigInteger p, BigInteger q, BigInteger a) : this(p, q, a, null)
		{
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00026A74 File Offset: 0x00024C74
		public Gost3410Parameters(BigInteger p, BigInteger q, BigInteger a, Gost3410ValidationParameters validation)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			this.p = p;
			this.q = q;
			this.a = a;
			this.validation = validation;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00026AD8 File Offset: 0x00024CD8
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00026AE0 File Offset: 0x00024CE0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			Gost3410Parameters gost3410Parameters = obj as Gost3410Parameters;
			return gost3410Parameters != null && this.Equals(gost3410Parameters);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00026B0C File Offset: 0x00024D0C
		protected bool Equals(Gost3410Parameters other)
		{
			return this.p.Equals(other.p) && this.q.Equals(other.q) && this.a.Equals(other.a);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00026B5C File Offset: 0x00024D5C
		public override int GetHashCode()
		{
			return this.p.GetHashCode() ^ this.q.GetHashCode() ^ this.a.GetHashCode();
		}

		// Token: 0x040005FA RID: 1530
		private readonly BigInteger p;

		// Token: 0x040005FB RID: 1531
		private readonly BigInteger q;

		// Token: 0x040005FC RID: 1532
		private readonly BigInteger a;

		// Token: 0x040005FD RID: 1533
		private readonly Gost3410ValidationParameters validation;
	}
}
