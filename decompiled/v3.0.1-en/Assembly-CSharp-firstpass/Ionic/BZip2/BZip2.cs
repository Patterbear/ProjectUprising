using System;

namespace Ionic.BZip2
{
	// Token: 0x0200027E RID: 638
	internal static class BZip2
	{
		// Token: 0x06000CAF RID: 3247 RVA: 0x0002C838 File Offset: 0x0002AA38
		internal static T[][] InitRectangularArray<T>(int d1, int d2)
		{
			T[][] array = new T[d1][];
			for (int i = 0; i < d1; i++)
			{
				array[i] = new T[d2];
			}
			return array;
		}

		// Token: 0x040008EC RID: 2284
		public static readonly int BlockSizeMultiple = 100000;

		// Token: 0x040008ED RID: 2285
		public static readonly int MinBlockSize = 1;

		// Token: 0x040008EE RID: 2286
		public static readonly int MaxBlockSize = 9;

		// Token: 0x040008EF RID: 2287
		public static readonly int MaxAlphaSize = 258;

		// Token: 0x040008F0 RID: 2288
		public static readonly int MaxCodeLength = 23;

		// Token: 0x040008F1 RID: 2289
		public static readonly char RUNA = '\0';

		// Token: 0x040008F2 RID: 2290
		public static readonly char RUNB = '\u0001';

		// Token: 0x040008F3 RID: 2291
		public static readonly int NGroups = 6;

		// Token: 0x040008F4 RID: 2292
		public static readonly int G_SIZE = 50;

		// Token: 0x040008F5 RID: 2293
		public static readonly int N_ITERS = 4;

		// Token: 0x040008F6 RID: 2294
		public static readonly int MaxSelectors = 2 + 900000 / BZip2.G_SIZE;

		// Token: 0x040008F7 RID: 2295
		public static readonly int NUM_OVERSHOOT_BYTES = 20;

		// Token: 0x040008F8 RID: 2296
		internal static readonly int QSORT_STACK_SIZE = 1000;
	}
}
