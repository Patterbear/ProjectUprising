using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B3 RID: 179
	public class DsaParameter : Asn1Encodable
	{
		// Token: 0x06000259 RID: 601 RVA: 0x0000BD28 File Offset: 0x00009F28
		private DsaParameter(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.p = DerInteger.GetInstance(seq[0]);
			this.q = DerInteger.GetInstance(seq[1]);
			this.g = DerInteger.GetInstance(seq[2]);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000BDA0 File Offset: 0x00009FA0
		public static DsaParameter GetInstance(object obj)
		{
			if (obj == null || obj is DsaParameter)
			{
				return (DsaParameter)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new DsaParameter((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid DsaParameter: " + obj.GetType().Name);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000BDF8 File Offset: 0x00009FF8
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000BE08 File Offset: 0x0000A008
		public BigInteger Q
		{
			get
			{
				return this.q.PositiveValue;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000BE18 File Offset: 0x0000A018
		public BigInteger G
		{
			get
			{
				return this.g.PositiveValue;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000BE28 File Offset: 0x0000A028
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.p,
				this.q,
				this.g
			});
		}

		// Token: 0x0400030F RID: 783
		internal readonly DerInteger p;

		// Token: 0x04000310 RID: 784
		internal readonly DerInteger q;

		// Token: 0x04000311 RID: 785
		internal readonly DerInteger g;
	}
}
