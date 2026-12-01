using System;
using System.IO;

namespace Ionic.BZip2
{
	// Token: 0x02000282 RID: 642
	internal class WorkItem
	{
		// Token: 0x06000CCF RID: 3279 RVA: 0x0002CE58 File Offset: 0x0002B058
		public WorkItem(int ix, int blockSize)
		{
			this.ms = new MemoryStream();
			this.bw = new BitWriter(this.ms);
			this.Compressor = new BZip2Compressor(this.bw, blockSize);
			this.index = ix;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x0002CE98 File Offset: 0x0002B098
		// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x0002CEA0 File Offset: 0x0002B0A0
		public BZip2Compressor Compressor { get; private set; }

		// Token: 0x0400090A RID: 2314
		public int index;

		// Token: 0x0400090B RID: 2315
		public MemoryStream ms;

		// Token: 0x0400090C RID: 2316
		public int ordinal;

		// Token: 0x0400090D RID: 2317
		public BitWriter bw;
	}
}
