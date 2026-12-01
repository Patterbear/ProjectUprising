using System;

namespace Ionic.Zip
{
	// Token: 0x0200029B RID: 667
	internal static class ZipConstants
	{
		// Token: 0x0400096E RID: 2414
		public const uint PackedToRemovableMedia = 808471376U;

		// Token: 0x0400096F RID: 2415
		public const uint Zip64EndOfCentralDirectoryRecordSignature = 101075792U;

		// Token: 0x04000970 RID: 2416
		public const uint Zip64EndOfCentralDirectoryLocatorSignature = 117853008U;

		// Token: 0x04000971 RID: 2417
		public const uint EndOfCentralDirectorySignature = 101010256U;

		// Token: 0x04000972 RID: 2418
		public const int ZipEntrySignature = 67324752;

		// Token: 0x04000973 RID: 2419
		public const int ZipEntryDataDescriptorSignature = 134695760;

		// Token: 0x04000974 RID: 2420
		public const int SplitArchiveSignature = 134695760;

		// Token: 0x04000975 RID: 2421
		public const int ZipDirEntrySignature = 33639248;

		// Token: 0x04000976 RID: 2422
		public const int AesKeySize = 192;

		// Token: 0x04000977 RID: 2423
		public const int AesBlockSize = 128;

		// Token: 0x04000978 RID: 2424
		public const ushort AesAlgId128 = 26126;

		// Token: 0x04000979 RID: 2425
		public const ushort AesAlgId192 = 26127;

		// Token: 0x0400097A RID: 2426
		public const ushort AesAlgId256 = 26128;
	}
}
