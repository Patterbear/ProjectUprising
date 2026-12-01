using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B9 RID: 185
	public class X509CertificateStructure : Asn1Encodable
	{
		// Token: 0x0600027E RID: 638 RVA: 0x0000C448 File Offset: 0x0000A648
		private X509CertificateStructure(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("sequence wrong size for a certificate", "seq");
			}
			this.tbsCert = TbsCertificateStructure.GetInstance(seq[0]);
			this.sigAlgID = AlgorithmIdentifier.GetInstance(seq[1]);
			this.sig = DerBitString.GetInstance(seq[2]);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
		public static X509CertificateStructure GetInstance(object obj)
		{
			if (obj is X509CertificateStructure)
			{
				return (X509CertificateStructure)obj;
			}
			if (obj == null)
			{
				return null;
			}
			return new X509CertificateStructure(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000C4D8 File Offset: 0x0000A6D8
		public TbsCertificateStructure TbsCertificate
		{
			get
			{
				return this.tbsCert;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
		public int Version
		{
			get
			{
				return this.tbsCert.Version;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000C4F0 File Offset: 0x0000A6F0
		public DerInteger SerialNumber
		{
			get
			{
				return this.tbsCert.SerialNumber;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000C500 File Offset: 0x0000A700
		public X509Name Issuer
		{
			get
			{
				return this.tbsCert.Issuer;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000C510 File Offset: 0x0000A710
		public Time StartDate
		{
			get
			{
				return this.tbsCert.StartDate;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000C520 File Offset: 0x0000A720
		public Time EndDate
		{
			get
			{
				return this.tbsCert.EndDate;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000C530 File Offset: 0x0000A730
		public X509Name Subject
		{
			get
			{
				return this.tbsCert.Subject;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000C540 File Offset: 0x0000A740
		public SubjectPublicKeyInfo SubjectPublicKeyInfo
		{
			get
			{
				return this.tbsCert.SubjectPublicKeyInfo;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000C550 File Offset: 0x0000A750
		public AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				return this.sigAlgID;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000C558 File Offset: 0x0000A758
		public DerBitString Signature
		{
			get
			{
				return this.sig;
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000C560 File Offset: 0x0000A760
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.tbsCert,
				this.sigAlgID,
				this.sig
			});
		}

		// Token: 0x0400032C RID: 812
		private readonly TbsCertificateStructure tbsCert;

		// Token: 0x0400032D RID: 813
		private readonly AlgorithmIdentifier sigAlgID;

		// Token: 0x0400032E RID: 814
		private readonly DerBitString sig;
	}
}
