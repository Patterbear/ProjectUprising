using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200017B RID: 379
	internal class SignerInputBuffer : MemoryStream
	{
		// Token: 0x060007B8 RID: 1976 RVA: 0x0002B220 File Offset: 0x00029420
		internal void UpdateSigner(ISigner s)
		{
			this.WriteTo(new SignerInputBuffer.SigStream(s));
		}

		// Token: 0x0200017C RID: 380
		private class SigStream : BaseOutputStream
		{
			// Token: 0x060007B9 RID: 1977 RVA: 0x0002B230 File Offset: 0x00029430
			internal SigStream(ISigner s)
			{
				this.s = s;
			}

			// Token: 0x060007BA RID: 1978 RVA: 0x0002B240 File Offset: 0x00029440
			public override void WriteByte(byte b)
			{
				this.s.Update(b);
			}

			// Token: 0x060007BB RID: 1979 RVA: 0x0002B250 File Offset: 0x00029450
			public override void Write(byte[] buf, int off, int len)
			{
				this.s.BlockUpdate(buf, off, len);
			}

			// Token: 0x040007EC RID: 2028
			private readonly ISigner s;
		}
	}
}
