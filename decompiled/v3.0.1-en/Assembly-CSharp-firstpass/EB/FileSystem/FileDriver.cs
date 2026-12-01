using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EB.FileSystem
{
	// Token: 0x020003A6 RID: 934
	internal class FileDriver : Driver
	{
		// Token: 0x06001748 RID: 5960 RVA: 0x0006270C File Offset: 0x0006090C
		public FileDriver()
		{
			Manager.Log("Datapath: " + Application.dataPath, new object[0]);
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x0006273C File Offset: 0x0006093C
		public string Name
		{
			get
			{
				return "file";
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x00062744 File Offset: 0x00060944
		public bool Remote
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x00062748 File Offset: 0x00060948
		private string _MakeUrl(string fullpath)
		{
			return "file://" + fullpath;
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x00062758 File Offset: 0x00060958
		public bool Exists(string filename, out string url, FindOptions options)
		{
			url = string.Empty;
			filename = Manager.StripScheme(filename);
			Manager.Log("FileDriver: Exists: " + filename, new object[0]);
			if (File.Exists(filename))
			{
				url = this._MakeUrl(filename);
				return true;
			}
			foreach (string path in this._paths)
			{
				string text = Path.Combine(path, filename);
				text = text.Replace("\\", "/");
				if (File.Exists(text))
				{
					url = this._MakeUrl(text);
					Manager.Log("FileDriver: Exists: Found: " + url, new object[0]);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x00062840 File Offset: 0x00060A40
		public void AddSearchPath(string path, SearchOrder order)
		{
			Manager.Log("Adding File Search Path: " + path, new object[0]);
			if (order == SearchOrder.First)
			{
				this._paths.Insert(0, path);
			}
			else
			{
				this._paths.Add(path);
			}
		}

		// Token: 0x04000EE5 RID: 3813
		private List<string> _paths = new List<string>();
	}
}
