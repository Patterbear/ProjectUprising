using System;

namespace Ionic.Zlib
{
	// Token: 0x020002BD RID: 701
	internal class WorkItem
	{
		// Token: 0x0600102D RID: 4141 RVA: 0x00041BE4 File Offset: 0x0003FDE4
		public WorkItem(int size, CompressionLevel compressLevel, CompressionStrategy strategy, int ix)
		{
			this.buffer = new byte[size];
			int num = size + (size / 32768 + 1) * 5 * 2;
			this.compressed = new byte[num];
			this.compressor = new ZlibCodec();
			this.compressor.InitializeDeflate(compressLevel, false);
			this.compressor.OutputBuffer = this.compressed;
			this.compressor.InputBuffer = this.buffer;
			this.index = ix;
		}

		// Token: 0x04000B4D RID: 2893
		public byte[] buffer;

		// Token: 0x04000B4E RID: 2894
		public byte[] compressed;

		// Token: 0x04000B4F RID: 2895
		public int crc;

		// Token: 0x04000B50 RID: 2896
		public int index;

		// Token: 0x04000B51 RID: 2897
		public int ordinal;

		// Token: 0x04000B52 RID: 2898
		public int inputBytesAvailable;

		// Token: 0x04000B53 RID: 2899
		public int compressedBytesAvailable;

		// Token: 0x04000B54 RID: 2900
		public ZlibCodec compressor;
	}
}
