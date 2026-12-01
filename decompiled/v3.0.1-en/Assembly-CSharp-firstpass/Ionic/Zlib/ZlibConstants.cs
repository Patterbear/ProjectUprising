using System;

namespace Ionic.Zlib
{
	// Token: 0x020002CE RID: 718
	public static class ZlibConstants
	{
		// Token: 0x04000BEC RID: 3052
		public const int WindowBitsMax = 15;

		// Token: 0x04000BED RID: 3053
		public const int WindowBitsDefault = 15;

		// Token: 0x04000BEE RID: 3054
		public const int Z_OK = 0;

		// Token: 0x04000BEF RID: 3055
		public const int Z_STREAM_END = 1;

		// Token: 0x04000BF0 RID: 3056
		public const int Z_NEED_DICT = 2;

		// Token: 0x04000BF1 RID: 3057
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x04000BF2 RID: 3058
		public const int Z_DATA_ERROR = -3;

		// Token: 0x04000BF3 RID: 3059
		public const int Z_BUF_ERROR = -5;

		// Token: 0x04000BF4 RID: 3060
		public const int WorkingBufferSizeDefault = 16384;

		// Token: 0x04000BF5 RID: 3061
		public const int WorkingBufferSizeMin = 1024;
	}
}
