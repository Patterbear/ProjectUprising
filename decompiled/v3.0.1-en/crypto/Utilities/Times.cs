using System;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x02000228 RID: 552
	public sealed class Times
	{
		// Token: 0x06000E40 RID: 3648 RVA: 0x0004F464 File Offset: 0x0004D664
		public static long NanoTime()
		{
			return DateTime.UtcNow.Ticks * Times.NanosecondsPerTick;
		}

		// Token: 0x0400098A RID: 2442
		private static long NanosecondsPerTick = 100L;
	}
}
