using System;

namespace Ionic.Zlib
{
	// Token: 0x020002C7 RID: 711
	internal static class InternalConstants
	{
		// Token: 0x04000BAD RID: 2989
		internal static readonly int MAX_BITS = 15;

		// Token: 0x04000BAE RID: 2990
		internal static readonly int BL_CODES = 19;

		// Token: 0x04000BAF RID: 2991
		internal static readonly int D_CODES = 30;

		// Token: 0x04000BB0 RID: 2992
		internal static readonly int LITERALS = 256;

		// Token: 0x04000BB1 RID: 2993
		internal static readonly int LENGTH_CODES = 29;

		// Token: 0x04000BB2 RID: 2994
		internal static readonly int L_CODES = InternalConstants.LITERALS + 1 + InternalConstants.LENGTH_CODES;

		// Token: 0x04000BB3 RID: 2995
		internal static readonly int MAX_BL_BITS = 7;

		// Token: 0x04000BB4 RID: 2996
		internal static readonly int REP_3_6 = 16;

		// Token: 0x04000BB5 RID: 2997
		internal static readonly int REPZ_3_10 = 17;

		// Token: 0x04000BB6 RID: 2998
		internal static readonly int REPZ_11_138 = 18;
	}
}
