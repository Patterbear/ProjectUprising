using System;
using System.IO;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200018C RID: 396
	public class TlsDeflateCompression : TlsCompression
	{
		// Token: 0x06000805 RID: 2053 RVA: 0x0002CE74 File Offset: 0x0002B074
		public TlsDeflateCompression() : this(-1)
		{
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0002CE80 File Offset: 0x0002B080
		public TlsDeflateCompression(int level)
		{
			this.zIn = new ZStream();
			this.zIn.inflateInit();
			this.zOut = new ZStream();
			this.zOut.deflateInit(level);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0002CEB8 File Offset: 0x0002B0B8
		public virtual Stream Compress(Stream output)
		{
			return new TlsDeflateCompression.DeflateOutputStream(output, this.zOut, true);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
		public virtual Stream Decompress(Stream output)
		{
			return new TlsDeflateCompression.DeflateOutputStream(output, this.zIn, false);
		}

		// Token: 0x0400080C RID: 2060
		public const int LEVEL_NONE = 0;

		// Token: 0x0400080D RID: 2061
		public const int LEVEL_FASTEST = 1;

		// Token: 0x0400080E RID: 2062
		public const int LEVEL_SMALLEST = 9;

		// Token: 0x0400080F RID: 2063
		public const int LEVEL_DEFAULT = -1;

		// Token: 0x04000810 RID: 2064
		protected readonly ZStream zIn;

		// Token: 0x04000811 RID: 2065
		protected readonly ZStream zOut;

		// Token: 0x0200018D RID: 397
		protected class DeflateOutputStream : ZOutputStream
		{
			// Token: 0x06000809 RID: 2057 RVA: 0x0002CED8 File Offset: 0x0002B0D8
			public DeflateOutputStream(Stream output, ZStream z, bool compress) : base(output, z)
			{
				this.compress = compress;
				this.FlushMode = 2;
			}

			// Token: 0x0600080A RID: 2058 RVA: 0x0002CEF0 File Offset: 0x0002B0F0
			public override void Flush()
			{
			}
		}
	}
}
