using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B2 RID: 178
	public class DigestInfo : Asn1Encodable
	{
		// Token: 0x06000257 RID: 599 RVA: 0x0000BCEC File Offset: 0x00009EEC
		public DigestInfo(AlgorithmIdentifier algID, byte[] digest)
		{
			this.digest = digest;
			this.algID = algID;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000BD04 File Offset: 0x00009F04
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.algID,
				new DerOctetString(this.digest)
			});
		}

		// Token: 0x0400030D RID: 781
		private readonly byte[] digest;

		// Token: 0x0400030E RID: 782
		private readonly AlgorithmIdentifier algID;
	}
}
