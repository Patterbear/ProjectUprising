using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B6 RID: 182
	public class SubjectPublicKeyInfo : Asn1Encodable
	{
		// Token: 0x06000267 RID: 615 RVA: 0x0000C008 File Offset: 0x0000A208
		private SubjectPublicKeyInfo(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.algID = AlgorithmIdentifier.GetInstance(seq[0]);
			this.keyData = DerBitString.GetInstance(seq[1]);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000C06C File Offset: 0x0000A26C
		public static SubjectPublicKeyInfo GetInstance(object obj)
		{
			if (obj is SubjectPublicKeyInfo)
			{
				return (SubjectPublicKeyInfo)obj;
			}
			if (obj != null)
			{
				return new SubjectPublicKeyInfo(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000C094 File Offset: 0x0000A294
		public AlgorithmIdentifier AlgorithmID
		{
			get
			{
				return this.algID;
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000C09C File Offset: 0x0000A29C
		public Asn1Object GetPublicKey()
		{
			return Asn1Object.FromByteArray(this.keyData.GetBytes());
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		public DerBitString PublicKeyData
		{
			get
			{
				return this.keyData;
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.algID,
				this.keyData
			});
		}

		// Token: 0x0400031D RID: 797
		private readonly AlgorithmIdentifier algID;

		// Token: 0x0400031E RID: 798
		private readonly DerBitString keyData;
	}
}
