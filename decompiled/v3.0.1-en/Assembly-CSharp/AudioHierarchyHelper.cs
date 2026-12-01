using System;
using System.Collections.Generic;
using Fabric;
using UnityEngine;

// Token: 0x02000445 RID: 1093
public class AudioHierarchyHelper : HierarchyHelper
{
	// Token: 0x170004FF RID: 1279
	// (get) Token: 0x0600233C RID: 9020 RVA: 0x000D7150 File Offset: 0x000D5350
	// (set) Token: 0x0600233D RID: 9021 RVA: 0x000D7158 File Offset: 0x000D5358
	public static AudioHierarchyHelper Instance { get; private set; }

	// Token: 0x0600233E RID: 9022 RVA: 0x000D7160 File Offset: 0x000D5360
	private void Awake()
	{
		if (AudioHierarchyHelper.Instance == null)
		{
			AudioHierarchyHelper.Instance = this;
		}
		global::EventManager.instance.AddListener<GameStateChangedEvent>(new global::EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateChanged), 0);
	}

	// Token: 0x0600233F RID: 9023 RVA: 0x000D7190 File Offset: 0x000D5390
	private void OnDestroy()
	{
		AudioManager.Instance.Shutdown();
	}

	// Token: 0x06002340 RID: 9024 RVA: 0x000D719C File Offset: 0x000D539C
	private void Start()
	{
		AudioManager.Initialize();
	}

	// Token: 0x06002341 RID: 9025 RVA: 0x000D71A4 File Offset: 0x000D53A4
	public void OnGameStateChanged(GameStateChangedEvent evt)
	{
		if (evt.oldState == eGameState.Overworld || evt.oldState == eGameState.Dungeon || evt.oldState == eGameState.CharacterSelector)
		{
			this.InvalidateStateSpecificSounds();
		}
	}

	// Token: 0x06002342 RID: 9026 RVA: 0x000D71DC File Offset: 0x000D53DC
	public void LoadLevelSounds(GameObject audioPrefab, GameObject location)
	{
		this.LoadLevelSounds(new GameObject[]
		{
			audioPrefab
		}, location);
	}

	// Token: 0x06002343 RID: 9027 RVA: 0x000D71F0 File Offset: 0x000D53F0
	public void LoadLevelSounds(GameObject[] audioPrefab, GameObject location)
	{
		if (!base.enabled)
		{
			return;
		}
		if (audioPrefab == null)
		{
			return;
		}
		if (location == null)
		{
			location = FabricManager.Instance.transform.FindChild("SFX").gameObject;
		}
		for (int i = 0; i < audioPrefab.Length; i++)
		{
			if (!(audioPrefab[i] == null))
			{
				if (this._references.ContainsKey(audioPrefab[i].name))
				{
					this._references[audioPrefab[i].name].count++;
				}
				else
				{
					AudioHierarchyHelper.PrefabInstanceReference prefabInstanceReference = new AudioHierarchyHelper.PrefabInstanceReference();
					prefabInstanceReference.count = 1;
					prefabInstanceReference.isLevelSpecific = true;
					prefabInstanceReference.instance = this.LoadAndPlace(audioPrefab[i], location);
					this._references[audioPrefab[i].name] = prefabInstanceReference;
				}
			}
		}
	}

	// Token: 0x06002344 RID: 9028 RVA: 0x000D72D4 File Offset: 0x000D54D4
	public void UnloadLevelSounds(GameObject audioPrefab)
	{
		this.UnloadLevelSounds(new GameObject[]
		{
			audioPrefab
		});
	}

	// Token: 0x06002345 RID: 9029 RVA: 0x000D72E8 File Offset: 0x000D54E8
	public void UnloadLevelSounds(GameObject[] audioPrefab)
	{
		if (!base.enabled)
		{
			return;
		}
		if (audioPrefab == null)
		{
			return;
		}
		for (int i = 0; i < audioPrefab.Length; i++)
		{
			if (!(audioPrefab[i] == null))
			{
				if (this._references.ContainsKey(audioPrefab[i].name))
				{
					this._references[audioPrefab[i].name].count--;
					if (this._references[audioPrefab[i].name].count == 0)
					{
						this.Remove(this._references[audioPrefab[i].name].instance);
						this._references.Remove(audioPrefab[i].name);
					}
				}
			}
		}
		this.DestroyRemovedObjects();
	}

	// Token: 0x06002346 RID: 9030 RVA: 0x000D73BC File Offset: 0x000D55BC
	public GameObject LoadAndPlace(GameObject prefab, GameObject parent)
	{
		return base.LoadAndPlace(prefab, AudioHierarchyPositionData.MakeAudioPositionData(parent));
	}

	// Token: 0x06002347 RID: 9031 RVA: 0x000D73CC File Offset: 0x000D55CC
	protected override void LoadAndPlace(HierarchyHelper.DynamicPrefabData data)
	{
		data.instances = new GameObject[data.prefabs.Count];
		for (int i = 0; i < data.prefabs.Count; i++)
		{
			if (data.prefabs[i].Value != null)
			{
				Transform t = this.ResolvePosition(data.positionData);
				string objectPath = HierarchyUtils.GetTransformPath(t, '/') + "/" + data.prefabs[i].Value.name;
				if (this._references.ContainsKey(objectPath))
				{
					this._references[objectPath].count++;
					data.instances[i] = this._references[objectPath].instance;
				}
				else
				{
					AudioHierarchyHelper.ToBeDestroyed toBeDestroyed = this._toBeDestroyed.Find((AudioHierarchyHelper.ToBeDestroyed tbd) => HierarchyUtils.GetGameObjectPath(tbd.hierarchyToDestroy, '/') == objectPath);
					if (toBeDestroyed != null)
					{
						this._toBeDestroyed.Remove(toBeDestroyed);
						data.instances[i] = toBeDestroyed.hierarchyToDestroy;
					}
					else
					{
						GameObject component = UnityEngine.Object.Instantiate(data.prefabs[i].Value) as GameObject;
						FabricManager.Instance.LoadAsset(component, HierarchyUtils.GetTransformPath(t, '_'));
						data.instances[i] = GameObject.Find(objectPath);
					}
					AudioHierarchyHelper.PrefabInstanceReference prefabInstanceReference = new AudioHierarchyHelper.PrefabInstanceReference();
					prefabInstanceReference.instance = data.instances[i];
					prefabInstanceReference.count = 1;
					this._references[objectPath] = prefabInstanceReference;
				}
			}
		}
	}

	// Token: 0x06002348 RID: 9032 RVA: 0x000D7578 File Offset: 0x000D5778
	public override GameObject LoadAndPlace(GameObject prefab, Transform parent)
	{
		FabricManager.Instance.LoadAsset(UnityEngine.Object.Instantiate<GameObject>(prefab), HierarchyUtils.GetTransformPath(parent, '_'));
		return GameObject.Find(HierarchyUtils.GetTransformPath(parent, '/') + "/" + prefab.name);
	}

	// Token: 0x06002349 RID: 9033 RVA: 0x000D75BC File Offset: 0x000D57BC
	protected override Transform ResolvePosition(HierarchyPositionData positionData)
	{
		return ((AudioHierarchyPositionData)positionData).parentPosition;
	}

	// Token: 0x0600234A RID: 9034 RVA: 0x000D75CC File Offset: 0x000D57CC
	protected override HierarchyHelper.DynamicPrefabData[] GetAllPrefabData()
	{
		return this.audioPrefabs.ToArray();
	}

	// Token: 0x0600234B RID: 9035 RVA: 0x000D75DC File Offset: 0x000D57DC
	protected override void OnAboutToReload(bool closeAll)
	{
		FusionAudio.ResetAudio();
	}

	// Token: 0x0600234C RID: 9036 RVA: 0x000D75E4 File Offset: 0x000D57E4
	protected override void OnReload()
	{
		base.OnReload();
		this.DestroyRemovedObjects();
	}

	// Token: 0x0600234D RID: 9037 RVA: 0x000D75F4 File Offset: 0x000D57F4
	protected override void Remove(GameObject go)
	{
		if (go != null)
		{
			string gameObjectPath = HierarchyUtils.GetGameObjectPath(go, '/');
			if (this._references.ContainsKey(gameObjectPath))
			{
				this._references[gameObjectPath].count--;
			}
			else
			{
				this._toBeDestroyed.Add(new AudioHierarchyHelper.ToBeDestroyed(go));
			}
		}
	}

	// Token: 0x0600234E RID: 9038 RVA: 0x000D7658 File Offset: 0x000D5858
	private void InvalidateStateSpecificSounds()
	{
		foreach (KeyValuePair<string, AudioHierarchyHelper.PrefabInstanceReference> keyValuePair in this._references)
		{
			if (keyValuePair.Value.isLevelSpecific)
			{
				Dictionary<string, AudioHierarchyHelper.PrefabInstanceReference>.Enumerator enumerator;
				KeyValuePair<string, AudioHierarchyHelper.PrefabInstanceReference> keyValuePair2 = enumerator.Current;
				keyValuePair2.Value.count = 0;
			}
		}
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x000D76B0 File Offset: 0x000D58B0
	private void DestroyRemovedObjects()
	{
		List<string> list = new List<string>();
		foreach (string text in this._references.Keys)
		{
			if (this._references[text].count <= 0)
			{
				if (this._references[text].instance != null)
				{
					this._toBeDestroyed.Add(new AudioHierarchyHelper.ToBeDestroyed(this._references[text].instance));
				}
				list.Add(text);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			this._references.Remove(list[i]);
		}
		this.UpdateToBeDestroyed();
	}

	// Token: 0x06002350 RID: 9040 RVA: 0x000D77A8 File Offset: 0x000D59A8
	private void Update()
	{
		this.UpdateToBeDestroyed();
	}

	// Token: 0x06002351 RID: 9041 RVA: 0x000D77B0 File Offset: 0x000D59B0
	private void UpdateToBeDestroyed()
	{
		if (FabricManager.Instance != null)
		{
			int i = 0;
			while (i < this._toBeDestroyed.Count)
			{
				if (this._toBeDestroyed[i].ShouldDestroy())
				{
					if (this._toBeDestroyed[i].hierarchyToDestroy != null)
					{
						FabricManager.Instance.UnloadAsset(HierarchyUtils.GetTransformPath(this._toBeDestroyed[i].hierarchyToDestroy.transform, '_'), true);
					}
					this._toBeDestroyed.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
		}
	}

	// Token: 0x04002F80 RID: 12160
	public List<HierarchyHelper.DynamicPrefabData> audioPrefabs;

	// Token: 0x04002F81 RID: 12161
	private List<AudioHierarchyHelper.ToBeDestroyed> _toBeDestroyed = new List<AudioHierarchyHelper.ToBeDestroyed>();

	// Token: 0x04002F82 RID: 12162
	private Dictionary<string, AudioHierarchyHelper.PrefabInstanceReference> _references = new Dictionary<string, AudioHierarchyHelper.PrefabInstanceReference>();

	// Token: 0x02000446 RID: 1094
	private class ToBeDestroyed
	{
		// Token: 0x06002352 RID: 9042 RVA: 0x000D7854 File Offset: 0x000D5A54
		public ToBeDestroyed(GameObject toDestroy)
		{
			this.hierarchyToDestroy = toDestroy;
			this._component = this.hierarchyToDestroy.GetComponent<AudioComponent>();
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x000D7874 File Offset: 0x000D5A74
		public bool ShouldDestroy()
		{
			return this.hierarchyToDestroy == null || this._component == null || !this._component.IsPlaying();
		}

		// Token: 0x04002F84 RID: 12164
		public GameObject hierarchyToDestroy;

		// Token: 0x04002F85 RID: 12165
		private AudioComponent _component;
	}

	// Token: 0x02000447 RID: 1095
	private class PrefabInstanceReference
	{
		// Token: 0x04002F86 RID: 12166
		public GameObject instance;

		// Token: 0x04002F87 RID: 12167
		public int count;

		// Token: 0x04002F88 RID: 12168
		public bool isLevelSpecific;
	}
}
