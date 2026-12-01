using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000146 RID: 326
	public class ElGamalParameters : ICipherParameters
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x00026890 File Offset: 0x00024A90
		public ElGamalParameters(BigInteger p, BigInteger g) : this(p, g, 0)
		{
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0002689C File Offset: 0x00024A9C
		public ElGamalParameters(BigInteger p, BigInteger g, int l)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			this.p = p;
			this.g = g;
			this.l = l;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000268DC File Offset: 0x00024ADC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ElGamalParameters elGamalParameters = obj as ElGamalParameters;
			return elGamalParameters != null && this.Equals(elGamalParameters);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00026908 File Offset: 0x00024B08
		protected bool Equals(ElGamalParameters other)
		{
			return this.p.Equals(other.p) && this.g.Equals(other.g) && this.l == other.l;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00026948 File Offset: 0x00024B48
		public override int GetHashCode()
		{
			return this.p.GetHashCode() ^ this.g.GetHashCode() ^ this.l;
		}

		// Token: 0x040005F4 RID: 1524
		private readonly BigInteger p;

		// Token: 0x040005F5 RID: 1525
		private readonly BigInteger g;

		// Token: 0x040005F6 RID: 1526
		private readonly int l;
	}
}
