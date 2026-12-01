using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200016D RID: 365
	internal class DigestInputBuffer : MemoryStream
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x0002A394 File Offset: 0x00028594
		internal void UpdateDigest(IDigest d)
		{
			this.WriteTo(new DigestInputBuffer.DigStream(d));
		}

		// Token: 0x0200016E RID: 366
		private class DigStream : BaseOutputStream
		{
			// Token: 0x06000764 RID: 1892 RVA: 0x0002A3A4 File Offset: 0x000285A4
			internal DigStream(IDigest d)
			{
				this.d = d;
			}

			// Token: 0x06000765 RID: 1893 RVA: 0x0002A3B4 File Offset: 0x000285B4
			public override void WriteByte(byte b)
			{
				this.d.Update(b);
			}

			// Token: 0x06000766 RID: 1894 RVA: 0x0002A3C4 File Offset: 0x000285C4
			public override void Write(byte[] buf, int off, int len)
			{
				this.d.BlockUpdate(buf, off, len);
			}

			// Token: 0x04000785 RID: 1925
			private readonly IDigest d;
		}
	}
}
