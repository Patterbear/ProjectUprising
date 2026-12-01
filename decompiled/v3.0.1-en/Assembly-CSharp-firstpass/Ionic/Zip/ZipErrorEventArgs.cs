using System;

namespace Ionic.Zip
{
	// Token: 0x02000290 RID: 656
	public class ZipErrorEventArgs : ZipProgressEventArgs
	{
		// Token: 0x06000D50 RID: 3408 RVA: 0x0002E4FC File Offset: 0x0002C6FC
		private ZipErrorEventArgs()
		{
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0002E504 File Offset: 0x0002C704
		internal static ZipErrorEventArgs Saving(string archiveName, ZipEntry entry, Exception exception)
		{
			return new ZipErrorEventArgs
			{
				EventType = ZipProgressEventType.Error_Saving,
				ArchiveName = archiveName,
				CurrentEntry = entry,
				_exc = exception
			};
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0002E538 File Offset: 0x0002C738
		public Exception Exception
		{
			get
			{
				return this._exc;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0002E540 File Offset: 0x0002C740
		public string FileName
		{
			get
			{
				return base.CurrentEntry.LocalFileName;
			}
		}

		// Token: 0x04000960 RID: 2400
		private Exception _exc;
	}
}
