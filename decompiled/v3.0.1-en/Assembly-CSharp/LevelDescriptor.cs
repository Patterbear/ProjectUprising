using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020005BF RID: 1471
[ExecuteInEditMode]
public class LevelDescriptor : MonoBehaviour
{
	// Token: 0x170006BE RID: 1726
	// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x0010E524 File Offset: 0x0010C724
	// (set) Token: 0x06002EE7 RID: 12007 RVA: 0x0010E52C File Offset: 0x0010C72C
	public LightingProfileModel LightingProfile { get; private set; }

	// Token: 0x170006BF RID: 1727
	// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x0010E538 File Offset: 0x0010C738
	// (set) Token: 0x06002EE9 RID: 12009 RVA: 0x0010E540 File Offset: 0x0010C740
	public static LevelDescriptor current { get; private set; }

	// Token: 0x06002EEA RID: 12010 RVA: 0x0010E548 File Offset: 0x0010C748
	public static ZoneDescriptor GetZoneByName(string name)
	{
		Transform transform;
		if (null != LevelDescriptor.current)
		{
			transform = LevelDescriptor.current._zonesTransform;
			transform = ((!(null == transform)) ? transform : LevelDescriptor.current.transform.Find(ZoneHelper.ZonesRootName));
		}
		else
		{
			GameObject gameObject = GameObject.Find(ZoneHelper.ZonesRootName);
			transform = ((!(null != gameObject)) ? null : gameObject.transform);
		}
		if (null != transform)
		{
			Transform transform2 = transform.transform.Find(name);
			if (null != transform2)
			{
				return transform2.gameObject.GetComponent<ZoneDescriptor>();
			}
		}
		return null;
	}

	// Token: 0x06002EEB RID: 12011 RVA: 0x0010E5F4 File Offset: 0x0010C7F4
	private void Awake()
	{
		LevelDescriptor.current = this;
	}

	// Token: 0x06002EEC RID: 12012 RVA: 0x0010E5FC File Offset: 0x0010C7FC
	private void OnDestroy()
	{
		LevelDescriptor.current = null;
		this._createdZones = null;
		this._zonePositions = null;
		this.skybox = null;
	}

	// Token: 0x06002EED RID: 12013 RVA: 0x0010E61C File Offset: 0x0010C81C
	private void Start()
	{
		this._zonesTransform = base.transform.Find(ZoneHelper.ZonesRootName);
		if (GameState.Mgr != null && GameState.Mgr.GetCurrentLayoutInformation() != null)
		{
			LevelDescriptor.LayoutInformation currentLayoutInformation = GameState.Mgr.GetCurrentLayoutInformation();
			UnityEngine.Debug.Log("LevelDescriptor.Start called. Loading " + currentLayoutInformation.levelToLoad);
			if (this.masterLevel)
			{
				this.allZones = new List<LevelDescriptor.ZoneInfo>(currentLayoutInformation.zones);
			}
			else
			{
				LevelDescriptor.ZoneInfo[] zones = currentLayoutInformation.zones;
				if (zones.Length != this.allZones.Count)
				{
					DebugSystem.LogError("Mismatch in number of sockets in server response and level. Try saving the level and pushing to the server.");
				}
				for (int i = 0; i < this.allZones.Count; i++)
				{
					this.allZones[i].socketData = zones[i].socketData;
				}
			}
		}
		if (this.allZones != null && this.allZones.Count > 0)
		{
			this.PopulateZones(!this.masterLevel);
		}
	}

	// Token: 0x06002EEE RID: 12014 RVA: 0x0010E724 File Offset: 0x0010C924
	public ZoneDescriptor GetZoneForPosition(Vector3 position)
	{
		if (this._zonesTransform == null)
		{
			DebugSystem.LogWarning("Could not find zones under level descriptor. Tracking may not work correctly.");
			return null;
		}
		float x = Mathf.Floor(position.x / 64f) * 64f;
		float z = Mathf.Floor(position.z / 64f) * 64f;
		Vector3 vector = new Vector3(x, 0f, z);
		return (ZoneDescriptor)this._zonePositions[vector];
	}

