using System;

namespace Ionic.Zip
{
	// Token: 0x020002A1 RID: 673
	[Flags]
	public enum ZipEntryTimestamp
	{
		// Token: 0x040009D6 RID: 2518
		None = 0,
		// Token: 0x040009D7 RID: 2519
		DOS = 1,
		// Token: 0x040009D8 RID: 2520
		Windows = 2,
		// Token: 0x040009D9 RID: 2521
		Unix = 4,
		// Token: 0x040009DA RID: 2522
		InfoZip1 = 8
	}
}
