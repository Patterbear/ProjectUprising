using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200003B RID: 59
	public class BerSequenceParser : Asn1SequenceParser, IAsn1Convertible
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00003A0C File Offset: 0x00001C0C
		internal BerSequenceParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003A1C File Offset: 0x00001C1C
		public Asn1Object ToAsn1Object()
		{
			return new BerSequence(this._parser.ReadVector());
		}

		// Token: 0x0400010E RID: 270
		private readonly Asn1StreamParser _parser;
	}
}
