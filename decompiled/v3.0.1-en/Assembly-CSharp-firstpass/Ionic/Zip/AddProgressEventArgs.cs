using System;

namespace Ionic.Zip
{
	// Token: 0x0200028D RID: 653
	public class AddProgressEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000D39 RID: 3385 RVA: 0x0002E260 File Offset: 0x0002C460
		internal AddProgressEventArgs()
		{
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0002E268 File Offset: 0x0002C468
		private AddProgressEventArgs(string archiveName, ZipProgressEventType flavor) : base(archiveName, flavor)
		{
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0002E274 File Offset: 0x0002C474
		internal static AddProgressEventArgs AfterEntry(string archiveName, ZipEntry entry, int entriesTotal)
		{
			return new AddProgressEventArgs(archiveName, ZipProgressEventType.Adding_AfterAddEntry)
			{
				EntriesTotal = entriesTotal,
				CurrentEntry = entry
			};
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0002E298 File Offset: 0x0002C498
		internal static AddProgressEventArgs Started(string archiveName)
		{
			return new AddProgressEventArgs(archiveName, ZipProgressEventType.Adding_Started);
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0002E2B0 File Offset: 0x0002C4B0
		internal static AddProgressEventArgs Completed(string archiveName)
		{
			return new AddProgressEventArgs(archiveName, ZipProgressEventType.Adding_Completed);
		}
	}
}
