using System;

namespace Org.BouncyCastle.Asn1.Misc
{
	// Token: 0x0200006D RID: 109
	public class NetscapeRevocationUrl : DerIA5String
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00007220 File Offset: 0x00005420
		public NetscapeRevocationUrl(DerIA5String str) : base(str.GetString())
		{
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00007230 File Offset: 0x00005430
		public override string ToString()
		{
			return "NetscapeRevocationUrl: " + this.GetString();
		}
	}
}
