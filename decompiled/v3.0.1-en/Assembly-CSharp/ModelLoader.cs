using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000466 RID: 1126
[System.Serializable]
public class ModelLoader : ScriptableObject
{
	// Token: 0x17000511 RID: 1297
	// (get) Token: 0x06002463 RID: 9315 RVA: 0x000DD108 File Offset: 0x000DB308
	public static ModelLoader Instance
	{
		get
		{
			if (ModelLoader._instance == null)
			{
				ModelLoader._instance = FusionLoader.Load<ModelLoader>("Bundles/DataModels/ModelLoader", eFileExtension.ASSET);
				ModelLoader._instance.RebuildDictionaries(null);
			}
			return ModelLoader._instance;
		}
	}

	// Token: 0x06002464 RID: 9316 RVA: 0x000DD148 File Offset: 0x000DB348
	private void RebuildDictionaries(List<string> errors = null)
	{
		this._modelsById = new Dictionary<int, ResourcesReference>();
		this._modelsByNameHash = new Dictionary<int, ResourcesReference>();
		for (int i = 0; i < this._ids.Count; i++)
		{
			if (!this._modelsById.ContainsKey(this._ids[i]))
			{
				this._modelsById.Add(this._ids[i], this._resourceRefs[i]);
			}
			if (!this._modelsByNameHash.ContainsKey(this._nameHashes[i]))
			{
				this._modelsByNameHash.Add(this._nameHashes[i], this._resourceRefs[i]);
			}
		}
		this._ids = null;
		this._nameHashes = null;
		this._resourceRefs = null;
	}

	// Token: 0x06002465 RID: 9317 RVA: 0x000DD21C File Offset: 0x000DB41C
	public T GetDataModel<T>(int id) where T : UnityEngine.Object
	{
		if (id == 0)
		{
			return (T)((object)null);
		}
		if (!this._modelsById.ContainsKey(id))
		{
			return (T)((object)null);
		}
		UnityEngine.Object @object = this._modelsById[id].LoadByType(typeof(T));
		if (@object != null && typeof(T) != @object.GetType() && !@object.GetType().IsSubclassOf(typeof(T)))
		{
			UnityEngine.Debug.LogError(string.Concat(new object[]
			{
				"ModelLoader::GetDataModel Expected type ",
				typeof(T),
				", but got ",
				@object.GetType(),
				"!"
			}));
			UnityEngine.Debug.LogError(@object);
			return (T)((object)null);
		}
		return (T)((object)@object);
	}

	// Token: 0x06002466 RID: 9318 RVA: 0x000DD2F8 File Offset: 0x000DB4F8
	public T GetDataModel<T>(string name) where T : UnityEngine.Object
	{
		if (!this._modelsByNameHash.ContainsKey(GameUtils.StableHashString(name)))
		{
			return (T)((object)null);
		}
		UnityEngine.Object @object = this._modelsByNameHash[GameUtils.StableHashString(name)].LoadByType(typeof(T));
		if (@object != null && typeof(T) != @object.GetType() && !@object.GetType().IsSubclassOf(typeof(T)))
		{
			UnityEngine.Debug.LogError(string.Concat(new object[]
			{
				"ModelLoader::GetDataModel Expected type ",
				typeof(T),
				", but got ",
				@object.GetType(),
				"!"
			}));
			UnityEngine.Debug.LogError(@object);
			return (T)((object)null);
		}
		return (T)((object)@object);
	}

	// Token: 0x06002467 RID: 9319 RVA: 0x000DD3D0 File Offset: 0x000DB5D0
	public int GetIdFromModelName(string name)
	{
		int result = 0;
		if (this._modelsByNameHash.ContainsKey(GameUtils.StableHashString(name)))
		{
			string fileName = this._modelsByNameHash[GameUtils.StableHashString(name)].fileName;
			string[] array = fileName.Split(new char[]
			{
				'_'
			});
			if (array.Length > 0)
			{
				int.TryParse(array[array.Length - 1].Replace(".asset", string.Empty), out result);
			}
		}
		return result;
	}

