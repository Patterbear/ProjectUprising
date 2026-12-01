using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x0200007A RID: 122
	public class SignedData : Asn1Encodable
	{
		// Token: 0x06000195 RID: 405 RVA: 0x00008354 File Offset: 0x00006554
		private SignedData(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.version = (DerInteger)enumerator.Current;
			enumerator.MoveNext();
			this.digestAlgorithms = (Asn1Set)enumerator.Current;
			enumerator.MoveNext();
			this.contentInfo = ContentInfo.GetInstance(enumerator.Current);
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Asn1Object asn1Object = (Asn1Object)obj;
				if (asn1Object is DerTaggedObject)
				{
					DerTaggedObject derTaggedObject = (DerTaggedObject)asn1Object;
					int tagNo = derTaggedObject.TagNo;
					if (tagNo != 0)
					{
						if (tagNo != 1)
						{
							throw new ArgumentException("unknown tag value " + derTaggedObject.TagNo);
						}
						this.crls = Asn1Set.GetInstance(derTaggedObject, false);
					}
					else
					{
						this.certificates = Asn1Set.GetInstance(derTaggedObject, false);
					}
				}
				else
				{
					this.signerInfos = (Asn1Set)asn1Object;
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00008450 File Offset: 0x00006650
		public static SignedData GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			SignedData signedData = obj as SignedData;
			if (signedData != null)
			{
				return signedData;
			}
			return new SignedData(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00008480 File Offset: 0x00006680
		public Asn1Set Certificates
		{
			get
			{
				return this.certificates;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00008488 File Offset: 0x00006688
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.version,
				this.digestAlgorithms,
				this.contentInfo
			});
			if (this.certificates != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.certificates)
				});
			}
			if (this.crls != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.crls)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				this.signerInfos
			});
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x04000255 RID: 597
		private readonly DerInteger version;

		// Token: 0x04000256 RID: 598
		private readonly Asn1Set digestAlgorithms;

		// Token: 0x04000257 RID: 599
		private readonly ContentInfo contentInfo;

		// Token: 0x04000258 RID: 600
		private readonly Asn1Set certificates;

		// Token: 0x04000259 RID: 601
		private readonly Asn1Set crls;

		// Token: 0x0400025A RID: 602
		private readonly Asn1Set signerInfos;
	}
}
