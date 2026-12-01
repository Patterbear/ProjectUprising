using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000566 RID: 1382
[GameState(eGameState.Overworld)]
public class GameStateOverworld : GameState
{
	// Token: 0x1700061A RID: 1562
	// (get) Token: 0x06002C56 RID: 11350 RVA: 0x00101804 File Offset: 0x000FFA04
	// (set) Token: 0x06002C57 RID: 11351 RVA: 0x0010180C File Offset: 0x000FFA0C
	public DungeonModel PreviousDungeon { get; set; }

	// Token: 0x1700061B RID: 1563
	// (get) Token: 0x06002C58 RID: 11352 RVA: 0x00101818 File Offset: 0x000FFA18
	// (set) Token: 0x06002C59 RID: 11353 RVA: 0x00101820 File Offset: 0x000FFA20
	public bool WasPreviousDungeonCompleted { get; set; }

	// Token: 0x1700061C RID: 1564
	// (get) Token: 0x06002C5A RID: 11354 RVA: 0x0010182C File Offset: 0x000FFA2C
	// (set) Token: 0x06002C5B RID: 11355 RVA: 0x00101834 File Offset: 0x000FFA34
	public static bool IsInitialVisit
	{
		get
		{
			return GameStateOverworld._isInitialVisit;
		}
		set
		{
			GameStateOverworld._isInitialVisit = value;
		}
	}

	// Token: 0x1700061D RID: 1565
	// (get) Token: 0x06002C5C RID: 11356 RVA: 0x0010183C File Offset: 0x000FFA3C
	// (set) Token: 0x06002C5D RID: 11357 RVA: 0x00101844 File Offset: 0x000FFA44
	public int SpawnAtWaypoint { get; set; }

	// Token: 0x1700061E RID: 1566
	// (get) Token: 0x06002C5E RID: 11358 RVA: 0x00101850 File Offset: 0x000FFA50
	// (set) Token: 0x06002C5F RID: 11359 RVA: 0x00101858 File Offset: 0x000FFA58
	public bool DoneShowingStartingUI { get; private set; }

	// Token: 0x1700061F RID: 1567
	// (get) Token: 0x06002C60 RID: 11360 RVA: 0x00101864 File Offset: 0x000FFA64
	// (set) Token: 0x06002C61 RID: 11361 RVA: 0x0010186C File Offset: 0x000FFA6C
	public OverworldRegionModel Region { get; set; }

	// Token: 0x17000620 RID: 1568
	// (get) Token: 0x06002C62 RID: 11362 RVA: 0x00101878 File Offset: 0x000FFA78
	// (set) Token: 0x06002C63 RID: 11363 RVA: 0x00101880 File Offset: 0x000FFA80
	public POILocator? TravelTarget { get; set; }

	// Token: 0x17000621 RID: 1569
	// (get) Token: 0x06002C64 RID: 11364 RVA: 0x0010188C File Offset: 0x000FFA8C
	// (set) Token: 0x06002C65 RID: 11365 RVA: 0x00101894 File Offset: 0x000FFA94
	public FusionStarSystem MapStarSystem { get; set; }

	// Token: 0x17000622 RID: 1570
	// (get) Token: 0x06002C66 RID: 11366 RVA: 0x001018A0 File Offset: 0x000FFAA0
	// (set) Token: 0x06002C67 RID: 11367 RVA: 0x001018A8 File Offset: 0x000FFAA8
	private FactionMonitor FactionMonitor { get; set; }

