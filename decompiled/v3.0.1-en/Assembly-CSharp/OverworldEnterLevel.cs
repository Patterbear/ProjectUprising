using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005CF RID: 1487
public class OverworldEnterLevel : InteractableComponent
{
	// Token: 0x170006C8 RID: 1736
	// (get) Token: 0x06002F2A RID: 12074 RVA: 0x00110884 File Offset: 0x0010EA84
	private string _displayName
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x170006C9 RID: 1737
	// (get) Token: 0x06002F2B RID: 12075 RVA: 0x0011088C File Offset: 0x0010EA8C
	public int POIID
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x170006CA RID: 1738
	// (get) Token: 0x06002F2C RID: 12076 RVA: 0x00110890 File Offset: 0x0010EA90
	public string DisplayName
	{
		get
		{
			return this._displayName;
		}
	}

	// Token: 0x170006CB RID: 1739
	// (get) Token: 0x06002F2D RID: 12077 RVA: 0x00110898 File Offset: 0x0010EA98
	// (set) Token: 0x06002F2E RID: 12078 RVA: 0x001108A0 File Offset: 0x0010EAA0
	public bool IsTown { get; private set; }

	// Token: 0x06002F2F RID: 12079 RVA: 0x001108AC File Offset: 0x0010EAAC
	public override void Awake()
	{
		base.Awake();
		this._discoveryPrefab = (GameObject)FusionLoader.Load("Bundles/VFX/FX_Environment/FX_POI_OW_Low_activate", eFileExtension.PREFAB);
	}

	// Token: 0x06002F30 RID: 12080 RVA: 0x001108CC File Offset: 0x0010EACC
	private void OnDestroy()
	{
		if (this._discoveryPrefab != null)
		{
			Assets.Unload(this._discoveryPrefab);
			this._discoveryPrefab = null;
		}
	}

	// Token: 0x06002F31 RID: 12081 RVA: 0x00110900 File Offset: 0x0010EB00
	public IEnumerator ShowDiscoveryFX()
	{
		if (this._discoveryPrefab == null)
		{
			yield break;
		}
		GameObject vfx = UnityEngine.Object.Instantiate<GameObject>(this._discoveryPrefab);
		vfx.transform.parent = base.transform;
		vfx.transform.localPosition = Vector3.zero;
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_OW_POI, true);
		yield return new WaitForSeconds(2f);
		UnityEngine.Object.Destroy(vfx);
		Assets.Unload(this._discoveryPrefab);
		this._discoveryPrefab = null;
		yield break;
	}

	// Token: 0x06002F32 RID: 12082 RVA: 0x0011091C File Offset: 0x0010EB1C
	private void OnEnable()
	{
		this.DeactivatePOI();
		this.IsTown = false;
		if (base.transform.Find("HUDAnchor") == null)
		{
			GameObject gameObject = new GameObject("HUDAnchor");
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = Vector3.zero;
		}
		base.GetComponent<InteractableStatsComponent>().ShouldOutline = false;
	}

	// Token: 0x06002F33 RID: 12083 RVA: 0x0011098C File Offset: 0x0010EB8C
	public override void Interact(GameObject player)
	{
		QuestGiver questGiver = StoryDataInterface.FindQuestGiverData(base.gameObject);
		if (null != questGiver)
		{
			GameStateOverworld.PostBIReachPOI(questGiver.Id);
			base.Interact(player);
			return;
		}
		if (!global::PlayerManager.IsLocalPlayer(player) || UIWindowingSystem.Instance.IsUIBlockingScreen)
		{
			return;
		}
		DungeonModel model = DungeonCatalog.Instance.GetModel(this.dungeonId);
		if (model != null)
		{
			GameStateOverworld.PostBIReachPOI(model.GetName());
			GameStateManager.ToDungeon(model, false);
		}
		else
		{
			DebugSystem.LogError("No dungeon found for this POI with id: " + this.dungeonId);
		}
	}

	// Token: 0x06002F34 RID: 12084 RVA: 0x00110A30 File Offset: 0x0010EC30
	private void DeactivatePOI()
	{
		if (base.gameObject.activeSelf && !this.HaveQuestPreRequisitesBeenMet())
		{
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002F35 RID: 12085 RVA: 0x00110A68 File Offset: 0x0010EC68
	private bool HaveQuestPreRequisitesBeenMet()
	{
		return true;
	}

	// Token: 0x04003838 RID: 14392
	private const string kDiscoveryVFXPrefabName = "Bundles/VFX/FX_Environment/FX_POI_OW_Low_activate";

	// Token: 0x04003839 RID: 14393
	[HideInInspector]
	public string levelName;

	// Token: 0x0400383A RID: 14394
	public string spawnAtGameObject;

	// Token: 0x0400383B RID: 14395
	public int testValue;

	// Token: 0x0400383C RID: 14396
	[HideInInspector]
	public int dungeonId;

	// Token: 0x0400383D RID: 14397
	public GameObject successResetPoint;

	// Token: 0x0400383E RID: 14398
	public GameObject failureResetPoint;

	// Token: 0x0400383F RID: 14399
	public bool hideDisplayName;

	// Token: 0x04003840 RID: 14400
	[HideInInspector]
	public int questCompletionRequiredID = -1;

	// Token: 0x04003841 RID: 14401
	[HideInInspector]
	public int questObjectiveCompletionRequiredID = -1;

	// Token: 0x04003842 RID: 14402
	private GameObject _discoveryPrefab;

	// Token: 0x04003843 RID: 14403
	private static ScenesList _scenesList;
}
