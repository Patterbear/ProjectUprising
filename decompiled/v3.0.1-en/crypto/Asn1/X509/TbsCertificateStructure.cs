using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B7 RID: 183
	public class TbsCertificateStructure : Asn1Encodable
	{
		// Token: 0x0600026D RID: 621 RVA: 0x0000C0D8 File Offset: 0x0000A2D8
		internal TbsCertificateStructure(Asn1Sequence seq)
		{
			int num = 0;
			this.seq = seq;
			if (seq[0] is DerTaggedObject)
			{
				this.version = DerInteger.GetInstance((Asn1TaggedObject)seq[0], true);
			}
			else
			{
				num = -1;
				this.version = new DerInteger(0);
			}
			this.serialNumber = DerInteger.GetInstance(seq[num + 1]);
			this.signature = AlgorithmIdentifier.GetInstance(seq[num + 2]);
			this.issuer = X509Name.GetInstance(seq[num + 3]);
			Asn1Sequence asn1Sequence = (Asn1Sequence)seq[num + 4];
			this.startDate = Time.GetInstance(asn1Sequence[0]);
			this.endDate = Time.GetInstance(asn1Sequence[1]);
			this.subject = X509Name.GetInstance(seq[num + 5]);
			this.subjectPublicKeyInfo = SubjectPublicKeyInfo.GetInstance(seq[num + 6]);
			for (int i = seq.Count - (num + 6) - 1; i > 0; i--)
			{
				DerTaggedObject derTaggedObject = (DerTaggedObject)seq[num + 6 + i];
				switch (derTaggedObject.TagNo)
				{
				case 1:
					this.issuerUniqueID = DerBitString.GetInstance(derTaggedObject, false);
					break;
				case 2:
					this.subjectUniqueID = DerBitString.GetInstance(derTaggedObject, false);
					break;
				case 3:
					this.extensions = X509Extensions.GetInstance(derTaggedObject);
					break;
				}
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000C24C File Offset: 0x0000A44C
		public static TbsCertificateStructure GetInstance(object obj)
		{
			if (obj is TbsCertificateStructure)
			{
				return (TbsCertificateStructure)obj;
			}
			if (obj != null)
			{
				return new TbsCertificateStructure(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000C274 File Offset: 0x0000A474
		public int Version
		{
			get
			{
				return this.version.Value.IntValue + 1;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000C288 File Offset: 0x0000A488
		public DerInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000C290 File Offset: 0x0000A490
		public X509Name Issuer
		{
			get
			{
				return this.issuer;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000C298 File Offset: 0x0000A498
		public Time StartDate
		{
			get
			{
				return this.startDate;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000C2A0 File Offset: 0x0000A4A0
		public Time EndDate
		{
			get
			{
				return this.endDate;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000C2A8 File Offset: 0x0000A4A8
		public X509Name Subject
		{
			get
			{
				return this.subject;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000C2B0 File Offset: 0x0000A4B0
		public SubjectPublicKeyInfo SubjectPublicKeyInfo
		{
			get
			{
				return this.subjectPublicKeyInfo;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000C2B8 File Offset: 0x0000A4B8
		public X509Extensions Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000C2C0 File Offset: 0x0000A4C0
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x0400031F RID: 799
		internal Asn1Sequence seq;

		// Token: 0x04000320 RID: 800
		internal DerInteger version;

		// Token: 0x04000321 RID: 801
		internal DerInteger serialNumber;

		// Token: 0x04000322 RID: 802
		internal AlgorithmIdentifier signature;

		// Token: 0x04000323 RID: 803
		internal X509Name issuer;

		// Token: 0x04000324 RID: 804
		internal Time startDate;

		// Token: 0x04000325 RID: 805
		internal Time endDate;

		// Token: 0x04000326 RID: 806
		internal X509Name subject;

		// Token: 0x04000327 RID: 807
		internal SubjectPublicKeyInfo subjectPublicKeyInfo;

		// Token: 0x04000328 RID: 808
		internal DerBitString issuerUniqueID;

		// Token: 0x04000329 RID: 809
		internal DerBitString subjectUniqueID;

		// Token: 0x0400032A RID: 810
		internal X509Extensions extensions;
	}
}
