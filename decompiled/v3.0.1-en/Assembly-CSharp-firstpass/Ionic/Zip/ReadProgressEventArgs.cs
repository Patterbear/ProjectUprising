using System;

namespace Ionic.Zip
{
	// Token: 0x0200028C RID: 652
	public class ReadProgressEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000D32 RID: 3378 RVA: 0x0002E1AC File Offset: 0x0002C3AC
		internal ReadProgressEventArgs()
		{
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0002E1B4 File Offset: 0x0002C3B4
		private ReadProgressEventArgs(string archiveName, ZipProgressEventType flavor) : base(archiveName, flavor)
		{
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0002E1C0 File Offset: 0x0002C3C0
		internal static ReadProgressEventArgs Before(string archiveName, int entriesTotal)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_BeforeReadEntry)
			{
				EntriesTotal = entriesTotal
			};
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0002E1E0 File Offset: 0x0002C3E0
		internal static ReadProgressEventArgs After(string archiveName, ZipEntry entry, int entriesTotal)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_AfterReadEntry)
			{
				EntriesTotal = entriesTotal,
				CurrentEntry = entry
			};
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0002E204 File Offset: 0x0002C404
		internal static ReadProgressEventArgs Started(string archiveName)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_Started);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0002E21C File Offset: 0x0002C41C
		internal static ReadProgressEventArgs ByteUpdate(string archiveName, ZipEntry entry, long bytesXferred, long totalBytes)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_ArchiveBytesRead)
			{
				CurrentEntry = entry,
				BytesTransferred = bytesXferred,
				TotalBytesToTransfer = totalBytes
			};
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0002E248 File Offset: 0x0002C448
		internal static ReadProgressEventArgs Completed(string archiveName)
		{
			return new ReadProgressEventArgs(archiveName, ZipProgressEventType.Reading_Completed);
		}
	}
}
