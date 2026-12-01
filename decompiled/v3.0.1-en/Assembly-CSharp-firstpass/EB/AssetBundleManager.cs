using System;
using System.Collections;
using System.Collections.Generic;
using EB.FileSystem;
using UnityEngine;

namespace EB
{
	// Token: 0x02000332 RID: 818
	public class AssetBundleManager
	{
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x0004EF7C File Offset: 0x0004D17C
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x0004EF84 File Offset: 0x0004D184
		public static AssetBundleManager Instance { get; private set; } = new AssetBundleManager();

		// Token: 0x06001325 RID: 4901 RVA: 0x0004EF8C File Offset: 0x0004D18C
		public string GetSceneUrl(string name)
		{
			string empty = string.Empty;
			this._scenes.TryGetValue(name, out empty);
			return empty;
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0004EFB0 File Offset: 0x0004D1B0
		public void RegisterScene(string name, string url)
		{
			this._scenes[name] = url;
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0004EFC0 File Offset: 0x0004D1C0
		public void Register(string name, string url, object data, Driver driver)
		{
			AssetBundleManager.AssetBundleInfo assetBundleInfo = new AssetBundleManager.AssetBundleInfo();
			if (!Serialization.Deserialize<AssetBundleManager.AssetBundleInfo>(data, ref assetBundleInfo))
			{
				Debug.LogError("[AssetBundleDriver] Failed to deserialize bundle data: {0}", new object[]
				{
					data
				});
				return;
			}
			assetBundleInfo.id = name;
			assetBundleInfo.url = url;
			assetBundleInfo.driver = driver;
			assetBundleInfo.uncompressed = true;
			AssetBundleManager.AssetBundleInfo bundleInfo = this.GetBundleInfo(name);
			if (bundleInfo != null)
			{
				Debug.Log("[AssetBundleDriver] asset {0} already mounted.  replacing with updated bundle.", new object[]
				{
					name
				});
				for (int i = 0; i < bundleInfo.paths.Length; i++)
				{
					string text = bundleInfo.paths[i];
					AssetBundleManager.AssetBundleInfo assetBundleInfo2;
					if (this._hashToAssetBundleInfo.TryGetValue(text, out assetBundleInfo2) && bundleInfo.bundle == assetBundleInfo2.bundle)
					{
						Debug.Log("[AssetBundleManager] Removing {0} while replacing {1}", new object[]
						{
							text,
							name
						});
						this._hashToAssetBundleInfo.Remove(text);
					}
				}
				if (this._bundles.ContainsKey(bundleInfo.id))
				{
					this._bundles.Remove(bundleInfo.id);
				}
				if (bundleInfo.bundle != null)
				{
					bundleInfo.bundle.Unload(false);
				}
			}
			if (assetBundleInfo.url.StartsWith("http"))
			{
				AssetBundleManager.AssetBundleInfo assetBundleInfo3 = assetBundleInfo;
				string url2 = assetBundleInfo3.url;
				assetBundleInfo3.url = string.Concat(new object[]
				{
					url2,
					"?hash=",
					assetBundleInfo.hash,
					"&size=",
					assetBundleInfo.size
				});
			}
			Manager.Log("[AssetBundleDriver] Bundle {0}: paths:{1}, mount: {2}", new object[]
			{
				assetBundleInfo.id,
				assetBundleInfo.paths,
				assetBundleInfo.mount.ToString()
			});
			this._bundles[assetBundleInfo.id] = assetBundleInfo;
			for (int j = 0; j < assetBundleInfo.paths.Length; j++)
			{
				string key = assetBundleInfo.paths[j];
				this._hashToAssetBundleInfo[key] = assetBundleInfo;
			}
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0004F1C8 File Offset: 0x0004D3C8
		public Coroutine Automount(string name, bool update = false)
		{
			AssetBundleManager.AssetBundleInfo info;
			if (this._bundles.TryGetValue(name, out info) && info.mount != AssetBundleManager.MountMode.None)
			{
				return Coroutines.Run(this._Automount(info, update));
			}
			if (this._bundles.TryGetValue(name, out info) && info.mount == AssetBundleManager.MountMode.None && update && this.ShoulExtractForUpdate(info.url))
			{
				return Coroutines.Run(Zip._Extract(info.url, delegate(string err, string url2)
				{
					if (!string.IsNullOrEmpty(err))
					{
						Debug.LogError("[CoreAssetBundleManager] Error extracting " + info.url + " during update in automount: " + err, new object[0]);
						this.FatalLoadError(info, err);
						return;
					}
					info.url = url2;
				}));
			}
			return null;
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x0004F284 File Offset: 0x0004D484
		private bool ShoulExtractForUpdate(string url)
		{
			string text = null;
			return Zip.GetUncompressedFileOffset(url, ref text) == -1L && text != null;
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x0004F2AC File Offset: 0x0004D4AC
		private IEnumerator _Automount(AssetBundleManager.AssetBundleInfo info, bool update = false)
		{
			yield return this._LoadBundle(info, update);
			yield break;
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x0004F2E4 File Offset: 0x0004D4E4
		public static string PathName(string path)
		{
			return (path != null) ? path.Replace('\\', '/').ToLower() : string.Empty;
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x0004F308 File Offset: 0x0004D508
		public static string AssetName(string path)
		{
			return Hash.StringHash(AssetBundleManager.PathName(path)).ToString();
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x0004F328 File Offset: 0x0004D528
		public bool IsBundleLoaded(string id)
		{
			AssetBundleManager.AssetBundleInfo bundleInfo = this.GetBundleInfo(id);
			return bundleInfo != null && bundleInfo.isLoaded;
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0004F34C File Offset: 0x0004D54C
		public Coroutine LoadBundle(string id)
		{
			AssetBundleManager.AssetBundleInfo bundleInfo = this.GetBundleInfo(id);
			if (bundleInfo == null)
			{
				return null;
			}
			return this._LoadBundle(bundleInfo, false);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x0004F374 File Offset: 0x0004D574
		private Coroutine _LoadBundle(AssetBundleManager.AssetBundleInfo info, bool update = false)
		{
			List<AssetBundleManager.AssetBundleInfo> list = new List<AssetBundleManager.AssetBundleInfo>();
			this.GatherBundleLoadList(info, list);
			if (list.Count > 0)
			{
				return Coroutines.Run(this._LoadBundles(list, update));
			}
			return null;
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x0004F3AC File Offset: 0x0004D5AC
		public T Load<T>(string path) where T : UnityEngine.Object
		{
			return this.Load(path, typeof(T), false, false) as T;
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0004F3CC File Offset: 0x0004D5CC
		public UnityEngine.Object Load(string path, Type type, bool useHashedPath = false, bool suppressError = false)
		{
			if (path.StartsWith("Assets/"))
			{
				path = path.Replace("Assets/", string.Empty);
			}
			AssetBundleManager.AssetBundleInfo assetBundleInfo = this.FindBundleInfo(path, useHashedPath);
			UnityEngine.Object @object = null;
			if (assetBundleInfo != null)
			{
				@object = this._LoadInternal(assetBundleInfo, type, path, useHashedPath);
				if (@object == null)
				{
					string text = "[AssetBundleDriver]  NOT FOUND " + path;
					if (assetBundleInfo != null)
					{
						string text2 = text;
						text = string.Concat(new object[]
						{
							text2,
							" in ",
							assetBundleInfo.id,
							", info.nobundle: ",
							assetBundleInfo.nobundle,
							"info.bundle:",
							assetBundleInfo.bundle != null,
							" info.isLoaded: ",
							assetBundleInfo.isLoaded,
							" info.hash: ",
							assetBundleInfo.hash,
							" info.mount: ",
							assetBundleInfo.mount,
							" info.parent: ",
							assetBundleInfo.parent,
							" info.unload: ",
							assetBundleInfo.unload,
							" info.url: ",
							assetBundleInfo.url
						});
					}
					Debug.LogWarning(text, new object[0]);
				}
			}
			else if (!suppressError)
			{
				this.LogBundleInfoError(path, useHashedPath);
			}
			return @object;
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0004F530 File Offset: 0x0004D730
		private T _LoadInternal<T>(AssetBundleManager.AssetBundleInfo info, string path) where T : UnityEngine.Object
		{
			if (info != null)
			{
				return this._LoadInternal(info, typeof(T), path, false) as T;
			}
			Debug.LogError("LOAD INTERNAL CALLED BUT INFO IS NULL FOR PATH: " + path, new object[0]);
			return (T)((object)null);
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0004F580 File Offset: 0x0004D780
		private UnityEngine.Object _LoadInternal(AssetBundleManager.AssetBundleInfo info, Type type, string path, bool useHashedPath = false)
		{
			bool flag = this.ShouldUnloadAfterLoad();
			if (flag)
			{
				UnityEngine.Object cachedObject = this.GetCachedObject(path, info);
				if (cachedObject != null)
				{
					return cachedObject;
				}
			}
			if (info == null)
			{
				return null;
			}
			if (!info.isLoaded && !this._LoadBundleSync(info.id))
			{
				Debug.LogWarning("[AssetBundleDriver] Sync load failed for path:{0} because bundle {1} is not loaded!", new object[]
				{
					path,
					info.id
				});
				return null;
			}
			string text = (!useHashedPath) ? AssetBundleManager.AssetName(path) : path;
			if (info.bundle == null)
			{
				Debug.LogError("[AssetBundleDriver]  Bundle is null for " + path + " | " + text, new object[0]);
				return null;
			}
			UnityEngine.Object @object = info.bundle.LoadAsset(text);
			if (@object == null)
			{
				Debug.LogError("[AssetBundleDriver]  NO Asset found bundle for " + path + " | " + text, new object[0]);
			}
			if (flag)
			{
				this.CacheObject(path, @object);
				this.UnloadBundle(info);
			}
			return @object;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0004F684 File Offset: 0x0004D884
		private bool _LoadBundleSync(string id)
		{
			AssetBundleManager.AssetBundleInfo bundleInfo = this.GetBundleInfo(id);
			if (bundleInfo != null)
			{
				List<AssetBundleManager.AssetBundleInfo> list = new List<AssetBundleManager.AssetBundleInfo>();
				this.GatherBundleLoadList(bundleInfo, list);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					AssetBundleManager.AssetBundleInfo assetBundleInfo = list[i];
					if (assetBundleInfo.url.StartsWith("file://"))
					{
						string path = assetBundleInfo.url.Replace("file://", string.Empty);
						AssetBundle assetBundle = AssetBundle.LoadFromFile(path);
						if (assetBundle == null)
						{
							Debug.LogError("[AssetBundleDriver]::LoadBundleSync failed to load bundle at: {0}", new object[]
							{
								assetBundleInfo.url
							});
							return false;
						}
						assetBundleInfo.bundle = assetBundle;
					}
					else if (assetBundleInfo.url.StartsWith("jar:"))
					{
						AssetBundle assetBundle2 = this._LoadFromJarSync(assetBundleInfo);
						if (assetBundle2 == null)
						{
							Debug.LogError("[AssetBundleDriver]::LoadBundleSync failed to load bundle from jar: {0}", new object[]
							{
								assetBundleInfo.url
							});
							return false;
						}
						assetBundleInfo.bundle = assetBundle2;
						assetBundleInfo.bundle.name = assetBundleInfo.id;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0004F7A8 File Offset: 0x0004D9A8
		private AssetBundle _LoadFromJarSync(AssetBundleManager.AssetBundleInfo bundleInfo)
		{
			AssetBundle assetBundle = null;
			string text = null;
			Download.LoadAssetBundleOffset(bundleInfo.url, out text, out assetBundle);
			if (assetBundle == null)
			{
				string text2 = bundleInfo.url.Substring("jar:".Length);
				if (!text2.StartsWith("file://"))
				{
					return null;
				}
				text2 = text2.Substring("file://".Length);
				string[] array = text2.Split(new char[]
				{
					'!'
				});
				if (array.Length != 2)
				{
					return null;
				}
				assetBundle = AssetBundle.LoadFromFile(text2.Replace("!", string.Empty));
			}
			if (assetBundle == null)
			{
				Debug.LogError("[AssetBundleDriver]::LoadBundleSync failed to load bundle at: {0}", new object[]
				{
					bundleInfo.url
				});
			}
			return assetBundle;
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0004F868 File Offset: 0x0004DA68
		public UnityEngine.Object[] LoadAll(string path, Type type)
		{
			List<UnityEngine.Object> list = new List<UnityEngine.Object>();
			if (!path.ToLower().StartsWith("bundles/"))
			{
				return list.ToArray();
			}
			string text = path.Replace("Bundles/", string.Empty).ToLower().Replace("/", "_");
			AssetBundleManager.AssetBundleInfo bundleInfo = this.GetBundleInfo(text);
			if (bundleInfo == null)
			{
				text = path.Replace("Bundles/", string.Empty).ToLower().Replace("/", "_");
				text = text.Substring(0, text.IndexOf("_"));
				Debug.Log("ID = " + text, new object[0]);
				bundleInfo = this.GetBundleInfo(text);
			}
			if (bundleInfo != null && !bundleInfo.isLoaded && !this._LoadBundleSync(bundleInfo.id))
			{
				Debug.LogWarning("[AssetBundleDriver] Sync load failed for path:{0} because bundle {1} is not loaded!", new object[]
				{
					path,
					bundleInfo.id
				});
				return list.ToArray();
			}
			return bundleInfo.bundle.LoadAllAssets(type);
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0004F974 File Offset: 0x0004DB74
		public void CallbackAll(string path, Type type, Action<UnityEngine.Object> cb)
		{
			if (!path.ToLower().StartsWith("bundles/"))
			{
				return;
			}
			string text = path.Replace("Bundles/", string.Empty).ToLower().Replace("/", "_");
			AssetBundleManager.AssetBundleInfo bundleInfo = this.GetBundleInfo(text);
			if (bundleInfo == null)
			{
				text = path.Replace("Bundles/", string.Empty).ToLower().Replace("/", "_");
				text = text.Substring(0, text.IndexOf("_"));
				Debug.Log("ID = " + text, new object[0]);
				bundleInfo = this.GetBundleInfo(text);
			}
			if (bundleInfo != null && !bundleInfo.isLoaded && !this._LoadBundleSync(bundleInfo.id))
			{
				Debug.LogWarning("[AssetBundleDriver] Sync load failed for path:{0} because bundle {1} is not loaded!", new object[]
				{
					path,
					bundleInfo.id
				});
				return;
			}
			if (bundleInfo != null)
			{
				for (int i = 0; i < bundleInfo.paths.Length; i++)
				{
					UnityEngine.Object @object = this.Load(bundleInfo.paths[i], type, true, false);
					if (@object != null)
					{
						cb(@object);
					}
				}
			}
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0004FAA4 File Offset: 0x0004DCA4
		public Coroutine LoadAsync<T>(string path, Action<T> cb) where T : UnityEngine.Object
		{
			return Coroutines.Run(this._LoadAsync<T>(path, cb));
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0004FAB4 File Offset: 0x0004DCB4
		private IEnumerator _LoadAsync<T>(string path, Action<T> cb) where T : UnityEngine.Object
		{
			AssetBundleManager.AssetBundleInfo info = this.FindBundleInfo(path, false);
			if (info == null)
			{
				this.LogBundleInfoError(path, false);
				cb((T)((object)null));
				yield break;
			}
			bool shouldUnload = this.ShouldUnloadAfterLoad();
			if (shouldUnload)
			{
				T cachedObj = (T)((object)this.GetCachedObject(path, info));
				if (cachedObj != null)
				{
					cb(cachedObj);
					yield break;
				}
			}
			if (!info.isLoaded)
			{
				yield return this._LoadBundle(info, false);
			}
			string name = AssetBundleManager.AssetName(path);
			AssetBundleRequest asyncOp = info.bundle.LoadAssetAsync(name, typeof(T));
			yield return asyncOp;
			T asset = (T)((object)asyncOp.asset);
			if (shouldUnload)
			{
				this.CacheObject(path, asset);
				this.UnloadBundle(info);
			}
			cb(asset);
			yield break;
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0004FAEC File Offset: 0x0004DCEC
		public bool Exists(string path)
		{
			return this.FindBundleInfo(path, false) != null;
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0004FAFC File Offset: 0x0004DCFC
		private IEnumerator _LoadBundles(List<AssetBundleManager.AssetBundleInfo> loadList, bool update = false)
		{
			bool done = false;
			WaitForFixedUpdate wait = new WaitForFixedUpdate();
			do
			{
				done = true;
				foreach (AssetBundleManager.AssetBundleInfo info in loadList)
				{
					info.unload = false;
					if (!info.isLoaded)
					{
						done = false;
						if (!string.IsNullOrEmpty(info.parent) && !this.IsBundleLoaded(info.parent))
						{
							Debug.LogWarning("[AssetBundleDriver] Parent of bundle is not yet loaded. parent is: " + info.parent, new object[0]);
						}
						else if (info.uncompressed)
						{
							yield return Download.Instance.LoadUncompressedAssetBundle(info.url, delegate(string err, AssetBundle bundle)
							{
								info.bundle = bundle;
							});
							if (!info.isLoaded)
							{
								this.FatalLoadError(info, "Bundle " + info.url + " failed to load!");
								break;
							}
							info.bundle.name = info.id;
							Manager.Log("[AssetBundleDriver] Loaded Bundle {0} from url {1}", new object[]
							{
								info.id,
								info.url
							});
						}
						else
						{
							bool disposable = true;
							WWW www = new WWW(info.url);
							yield return www;
							if (string.IsNullOrEmpty(www.error))
							{
								info.bundle = www.assetBundle;
								if (!info.isLoaded)
								{
									this.FatalLoadError(info, "Bundle failed to load!");
									break;
								}
								info.bundle.name = info.id;
								if (disposable)
								{
									www.Dispose();
								}
								Manager.Log("[AssetBundleDriver] Loaded Bundle {0} from url {1}", new object[]
								{
									info.id,
									info.url
								});
							}
							else
							{
								info.retries++;
								if (!info.driver.Remote || info.retries == 5)
								{
									this.FatalLoadError(info, www.error);
									break;
								}
							}
						}
					}
				}
				yield return wait;
			}
			while (!done && !this._fatalLoadError);
			while (this._fatalLoadError)
			{
				yield return new WaitForFixedUpdate();
			}
			yield break;
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0004FB28 File Offset: 0x0004DD28
		private void LogBundleInfoError(string path, bool useHashedPath)
		{
			string text = (!useHashedPath) ? AssetBundleManager.AssetName(path) : path;
			Debug.LogError("[AssetBundleDriver] asset: {0}    hash: {1}    cannot find!  AssetName: {2} Path:{3}", new object[]
			{
				path,
				text,
				AssetBundleManager.AssetName(path),
				AssetBundleManager.PathName(path)
			});
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0004FB74 File Offset: 0x0004DD74
		private void FatalLoadError(AssetBundleManager.AssetBundleInfo info, string error)
		{
			Debug.LogError("[AssetBundleDriver] Something went VERY WRONG loading bundle: {0}, Error: {1}", new object[]
			{
				info.id,
				error
			});
			this._fatalLoadError = true;
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x0004FBA8 File Offset: 0x0004DDA8
		private AssetBundleManager.AssetBundleInfo GetBundleInfo(string id)
		{
			AssetBundleManager.AssetBundleInfo result = null;
			this._bundles.TryGetValue(id, out result);
			return result;
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x0004FBC8 File Offset: 0x0004DDC8
		private AssetBundleManager.AssetBundleInfo FindBundleInfo(string path, bool useHashedPath = false)
		{
			AssetBundleManager.AssetBundleInfo result = null;
			string text = (!useHashedPath) ? AssetBundleManager.AssetName(path) : path;
			if (!string.IsNullOrEmpty(text) && this._hashToAssetBundleInfo != null)
			{
				this._hashToAssetBundleInfo.TryGetValue(text, out result);
			}
			return result;
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0004FC10 File Offset: 0x0004DE10
		private void GatherBundleLoadList(AssetBundleManager.AssetBundleInfo info, List<AssetBundleManager.AssetBundleInfo> loadList)
		{
			if (!info.isLoaded)
			{
				if (!string.IsNullOrEmpty(info.parent))
				{
					AssetBundleManager.AssetBundleInfo bundleInfo = this.GetBundleInfo(info.parent);
					if (bundleInfo == null)
					{
						Debug.LogError("[AssetBundleDriver] Fatal Error: Cant find parent bundle info for parent {0}", new object[]
						{
							info.parent
						});
						return;
					}
					this.GatherBundleLoadList(bundleInfo, loadList);
				}
				if (!loadList.Contains(info))
				{
					loadList.Add(info);
				}
			}
			else if (info.unload)
			{
				Debug.LogError("[AssetBundleDriver] ************** WARNING: skipping unload of " + info.id + " because it was requested to load again", new object[0]);
				info.unload = false;
			}
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x0004FCB8 File Offset: 0x0004DEB8
		public void UnloadDynamicAssetBundles()
		{
			foreach (AssetBundleManager.AssetBundleInfo assetBundleInfo in this._bundles.Values)
			{
				if (assetBundleInfo.mount != AssetBundleManager.MountMode.Auto && assetBundleInfo.isLoaded)
				{
					assetBundleInfo.bundle.Unload(false);
				}
			}
			if (this.ShouldUnloadAfterLoad())
			{
				this.ClearCachedObjects();
			}
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0004FD50 File Offset: 0x0004DF50
		public string[] GetLoadedBundlePaths()
		{
			List<string> list = new List<string>();
			foreach (AssetBundleManager.AssetBundleInfo assetBundleInfo in this._bundles.Values)
			{
				if (assetBundleInfo.mount != AssetBundleManager.MountMode.Auto && assetBundleInfo.isLoaded)
				{
					list.Add(assetBundleInfo.paths[0]);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0004FDE8 File Offset: 0x0004DFE8
		private bool ShouldUnloadAfterLoad()
		{
			if (!this._unloadChecked)
			{
				this._shouldUnload = Assets.RequiresUnloadAssets();
				this._unloadChecked = true;
			}
			return this._shouldUnload;
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0004FE10 File Offset: 0x0004E010
		private UnityEngine.Object GetCachedObject(string path, AssetBundleManager.AssetBundleInfo info)
		{
			if (this._pathToObj == null)
			{
				this._pathToObj = new Dictionary<string, UnityEngine.Object>();
			}
			UnityEngine.Object @object;
			if (this._pathToObj.TryGetValue(path, out @object) && @object == null)
			{
				this._pathToObj.Remove(path);
			}
			return @object;
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x0004FE60 File Offset: 0x0004E060
		private void CacheObject(string path, UnityEngine.Object obj)
		{
			if (this._pathToObj != null && obj != null)
			{
				this._pathToObj[path] = obj;
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0004FE94 File Offset: 0x0004E094
		private void UnloadBundle(AssetBundleManager.AssetBundleInfo info)
		{
			if (info != null && !info.url.ToLower().Contains("uiatlasprefabs") && !info.url.ToLower().Contains("/player.assetbundle") && !info.url.ToLower().Contains("charactercore"))
			{
				if (info.url.ToLower().Contains("datamodel"))
				{
					this.UnloadImmediately(info);
				}
				else
				{
					info.delayedUnloadRequested = true;
					if (!info.delayedUnloadStarted)
					{
						info.delayedUnloadStarted = true;
						Coroutines.Run(this.UnloadBundleCoroutine(info));
					}
				}
			}
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0004FF44 File Offset: 0x0004E144
		private IEnumerator UnloadBundleCoroutine(AssetBundleManager.AssetBundleInfo info)
		{
			while (info != null && info.delayedUnloadRequested)
			{
				info.delayedUnloadRequested = false;
				yield return null;
				yield return null;
			}
			info.delayedUnloadStarted = false;
			this.UnloadImmediately(info);
			yield break;
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0004FF70 File Offset: 0x0004E170
		private void UnloadImmediately(AssetBundleManager.AssetBundleInfo info)
		{
			if (info != null)
			{
				if (info.bundle != null)
				{
					info.bundle.name = string.Empty;
					info.bundle.Unload(false);
					GC.Collect();
				}
				info.bundle = null;
			}
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0004FFBC File Offset: 0x0004E1BC
		private void ClearCachedObjects()
		{
			if (this._pathToObj != null)
			{
				this._pathToObj.Clear();
			}
		}

		// Token: 0x04000D16 RID: 3350
		private const int kMaxRemoteRetries = 5;

		// Token: 0x04000D17 RID: 3351
		private Dictionary<string, AssetBundleManager.AssetBundleInfo> _bundles = new Dictionary<string, AssetBundleManager.AssetBundleInfo>();

		// Token: 0x04000D18 RID: 3352
		private Dictionary<string, AssetBundleManager.AssetBundleInfo> _hashToAssetBundleInfo = new Dictionary<string, AssetBundleManager.AssetBundleInfo>();

		// Token: 0x04000D19 RID: 3353
		private Dictionary<string, string> _scenes = new Dictionary<string, string>();

		// Token: 0x04000D1A RID: 3354
		private bool _fatalLoadError;

		// Token: 0x04000D1B RID: 3355
		private bool _shouldUnload;

		// Token: 0x04000D1C RID: 3356
		private bool _unloadChecked;

		// Token: 0x04000D1D RID: 3357
		private Dictionary<string, UnityEngine.Object> _pathToObj;

		// Token: 0x02000333 RID: 819
		public enum MountMode
		{
			// Token: 0x04000D20 RID: 3360
			None,
			// Token: 0x04000D21 RID: 3361
			Auto,
			// Token: 0x04000D22 RID: 3362
			OnDemand
		}

		// Token: 0x02000334 RID: 820
		[Serializable]
		private class AssetBundleInfo
		{
			// Token: 0x17000207 RID: 519
			// (get) Token: 0x0600134B RID: 4939 RVA: 0x0005000C File Offset: 0x0004E20C
			// (set) Token: 0x0600134C RID: 4940 RVA: 0x00050014 File Offset: 0x0004E214
			public AssetBundle bundle { get; set; }

			// Token: 0x17000208 RID: 520
			// (get) Token: 0x0600134D RID: 4941 RVA: 0x00050020 File Offset: 0x0004E220
			// (set) Token: 0x0600134E RID: 4942 RVA: 0x00050028 File Offset: 0x0004E228
			public string url { get; set; }

			// Token: 0x17000209 RID: 521
			// (get) Token: 0x0600134F RID: 4943 RVA: 0x00050034 File Offset: 0x0004E234
			// (set) Token: 0x06001350 RID: 4944 RVA: 0x0005003C File Offset: 0x0004E23C
			public string id { get; set; }

			// Token: 0x1700020A RID: 522
			// (get) Token: 0x06001351 RID: 4945 RVA: 0x00050048 File Offset: 0x0004E248
			// (set) Token: 0x06001352 RID: 4946 RVA: 0x00050050 File Offset: 0x0004E250
			public Driver driver { get; set; }

			// Token: 0x1700020B RID: 523
			// (get) Token: 0x06001353 RID: 4947 RVA: 0x0005005C File Offset: 0x0004E25C
			// (set) Token: 0x06001354 RID: 4948 RVA: 0x00050064 File Offset: 0x0004E264
			public int retries { get; set; }

			// Token: 0x1700020C RID: 524
			// (get) Token: 0x06001355 RID: 4949 RVA: 0x00050070 File Offset: 0x0004E270
			// (set) Token: 0x06001356 RID: 4950 RVA: 0x00050078 File Offset: 0x0004E278
			public int asyncLoadingCount { get; set; }

			// Token: 0x1700020D RID: 525
			// (get) Token: 0x06001357 RID: 4951 RVA: 0x00050084 File Offset: 0x0004E284
			// (set) Token: 0x06001358 RID: 4952 RVA: 0x0005008C File Offset: 0x0004E28C
			public bool unload { get; set; }

			// Token: 0x1700020E RID: 526
			// (get) Token: 0x06001359 RID: 4953 RVA: 0x00050098 File Offset: 0x0004E298
			public bool isLoaded
			{
				get
				{
					return this.nobundle || this.bundle != null;
				}
			}

			// Token: 0x1700020F RID: 527
			// (get) Token: 0x0600135A RID: 4954 RVA: 0x000500B4 File Offset: 0x0004E2B4
			// (set) Token: 0x0600135B RID: 4955 RVA: 0x000500BC File Offset: 0x0004E2BC
			public bool delayedUnloadRequested { get; set; }

			// Token: 0x17000210 RID: 528
			// (get) Token: 0x0600135C RID: 4956 RVA: 0x000500C8 File Offset: 0x0004E2C8
			// (set) Token: 0x0600135D RID: 4957 RVA: 0x000500D0 File Offset: 0x0004E2D0
			public bool delayedUnloadStarted { get; set; }

			// Token: 0x04000D23 RID: 3363
			public bool uncompressed;

			// Token: 0x04000D24 RID: 3364
			public string[] paths = new string[0];

			// Token: 0x04000D25 RID: 3365
			public int hash;

			// Token: 0x04000D26 RID: 3366
			public string parent = string.Empty;

			// Token: 0x04000D27 RID: 3367
			public long size;

			// Token: 0x04000D28 RID: 3368
			public AssetBundleManager.MountMode mount;

			// Token: 0x04000D29 RID: 3369
			public bool nobundle;

			// Token: 0x04000D2A RID: 3370
			public Hashtable resources = new Hashtable();
		}
	}
}
