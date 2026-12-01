using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;
using EB.FileSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EB
{
	// Token: 0x02000335 RID: 821
	public static class Assets
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x00050134 File Offset: 0x0004E334
		public static AsyncOperation LoadLevelOperation
		{
			get
			{
				return Assets._loadLevelOperation;
			}
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0005013C File Offset: 0x0004E33C
		public static string AssetName(string path)
		{
			return AssetBundleManager.AssetName(path);
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00050144 File Offset: 0x0004E344
		private static Coroutine StartCoroutine(IEnumerator em)
		{
			return Coroutines.Run(em);
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06001362 RID: 4962 RVA: 0x0005014C File Offset: 0x0004E34C
		public static IList<string> Scenes
		{
			get
			{
				return Assets._scenes;
			}
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00050154 File Offset: 0x0004E354
		public static Coroutine Initialize(Assets.Options options)
		{
			if (Assets._initialized || Assets._initializing)
			{
				return null;
			}
			Assets._initializing = true;
			return Assets.StartCoroutine(Assets._Initialize(options));
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x00050180 File Offset: 0x0004E380
		public static bool IsInitialized()
		{
			return Assets._initialized;
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x00050188 File Offset: 0x0004E388
		public static void AddScene(string sceneName)
		{
			if (Assets._scenes.IndexOf(sceneName) < 0)
			{
				Assets._scenes.Add(sceneName);
			}
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x000501A8 File Offset: 0x0004E3A8
		private static IEnumerator _Initialize(Assets.Options options)
		{
			Manager manager = Manager.Instance;
			Assets._options = options;
			Assets.fatalError = false;
			manager.OnFatalError += delegate(Error err)
			{
				Debug.LogError("[CoreAssets] Fatal Filesystem Error! " + err, new object[0]);
				Assets.fatalError = true;
				if (Assets._options.OnError != null)
				{
					Assets._options.OnError(err);
				}
			};
			string url = manager.GetUrl("packs.txt", FindOptions.Required);
			while (Assets.fatalError)
			{
				yield return 1;
			}
			Debug.Log("ABOUT TO REQ WRITE PERMISSION", new object[0]);
			bool waitingForResult = true;
			bool writePermission = false;
			Permissions.RequestPermission("write_external_storage", delegate(bool res, int requestCode)
			{
				waitingForResult = false;
				writePermission = res;
			}, int.MaxValue);
			while (waitingForResult)
			{
				yield return 1;
			}
			Debug.LogWarning(">>>>> WRITE PERMISSION WAS " + writePermission, new object[0]);
			yield return Assets.LoadPacks(url, string.Empty);
			Assets._initializing = false;
			Assets._initialized = true;
			yield break;
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x000501CC File Offset: 0x0004E3CC
		public static Coroutine LoadPacks(string packfileUrl, string prefix = "")
		{
			return Assets.StartCoroutine(Assets._LoadPacks(packfileUrl, prefix));
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x000501DC File Offset: 0x0004E3DC
		private static IEnumerator _LoadPacks(string packfileUrl, string prefix)
		{
			Hashtable data = null;
			do
			{
				FakeWWW www = new FakeWWW(packfileUrl);
				yield return www;
				if (string.IsNullOrEmpty(www.error))
				{
					data = (JSON.Parse(www.text) as Hashtable);
				}
				www.Dispose();
			}
			while (data == null);
			Hashtable obb = Dot.Object("obb", data, null);
			if (Assets._options.NeedUpdate && obb != null)
			{
				if (string.IsNullOrEmpty(Assets._options.PublicKey))
				{
					throw new Exception("Obb is enabled, but missing public key in options for initialize!");
				}
				long size = Dot.Long("totalSize", obb, 0L);
				long extractSize = Dot.Long("extractSize", obb, 0L);
				yield return Obb.Mount(Assets._options.PublicKey, size, extractSize, delegate(Error err)
				{
					if (err != Error.None)
					{
						Debug.LogError("[CoreAssets] Obb Mount failed! " + err, new object[0]);
						Manager.FatalError(err);
					}
				});
				while (Assets.fatalError)
				{
					yield return 1;
				}
			}
			ArrayList scenes = Dot.Array("scenes", data, Dot.EmptyArray);
			foreach (object obj in scenes)
			{
				string scene = (string)obj;
				Assets.AddScene(scene);
			}
			Hashtable packs = Dot.Object("packs", data, Dot.EmptyObject);
			foreach (object obj2 in packs)
			{
				DictionaryEntry entry = (DictionaryEntry)obj2;
				yield return Assets.LoadPack(entry.Key.ToString(), prefix + entry.Value.ToString());
				while (Assets.fatalError)
				{
					yield return 1;
				}
			}
			yield break;
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0005020C File Offset: 0x0004E40C
		public static Coroutine LoadPack(string name, string basePath)
		{
			return Assets.StartCoroutine(Assets._LoadPack(name, basePath));
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0005021C File Offset: 0x0004E41C
		private static IEnumerator _LoadPack(string name, string basePath)
		{
			Assets.Log(string.Concat(new object[]
			{
				"[CoreAssets] Load pack from: ",
				basePath,
				" (",
				Time.realtimeSinceStartup,
				"s)"
			}), new object[0]);
			PackDriver packDriver = Manager.Instance.GetDriver<PackDriver>();
			yield return packDriver.Mount(name, basePath, SearchOrder.First, Assets._options.NeedUpdate);
			yield break;
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0005024C File Offset: 0x0004E44C
		public static AsyncOperation FlushAllAndUnload()
		{
			CoreAssets.Instance.ClearLoaded();
			return Assets.UnloadUnusedAssets();
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00050260 File Offset: 0x0004E460
		public static AsyncOperation UnloadUnusedAssets()
		{
			if (Assets._cleanupTask == null || Assets._cleanupTask.isDone)
			{
				Assets.Log("[CoreAssets] Running cleanup task", new object[0]);
				Assets._cleanupTask = Resources.UnloadUnusedAssets();
			}
			return Assets._cleanupTask;
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x000502A8 File Offset: 0x0004E4A8
		public static string LoadTextAssetFromResources(string path)
		{
			TextAsset textAsset = Resources.Load<TextAsset>(path);
			if (textAsset)
			{
				return textAsset.text;
			}
			Debug.LogWarning("[CoreAssets] Warning: Failed to load TextAsset " + path, new object[0]);
			return string.Empty;
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x000502EC File Offset: 0x0004E4EC
		public static void UnloadDynamicBundles()
		{
			AssetBundleManager.Instance.UnloadDynamicAssetBundles();
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x000502F8 File Offset: 0x0004E4F8
		public static List<Tuple<string, int>> GetUseCounts()
		{
			List<Tuple<string, int>> list = new List<Tuple<string, int>>();
			foreach (CoreAssets.Info info in CoreAssets.Instance.GetLoadedAssets())
			{
				list.Add(new Tuple<string, int>(info.path, info.refCount));
			}
			return list;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x00050378 File Offset: 0x0004E578
		public static Coroutine ForceLoadLevel(string sceneName, Action<string> fnOnReady = null)
		{
			return Assets.StartCoroutine(Assets._LoadScene(sceneName, false, true, fnOnReady));
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x00050388 File Offset: 0x0004E588
		public static Coroutine LoadLevel(string sceneName, Action<string> fnOnReady = null)
		{
			return Assets.StartCoroutine(Assets._LoadScene(sceneName, false, false, fnOnReady));
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x00050398 File Offset: 0x0004E598
		public static Coroutine ForceLoadLevelAdditive(string sceneName)
		{
			return Assets.StartCoroutine(Assets._LoadScene(sceneName, true, true, null));
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x000503A8 File Offset: 0x0004E5A8
		public static Coroutine LoadLevelAdditive(string sceneName, Action<string> fnOnReady = null)
		{
			return Assets.StartCoroutine(Assets._LoadScene(sceneName, true, false, fnOnReady));
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x000503B8 File Offset: 0x0004E5B8
		public static void Log(string fmt, params object[] args)
		{
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06001375 RID: 4981 RVA: 0x000503BC File Offset: 0x0004E5BC
		// (set) Token: 0x06001376 RID: 4982 RVA: 0x000503C4 File Offset: 0x0004E5C4
		public static string CurrentScene { get; private set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x000503CC File Offset: 0x0004E5CC
		// (set) Token: 0x06001378 RID: 4984 RVA: 0x000503D4 File Offset: 0x0004E5D4
		public static bool IsLoadingScene { get; private set; }

		// Token: 0x06001379 RID: 4985 RVA: 0x000503DC File Offset: 0x0004E5DC
		private static IEnumerator _LoadScene(string sceneName, bool additive, bool forceLoad, Action<string> fnOnReady = null)
		{
			while (Assets.IsLoadingScene)
			{
				yield return 1;
			}
			if (Assets.CurrentScene == sceneName && !forceLoad)
			{
				yield break;
			}
			Assets.IsLoadingScene = true;
			Debug.Log(string.Concat(new object[]
			{
				"[CoreAssets::LoadScene] loading scene bundle: ",
				sceneName,
				", ",
				additive,
				", ",
				forceLoad
			}), new object[0]);
			string sceneUrl = AssetBundleManager.Instance.GetSceneUrl(sceneName);
			AssetBundle bundle = null;
			if (!string.IsNullOrEmpty(sceneUrl))
			{
				bool disposable = false;
				WWW www = Cache.LoadFromCacheOrDownload(sceneUrl, out disposable);
				yield return www;
				bundle = www.assetBundle;
				if (disposable)
				{
					www.Dispose();
				}
			}
			if (additive)
			{
				Assets._loadLevelOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
				while (Assets._loadLevelOperation != null && !Assets._loadLevelOperation.isDone)
				{
					yield return Assets._loadLevelOperation;
				}
				if (fnOnReady != null)
				{
					fnOnReady(sceneName);
				}
			}
			else
			{
				Assets._loadLevelOperation = SceneManager.LoadSceneAsync(sceneName);
				if (Assets._loadLevelOperation != null)
				{
					if (fnOnReady != null)
					{
						Assets._loadLevelOperation.allowSceneActivation = false;
						while (Assets._loadLevelOperation.progress < 0.9f)
						{
							yield return 0;
						}
						fnOnReady(sceneName);
					}
					else
					{
						while (!Assets._loadLevelOperation.isDone)
						{
							yield return Assets._loadLevelOperation;
						}
					}
				}
			}
			Assets.CurrentScene = sceneName;
			if (bundle != null)
			{
				Debug.Log("[CoreAssets::LoadScene] going to unload scene bundle: " + bundle.name + " = " + sceneName, new object[0]);
				bundle.Unload(false);
				UnityEngine.Object.DestroyImmediate(bundle, true);
				Assets.FixupEditorMaterials();
			}
			yield return 1;
			yield return 1;
			GC.Collect();
			GC.Collect();
			yield return Assets.UnloadUnusedAssets();
			Assets.IsLoadingScene = false;
			yield break;
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x00050428 File Offset: 0x0004E628
		public static void FixupEditorMaterials(GameObject obj)
		{
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0005042C File Offset: 0x0004E62C
		public static void FixupEditorMaterials()
		{
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x00050430 File Offset: 0x0004E630
		public static bool RequiresUnloadAssets()
		{
			return SystemInfo.systemMemorySize < Assets.HDMinimumMemory;
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x00050440 File Offset: 0x0004E640
		public static Texture MissingTexture
		{
			get
			{
				if (Assets._missingTexture == null)
				{
					Assets._missingTexture = new Texture2D(2, 2);
					Assets._missingTexture.wrapMode = TextureWrapMode.Repeat;
					Assets._missingTexture.filterMode = FilterMode.Point;
					Assets._missingTexture.SetPixel(0, 0, Color.green);
					Assets._missingTexture.SetPixel(1, 1, Color.green);
					Assets._missingTexture.SetPixel(1, 0, Color.magenta);
					Assets._missingTexture.SetPixel(0, 1, Color.magenta);
					Assets._missingTexture.Apply();
				}
				return Assets._missingTexture;
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x000504D4 File Offset: 0x0004E6D4
		public static List<string> GetLoadedAssets()
		{
			List<string> list = new List<string>();
			foreach (CoreAssets.Info info in CoreAssets.Instance.GetLoadedAssets())
			{
				list.Add(info.path);
			}
			return list;
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x00050548 File Offset: 0x0004E748
		public static bool Unload(string path)
		{
			return CoreAssets.Instance.Unload(path.ToLower());
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0005055C File Offset: 0x0004E75C
		public static bool Unload(UnityEngine.Object asset)
		{
			return CoreAssets.Instance.Unload(asset);
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0005056C File Offset: 0x0004E76C
		private static void Track(string path, UnityEngine.Object obj, AssetSource src)
		{
			if (obj != null)
			{
				CoreAssets.Instance.Add(path, obj, src);
			}
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00050588 File Offset: 0x0004E788
		private static UnityEngine.Object Find(string path)
		{
			return CoreAssets.Instance.Find(path);
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x00050598 File Offset: 0x0004E798
		public static GameObject MissingObject
		{
			get
			{
				if (Assets._missingObject == null)
				{
					Assets._missingObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Assets._missingObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
					Assets._missingObject.GetComponent<Renderer>().material.shader = Shader.Find("Diffuse");
					Assets._missingObject.GetComponent<Renderer>().material.mainTexture = Assets.MissingTexture;
					UnityEngine.Object.Destroy(Assets._missingObject.GetComponent<BoxCollider>());
				}
				return Assets._missingObject;
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00050630 File Offset: 0x0004E830
		public static T ReturnType<T>(UnityEngine.Object asset) where T : UnityEngine.Object
		{
			Type typeFromHandle = typeof(T);
			return (T)((object)Assets.ReturnType(asset, typeFromHandle));
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00050654 File Offset: 0x0004E854
		public static UnityEngine.Object ReturnType(UnityEngine.Object asset, Type type)
		{
			if (asset == null)
			{
				return null;
			}
			if (type.IsInstanceOfType(asset))
			{
				return asset;
			}
			if (asset is GameObject)
			{
				GameObject gameObject = (GameObject)asset;
				if (type.IsSubclassOf(typeof(Component)))
				{
					return gameObject.GetComponent(type);
				}
			}
			return null;
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x000506B0 File Offset: 0x0004E8B0
		public static T Load<T>(string path) where T : UnityEngine.Object
		{
			return Assets.Load(path, typeof(T), false) as T;
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x000506D0 File Offset: 0x0004E8D0
		public static T Load<T>(string path, bool bReturnSurrogate) where T : UnityEngine.Object
		{
			return Assets.Load(path, typeof(T), bReturnSurrogate) as T;
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x000506F0 File Offset: 0x0004E8F0
		public static UnityEngine.Object Load(string path)
		{
			return Assets.Load(path, typeof(UnityEngine.Object), false);
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00050704 File Offset: 0x0004E904
		public static UnityEngine.Object Load(string path, bool bReturnSurrogate)
		{
			return Assets.Load(path, typeof(UnityEngine.Object), bReturnSurrogate);
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x00050718 File Offset: 0x0004E918
		public static UnityEngine.Object Load(string path, Type type)
		{
			return Assets.Load(path, type, false);
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x00050724 File Offset: 0x0004E924
		public static UnityEngine.Object Load(string path, Type type, bool bReturnSurrogate)
		{
			if (string.IsNullOrEmpty(path))
			{
				Assets.Log("[CoreAssets::Load] sent empty/null path!", new object[0]);
				return null;
			}
			if (path.StartsWith("Assets/"))
			{
				path = path.Replace("Assets/", string.Empty);
			}
			string text = path.ToLower();
			UnityEngine.Object @object = Assets.Find(text);
			UnityEngine.Object object2;
			if (@object != null)
			{
				object2 = Assets.ReturnType(@object, type);
				if (object2 == null)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"[CoreAssets] ReturnType returned a null objefct for ",
						@object.name,
						" of type ",
						type
					}), new object[0]);
				}
				return object2;
			}
			AssetSource src = AssetSource.Resources;
			@object = Resources.Load(path, type);
			if (@object == null)
			{
				Assets.Log(string.Concat(new object[]
				{
					"[CoreAssets] Failed to find in Resource: ",
					path,
					" : ",
					type.Name,
					" (",
					Time.realtimeSinceStartup,
					"s)"
				}), new object[0]);
			}
			Assets.Log("[CoreAssets] attempt bundle load! " + path + " type: " + type.ToString(), new object[0]);
			string text2 = path;
			if (!text2.Contains("Bundles"))
			{
				text2 = "Bundles/" + text2;
			}
			bool flag = @object != null;
			AssetBundleManager instance = AssetBundleManager.Instance;
			bool suppressError = flag;
			UnityEngine.Object object3 = instance.Load(text2, type, false, suppressError);
			if (object3 != null)
			{
				src = AssetSource.Bundle;
				@object = object3;
			}
			else
			{
				Assets.Log("[CoreAssets] couldn't load " + text2 + " out of  Bundles/", new object[0]);
			}
			if (@object == null)
			{
				if (bReturnSurrogate)
				{
					@object = Assets.MissingObject;
				}
				if (@object == null)
				{
					Debug.LogError("[CoreAssets] Can't find: " + path, new object[0]);
				}
			}
			else
			{
				Assets.Track(text, @object, src);
			}
			object2 = Assets.ReturnType(@object, type);
			if (object2 == null)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"[CoreAssets] ReturnType returned a null objefct of type ",
					type,
					" path: ",
					text
				}), new object[0]);
			}
			return object2;
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x00050958 File Offset: 0x0004EB58
		public static T[] LoadAllInternal<T>(string path, bool track = true) where T : UnityEngine.Object
		{
			Assets.Log("[CoreAssets] LoadAll: {0} {1} ({2}s)", new object[]
			{
				path,
				typeof(T).Name,
				Time.realtimeSinceStartup
			});
			List<T> list = new List<T>();
			if (!path.ToLower().StartsWith("bundles/"))
			{
				foreach (T t in Resources.LoadAll<T>(path))
				{
					string path2 = (path + "/" + t.name).ToLower();
					T t2 = Assets.ReturnType<T>(Assets.Find(path2));
					if (t2 != null)
					{
						list.Add(t2);
					}
					else
					{
						if (track)
						{
							Assets.Track(path2, t, AssetSource.Resources);
						}
						list.Add(t);
					}
				}
			}
			else
			{
				foreach (UnityEngine.Object @object in AssetBundleManager.Instance.LoadAll(path, typeof(T)))
				{
					string path3 = (path + "/" + @object.name).ToLower();
					T t3 = Assets.ReturnType<T>(Assets.Find(path3));
					if (t3 != null)
					{
						list.Add(t3);
					}
					else
					{
						if (track)
						{
							Assets.Track(path3, @object, AssetSource.Bundle);
						}
						list.Add(@object as T);
					}
				}
			}
			Assets.Log("[CoreAssets] LoadAll Finished: {0} {1} ({2}s)", new object[]
			{
				path,
				typeof(T).Name,
				Time.realtimeSinceStartup
			});
			return list.ToArray();
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x00050B1C File Offset: 0x0004ED1C
		public static void CallbackAllInternal(string path, Type type, Assets.AssetCallback assetCallback, bool track = true)
		{
			Debug.Log("Callbackinternal " + path, new object[0]);
			if (!path.ToLower().StartsWith("bundles/"))
			{
				foreach (UnityEngine.Object @object in Resources.LoadAll(path, type))
				{
					string path2 = (path + "/" + @object.name).ToLower();
					UnityEngine.Object object2 = Assets.Find(path2);
					if (object2 != null)
					{
						assetCallback(object2);
					}
					else if (assetCallback(@object) && track)
					{
						Assets.Track(path2, @object, AssetSource.Resources);
					}
				}
			}
			else
			{
				AssetBundleManager.Instance.CallbackAll(path, type, delegate(UnityEngine.Object assetObject)
				{
					string path3 = (path + "/" + assetObject.name).ToLower();
					UnityEngine.Object object3 = Assets.Find(path3);
					if (object3 != null)
					{
						assetCallback(object3);
					}
					else if (assetCallback(assetObject) && track)
					{
						Assets.Track(path3, assetObject, AssetSource.Bundle);
					}
				});
			}
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x00050C38 File Offset: 0x0004EE38
		public static void CallbackAll(string path, Type type, Assets.AssetCallback assetCallback, bool track = true)
		{
			Assets.CallbackAllInternal(path, type, assetCallback, track);
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x00050C44 File Offset: 0x0004EE44
		public static T[] LoadAll<T>(string path, bool track = true) where T : UnityEngine.Object
		{
			return Assets.LoadAllInternal<T>(path, track);
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00050C50 File Offset: 0x0004EE50
		public static Coroutine LoadMultiAsync<T>(string[] paths, Action<T[]> callback) where T : UnityEngine.Object
		{
			return Assets.StartCoroutine(Assets.DoLoadMultiAsync<T>(paths, callback, true));
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00050C60 File Offset: 0x0004EE60
		private static IEnumerator DoLoadMultiAsync<T>(string[] paths, Action<T[]> callback, bool track = true) where T : UnityEngine.Object
		{
			T[] objectList = new T[paths.Length];
			for (int i = 0; i < paths.Length; i++)
			{
				yield return Assets.LoadAsync<T>(paths[i], delegate(T asset)
				{
					objectList[i] = asset;
				}, track);
			}
			if (callback != null)
			{
				callback(objectList);
			}
			yield break;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x00050CA0 File Offset: 0x0004EEA0
		public static void RegisterAssetLoadedCallback(string path, Action<UnityEngine.Object> assetLoadedDelegate)
		{
			List<Action<UnityEngine.Object>> list = null;
			if (!Assets._assetLoadedCallbacks.TryGetValue(path, out list))
			{
				list = new List<Action<UnityEngine.Object>>();
				Assets._assetLoadedCallbacks[path] = list;
			}
			list.Add(assetLoadedDelegate);
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x00050CDC File Offset: 0x0004EEDC
		public static void UnregisterAssetLoadedCallback(string path, Action<UnityEngine.Object> assetLoadedDelegate)
		{
			List<Action<UnityEngine.Object>> list = null;
			if (Assets._assetLoadedCallbacks.TryGetValue(path, out list))
			{
				list.Remove(assetLoadedDelegate);
				if (list.Count == 0)
				{
					Assets._assetLoadedCallbacks.Remove(path);
				}
			}
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x00050D1C File Offset: 0x0004EF1C
		public static Coroutine LoadAsync<T>(string path, Action<T> callback, bool track = true) where T : UnityEngine.Object
		{
			return Assets.StartCoroutine(Assets.DoLoadAsync<T>(path, callback, track));
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x00050D2C File Offset: 0x0004EF2C
		private static IEnumerator DoLoadAsync<T>(string path, Action<T> callback, bool track = true) where T : UnityEngine.Object
		{
			UnityEngine.Object obj = null;
			if (!string.IsNullOrEmpty(path))
			{
				string path_lower = path.ToLower();
				AssetSource src = AssetSource.Bundle;
				yield return AssetBundleManager.Instance.LoadAsync<T>(path, delegate(T obj1)
				{
					obj = obj1;
				});
				Assets.Log(string.Concat(new object[]
				{
					"[CoreAssets] Loading Async: ",
					path,
					" : ",
					typeof(T).Name,
					" (",
					Time.realtimeSinceStartup,
					"s)"
				}), new object[0]);
				if (obj == null)
				{
					src = AssetSource.Resources;
					ResourceRequest load = Resources.LoadAsync<T>(path);
					yield return load;
					if (load != null)
					{
						obj = (T)((object)load.asset);
					}
				}
				else if (Assets._assetLoadedCallbacks.Count > 0)
				{
					int lastSeperator = path.LastIndexOf("/");
					if (lastSeperator != -1)
					{
						string parentPath = path.Substring(0, lastSeperator);
						List<Action<UnityEngine.Object>> assetLoadedDelegates = null;
						if (Assets._assetLoadedCallbacks.TryGetValue(parentPath, out assetLoadedDelegates))
						{
							foreach (Action<UnityEngine.Object> assetLoadedDelegate in assetLoadedDelegates)
							{
								assetLoadedDelegate(obj);
							}
						}
					}
				}
				Assets.Log(string.Concat(new object[]
				{
					"[CoreAssets] Loaded Async: ",
					path,
					" : ",
					typeof(T).Name,
					" (",
					Time.realtimeSinceStartup,
					"s)"
				}), new object[0]);
				if (track)
				{
					Assets.Track(path_lower, obj, src);
				}
			}
			if (callback != null)
			{
				callback(Assets.ReturnType<T>(obj));
			}
			yield break;
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x00050D6C File Offset: 0x0004EF6C
		public static bool Exists(string path)
		{
			if (AssetBundleManager.Instance.Exists(path))
			{
				return true;
			}
			Assets.Log("[CoreAssets] Is Exists: " + path, new object[0]);
			return Resources.Load(path) != null;
		}

		// Token: 0x04000D34 RID: 3380
		private const bool DefaultSurrogate = false;

		// Token: 0x04000D35 RID: 3381
		private const int _writePermissionRequestCode = 2147483647;

		// Token: 0x04000D36 RID: 3382
		private static bool _initialized = false;

		// Token: 0x04000D37 RID: 3383
		private static bool _initializing = false;

		// Token: 0x04000D38 RID: 3384
		private static AsyncOperation _cleanupTask = null;

		// Token: 0x04000D39 RID: 3385
		private static GameObject _missingObject;

		// Token: 0x04000D3A RID: 3386
		private static Texture2D _missingTexture;

		// Token: 0x04000D3B RID: 3387
		private static AsyncOperation _loadLevelOperation = null;

		// Token: 0x04000D3C RID: 3388
		private static List<string> _scenes = new List<string>();

		// Token: 0x04000D3D RID: 3389
		public static int HDMinimumMemory = 1024;

		// Token: 0x04000D3E RID: 3390
		private static Dictionary<string, List<Action<UnityEngine.Object>>> _assetLoadedCallbacks = new Dictionary<string, List<Action<UnityEngine.Object>>>();

		// Token: 0x04000D3F RID: 3391
		private static bool fatalError = false;

		// Token: 0x04000D40 RID: 3392
		private static Assets.Options _options = default(Assets.Options);

		// Token: 0x02000336 RID: 822
		public struct Options
		{
			// Token: 0x04000D43 RID: 3395
			public string PublicKey;

			// Token: 0x04000D44 RID: 3396
			public Action<Error> OnError;

			// Token: 0x04000D45 RID: 3397
			public bool NeedUpdate;
		}

		// Token: 0x0200091A RID: 2330
		// (Invoke) Token: 0x06003C39 RID: 15417
		public delegate bool AssetCallback(UnityEngine.Object obj);
	}
}
