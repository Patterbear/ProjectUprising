using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B5 RID: 181
	public class RsaPublicKeyStructure : Asn1Encodable
	{
		// Token: 0x06000262 RID: 610 RVA: 0x0000BF0C File Offset: 0x0000A10C
		private RsaPublicKeyStructure(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.modulus = DerInteger.GetInstance(seq[0]).PositiveValue;
			this.publicExponent = DerInteger.GetInstance(seq[1]).PositiveValue;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000BF74 File Offset: 0x0000A174
		public static RsaPublicKeyStructure GetInstance(object obj)
		{
			if (obj == null || obj is RsaPublicKeyStructure)
			{
				return (RsaPublicKeyStructure)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RsaPublicKeyStructure((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid RsaPublicKeyStructure: " + obj.GetType().Name);
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000BFCC File Offset: 0x0000A1CC
		public BigInteger Modulus
		{
			get
			{
				return this.modulus;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000BFD4 File Offset: 0x0000A1D4
		public BigInteger PublicExponent
		{
			get
			{
				return this.publicExponent;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000BFDC File Offset: 0x0000A1DC
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				new DerInteger(this.Modulus),
				new DerInteger(this.PublicExponent)
			});
		}

		// Token: 0x0400031B RID: 795
		private BigInteger modulus;

		// Token: 0x0400031C RID: 796
		private BigInteger publicExponent;
	}
}
