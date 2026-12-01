using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000338 RID: 824
internal class CoreAssets : MonoBehaviour
{
	// Token: 0x17000217 RID: 535
	// (get) Token: 0x06001399 RID: 5017 RVA: 0x00050DC8 File Offset: 0x0004EFC8
	public static CoreAssets Instance
	{
		get
		{
			if (CoreAssets._this == null)
			{
				GameObject gameObject = new GameObject("_Assets");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				CoreAssets._this = gameObject.AddComponent<CoreAssets>();
			}
			return CoreAssets._this;
		}
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x00050E10 File Offset: 0x0004F010
	public void ClearLoaded()
	{
		this.mLoadedAssets.Clear();
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x00050E20 File Offset: 0x0004F020
	public int Size()
	{
		return this.mLoadedAssets.Count;
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x00050E30 File Offset: 0x0004F030
	public IEnumerable<CoreAssets.Info> GetLoadedAssets()
	{
		return this.mLoadedAssets.Values;
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x00050E40 File Offset: 0x0004F040
	private CoreAssets.Info GetLoadedAsset(string path)
	{
		CoreAssets.Info result = null;
		this.mLoadedAssets.TryGetValue(path, out result);
		return result;
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x00050E60 File Offset: 0x0004F060
	public UnityEngine.Object Find(string path)
	{
		CoreAssets.Info loadedAsset = this.GetLoadedAsset(path);
		if (loadedAsset != null)
		{
			loadedAsset.refCount++;
			return loadedAsset.asset;
		}
		return null;
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x00050E94 File Offset: 0x0004F094
	private void OnDestroy()
	{
		this.ClearLoaded();
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x00050E9C File Offset: 0x0004F09C
	public void Add(string path, UnityEngine.Object asset, AssetSource source)
	{
		CoreAssets.Info info = this.GetLoadedAsset(path);
		if (info == null)
		{
			info = new CoreAssets.Info
			{
				path = path,
				asset = asset,
				source = source,
				refCount = 0
			};
			this.mLoadedAssets[path] = info;
		}
		info.refCount++;
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x00050EF8 File Offset: 0x0004F0F8
	public bool Unload(UnityEngine.Object asset)
	{
		CoreAssets.Info info = null;
		foreach (CoreAssets.Info info2 in this.mLoadedAssets.Values)
		{
			if (info2.asset == asset)
			{
				info = info2;
				break;
			}
		}
		if (info != null)
		{
			info.refCount--;
			if (info.refCount == 0)
			{
				this.Unload(info);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x00050FA0 File Offset: 0x0004F1A0
	public bool Unload(string name)
	{
		CoreAssets.Info loadedAsset = this.GetLoadedAsset(name);
		if (loadedAsset != null)
		{
			loadedAsset.refCount--;
			if (loadedAsset.refCount == 0)
			{
				this.Unload(loadedAsset);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x00050FE0 File Offset: 0x0004F1E0
	private void Unload(CoreAssets.Info info)
	{
		if (info.asset != null)
		{
			Assets.Log("[CoreAssets] Unloading asset " + info.path, new object[0]);
			AssetSource source = info.source;
			if (source != AssetSource.Resources)
			{
				if (source != AssetSource.Bundle)
				{
				}
			}
			else if (!typeof(GameObject).IsInstanceOfType(info.asset) && !typeof(Component).IsInstanceOfType(info.asset) && !typeof(AssetBundle).IsInstanceOfType(info.asset))
			{
				Resources.UnloadAsset(info.asset);
			}
			info.asset = null;
		}
		this.mLoadedAssets.Remove(info.path);
	}

	// Token: 0x04000D49 RID: 3401
	private Dictionary<string, CoreAssets.Info> mLoadedAssets = new Dictionary<string, CoreAssets.Info>();

	// Token: 0x04000D4A RID: 3402
	private static CoreAssets _this;

	// Token: 0x02000339 RID: 825
	[System.Serializable]
	public class Info
	{
		// Token: 0x04000D4B RID: 3403
		public string path;

		// Token: 0x04000D4C RID: 3404
		public UnityEngine.Object asset;

		// Token: 0x04000D4D RID: 3405
		public int refCount;

		// Token: 0x04000D4E RID: 3406
		public AssetSource source;
	}
}