	// Token: 0x06002EEF RID: 12015 RVA: 0x0010E7A4 File Offset: 0x0010C9A4
	public void PopulateZones(bool isEditorLevel = false)
	{
		this._createdZones = new List<ZoneDescriptor>();
		DynamicPointLightManager.Instance.Init();
		DynamicPointLightManager.Instance.Sim();
		this.PopulateZonesPlaying(isEditorLevel);
		EventManager.instance.Raise(new PopulateZonesPlayingEvent());
		Resources.UnloadUnusedAssets();
		this.SetupGroundShader();
	}

	// Token: 0x06002EF0 RID: 12016 RVA: 0x0010E7F4 File Offset: 0x0010C9F4
	private void PopulateZonesPlaying(bool isEditorLevel = false)
	{
		this.defaultLayerMat = null;
		if (UserData.SkipToZoneTester)
		{
			LevelDescriptor._strElement = "Neutral";
			string text = UserData.TestZoneSet;
			text = text.Substring(text.IndexOf("/") + 1);
			LevelDescriptor._zoneSet = (eZoneSet)((int)Enum.Parse(typeof(eZoneSet), text));
		}
		else if (Application.isPlaying && GameStateManager.Instance.IsInDungeon)
		{
			LevelDescriptor._zoneSet = GameStateManager.Instance.GetGameState<GameStateDungeon>().SocketData.ZoneSet;
			LevelDescriptor._strElement = GameStateManager.Instance.GetGameState<GameStateDungeon>().Dungeon.lightingProfile.ToString();
			DebugSystem.LogWarning("*** LIGHTING FROM DUNGEON: " + LevelDescriptor._strElement);
		}
		else
		{
			this.LightingProfileType = eLightingProfileType.Neutral;
			LevelDescriptor._zoneSet = this.LightingZoneSet;
			LevelDescriptor._strElement = this.LightingProfileType.ToString();
			DebugSystem.LogWarning("*** LIGHTING FROM LIGHTING PROFILE TYPE: " + LevelDescriptor._strElement);
		}
		EnvironmentModel model = EnvironmentCatalog.Instance.GetModel(LevelDescriptor._zoneSet.ToString());
		if (model != null)
		{
			DebugSystem.LogWarning("*** LIGHTING INFO: " + model.EnvironmentType.ToString() + " " + LevelDescriptor._strElement);
			this.LightingProfile = model.GetLightingModel(LevelDescriptor._strElement);
			this.LightingProfileName = Enum.GetName(typeof(eLightingProfileType), this.LightingProfile.LightingProfileType);
			if (this.LightingProfile != null)
			{
				LightingUtils.SetLightingProfile(this.LightingProfile, false, true, null, null, false);
			}
		}
		UserData.SkipToZoneTester = false;
		UserData.TestZoneSet = string.Empty;
		UserData.SerializePrefs();
		Transform transform = base.transform.Find(ZoneHelper.ZonesRootName);
		if (transform == null)
		{
			DebugSystem.LogError("Zones gameObject not found under Level Root!");
			return;
		}
		for (int i = 0; i < this.allZones.Count; i++)
		{
			ZoneDescriptor zonePrefab = this.allZones[i].ZonePrefab;
			if (zonePrefab == null)
			{
				UnityEngine.Debug.LogWarning("PopulateZonesPlaying: null ZoneDescriptor found!");
			}
			else
			{
				this.useAssetBundleOverride = zonePrefab.useZoneSetOverride;
				if (this.useAssetBundleOverride)
				{
					this.overrideZoneSet = zonePrefab.overrideZoneSet;
				}
				Material[] sharedMaterials = zonePrefab.sharedMaterials;
				if (sharedMaterials != null)
				{
					this.AssignAtlasTextures(sharedMaterials, null);
				}
				LevelDescriptor.ZoneInfo zoneInfo = this.allZones[i];
				if (zoneInfo != null && !(zoneInfo.ZonePrefab == null))
				{
					if (!zoneInfo.ZonePrefab.isSetDressing || !model.disableSetDressing)
					{
						if (zoneInfo.ZonePrefab.isSetDressing && global::PerformanceManager.Instance.GetGlobalMaximumLOD() <= 300)
						{
							string path = string.Concat(new object[]
							{
								"Bundles/Environment/",
								EnvironmentExtensions.EnvironmentLocations[LevelDescriptor._zoneSet],
								"/",
								LevelDescriptor._zoneSet.ToString(),
								"_Set_Low"
							});
							GameObject gameObject = FusionLoader.Load(path, eFileExtension.PREFAB) as GameObject;
							zoneInfo.ZonePrefab = gameObject.GetComponent<ZoneDescriptor>();
						}
						ZoneDescriptor zoneDescriptor = UnityEngine.Object.Instantiate<ZoneDescriptor>(zoneInfo.ZonePrefab);
						if (zoneDescriptor == null)
						{
							UnityEngine.Debug.LogError("Error loading zone: " + zoneInfo.ZonePrefab.name);
						}
						else
						{
							this._createdZones.Add(zoneDescriptor);
							zoneDescriptor.transform.position = zoneInfo.position;
							zoneDescriptor.transform.rotation = Quaternion.Euler(zoneInfo.rotation);
							zoneDescriptor.gameObject.name = zoneInfo.ZonePrefab.name;
							zoneDescriptor.transform.parent = transform;
							if (Application.isPlaying)
							{
								this.PopulateSpawners(zoneDescriptor, zoneInfo);
							}
							this._zonePositions[zoneDescriptor.transform.position] = zoneDescriptor;
							Transform transform2 = zoneDescriptor.transform.Find("Geometry");
							int num = LayerMask.NameToLayer("Default");
							Renderer[] componentsInChildren = transform2.GetComponentsInChildren<Renderer>(true);
							foreach (Renderer renderer in componentsInChildren)
							{
								if (renderer.gameObject.layer == num)
								{
									this.AssignNoLightMaterial(renderer.gameObject);
								}
							}
							zoneDescriptor.RestoreLightmapOffsetData();
							StaticBatchingUtility.Combine(transform2.gameObject);
						}
					}
				}
			}
		}
		this.RestoreLightmapData();
		if (this.LightingProfile.useSkybox)
		{
			this.skybox = this.InstantiateSkybox(this.LightingProfile.SkyboxObjectName);
			if (this.skybox != null)
			{
				this.skybox.transform.parent = transform.transform;
			}
		}
		for (int k = 0; k < this.allZones.Count; k++)
		{
			this.allZones[k].ClearGameplayZonePrefab();
		}
	}