	// Token: 0x06002468 RID: 9320 RVA: 0x000DD448 File Offset: 0x000DB648
	public BaseDataModel GetDataModel(string name, Type type)
	{
		if (this._modelsByNameHash.ContainsKey(GameUtils.StableHashString(name)))
		{
			UnityEngine.Object @object = this._modelsByNameHash[GameUtils.StableHashString(name)].LoadByType(type);
			return (BaseDataModel)@object;
		}
		return null;
	}

	// Token: 0x06002469 RID: 9321 RVA: 0x000DD48C File Offset: 0x000DB68C
	public T GetByIndex<T>(ModelLoader.Index index, int key) where T : UnityEngine.Object
	{
		return this.GetDataModel<T>(index.Get(key));
	}

	// Token: 0x0600246A RID: 9322 RVA: 0x000DD49C File Offset: 0x000DB69C
	public List<T> GetFilter<T>(ModelLoader.Filter filter) where T : UnityEngine.Object
	{
		List<T> list = new List<T>();
		foreach (int id in filter.Get())
		{
			list.Add(this.GetDataModel<T>(id));
		}
		return list;
	}

	// Token: 0x04003019 RID: 12313
	[SerializeField]
	private List<int> _ids;

	// Token: 0x0400301A RID: 12314
	[SerializeField]
	private List<int> _nameHashes;

	// Token: 0x0400301B RID: 12315
	[SerializeField]
	private List<ResourcesReference> _resourceRefs;

	// Token: 0x0400301C RID: 12316
	private Dictionary<int, ResourcesReference> _modelsById;

	// Token: 0x0400301D RID: 12317
	private Dictionary<int, ResourcesReference> _modelsByNameHash;

	// Token: 0x0400301E RID: 12318
	public ModelLoader.Filter HeadOrHairFilter;

	// Token: 0x0400301F RID: 12319
	public ModelLoader.Filter StoryQuestsOrdered;

	// Token: 0x04003020 RID: 12320
	public ModelLoader.Filter[] FillerCharacters;

	// Token: 0x04003021 RID: 12321
	public ModelLoader.Filter GuildEmblems;

	// Token: 0x04003022 RID: 12322
	private static ModelLoader _instance;

	// Token: 0x02000467 RID: 1127
	[System.Serializable]
	public class Index
	{
		// Token: 0x0600246B RID: 9323 RVA: 0x000DD510 File Offset: 0x000DB710
		public Index()
		{
			this._keys = new List<int>();
			this._values = new List<int>();
			this._internalMap = new Dictionary<int, int>();
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x000DD53C File Offset: 0x000DB73C
		public void RebuildDictionary()
		{
			this._internalMap = new Dictionary<int, int>();
			for (int i = 0; i < this._keys.Count; i++)
			{
				this._internalMap[this._keys[i]] = this._values[i];
			}
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x000DD594 File Offset: 0x000DB794
		public void Add(int key, int id)
		{
			if (!this._internalMap.ContainsKey(key))
			{
				this._keys.Add(key);
				this._values.Add(id);
				this._internalMap.Add(key, id);
			}
			else
			{
				UnityEngine.Debug.LogError("Model Index Collision: " + key);
			}
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x000DD5F4 File Offset: 0x000DB7F4
		public int Get(int key)
		{
			if (this._internalMap.ContainsKey(key))
			{
				return this._internalMap[key];
			}
			return 0;
		}

		// Token: 0x04003023 RID: 12323
		[SerializeField]
		private List<int> _keys;

		// Token: 0x04003024 RID: 12324
		[SerializeField]
		private List<int> _values;

		// Token: 0x04003025 RID: 12325
		private Dictionary<int, int> _internalMap;
	}

	// Token: 0x02000468 RID: 1128
	[System.Serializable]
	public class Filter
	{
		// Token: 0x0600246F RID: 9327 RVA: 0x000DD618 File Offset: 0x000DB818
		public Filter()
		{
			this._values = new List<int>();
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000DD62C File Offset: 0x000DB82C
		public void Add(int id)
		{
			this._values.Add(id);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000DD63C File Offset: 0x000DB83C
		public List<int> Get()
		{
			return this._values;
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x000DD644 File Offset: 0x000DB844
		public void Sort(Comparison<int> comparison)
		{
			this._values.Sort(comparison);
		}

		// Token: 0x04003026 RID: 12326
		[SerializeField]
		private List<int> _values;
	}
}
