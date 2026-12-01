using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200055F RID: 1375
[GameState(eGameState.Dungeon)]
public class GameStateDungeon : GameState
{
	// Token: 0x17000606 RID: 1542
	// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x000FF4C0 File Offset: 0x000FD6C0
	// (set) Token: 0x06002BBA RID: 11194 RVA: 0x000FF4C8 File Offset: 0x000FD6C8
	public DungeonModel Dungeon { get; set; }

	// Token: 0x17000607 RID: 1543
	// (get) Token: 0x06002BBB RID: 11195 RVA: 0x000FF4D4 File Offset: 0x000FD6D4
	// (set) Token: 0x06002BBC RID: 11196 RVA: 0x000FF4DC File Offset: 0x000FD6DC
	public int DungeonLevel { get; set; }

	// Token: 0x17000608 RID: 1544
	// (get) Token: 0x06002BBD RID: 11197 RVA: 0x000FF4E8 File Offset: 0x000FD6E8
	// (set) Token: 0x06002BBE RID: 11198 RVA: 0x000FF4F0 File Offset: 0x000FD6F0
	public string LevelToLoad { get; set; }

	// Token: 0x17000609 RID: 1545
	// (get) Token: 0x06002BBF RID: 11199 RVA: 0x000FF4FC File Offset: 0x000FD6FC
	// (set) Token: 0x06002BC0 RID: 11200 RVA: 0x000FF504 File Offset: 0x000FD704
	public SocketDataSet SocketData { get; set; }

	// Token: 0x1700060A RID: 1546
	// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x000FF510 File Offset: 0x000FD710
	// (set) Token: 0x06002BC2 RID: 11202 RVA: 0x000FF518 File Offset: 0x000FD718
	public LevelDescriptor.LayoutInformation LayoutInformation { get; set; }

	// Token: 0x1700060B RID: 1547
	// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x000FF524 File Offset: 0x000FD724
	// (set) Token: 0x06002BC4 RID: 11204 RVA: 0x000FF52C File Offset: 0x000FD72C
	public HashSet<eZoneSet> ZoneSets { get; set; }

	// Token: 0x1700060C RID: 1548
	// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x000FF538 File Offset: 0x000FD738
	// (set) Token: 0x06002BC6 RID: 11206 RVA: 0x000FF540 File Offset: 0x000FD740
	public TaskBase DungeonTaskCompleted { get; set; }

	// Token: 0x1700060D RID: 1549
	// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x000FF54C File Offset: 0x000FD74C
	// (set) Token: 0x06002BC8 RID: 11208 RVA: 0x000FF554 File Offset: 0x000FD754
	public bool HaveAnyBossesSpawned { get; set; }

	// Token: 0x1700060E RID: 1550
	// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x000FF560 File Offset: 0x000FD760
	// (set) Token: 0x06002BCA RID: 11210 RVA: 0x000FF568 File Offset: 0x000FD768
	public bool HasBossDialogueAppeared { get; set; }

	// Token: 0x1700060F RID: 1551
	// (get) Token: 0x06002BCB RID: 11211 RVA: 0x000FF574 File Offset: 0x000FD774
	public DungeonTelemetryManager TelemetryManager
	{
		get
		{
			return this._telemetryManager;
		}
	}