	// Token: 0x06002EF1 RID: 12017 RVA: 0x0010ED14 File Offset: 0x0010CF14
	public void AssignAtlasTextures(Material[] materials, LightingProfileModel lightingModel = null)
	{
		foreach (Material material in materials)
		{
			if (material == null)
			{
				DebugSystem.LogError("[LevelDescriptor] Null material found in zone descriptor's sharedMaterials");
			}
			else
			{
				string name = material.name;
				material.SetTexture("_MainTex", this.GetAtlasTexture(name, "_MainTex", true));
				if (material.HasProperty("_SpecMap"))
				{
					try
					{
						material.SetTexture("_SpecMap", this.GetAtlasTexture(name, "_SpecMap", global::PerformanceManager.SpecularReflectionsEnabled));
					}
					catch (Exception ex)
					{
						DebugSystem.LogError("[LevelDescriptor] Problem loading spec map " + ex.ToString());
					}
				}
				if (material.HasProperty("_BumpMap"))
				{
					try
					{
						material.SetTexture("_BumpMap", this.GetAtlasTexture(name, "_BumpMap", global::PerformanceManager.NormalMapsEnabled));
					}
					catch (Exception ex2)
					{
						DebugSystem.LogError("[LevelDescriptor] Problem loading bump map " + ex2.ToString());
					}
				}
			}
		}
	}

