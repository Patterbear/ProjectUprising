using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200005F RID: 95
	public class DerTaggedObject : Asn1TaggedObject
	{
		// Token: 0x06000146 RID: 326 RVA: 0x00006948 File Offset: 0x00004B48
		public DerTaggedObject(int tagNo, Asn1Encodable obj) : base(tagNo, obj)
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006954 File Offset: 0x00004B54
		public DerTaggedObject(bool explicitly, int tagNo, Asn1Encodable obj) : base(explicitly, tagNo, obj)
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006960 File Offset: 0x00004B60
		internal override void Encode(DerOutputStream derOut)
		{
			if (!base.IsEmpty())
			{
				byte[] derEncoded = this.obj.GetDerEncoded();
				if (this.explicitly)
				{
					derOut.WriteEncoded(160, this.tagNo, derEncoded);
				}
				else
				{
					int flags = (int)((derEncoded[0] & 32) | 128);
					derOut.WriteTag(flags, this.tagNo);
					derOut.Write(derEncoded, 1, derEncoded.Length - 1);
				}
			}
			else
			{
				derOut.WriteEncoded(160, this.tagNo, new byte[0]);
			}
		}
	}
}
