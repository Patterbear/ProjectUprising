using System;

namespace Org.BouncyCastle.Asn1.CryptoPro
{
	// Token: 0x02000045 RID: 69
	public class Gost3410PublicKeyAlgParameters : Asn1Encodable
	{
		// Token: 0x0600008D RID: 141 RVA: 0x000044DC File Offset: 0x000026DC
		public Gost3410PublicKeyAlgParameters(Asn1Sequence seq)
		{
			this.publicKeyParamSet = (DerObjectIdentifier)seq[0];
			this.digestParamSet = (DerObjectIdentifier)seq[1];
			if (seq.Count > 2)
			{
				this.encryptionParamSet = (DerObjectIdentifier)seq[2];
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004534 File Offset: 0x00002734
		public DerObjectIdentifier PublicKeyParamSet
		{
			get
			{
				return this.publicKeyParamSet;
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000453C File Offset: 0x0000273C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.publicKeyParamSet,
				this.digestParamSet
			});
			if (this.encryptionParamSet != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					this.encryptionParamSet
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400013B RID: 315
		private DerObjectIdentifier publicKeyParamSet;

		// Token: 0x0400013C RID: 316
		private DerObjectIdentifier digestParamSet;

		// Token: 0x0400013D RID: 317
		private DerObjectIdentifier encryptionParamSet;
	}
}
