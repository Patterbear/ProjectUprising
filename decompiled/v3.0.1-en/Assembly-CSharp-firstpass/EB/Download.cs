using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace EB
{
	// Token: 0x02000354 RID: 852
	public class Download : MonoBehaviour
	{
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x00055F18 File Offset: 0x00054118
		public static Download Instance
		{
			get
			{
				if (Download._instance == null)
				{
					Download._instance = new GameObject("__DownloadHandler", new Type[]
					{
						typeof(CoreDownload)
					}).GetComponent<Download>();
					UnityEngine.Object.DontDestroyOnLoad(Download._instance.gameObject);
				}
				return Download._instance;
			}
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x00055F70 File Offset: 0x00054170
		private void Awake()
		{
			Debug.Log("[CoreDownload] Tmp Folder: " + Application.temporaryCachePath, new object[0]);
			Debug.Log("[CoreDownload] Data Folder: " + Application.dataPath, new object[0]);
			Debug.Log("[CoreDownload] Persistent Data Folder: " + Application.persistentDataPath, new object[0]);
			this._downloadManager = new AndroidJavaObject("com.explodingbarrel.android.Download", new object[]
			{
				"__DownloadHandler"
			});
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x00055FEC File Offset: 0x000541EC
		private void OnDownloadResult(string data)
		{
			Debug.Log("[CoreDownload] OnDownloadResult: {0}", new object[]
			{
				data
			});
			try
			{
				object obj = JSON.Parse(data);
				string name = Dot.String("url", obj, string.Empty);
				string arg = Dot.String("file", obj, string.Empty);
				string arg2 = Dot.String("err", obj, string.Empty);
				this._events.Emit<string, string>(name, arg2, arg);
			}
			catch (Exception arg3)
			{
				Debug.LogError("[CoreDownload] Bad callback from download session. Error:" + arg3, new object[0]);
			}
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x00056094 File Offset: 0x00054294
		public Coroutine LoadUncompressedAssetBundle(string url, Action<string, AssetBundle> cb)
		{
			return base.StartCoroutine(this._LoadUncompressedAssetBundle(url, cb));
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x000560A4 File Offset: 0x000542A4
		public bool IsInCache(string url, long expectedSize = 0L)
		{
			string cacheFilePath = Cache.GetCacheFilePath(url);
			return File.Exists(cacheFilePath) && (expectedSize == 0L || new FileInfo(cacheFilePath).Length == expectedSize);
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x000560E0 File Offset: 0x000542E0
		public Coroutine SaveToFile(string url, Action<string, string> cb)
		{
			return base.StartCoroutine(this._SaveToFile(url, 0L, cb));
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x000560F4 File Offset: 0x000542F4
		public Coroutine SaveToFile(string url, long expectedSize, Action<string, string> cb)
		{
			return base.StartCoroutine(this._SaveToFile(url, expectedSize, cb));
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x00056108 File Offset: 0x00054308
		private void DownloadToFile(string url, long expectedSize, string cachePath)
		{
			this._downloadManager.Call("ToFile", new object[]
			{
				url,
				expectedSize,
				cachePath
			});
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x00056134 File Offset: 0x00054334
		public float GetDownloadProgress(string url)
		{
			return this._downloadManager.Call<float>("GetProgress", new object[]
			{
				url
			});
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x00056150 File Offset: 0x00054350
		private IEnumerator _LoadUncompressedAssetBundle(string url, Action<string, AssetBundle> cb)
		{
			if (url.StartsWith("file://"))
			{
				AssetBundle assetbundle = AssetBundle.LoadFromFile(url.Replace("file://", string.Empty));
				cb(null, assetbundle);
				yield break;
			}
			if (url.StartsWith("jar:") || url.StartsWith("zip:"))
			{
				AssetBundle assetbundle2 = null;
				string error = null;
				if (Download.LoadAssetBundleOffset(url, out error, out assetbundle2))
				{
					cb(error, assetbundle2);
					yield break;
				}
				Debug.LogWarning("[CoreDownload] Compressed bundle, expecting uncompressed asset bundle " + url, new object[0]);
				string newUrl = string.Empty;
				yield return Zip.Extract(url, delegate(string err, string url2)
				{
					if (!string.IsNullOrEmpty(err))
					{
						cb(err, null);
						return;
					}
					newUrl = url2;
				});
				if (!string.IsNullOrEmpty(newUrl))
				{
					yield return this.LoadUncompressedAssetBundle(newUrl, cb);
				}
			}
			else
			{
				if (!url.StartsWith("http://") && !url.StartsWith("https://"))
				{
					cb("unknown url", null);
					yield break;
				}
				string newUrl2 = string.Empty;
				yield return this.SaveToFile(url, delegate(string err, string url2)
				{
					if (!string.IsNullOrEmpty(err))
					{
						cb(err, null);
						return;
					}
					newUrl2 = url2;
				});
				if (!string.IsNullOrEmpty(newUrl2))
				{
					yield return this.LoadUncompressedAssetBundle(newUrl2, cb);
				}
			}
			yield break;
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x00056188 File Offset: 0x00054388
		public static bool LoadAssetBundleOffset(string url, out string error, out AssetBundle assetbundle)
		{
			error = null;
			assetbundle = null;
			string text = null;
			long uncompressedFileOffset = Zip.GetUncompressedFileOffset(url, ref text);
			if (uncompressedFileOffset >= 0L)
			{
				Debug.Log("[CoreDownload] AssetBundle.LoadFromFile {0}, {1}:{2}", new object[]
				{
					url,
					text,
					uncompressedFileOffset
				});
				try
				{
					int num = url.LastIndexOf("jar:file://") + "jar:file://".Length;
					int length = url.IndexOf("!/") - num;
					string path = url.Substring(num, length);
					assetbundle = AssetBundle.LoadFromFile(path, 0U, (ulong)uncompressedFileOffset);
				}
				catch
				{
				}
				if (assetbundle != null)
				{
					Debug.Log("[CoreDownload] AssetBundle.LoadFromFile success {0}", new object[]
					{
						url
					});
				}
				else
				{
					Debug.LogError("[CoreDownload] AssetBundle.LoadFromFile failed {0}", new object[]
					{
						url
					});
				}
				return true;
			}
			return false;
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x00056270 File Offset: 0x00054470
		public static string GetCacheUrl(string url)
		{
			return "file://" + Cache.GetCacheFilePath(url);
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x00056284 File Offset: 0x00054484
		private IEnumerator _SaveToFile(string url, long expectedSize, Action<string, string> cb)
		{
			if (url.StartsWith("jar:"))
			{
				yield return Zip.Extract(url, cb);
				yield break;
			}
			if (this.IsInCache(url, expectedSize))
			{
				cb(null, Download.GetCacheUrl(url));
				yield break;
			}
			string cachePath = Cache.GetCacheFilePath(url);
			Debug.Log("[CoreDownload] Download:SaveToFile: {0}->{1}", new object[]
			{
				url,
				cachePath
			});
			bool done = false;
			this._events.Once<string, string>(url, delegate(string err, string fileName)
			{
				done = true;
				cb(err, fileName);
			});
			this.DownloadToFile(url, expectedSize, cachePath);
			while (!done)
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x04000D9C RID: 3484
		private const string kName = "__DownloadHandler";

		// Token: 0x04000D9D RID: 3485
		private const string kDll = "__Internal";

		// Token: 0x04000D9E RID: 3486
		private const string kFileScheme = "file://";

		// Token: 0x04000D9F RID: 3487
		private const string kJarFileScheme = "jar:file://";

		// Token: 0x04000DA0 RID: 3488
		private const string kJarFileSeparator = "!/";

		// Token: 0x04000DA1 RID: 3489
		private static Download _instance;

		// Token: 0x04000DA2 RID: 3490
		private EventEmitter _events = new EventEmitter();

		// Token: 0x04000DA3 RID: 3491
		private AndroidJavaObject _downloadManager;
	}
}
