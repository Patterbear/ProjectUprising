using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200005A RID: 90
	public class DerSequenceParser : Asn1SequenceParser, IAsn1Convertible
	{
		// Token: 0x06000131 RID: 305 RVA: 0x00006704 File Offset: 0x00004904
		internal DerSequenceParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006714 File Offset: 0x00004914
		public Asn1Object ToAsn1Object()
		{
			return new DerSequence(this._parser.ReadVector());
		}

		// Token: 0x04000161 RID: 353
		private readonly Asn1StreamParser _parser;
	}
}
