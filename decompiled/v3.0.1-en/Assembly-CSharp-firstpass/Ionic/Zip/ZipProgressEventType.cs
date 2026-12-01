using System;

namespace Ionic.Zip
{
	// Token: 0x0200028A RID: 650
	public enum ZipProgressEventType
	{
		// Token: 0x0400093E RID: 2366
		Adding_Started,
		// Token: 0x0400093F RID: 2367
		Adding_AfterAddEntry,
		// Token: 0x04000940 RID: 2368
		Adding_Completed,
		// Token: 0x04000941 RID: 2369
		Reading_Started,
		// Token: 0x04000942 RID: 2370
		Reading_BeforeReadEntry,
		// Token: 0x04000943 RID: 2371
		Reading_AfterReadEntry,
		// Token: 0x04000944 RID: 2372
		Reading_Completed,
		// Token: 0x04000945 RID: 2373
		Reading_ArchiveBytesRead,
		// Token: 0x04000946 RID: 2374
		Saving_Started,
		// Token: 0x04000947 RID: 2375
		Saving_BeforeWriteEntry,
		// Token: 0x04000948 RID: 2376
		Saving_AfterWriteEntry,
		// Token: 0x04000949 RID: 2377
		Saving_Completed,
		// Token: 0x0400094A RID: 2378
		Saving_AfterSaveTempArchive,
		// Token: 0x0400094B RID: 2379
		Saving_BeforeRenameTempArchive,
		// Token: 0x0400094C RID: 2380
		Saving_AfterRenameTempArchive,
		// Token: 0x0400094D RID: 2381
		Saving_AfterCompileSelfExtractor,
		// Token: 0x0400094E RID: 2382
		Saving_EntryBytesRead,
		// Token: 0x0400094F RID: 2383
		Extracting_BeforeExtractEntry,
		// Token: 0x04000950 RID: 2384
		Extracting_AfterExtractEntry,
		// Token: 0x04000951 RID: 2385
		Extracting_ExtractEntryWouldOverwrite,
		// Token: 0x04000952 RID: 2386
		Extracting_EntryBytesWritten,
		// Token: 0x04000953 RID: 2387
		Extracting_BeforeExtractAll,
		// Token: 0x04000954 RID: 2388
		Extracting_AfterExtractAll,
		// Token: 0x04000955 RID: 2389
		Error_Saving
	}
}
