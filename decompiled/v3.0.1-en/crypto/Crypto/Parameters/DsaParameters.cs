using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200013C RID: 316
	public class DsaParameters : ICipherParameters
	{
		// Token: 0x0600061D RID: 1565 RVA: 0x00026018 File Offset: 0x00024218
		public DsaParameters(BigInteger p, BigInteger q, BigInteger g) : this(p, q, g, null)
		{
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00026024 File Offset: 0x00024224
		public DsaParameters(BigInteger p, BigInteger q, BigInteger g, DsaValidationParameters parameters)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (q == null)
			{
				throw new ArgumentNullException("q");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			this.p = p;
			this.q = q;
			this.g = g;
			this.validation = parameters;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00026088 File Offset: 0x00024288
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00026090 File Offset: 0x00024290
		public BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00026098 File Offset: 0x00024298
		public BigInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x000260A0 File Offset: 0x000242A0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DsaParameters dsaParameters = obj as DsaParameters;
			return dsaParameters != null && this.Equals(dsaParameters);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000260CC File Offset: 0x000242CC
		protected bool Equals(DsaParameters other)
		{
			return this.p.Equals(other.p) && this.q.Equals(other.q) && this.g.Equals(other.g);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0002611C File Offset: 0x0002431C
		public override int GetHashCode()
		{
			return this.p.GetHashCode() ^ this.q.GetHashCode() ^ this.g.GetHashCode();
		}

		// Token: 0x040005DD RID: 1501
		private readonly BigInteger p;

		// Token: 0x040005DE RID: 1502
		private readonly BigInteger q;

		// Token: 0x040005DF RID: 1503
		private readonly BigInteger g;

		// Token: 0x040005E0 RID: 1504
		private readonly DsaValidationParameters validation;
	}
}
