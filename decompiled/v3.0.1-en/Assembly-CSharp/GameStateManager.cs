using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000563 RID: 1379
public class GameStateManager : MonoBehaviour
{
	// Token: 0x1400006A RID: 106
	// (add) Token: 0x06002C22 RID: 11298 RVA: 0x00101008 File Offset: 0x000FF208
	// (remove) Token: 0x06002C23 RID: 11299 RVA: 0x00101020 File Offset: 0x000FF220
	public static event System.Action<bool, PartyGameData> GameReadyEvent;

	// Token: 0x1400006B RID: 107
	// (add) Token: 0x06002C24 RID: 11300 RVA: 0x00101038 File Offset: 0x000FF238
	// (remove) Token: 0x06002C25 RID: 11301 RVA: 0x00101050 File Offset: 0x000FF250
	public static event System.Action ToCharacterSelectEvent;

	// Token: 0x1400006C RID: 108
	// (add) Token: 0x06002C26 RID: 11302 RVA: 0x00101068 File Offset: 0x000FF268
	// (remove) Token: 0x06002C27 RID: 11303 RVA: 0x00101080 File Offset: 0x000FF280
	public static event GameStateManager.ToOverworldEventHandler ToOverworldEvent;

	// Token: 0x1400006D RID: 109
	// (add) Token: 0x06002C28 RID: 11304 RVA: 0x00101098 File Offset: 0x000FF298
	// (remove) Token: 0x06002C29 RID: 11305 RVA: 0x001010B0 File Offset: 0x000FF2B0
	public static event System.Action<DungeonModel, bool> ToDungeonEvent;

	// Token: 0x1400006E RID: 110
	// (add) Token: 0x06002C2A RID: 11306 RVA: 0x001010C8 File Offset: 0x000FF2C8
	// (remove) Token: 0x06002C2B RID: 11307 RVA: 0x001010E0 File Offset: 0x000FF2E0
	public static event System.Action ToSpiritRealmEvent;

	// Token: 0x1400006F RID: 111
	// (add) Token: 0x06002C2C RID: 11308 RVA: 0x001010F8 File Offset: 0x000FF2F8
	// (remove) Token: 0x06002C2D RID: 11309 RVA: 0x00101110 File Offset: 0x000FF310
	public static event System.Action ToGachaMachineEvent;

	// Token: 0x06002C2E RID: 11310 RVA: 0x00101128 File Offset: 0x000FF328
	public static void Initialize()
	{
		if (null == GameStateManager.sInstance)
		{
			GameStateManager.sGameObject = new GameObject();
			GameStateManager.sGameObject.name = "GameStateManager";
			UnityEngine.Object.DontDestroyOnLoad(GameStateManager.sGameObject);
			GameStateManager.sInstance = GameStateManager.sGameObject.AddComponent<GameStateManager>();
		}
	}

	// Token: 0x17000611 RID: 1553
	// (get) Token: 0x06002C2F RID: 11311 RVA: 0x00101178 File Offset: 0x000FF378
	public static GameStateManager Instance
	{
		get
		{
			return GameStateManager.sInstance;
		}
	}

