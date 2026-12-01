using System;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000DF RID: 223
	public class X9ECPoint : Asn1Encodable
	{
		// Token: 0x06000313 RID: 787 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
		public X9ECPoint(ECPoint p)
		{
			this.p = p.Normalize();
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000F204 File Offset: 0x0000D404
		public X9ECPoint(ECCurve c, Asn1OctetString s)
		{
			this.p = c.DecodePoint(s.GetOctets());
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000F220 File Offset: 0x0000D420
		public ECPoint Point
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000F228 File Offset: 0x0000D428
		public override Asn1Object ToAsn1Object()
		{
			return new DerOctetString(this.p.GetEncoded());
		}

		// Token: 0x040003BF RID: 959
		private readonly ECPoint p;
	}
}
