using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200019E RID: 414
	public class TlsNullCompression : TlsCompression
	{
		// Token: 0x06000883 RID: 2179 RVA: 0x0002E9E0 File Offset: 0x0002CBE0
		public virtual Stream Compress(Stream output)
		{
			return output;
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0002E9E4 File Offset: 0x0002CBE4
		public virtual Stream Decompress(Stream output)
		{
			return output;
		}
	}
}
