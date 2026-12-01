using System;
using System.Collections.Generic;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

namespace EB.FileSystem
{
	// Token: 0x020003AA RID: 938
	public class ZipDriver : Driver
	{
		// Token: 0x0600175B RID: 5979 RVA: 0x00062BA8 File Offset: 0x00060DA8
		public ZipDriver()
		{
			if (Application.dataPath.EndsWith(".apk"))
			{
				this.AddSearchPath(Application.dataPath, "assets/", SearchOrder.First);
			}
			else if (Application.dataPath.EndsWith(".obb"))
			{
				this.AddSearchPath(Application.dataPath, string.Empty, SearchOrder.First);
			}
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x00062C18 File Offset: 0x00060E18
		public bool Exists(string filename, out string url, FindOptions options)
		{
			url = string.Empty;
			foreach (ZipDriver.ZipInfo zipInfo in this._files)
			{
				ZipEntry entry = zipInfo.file.GetEntry(zipInfo.prefix + filename);
				if (entry != null)
				{
					url = string.Format("jar:file://{0}!/{1}{2}", zipInfo.path, zipInfo.prefix, filename);
					string text = null;
					long uncompressedFileOffset = Zip.GetUncompressedFileOffset(url, ref text);
					if (uncompressedFileOffset != -1L && Path.GetExtension(filename) == ".assetbundle")
					{
						return true;
					}
					string text2;
					if (Zip.ExtractSync(url, out text2))
					{
						url = text2;
						return true;
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x00062D14 File Offset: 0x00060F14
		public string Name
		{
			get
			{
				return "zip";
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x00062D1C File Offset: 0x00060F1C
		public bool Remote
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x00062D20 File Offset: 0x00060F20
		private void PrintEntries(ZipFile file)
		{
			foreach (object obj in file)
			{
				ZipEntry zipEntry = (ZipEntry)obj;
				Debug.Log("entry: " + zipEntry.Name, new object[0]);
			}
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x00062DA0 File Offset: 0x00060FA0
		public void AddSearchPath(string path, string prefix, SearchOrder order)
		{
			Manager.Log("Adding Zip File: {0}!{1}", new object[]
			{
				path,
				prefix
			});
			try
			{
				ZipDriver.ZipInfo zipInfo = new ZipDriver.ZipInfo();
				zipInfo.path = path;
				zipInfo.prefix = prefix;
				zipInfo.file = new ZipFile(path);
				if (order == SearchOrder.First)
				{
					this._files.Insert(0, zipInfo);
				}
				else
				{
					this._files.Add(zipInfo);
				}
			}
			catch (Exception ex)
			{
				Manager.Log("Failed to Add Zip File {0}! Error: {1}", new object[]
				{
					path,
					ex.ToString()
				});
			}
		}

		// Token: 0x04000EEB RID: 3819
		private const string kAssetBundleExt = ".assetbundle";

		// Token: 0x04000EEC RID: 3820
		private List<ZipDriver.ZipInfo> _files = new List<ZipDriver.ZipInfo>();

		// Token: 0x020003AB RID: 939
		private class ZipInfo
		{
			// Token: 0x04000EED RID: 3821
			public ZipFile file;

			// Token: 0x04000EEE RID: 3822
			public string path = string.Empty;

			// Token: 0x04000EEF RID: 3823
			public string prefix = string.Empty;
		}
	}
}