	// Token: 0x06002BCC RID: 11212 RVA: 0x000FF57C File Offset: 0x000FD77C
	public override IEnumerator Start(eGameState oldStateEnum, System.Action onReady)
	{
		while (DungeonSetupManager.Instance.ShouldWaitOnTransition)
		{
			yield return null;
		}
		FusionAudio.EnableCombatMusic = true;
		SceneLogic.LevelLoadedEvent += this.OnLevelLoaded;
		GameEngine.Instance.ApiUpdateEnabled = false;
		this.ProcessSocketInfo(this.LevelToLoad, this.DungeonLevel, this.SocketData);
		CharacterRecord curCharacter = CharacterManager.Instance.CurrentCharacter;
		Hashtable eventData = FusionTelemetry.CreateEventTable(curCharacter);
		eventData["load_type"] = 0;
		eventData["dungeon_name"] = this.Dungeon.displayName;
		eventData["dungeon_level"] = this.DungeonLevel;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.LEVEL_LOAD, 1, eventData, false);
		AudioHierarchyHelper.Instance.Reload(true, true, global::PerformanceManager.ObjectManagerPolicy == ObjectManager.ePolicy.SaveMemory || Assets.RequiresUnloadAssets());
		UIHierarchyHelper.Instance.Reload(true, true, global::PerformanceManager.ObjectManagerPolicy == ObjectManager.ePolicy.SaveMemory || Assets.RequiresUnloadAssets());
		BasicInfoHandler.Instance.OnEnter();
		ConditionalConversationMonitor.Instance.OnEnter();
		GameStateManager.ToOverworldEvent += this.GoToOverworld;
		GameStateManager.ToDungeonEvent += this.GoToDungeon;
		GameStateManager.ToCharacterSelectEvent += this.GoToCharacterSelect;
		GameEngine.Instance.GameListener.PlayerLeftEvent += this.OnPlayerLeft;
		GameEngine.Instance.GameListener.LeaveGameEvent += this.OnLeaveGame;
		GuildUIController.SubscribeToNotifications();
		DungeonStatsCollector.Instance.StartDungeon();
		if (EB.Replication.Manager.IsHost || EB.Replication.Manager.IsLocalGame)
		{
			this.LoadLevel("Empty");
			while (Assets.IsLoadingScene)
			{
				yield return null;
			}
			DebugSystem.Log("Loading dungeon level: " + this.LevelToLoad, LogType.Log);
			this.LoadLevelReplicated(this.LevelToLoad);
		}
		this._telemetryManager = new DungeonTelemetryManager();
		UIHierarchyHelper.Instance.hudDynamicContainer.GetComponent<UIPanel>().Refresh();
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		onReady();
		global::PerformanceManager.Instance.StartFPSCounter();
		yield break;
	}

	// Token: 0x06002BCD RID: 11213 RVA: 0x000FF5A8 File Offset: 0x000FD7A8
	public override void End(GameState newState, System.Action onComplete)
	{
		base.End(newState, onComplete);
		global::PerformanceManager.Instance.StopAndReportFPSCounter();
		ObjectManager.instance.OnLevelGameStateEnd();
		Coroutines.Run(this.Cleanup(newState, onComplete));
	}

	// Token: 0x06002BCE RID: 11214 RVA: 0x000FF5E0 File Offset: 0x000FD7E0
	private IEnumerator Cleanup(GameState newState, System.Action onComplete)
	{
		if (this._exitingInputBlocker != null)
		{
			UnityEngine.Object.Destroy(this._exitingInputBlocker);
		}
		bool canContinue = false;
		this.ShowLoadingScreen(delegate
		{
			canContinue = true;
		});
		while (!canContinue)
		{
			yield return null;
		}
		EB.Replication.Manager.ShutDown();
		AudioManager.Instance.StopAllLevelEmitters();
		FlippyComponent.ClearOutstandingFlippies();
		GlobalEffectReceiver.EndDungeon();
		SceneLogic.LevelLoadedEvent -= this.OnLevelLoaded;
		this.UnsubscribeEvents();
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		GuildUIController.UnsubscribeFromNotifications();
		FusionAudio.ResetAudio();
		FusionAudio.ShutDown();
		BasicInfoHandler.OnExit();
		ConditionalConversationMonitor.OnExit();
		if (!(newState is GameStateDungeon) && !(newState is GameStateTown))
		{
			DungeonSetupManager.Instance.CleanUp(delegate
			{
			});
		}
		if (this._telemetryManager != null)
		{
			this._telemetryManager.FireSocketEvents();
			this._telemetryManager = null;
		}
		if (this._exitDungeonButton != null)
		{
			UnityEngine.Object.Destroy(this._exitDungeonButton);
		}
		this.LayoutInformation = null;
		Assets.Unload("Player");
		global::PlayerManager.ShutDown();
		this.LoadLevel("Empty");
		while (Assets.IsLoadingScene)
		{
			yield return null;
		}
		DebugSystem.Log("Done unloading bundles", LogType.Log);
		GameEngine.Instance.ApiUpdateEnabled = true;
		if (onComplete != null)
		{
			onComplete();
		}
		yield break;
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x000FF618 File Offset: 0x000FD818
	public override void Update()
	{
		base.Update();
		if (this._telemetryManager != null)
		{
			this._telemetryManager.Update(this._levelRoot);
		}
	}

	// Token: 0x06002BD0 RID: 11216 RVA: 0x000FF648 File Offset: 0x000FD848
	public void ShowEndSequenceAndExit(Hashtable biData, System.Action onComplete)
	{
		global::PlayerManager.BlockLocalPlayerDamage();
		GameEngine.Instance.StartCoroutine(this.EndSequenceCoroutine(biData, onComplete));
	}

	// Token: 0x06002BD1 RID: 11217 RVA: 0x000FF664 File Offset: 0x000FD864
	private IEnumerator EndSequenceCoroutine(Hashtable biData, System.Action onComplete)
	{
		if (this._exitingDungeon)
		{
			yield break;
		}
		this._exitingDungeon = true;
		UIWindowingSystem.Instance.CloseAllWindows(false);
		this._exitingInputBlocker = UIHierarchyHelper.Instance.LoadAndPlace(UIWindowingSystem.Instance.inputBlockerPrefab.PathWithoutExtension, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		if (!string.IsNullOrEmpty(this.Dungeon.exitQuestVolumeEvent))
		{
			DebugSystem.Log("Posting quest volume entered event from the end of a dungeon: " + this.Dungeon.exitQuestVolumeEvent, LogType.Log);
			EventManager.instance.Raise(new QuestVolumeEnteredEvent(this.Dungeon.exitQuestVolumeEvent));
		}
		yield return Coroutines.Run(StoryTaskMonitor.Instance.StoryManagerDungeonEnd());
		this.ShowSuccessDialogue(biData, onComplete);
		yield break;
	}

	// Token: 0x06002BD2 RID: 11218 RVA: 0x000FF69C File Offset: 0x000FD89C
	private void ShowSuccessDialogue(Hashtable biData, System.Action onComplete)
	{
		AudioManager.Instance.StopAllLevelEmitters();
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController == null)
		{
			return;
		}
		if (playerController.IsDead)
		{
			onComplete();
			Coroutines.Run(this.ExitDungeon(false, false));
		}
		else
		{
			FlippyComponent.PickUpAllOutstandingFlippies(playerController.gameObject);
			GuildManager manager = Hub.Instance.GetManager<GuildManager>();
			if (manager.CurrentGuild != null)
			{
				manager.XPBeforeCompletingDungeon = manager.CurrentGuild.XP;
			}
			this.CompleteDungeon(biData, delegate(eResponseCode response)
			{
				onComplete();
				if (response == eResponseCode.Success)
				{
					GameUtils.LeaveCrittercismBreadcrumb("Completed dungeon: " + this.Dungeon.GetId().ToString());
					bool flag = !this.Dungeon.isSafeZone && !this.Dungeon.skipSuccessWindow;
					GameStateDungeon <>f__this = this;
					bool showDungeonSuccessWindow = flag;
					Coroutines.Run(<>f__this.ExitDungeon(false, showDungeonSuccessWindow));
				}
				else if (response == eResponseCode.Unknown)
				{
					if (this._exitingInputBlocker != null)
					{
						UnityEngine.Object.Destroy(this._exitingInputBlocker);
					}
					UIModalModel model = new UIModalModel();
					model.visualStyle = eModalVisualStyle.GeneralConfirmation;
					model.ShowOverLoadingScreen();
					model.textBody = "ID_UI_ERROR_UNABLE_TO_CONNECT_RETRY";
					model.action = delegate(eModalButtons button)
					{
						model.action = null;
						if (this != null)
						{
							this._exitingInputBlocker = UIHierarchyHelper.Instance.LoadAndPlace(UIWindowingSystem.Instance.inputBlockerPrefab.PathWithoutExtension, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
							this.ShowSuccessDialogue(biData, delegate
							{
							});
						}
					};
					UIModalWindow uimodalWindow = model.CreateAndShow();
					if (uimodalWindow != null)
					{
						uimodalWindow.SetButtonsEnabled(eModalButtons.Cancel, false);
					}
				}
				else
				{
					Coroutines.Run(this.ExitDungeon(true, false));
				}
			});
		}
	}

	// Token: 0x06002BD3 RID: 11219 RVA: 0x000FF754 File Offset: 0x000FD954
	private void ExitLoadingScreen(System.Action callback)
	{
		UIUtils.ShowLoadingScreen(delegate
		{
			if (callback != null)
			{
				callback();
			}
			UIWindowingSystem.Instance.CloseAllWindows(true);
			DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
			if (currentDungeon == null)
			{
				GameEngine.Instance.StartReturnToLoginCoroutine(null);
				return;
			}
			this.ExitToLocation();
		}, null, null);
	}

	// Token: 0x06002BD4 RID: 11220 RVA: 0x000FF788 File Offset: 0x000FD988
	private IEnumerator ExitDungeon(bool returnToMainMenu = false, bool showDungeonSuccessWindow = false)
	{
		List<RedeemerItem> redeemedItems = new List<RedeemerItem>();
		yield return Coroutines.Run(StoryTaskMonitor.Instance.OnDungeonComplete(redeemedItems));
		if (this._exitingInputBlocker != null)
		{
			UnityEngine.Object.Destroy(this._exitingInputBlocker);
			this._exitingInputBlocker = null;
		}
		if (showDungeonSuccessWindow)
		{
			bool canContinue = false;
			PlayerController localPlayer = global::PlayerManager.LocalPlayerController();
			if (localPlayer == null)
			{
				yield break;
			}
			ItemInventoryComponent itemInventoryComponent = localPlayer.GetComponent<ItemInventoryComponent>();
			SpiritInventoryComponent spiritInventoryComponent = localPlayer.GetComponent<SpiritInventoryComponent>();
			UIWindowingSystem.Instance.CloseAllWindows(false);
			UIModalDungeonSuccessModel model = new UIModalDungeonSuccessModel();
			model.items = itemInventoryComponent.GetDungeonItems();
			model.spirits = spiritInventoryComponent.TempSpiritInventory;
			model.spiritsSeen = new List<int>(CharacterManager.Instance.CurrentCharacter.SpiritsRecord.spiritIdsSeen);
			model.task = this.DungeonTaskCompleted;
			model.missionName = this.Dungeon.displayName;
			model.action = delegate(eModalButtons buttons)
			{
				if (this != null)
				{
					canContinue = true;
				}
			};
			for (int i = 0; i < redeemedItems.Count; i++)
			{
				if (redeemedItems[i].GetPrizeType() == PrizeData.PrizeType.CharacterFactionRep)
				{
					model.FactionRepRedeemer = redeemedItems[i];
					redeemedItems.RemoveAt(i);
					break;
				}
			}
			UIModalWindow window = model.CreateAndShow();
			if (redeemedItems.Count <= 0)
			{
				window.onBeforeFadeOut += delegate(System.Action action)
				{
					this.ExitLoadingScreen(action);
				};
			}
			while (!canContinue)
			{
				yield return null;
			}
		}
		if (redeemedItems.Count > 0)
		{
			StoryQuestLineRewardsModalModel rewardsModel = new StoryQuestLineRewardsModalModel(redeemedItems, string.Empty, false, string.Empty);
			UIModalWindow window2 = rewardsModel.CreateAndShow();
			bool areModalsFinished = false;
			window2.onDestroyed += delegate()
			{
				areModalsFinished = true;
			};
			window2.onBeforeFadeOut += delegate(System.Action action)
			{
				this.ExitLoadingScreen(action);
			};
			while (!areModalsFinished)
			{
				yield return null;
			}
		}
		else if (!showDungeonSuccessWindow)
		{
			this.ExitLoadingScreen(null);
		}
		yield break;
	}

	// Token: 0x06002BD5 RID: 11221 RVA: 0x000FF7B4 File Offset: 0x000FD9B4
	private void ExitToLocation()
	{
		DungeonModel dungeonModel = null;
		bool flag = false;
		global::QuestManager.Instance().GetCurrentObjectiveDungeon(ref dungeonModel, ref flag);
		if (dungeonModel != null && flag)
		{
			GameStateManager.ToDungeon(dungeonModel, false);
		}
		else
		{
			QuestExitLocation nextExit = StoryLog.Instance.NextExit;
			StoryLog.Instance.NextExit = null;
			if (nextExit != null && nextExit.ExitLocationType == QuestExitLocation.eQuestExitLocationType.region)
			{
				OverworldRegionModel overworldRegionModel = OverworldRegionCatalog.Instance.GetModel(nextExit.RegionName);
				if (overworldRegionModel == null)
				{
					DebugSystem.LogError("OverworldRegionCatalog does not contain a region with internaName = " + nextExit.RegionName);
					overworldRegionModel = CharacterManager.Instance.GetCurrentCharacterRegion();
				}
				GameStateManager.ToOverworld(true, overworldRegionModel, -1, null, null);
			}
			else if (nextExit != null && nextExit.ExitLocationType == QuestExitLocation.eQuestExitLocationType.dungeon)
			{
				DungeonModel model = DungeonCatalog.Instance.GetModel(nextExit.DungeonId);
				if (model != null)
				{
					GameStateManager.ToDungeon(model, true);
				}
				else
				{
					GameStateManager.ToOverworld(true, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
				}
			}
			else
			{
				FusionStarSystem mapStarSystem = null;
				POILocator? poilocator = null;
				OverworldRegionModel requiredRegion = CharacterManager.Instance.GetCurrentCharacterRegion();
				if (nextExit != null && nextExit.ExitLocationType == QuestExitLocation.eQuestExitLocationType.poi)
				{
					OverworldRegionModel model2 = OverworldRegionCatalog.Instance.GetModel(nextExit.POIOverworldRegion);
					if (null != model2)
					{
						poilocator = new POILocator?(new POILocator(model2.id, nextExit.POIID));
						requiredRegion = model2;
					}
				}
				if (nextExit != null && nextExit.ExitLocationType == QuestExitLocation.eQuestExitLocationType.starsystem)
				{
					FusionSectorRoot sectorRoot = SectorMapHelper.GetSectorRoot();
					if (sectorRoot != null)
					{
						sectorRoot.StarSystemsById.TryGetValue(nextExit.StarSystemID, out mapStarSystem);
					}
				}
				POILocator? travelTarget = poilocator;
				GameStateManager.ToOverworld(true, requiredRegion, -1, travelTarget, mapStarSystem);
			}
		}
	}

	// Token: 0x06002BD6 RID: 11222 RVA: 0x000FF97C File Offset: 0x000FDB7C
	public void FailDungeon(System.Action<eResponseCode> onFailed)
	{
		AudioManager.Instance.StopAllLevelEmitters();
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		List<ItemInstance> list = null;
		List<SpiritInstance> list2 = null;
		int gold = 0;
		if (gameObject != null)
		{
			ItemInventoryComponent component = gameObject.GetComponent<ItemInventoryComponent>();
			SpiritInventoryComponent component2 = gameObject.GetComponent<SpiritInventoryComponent>();
			MiscInventoryComponent component3 = gameObject.GetComponent<MiscInventoryComponent>();
			if (component != null)
			{
				list = component.GetDungeonItems();
			}
			if (component2 != null)
			{
				list2 = component2.TempSpiritInventory;
			}
			if (component3 != null)
			{
				gold = component3.TemporaryGold;
			}
		}
		list2 = (list2 ?? new List<SpiritInstance>());
		list = (list ?? new List<ItemInstance>());
		LevelManager manager = Hub.Instance.GetManager<LevelManager>();
		manager.Fail(this.Dungeon, list2, list, gold, onFailed);
		EventManager.instance.Raise(new FailedDungeonEvent());
	}

	// Token: 0x06002BD7 RID: 11223 RVA: 0x000FFA4C File Offset: 0x000FDC4C
	public TaskBase GetCurrentTask()
	{
		List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
		if (allTasksCurrentlyInProgress != null)
		{
			for (int i = 0; i < allTasksCurrentlyInProgress.Count; i++)
			{
				TaskBase taskBase = allTasksCurrentlyInProgress[i];
				if (taskBase != null && taskBase.Objective.type == QuestObjective.eType.CompleteDungeon)
				{
					QuestDifficulty.QuestDifficultyType? difficultyForTask = StoryLogQuery.GetDifficultyForTask(taskBase);
					if (taskBase.GetDungeonIdForDifficulty(difficultyForTask) == this.Dungeon.GetId())
					{
						return taskBase;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06002BD8 RID: 11224 RVA: 0x000FFAC4 File Offset: 0x000FDCC4
	protected IEnumerator InitializeScene()
	{
		AudioHierarchyHelper.Instance.Reload(false, false, false);
		FusionAudio.PostGlobalMusicEvent(FusionAudio.eEvent.None);
		GameObject levelRootGO = GameObject.Find("Level Root");
		PlayerSpawnPoints points = levelRootGO.GetComponentInChildren<PlayerSpawnPoints>();
		if (points != null)
		{
			GameObject point = points.spawnPoints[EB.Replication.Manager.LocalPlayerIndex];
			if (point == null)
			{
				DebugSystem.LogError("Didn't find PlayerSpawnPoint");
			}
			UIHierarchyHelper.Instance.Reload(false, false, false);
			PlayerCameraComponent cameraComponent = Camera.main.gameObject.GetComponent<PlayerCameraComponent>();
			if (null == cameraComponent.gameObject.GetComponent<OpeningAndClosingSequence>())
			{
				if (this.Dungeon.isSafeZone)
				{
					cameraComponent.SetZoomDistance(GlobalCameraData.Instance.CalculateDefaultZoom());
				}
				cameraComponent.gameObject.AddComponent<OpeningAndClosingSequence>();
			}
			GameObject playerPrefab = FusionLoader.Load("Player", eFileExtension.PREFAB) as GameObject;
			GameObject localObj = (GameObject)EB.Replication.Manager.Instantiate(playerPrefab, point.transform.position + new Vector3(0f, 0.5f, 0f), point.transform.rotation, string.Empty);
			cameraComponent.TargetNormal = localObj.transform;
			localObj.AddComponent<SelectionLogic>();
			localObj.AddComponent<Selectable>();
			FusionAudio.InitLocalPlayer();
			FusionAudio.InitCamera(cameraComponent);
			GlobalBuffData.Instance.Preload();
			Assets.Load("Bundles/DataModels/AnimationMetadata");
			ObjectManager.instance.Preload("UIPrefabs/GlobalUI_Elements/UI_ObjectText", string.Empty);
			ObjectManager.instance.Preload("UIPrefabs/MainHudUI_Elements/UI_BossNotification", string.Empty);
			ObjectManager.instance.Preload("Bundles/VFX/FX_Treasure_Flippy", string.Empty);
			ObjectManager.instance.Preload("Bundles/VFX/FX_Relic_Flippy", string.Empty);
			ObjectManager.instance.Preload("UIPrefabs/General/UI_DamageNumber", string.Empty);
			ObjectManager.instance.Preload(CharacterConstants.HealthFlippyVFXPrefab, string.Empty);
			if (GameConstants.UseHealthAndManaOrbs)
			{
				ObjectManager.instance.Preload(CharacterConstants.ManaFlippyVFXPrefab, string.Empty);
			}
			ObjectManager.instance.Preload("Bundles/VFX/FX_Gold_Drop", string.Empty);
			if (GameConstants.UseHealthAndManaOrbs)
			{
				ObjectManager.instance.Preload("Bundles/VFX/FX_ManaOrb", string.Empty);
				ObjectManager.instance.Preload("Bundles/VFX/FX_HealthOrb", string.Empty);
			}
			GameEngine.Instance.Preload();
			levelRootGO = GameObject.Find("Level Root");
			if (levelRootGO != null)
			{
				this._levelRoot = levelRootGO.GetComponent<LevelDescriptor>();
			}
			InputHandlerAttribute.LoadInputHandlers();
			FusionAudio.ResetAudio();
			Coroutines.Run(FusionAudio.TryPostIntroSting());
			DungeonModel questObjectiveDungeon = null;
			bool autoLoadDungeon = false;
			global::QuestManager.Instance().GetCurrentObjectiveDungeon(ref questObjectiveDungeon, ref autoLoadDungeon);
			eTransitionType transitionType = eTransitionType.Wipe;
			TransitionModel transitionModel = null;
			if (this.Dungeon != null)
			{
				transitionType = this.Dungeon.loadingScreenTransition;
			}
			eTransitionType eTransitionType = transitionType;
			if (eTransitionType != eTransitionType.Wipe)
			{
				if (eTransitionType == eTransitionType.Lightspeed)
				{
					transitionModel = new LightspeedTransitionModel();
				}
			}
			else
			{
				transitionModel = new WipeTransitionModel();
			}
			StoryTaskMonitor.Preload();
			ExitStone.Preload();
			global::PlayerManager.Preload();
			yield return Coroutines.Run(base.WaitForCharacterToInitialize(localObj));
			if (this.Dungeon.GetName() == "Story/0_2/Easy")
			{
				GameStateDungeon.FTECinematic = true;
				Coroutines.Run(this.WaitForPlaymakerCinematic(transitionModel));
			}
			else
			{
				UIUtils.HideLoadingScreen(transitionModel);
			}
			DebugSystem.Log("GameStateDungeon hiding the loading screen", LogType.Log);
			CharacterRecord curCharacter = CharacterManager.Instance.CurrentCharacter;
			Hashtable eventData = FusionTelemetry.CreateEventTable(curCharacter);
			eventData["load_type"] = 1;
			eventData["dungeon_name"] = this.Dungeon.displayName;
			eventData["dungeon_level"] = this.DungeonLevel;
			FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.LEVEL_LOAD, 1, eventData, false);
			GlobalEffectReceiver.BeginDungeon();
			if (OpeningAndClosingSequence.instance != null)
			{
				OpeningAndClosingSequence.instance.PlayOpeningSequence();
				ConversationModel conversation = StoryTaskMonitor.GetDungeonStartConversation();
				if (conversation != null && conversation.CutsIntoFirstCamera)
				{
					OpeningAndClosingSequence.instance.ConcludeOpeningSequence();
				}
				else
				{
					OpeningAndClosingSequence.instance.PlayOpeningSequenceAutoPinchOut();
				}
			}
			if (Hub.Instance.GameManager.Game == null)
			{
				this.OnLeaveGame(null, string.Empty);
			}
			yield break;
		}
		DebugSystem.LogError("PlayerSpawnPoints object doesn't have the PlayerSpawnPoints component. Make sure there is just one PlayerSpawnPoints object in the scene for dungeon " + this.Dungeon.GetName());
		this.OnLeaveGame(null, string.Empty);
		yield break;
	}

	// Token: 0x06002BD9 RID: 11225 RVA: 0x000FFAE0 File Offset: 0x000FDCE0
	private IEnumerator WaitForPlaymakerCinematic(TransitionModel transitionModel)
	{
		this.m_waitingForLevelStart = true;
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.HandleLevelStarted), 0);
		while (this.m_waitingForLevelStart)
		{
			yield return 0;
		}
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.HandleLevelStarted));
		GameStateDungeon.FTECinematic = false;
		UIUtils.HideLoadingScreen(transitionModel);
		yield break;
	}

	// Token: 0x06002BDA RID: 11226 RVA: 0x000FFB0C File Offset: 0x000FDD0C
	private void HandleLevelStarted(LevelStartEvent e)
	{
		this.m_waitingForLevelStart = false;
	}

	// Token: 0x06002BDB RID: 11227 RVA: 0x000FFB18 File Offset: 0x000FDD18
	protected virtual void GoToOverworld(bool dungeonCompleted, OverworldRegionModel overworldRegion, int spawnAtWaypoint, POILocator? travelTarget, FusionStarSystem mapStarSystem)
	{
		this.UnsubscribeEvents();
		if (dungeonCompleted)
		{
			this.CompleteDungeon(new Hashtable(), delegate(eResponseCode completionResponse)
			{
				if (completionResponse == eResponseCode.Success)
				{
					GameState.Mgr.SetGameState<GameStateOverworld>(delegate(GameStateOverworld newState)
					{
						newState.PreviousDungeon = this.Dungeon;
						newState.WasPreviousDungeonCompleted = dungeonCompleted;
						newState.Region = overworldRegion;
						newState.TravelTarget = travelTarget;
						newState.SpawnAtWaypoint = spawnAtWaypoint;
						newState.MapStarSystem = mapStarSystem;
					});
				}
				else
				{
					UIModalModel uimodalModel = new UIModalModel();
					uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
					uimodalModel.textBody = "ID_UI_ERROR_UNABLE_TO_CONNECT";
					uimodalModel.ShowOverLoadingScreen();
					uimodalModel.action = delegate(eModalButtons button)
					{
						this.ReturnToLogin();
					};
					UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
					uimodalWindow.SetButtonsEnabled(eModalButtons.Cancel, false);
				}
			});
		}
		else
		{
			System.Action<eResponseCode> action = delegate(eResponseCode response)
			{
				GameState.Mgr.SetGameState<GameStateOverworld>(delegate(GameStateOverworld newState)
				{
					newState.PreviousDungeon = this.Dungeon;
					newState.WasPreviousDungeonCompleted = dungeonCompleted;
					newState.Region = overworldRegion;
					newState.TravelTarget = travelTarget;
					newState.SpawnAtWaypoint = spawnAtWaypoint;
					newState.MapStarSystem = mapStarSystem;
				});
			};
			if (this._gameWasDisconnected)
			{
				action(eResponseCode.Success);
			}
			else
			{
				this.FailDungeon(action);
			}
		}
	}

	// Token: 0x06002BDC RID: 11228 RVA: 0x000FFBB0 File Offset: 0x000FDDB0
	private void ReturnToLogin()
	{
		this.UnsubscribeEvents();
		this.FailDungeon(delegate(eResponseCode response)
		{
			GameEngine.Instance.StartReturnToLoginCoroutine(null);
		});
	}

	// Token: 0x06002BDD RID: 11229 RVA: 0x000FFBDC File Offset: 0x000FDDDC
	private void GoToCharacterSelect()
	{
		this.UnsubscribeEvents();
		this.FailDungeon(delegate(eResponseCode response)
		{
			GameState.Mgr.SetGameState<GameStateLoadCharacterPreviews>(null);
		});
	}

	// Token: 0x06002BDE RID: 11230 RVA: 0x000FFC08 File Offset: 0x000FDE08
	private void GoToDungeon(DungeonModel dungeon, bool isStoryManagerDungeon)
	{
		this.UnsubscribeEvents();
		DungeonSetupManager.Instance.SelectDungeon(dungeon);
		DungeonSetupManager.Instance.StartDungeon(delegate
		{
		}, isStoryManagerDungeon);
	}

	// Token: 0x06002BDF RID: 11231 RVA: 0x000FFC50 File Offset: 0x000FDE50
	private void CompleteDungeon(Hashtable biData, EB.Action<eResponseCode> callback = null)
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (!this._wasVerified)
		{
			SpiritInventoryComponent spiritInventoryComponent = playerController.GetComponent<SpiritInventoryComponent>();
			ItemInventoryComponent itemInventoryComponent = playerController.GetComponent<ItemInventoryComponent>();
			MiscInventoryComponent miscInventoryComponent = playerController.GetComponent<MiscInventoryComponent>();
			StatsComponent stats = playerController.Stats;
			biData["health_remaining"] = stats.HealthResource.Normalized;
			List<ItemInstance> newItems = itemInventoryComponent.GetDungeonItems();
			List<SpiritInstance> newSpirits = spiritInventoryComponent.TempSpiritInventory;
			if (newSpirits == null)
			{
				newSpirits = new List<SpiritInstance>();
			}
			for (int i = 0; i < spiritInventoryComponent.TempSpiritInventoryCount; i++)
			{
				if (!spiritInventoryComponent.HasSeenSpirit(spiritInventoryComponent.TempSpiritInventory[i].Model))
				{
					spiritInventoryComponent.MarkSpiritAsSeen(spiritInventoryComponent.TempSpiritInventory[i].Model);
				}
			}
			spiritInventoryComponent.CommitStarterSpirit(delegate
			{
				itemInventoryComponent.CommitItemsFromDungeon();
				spiritInventoryComponent.CommitItemsFromDungeon();
				LevelManager manager = Hub.Instance.GetManager<LevelManager>();
				Hashtable recordHashtable = CharacterRecord.GetRecordHashtable(CharacterManager.Instance.CurrentCharacter.EquipmentRecord);
				Hashtable recordHashtable2 = CharacterRecord.GetRecordHashtable(CharacterManager.Instance.CurrentCharacter.SpiritsRecord);
				uint num = (uint)miscInventoryComponent.Gold + (uint)miscInventoryComponent.TemporaryGold;
				int gold;
				if (num > 2147483647U)
				{
					UnityEngine.Debug.LogError("Gold report exceeds int.MaxValue: " + num);
					gold = int.MaxValue;
				}
				else
				{
					gold = (int)num;
				}
				int originalXP = miscInventoryComponent.XP;
				miscInventoryComponent.UpdateXP(this.SocketData.TotalXP);
				int newXP = miscInventoryComponent.GetTotalXP();
				manager.Complete(this.Dungeon, recordHashtable, recordHashtable2, newSpirits, newItems, newXP, gold, biData, miscInventoryComponent, delegate(eResponseCode response)
				{
					if (response == eResponseCode.Success)
					{
						this._wasVerified = true;
						int levelFromXP = MiscInventoryComponent.GetLevelFromXP(originalXP);
						int levelFromXP2 = MiscInventoryComponent.GetLevelFromXP(newXP);
						if (levelFromXP2 > levelFromXP)
						{
							if (null != Hub.Instance && Hub.Instance.LoginManager != null)
							{
								PlayerStats stats2 = DungeonStatsCollector.Instance.GetStats(Hub.Instance.LoginManager.LocalUserId);
								if (stats2 != null)
								{
									stats2.level = levelFromXP2;
								}
							}
							FusionTelemetry.LevelUp(levelFromXP2);
						}
						EventManager.instance.Raise(new DungeonCompleteEvent(this.Dungeon, this.DungeonTaskCompleted));
					}
					callback(response);
				});
			});
		}
		else
		{
			callback(eResponseCode.Success);
		}
	}

	// Token: 0x06002BE0 RID: 11232 RVA: 0x000FFDC0 File Offset: 0x000FDFC0
	private void OnLevelLoaded()
	{
		SceneLogic.LevelLoadedEvent -= this.OnLevelLoaded;
		DebugSystem.Log("GameStateDungeon.OnLevelLoaded", LogType.Log);
		Coroutines.Run(this.InitializeScene());
	}

	// Token: 0x06002BE1 RID: 11233 RVA: 0x000FFDF8 File Offset: 0x000FDFF8
	private void UnsubscribeEvents()
	{
		GameStateManager.ToDungeonEvent -= this.GoToDungeon;
		GameStateManager.ToOverworldEvent -= this.GoToOverworld;
		GameStateManager.ToCharacterSelectEvent -= this.GoToCharacterSelect;
		GameEngine.Instance.GameListener.PlayerLeftEvent -= this.OnPlayerLeft;
		GameEngine.Instance.GameListener.LeaveGameEvent -= this.OnLeaveGame;
	}

	// Token: 0x06002BE2 RID: 11234 RVA: 0x000FFE70 File Offset: 0x000FE070
	private void OnPlayerLeft(Game game, Player player)
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController != null && playerController.ReplicationPlayer != null && player.UserId == playerController.ReplicationPlayer.UserId && PartyHandler.IsInParty)
		{
			PartyHandler.Instance.LeaveParty();
		}
	}

	// Token: 0x06002BE3 RID: 11235 RVA: 0x000FFECC File Offset: 0x000FE0CC
	private void OnLeaveGame(Game game, string reason)
	{
		if (UIUtils.IsLoadingScreenUp)
		{
			UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"Cannot load game ",
				EB.Replication.Manager.IsLoadingLevel,
				" ",
				UIUtils.IsLoadingScreenUp
			}));
			UIUtils.HideLoadingScreen(null);
		}
		UnityEngine.Debug.Log("OnLeaveGame");
		PartyHandler.Instance.LeaveParty();
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_MULTIPLAYERDISCONNECT";
		uimodalModel.action = delegate(eModalButtons button)
		{
			bool flag = true;
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				CharacterRecordEntryQuests questsRecord = CharacterManager.Instance.CurrentCharacter.QuestsRecord;
				if (questsRecord.GetCurrentQuestRecord().Quest != null)
				{
					int id = questsRecord.GetCurrentQuestRecord().Quest.GetId();
					flag = questsRecord.IsQuestComplete(id);
				}
			}
			if (flag)
			{
				GameStateManager.ToOverworld(false, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
			}
			else
			{
				UIUtils.ShowLoadingScreen(delegate
				{
					GameStateManager.ToCharacterSelect();
				}, null, null);
			}
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06002BE4 RID: 11236 RVA: 0x000FFF7C File Offset: 0x000FE17C
	private void ProcessSocketInfo(string levelToLoad, int dungeonLevel, SocketDataSet socketSet)
	{
		List<SocketData> socketData = socketSet.socketData;
		LevelDescriptor.ZoneInfo[] array = new LevelDescriptor.ZoneInfo[socketData.Count];
		if (this.ZoneSets == null)
		{
			this.ZoneSets = new HashSet<eZoneSet>();
		}
		this.ZoneSets.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new LevelDescriptor.ZoneInfo();
			array[i].position = new Vector3(socketData[i].PositionX, 0f, socketData[i].PositionZ);
			array[i].socketData = socketData[i];
			ZoneModel model = ZoneCatalog.Instance.GetModel(socketData[i].SelectedZone);
			if (model != null && model.ZonePrefab != null)
			{
				array[i].ZonePrefab = model.ZonePrefab.GetComponent<ZoneDescriptor>();
				this.ZoneSets.Add(model.zoneSet);
			}
		}
		this.LayoutInformation = new LevelDescriptor.LayoutInformation(levelToLoad, array);
	}

	// Token: 0x06002BE5 RID: 11237 RVA: 0x00100078 File Offset: 0x000FE278
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		if (!GlobalUIData.Instance.IsFirstLevelFinished())
		{
			SettingsUIController.ShowLeaveDungeonWarning(delegate
			{
				GameStateManager.ToCharacterSelect();
			});
		}
		else
		{
			SettingsUIController.ShowLeaveDungeonWarning(delegate
			{
				GameStateManager.ToOverworld(false, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
			});
		}
	}

	// Token: 0x06002BE6 RID: 11238 RVA: 0x001000E4 File Offset: 0x000FE2E4
	public void ShowExitDungeonUI(System.Action onFinish)
	{
		global::PlayerManager.BlockLocalPlayerDamage();
		if (this._exitDungeonButton != null)
		{
			DebugSystem.LogError("Dungeon is attempting to create finish mission button twice.");
			return;
		}
		this._exitDungeonButton = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/MainHudUI_Elements/UI_ButtonExitDungeon_Container", UIHierarchyHelper.eUIType.HUD_Dynamic, new UIAnchor.Side?(UIAnchor.Side.Bottom), false);
		if (this._exitDungeonButton != null)
		{
			UIButton componentInChildren = this._exitDungeonButton.GetComponentInChildren<UIButton>();
			if (componentInChildren == null)
			{
				DebugSystem.LogError("FUSION_ShowExitDungeonUI could not set up Exit Dungeon button correctly.");
			}
			else
			{
				EventDelegate.Add(componentInChildren.onClick, delegate()
				{
					UIHierarchyHelper.Instance.ShowRegularHUD(false, 0f);
					Hashtable hashtable = new Hashtable();
					hashtable["exit_flow"] = "exit_button";
					EventManager.instance.Raise(new ExitInteractionEvent());
					FusionAudio.StartDungeonEndSequence();
					if (GameStateManager.Instance != null)
					{
						GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
						if (gameState != null)
						{
							gameState.ShowEndSequenceAndExit(hashtable, delegate
							{
							});
							if (this._exitDungeonButton != null)
							{
								UnityEngine.Object.Destroy(this._exitDungeonButton);
							}
						}
					}
					if (onFinish != null)
					{
						onFinish();
					}
				});
			}
		}
	}

	// Token: 0x04003518 RID: 13592
	private string _nextLevel;

	// Token: 0x04003519 RID: 13593
	private int _dungeonLevel;

	// Token: 0x0400351A RID: 13594
	private bool _isHost;

	// Token: 0x0400351B RID: 13595
	private PartyGameData _data;

	// Token: 0x0400351C RID: 13596
	private GameObject _exitDungeonButton;

	// Token: 0x0400351D RID: 13597
	private bool _wasVerified;

	// Token: 0x0400351E RID: 13598
	private GameObject _exitingInputBlocker;

	// Token: 0x0400351F RID: 13599
	private LevelDescriptor _levelRoot;

	// Token: 0x04003520 RID: 13600
	private DungeonTelemetryManager _telemetryManager;

	// Token: 0x04003521 RID: 13601
	private bool _exitingDungeon;

	// Token: 0x04003522 RID: 13602
	private bool _gameWasDisconnected;

	// Token: 0x04003523 RID: 13603
	public static bool FTECinematic;

	// Token: 0x04003524 RID: 13604
	private bool m_waitingForLevelStart;
}
