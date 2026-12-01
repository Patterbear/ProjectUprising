using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000036 RID: 54
	public class BerApplicationSpecificParser : IAsn1ApplicationSpecificParser, IAsn1Convertible
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00003694 File Offset: 0x00001894
		internal BerApplicationSpecificParser(int tag, Asn1StreamParser parser)
		{
			this.tag = tag;
			this.parser = parser;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000036AC File Offset: 0x000018AC
		public Asn1Object ToAsn1Object()
		{
			return new BerApplicationSpecific(this.tag, this.parser.ReadVector());
		}

		// Token: 0x04000108 RID: 264
		private readonly int tag;

		// Token: 0x04000109 RID: 265
		private readonly Asn1StreamParser parser;
	}
}
