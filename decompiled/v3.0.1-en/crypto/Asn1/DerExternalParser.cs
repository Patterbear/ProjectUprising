using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200004D RID: 77
	public class DerExternalParser : Asn1Encodable
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00005360 File Offset: 0x00003560
		public DerExternalParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005370 File Offset: 0x00003570
		public override Asn1Object ToAsn1Object()
		{
			return new DerExternal(this._parser.ReadVector());
		}

		// Token: 0x04000152 RID: 338
		private readonly Asn1StreamParser _parser;
	}
}
