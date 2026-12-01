using System;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x02000077 RID: 119
	public class ContentInfo : Asn1Encodable
	{
		// Token: 0x0600018C RID: 396 RVA: 0x00007AF0 File Offset: 0x00005CF0
		private ContentInfo(Asn1Sequence seq)
		{
			this.contentType = (DerObjectIdentifier)seq[0];
			if (seq.Count > 1)
			{
				this.content = ((Asn1TaggedObject)seq[1]).GetObject();
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00007B30 File Offset: 0x00005D30
		public static ContentInfo GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			ContentInfo contentInfo = obj as ContentInfo;
			if (contentInfo != null)
			{
				return contentInfo;
			}
			return new ContentInfo(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00007B60 File Offset: 0x00005D60
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.contentType
			});
			if (this.content != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new BerTaggedObject(0, this.content)
				});
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x040001CE RID: 462
		private readonly DerObjectIdentifier contentType;

		// Token: 0x040001CF RID: 463
		private readonly Asn1Encodable content;
	}
}
