using System;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x02000071 RID: 113
	public class OcspResponse : Asn1Encodable
	{
		// Token: 0x0600017C RID: 380 RVA: 0x00007710 File Offset: 0x00005910
		private OcspResponse(Asn1Sequence seq)
		{
			this.responseStatus = new OcspResponseStatus(DerEnumerated.GetInstance(seq[0]));
			if (seq.Count == 2)
			{
				this.responseBytes = ResponseBytes.GetInstance((Asn1TaggedObject)seq[1], true);
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00007760 File Offset: 0x00005960
		public static OcspResponse GetInstance(object obj)
		{
			if (obj == null || obj is OcspResponse)
			{
				return (OcspResponse)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OcspResponse((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + obj.GetType().Name, "obj");
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000077BC File Offset: 0x000059BC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.responseStatus
			});
			if (this.responseBytes != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.responseBytes)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040001B4 RID: 436
		private readonly OcspResponseStatus responseStatus;

		// Token: 0x040001B5 RID: 437
		private readonly ResponseBytes responseBytes;
	}
}
