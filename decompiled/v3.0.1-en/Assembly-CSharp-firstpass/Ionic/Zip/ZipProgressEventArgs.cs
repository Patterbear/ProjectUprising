using System;

namespace Ionic.Zip
{
	// Token: 0x0200028B RID: 651
	public class ZipProgressEventArgs : EventArgs
	{
		// Token: 0x06000D22 RID: 3362 RVA: 0x0002E0F4 File Offset: 0x0002C2F4
		internal ZipProgressEventArgs()
		{
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0002E0FC File Offset: 0x0002C2FC
		internal ZipProgressEventArgs(string archiveName, ZipProgressEventType flavor)
		{
			this._archiveName = archiveName;
			this._flavor = flavor;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x0002E114 File Offset: 0x0002C314
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x0002E11C File Offset: 0x0002C31C
		public int EntriesTotal
		{
			get
			{
				return this._entriesTotal;
			}
			set
			{
				this._entriesTotal = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x0002E128 File Offset: 0x0002C328
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x0002E130 File Offset: 0x0002C330
		public ZipEntry CurrentEntry
		{
			get
			{
				return this._latestEntry;
			}
			set
			{
				this._latestEntry = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0002E13C File Offset: 0x0002C33C
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x0002E144 File Offset: 0x0002C344
		public bool Cancel
		{
			get
			{
				return this._cancel;
			}
			set
			{
				this._cancel = (this._cancel || value);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0002E15C File Offset: 0x0002C35C
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x0002E164 File Offset: 0x0002C364
		public ZipProgressEventType EventType
		{
			get
			{
				return this._flavor;
			}
			set
			{
				this._flavor = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0002E170 File Offset: 0x0002C370
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x0002E178 File Offset: 0x0002C378
		public string ArchiveName
		{
			get
			{
				return this._archiveName;
			}
			set
			{
				this._archiveName = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x0002E184 File Offset: 0x0002C384
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x0002E18C File Offset: 0x0002C38C
		public long BytesTransferred
		{
			get
			{
				return this._bytesTransferred;
			}
			set
			{
				this._bytesTransferred = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x0002E198 File Offset: 0x0002C398
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x0002E1A0 File Offset: 0x0002C3A0
		public long TotalBytesToTransfer
		{
			get
			{
				return this._totalBytesToTransfer;
			}
			set
			{
				this._totalBytesToTransfer = value;
			}
		}

		// Token: 0x04000956 RID: 2390
		private int _entriesTotal;

		// Token: 0x04000957 RID: 2391
		private bool _cancel;

		// Token: 0x04000958 RID: 2392
		private ZipEntry _latestEntry;

		// Token: 0x04000959 RID: 2393
		private ZipProgressEventType _flavor;

		// Token: 0x0400095A RID: 2394
		private string _archiveName;

		// Token: 0x0400095B RID: 2395
		private long _bytesTransferred;

		// Token: 0x0400095C RID: 2396
		private long _totalBytesToTransfer;
	}
}
