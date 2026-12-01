using System;
using System.Runtime.InteropServices;

namespace Ionic.Zip
{
	// Token: 0x02000288 RID: 648
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000F")]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	public class ComHelper
	{
		// Token: 0x06000D1C RID: 3356 RVA: 0x0002E0B8 File Offset: 0x0002C2B8
		public bool IsZipFile(string filename)
		{
			return ZipFile.IsZipFile(filename);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0002E0C0 File Offset: 0x0002C2C0
		public bool IsZipFileWithExtract(string filename)
		{
			return ZipFile.IsZipFile(filename, true);
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0002E0CC File Offset: 0x0002C2CC
		public bool CheckZip(string filename)
		{
			return ZipFile.CheckZip(filename);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0002E0D4 File Offset: 0x0002C2D4
		public bool CheckZipPassword(string filename, string password)
		{
			return ZipFile.CheckZipPassword(filename, password);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0002E0E0 File Offset: 0x0002C2E0
		public void FixZipDirectory(string filename)
		{
			ZipFile.FixZipDirectory(filename);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0002E0E8 File Offset: 0x0002C2E8
		public string GetZipLibraryVersion()
		{
			return ZipFile.LibraryVersion.ToString();
		}
	}
}
