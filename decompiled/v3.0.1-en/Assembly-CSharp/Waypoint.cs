using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005DD RID: 1501
[ExecuteInEditMode]
public class Waypoint : InteractableComponent
{
	// Token: 0x14000077 RID: 119
	// (add) Token: 0x06002F66 RID: 12134 RVA: 0x00111250 File Offset: 0x0010F450
	// (remove) Token: 0x06002F67 RID: 12135 RVA: 0x00111268 File Offset: 0x0010F468
	public static event Action<int, int, Vector3> FastTravelEvent;

	// Token: 0x170006CD RID: 1741
	// (get) Token: 0x06002F68 RID: 12136 RVA: 0x00111280 File Offset: 0x0010F480
	public string DisplayName
	{
		get
		{
			this.CacheModel();
			if (null != this._model)
			{
				return this._model.displayName;
			}
			return string.Empty;
		}
	}

	// Token: 0x170006CE RID: 1742
	// (get) Token: 0x06002F69 RID: 12137 RVA: 0x001112B8 File Offset: 0x0010F4B8
	public string InternalName
	{
		get
		{
			this.CacheModel();
			if (null != this._model)
			{
				return this._model.internalName;
			}
			return string.Empty;
		}
	}

	// Token: 0x170006CF RID: 1743
	// (get) Token: 0x06002F6A RID: 12138 RVA: 0x001112F0 File Offset: 0x0010F4F0
	public Vector3 SpawnPosition
	{
		get
		{
			return base.transform.position + new Vector3(-1f, 0f, -1f);
		}
	}

	// Token: 0x170006D0 RID: 1744
	// (get) Token: 0x06002F6B RID: 12139 RVA: 0x00111324 File Offset: 0x0010F524
	public Quaternion SpawnRotation
	{
		get
		{
			return base.transform.rotation;
		}
	}

	// Token: 0x06002F6C RID: 12140 RVA: 0x00111334 File Offset: 0x0010F534
	public override void Interact(GameObject player)
	{
		if (!PlayerManager.IsLocalPlayer(player) || UIWindowingSystem.Instance.IsUIBlockingScreen)
		{
			return;
		}
		GameStateOverworld.PostBIReachPOI("waypoint_" + this.InternalName);
	}

	// Token: 0x06002F6D RID: 12141 RVA: 0x00111374 File Offset: 0x0010F574
	public override void Awake()
	{
		base.Awake();
		if (Application.isPlaying)
		{
			Waypoint.sWaypoints.Add(this);
			this.CreateVisuals();
			if (CharacterManager.Instance.CurrentCharacter == null)
			{
				return;
			}
			if (GameStateManager.Instance.State != eGameState.Overworld)
			{
				return;
			}
			this.CacheModel();
			if (null == this._model)
			{
				DebugSystem.LogError("Waypoint.Awake() : Waypoint does not reference WaypointModel");
				return;
			}
			int id = GameStateManager.Instance.GetGameState<GameStateOverworld>().Region.GetId();
			if (null == this._model.region || id != this._model.region.GetId())
			{
				DebugSystem.LogError("Waypoint.Awake() : WaypointModel references the incorrect region");
				return;
			}
			if (CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.WaypointIsDiscovered(id, this.waypointID))
			{
				this.ActivateVFX();
			}
		}
	}

	// Token: 0x06002F6E RID: 12142 RVA: 0x00111458 File Offset: 0x0010F658
	private void OnDestroy()
	{
		if (Application.isPlaying)
		{
			this.DestroyVisuals();
			Waypoint.sWaypoints.Remove(this);
		}
	}

