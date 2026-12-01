using System;

namespace Ionic.Zip
{
	// Token: 0x020002A3 RID: 675
	public enum ZipEntrySource
	{
		// Token: 0x040009DF RID: 2527
		None,
		// Token: 0x040009E0 RID: 2528
		FileSystem,
		// Token: 0x040009E1 RID: 2529
		Stream,
		// Token: 0x040009E2 RID: 2530
		ZipFile,
		// Token: 0x040009E3 RID: 2531
		WriteDelegate,
		// Token: 0x040009E4 RID: 2532
		JitStream,
		// Token: 0x040009E5 RID: 2533
		ZipOutputStream
	}
}
