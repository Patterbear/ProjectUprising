using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000056 RID: 86
	public class DerOctetStringParser : Asn1OctetStringParser, IAsn1Convertible
	{
		// Token: 0x06000118 RID: 280 RVA: 0x00006218 File Offset: 0x00004418
		internal DerOctetStringParser(DefiniteLengthInputStream stream)
		{
			this.stream = stream;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006228 File Offset: 0x00004428
		public Stream GetOctetStream()
		{
			return this.stream;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00006230 File Offset: 0x00004430
		public Asn1Object ToAsn1Object()
		{
			Asn1Object result;
			try
			{
				result = new DerOctetString(this.stream.ToArray());
			}
			catch (IOException ex)
			{
				throw new InvalidOperationException("IOException converting stream to byte array: " + ex.Message, ex);
			}
			return result;
		}

		// Token: 0x0400015E RID: 350
		private readonly DefiniteLengthInputStream stream;
	}
}