	// Token: 0x06002F6F RID: 12143 RVA: 0x00111478 File Offset: 0x0010F678
	public void OnDiscover()
	{
		string localizedString = GlobalStringData.GetLocalizedString("ID_UI_WAYPOINT_DISCOVERED", true);
		GeneralBarkLogic.CreateLevelBarkLocalized(string.Format(localizedString, GlobalStringData.GetLocalizedString(this.DisplayName, true)), 0f);
		this.ActivateVFX();
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_OW_PortalAppear, true);
	}

	// Token: 0x06002F70 RID: 12144 RVA: 0x001114C0 File Offset: 0x0010F6C0
	public void CacheModel()
	{
		if (null == this._model)
		{
			this._model = WaypointCatalog.Instance.GetModel(this.waypointID);
		}
	}

	// Token: 0x06002F71 RID: 12145 RVA: 0x001114EC File Offset: 0x0010F6EC
	public static void FastTravelTo(int regionID, int waypointID)
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject == null)
		{
			return;
		}
		GameStateOverworld gameState = GameStateManager.Instance.GetGameState<GameStateOverworld>();
		if (gameState != null && gameState.Region.GetId() == regionID)
		{
			Waypoint waypoint = Waypoint.FindWaypoint(waypointID);
			if (waypoint == null)
			{
				DebugSystem.LogError("Cannot travel to waypoint " + waypointID);
				return;
			}
			CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.UseWaypoint(regionID, waypointID);
			CharacterManager.Instance.SaveProperties(CharacterManager.Instance.CurrentCharacter, false);
			gameObject.transform.position = waypoint.SpawnPosition;
			gameObject.transform.rotation = waypoint.SpawnRotation;
			GameObject pixie = gameObject.GetComponent<PlayerController>().Pixie;
			if (pixie != null)
			{
				pixie.transform.position = waypoint.SpawnPosition;
			}
			Waypoint.SendFastTravelEvent(regionID, waypointID, Vector3.zero);
		}
		else
		{
			OverworldRegionModel model = OverworldRegionCatalog.Instance.GetModel(regionID);
			if (model == null)
			{
				DebugSystem.LogError("Cannot travel to overworld " + regionID);
				return;
			}
			CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.UseWaypoint(regionID, waypointID);
			CharacterManager.Instance.SaveProperties(CharacterManager.Instance.CurrentCharacter, false);
			Waypoint.SendFastTravelEvent(regionID, waypointID, Vector3.zero);
			GameStateManager.ToOverworld(false, model, waypointID, null, null);
			GameStateOverworld.PostBIChangeRegion("region_" + model.internalName);
		}
		WaypointModel model2 = WaypointCatalog.Instance.GetModel(waypointID);
		if (model2 != null)
		{
			GameStateOverworld.PostBIUseWaypoint("waypoint_" + model2.internalName);
		}
	}

	// Token: 0x06002F72 RID: 12146 RVA: 0x001116A0 File Offset: 0x0010F8A0
	public static void SendFastTravelEvent(int regionID, int waypointID, Vector3 location)
	{
		if (Waypoint.FastTravelEvent != null)
		{
			Waypoint.FastTravelEvent(regionID, waypointID, Vector3.zero);
		}
		EventManager.instance.Raise(new FastTravelEvent(regionID, waypointID, location));
	}

	// Token: 0x06002F73 RID: 12147 RVA: 0x001116DC File Offset: 0x0010F8DC
	public static Waypoint FindWaypoint(int waypointID)
	{
		foreach (Waypoint waypoint in Waypoint.sWaypoints)
		{
			if (waypoint.waypointID == waypointID)
			{
				return waypoint;
			}
		}
		return null;
	}

	// Token: 0x06002F74 RID: 12148 RVA: 0x00111750 File Offset: 0x0010F950
	public void CreateVisuals()
	{
		GameObject gameObject = this.visualPrefabRef.Value as GameObject;
		if (null != gameObject)
		{
			this._visualsMeshInst = UnityEngine.Object.Instantiate<GameObject>(gameObject);
			this._visualsMeshInst.transform.position = base.gameObject.transform.position;
			this._visualsMeshInst.transform.rotation = base.gameObject.transform.rotation;
			this._visualsMeshInst.transform.parent = base.gameObject.transform;
			this._visualsMeshInst.transform.localPosition = Vector3.zero;
		}
		GameObject gameObject2 = this.vfxPrefabRef.Value as GameObject;
		if (null != gameObject2)
		{
			this._discoveryVFX = UnityEngine.Object.Instantiate<GameObject>(gameObject2);
			this._discoveryVFX.transform.position = base.gameObject.transform.position;
			this._discoveryVFX.transform.rotation = base.gameObject.transform.rotation;
			this._discoveryVFX.transform.parent = base.gameObject.transform;
			this._discoveryVFX.transform.localPosition = Vector3.zero;
			this._discoveryVFX.SetActive(false);
		}
	}

	// Token: 0x06002F75 RID: 12149 RVA: 0x0011189C File Offset: 0x0010FA9C
	public void DestroyVisuals()
	{
		if (null != this._visualsMeshInst)
		{
			UnityEngine.Object.Destroy(this._visualsMeshInst);
			this._visualsMeshInst = null;
		}
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x001118C4 File Offset: 0x0010FAC4
	private void ActivateVFX()
	{
		if (this._discoveryVFX != null)
		{
			this._discoveryVFX.SetActive(true);
		}
	}

	// Token: 0x04003863 RID: 14435
	public const int InvalidWaypointID = -1;

	// Token: 0x04003864 RID: 14436
	public int waypointID = -1;

	// Token: 0x04003865 RID: 14437
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference visualPrefabRef;

	// Token: 0x04003866 RID: 14438
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference vfxPrefabRef;

	// Token: 0x04003867 RID: 14439
	private GameObject _discoveryVFX;

	// Token: 0x04003868 RID: 14440
	private WaypointModel _model;

	// Token: 0x04003869 RID: 14441
	private GameObject _visualsMeshInst;

	// Token: 0x0400386A RID: 14442
	private static List<Waypoint> sWaypoints = new List<Waypoint>();
}
