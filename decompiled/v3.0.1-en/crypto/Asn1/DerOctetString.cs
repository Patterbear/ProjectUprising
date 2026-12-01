using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000055 RID: 85
	public class DerOctetString : Asn1OctetString
	{
		// Token: 0x06000116 RID: 278 RVA: 0x000061FC File Offset: 0x000043FC
		public DerOctetString(byte[] str) : base(str)
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00006208 File Offset: 0x00004408
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(4, this.str);
		}
	}
}
