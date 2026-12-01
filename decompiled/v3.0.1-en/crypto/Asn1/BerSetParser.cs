using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200003D RID: 61
	public class BerSetParser : Asn1SetParser, IAsn1Convertible
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00003AF4 File Offset: 0x00001CF4
		internal BerSetParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003B04 File Offset: 0x00001D04
		public Asn1Object ToAsn1Object()
		{
			return new BerSet(this._parser.ReadVector(), false);
		}

		// Token: 0x04000110 RID: 272
		private readonly Asn1StreamParser _parser;
	}
}
