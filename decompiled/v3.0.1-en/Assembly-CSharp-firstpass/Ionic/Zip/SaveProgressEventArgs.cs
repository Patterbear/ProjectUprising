using System;

namespace Ionic.Zip
{
	// Token: 0x0200028E RID: 654
	public class SaveProgressEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000D3E RID: 3390 RVA: 0x0002E2C8 File Offset: 0x0002C4C8
		internal SaveProgressEventArgs(string archiveName, bool before, int entriesTotal, int entriesSaved, ZipEntry entry) : base(archiveName, (!before) ? ZipProgressEventType.Saving_AfterWriteEntry : ZipProgressEventType.Saving_BeforeWriteEntry)
		{
			base.EntriesTotal = entriesTotal;
			base.CurrentEntry = entry;
			this._entriesSaved = entriesSaved;
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0002E304 File Offset: 0x0002C504
		internal SaveProgressEventArgs()
		{
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0002E30C File Offset: 0x0002C50C
		internal SaveProgressEventArgs(string archiveName, ZipProgressEventType flavor) : base(archiveName, flavor)
		{
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0002E318 File Offset: 0x0002C518
		internal static SaveProgressEventArgs ByteUpdate(string archiveName, ZipEntry entry, long bytesXferred, long totalBytes)
		{
			return new SaveProgressEventArgs(archiveName, ZipProgressEventType.Saving_EntryBytesRead)
			{
				ArchiveName = archiveName,
				CurrentEntry = entry,
				BytesTransferred = bytesXferred,
				TotalBytesToTransfer = totalBytes
			};
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0002E34C File Offset: 0x0002C54C
		internal static SaveProgressEventArgs Started(string archiveName)
		{
			return new SaveProgressEventArgs(archiveName, ZipProgressEventType.Saving_Started);
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0002E364 File Offset: 0x0002C564
		internal static SaveProgressEventArgs Completed(string archiveName)
		{
			return new SaveProgressEventArgs(archiveName, ZipProgressEventType.Saving_Completed);
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0002E37C File Offset: 0x0002C57C
		public int EntriesSaved
		{
			get
			{
				return this._entriesSaved;
			}
		}

		// Token: 0x0400095D RID: 2397
		private int _entriesSaved;
	}
}