	// Token: 0x06002C68 RID: 11368 RVA: 0x001018B4 File Offset: 0x000FFAB4
	public override IEnumerator Start(eGameState oldStateEnum, System.Action onReady)
	{
		this.DoneShowingStartingUI = false;
		bool canContinue = false;
		this.ShowLoadingScreen(delegate
		{
			canContinue = true;
		});
		while (!canContinue)
		{
			yield return null;
		}
		onReady();
		yield return this.LoadLevel("Empty");
		yield return new WaitForEndOfFrame();
		AudioHierarchyHelper.Instance.Reload(true, true, global::PerformanceManager.ObjectManagerPolicy == ObjectManager.ePolicy.SaveMemory || Assets.RequiresUnloadAssets());
		UIHierarchyHelper.Instance.Reload(true, true, global::PerformanceManager.ObjectManagerPolicy == ObjectManager.ePolicy.SaveMemory || Assets.RequiresUnloadAssets());
		this.DetermineRegion();
		bool needsCharacterUpdate = oldStateEnum != eGameState.CharacterSelector && oldStateEnum != eGameState.Login;
		if (CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.overworldRegionID != this.Region.GetId())
		{
			needsCharacterUpdate = true;
			CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.ChangeOverworldRegion(this.Region);
		}
		bool needsFTEQuestRefresh = false;
		if (StoryLogQuery.HasFTEPrereqQuestsToStart())
		{
			needsCharacterUpdate = true;
			needsFTEQuestRefresh = true;
		}
		bool waitForCharacterOpen = false;
		if (needsCharacterUpdate)
		{
			waitForCharacterOpen = true;
			CharacterManager charManager = CharacterManager.Instance;
			charManager.UpdateCharacter(charManager.CurrentCharacter, false, delegate(eResponseCode response)
			{
				if (needsFTEQuestRefresh)
				{
					StoryTaskMonitor.Instance.StartCheckFTEQuestLines();
				}
				waitForCharacterOpen = false;
				if (response != eResponseCode.Success)
				{
					UnityEngine.Debug.LogError("Failed to update character: " + response);
				}
			}, true, false);
		}
		while (needsFTEQuestRefresh && waitForCharacterOpen)
		{
			yield return null;
		}
		yield return this.LoadLevel(this.Region.sceneName);
		yield return new WaitForEndOfFrame();
		while (!needsFTEQuestRefresh && waitForCharacterOpen)
		{
			yield return null;
		}
		GameStateManager.ToGachaMachineEvent += this.GoToGachaMachine;
		GameStateManager.ToDungeonEvent += this.GoToDungeon;
		GameStateManager.ToOverworldEvent += this.GoToOverworld;
		GameStateManager.ToCharacterSelectEvent += this.GoToCharacterSelect;
		if (!LootListReader.Instance.IsLoaded)
		{
			LootListReader.FetchLootLists(delegate(string error)
			{
			});
		}
		SectorMapHelper.RegisterForToastEvents();
		ObjectManager.instance.Preload("Bundles/VFX/FX_QuestMarker", string.Empty);
		ObjectManager.instance.Preload("UIPrefabs/GlobalUI_Elements/UI_ObjectText", string.Empty);
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(GameState.ShowAndroidQuitDialog), true);
		OverworldEnterLevel[] overworldEnterLevelMarkers = UnityEngine.Object.FindObjectsOfType(typeof(OverworldEnterLevel)) as OverworldEnterLevel[];
		Coroutines.Run(this.CalculatePlayerSpawnPositionAndOrientation(overworldEnterLevelMarkers));
		while (!this._isValidSpawnPosition)
		{
			yield return null;
		}
		AudioHierarchyHelper.Instance.Reload(false, false, false);
		UIHierarchyHelper.Instance.Reload(false, false, false);
		yield return Coroutines.Run(this.InitializeScene());
		bool waitForServer = this.StartSocialSpaceLayeringSystem();
		global::QuestManager.Instance().displayMarkerMonitor.LoadAndDisplayMarkers(overworldEnterLevelMarkers);
		GameStore.Instance.OnEnter();
		ConditionalConversationMonitor.Instance.OnEnter();
		DynamicEventManager eventManager = Hub.Instance.GetManager<DynamicEventManager>();
		eventManager.AddEventsFetchCallback(new EB.Action<DynamicEventData>(this.OnEventsFetch));
		eventManager.FetchEvents();
		GuildUIController.SubscribeToNotifications();
		AudioListener.volume = ((!UserData.AudioEnabled) ? 0f : 1f);
		while (waitForCharacterOpen || !OpportunitySpawnerComponent.AreAllOpportunitySpawnersReadyToSpawn())
		{
			yield return null;
		}
		OpportunitySpawnerComponent.InitialSpawnAll();
		GameStateManager.Instance.StartCoroutine(this.ShowStartingUI());
		EventManager.instance.Raise(new LevelStartEvent());
		GameStateOverworld.PostBIEnterOverworld();
		GameUtils.LeaveCrittercismBreadcrumb("Entered overworld: " + this.Region.GetId().ToString());
		yield return null;
		if (OpportunityController.Instance.HasNewImperialOpportunity)
		{
			this.MapStarSystem = null;
		}
		SectorMapBaseUIController<FusionSector>.Preload(this.MapStarSystem);
		if (this.MapStarSystem != null)
		{
			yield return GameStateManager.Instance.StartCoroutine(SectorMapBaseUIController<FusionSector>.WaitForStarSystemLoad());
		}
		global::PlayerManager.Preload();
		if (waitForServer)
		{
			yield return GameStateManager.Instance.StartCoroutine(this.WaitForSocialSpaceLayersServerReply());
		}
		yield return GameStateManager.Instance.StartCoroutine(this.SpawnSocialSpaceLayers());
		BasicInfoHandler.Instance.OnEnter();
		this.FactionMonitor = new FactionMonitor();
		this.FactionMonitor.StartMonitoring();
		global::PerformanceManager.Instance.StartFPSCounter();
		if (this.MapStarSystem != null)
		{
			UIUtils.HideLoadingScreenWithoutUnload(null);
			SectorMapBaseUIController<FusionStarSystem>.ShowSystemMap(this.MapStarSystem, false);
		}
		GameStateManager.Instance.StartCoroutine(SpiritRealmHelper.MonitorSpiritRealmEvent());
		yield break;
	}

	// Token: 0x06002C69 RID: 11369 RVA: 0x001018EC File Offset: 0x000FFAEC
	private bool StartSocialSpaceLayeringSystem()
	{
		OverworldInfoHandler.Instance.OnEnter();
		bool result = false;
		int num = (!(null != SocialSpaceSpawningLayeringSystem.Instance)) ? 0 : SocialSpaceSpawningLayeringSystem.Instance.CalculateNumProxyPlayersRequired();
		if (num > 0)
		{
			SocialSpaceSpawningLayeringSystem.SetStatusToOnlineAndWaitForProxyPlayers(num);
			result = true;
		}
		else
		{
			OverworldInfoHandler.Instance.SetStatusToOnlineAndLoadProxyPlayers(num, null);
		}
		return result;
	}

	// Token: 0x06002C6A RID: 11370 RVA: 0x00101948 File Offset: 0x000FFB48
	private IEnumerator WaitForSocialSpaceLayersServerReply()
	{
		float startTime = UnityEngine.Time.realtimeSinceStartup;
		while (OverworldInfoHandler.Instance.AreProxyPlayersLoading)
		{
			float elaspedTime = UnityEngine.Time.realtimeSinceStartup - startTime;
			if (elaspedTime > 10f)
			{
				DebugSystem.LogError("[GameStateOverworld] Server did not reply");
				break;
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x06002C6B RID: 11371 RVA: 0x0010195C File Offset: 0x000FFB5C
	private IEnumerator SpawnSocialSpaceLayers()
	{
		if (null != SocialSpaceSpawningLayeringSystem.Instance)
		{
			yield return SocialSpaceSpawningLayeringSystem.Instance.StartCoroutine(SocialSpaceSpawningLayeringSystem.Instance.Spawn<SocialSpaceLayeringSpawner>());
		}
		yield break;
	}

	// Token: 0x06002C6C RID: 11372 RVA: 0x00101970 File Offset: 0x000FFB70
	private void OnPartyInfoUpdated(Id leader, List<PartyMemberData> members, List<PartyInviteeData> invitees)
	{
		PartyHandler.Instance.DisconnectParty();
		PartyHandler.Instance.PartyInfoUpdatedEvent -= this.OnPartyInfoUpdated;
	}

	// Token: 0x06002C6D RID: 11373 RVA: 0x001019A0 File Offset: 0x000FFBA0
	public bool IsCurrentRegion(int regionId)
	{
		return this.Region.GetId() == regionId;
	}

	// Token: 0x06002C6E RID: 11374 RVA: 0x001019B0 File Offset: 0x000FFBB0
	public override void Update()
	{
		if (UnityEngine.Time.time > this._lastEventFetchTime + 1800f)
		{
			DynamicEventManager manager = Hub.Instance.GetManager<DynamicEventManager>();
			if (manager != null)
			{
				manager.AddEventsFetchCallback(new EB.Action<DynamicEventData>(this.OnEventsFetch));
				manager.FetchEvents();
			}
		}
	}

	// Token: 0x06002C6F RID: 11375 RVA: 0x001019FC File Offset: 0x000FFBFC
	public override void End(GameState newState, System.Action onComplete)
	{
		base.End(newState, onComplete);
		global::PerformanceManager.Instance.StopAndReportFPSCounter();
		EventManager.instance.Raise(new LevelEndEvent());
		ObjectManager.instance.OnLevelGameStateEnd();
		GameStateOverworld.PostBIExitOverworld(newState);
		GuildUIController.UnsubscribeFromNotifications();
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(GameState.ShowAndroidQuitDialog));
		DynamicEventManager manager = Hub.Instance.GetManager<DynamicEventManager>();
		if (manager != null)
		{
			manager.RemoveEventsFetchCallback(new EB.Action<DynamicEventData>(this.OnEventsFetch));
		}
		GameStateManager.ToDungeonEvent -= this.GoToDungeon;
		GameStateManager.ToGachaMachineEvent -= this.GoToGachaMachine;
		GameStateManager.ToOverworldEvent -= this.GoToOverworld;
		GameStateManager.ToCharacterSelectEvent -= this.GoToCharacterSelect;
		SectorMapHelper.UnregisterForToastEvents();
		Coroutines.Run(this.Cleanup(newState, onComplete));
	}

	// Token: 0x06002C70 RID: 11376 RVA: 0x00101AD0 File Offset: 0x000FFCD0
	public static void PostBIEnterOverworld()
	{
		Hashtable hashtable = FusionTelemetry.CreateEventTable(CharacterManager.Instance.CurrentCharacter);
		hashtable["action"] = "enter_overworld";
		GameStateOverworld.PostBIEvent(hashtable);
	}

	// Token: 0x06002C71 RID: 11377 RVA: 0x00101B04 File Offset: 0x000FFD04
	public static void PostBIExitOverworld(GameState newState)
	{
		Hashtable hashtable = FusionTelemetry.CreateEventTable(CharacterManager.Instance.CurrentCharacter);
		hashtable["action"] = "exit_overworld";
		hashtable["location"] = "to_" + newState.GetType().ToString();
		GameStateOverworld.PostBIEvent(hashtable);
	}

	// Token: 0x06002C72 RID: 11378 RVA: 0x00101B58 File Offset: 0x000FFD58
	public static void PostBIDig(string location, string rewardType, int rewardAmount)
	{
		Hashtable hashtable = FusionTelemetry.CreateEventTable(CharacterManager.Instance.CurrentCharacter);
		hashtable["action"] = "dig_treasure";
		hashtable["location"] = location;
		hashtable["reward_type"] = rewardType;
		hashtable["reward_amount"] = rewardAmount;
		GameStateOverworld.PostBIEvent(hashtable);
	}

	// Token: 0x06002C73 RID: 11379 RVA: 0x00101BB4 File Offset: 0x000FFDB4
	public static void PostBIReachPOI(string location)
	{
		Hashtable hashtable = FusionTelemetry.CreateEventTable(CharacterManager.Instance.CurrentCharacter);
		hashtable["action"] = "reach_poi";
		hashtable["location"] = location;
		GameStateOverworld.PostBIEvent(hashtable);
	}

	// Token: 0x06002C74 RID: 11380 RVA: 0x00101BF4 File Offset: 0x000FFDF4
	public static void PostBIUseWaypoint(string location)
	{
		Hashtable hashtable = FusionTelemetry.CreateEventTable(CharacterManager.Instance.CurrentCharacter);
		hashtable["action"] = "fast_travel";
		hashtable["location"] = location;
		GameStateOverworld.PostBIEvent(hashtable);
	}

	// Token: 0x06002C75 RID: 11381 RVA: 0x00101C34 File Offset: 0x000FFE34
	public static void PostBIChangeRegion(string toRegion)
	{
		Hashtable hashtable = FusionTelemetry.CreateEventTable(CharacterManager.Instance.CurrentCharacter);
		hashtable["action"] = "change_region";
		hashtable["location"] = toRegion;
		GameStateOverworld.PostBIEvent(hashtable);
	}

	// Token: 0x06002C76 RID: 11382 RVA: 0x00101C74 File Offset: 0x000FFE74
	private static void PostBIEvent(Hashtable eventData)
	{
		TreasureSpotData treasureSpotData = CharacterManager.Instance.CurrentCharacter.SparxCharacterData.GetTreasureSpotData(TreasureSpotData.eSpotType.Digging);
		eventData["treasure_available"] = treasureSpotData.Current;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.OVERWORLD, 1, eventData, false);
	}

	// Token: 0x06002C77 RID: 11383 RVA: 0x00101CB8 File Offset: 0x000FFEB8
	protected virtual void GoToOverworld(bool dungeonCompleted, OverworldRegionModel overworldRegion, int spawnAtWaypoint, POILocator? travelTarget, FusionStarSystem mapStarSystem)
	{
		GameState.Mgr.SetGameState<GameStateOverworld>(delegate(GameStateOverworld newState)
		{
			newState.PreviousDungeon = null;
			newState.WasPreviousDungeonCompleted = dungeonCompleted;
			newState.Region = overworldRegion;
			newState.SpawnAtWaypoint = spawnAtWaypoint;
			newState.TravelTarget = travelTarget;
			newState.MapStarSystem = mapStarSystem;
		});
	}

	// Token: 0x06002C78 RID: 11384 RVA: 0x00101D08 File Offset: 0x000FFF08
	private void OnEventsFetch(DynamicEventData data)
	{
		this._lastEventFetchTime = UnityEngine.Time.time;
		DynamicEventManager manager = Hub.Instance.GetManager<DynamicEventManager>();
		manager.RemoveEventsFetchCallback(new EB.Action<DynamicEventData>(this.OnEventsFetch));
	}

	// Token: 0x06002C79 RID: 11385 RVA: 0x00101D40 File Offset: 0x000FFF40
	private void DetermineRegion()
	{
		if (null == this.Region)
		{
			this.Region = this.GetDefaultRegion();
		}
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x00101D60 File Offset: 0x000FFF60
	private OverworldRegionModel GetDefaultRegion()
	{
		return OverworldRegionCatalog.Instance.GetModel("BurninKonn_Social_01_Region");
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x00101D7C File Offset: 0x000FFF7C
	private IEnumerator Cleanup(GameState newState, System.Action onComplete)
	{
		bool canContinue = false;
		this.ShowLoadingScreen(delegate
		{
			canContinue = true;
		});
		while (!canContinue)
		{
			yield return null;
		}
		canContinue = false;
		if (!(newState is GameStateDungeon))
		{
			DungeonSetupManager.Instance.CleanUp(delegate
			{
				canContinue = true;
			});
		}
		else
		{
			canContinue = true;
		}
		while (!canContinue)
		{
			yield return null;
		}
		SectorMapBaseUIController<FusionSector>.Unload();
		FusionAudio.ResetAudio();
		FusionAudio.ShutDown();
		OverworldInfoHandler.OnExit();
		BasicInfoHandler.OnExit();
		ConditionalConversationMonitor.OnExit();
		if (this.FactionMonitor != null)
		{
			this.FactionMonitor.StopMonitoring();
		}
		Assets.Unload("PlayerOverworld");
		global::PlayerManager.ShutDown();
		this.LoadLevel("Empty");
		while (Assets.IsLoadingScene)
		{
			yield return null;
		}
		DebugSystem.Log("GameStateOverworld.Cleanup complete", LogType.Log);
		onComplete();
		yield break;
	}

	// Token: 0x06002C7C RID: 11388 RVA: 0x00101DB4 File Offset: 0x000FFFB4
	protected virtual IEnumerator InitializeScene()
	{
		if (this._isValidSpawnPosition)
		{
			if (global::PlayerManager.LocalPlayerGameObject() == null)
			{
				GameObject playerPrefab = FusionLoader.Load("PlayerOverworld", eFileExtension.PREFAB) as GameObject;
				GameObject localObj = (GameObject)UnityEngine.Object.Instantiate(playerPrefab, this._spawnPosition + new Vector3(0f, 0.5f, 0f), this._spawnOrientation);
				localObj.AddComponent<ScalePlayerComponent>();
				this._playerObj = localObj;
			}
			else
			{
				this._playerObj = global::PlayerManager.LocalPlayerGameObject();
			}
			PlayerCameraComponent cameraComponent = Camera.main.gameObject.GetComponent<PlayerCameraComponent>();
			if (cameraComponent != null)
			{
				cameraComponent.TargetNormal = this._playerObj.transform;
				cameraComponent.SetZoomDistance(GlobalCameraData.Instance.CalculateDefaultZoom());
			}
			FusionAudio.InitLocalPlayer();
			FusionAudio.InitCamera(cameraComponent);
			GameObject playerText = (GameObject)ObjectManager.instance.GetNext("UIPrefabs/GlobalUI_Elements/UI_ObjectText", Vector3.zero, Quaternion.identity, string.Empty);
			if (playerText != null)
			{
				playerText.transform.parent = this._playerObj.transform;
				TitleManager titleManager = Hub.Instance.GetManager<TitleManager>();
				TitleData titleData = titleManager.FindTitle(CharacterManager.Instance.CurrentCharacter.GeneralRecord.currentTitleId);
				string name = CharacterManager.Instance.CurrentCharacter.GeneralRecord.name;
				Color nameColor = (!GameConstants.UseCustomDialogueColors) ? GameConstants.DefaultPlayerTextColor : new Color(0f, 0.78431f, 1f);
				string titleText = UIUtils.GetFormattedTitle(titleData, name, nameColor, nameColor, true);
				playerText.GetComponent<UIObjectText>().Init(titleText, nameColor, 0f, false);
				PlayerController localController = global::PlayerManager.LocalPlayerController();
				localController.nameUI = playerText;
			}
			this._playerObj.AddComponent<SelectionLogic>();
		}
		if (GameStateOverworld.IsInitialVisit)
		{
			GameStateOverworld.IsInitialVisit = false;
			FusionAudio.PostGlobalMusicEvent(FusionAudio.eEvent.Music_OW_Main);
		}
		else
		{
			FusionAudio.PostGlobalMusicEvent(FusionAudio.eEvent.Music_OW_Explore);
		}
		yield return Coroutines.Run(base.WaitForCharacterToInitialize(this._playerObj));
		PartyHandler.Instance.PartyInfoUpdatedEvent += this.OnPartyInfoUpdated;
		PartyHandler.Instance.UpdatePartyInfo();
		if (SpiritRealmStateData.CurrentData != null)
		{
			SpiritRealmUIController.ShowTrackList(true);
			SpiritRealmUIController.ShowTrack(SpiritRealmStateData.CurrentData.track, true);
		}
		if (this.MapStarSystem == null)
		{
			UIUtils.HideLoadingScreen(TransitionFactory.CreateWipeTransitionModel());
		}
		else
		{
			UIUtils.UnloadAssets();
		}
		yield break;
	}

	// Token: 0x06002C7D RID: 11389 RVA: 0x00101DD0 File Offset: 0x000FFFD0
	private bool LoadedMotD()
	{
		DateTime today = DateTime.Today;
		if (!(GameStateOverworld._lastOverworld != today) || !GlobalUIData.Instance.CanShowMOTD())
		{
			return false;
		}
		UIWindowingSystem.Instance.CloseAllWindows(true);
		GameObject x = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_MotD_Container", UIHierarchyHelper.eUIType.None, null, true);
		if (x != null)
		{
			GameStateOverworld._lastOverworld = today;
			return true;
		}
		UnityEngine.Debug.LogWarning("UIHierarchyHelper Unable to load MOTD in GameStateOverworld.cs");
		return false;
	}

	// Token: 0x06002C7E RID: 11390 RVA: 0x00101E4C File Offset: 0x0010004C
	private IEnumerator CalculatePlayerSpawnPositionAndOrientation(OverworldEnterLevel[] overworldEnterLevelMarkers)
	{
		this._spawnPosition = Vector3.zero;
		this._spawnOrientation = Quaternion.identity;
		this._isValidSpawnPosition = false;
		if (this.SpawnAtWaypoint != -1)
		{
			Waypoint waypoint = Waypoint.FindWaypoint(this.SpawnAtWaypoint);
			if (waypoint != null)
			{
				this._spawnPosition = waypoint.SpawnPosition;
				this._spawnOrientation = waypoint.SpawnRotation;
				this._isValidSpawnPosition = true;
				yield break;
			}
		}
		GameObject defaultSpawnPoint;
		while ((defaultSpawnPoint = this.GetDefaultSpawnPoint(EB.Replication.Manager.LocalPlayerIndex)) == null)
		{
			yield return null;
		}
		if (GameConstants.UseOverworldSavedPositions)
		{
			this._serverResponded = false;
			ProxyPlayerManager proxyPlayerManager = Hub.Instance.GetManager<ProxyPlayerManager>();
			if (proxyPlayerManager != null)
			{
				ProxyPlayerManager proxyPlayerManager2 = proxyPlayerManager;
				proxyPlayerManager2.OnStoredCharacterAttributes = (EB.Action<StoredCharacterAttributesData>)Delegate.Combine(proxyPlayerManager2.OnStoredCharacterAttributes, new EB.Action<StoredCharacterAttributesData>(this.OnStoredCharacterAttributes));
				proxyPlayerManager.GetStoredCharacterAttributes(CharacterManager.Instance.CurrentCharacter.Id);
				float startTime = UnityEngine.Time.time;
				while (!this._serverResponded && UnityEngine.Time.time - startTime < 5f)
				{
					yield return null;
				}
				ProxyPlayerManager proxyPlayerManager3 = proxyPlayerManager;
				proxyPlayerManager3.OnStoredCharacterAttributes = (EB.Action<StoredCharacterAttributesData>)Delegate.Remove(proxyPlayerManager3.OnStoredCharacterAttributes, new EB.Action<StoredCharacterAttributesData>(this.OnStoredCharacterAttributes));
				if (this._isValidSpawnPosition)
				{
					yield break;
				}
			}
		}
		if (null != defaultSpawnPoint)
		{
			this._spawnPosition = defaultSpawnPoint.transform.position;
			this._spawnOrientation = defaultSpawnPoint.transform.rotation;
			this._isValidSpawnPosition = true;
		}
		else
		{
			UnityEngine.Debug.LogError("Couldn't find an spawn position in the overworld");
		}
		yield break;
	}

	// Token: 0x06002C7F RID: 11391 RVA: 0x00101E68 File Offset: 0x00100068
	private void CacheSpawnPoints()
	{
		if (null == this._spawnPoints)
		{
			this._spawnPoints = (PlayerSpawnPoints)UnityEngine.Object.FindObjectOfType(typeof(PlayerSpawnPoints));
		}
	}

	// Token: 0x06002C80 RID: 11392 RVA: 0x00101E98 File Offset: 0x00100098
	private bool DoesSpawnPointExist(int numRequired)
	{
		return this._spawnPoints != null && this._spawnPoints.spawnPoints != null && this._spawnPoints.spawnPoints.Length > EB.Replication.Manager.LocalPlayerIndex;
	}

	// Token: 0x06002C81 RID: 11393 RVA: 0x00101EE0 File Offset: 0x001000E0
	private GameObject GetDefaultSpawnPoint(int index)
	{
		this.CacheSpawnPoints();
		if (this.DoesSpawnPointExist(index))
		{
			return this._spawnPoints.spawnPoints[index];
		}
		return null;
	}

	// Token: 0x06002C82 RID: 11394 RVA: 0x00101F04 File Offset: 0x00100104
	private void GoToDungeon(DungeonModel dungeon, bool isStoryManagerDungeon)
	{
		DungeonSetupManager.Instance.SelectDungeon(dungeon);
		DungeonSetupManager.Instance.StartDungeon(delegate
		{
		}, isStoryManagerDungeon);
	}

	// Token: 0x06002C83 RID: 11395 RVA: 0x00101F3C File Offset: 0x0010013C
	private void GoToGachaMachine()
	{
		GameState.Mgr.SetGameState<GameStateGachaMachine>(null);
	}

	// Token: 0x06002C84 RID: 11396 RVA: 0x00101F4C File Offset: 0x0010014C
	private void GoToCharacterSelect()
	{
		PartyHandler.Instance.ClearInvitations();
		GameState.Mgr.SetGameState<GameStateLoadCharacterPreviews>(null);
	}

	// Token: 0x06002C85 RID: 11397 RVA: 0x00101F64 File Offset: 0x00100164
	private void OnStoredCharacterAttributes(StoredCharacterAttributesData data)
	{
		DebugSystem.Log(string.Concat(new object[]
		{
			"Overworld server position = ",
			data.Position,
			". IsNew = ",
			data.IsNew
		}), LogType.Log);
		this._serverResponded = true;
		this._isValidSpawnPosition = (!data.IsNew && this.AreStoredCharacterAttributesForCurrentRegion(data) && this.CanLocationBeTraversedTo(data.Position));
		if (!this._isValidSpawnPosition && !data.IsNew)
		{
			DebugSystem.LogWarning("Invalid spawn position!");
			DebugSystem.LogWarning("Are stored character attributes for current region? " + this.AreStoredCharacterAttributesForCurrentRegion(data));
			DebugSystem.LogWarning("Can location be traversed? " + this.CanLocationBeTraversedTo(data.Position));
		}
		this._spawnPosition = data.Position;
	}

	// Token: 0x06002C86 RID: 11398 RVA: 0x00102048 File Offset: 0x00100248
	private bool AreStoredCharacterAttributesForCurrentRegion(StoredCharacterAttributesData data)
	{
		OverworldRegionModel defaultRegion = this.GetDefaultRegion();
		OverworldRegionModel lhs = OverworldRegionCatalog.Instance.GetModel(data.Region) ?? defaultRegion;
		OverworldRegionModel rhs = this.Region ?? defaultRegion;
		return lhs == rhs;
	}

	// Token: 0x06002C87 RID: 11399 RVA: 0x0010208C File Offset: 0x0010028C
	private bool CanLocationBeTraversedTo(Vector3 location)
	{
		GameObject defaultSpawnPoint = this.GetDefaultSpawnPoint(EB.Replication.Manager.LocalPlayerIndex);
		return !(null == defaultSpawnPoint) && AStarPathfindingUtils.CanPathBetween(defaultSpawnPoint.transform.position, location);
	}

	// Token: 0x06002C88 RID: 11400 RVA: 0x001020C4 File Offset: 0x001002C4
	private IEnumerator ShowStartingUI()
	{
		bool moveOn = false;
		while (UIUtils.IsLoadingScreenUp)
		{
			yield return null;
		}
		if (CharacterManager.Instance.CurrentCharacter == null)
		{
			yield break;
		}
		yield return null;
		while (TitleSequence.isOpen)
		{
			yield return null;
		}
		this._showedMOTD = this.LoadedMotD();
		if (!CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.hasCheckedRank)
		{
			yield return Coroutines.Run(CharacterManager.Instance.CurrentCharacter.ReputationRecord.ShowAllRankUpModals());
		}
		int act = 1;
		GachaManager gachaManager = Hub.Instance.GetManager<GachaManager>();
		if (gachaManager != null)
		{
			GachaSet premiumGacha = gachaManager.GetGachaSet("Premium_Machine");
			if (premiumGacha != null && premiumGacha.Boxes != null)
			{
				act = premiumGacha.Boxes.Count;
			}
		}
		CharacterRecordEntryProgressFlags flags = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
		bool showTierUnlocked = false;
		if (flags.hasShownTiers.ContainsKey(act) && !flags.hasShownTiers[act])
		{
			flags.hasShownTiers[act] = true;
			if (flags.hasShownTiers.ContainsKey(act - 1) && flags.hasShownTiers[act - 1])
			{
				showTierUnlocked = true;
				TierUnlockedUI.ShowTierUnlock(act);
			}
		}
		while (UIWindowingSystem.Instance.IsLocked)
		{
			yield return null;
		}
		if (FusionTuning.Instance.ImmediateOverworldUI && GlobalUIData.Instance.CanShowLoginBonusUI() && Hub.Instance.GetManager<SparxFusionLoginRewardsManager>().HasNewPrizes && !UILoginBonus.WasOpenedOnceThisSession)
		{
			UICalendarContainer.ShowCalendar(true);
			UIWindowingSystem.Instance.onWindowCloses += delegate(Window window)
			{
				if (window.windowable != null && window.windowable is UICalendarContainer)
				{
					moveOn = true;
				}
			};
			while (!moveOn)
			{
				yield return null;
			}
		}
		moveOn = false;
		if (GlobalUIData.Instance.canShowOffers.EvaluateCondition())
		{
			SpecialOffersUI.CheckAndShowOffers(SpecialOffersUI.eOfferType.Login, delegate
			{
				moveOn = true;
			}, !SpecialOffersUI.HasShownLoginOffersThisSession);
			SpecialOffersUI.HasShownLoginOffersThisSession = true;
		}
		else
		{
			moveOn = true;
		}
		RateUsUIController.DisplayRateUsUI();
		while (!moveOn || !UIWindowingSystem.Instance.HudOnTop())
		{
			yield return null;
		}
		this.DoneShowingStartingUI = true;
		if (!this._showedMOTD)
		{
			yield return new WaitForSeconds(2.5f);
			StoryQuestTrackerHUDLogic.PlayAttract();
		}
		OpportunityController.Instance.CheckAndShowOpportunityToasts();
		OpportunityController.Instance.CheckAndShowLandoToast();
		if (showTierUnlocked)
		{
			EventManager.instance.Raise(new TierUnlockedEvent());
		}
		yield break;
	}

	// Token: 0x04003554 RID: 13652
	private const float EventFetchPeriodSeconds = 1800f;

	// Token: 0x04003555 RID: 13653
	private Vector3 _spawnPosition;

	// Token: 0x04003556 RID: 13654
	private Quaternion _spawnOrientation;

	// Token: 0x04003557 RID: 13655
	private bool _serverResponded;

	// Token: 0x04003558 RID: 13656
	private bool _isValidSpawnPosition;

	// Token: 0x04003559 RID: 13657
	private GameObject _playerObj;

	// Token: 0x0400355A RID: 13658
	private float _lastEventFetchTime;

	// Token: 0x0400355B RID: 13659
	private static DateTime _lastOverworld = DateTime.MinValue;

	// Token: 0x0400355C RID: 13660
	private bool _showedMOTD;

	// Token: 0x0400355D RID: 13661
	private static bool _isInitialVisit = true;

	// Token: 0x0400355E RID: 13662
	private string _destinationSpawnAtGameObject;

	// Token: 0x0400355F RID: 13663
	private PlayerSpawnPoints _spawnPoints;
}
