using System;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x02000073 RID: 115
	public class ResponseBytes : Asn1Encodable
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00007820 File Offset: 0x00005A20
		private ResponseBytes(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.responseType = DerObjectIdentifier.GetInstance(seq[0]);
			this.response = Asn1OctetString.GetInstance(seq[1]);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007874 File Offset: 0x00005A74
		public static ResponseBytes GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return ResponseBytes.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00007884 File Offset: 0x00005A84
		public static ResponseBytes GetInstance(object obj)
		{
			if (obj == null || obj is ResponseBytes)
			{
				return (ResponseBytes)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ResponseBytes((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + obj.GetType().Name, "obj");
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000078E0 File Offset: 0x00005AE0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.responseType,
				this.response
			});
		}

		// Token: 0x040001BC RID: 444
		private readonly DerObjectIdentifier responseType;

		// Token: 0x040001BD RID: 445
		private readonly Asn1OctetString response;
	}
}
