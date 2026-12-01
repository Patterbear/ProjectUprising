using System;

namespace Ionic.Zip
{
	// Token: 0x0200028F RID: 655
	public class ExtractProgressEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000D45 RID: 3397 RVA: 0x0002E384 File Offset: 0x0002C584
		internal ExtractProgressEventArgs(string archiveName, bool before, int entriesTotal, int entriesExtracted, ZipEntry entry, string extractLocation) : base(archiveName, (!before) ? ZipProgressEventType.Extracting_AfterExtractEntry : ZipProgressEventType.Extracting_BeforeExtractEntry)
		{
			base.EntriesTotal = entriesTotal;
			base.CurrentEntry = entry;
			this._entriesExtracted = entriesExtracted;
			this._target = extractLocation;
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0002E3C8 File Offset: 0x0002C5C8
		internal ExtractProgressEventArgs(string archiveName, ZipProgressEventType flavor) : base(archiveName, flavor)
		{
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0002E3D4 File Offset: 0x0002C5D4
		internal ExtractProgressEventArgs()
		{
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0002E3DC File Offset: 0x0002C5DC
		internal static ExtractProgressEventArgs BeforeExtractEntry(string archiveName, ZipEntry entry, string extractLocation)
		{
			return new ExtractProgressEventArgs
			{
				ArchiveName = archiveName,
				EventType = ZipProgressEventType.Extracting_BeforeExtractEntry,
				CurrentEntry = entry,
				_target = extractLocation
			};
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0002E410 File Offset: 0x0002C610
		internal static ExtractProgressEventArgs ExtractExisting(string archiveName, ZipEntry entry, string extractLocation)
		{
			return new ExtractProgressEventArgs
			{
				ArchiveName = archiveName,
				EventType = ZipProgressEventType.Extracting_ExtractEntryWouldOverwrite,
				CurrentEntry = entry,
				_target = extractLocation
			};
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0002E444 File Offset: 0x0002C644
		internal static ExtractProgressEventArgs AfterExtractEntry(string archiveName, ZipEntry entry, string extractLocation)
		{
			return new ExtractProgressEventArgs
			{
				ArchiveName = archiveName,
				EventType = ZipProgressEventType.Extracting_AfterExtractEntry,
				CurrentEntry = entry,
				_target = extractLocation
			};
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0002E478 File Offset: 0x0002C678
		internal static ExtractProgressEventArgs ExtractAllStarted(string archiveName, string extractLocation)
		{
			return new ExtractProgressEventArgs(archiveName, ZipProgressEventType.Extracting_BeforeExtractAll)
			{
				_target = extractLocation
			};
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0002E498 File Offset: 0x0002C698
		internal static ExtractProgressEventArgs ExtractAllCompleted(string archiveName, string extractLocation)
		{
			return new ExtractProgressEventArgs(archiveName, ZipProgressEventType.Extracting_AfterExtractAll)
			{
				_target = extractLocation
			};
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0002E4B8 File Offset: 0x0002C6B8
		internal static ExtractProgressEventArgs ByteUpdate(string archiveName, ZipEntry entry, long bytesWritten, long totalBytes)
		{
			return new ExtractProgressEventArgs(archiveName, ZipProgressEventType.Extracting_EntryBytesWritten)
			{
				ArchiveName = archiveName,
				CurrentEntry = entry,
				BytesTransferred = bytesWritten,
				TotalBytesToTransfer = totalBytes
			};
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0002E4EC File Offset: 0x0002C6EC
		public int EntriesExtracted
		{
			get
			{
				return this._entriesExtracted;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0002E4F4 File Offset: 0x0002C6F4
		public string ExtractLocation
		{
			get
			{
				return this._target;
			}
		}

		// Token: 0x0400095E RID: 2398
		private int _entriesExtracted;

		// Token: 0x0400095F RID: 2399
		private string _target;
	}
}
