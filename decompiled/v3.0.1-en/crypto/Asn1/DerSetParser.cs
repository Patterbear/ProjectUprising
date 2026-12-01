using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200005C RID: 92
	public class DerSetParser : Asn1SetParser, IAsn1Convertible
	{
		// Token: 0x0600013A RID: 314 RVA: 0x0000687C File Offset: 0x00004A7C
		internal DerSetParser(Asn1StreamParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000688C File Offset: 0x00004A8C
		public Asn1Object ToAsn1Object()
		{
			return new DerSet(this._parser.ReadVector(), false);
		}

		// Token: 0x04000163 RID: 355
		private readonly Asn1StreamParser _parser;
	}
}
