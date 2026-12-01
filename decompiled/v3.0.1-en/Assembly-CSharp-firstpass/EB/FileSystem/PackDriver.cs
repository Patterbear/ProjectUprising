using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EB.FileSystem
{
	// Token: 0x020003A8 RID: 936
	internal class PackDriver : Driver
	{
		// Token: 0x06001753 RID: 5971 RVA: 0x000628E0 File Offset: 0x00060AE0
		public static bool GetPackfile(string url, string fileName, out string packfileUrl)
		{
			ZipDriver driver = Manager.Instance.GetDriver<ZipDriver>();
			driver.AddSearchPath(url.Replace("file://", string.Empty), string.Empty, SearchOrder.First);
			return driver.Exists(fileName + "/packs.txt", out packfileUrl, FindOptions.None);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x00062928 File Offset: 0x00060B28
		public Coroutine Mount(string name, string basePath, SearchOrder order, bool update = false)
		{
			return Coroutines.Run(this._Mount(name, basePath, order, update));
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x0006293C File Offset: 0x00060B3C
		private IEnumerator _Mount(string name, string basePath, SearchOrder order, bool update = false)
		{
			Debug.Log("[PackDriver] Mount {0}->{1}", new object[]
			{
				name,
				basePath
			});
			PackDriver.PackInfo info = new PackDriver.PackInfo();
			info.basePath = basePath;
			info.name = name;
			string tocPath = Path.Combine(info.basePath, "toc.txt");
			string url = string.Empty;
			info.driver = Manager.Instance.Find(tocPath, out url, FindOptions.Required);
			if (string.IsNullOrEmpty(url))
			{
				Debug.LogError("Failed to load " + tocPath, new object[0]);
				yield break;
			}
			FakeWWW www = new FakeWWW(url);
			yield return www;
			if (!string.IsNullOrEmpty(www.error))
			{
				Debug.LogError("Failed to load " + url + " " + www.error, new object[0]);
				yield break;
			}
			Hashtable data = JSON.Parse(www.text) as Hashtable;
			www.Dispose();
			info.files = Dot.Array("files", data, info.files);
			Hashtable bundles = Dot.Object("bundles", data, Dot.EmptyObject);
			float lastYield = Time.realtimeSinceStartup;
			foreach (object obj4 in bundles)
			{
				DictionaryEntry entry = (DictionaryEntry)obj4;
				string assetBundleName = entry.Key.ToString();
				Hashtable assetBundleData = entry.Value as Hashtable;
				string assetBundleFile = Dot.String("file", assetBundleData, string.Format("{0}.assetbundle", assetBundleName));
				string assetBundleFilename = Path.Combine(info.basePath, assetBundleFile);
				bool assetBundleNoBundle = Dot.Bool("nobundle", assetBundleData, false);
				string assetBundleUrl = string.Empty;
				if (!assetBundleNoBundle && !info.driver.Exists(assetBundleFilename, out assetBundleUrl, FindOptions.None))
				{
					Debug.LogError("PackDriver: Missing asset bundle file: " + assetBundleFilename, new object[0]);
				}
				else
				{
					AssetBundleManager.Instance.Register(assetBundleName, assetBundleUrl, assetBundleData, info.driver);
					if (Time.realtimeSinceStartup > lastYield + 0.2f)
					{
						lastYield = Time.realtimeSinceStartup;
						yield return null;
					}
				}
			}
			foreach (object obj2 in bundles)
			{
				string assetBundleName2 = ((DictionaryEntry)obj2).Key.ToString();
				Coroutine c = AssetBundleManager.Instance.Automount(assetBundleName2, update);
				if (c != null)
				{
					yield return c;
				}
			}
			Hashtable scenes = Dot.Object("scenes", data, Dot.EmptyObject);
			foreach (object obj3 in scenes)
			{
				DictionaryEntry entry2 = (DictionaryEntry)obj3;
				string sceneUrl = string.Empty;
				string sceneName = entry2.Key.ToString();
				string sceneFile = Path.Combine(info.basePath, entry2.Value.ToString());
				if (info.driver.Exists(sceneFile, out sceneUrl, FindOptions.None))
				{
					AssetBundleManager.Instance.RegisterScene(sceneName, sceneUrl);
					Assets.AddScene(sceneName);
				}
			}
			this._packs.RemoveAll((PackDriver.PackInfo obj) => obj.name == name);
			if (order == SearchOrder.First)
			{
				this._packs.Insert(0, info);
			}
			else
			{
				this._packs.Add(info);
			}
			yield break;
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x00062994 File Offset: 0x00060B94
		public List<string> LoadedPacks()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < this._packs.Count; i++)
			{
				list.Add(this._packs[i].name);
			}
			return list;
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x000629DC File Offset: 0x00060BDC
		public bool Exists(string filename, out string url, FindOptions options)
		{
			url = string.Empty;
			filename = Manager.StripScheme(filename);
			Manager.Log("PackDriver: FileExists: {0}", new object[]
			{
				filename
			});
			bool ignoreCase = (options & FindOptions.IgnoreCase) != FindOptions.None;
			bool flag = (options & FindOptions.IgnoreExt) != FindOptions.None;
			foreach (PackDriver.PackInfo packInfo in this._packs)
			{
				foreach (object obj in packInfo.files)
				{
					string text = (string)obj;
					bool flag2 = false;
					int num = text.Length;
					if (flag)
					{
						int num2 = text.LastIndexOf('.');
						if (num2 >= 0)
						{
							num = num2;
						}
					}
					if (num == filename.Length)
					{
						flag2 = (string.Compare(filename, 0, text, 0, num, ignoreCase) == 0);
					}
					if (flag2)
					{
						filename = Path.Combine(packInfo.basePath, text);
						if (packInfo.driver.Exists(filename, out url, FindOptions.None))
						{
							Manager.Log("Found: {0}, {1}, {2}", new object[]
							{
								filename,
								text,
								url
							});
							return true;
						}
						Manager.Log("PackDriver: File should exist on the filesystem but doesnt! {0}", new object[]
						{
							filename
						});
						return false;
					}
				}
			}
			return false;
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x00062B88 File Offset: 0x00060D88
		public string Name
		{
			get
			{
				return "pack";
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x00062B90 File Offset: 0x00060D90
		public bool Remote
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000EE6 RID: 3814
		private List<PackDriver.PackInfo> _packs = new List<PackDriver.PackInfo>();

		// Token: 0x020003A9 RID: 937
		private class PackInfo
		{
			// Token: 0x04000EE7 RID: 3815
			public string name;

			// Token: 0x04000EE8 RID: 3816
			public string basePath;

			// Token: 0x04000EE9 RID: 3817
			public Driver driver;

			// Token: 0x04000EEA RID: 3818
			public ArrayList files = new ArrayList();
		}
	}
}
