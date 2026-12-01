using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000189 RID: 393
	public interface TlsCompression
	{
		// Token: 0x060007FC RID: 2044
		Stream Compress(Stream output);

		// Token: 0x060007FD RID: 2045
		Stream Decompress(Stream output);
	}
}
