using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200003F RID: 63
	public class BerTaggedObjectParser : Asn1TaggedObjectParser, IAsn1Convertible
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00003CAC File Offset: 0x00001EAC
		internal BerTaggedObjectParser(bool constructed, int tagNumber, Asn1StreamParser parser)
		{
			this._constructed = constructed;
			this._tagNumber = tagNumber;
			this._parser = parser;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003CCC File Offset: 0x00001ECC
		public int TagNo
		{
			get
			{
				return this._tagNumber;
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003CD4 File Offset: 0x00001ED4
		public Asn1Object ToAsn1Object()
		{
			Asn1Object result;
			try
			{
				result = this._parser.ReadTaggedObject(this._constructed, this._tagNumber);
			}
			catch (IOException ex)
			{
				throw new Asn1ParsingException(ex.Message);
			}
			return result;
		}

		// Token: 0x04000111 RID: 273
		private bool _constructed;

		// Token: 0x04000112 RID: 274
		private int _tagNumber;

		// Token: 0x04000113 RID: 275
		private Asn1StreamParser _parser;
	}
}
