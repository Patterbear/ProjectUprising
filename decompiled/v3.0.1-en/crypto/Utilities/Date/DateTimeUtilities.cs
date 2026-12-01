using System;

namespace Org.BouncyCastle.Utilities.Date
{
	// Token: 0x02000218 RID: 536
	public class DateTimeUtilities
	{
		// Token: 0x06000DF5 RID: 3573 RVA: 0x0004EBD0 File Offset: 0x0004CDD0
		public static long DateTimeToUnixMs(DateTime dateTime)
		{
			if (dateTime.CompareTo(DateTimeUtilities.UnixEpoch) < 0)
			{
				throw new ArgumentException("DateTime value may not be before the epoch", "dateTime");
			}
			return (dateTime.Ticks - DateTimeUtilities.UnixEpoch.Ticks) / 10000L;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0004EC1C File Offset: 0x0004CE1C
		public static long CurrentUnixMs()
		{
			return DateTimeUtilities.DateTimeToUnixMs(DateTime.UtcNow);
		}

		// Token: 0x0400097F RID: 2431
		public static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1);
	}
}