	// Token: 0x06002C30 RID: 11312 RVA: 0x00101180 File Offset: 0x000FF380
	public static void GameReady(bool isHost, PartyGameData data)
	{
		if (GameStateManager.GameReadyEvent != null)
		{
			GameStateManager.GameReadyEvent(isHost, data);
		}
		else
		{
			UnityEngine.Debug.LogWarning("Got game ready event, but nobody is listening");
		}
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x001011A8 File Offset: 0x000FF3A8
	public static void ToCharacterSelect()
	{
		FusionChatManager manager = Hub.Instance.GetManager<FusionChatManager>();
		if (manager != null)
		{
			manager.ClearNotifications();
			manager.SetGlobalNotifications(false);
		}
		if (GameStateManager.ToCharacterSelectEvent != null)
		{
			GameStateManager.ToCharacterSelectEvent();
		}
		else
		{
			UnityEngine.Debug.LogWarning("Got a ToCharacterSelect event, bu tnobody is listening");
		}
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x001011F8 File Offset: 0x000FF3F8
	public static void ToOverworld(bool dungeonCompleted, OverworldRegionModel requiredRegion, int spawnAtWaypoint = -1, POILocator? travelTarget = null, FusionStarSystem mapStarSystem = null)
	{
		if (GameStateManager.ToOverworldEvent != null)
		{
			GameStateManager.ToOverworldEvent(dungeonCompleted, requiredRegion, spawnAtWaypoint, travelTarget, mapStarSystem);
		}
		else
		{
			UnityEngine.Debug.LogWarning("Got a ToOverworld event, but nobody is listening");
		}
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x00101224 File Offset: 0x000FF424
	public static void ToDungeon(DungeonModel dungeon, bool isStoryDungeon = false)
	{
		if (GameStateManager.ToDungeonEvent != null)
		{
			GameStateManager.ToDungeonEvent(dungeon, isStoryDungeon);
		}
		else
		{
			UnityEngine.Debug.LogWarning("Got a ToDungeon event, but nobody is listening");
		}
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x0010124C File Offset: 0x000FF44C
	public static void ToSpiritRealm()
	{
		if (GameStateManager.ToSpiritRealmEvent != null)
		{
			GameStateManager.ToSpiritRealmEvent();
		}
		else
		{
			UnityEngine.Debug.LogWarning("Got a ToSpiritRealm event, but nobody is listening");
		}
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x00101274 File Offset: 0x000FF474
	public static void ToGachaMachine()
	{
		if (GameStateManager.ToGachaMachineEvent != null)
		{
			GameStateManager.ToGachaMachineEvent();
		}
		else
		{
			UnityEngine.Debug.LogWarning("Got a ToGachaMachine event, but nobody is listening");
		}
	}

	// Token: 0x17000612 RID: 1554
	// (get) Token: 0x06002C36 RID: 11318 RVA: 0x0010129C File Offset: 0x000FF49C
	public static bool HasSparxGame
	{
		get
		{
			return GameStateManager.sInstance._eState == eGameState.Dungeon || GameStateManager.sInstance._eState == eGameState.Town;
		}
	}

	// Token: 0x17000613 RID: 1555
	// (get) Token: 0x06002C37 RID: 11319 RVA: 0x001012CC File Offset: 0x000FF4CC
	// (set) Token: 0x06002C38 RID: 11320 RVA: 0x001012D4 File Offset: 0x000FF4D4
	public CodeObjectManager ObjectManager { get; set; }

	// Token: 0x17000614 RID: 1556
	// (get) Token: 0x06002C39 RID: 11321 RVA: 0x001012E0 File Offset: 0x000FF4E0
	public eGameState State
	{
		get
		{
			return this._eState;
		}
	}

	// Token: 0x17000615 RID: 1557
	// (get) Token: 0x06002C3A RID: 11322 RVA: 0x001012E8 File Offset: 0x000FF4E8
	// (set) Token: 0x06002C3B RID: 11323 RVA: 0x001012F0 File Offset: 0x000FF4F0
	public bool BackButtonLock { get; set; }

	// Token: 0x17000616 RID: 1558
	// (get) Token: 0x06002C3C RID: 11324 RVA: 0x001012FC File Offset: 0x000FF4FC
	public bool StateIsReady
	{
		get
		{
			return this._stateIsReady;
		}
	}

	// Token: 0x17000617 RID: 1559
	// (get) Token: 0x06002C3D RID: 11325 RVA: 0x00101304 File Offset: 0x000FF504
	public bool IsInDungeon
	{
		get
		{
			return this.GetCurrentDungeon() != null;
		}
	}

	// Token: 0x17000618 RID: 1560
	// (get) Token: 0x06002C3E RID: 11326 RVA: 0x00101314 File Offset: 0x000FF514
	public bool IsInHostileDungeon
	{
		get
		{
			DungeonModel currentDungeon = this.GetCurrentDungeon();
			return !(currentDungeon == null) && !currentDungeon.isSafeZone;
		}
	}

	// Token: 0x17000619 RID: 1561
	// (get) Token: 0x06002C3F RID: 11327 RVA: 0x00101340 File Offset: 0x000FF540
	public bool SkipSuccessWindow
	{
		get
		{
			DungeonModel currentDungeon = this.GetCurrentDungeon();
			return !(currentDungeon == null) && currentDungeon.skipSuccessWindow;
		}
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x00101368 File Offset: 0x000FF568
	public T GetGameState<T>() where T : GameState
	{
		return this._state as T;
	}

	// Token: 0x06002C41 RID: 11329 RVA: 0x0010137C File Offset: 0x000FF57C
	public void SetGameState<T>(System.Action<T> transition = null) where T : GameState
	{
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.GameStateAboutToChange));
		GameUtils.ClearResultCaches();
		this.BackButtonLock = true;
		T newStateObj = typeof(T).GetConstructor(Type.EmptyTypes).Invoke(null) as T;
		GameStateAttribute gameStateAttribute = typeof(T).GetCustomAttributes(typeof(GameStateAttribute), false)[0] as GameStateAttribute;
		eGameState newState = gameStateAttribute.State;
		base.StopAllCoroutines();
		if (UIHierarchyHelper.Instance != null)
		{
			UIHierarchyHelper.Instance.EnableUIInteraction(true);
		}
		if (transition != null)
		{
			transition(newStateObj);
		}
		GameState oldStateObj = this._state;
		System.Action action = delegate()
		{
			if (this._state != null)
			{
				GameUtils.LeaveCrittercismBreadcrumb("State Change: " + this._eState.ToString() + " -> " + newState.ToString());
			}
			eGameState eState = this._eState;
			this._eState = newState;
			this._state = newStateObj;
			global::PerformanceManager.Instance.OnGameStateTransition(newState);
			if (this.ObjectManager != null)
			{
				this.ObjectManager.End();
			}
			this.ObjectManager = new CodeObjectManager();
			this.ObjectManager.Start();
			this._stateIsReady = false;
			eGameState oldStateEnum = eGameState.None;
			if (oldStateObj != null)
			{
				GameStateAttribute gameStateAttribute2 = oldStateObj.GetType().GetCustomAttributes(typeof(GameStateAttribute), false)[0] as GameStateAttribute;
				oldStateEnum = gameStateAttribute2.State;
			}
			this.StartCoroutine(this.PlayStartCoroutine(newStateObj, oldStateEnum, delegate
			{
				this._stateIsReady = true;
				this.StartCoroutine(this.DelayBackButtonUnlock());
			}));
			EventManager.instance.Raise(new GameStateChangedEvent(eState, newState));
		};
		if (oldStateObj != null)
		{
			oldStateObj.End(newStateObj, action);
		}
		else
		{
			action();
		}
	}

	// Token: 0x06002C42 RID: 11330 RVA: 0x00101484 File Offset: 0x000FF684
	private IEnumerator DelayBackButtonUnlock()
	{
		yield return new WaitForSeconds(5f);
		this.BackButtonLock = false;
		yield break;
	}

	// Token: 0x06002C43 RID: 11331 RVA: 0x001014A0 File Offset: 0x000FF6A0
	public void Update()
	{
		if (this._state != null && this._stateIsReady)
		{
			this._state.Update();
		}
	}

	// Token: 0x06002C44 RID: 11332 RVA: 0x001014C4 File Offset: 0x000FF6C4
	public DungeonModel GetCurrentDungeon()
	{
		if (this._eState != eGameState.Dungeon && this._eState != eGameState.Town)
		{
			return null;
		}
		return (this._state as GameStateDungeon).Dungeon;
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x001014FC File Offset: 0x000FF6FC
	public HashSet<eZoneSet> GetCurrentZoneSets()
	{
		GameStateDungeon gameState = this.GetGameState<GameStateDungeon>();
		return (gameState != null) ? gameState.ZoneSets : null;
	}

	// Token: 0x06002C46 RID: 11334 RVA: 0x00101524 File Offset: 0x000FF724
	public SocketDataSet GetCurrentSocketData()
	{
		GameStateDungeon gameState = this.GetGameState<GameStateDungeon>();
		return (gameState != null) ? gameState.SocketData : null;
	}

	// Token: 0x06002C47 RID: 11335 RVA: 0x0010154C File Offset: 0x000FF74C
	public LevelDescriptor.LayoutInformation GetCurrentLayoutInformation()
	{
		GameStateDungeon gameState = this.GetGameState<GameStateDungeon>();
		return (gameState != null) ? gameState.LayoutInformation : null;
	}

	// Token: 0x06002C48 RID: 11336 RVA: 0x00101574 File Offset: 0x000FF774
	public int GetDungeonLevel()
	{
		if (this._eState != eGameState.Dungeon && this._eState != eGameState.Town)
		{
			return 1;
		}
		return (this._state as GameStateDungeon).DungeonLevel;
	}

	// Token: 0x06002C49 RID: 11337 RVA: 0x001015AC File Offset: 0x000FF7AC
	public FusionGlobalSettingsData.DungeonScalars GetDungeonScalars()
	{
		return this.GetDungeonScalars(this.GetDungeonLevel());
	}

	// Token: 0x06002C4A RID: 11338 RVA: 0x001015BC File Offset: 0x000FF7BC
	public FusionGlobalSettingsData.DungeonScalars GetDungeonScalars(int level)
	{
		Dictionary<int, FusionGlobalSettingsData.DungeonScalars> dungeonScalers = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.dungeonScalers;
		FusionGlobalSettingsData.DungeonScalars result;
		if (dungeonScalers.ContainsKey(level))
		{
			result = dungeonScalers[level];
		}
		else
		{
			UnityEngine.Debug.LogError("No dungeon scalars found for level " + level);
			result = new FusionGlobalSettingsData.DungeonScalars((float)level, (float)level, (float)level);
		}
		return result;
	}

	// Token: 0x06002C4B RID: 11339 RVA: 0x0010161C File Offset: 0x000FF81C
	private void Awake()
	{
		if (this._gameStateTypes == null)
		{
			this._gameStateTypes = new Dictionary<eGameState, Type>();
			Assembly assembly = Assembly.GetAssembly(typeof(GameState));
			foreach (Type type in assembly.GetTypes())
			{
				if (type.IsSubclassOf(typeof(GameState)))
				{
					GameStateAttribute gameStateAttribute = (GameStateAttribute)type.GetCustomAttributes(typeof(GameStateAttribute), false)[0];
					this._gameStateTypes.Add(gameStateAttribute.State, type);
				}
			}
		}
		MultiplayerSession.InitRPCs();
		this.SetGameState<GameStateStart>(null);
	}

	// Token: 0x06002C4C RID: 11340 RVA: 0x001016BC File Offset: 0x000FF8BC
	private IEnumerator PlayStartCoroutine(GameState newState, eGameState oldStateEnum, System.Action onReady)
	{
		yield return null;
		Assets.UnloadDynamicBundles();
		Assets.FlushAllAndUnload();
		yield return base.StartCoroutine(newState.Start(oldStateEnum, onReady));
		yield break;
	}

	// Token: 0x04003543 RID: 13635
	private static GameObject sGameObject;

	// Token: 0x04003544 RID: 13636
	private static GameStateManager sInstance;

	// Token: 0x04003545 RID: 13637
	private eGameState _eState;

	// Token: 0x04003546 RID: 13638
	private Dictionary<eGameState, Type> _gameStateTypes;

	// Token: 0x04003547 RID: 13639
	private GameState _state;

	// Token: 0x04003548 RID: 13640
	private bool _stateIsReady;

	// Token: 0x02000B85 RID: 2949
	// (Invoke) Token: 0x06005950 RID: 22864
	public delegate void ToOverworldEventHandler(bool dungeonCompleted, OverworldRegionModel requiredRegion, int spawnAtWaypoint, POILocator? travelTarget, FusionStarSystem mapStarSystem);
}
