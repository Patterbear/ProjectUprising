using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EB
{
	// Token: 0x0200033F RID: 831
	public static class Cache
	{
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0005360C File Offset: 0x0005180C
		private static string CacheFolder
		{
			get
			{
				return Path.Combine(DriveInfo.publicPersistentDataPath, "asset_cache");
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0005362C File Offset: 0x0005182C
		public static bool CanUseCache
		{
			get
			{
				string cacheFolder = Cache.CacheFolder;
				try
				{
					if (!Directory.Exists(cacheFolder))
					{
						Directory.CreateDirectory(cacheFolder);
					}
				}
				catch
				{
					return false;
				}
				decimal availableSpaceInBytes = DriveInfo.GetAvailableSpaceInBytes(cacheFolder);
				return !(availableSpaceInBytes < 10485760m);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x000536A0 File Offset: 0x000518A0
		public static long AvailableSpace
		{
			get
			{
				return (long)DriveInfo.GetAvailableSpaceInBytes(Cache.CacheFolder);
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x000536B4 File Offset: 0x000518B4
		private static IEnumerator SaveToCache(string url, WWW www)
		{
			while (!www.isDone)
			{
				yield return 1;
			}
			byte[] bytes = null;
			try
			{
				if (string.IsNullOrEmpty(www.error))
				{
					bytes = www.bytes;
				}
			}
			catch
			{
			}
			if (bytes != null)
			{
				Cache.SaveToCache(url, bytes);
			}
			Cache._ActivelyLoading.Remove(www);
			bool dispose = Cache._DisposeOnRelease.Remove(www);
			if (dispose)
			{
				www.Dispose();
			}
			yield break;
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000536E4 File Offset: 0x000518E4
		private static void SaveToCache(string url, byte[] bytes)
		{
			try
			{
				string cacheFilePath = Cache.GetCacheFilePath(url);
				File.WriteAllBytes(cacheFilePath, bytes);
				Debug.Log("[CoreCache::SaveToCache] Cached asset: {0}->{1}", new object[]
				{
					url,
					cacheFilePath
				});
			}
			catch (Exception ex)
			{
				Debug.LogError("[CoreCache::SaveToCache] Failed to write to cache folder! url:{0}, ex:{1}", new object[]
				{
					url,
					ex
				});
			}
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x00053758 File Offset: 0x00051958
		public static string GetCacheFilePath(string url)
		{
			Uri uri = new Uri(url);
			string extension = Path.GetExtension(uri.Path);
			byte[] bytes = Digest.Sha1().Update(Encoding.GetBytes(url)).Final();
			string str = Encoding.ToHexString(bytes, 0);
			return Path.Combine(Cache.CacheFolder, str + extension);
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x000537A8 File Offset: 0x000519A8
		public static string GetTempFilePath(string url)
		{
			return Cache.GetCacheFilePath(url) + Cache.kTempFileExtension;
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x000537BC File Offset: 0x000519BC
		public static WWW LoadFromCacheOrDownload(string url, out bool disposable)
		{
			disposable = true;
			if (string.IsNullOrEmpty(url))
			{
				return null;
			}
			if (url.StartsWith("jar:") || !Cache.CanUseCache)
			{
				Debug.Log("[CoreCache::LoadFromCacheOrDownload] Trying to load jar {0} with {1}", new object[]
				{
					url,
					Cache.CanUseCache
				});
				return new WWW(url);
			}
			Uri uri = new Uri();
			if (!uri.Parse(url))
			{
				Debug.LogError("[CoreCache::LoadFromCacheOrDownload] LoadFromCacheOrDownload Parse Failed {0}", new object[]
				{
					url
				});
				return null;
			}
			if (uri.Scheme == "file")
			{
				Debug.Log("[CoreCache::LoadFromCacheOrDownload] Loading {0} from file, DiskCache: {1}", new object[]
				{
					url,
					Cache.DiskCache
				});
				if (Cache.DiskCache && url.EndsWith(".assetbundle"))
				{
					return WWW.LoadFromCacheOrDownload(url, 1);
				}
				return new WWW(url);
			}
			else
			{
				string cacheFilePath = Cache.GetCacheFilePath(url);
				if (!File.Exists(cacheFilePath))
				{
					WWW www = new WWW(url);
					disposable = false;
					Debug.Log("[CoreCache::LoadFromCacheOrDownload] Saving to Cache {0}", new object[]
					{
						url
					});
					Cache._ActivelyLoading.Add(www);
					Coroutines.Run(Cache.SaveToCache(url, www));
					return www;
				}
				Debug.Log("[CoreCache::LoadFromCacheOrDownload] Loading {0} from Cache {1}, DiskCache: {2}", new object[]
				{
					url,
					cacheFilePath,
					Cache.DiskCache
				});
				string text = "file://" + cacheFilePath;
				if (Cache.DiskCache && text.EndsWith(".assetbundle"))
				{
					return WWW.LoadFromCacheOrDownload(text, 1);
				}
				return new WWW(text);
			}
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00053948 File Offset: 0x00051B48
		public static void DisposeOnComplete(WWW www)
		{
			if (www != null)
			{
				if (!Cache._ActivelyLoading.Contains(www))
				{
					Debug.Log("[CoreCache::DisposeOnComplete] Cache Not Using Dispose", new object[0]);
					www.Dispose();
				}
				else
				{
					Debug.Log("[CoreCache::DisposeOnComplete] Cache Is Loading Defer Dispose", new object[0]);
					Cache._DisposeOnRelease.Add(www);
				}
			}
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x000539A4 File Offset: 0x00051BA4
		public static void Precache(string url)
		{
			if (!Cache.CanUseCache)
			{
				return;
			}
			bool flag = false;
			Debug.Log("[CoreCache::Precache] Precaching {0}", new object[]
			{
				url
			});
			WWW www = Cache.LoadFromCacheOrDownload(url, out flag);
			if (flag)
			{
				www.Dispose();
			}
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x000539E8 File Offset: 0x00051BE8
		private static IEnumerator DoPreCache(string url, Action<string> cb)
		{
			if (!Cache.CanUseCache)
			{
				Debug.Log("[CoreCache::DoPrecache] Can not Precaching {0}, {1}", new object[]
				{
					url,
					Cache.CanUseCache
				});
				cb(url);
				yield break;
			}
			bool disposable = false;
			WWW www = Cache.LoadFromCacheOrDownload(url, out disposable);
			yield return www;
			yield return 1;
			string fileName = Cache.GetCacheFilePath(url);
			if (File.Exists(fileName))
			{
				string cachedPath = "file://" + fileName;
				Debug.Log("[CoreCache::DoPrecache] Using PreCached {0}, {1}", new object[]
				{
					url,
					cachedPath
				});
				cb(cachedPath);
			}
			else
			{
				Debug.Log("[CoreCache::DoPrecache] Downloading {0}, {1}", new object[]
				{
					url,
					fileName
				});
				cb(url);
			}
			yield break;
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00053A18 File Offset: 0x00051C18
		public static Coroutine Precache(string url, Action<string> cb)
		{
			return Coroutines.Run(Cache.DoPreCache(url, cb));
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x00053A28 File Offset: 0x00051C28
		public static void ClearFilePatternSync(string searchPattern)
		{
			string[] cachedFiles = Cache.GetCachedFiles(searchPattern);
			foreach (string file in cachedFiles)
			{
				Cache.RemoveFileFromCache(file);
			}
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x00053A5C File Offset: 0x00051C5C
		public static Coroutine ClearTemp()
		{
			return Coroutines.Run(Cache._ClearTemp());
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00053A68 File Offset: 0x00051C68
		private static IEnumerator _ClearTemp()
		{
			foreach (string file in Cache.GetCachedFiles(Cache.kTempSearchPattern))
			{
				Cache.RemoveFileFromCache(file);
				yield return 1;
			}
			yield break;
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00053A7C File Offset: 0x00051C7C
		public static Coroutine ClearWithWhitelist(string searchPattern, List<string> validUrls)
		{
			return Coroutines.Run(Cache._ClearWithWhitelist(searchPattern, validUrls));
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x00053A8C File Offset: 0x00051C8C
		private static IEnumerator _ClearWithWhitelist(string searchPattern, List<string> validUrls)
		{
			HashSet<string> validFiles = new HashSet<string>();
			foreach (string url in validUrls)
			{
				validFiles.Add(Cache.GetCacheFilePath(url));
			}
			foreach (string file in Cache.GetCachedFiles(searchPattern))
			{
				if (!validFiles.Contains(file))
				{
					Cache.RemoveFileFromCache(file);
				}
				yield return 1;
			}
			yield break;
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00053ABC File Offset: 0x00051CBC
		private static string[] GetCachedFiles(string searchPattern)
		{
			return Directory.GetFiles(Cache.CacheFolder, searchPattern, SearchOption.TopDirectoryOnly);
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00053ACC File Offset: 0x00051CCC
		private static void RemoveFileFromCache(string file)
		{
			string text = Path.Combine(Cache.CacheFolder, file);
			File.Delete(text);
			Debug.Log("[CoreCache::RemoveFileFromCache] Removing {0}", new object[]
			{
				text
			});
		}

		// Token: 0x04000D76 RID: 3446
		private const long kMinDiskFree = 10485760L;

		// Token: 0x04000D77 RID: 3447
		public static bool DiskCache = false;

		// Token: 0x04000D78 RID: 3448
		private static List<WWW> _ActivelyLoading = new List<WWW>();

		// Token: 0x04000D79 RID: 3449
		private static List<WWW> _DisposeOnRelease = new List<WWW>();

		// Token: 0x04000D7A RID: 3450
		private static readonly string kTempFileExtension = ".tmp";

		// Token: 0x04000D7B RID: 3451
		private static readonly string kTempSearchPattern = "*" + Cache.kTempFileExtension;
	}
}