	// Token: 0x06002EF2 RID: 12018 RVA: 0x0010EE44 File Offset: 0x0010D044
	public GameObject InstantiateSkybox(string skyboxName)
	{
		string text = string.Format("Bundles/Environment/{0}Core/{1}", EnvironmentExtensions.EnvironmentLocations[LevelDescriptor._zoneSet], skyboxName);
		GameObject gameObject = FusionLoader.Load<GameObject>(text, eFileExtension.PREFAB);
		if (gameObject != null)
		{
			return UnityEngine.Object.Instantiate<GameObject>(gameObject);
		}
		UnityEngine.Debug.LogError(string.Format("LevelDescriptor: Unable to load Skybox object at path: {0}", text));
		return null;
	}

	// Token: 0x06002EF3 RID: 12019 RVA: 0x0010EEA0 File Offset: 0x0010D0A0
	public Texture2D GetAtlasTexture(string materialName, string targetProperty, bool performanceAllowed)
	{
		if (!performanceAllowed)
		{
			return null;
		}
		string text;
		if (this.LightingProfile.useAtlasOverride)
		{
			text = ((!string.IsNullOrEmpty(this.LightingProfile.atlasOverrideID)) ? string.Format("_{0}", this.LightingProfile.atlasOverrideID) : string.Empty);
		}
		else
		{
			text = string.Empty;
		}
		string text2;
		switch (targetProperty)
		{
		case "_MainTex":
			text2 = "-_MainTex-atlas0";
			goto IL_F6;
		case "_SpecMap":
			text2 = "-_SpecMap-atlas1";
			goto IL_F6;
		case "_BumpMap":
			text2 = "-_BumpMap-atlas2";
			goto IL_F6;
		}
		text2 = string.Empty;
		IL_F6:
		string path;
		if (this.useAssetBundleOverride)
		{
			path = string.Format("Bundles/Environment/{0}Core/{1}{2}{3}", new object[]
			{
				EnvironmentExtensions.EnvironmentLocations[this.overrideZoneSet],
				materialName,
				text2,
				text
			});
		}
		else
		{
			path = string.Format("Bundles/Environment/{0}Core/{1}{2}{3}", new object[]
			{
				EnvironmentExtensions.EnvironmentLocations[LevelDescriptor._zoneSet],
				materialName,
				text2,
				text
			});
		}
		return Assets.Load<Texture2D>(path);
	}

	// Token: 0x06002EF4 RID: 12020 RVA: 0x0010F024 File Offset: 0x0010D224
	public Texture2D GetLightmapTexture(string zoneName)
	{
		string path;
		if (this.useAssetBundleOverride)
		{
			path = string.Format("Bundles/Environment/{0}Lightmaps/{1}_Lightmap_{2}", EnvironmentExtensions.EnvironmentLocations[this.overrideZoneSet].ToString(), zoneName, "Neutral");
		}
		else if (!this.LightingProfile.bakeLightmaps)
		{
			path = string.Format("Bundles/Environment/{0}Lightmaps/{1}_Lightmap_{2}", EnvironmentExtensions.EnvironmentLocations[LevelDescriptor._zoneSet], zoneName, "Neutral");
		}
		else
		{
			path = string.Format("Bundles/Environment/{0}Lightmaps/{1}_Lightmap_{2}", EnvironmentExtensions.EnvironmentLocations[LevelDescriptor._zoneSet], zoneName, this.LightingProfileName);
		}
		return FusionLoader.Load<Texture2D>(path, eFileExtension.EXR);
	}

	// Token: 0x06002EF5 RID: 12021 RVA: 0x0010F0D4 File Offset: 0x0010D2D4
	public void DestroyZones()
	{
		foreach (ZoneDescriptor zoneDescriptor in this._createdZones)
		{
			UnityEngine.Object.Destroy(zoneDescriptor.gameObject);
		}
		if (this.skybox != null)
		{
			UnityEngine.Object.Destroy(this.skybox);
		}
		this.skybox = null;
		this._createdZones = new List<ZoneDescriptor>();
		this._zonePositions = new Hashtable();
	}

