using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.CryptoPro
{
	// Token: 0x02000044 RID: 68
	public class Gost3410ParamSetParameters : Asn1Encodable
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00004440 File Offset: 0x00002640
		public Gost3410ParamSetParameters(int keySize, BigInteger p, BigInteger q, BigInteger a)
		{
			this.keySize = keySize;
			this.p = new DerInteger(p);
			this.q = new DerInteger(q);
			this.a = new DerInteger(a);
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00004474 File Offset: 0x00002674
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004484 File Offset: 0x00002684
		public BigInteger Q
		{
			get
			{
				return this.q.PositiveValue;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00004494 File Offset: 0x00002694
		public BigInteger A
		{
			get
			{
				return this.a.PositiveValue;
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000044A4 File Offset: 0x000026A4
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				new DerInteger(this.keySize),
				this.p,
				this.q,
				this.a
			});
		}

		// Token: 0x04000137 RID: 311
		private readonly int keySize;

		// Token: 0x04000138 RID: 312
		private readonly DerInteger p;

		// Token: 0x04000139 RID: 313
		private readonly DerInteger q;

		// Token: 0x0400013A RID: 314
		private readonly DerInteger a;
	}
}
