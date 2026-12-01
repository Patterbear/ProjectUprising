using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public class Asn1ParsingException : InvalidOperationException
	{
		// Token: 0x06000031 RID: 49 RVA: 0x0000297C File Offset: 0x00000B7C
		public Asn1ParsingException()
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002984 File Offset: 0x00000B84
		public Asn1ParsingException(string message) : base(message)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002990 File Offset: 0x00000B90
		public Asn1ParsingException(string message, Exception exception) : base(message, exception)
		{
		}
	}
}