	// Token: 0x06002EF6 RID: 12022 RVA: 0x0010F178 File Offset: 0x0010D378
	public void RestoreLightmapData()
	{
		Hashtable hashtable = new Hashtable();
		int num = 0;
		foreach (ZoneDescriptor zoneDescriptor in this._createdZones)
		{
			Texture2D lightmapTexture = this.GetLightmapTexture(zoneDescriptor.name);
			if (lightmapTexture == null)
			{
				UnityEngine.Debug.LogError(string.Format("LevelDescriptor: Attempting to load lightmap for {0} lighting profile {1} but lightmap does not exist!.", zoneDescriptor.name, this.LightingProfileName));
			}
			else
			{
				int num2;
				if (hashtable.Contains(lightmapTexture))
				{
					num2 = (int)hashtable[lightmapTexture];
				}
				else
				{
					num2 = num;
					hashtable[lightmapTexture] = num2;
					num++;
				}
				Renderer[] componentsInChildren = zoneDescriptor.GetComponentsInChildren<Renderer>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (!componentsInChildren[i].gameObject.CompareTag("NoLightmap"))
					{
						componentsInChildren[i].lightmapIndex = num2;
					}
					else
					{
						componentsInChildren[i].lightmapIndex = 255;
					}
				}
				EIOHelper[] componentsInChildren2 = zoneDescriptor.GetComponentsInChildren<EIOHelper>(true);
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					Renderer[] componentsInChildren3 = componentsInChildren2[j].gameObject.GetComponentsInChildren<Renderer>(true);
					Renderer renderer = (componentsInChildren3 == null || componentsInChildren3.Length <= 0) ? null : componentsInChildren3[0];
					if (renderer == null)
					{
						UnityEngine.Debug.LogError(string.Format("LevelDescriptor: {0} gameObject has an EIO Helper with a Null renderer. This is a bug.", componentsInChildren2[j].gameObject.name));
					}
					else if (!componentsInChildren2[j].gameObject.CompareTag("NoLightmap"))
					{
						renderer.lightmapIndex = num2;
					}
					else
					{
						renderer.lightmapIndex = 255;
					}
				}
			}
		}
		LightmapData[] array = new LightmapData[hashtable.Count];
		foreach (object obj in hashtable)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			LightmapData lightmapData = new LightmapData();
			lightmapData.lightmapFar = (Texture2D)dictionaryEntry.Key;
			array[(int)dictionaryEntry.Value] = lightmapData;
		}
		LightmapSettings.lightmaps = array;
	}

	// Token: 0x06002EF7 RID: 12023 RVA: 0x0010F3FC File Offset: 0x0010D5FC
	private void AssignNoLightMaterial(GameObject obj)
	{
		if (this._fullSpecShader == null)
		{
			this._fullSpecShader = Shader.Find("Fusion/Environment/Environment - Spec");
		}
		Renderer component = obj.GetComponent<Renderer>();
		if (component.sharedMaterials != null && component.sharedMaterials.Length > 1)
		{
			for (int i = 0; i < component.sharedMaterials.Length; i++)
			{
				if (component.sharedMaterials[i].shader == this._fullSpecShader)
				{
					if (this.defaultLayerMat == null)
					{
						this.defaultLayerMat = new Material(component.sharedMaterials[i]);
						this.defaultLayerMat.name = "Default Layer Material";
						this.defaultLayerMat.shader = Shader.Find("Fusion/Environment/Environment - Spec - No Lights");
					}
					component.sharedMaterials[i] = this.defaultLayerMat;
				}
			}
		}
		else if (component.sharedMaterial != null && component.sharedMaterial.shader == this._fullSpecShader)
		{
			if (this.defaultLayerMat == null)
			{
				this.defaultLayerMat = new Material(component.sharedMaterial);
				this.defaultLayerMat.name = "Default Layer Material";
				this.defaultLayerMat.shader = Shader.Find("Fusion/Environment/Environment - Spec - No Lights");
			}
			component.sharedMaterial = this.defaultLayerMat;
		}
	}

	// Token: 0x06002EF8 RID: 12024 RVA: 0x0010F55C File Offset: 0x0010D75C
	private void PopulateSpawners(ZoneDescriptor zoneDescriptor, LevelDescriptor.ZoneInfo zoneInfo)
	{
		SocketData socketData = zoneInfo.socketData;
		if (zoneInfo == null)
		{
			return;
		}
		if (socketData == null)
		{
			return;
		}
		try
		{
			InteractionSetGroupComponent componentInChildren = zoneDescriptor.GetComponentInChildren<InteractionSetGroupComponent>();
			InteractionSetComponent interactionSetComponent = zoneDescriptor.FindIndexedComponent<InteractionSetComponent>(socketData.InteractionSetIndex);
			if (componentInChildren == null || interactionSetComponent == null)
			{
				if (!(componentInChildren != null) || componentInChildren.transform.childCount != 0)
				{
					DebugSystem.LogError("Missing Interaction Set or Interaction Set Group Component on zone: " + zoneDescriptor.gameObject.name);
				}
			}
			else
			{
				componentInChildren.SetInteractionSet(interactionSetComponent);
				foreach (SocketData.SpawnerData spawnerData in socketData.Spawners)
				{
					SpawnerComponent spawnerComponent = zoneDescriptor.FindIndexedComponent<SpawnerComponent>(spawnerData.SpawnerIndex);
					ServerSpawning serverSpawning = new ServerSpawning();
					serverSpawning.LoadFromServer(spawnerData);
					spawnerComponent.SpawningLogic = serverSpawning;
				}
				foreach (SocketData.LootableData lootableData in socketData.Lootables)
				{
					TreasureDropComponent treasureDropComponent = zoneDescriptor.FindIndexedComponent<TreasureDropComponent>(lootableData.LootableIndex);
					treasureDropComponent.PredeterminedDrops = lootableData.GetDropsForPlayer(Hub.Instance.LoginManager.LocalUserId.ToString());
					treasureDropComponent.Preload();
				}
			}
		}
		catch (Exception ex)
		{
			DebugSystem.LogError("Exception in Populating Spawners: " + ex);
			DebugSystem.LogError("Stacktrace: " + ex.StackTrace);
			DebugSystem.LogError("Server data may be out of sync. Please push ZoneCatalog to Dev server.");
		}
	}

	// Token: 0x06002EF9 RID: 12025 RVA: 0x0010F74C File Offset: 0x0010D94C
	public void SetupGroundShader()
	{
		string text = (!this.LightingProfile.usePlanarReflections || !global::PerformanceManager.PlanarReflectionsEnabled) ? "Bundles/Environment/EnvironmentCore/Shaders/Unlit/Environment - Specular + Shadows" : "Bundles/Environment/EnvironmentCore/Shaders/Unlit/Environment - Ground";
		Shader shader = Assets.Load<Shader>(text);
		if (shader == null)
		{
			DebugSystem.LogError("[LevelDescriptor] Can't find ground shader in bundles: " + text);
			return;
		}
		Material material = null;
		GameObject[] array = GameUtils.FindGameObjectsWithLayer(LayerMask.NameToLayer("Ground"));
		for (int i = 0; i < array.Length; i++)
		{
			Renderer component = array[i].GetComponent<Renderer>();
			if (component != null)
			{
				component.shadowCastingMode = ShadowCastingMode.Off;
				if (material == null)
				{
					material = new Material(component.sharedMaterial);
					material.shader = shader;
				}
				component.sharedMaterial = material;
			}
		}
	}

	// Token: 0x040037A9 RID: 14249
	private const string _bundlesPrefix = "Bundles/Environment/";

	// Token: 0x040037AA RID: 14250
	private const string cubemapShader = "Bundles/Environment/EnvironmentCore/Shaders/Unlit/Environment - Specular + Shadows";

	// Token: 0x040037AB RID: 14251
	private const string planarShader = "Bundles/Environment/EnvironmentCore/Shaders/Unlit/Environment - Ground";

	// Token: 0x040037AC RID: 14252
	private Transform _zonesTransform;

	// Token: 0x040037AD RID: 14253
	private Hashtable _zonePositions = new Hashtable();

	// Token: 0x040037AE RID: 14254
	private Material defaultLayerMat;

	// Token: 0x040037AF RID: 14255
	[HideInInspector]
	public string LightingProfileName;

	// Token: 0x040037B0 RID: 14256
	[HideInInspector]
	public eLightingProfileType LightingProfileType;

	// Token: 0x040037B1 RID: 14257
	[HideInInspector]
	private bool useAssetBundleOverride;

	// Token: 0x040037B2 RID: 14258
	[HideInInspector]
	private eZoneSet overrideZoneSet;

	// Token: 0x040037B3 RID: 14259
	public eZoneSet LightingZoneSet = eZoneSet.Overworld;

	// Token: 0x040037B4 RID: 14260
	private List<ZoneDescriptor> _createdZones;

	// Token: 0x040037B5 RID: 14261
	private Shader _fullSpecShader;

	// Token: 0x040037B6 RID: 14262
	private GameObject skybox;

	// Token: 0x040037B7 RID: 14263
	public bool masterLevel;

	// Token: 0x040037B8 RID: 14264
	public string displayName;

	// Token: 0x040037B9 RID: 14265
	[HideInInspector]
	public List<LevelDescriptor.ZoneInfo> allZones;

	// Token: 0x040037BA RID: 14266
	private static eZoneSet _zoneSet;

	// Token: 0x040037BB RID: 14267
	private static string _strElement;

	// Token: 0x020005C0 RID: 1472
	[System.Serializable]
	public class ZoneInfo
	{
		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002EFB RID: 12027 RVA: 0x0010F824 File Offset: 0x0010DA24
		// (set) Token: 0x06002EFC RID: 12028 RVA: 0x0010F890 File Offset: 0x0010DA90
		public ZoneDescriptor ZonePrefab
		{
			get
			{
				if (this.gameplayZoneDescriptor != null)
				{
					return this.gameplayZoneDescriptor;
				}
				if (this.zonePrefabRef == null)
				{
					return null;
				}
				GameObject gameObject = this.zonePrefabRef.Value as GameObject;
				if (gameObject != null)
				{
					ZoneDescriptor component = gameObject.GetComponent<ZoneDescriptor>();
					if (Application.isPlaying)
					{
						this.gameplayZoneDescriptor = component;
					}
					return component;
				}
				return null;
			}
			set
			{
				this.gameplayZoneDescriptor = value;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002EFD RID: 12029 RVA: 0x0010F89C File Offset: 0x0010DA9C
		// (set) Token: 0x06002EFE RID: 12030 RVA: 0x0010F8A4 File Offset: 0x0010DAA4
		public ZoneSocket parentSocket
		{
			get
			{
				return this._parentSocket;
			}
			set
			{
				this._parentSocket = value;
			}
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x0010F8B0 File Offset: 0x0010DAB0
		public void ClearGameplayZonePrefab()
		{
			this.gameplayZoneDescriptor = null;
		}

		// Token: 0x040037BF RID: 14271
		public Vector3 position;

		// Token: 0x040037C0 RID: 14272
		public Vector3 rotation;

		// Token: 0x040037C1 RID: 14273
		public ResourcesReference zonePrefabRef;

		// Token: 0x040037C2 RID: 14274
		public bool ignoreRotationOnMap;

		// Token: 0x040037C3 RID: 14275
		public string overrideMapTile;

		// Token: 0x040037C4 RID: 14276
		private ZoneDescriptor gameplayZoneDescriptor;

		// Token: 0x040037C5 RID: 14277
		public SocketData socketData;

		// Token: 0x040037C6 RID: 14278
		private ZoneSocket _parentSocket;
	}

	// Token: 0x020005C1 RID: 1473
	public class LayoutInformation
	{
		// Token: 0x06002F00 RID: 12032 RVA: 0x0010F8BC File Offset: 0x0010DABC
		public LayoutInformation(string levelToLoad, LevelDescriptor.ZoneInfo[] zones)
		{
			this.levelToLoad = levelToLoad;
			this.zones = zones;
		}

		// Token: 0x040037C7 RID: 14279
		public string levelToLoad;

		// Token: 0x040037C8 RID: 14280
		public LevelDescriptor.ZoneInfo[] zones;
	}
}
