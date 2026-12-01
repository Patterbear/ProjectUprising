using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using Fabric;
using UnityEngine;

// Token: 0x0200042D RID: 1069
public class FusionAudio : MonoBehaviour
{
	// Token: 0x170004C7 RID: 1223
	// (get) Token: 0x0600220D RID: 8717 RVA: 0x000D12AC File Offset: 0x000CF4AC
	// (set) Token: 0x0600220E RID: 8718 RVA: 0x000D12B4 File Offset: 0x000CF4B4
	public static FusionAudio.eEvent LastGlobalMusicEvent
	{
		get
		{
			return FusionAudio._lastGlobalMusicEvent;
		}
		set
		{
			FusionAudio._lastGlobalMusicEvent = value;
		}
	}

	// Token: 0x170004C8 RID: 1224
	// (get) Token: 0x0600220F RID: 8719 RVA: 0x000D12BC File Offset: 0x000CF4BC
	public static FusionAudio.eEvent LastAmbienceEvent
	{
		get
		{
			return FusionAudio._lastAmbienceEvent;
		}
	}

	// Token: 0x170004C9 RID: 1225
	// (get) Token: 0x06002210 RID: 8720 RVA: 0x000D12C4 File Offset: 0x000CF4C4
	public static string[] EventDisplayNames
	{
		get
		{
			if (FusionAudio._eventDisplayNames == null)
			{
				List<string> list = new List<string>();
				Array values = Enum.GetValues(typeof(FusionAudio.eEvent));
				foreach (object obj in values)
				{
					FusionAudio.eEvent evt = (FusionAudio.eEvent)((int)obj);
					list.Add(FusionAudio.EventString(evt));
				}
				FusionAudio._eventDisplayNames = list.ToArray();
			}
			return FusionAudio._eventDisplayNames;
		}
	}

	// Token: 0x170004CA RID: 1226
	// (get) Token: 0x06002211 RID: 8721 RVA: 0x000D1368 File Offset: 0x000CF568
	public static string[] DialogueEventDisplayNames
	{
		get
		{
			if (FusionAudio._dialogueEventDisplayNames == null)
			{
				Dictionary<FusionAudio.eDialogueEvent, string>.ValueCollection valueCollection = new Dictionary<FusionAudio.eDialogueEvent, string>.ValueCollection(FusionAudio.DialogueEventDisplayNameDict);
				FusionAudio._dialogueEventDisplayNames = new string[valueCollection.Count];
				valueCollection.CopyTo(FusionAudio._dialogueEventDisplayNames, 0);
			}
			return FusionAudio._dialogueEventDisplayNames;
		}
	}

	// Token: 0x170004CB RID: 1227
	// (get) Token: 0x06002212 RID: 8722 RVA: 0x000D13AC File Offset: 0x000CF5AC
	// (set) Token: 0x06002213 RID: 8723 RVA: 0x000D13B4 File Offset: 0x000CF5B4
	public static bool EnableCombatMusic
	{
		get
		{
			return FusionAudio._enableCombatMusic;
		}
		set
		{
			FusionAudio._enableCombatMusic = value;
		}
	}

	// Token: 0x170004CC RID: 1228
	// (get) Token: 0x06002214 RID: 8724 RVA: 0x000D13BC File Offset: 0x000CF5BC
	public static Dictionary<FusionAudio.eDialogueEvent, string> DialogueEventDisplayNameDict
	{
		get
		{
			if (FusionAudio._dialogueEventDisplayNameDict == null)
			{
				FusionAudio._dialogueEventDisplayNameDict = new Dictionary<FusionAudio.eDialogueEvent, string>();
				Array values = Enum.GetValues(typeof(FusionAudio.eDialogueEvent));
				foreach (object obj in values)
				{
					FusionAudio.eDialogueEvent eDialogueEvent = (FusionAudio.eDialogueEvent)((int)obj);
					string text = FusionAudio.DialogueEventString(eDialogueEvent, true);
					if (!text.EndsWith("/M"))
					{
						if (text.EndsWith("/F"))
						{
							text = text.Remove(text.Length - 2);
						}
						if (!FusionAudio._dialogueEventDisplayNameDict.ContainsKey(eDialogueEvent))
						{
							FusionAudio._dialogueEventDisplayNameDict.Add(eDialogueEvent, text);
						}
						else
						{
							FusionAudio.LogError("Error: Enum value of dialog event " + text + " conflicts with " + FusionAudio._dialogueEventDisplayNameDict[eDialogueEvent]);
						}
					}
				}
			}
			return FusionAudio._dialogueEventDisplayNameDict;
		}
	}

	// Token: 0x170004CD RID: 1229
	// (get) Token: 0x06002215 RID: 8725 RVA: 0x000D14C8 File Offset: 0x000CF6C8
	// (set) Token: 0x06002216 RID: 8726 RVA: 0x000D14D0 File Offset: 0x000CF6D0
	public static eAudioEnvironment CurrentAudioEnvironment
	{
		get
		{
			return FusionAudio._currentAudioEnvironment;
		}
		set
		{
			FusionAudio._currentAudioEnvironment = value;
		}
	}

	// Token: 0x170004CE RID: 1230
	// (get) Token: 0x06002217 RID: 8727 RVA: 0x000D14D8 File Offset: 0x000CF6D8
	// (set) Token: 0x06002218 RID: 8728 RVA: 0x000D14E0 File Offset: 0x000CF6E0
	public static Hashtable CurrentGroundTypes
	{
		get
		{
			return FusionAudio._currentGroundTypes;
		}
		set
		{
			FusionAudio._currentGroundTypes = value;
		}
	}

	// Token: 0x170004CF RID: 1231
	// (get) Token: 0x06002219 RID: 8729 RVA: 0x000D14E8 File Offset: 0x000CF6E8
	public static FusionAudio.eEvent LastDungeonMusicEvent
	{
		get
		{
			return FusionAudio._lastDungeonMusicEvent;
		}
	}

	// Token: 0x170004D0 RID: 1232
	// (get) Token: 0x0600221A RID: 8730 RVA: 0x000D14F0 File Offset: 0x000CF6F0
	// (set) Token: 0x0600221B RID: 8731 RVA: 0x000D14F8 File Offset: 0x000CF6F8
	public static FusionAudio.eDungeonMusicLevel LastDungeonMusicLevel
	{
		get
		{
			return FusionAudio._lastDungeonMusicLevel;
		}
		set
		{
			FusionAudio._lastDungeonMusicLevel = value;
		}
	}

	// Token: 0x170004D1 RID: 1233
	// (get) Token: 0x0600221C RID: 8732 RVA: 0x000D1500 File Offset: 0x000CF700
	// (set) Token: 0x0600221D RID: 8733 RVA: 0x000D1508 File Offset: 0x000CF708
	public static string LastZonePrefix
	{
		get
		{
			return FusionAudio._lastZonePrefix;
		}
		set
		{
			FusionAudio._lastZonePrefix = value;
			FusionAudio.LogDebugInfo(string.Format("Zone Prefix is now {0}", FusionAudio._lastZonePrefix));
			if (FusionAudio._lastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Unknown && GameStateManager.Instance.State == eGameState.Dungeon && FusionAudio.EnableCombatMusic)
			{
				FusionAudio.ResetMusic();
				Coroutines.Run(FusionAudio.PostMusicSoundEvent(FusionAudio.eDungeonMusicLevel.Lo, true));
			}
		}
	}

	// Token: 0x170004D2 RID: 1234
	// (get) Token: 0x0600221E RID: 8734 RVA: 0x000D1568 File Offset: 0x000CF768
	public static float DefaultFadeTime
	{
		get
		{
			return FusionAudio._defaultFadeTime;
		}
	}

	// Token: 0x0600221F RID: 8735 RVA: 0x000D1570 File Offset: 0x000CF770
	public static bool PostEvent(FusionAudio.eEvent evt, bool play = true)
	{
		if (Fabric.EventManager.Instance == null || evt == FusionAudio.eEvent.None)
		{
			return false;
		}
		string text = FusionAudio.EventString(evt);
		if (text == null)
		{
			return false;
		}
		EventAction eventAction = (!play) ? EventAction.StopSound : EventAction.PlaySound;
		bool result = Fabric.EventManager.Instance.PostEvent(text, eventAction);
		FusionAudio.LogSound(string.Format("{0}: {1}", (!play) ? "Stop" : "Play", text));
		return result;
	}

	// Token: 0x06002220 RID: 8736 RVA: 0x000D15E8 File Offset: 0x000CF7E8
	public static bool PostEvent(FusionAudio.eEvent evt, GameObject parentGameObject)
	{
		if (Fabric.EventManager.Instance == null || evt == FusionAudio.eEvent.None)
		{
			return false;
		}
		string text = FusionAudio.EventString(evt);
		if (text == null)
		{
			return false;
		}
		bool result = Fabric.EventManager.Instance.PostEvent(text, parentGameObject);
		FusionAudio.LogSound(string.Format("Play: {0}   ({1})", text, parentGameObject.name));
		return result;
	}

	// Token: 0x06002221 RID: 8737 RVA: 0x000D1640 File Offset: 0x000CF840
	public static bool PostEvent(FusionAudio.eEvent evt, GameObject parentGameObject, bool play)
	{
		if (Fabric.EventManager.Instance == null || evt == FusionAudio.eEvent.None)
		{
			return false;
		}
		string text = FusionAudio.EventString(evt);
		if (text == null)
		{
			return false;
		}
		EventAction eventAction = (!play) ? EventAction.StopSound : EventAction.PlaySound;
		bool result = Fabric.EventManager.Instance.PostEvent(text, eventAction, null, parentGameObject);
		FusionAudio.LogSound(string.Format("{0}: {1}   ({2})", (!play) ? "Stop" : "Play", text, parentGameObject.name));
		return result;
	}

	// Token: 0x06002222 RID: 8738 RVA: 0x000D16C0 File Offset: 0x000CF8C0
	public static bool PostEventStr(string eventName, GameObject parentGameObject, bool play = true)
	{
		if (Fabric.EventManager.Instance == null || string.IsNullOrEmpty(eventName))
		{
			return false;
		}
		string text = eventName.Replace("_", "/");
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		EventAction eventAction = (!play) ? EventAction.StopSound : EventAction.PlaySound;
		bool result = Fabric.EventManager.Instance.PostEvent(text, eventAction, null, parentGameObject);
		FusionAudio.LogSound(string.Format("{0}: {1}   ({2})", (!play) ? "Stop" : "Play", text, parentGameObject.name));
		return result;
	}

	// Token: 0x06002223 RID: 8739 RVA: 0x000D1754 File Offset: 0x000CF954
	public static string EventString(FusionAudio.eEvent evt)
	{
		if (FusionAudio._eventStrDict == null)
		{
			FusionAudio._eventStrDict = new Dictionary<FusionAudio.eEvent, string>();
		}
		if (!FusionAudio._eventStrDict.ContainsKey(evt))
		{
			string name = Enum.GetName(typeof(FusionAudio.eEvent), evt);
			if (string.IsNullOrEmpty(name))
			{
				UnityEngine.Debug.LogError("FusionAudio could not find a match for: " + evt.ToString());
				return null;
			}
			string value = name.Replace("_", "/");
			if (string.IsNullOrEmpty(value))
			{
				UnityEngine.Debug.LogError("FusionAudio slash replacement failed: " + name);
				return null;
			}
			FusionAudio._eventStrDict[evt] = value;
		}
		return FusionAudio._eventStrDict[evt];
	}

	// Token: 0x06002224 RID: 8740 RVA: 0x000D1808 File Offset: 0x000CFA08
	public static bool PostEvent(FusionAudio.eDialogueEvent evt, bool play = true)
	{
		if (Fabric.EventManager.Instance == null || evt == FusionAudio.eDialogueEvent.None)
		{
			return false;
		}
		string text = FusionAudio.DialogueEventString(evt, true);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		EventAction eventAction = (!play) ? EventAction.StopSound : EventAction.PlaySound;
		bool result = Fabric.EventManager.Instance.PostEvent(text, eventAction);
		FusionAudio.LogSound(string.Format("{0} Dialog: {1}", (!play) ? "Stop" : "Play", text));
		return result;
	}

	// Token: 0x06002225 RID: 8741 RVA: 0x000D1884 File Offset: 0x000CFA84
	public static bool PostPlayerDialogueEvent(FusionAudio.eDialogueEvent evt, PlayerController playerController, bool play = true)
	{
		if (Fabric.EventManager.Instance == null || evt == FusionAudio.eDialogueEvent.None)
		{
			return false;
		}
		int num = (int)evt;
		if (playerController.Gender == eGender.Male)
		{
			num += 1000;
		}
		num += playerController.ClassId.GetDialogueOffset();
		string text = FusionAudio.DialogueEventString((FusionAudio.eDialogueEvent)num, true);
		if (text == null)
		{
			return false;
		}
		EventAction eventAction = (!play) ? EventAction.StopSound : EventAction.PlaySound;
		bool result = Fabric.EventManager.Instance.PostEvent(text, eventAction);
		FusionAudio.LogSound(string.Format("{0} Dialog: {1}", (!play) ? "Stop" : "Play", text));
		return result;
	}

	// Token: 0x06002226 RID: 8742 RVA: 0x000D1920 File Offset: 0x000CFB20
	public static string DialogueEventString(FusionAudio.eDialogueEvent evt, bool formatForFabric = true)
	{
		string name = Enum.GetName(typeof(FusionAudio.eDialogueEvent), evt);
		if (string.IsNullOrEmpty(name))
		{
			FusionAudio.LogError("FusionAudio could not find a match for: " + evt.ToString());
			return null;
		}
		if (formatForFabric)
		{
			return name.Replace("_", "/");
		}
		return name;
	}

	// Token: 0x06002227 RID: 8743 RVA: 0x000D1984 File Offset: 0x000CFB84
	private void OnEnable()
	{
		AudioHierarchyHelper.Instance.onHelperReloaded += this.OnAudioHelperReloaded;
		CharacterPositionMonitor.OnPlayerAudioEnvironmentChangedEvent += this.OnPlayerAudioEnvironmentChangedEvent;
		CharacterPositionMonitor.GroundTypeChangedEvent += this.OnGroundTypeChangedEvent;
		global::EventManager.instance.AddListener<AllSpawnerEnemiesKilledEvent>(new global::EventManager.EventDelegate<AllSpawnerEnemiesKilledEvent>(this.OnAllSpawnerEnemiesKilled), 0);
		global::EventManager.instance.AddListener<LevelStartEvent>(new global::EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		global::EventManager.instance.AddListener<LevelEndEvent>(new global::EventManager.EventDelegate<LevelEndEvent>(this.OnLevelEnd), 0);
		GameStateManager.ToCharacterSelectEvent += FusionAudio.GoToCharacterSelect;
		GameStateManager.ToDungeonEvent += FusionAudio.GoToDungeon;
		GameStateManager.ToOverworldEvent += FusionAudio.GoToOverworld;
		GameStateManager.ToGachaMachineEvent += FusionAudio.GoToGachaMachine;
		GameStateManager.ToSpiritRealmEvent += FusionAudio.GoToSpiritRealm;
	}

	// Token: 0x06002228 RID: 8744 RVA: 0x000D1A64 File Offset: 0x000CFC64
	private void OnDisable()
	{
		AudioHierarchyHelper.Instance.onHelperReloaded -= this.OnAudioHelperReloaded;
		CharacterPositionMonitor.OnPlayerAudioEnvironmentChangedEvent -= this.OnPlayerAudioEnvironmentChangedEvent;
		CharacterPositionMonitor.GroundTypeChangedEvent -= this.OnGroundTypeChangedEvent;
		global::EventManager.instance.RemoveListener<AllSpawnerEnemiesKilledEvent>(new global::EventManager.EventDelegate<AllSpawnerEnemiesKilledEvent>(this.OnAllSpawnerEnemiesKilled));
		GameStateManager.ToCharacterSelectEvent -= FusionAudio.GoToCharacterSelect;
		GameStateManager.ToDungeonEvent -= FusionAudio.GoToDungeon;
		GameStateManager.ToOverworldEvent -= FusionAudio.GoToOverworld;
		GameStateManager.ToGachaMachineEvent -= FusionAudio.GoToGachaMachine;
		GameStateManager.ToSpiritRealmEvent -= FusionAudio.GoToSpiritRealm;
	}

	// Token: 0x06002229 RID: 8745 RVA: 0x000D1B14 File Offset: 0x000CFD14
	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
		AudioListener.volume = ((!UserData.AudioEnabled) ? 0f : 1f);
	}

	// Token: 0x0600222A RID: 8746 RVA: 0x000D1B48 File Offset: 0x000CFD48
	public static void ShutDown()
	{
		FusionAudio._cameraComponent = null;
		FusionAudio._localPlayerTargetingComponent = null;
		FusionAudio._localPlayerCombatController = null;
		FusionAudio._playerObject = null;
	}

	// Token: 0x0600222B RID: 8747 RVA: 0x000D1B64 File Offset: 0x000CFD64
	public static void InitLocalPlayer()
	{
		FusionAudio._playerObject = global::PlayerManager.LocalPlayerController();
		if (FusionAudio._playerObject != null)
		{
			FusionAudio._playerTransform = FusionAudio._playerObject.transform;
			FusionAudio._localPlayerTargetingComponent = FusionAudio._playerObject.Targeting;
			FusionAudio._localPlayerCombatController = FusionAudio._playerObject.CombatController;
			if (FusionAudio._localPlayerTargetingComponent == null || FusionAudio._localPlayerCombatController == null)
			{
				FusionAudio.LogWarning("FusionAudio could not obtain local player components");
				return;
			}
		}
	}

	// Token: 0x0600222C RID: 8748 RVA: 0x000D1BE4 File Offset: 0x000CFDE4
	public static void InitCamera(PlayerCameraComponent cameraComponent)
	{
		FusionAudio._cameraComponent = cameraComponent;
	}

	// Token: 0x0600222D RID: 8749 RVA: 0x000D1BEC File Offset: 0x000CFDEC
	private void Update()
	{
		if (FusionAudio._cameraComponent != null)
		{
			base.gameObject.transform.rotation = FusionAudio._cameraComponent.gameObject.transform.rotation;
			if (FusionAudio._cameraComponent.IsCinematicActive)
			{
				base.gameObject.transform.position = FusionAudio._cameraComponent.gameObject.transform.position;
			}
			else if (FusionAudio._playerTransform != null)
			{
				base.gameObject.transform.position = FusionAudio._playerTransform.position;
			}
		}
		if (GameStateManager.Instance.State == eGameState.Dungeon && FusionAudio._localPlayerCombatController != null)
		{
			bool flag = this.IsValidTargetForCombatMusic(FusionAudio._localPlayerTargetingComponent.AttackTarget);
			if (flag)
			{
				FusionAudio._lastAttackTarget = FusionAudio._localPlayerTargetingComponent.AttackTarget;
			}
			if ((flag || FusionAudio._localPlayerCombatController.IsInCombat) && (FusionAudio._lastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Lo || FusionAudio._lastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Unknown))
			{
				Coroutines.Run(FusionAudio.PostMusicSoundEvent(FusionAudio.eDungeonMusicLevel.Med, true));
				return;
			}
		}
	}

	// Token: 0x0600222E RID: 8750 RVA: 0x000D1D10 File Offset: 0x000CFF10
	private void OnAllSpawnerEnemiesKilled(AllSpawnerEnemiesKilledEvent evt)
	{
		bool flag = false;
		if (null != FusionAudio._localPlayerCombatController && null != FusionAudio._localPlayerTargetingComponent && !FusionAudio._localPlayerCombatController.IsInCombat)
		{
			if (FusionAudio._localPlayerTargetingComponent.AttackTarget == null)
			{
				flag = true;
			}
			else
			{
				EnemyController component = FusionAudio._localPlayerTargetingComponent.AttackTarget.GetComponent<EnemyController>();
				if (component == null)
				{
					flag = true;
				}
				else if (null != component.ParentSpawnerLoc && null != component.ParentSpawnerLoc.Spawner && component.ParentSpawnerLoc.Spawner.gameObject == evt.spawner)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			if (FusionAudio.LastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Hi)
			{
				FusionAudio.PostStingerWinBoss();
				Coroutines.Run(FusionAudio.PostMusicSoundEvent(FusionAudio.eDungeonMusicLevel.Resolution, true));
			}
			else
			{
				FusionAudio.PostStingerWin();
				Coroutines.Run(FusionAudio.PostMusicSoundEvent(FusionAudio.eDungeonMusicLevel.Lo, true));
			}
		}
	}

	// Token: 0x0600222F RID: 8751 RVA: 0x000D1E10 File Offset: 0x000D0010
	private void OnAudioHelperReloaded()
	{
		FusionAudio._currentAudioEnvironment = eAudioEnvironment.Unknown;
	}

	// Token: 0x06002230 RID: 8752 RVA: 0x000D1E18 File Offset: 0x000D0018
	private void OnLevelStart(LevelStartEvent evt)
	{
		FusionAudio.PostGameStateChangeEvent(FusionAudio.eEvent.GameState_LevelStart);
	}

	// Token: 0x06002231 RID: 8753 RVA: 0x000D1E28 File Offset: 0x000D0028
	private void OnLevelEnd(LevelEndEvent evt)
	{
		FusionAudio.PostGameStateChangeEvent(FusionAudio.eEvent.GameState_LevelEnd);
	}

	// Token: 0x06002232 RID: 8754 RVA: 0x000D1E38 File Offset: 0x000D0038
	private static void GoToCharacterSelect()
	{
		FusionAudio.PostGameStateChangeEvent(FusionAudio.eEvent.GameState_ToCharacterSelect);
	}

	// Token: 0x06002233 RID: 8755 RVA: 0x000D1E48 File Offset: 0x000D0048
	private static void GoToDungeon(DungeonModel dungeon, bool unused)
	{
		FusionAudio.PostGameStateChangeEvent(FusionAudio.eEvent.GameState_ToDungeon);
	}

	// Token: 0x06002234 RID: 8756 RVA: 0x000D1E58 File Offset: 0x000D0058
	private static void GoToOverworld(bool dungeonCompleted, OverworldRegionModel overworldRegion, int spawnAtWaypoint, POILocator? travelTarget, FusionStarSystem mapStarSystem)
	{
		FusionAudio.PostGameStateChangeEvent(FusionAudio.eEvent.GameState_ToOverworld);
	}

	// Token: 0x06002235 RID: 8757 RVA: 0x000D1E68 File Offset: 0x000D0068
	public static void StartDungeonEndSequence()
	{
		FusionAudio.PostGameStateChangeEvent(FusionAudio.eEvent.GameState_StartDungeonExit);
	}

	// Token: 0x06002236 RID: 8758 RVA: 0x000D1E78 File Offset: 0x000D0078
	private static void GoToGachaMachine()
	{
		FusionAudio.PostGameStateChangeEvent(FusionAudio.eEvent.GameState_ToGatchaMachine);
	}

	// Token: 0x06002237 RID: 8759 RVA: 0x000D1E88 File Offset: 0x000D0088
	private static void GoToSpiritRealm()
	{
		FusionAudio.PostGameStateChangeEvent(FusionAudio.eEvent.GameState_ToSpiritRealm);
	}

	// Token: 0x06002238 RID: 8760 RVA: 0x000D1E98 File Offset: 0x000D0098
	private static bool PostGameStateChangeEvent(FusionAudio.eEvent evt)
	{
		if (Fabric.EventManager.Instance == null || evt == FusionAudio.eEvent.None)
		{
			return false;
		}
		string text = FusionAudio.EventString(evt);
		if (text == null)
		{
			return false;
		}
		bool result = Fabric.EventManager.Instance.PostEvent(text, EventAction.Ignore);
		FusionAudio.LogGameState(string.Format("Posted state change event: {0}", text));
		return result;
	}

	// Token: 0x06002239 RID: 8761 RVA: 0x000D1EEC File Offset: 0x000D00EC
	private void OnPlayerAudioEnvironmentChangedEvent(eAudioEnvironment environmentType)
	{
		FusionAudio.LastZonePrefix = environmentType.ToString();
		FusionAudio.LogDebugInfo(string.Format("PlayerAudioEnvironment is now {0}", FusionAudio.LastZonePrefix));
		if (FusionAudio._currentAudioEnvironment == eAudioEnvironment.Unknown && environmentType != eAudioEnvironment.Unknown)
		{
			FusionAudio._currentAudioEnvironment = environmentType;
			FusionAudio._lastChangeEnvironmentTimestamp = UnityEngine.Time.time;
			if (this.PostAmbientSoundEvent(FusionAudio._lastZonePrefix, true))
			{
				this._lastAmbientEventNameRoot = FusionAudio._lastZonePrefix;
			}
			return;
		}
		if (environmentType != FusionAudio._currentAudioEnvironment && UnityEngine.Time.time >= 1.8f + FusionAudio._lastChangeEnvironmentTimestamp)
		{
			FusionAudio._currentAudioEnvironment = environmentType;
			FusionAudio._lastChangeEnvironmentTimestamp = UnityEngine.Time.time;
			if (!string.IsNullOrEmpty(this._lastAmbientEventNameRoot))
			{
				this.PostAmbientSoundEvent(this._lastAmbientEventNameRoot, false);
			}
			if (this.PostAmbientSoundEvent(FusionAudio._lastZonePrefix, true))
			{
				this._lastAmbientEventNameRoot = FusionAudio._lastZonePrefix;
			}
		}
	}

	// Token: 0x0600223A RID: 8762 RVA: 0x000D1FC4 File Offset: 0x000D01C4
	private bool PostAmbientSoundEvent(string strRoot, bool play = true)
	{
		string ambientEventName = this.GetAmbientEventName(strRoot);
		if (string.IsNullOrEmpty(ambientEventName))
		{
			FusionAudio.LogWarning("PostAmbientSoundEvent: empty string passed");
			return false;
		}
		FusionAudio.eEvent eEvent;
		try
		{
			eEvent = (FusionAudio.eEvent)((int)Enum.Parse(typeof(FusionAudio.eEvent), ambientEventName));
		}
		catch (Exception)
		{
			FusionAudio.LogWarning("PostAmbientSoundEvent: " + ambientEventName + " is not a valid sound tag!");
			return false;
		}
		FusionAudio._lastAmbienceEvent = eEvent;
		return FusionAudio.PostEvent(eEvent, play);
	}

	// Token: 0x0600223B RID: 8763 RVA: 0x000D2058 File Offset: 0x000D0258
	private string GetAmbientEventName(string strEnvironment)
	{
		if (strEnvironment == string.Empty || strEnvironment == "Unknown")
		{
			return string.Empty;
		}
		string str = string.Empty;
		if (GameStateManager.Instance.State == eGameState.Dungeon || GameStateManager.Instance.State == eGameState.Town)
		{
			str = "Level_";
		}
		else
		{
			if (GameStateManager.Instance.State != eGameState.Overworld)
			{
				return string.Empty;
			}
			str = "OW_";
		}
		return "Ambience_" + str + strEnvironment;
	}

	// Token: 0x0600223C RID: 8764 RVA: 0x000D20EC File Offset: 0x000D02EC
	public static IEnumerator PostMusicSoundEvent(FusionAudio.eDungeonMusicLevel level = FusionAudio.eDungeonMusicLevel.Lo, bool play = true)
	{
		if (!FusionAudio.EnableCombatMusic)
		{
			yield break;
		}
		if (FusionAudio._lastDungeonMusicLevel == level)
		{
			yield break;
		}
		if (GameStateManager.Instance.State != eGameState.Dungeon && GameStateManager.Instance.State != eGameState.Town)
		{
			yield break;
		}
		if (level == FusionAudio.eDungeonMusicLevel.Med && FusionAudio._lastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Hi)
		{
			yield break;
		}
		while (FusionAudio.LastZonePrefix == string.Empty)
		{
			yield return null;
		}
		string evtName = string.Empty;
		if (level == FusionAudio.eDungeonMusicLevel.Resolution)
		{
			evtName = "Music_Level_Resolution";
		}
		else
		{
			evtName = FusionAudio.GetDungeonMusicEventName(FusionAudio._lastZonePrefix, level);
			if (string.IsNullOrEmpty(evtName))
			{
				FusionAudio.LogWarning("PostMusicSoundEvent: could not resolve event name");
				yield break;
			}
		}
		FusionAudio.eEvent musicEvent;
		try
		{
			musicEvent = (FusionAudio.eEvent)((int)Enum.Parse(typeof(FusionAudio.eEvent), evtName));
		}
		catch (Exception)
		{
			FusionAudio.LogWarning("PostMusicSoundEvent: could not resolve event from event name! (" + evtName + ")");
			yield break;
		}
		if (FusionAudio._lastDungeonMusicEvent != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(FusionAudio._lastDungeonMusicEvent, false);
		}
		FusionAudio.PostEvent(musicEvent, play);
		if (FusionAudio._lastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Hi && level != FusionAudio.eDungeonMusicLevel.Resolution)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.Music_Level_Victory, true);
		}
		FusionAudio.LastDungeonMusicLevel = level;
		FusionAudio._lastDungeonMusicEvent = musicEvent;
		yield break;
	}

	// Token: 0x0600223D RID: 8765 RVA: 0x000D211C File Offset: 0x000D031C
	public static string GetDungeonMusicEventName(string prefix, FusionAudio.eDungeonMusicLevel level)
	{
		if (string.IsNullOrEmpty(prefix))
		{
			FusionAudio.LogWarning("GetDungeonMusicName: invalid or missing prefix!");
			return null;
		}
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (!currentDungeon)
		{
			FusionAudio.LogWarning("GetDungeonMusicEventName called without valid dungeon!");
			return string.Empty;
		}
		return "Music_Level_" + prefix + "_" + level.ToString();
	}

	// Token: 0x0600223E RID: 8766 RVA: 0x000D2184 File Offset: 0x000D0384
	private void OnAggroEvent(SpawnerEnemiesAggroEvent evt)
	{
		if (FusionAudio.LastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Hi)
		{
			return;
		}
		if (evt.isAggroStarting)
		{
			FusionAudio.LogDebugInfo("Enemeis Aggro Starting");
			if (FusionAudio._lastDungeonMusicLevel < FusionAudio.eDungeonMusicLevel.Med)
			{
				Coroutines.Run(FusionAudio.PostMusicSoundEvent(FusionAudio.eDungeonMusicLevel.Med, true));
			}
		}
		else
		{
			FusionAudio.LogDebugInfo("Enemeis Aggro Ending");
			Coroutines.Run(FusionAudio.PostMusicSoundEvent(FusionAudio.eDungeonMusicLevel.Lo, true));
		}
	}

	// Token: 0x0600223F RID: 8767 RVA: 0x000D21E8 File Offset: 0x000D03E8
	private void OnTargetChangedEvent(TargetChangedEvent evt)
	{
		if (FusionAudio.LastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Hi)
		{
			return;
		}
		if (evt == null)
		{
			FusionAudio.LogWarning("OnTargetChangedEvent: evt was null!");
			return;
		}
		if (!global::PlayerManager.IsLocalPlayer(evt.newTarget))
		{
			return;
		}
		FusionAudio.LogDebugInfo("Local Player is Targeting...");
		if ((evt.newTarget != null && this.IsValidTargetForCombatMusic(evt.newTarget) && FusionAudio._lastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Unknown) || FusionAudio._lastDungeonMusicLevel == FusionAudio.eDungeonMusicLevel.Lo)
		{
			FusionAudio.LogDebugInfo("Local Player is Targeting Enemies");
			Coroutines.Run(FusionAudio.PostMusicSoundEvent(FusionAudio.eDungeonMusicLevel.Med, true));
			return;
		}
	}

	// Token: 0x06002240 RID: 8768 RVA: 0x000D227C File Offset: 0x000D047C
	private bool IsValidTargetForCombatMusic(GameObject target)
	{
		bool flag = FusionAudio._localPlayerTargetingComponent.AttackTarget != null && (FusionAudio._localPlayerTargetingComponent.AttackTarget == FusionAudio._lastAttackTarget || FusionAudio._localPlayerTargetingComponent.AttackTarget.GetComponent<Controller>() != null);
		if (flag && FusionAudio._localPlayerTargetingComponent.AttackTarget != FusionAudio._lastAttackTarget)
		{
			BaseStatsComponent component = FusionAudio._localPlayerTargetingComponent.AttackTarget.GetComponent<BaseStatsComponent>();
			if (component.Team != eTeamId.Enemy)
			{
				flag = false;
			}
		}
		return flag;
	}

	// Token: 0x06002241 RID: 8769 RVA: 0x000D2314 File Offset: 0x000D0514
	public static void ResetMusic()
	{
		FusionAudio.LogDebugInfo("Resetting Music");
		if (FusionAudio._lastDungeonMusicEvent != FusionAudio.eEvent.None && FusionAudio._lastDungeonMusicLevel != FusionAudio.eDungeonMusicLevel.Hi)
		{
			FusionAudio.PostEvent(FusionAudio._lastDungeonMusicEvent, false);
			FusionAudio._lastDungeonMusicEvent = FusionAudio.eEvent.None;
			FusionAudio._lastDungeonMusicLevel = FusionAudio.eDungeonMusicLevel.Unknown;
		}
	}

	// Token: 0x06002242 RID: 8770 RVA: 0x000D2350 File Offset: 0x000D0550
	public static void StopAmbience()
	{
		if (FusionAudio._lastAmbienceEvent != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(FusionAudio._lastAmbienceEvent, false);
			FusionAudio._lastAmbienceEvent = FusionAudio.eEvent.None;
		}
	}

	// Token: 0x06002243 RID: 8771 RVA: 0x000D2370 File Offset: 0x000D0570
	private static void PostStingerWin()
	{
		FusionAudio.PostStinger("SFX_Stinger_Win");
	}

	// Token: 0x06002244 RID: 8772 RVA: 0x000D237C File Offset: 0x000D057C
	private static void PostStingerWinBoss()
	{
		FusionAudio.PostStinger("SFX_Stinger_Win_Boss");
	}

	// Token: 0x06002245 RID: 8773 RVA: 0x000D2388 File Offset: 0x000D0588
	public static void PostStingerLose()
	{
		FusionAudio.PostStinger("SFX_Stinger_Lose");
	}

	// Token: 0x06002246 RID: 8774 RVA: 0x000D2394 File Offset: 0x000D0594
	private static void PostStingerVictory()
	{
		FusionAudio.PostStinger(string.Format("Music_Level_{0}_Stinger_Victory", FusionAudio.LastZonePrefix));
	}

	// Token: 0x06002247 RID: 8775 RVA: 0x000D23AC File Offset: 0x000D05AC
	private static void PostIntroSting()
	{
		FusionAudio.PostStinger(string.Format("Music_Level_{0}_IntroSting", FusionAudio.LastZonePrefix));
	}

	// Token: 0x06002248 RID: 8776 RVA: 0x000D23C4 File Offset: 0x000D05C4
	private static void PostStinger(string stingerAudioEventName)
	{
		if (FusionAudio.EnableCombatMusic)
		{
			FusionAudio.eEvent evt;
			try
			{
				evt = (FusionAudio.eEvent)((int)Enum.Parse(typeof(FusionAudio.eEvent), stingerAudioEventName));
			}
			catch (Exception)
			{
				FusionAudio.LogWarning(string.Format("Audio event {0} not found", stingerAudioEventName));
				return;
			}
			FusionAudio.PostEvent(evt, true);
		}
	}

	// Token: 0x06002249 RID: 8777 RVA: 0x000D2438 File Offset: 0x000D0638
	public static IEnumerator TryPostIntroSting()
	{
		while (string.IsNullOrEmpty(FusionAudio.LastZonePrefix))
		{
			yield return null;
		}
		FusionAudio.PostIntroSting();
		yield break;
		yield break;
	}

	// Token: 0x0600224A RID: 8778 RVA: 0x000D244C File Offset: 0x000D064C
	private void OnGroundTypeChangedEvent(GameObject go, string tag)
	{
		FusionAudio.eGroundType eGroundType;
		try
		{
			eGroundType = (FusionAudio.eGroundType)((int)Enum.Parse(typeof(FusionAudio.eGroundType), tag));
		}
		catch (Exception)
		{
			FusionAudio.LogWarning("OnGroundTypeChangedEvent: " + tag + " is not a valid eGroundType");
			return;
		}
		FusionAudio._currentGroundTypes[go.GetInstanceID()] = eGroundType;
	}

	// Token: 0x0600224B RID: 8779 RVA: 0x000D24CC File Offset: 0x000D06CC
	public static void PostPlayerFootstepEvent(GameObject go)
	{
		if (!FusionAudio._currentGroundTypes.Contains(go.GetInstanceID()))
		{
			DebugSystem.Log(string.Concat(new object[]
			{
				"PostPlayerFootstepEvent: No gound type record for ",
				go.name,
				" (",
				go.GetInstanceID(),
				")"
			}), LogType.Log);
			return;
		}
		string value = "SFX_FS_" + FusionAudio._currentGroundTypes[go.GetInstanceID()].ToString();
		FusionAudio.eEvent evt;
		try
		{
			evt = (FusionAudio.eEvent)((int)Enum.Parse(typeof(FusionAudio.eEvent), value));
		}
		catch (Exception)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_FS_Dirt, go);
			return;
		}
		FusionAudio.PostEvent(evt, go);
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x000D25B0 File Offset: 0x000D07B0
	public static void PostSpecialFootstepEvent(GameObject go, string footstepSoundName)
	{
		FusionAudio.eEvent evt;
		try
		{
			evt = (FusionAudio.eEvent)((int)Enum.Parse(typeof(FusionAudio.eEvent), footstepSoundName));
		}
		catch (Exception)
		{
			FusionAudio.LogWarning("Special Footstep audio event " + footstepSoundName + " not found");
			return;
		}
		FusionAudio.PostEvent(evt, go);
	}

	// Token: 0x0600224D RID: 8781 RVA: 0x000D2620 File Offset: 0x000D0820
	public static void PostGlobalMusicEvent(FusionAudio.eEvent evt)
	{
		if (evt != FusionAudio._lastGlobalMusicEvent)
		{
			FusionAudio.PostEvent(FusionAudio._lastGlobalMusicEvent, false);
			FusionAudio._lastGlobalMusicEvent = evt;
			FusionAudio.PostEvent(evt, true);
		}
	}

	// Token: 0x0600224E RID: 8782 RVA: 0x000D2648 File Offset: 0x000D0848
	public static void ValueFromIndex(int index, out FusionAudio.eEvent value)
	{
		if (index >= 0)
		{
			Array values = Enum.GetValues(typeof(FusionAudio.eEvent));
			value = (FusionAudio.eEvent)((int)values.GetValue(index));
			return;
		}
		value = FusionAudio.eEvent.None;
	}

	// Token: 0x0600224F RID: 8783 RVA: 0x000D2680 File Offset: 0x000D0880
	public static int IndexFromValue(FusionAudio.eEvent evt)
	{
		Array values = Enum.GetValues(typeof(FusionAudio.eEvent));
		for (int i = 0; i < values.Length; i++)
		{
			if ((int)values.GetValue(i) == (int)evt)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06002250 RID: 8784 RVA: 0x000D26CC File Offset: 0x000D08CC
	public static void ValueFromIndex(int eventNameIndex, out FusionAudio.eDialogueEvent eventEnumValue)
	{
		if (eventNameIndex >= 0)
		{
			string text = FusionAudio.DialogueEventDisplayNames[eventNameIndex].Replace("/", "_");
			if (text.StartsWith("DLG_Barb_") || text.StartsWith("DLG_Sorc_"))
			{
				text += "_F";
			}
			try
			{
				eventEnumValue = (FusionAudio.eDialogueEvent)((int)Enum.Parse(typeof(FusionAudio.eDialogueEvent), text));
			}
			catch (Exception)
			{
				eventEnumValue = FusionAudio.eDialogueEvent.None;
			}
			return;
		}
		eventEnumValue = FusionAudio.eDialogueEvent.None;
	}

	// Token: 0x06002251 RID: 8785 RVA: 0x000D2768 File Offset: 0x000D0968
	public static int IndexFromValue(FusionAudio.eDialogueEvent evt)
	{
		if (FusionAudio.DialogueEventDisplayNameDict.ContainsKey(evt))
		{
			string text = FusionAudio.DialogueEventDisplayNameDict[evt];
			for (int i = 0; i < FusionAudio.DialogueEventDisplayNames.Length; i++)
			{
				if (text.CompareTo(FusionAudio.DialogueEventDisplayNames[i]) == 0)
				{
					return i;
				}
			}
		}
		return -1;
	}

	// Token: 0x06002252 RID: 8786 RVA: 0x000D27C0 File Offset: 0x000D09C0
	public static void Log(string message)
	{
		string text = string.Format("{0:F2}  {1}", AudioSettings.dspTime, message);
		AudioLog.AddMessage(text, AudioLog.Message.eType.General);
	}

	// Token: 0x06002253 RID: 8787 RVA: 0x000D27EC File Offset: 0x000D09EC
	public static void LogWarning(string message)
	{
		string text = string.Format("{0:F2}  {1}", AudioSettings.dspTime, message);
		AudioLog.AddMessage(text, AudioLog.Message.eType.Warning);
	}

	// Token: 0x06002254 RID: 8788 RVA: 0x000D2818 File Offset: 0x000D0A18
	public static void LogError(string message)
	{
		string text = string.Format("{0:F2}  {1}", AudioSettings.dspTime, message);
		AudioLog.AddMessage(text, AudioLog.Message.eType.Error);
	}

	// Token: 0x06002255 RID: 8789 RVA: 0x000D2844 File Offset: 0x000D0A44
	public static void LogSound(string message)
	{
		if (AudioPreferences.ShowSoundLog)
		{
			bool flag = true;
			if (!string.IsNullOrEmpty(AudioPreferences.SoundLogExclude))
			{
				string[] array = AudioPreferences.SoundLogExclude.Split(new char[]
				{
					' ',
					',',
					';'
				});
				for (int i = 0; i < array.Length; i++)
				{
					string value = array[i].Trim();
					if (!string.IsNullOrEmpty(value) && message.Contains(value))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				bool flag2 = false;
				if (!string.IsNullOrEmpty(AudioPreferences.SoundLogFilter))
				{
					flag2 = true;
					if (message.Contains(AudioPreferences.SoundLogFilter))
					{
						flag2 = false;
					}
				}
				if (!flag2)
				{
					string text = string.Format("{0:F2}  {1}", AudioSettings.dspTime, message);
					AudioLog.AddMessage(text, AudioLog.Message.eType.Sound);
				}
			}
		}
	}

	// Token: 0x06002256 RID: 8790 RVA: 0x000D291C File Offset: 0x000D0B1C
	public static void LogGameState(string message)
	{
		string text = string.Format("{0:F2}  {1}", AudioSettings.dspTime, message);
		AudioLog.AddMessage(text, AudioLog.Message.eType.GameState);
	}

	// Token: 0x06002257 RID: 8791 RVA: 0x000D2948 File Offset: 0x000D0B48
	public static void LogDebugInfo(string message)
	{
		if (AudioPreferences.ShowDebugInfoLog)
		{
			string text = string.Format("{0:F2}  {1}", AudioSettings.dspTime, message);
			AudioLog.AddMessage(text, AudioLog.Message.eType.DebugInfo);
		}
	}

	// Token: 0x06002258 RID: 8792 RVA: 0x000D297C File Offset: 0x000D0B7C
	public static void ResetAudio()
	{
		if (FusionAudio._lastDungeonMusicEvent != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(FusionAudio._lastDungeonMusicEvent, false);
			FusionAudio._lastDungeonMusicEvent = FusionAudio.eEvent.None;
			FusionAudio._lastDungeonMusicLevel = FusionAudio.eDungeonMusicLevel.Unknown;
		}
		if (FusionAudio._lastAmbienceEvent != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(FusionAudio._lastAmbienceEvent, false);
			FusionAudio._lastAmbienceEvent = FusionAudio.eEvent.None;
		}
		FusionAudio._lastZonePrefix = string.Empty;
	}

	// Token: 0x040019AF RID: 6575
	private const float _changeEnvironmentThreshold = 1.8f;

	// Token: 0x040019B0 RID: 6576
	private const float _changeMusicThreshold = 0.5f;

	// Token: 0x040019B1 RID: 6577
	public bool audioEnabled;

	// Token: 0x040019B2 RID: 6578
	public float cameraOffset = 1f;

	// Token: 0x040019B3 RID: 6579
	private static FusionAudio.eEvent _lastGlobalMusicEvent;

	// Token: 0x040019B4 RID: 6580
	private static FusionAudio.eEvent _lastAmbienceEvent;

	// Token: 0x040019B5 RID: 6581
	private static string[] _eventDisplayNames;

	// Token: 0x040019B6 RID: 6582
	private static string[] _dialogueEventDisplayNames;

	// Token: 0x040019B7 RID: 6583
	private static bool _enableCombatMusic = true;

	// Token: 0x040019B8 RID: 6584
	private static Dictionary<FusionAudio.eDialogueEvent, string> _dialogueEventDisplayNameDict = null;

	// Token: 0x040019B9 RID: 6585
	private static eAudioEnvironment _currentAudioEnvironment = eAudioEnvironment.Unknown;

	// Token: 0x040019BA RID: 6586
	private static Hashtable _currentGroundTypes = new Hashtable();

	// Token: 0x040019BB RID: 6587
	private static FusionAudio.eEvent _lastDungeonMusicEvent = FusionAudio.eEvent.None;

	// Token: 0x040019BC RID: 6588
	private static CharacterTargetingComponent _localPlayerTargetingComponent;

	// Token: 0x040019BD RID: 6589
	private static CombatController _localPlayerCombatController;

	// Token: 0x040019BE RID: 6590
	private static FusionAudio.eDungeonMusicLevel _lastDungeonMusicLevel = FusionAudio.eDungeonMusicLevel.Unknown;

	// Token: 0x040019BF RID: 6591
	private static string _lastZonePrefix = string.Empty;

	// Token: 0x040019C0 RID: 6592
	private static float _lastChangeEnvironmentTimestamp = 0f;

	// Token: 0x040019C1 RID: 6593
	private string _lastAmbientEventNameRoot;

	// Token: 0x040019C2 RID: 6594
	private static PlayerController _playerObject;

	// Token: 0x040019C3 RID: 6595
	private static Transform _playerTransform;

	// Token: 0x040019C4 RID: 6596
	private static GameObject _lastAttackTarget;

	// Token: 0x040019C5 RID: 6597
	private static PlayerCameraComponent _cameraComponent = null;

	// Token: 0x040019C6 RID: 6598
	private static float _defaultFadeTime = 1f;

	// Token: 0x040019C7 RID: 6599
	private static Dictionary<FusionAudio.eEvent, string> _eventStrDict = null;

	// Token: 0x0200042E RID: 1070
	public enum eEvent
	{
		// Token: 0x040019C9 RID: 6601
		None,
		// Token: 0x040019CA RID: 6602
		Music_TitleSequence = 6,
		// Token: 0x040019CB RID: 6603
		Music_TitleShip,
		// Token: 0x040019CC RID: 6604
		Music_TitleSequenceAct2,
		// Token: 0x040019CD RID: 6605
		Music_TitleShipAct2,
		// Token: 0x040019CE RID: 6606
		Music_TitleSequenceAct2CityFall,
		// Token: 0x040019CF RID: 6607
		Music_TitleShipAct2CityFall,
		// Token: 0x040019D0 RID: 6608
		Music_OW_Main = 13,
		// Token: 0x040019D1 RID: 6609
		Music_OW_Explore,
		// Token: 0x040019D2 RID: 6610
		Music_Avatar = 18,
		// Token: 0x040019D3 RID: 6611
		SFX_VictoryScreen_Music = 36,
		// Token: 0x040019D4 RID: 6612
		Music_RelicStore = 42,
		// Token: 0x040019D5 RID: 6613
		SFX_UI_SpiritScreenMusic,
		// Token: 0x040019D6 RID: 6614
		Music_Level_Victory,
		// Token: 0x040019D7 RID: 6615
		Music_Level_FTE_Med,
		// Token: 0x040019D8 RID: 6616
		Music_Level_FTE_Victory,
		// Token: 0x040019D9 RID: 6617
		Music_Level_Coruscant_Stinger_Win = 48,
		// Token: 0x040019DA RID: 6618
		Music_Level_Coruscant_Stinger_Victory,
		// Token: 0x040019DB RID: 6619
		Music_Level_Coruscant_Med,
		// Token: 0x040019DC RID: 6620
		Music_Level_Coruscant_Lo,
		// Token: 0x040019DD RID: 6621
		Music_Level_Coruscant_IntroSting,
		// Token: 0x040019DE RID: 6622
		Music_Level_Coruscant_Stinger_Lose,
		// Token: 0x040019DF RID: 6623
		Music_Level_BurninKonn_Lo,
		// Token: 0x040019E0 RID: 6624
		Music_Level_BurninKonn_Med,
		// Token: 0x040019E1 RID: 6625
		Music_Level_BurninKonn_Hi,
		// Token: 0x040019E2 RID: 6626
		Music_Level_BurninKonn_Intro,
		// Token: 0x040019E3 RID: 6627
		Music_Level_Hoth_Lo,
		// Token: 0x040019E4 RID: 6628
		Music_Level_Hoth_Med,
		// Token: 0x040019E5 RID: 6629
		Music_Level_Hoth_Hi,
		// Token: 0x040019E6 RID: 6630
		Music_Level_Hoth_Intro,
		// Token: 0x040019E7 RID: 6631
		Music_Level_Mataou_Lo,
		// Token: 0x040019E8 RID: 6632
		Music_Level_Mataou_Med,
		// Token: 0x040019E9 RID: 6633
		Music_Level_Mataou_Hi,
		// Token: 0x040019EA RID: 6634
		Music_Level_Mataou_Intro,
		// Token: 0x040019EB RID: 6635
		Music_Level_Anoat_Lo,
		// Token: 0x040019EC RID: 6636
		Music_Level_Anoat_Med,
		// Token: 0x040019ED RID: 6637
		Music_Level_Anoat_Hi,
		// Token: 0x040019EE RID: 6638
		Music_Level_Anoat_IntroSting,
		// Token: 0x040019EF RID: 6639
		Music_Level_Ison_Lo,
		// Token: 0x040019F0 RID: 6640
		Music_Level_Ison_Med,
		// Token: 0x040019F1 RID: 6641
		Music_Level_Ison_Hi,
		// Token: 0x040019F2 RID: 6642
		Music_Level_Ison_Intro,
		// Token: 0x040019F3 RID: 6643
		Music_Level_CloudCity_Lo,
		// Token: 0x040019F4 RID: 6644
		Music_Level_CloudCity_Med,
		// Token: 0x040019F5 RID: 6645
		Music_Level_CloudCity_Hi,
		// Token: 0x040019F6 RID: 6646
		Music_Level_CloudCity_Intro,
		// Token: 0x040019F7 RID: 6647
		Music_Level_Ozu_Lo,
		// Token: 0x040019F8 RID: 6648
		Music_Level_Ozu_Med,
		// Token: 0x040019F9 RID: 6649
		Music_Level_Ozu_Hi,
		// Token: 0x040019FA RID: 6650
		Music_Level_Council_Lo,
		// Token: 0x040019FB RID: 6651
		Music_Level_Council_Med,
		// Token: 0x040019FC RID: 6652
		Music_Level_Council_Hi,
		// Token: 0x040019FD RID: 6653
		Music_Level_Delphon_Lo,
		// Token: 0x040019FE RID: 6654
		Music_Level_Delphon_Med,
		// Token: 0x040019FF RID: 6655
		Music_Level_Delphon_Hi,
		// Token: 0x04001A00 RID: 6656
		Music_Level_Imperial_Lo,
		// Token: 0x04001A01 RID: 6657
		Music_Level_Imperial_Med,
		// Token: 0x04001A02 RID: 6658
		Music_Level_Imperial_Hi,
		// Token: 0x04001A03 RID: 6659
		Music_Social_BurninKonn_Cantina_Lo,
		// Token: 0x04001A04 RID: 6660
		Music_Social_BurninKonn_Cantina_Med,
		// Token: 0x04001A05 RID: 6661
		Music_Social_BurninKonn_Cantina_Hi,
		// Token: 0x04001A06 RID: 6662
		Music_Social_BurninKonn_MarketPlace_Lo,
		// Token: 0x04001A07 RID: 6663
		Music_Social_BurninKonn_MarketPlace_Med,
		// Token: 0x04001A08 RID: 6664
		Music_Social_BurninKonn_MarketPlace_Hi,
		// Token: 0x04001A09 RID: 6665
		Music_Social_BurninKonn_Spaceport_Lo,
		// Token: 0x04001A0A RID: 6666
		Music_Social_BurninKonn_Spaceport_Med,
		// Token: 0x04001A0B RID: 6667
		Music_Social_BurninKonn_Spaceport_Hi,
		// Token: 0x04001A0C RID: 6668
		Music_Level_GenericOutdoors_Lo,
		// Token: 0x04001A0D RID: 6669
		Music_Level_GenericOutdoors_Med,
		// Token: 0x04001A0E RID: 6670
		Music_Level_GenericOutdoors_Hi,
		// Token: 0x04001A0F RID: 6671
		Music_Level_GenericOutdoors_IntroSting,
		// Token: 0x04001A10 RID: 6672
		Music_SpiritRealm_Fire,
		// Token: 0x04001A11 RID: 6673
		Music_SpiritRealm_Water,
		// Token: 0x04001A12 RID: 6674
		Music_SpiritRealm_Arcane,
		// Token: 0x04001A13 RID: 6675
		Music_SpiritRealm_Void,
		// Token: 0x04001A14 RID: 6676
		Music_SpiritRealm_Nature,
		// Token: 0x04001A15 RID: 6677
		Music_SpiritRealm_Main,
		// Token: 0x04001A16 RID: 6678
		Music_Level_Empire_Med,
		// Token: 0x04001A17 RID: 6679
		Music_Level_Empire_Lo,
		// Token: 0x04001A18 RID: 6680
		Music_Level_Imperial_IntroSting,
		// Token: 0x04001A19 RID: 6681
		Music_Level_Empire_Hi,
		// Token: 0x04001A1A RID: 6682
		Music_Level_11_IntroSting,
		// Token: 0x04001A1B RID: 6683
		Music_Level_11_Lo,
		// Token: 0x04001A1C RID: 6684
		Music_Level_11_Med,
		// Token: 0x04001A1D RID: 6685
		Music_Level_11_Hi,
		// Token: 0x04001A1E RID: 6686
		Music_Level_10_IntroSting,
		// Token: 0x04001A1F RID: 6687
		Music_Level_10_Lo,
		// Token: 0x04001A20 RID: 6688
		Music_Level_10_Med,
		// Token: 0x04001A21 RID: 6689
		Music_Level_10_Hi,
		// Token: 0x04001A22 RID: 6690
		Music_SectorMap_Lo,
		// Token: 0x04001A23 RID: 6691
		Music_SectorMap_Med,
		// Token: 0x04001A24 RID: 6692
		Music_Level_StarDestroyer_Lo,
		// Token: 0x04001A25 RID: 6693
		Music_Level_StarDestroyer_Med,
		// Token: 0x04001A26 RID: 6694
		Music_Level_StarDestroyer_Hi,
		// Token: 0x04001A27 RID: 6695
		Music_SectorMap_Drone,
		// Token: 0x04001A28 RID: 6696
		Music_Level_StarDestroyer_IntroSting,
		// Token: 0x04001A29 RID: 6697
		Music_Level_Bespin_IntroSting,
		// Token: 0x04001A2A RID: 6698
		Music_Level_Bespin_Lo,
		// Token: 0x04001A2B RID: 6699
		Music_Level_Bespin_Med,
		// Token: 0x04001A2C RID: 6700
		Music_Level_Bespin_Hi,
		// Token: 0x04001A2D RID: 6701
		Music_FTE,
		// Token: 0x04001A2E RID: 6702
		Music_SectorMap_Hi,
		// Token: 0x04001A2F RID: 6703
		Music_CharacterSelect_Intro,
		// Token: 0x04001A30 RID: 6704
		Music_FTE_Phrase_1,
		// Token: 0x04001A31 RID: 6705
		Music_FTE_Phrase_2,
		// Token: 0x04001A32 RID: 6706
		Music_FTE_Phrase_3,
		// Token: 0x04001A33 RID: 6707
		Music_FTE_Phrase_4,
		// Token: 0x04001A34 RID: 6708
		Music_Level_Empire_IntroSting,
		// Token: 0x04001A35 RID: 6709
		Music_Social_Bespin_01,
		// Token: 0x04001A36 RID: 6710
		Music_Social_Bespin_02,
		// Token: 0x04001A37 RID: 6711
		Music_Social_Bespin_03,
		// Token: 0x04001A38 RID: 6712
		Music_Social_BurninKonn_01,
		// Token: 0x04001A39 RID: 6713
		Music_Social_BurninKonn_02,
		// Token: 0x04001A3A RID: 6714
		Music_Social_BurninKonn_03,
		// Token: 0x04001A3B RID: 6715
		Music_SectorMap_Hi_Imperial,
		// Token: 0x04001A3C RID: 6716
		Music_SectorMap_Hi_Rebel,
		// Token: 0x04001A3D RID: 6717
		Music_Effected_Ability,
		// Token: 0x04001A3E RID: 6718
		Music_Level_BurninKonn_Social_01_Lo,
		// Token: 0x04001A3F RID: 6719
		Music_Level_BurninKonn_IntroSting,
		// Token: 0x04001A40 RID: 6720
		Music_Level_BurninKonn_Social_01_Destroyed_Lo,
		// Token: 0x04001A41 RID: 6721
		Music_Level_BurninKonn_Social_01_Destroyed_Med,
		// Token: 0x04001A42 RID: 6722
		Music_Level_BurninKonn_Social_01_Destroyed_Hi,
		// Token: 0x04001A43 RID: 6723
		Music_Level_Mataou_IntroSting,
		// Token: 0x04001A44 RID: 6724
		Music_Level_Hoth_IntroSting,
		// Token: 0x04001A45 RID: 6725
		Music_Credits,
		// Token: 0x04001A46 RID: 6726
		Music_Level_Resolution,
		// Token: 0x04001A47 RID: 6727
		Music_Cinematic_CloudCityFalling_Orch,
		// Token: 0x04001A48 RID: 6728
		Music_Cinematic_CloudCityFalling_Intro,
		// Token: 0x04001A49 RID: 6729
		SFX_Ability_MissileVolley_Cast = 1000,
		// Token: 0x04001A4A RID: 6730
		SFX_Ability_MissileVolley_Travel,
		// Token: 0x04001A4B RID: 6731
		SFX_Ability_MissileVolley_Hit,
		// Token: 0x04001A4C RID: 6732
		SFX_Ability_Vibrosword_Cast = 3000,
		// Token: 0x04001A4D RID: 6733
		SFX_Ability_Vibrosword_Hit,
		// Token: 0x04001A4E RID: 6734
		SFX_Ability_Blaster_Rifle_Cast,
		// Token: 0x04001A4F RID: 6735
		SFX_Ability_Blaster_Rifle_Hit,
		// Token: 0x04001A50 RID: 6736
		SFX_Ability_Blaster_Cast = 3006,
		// Token: 0x04001A51 RID: 6737
		SFX_Ability_Blaster_Hit = 3012,
		// Token: 0x04001A52 RID: 6738
		SFX_Ability_Roll_Cast = 3020,
		// Token: 0x04001A53 RID: 6739
		SFX_Ability_Grenade_Cast = 3041,
		// Token: 0x04001A54 RID: 6740
		SFX_Ability_Grenade_Travel,
		// Token: 0x04001A55 RID: 6741
		SFX_Ability_Grenade_Hit,
		// Token: 0x04001A56 RID: 6742
		SFX_Ability_BlackoutSmokeGrenade_Cast = 3080,
		// Token: 0x04001A57 RID: 6743
		SFX_Ability_BlackoutSmokeGrenade_Hit,
		// Token: 0x04001A58 RID: 6744
		SFX_Ability_BlackoutSmokeGrenade_Loop,
		// Token: 0x04001A59 RID: 6745
		SFX_Ability_Stimpack_Loop = 3140,
		// Token: 0x04001A5A RID: 6746
		SFX_Ability_Stimpack_Hit,
		// Token: 0x04001A5B RID: 6747
		SFX_Ability_Stimpack_Cast,
		// Token: 0x04001A5C RID: 6748
		SFX_Ability_ClusterBomb_Blast = 3242,
		// Token: 0x04001A5D RID: 6749
		SFX_Ability_ClusterBomb_Cast,
		// Token: 0x04001A5E RID: 6750
		SFX_Ability_IncendiaryGrenade_Hit = 3280,
		// Token: 0x04001A5F RID: 6751
		SFX_Ability_IncendiaryGrenade_Loop,
		// Token: 0x04001A60 RID: 6752
		SFX_Ability_IncendiaryGrenade_Cast,
		// Token: 0x04001A61 RID: 6753
		SFX_Ability_PersonalCloak_Hit = 3330,
		// Token: 0x04001A62 RID: 6754
		SFX_Ability_PersonalCloak_Cast = 3333,
		// Token: 0x04001A63 RID: 6755
		SFX_Ability_PersonalCloak_End,
		// Token: 0x04001A64 RID: 6756
		SFX_Ability_UltimateEMP_Hit = 3347,
		// Token: 0x04001A65 RID: 6757
		SFX_Ability_UltimateEMP_Cast,
		// Token: 0x04001A66 RID: 6758
		SFX_Ability_FlameThrower_Hit = 3355,
		// Token: 0x04001A67 RID: 6759
		SFX_Ability_FlameThrower_Loop,
		// Token: 0x04001A68 RID: 6760
		SFX_Ability_FlameThrower_End,
		// Token: 0x04001A69 RID: 6761
		SFX_Ability_Lightsaber_Cast1 = 3401,
		// Token: 0x04001A6A RID: 6762
		SFX_Ability_Lightsaber_Cast2,
		// Token: 0x04001A6B RID: 6763
		SFX_Ability_Lightsaber_Cast3,
		// Token: 0x04001A6C RID: 6764
		SFX_Ability_Lightsaber_Hit,
		// Token: 0x04001A6D RID: 6765
		SFX_Ability_GrenadeGoo_Cast,
		// Token: 0x04001A6E RID: 6766
		SFX_Ability_GrenadeGoo_Travel,
		// Token: 0x04001A6F RID: 6767
		SFX_Ability_GrenadeGoo_Hit = 3420,
		// Token: 0x04001A70 RID: 6768
		SFX_Ability_ShockMines_Cast,
		// Token: 0x04001A71 RID: 6769
		SFX_Ability_ShockMines_Travel,
		// Token: 0x04001A72 RID: 6770
		SFX_Ability_ShockMines_Hit,
		// Token: 0x04001A73 RID: 6771
		SFX_Ability_SniperShot_Hit = 3703,
		// Token: 0x04001A74 RID: 6772
		SFX_Ability_SniperShot_Travel,
		// Token: 0x04001A75 RID: 6773
		SFX_Ability_RocketsChanneled_Travel = 3786,
		// Token: 0x04001A76 RID: 6774
		SFX_Ability_RocketsChanneled_Hit,
		// Token: 0x04001A77 RID: 6775
		SFX_Ability_RocketsChanneled_Cast,
		// Token: 0x04001A78 RID: 6776
		SFX_Ability_MissileSwarm_Cast = 3810,
		// Token: 0x04001A79 RID: 6777
		SFX_Ability_MissileSwarm_Hit = 3812,
		// Token: 0x04001A7A RID: 6778
		SFX_Ability_AssaultCharge_Cast = 3890,
		// Token: 0x04001A7B RID: 6779
		SFX_Ability_AssaultCharge_Hit,
		// Token: 0x04001A7C RID: 6780
		SFX_Ability_Disruptor_Cast = 3910,
		// Token: 0x04001A7D RID: 6781
		SFX_Ability_Disruptor_Loop,
		// Token: 0x04001A7E RID: 6782
		SFX_Ability_Disruptor_Travel = 3914,
		// Token: 0x04001A7F RID: 6783
		SFX_Ability_Disruptor_Hit,
		// Token: 0x04001A80 RID: 6784
		SFX_Ability_FocusedAim_Cast = 3925,
		// Token: 0x04001A81 RID: 6785
		SFX_Ability_FocusedAim_Loop,
		// Token: 0x04001A82 RID: 6786
		SFX_Ability_FocusedAim_Hit,
		// Token: 0x04001A83 RID: 6787
		SFX_Ability_StunBlaster_Cast,
		// Token: 0x04001A84 RID: 6788
		SFX_Ability_StunBlaster_Loop,
		// Token: 0x04001A85 RID: 6789
		SFX_Ability_StunBlaster_Travel,
		// Token: 0x04001A86 RID: 6790
		SFX_Ability_StunBlaster_Hit,
		// Token: 0x04001A87 RID: 6791
		SFX_Ability_Barrage_Cast,
		// Token: 0x04001A88 RID: 6792
		SFX_Ability_Barrage_Loop,
		// Token: 0x04001A89 RID: 6793
		SFX_Ability_Barrage_Travel,
		// Token: 0x04001A8A RID: 6794
		SFX_Ability_Barrage_Hit,
		// Token: 0x04001A8B RID: 6795
		SFX_Ability_TripodRifle_Cast,
		// Token: 0x04001A8C RID: 6796
		SFX_Ability_TripodRifle_Loop,
		// Token: 0x04001A8D RID: 6797
		SFX_Ability_TripodRifle_Travel,
		// Token: 0x04001A8E RID: 6798
		SFX_Ability_TripodRifle_Hit,
		// Token: 0x04001A8F RID: 6799
		SFX_Ability_FireCoordination_Cast,
		// Token: 0x04001A90 RID: 6800
		SFX_Ability_FireCoordination_Loop,
		// Token: 0x04001A91 RID: 6801
		SFX_Ability_FireCoordination_Travel,
		// Token: 0x04001A92 RID: 6802
		SFX_Ability_FireCoordination_Hit,
		// Token: 0x04001A93 RID: 6803
		SFX_Ability_TacticalRetreat_Cast,
		// Token: 0x04001A94 RID: 6804
		SFX_Ability_TacticalRetreat_Loop,
		// Token: 0x04001A95 RID: 6805
		SFX_Ability_TacticalRetreat_Travel,
		// Token: 0x04001A96 RID: 6806
		SFX_Ability_TacticalRetreat_Hit,
		// Token: 0x04001A97 RID: 6807
		SFX_Ability_Rally_Cast,
		// Token: 0x04001A98 RID: 6808
		SFX_Ability_Rally_Loop,
		// Token: 0x04001A99 RID: 6809
		SFX_Ability_Rally_Travel,
		// Token: 0x04001A9A RID: 6810
		SFX_Ability_Rally_Hit,
		// Token: 0x04001A9B RID: 6811
		SFX_Ability_BattleDroid_Cast,
		// Token: 0x04001A9C RID: 6812
		SFX_Ability_BattleDroid_Loop,
		// Token: 0x04001A9D RID: 6813
		SFX_Ability_BattleDroid_Travel,
		// Token: 0x04001A9E RID: 6814
		SFX_Ability_BattleDroid_Hit,
		// Token: 0x04001A9F RID: 6815
		SFX_Ability_Juggernaut_Cast,
		// Token: 0x04001AA0 RID: 6816
		SFX_Ability_Juggernaut_Loop,
		// Token: 0x04001AA1 RID: 6817
		SFX_Ability_Juggernaut_Travel,
		// Token: 0x04001AA2 RID: 6818
		SFX_Ability_Juggernaut_Hit,
		// Token: 0x04001AA3 RID: 6819
		SFX_Ability_PulseCannon_Cast,
		// Token: 0x04001AA4 RID: 6820
		SFX_Ability_PulseCannon_Loop,
		// Token: 0x04001AA5 RID: 6821
		SFX_Ability_PulseCannon_Travel,
		// Token: 0x04001AA6 RID: 6822
		SFX_Ability_PulseCannon_Hit,
		// Token: 0x04001AA7 RID: 6823
		SFX_Ability_Sadism_Cast,
		// Token: 0x04001AA8 RID: 6824
		SFX_Ability_Sadism_Loop,
		// Token: 0x04001AA9 RID: 6825
		SFX_Ability_Sadism_Travel,
		// Token: 0x04001AAA RID: 6826
		SFX_Ability_Sadism_Hit,
		// Token: 0x04001AAB RID: 6827
		SFX_Ability_Ruthless_Cast,
		// Token: 0x04001AAC RID: 6828
		SFX_Ability_Ruthless_Loop,
		// Token: 0x04001AAD RID: 6829
		SFX_Ability_Ruthless_Travel,
		// Token: 0x04001AAE RID: 6830
		SFX_Ability_Ruthless_Hit,
		// Token: 0x04001AAF RID: 6831
		SFX_Ability_Intimidate_Cast,
		// Token: 0x04001AB0 RID: 6832
		SFX_Ability_Intimidate_Loop,
		// Token: 0x04001AB1 RID: 6833
		SFX_Ability_Intimidate_Travel,
		// Token: 0x04001AB2 RID: 6834
		SFX_Ability_Intimidate_Hit,
		// Token: 0x04001AB3 RID: 6835
		SFX_Ability_DisintegrationBeam_Cast,
		// Token: 0x04001AB4 RID: 6836
		SFX_Ability_DisintegrationBeam_Loop,
		// Token: 0x04001AB5 RID: 6837
		SFX_Ability_DisintegrationBeam_Travel,
		// Token: 0x04001AB6 RID: 6838
		SFX_Ability_DisintegrationBeam_Hit,
		// Token: 0x04001AB7 RID: 6839
		SFX_Ability_Brutality_Cast,
		// Token: 0x04001AB8 RID: 6840
		SFX_Ability_Brutality_Loop,
		// Token: 0x04001AB9 RID: 6841
		SFX_Ability_Brutality_Travel,
		// Token: 0x04001ABA RID: 6842
		SFX_Ability_Brutality_Hit,
		// Token: 0x04001ABB RID: 6843
		SFX_Ability_MassiveStrike_Cast,
		// Token: 0x04001ABC RID: 6844
		SFX_Ability_MassiveStrike_Loop,
		// Token: 0x04001ABD RID: 6845
		SFX_Ability_MassiveStrike_Travel,
		// Token: 0x04001ABE RID: 6846
		SFX_Ability_MassiveStrike_Hit,
		// Token: 0x04001ABF RID: 6847
		SFX_Ability_Accuracy_Cast,
		// Token: 0x04001AC0 RID: 6848
		SFX_Ability_Accuracy_Loop,
		// Token: 0x04001AC1 RID: 6849
		SFX_Ability_Accuracy_Travel,
		// Token: 0x04001AC2 RID: 6850
		SFX_Ability_Accuracy_Hit,
		// Token: 0x04001AC3 RID: 6851
		SFX_Ability_Ambush_Cast,
		// Token: 0x04001AC4 RID: 6852
		SFX_Ability_Ambush_Loop,
		// Token: 0x04001AC5 RID: 6853
		SFX_Ability_Ambush_Travel,
		// Token: 0x04001AC6 RID: 6854
		SFX_Ability_Ambush_Hit,
		// Token: 0x04001AC7 RID: 6855
		SFX_Ability_DartSpray_Cast,
		// Token: 0x04001AC8 RID: 6856
		SFX_Ability_DartSpray_Loop,
		// Token: 0x04001AC9 RID: 6857
		SFX_Ability_DartSpray_Travel,
		// Token: 0x04001ACA RID: 6858
		SFX_Ability_DartSpray_Hit,
		// Token: 0x04001ACB RID: 6859
		SFX_Ability_DeadlyFocus_Cast,
		// Token: 0x04001ACC RID: 6860
		SFX_Ability_DeadlyFocus_Loop,
		// Token: 0x04001ACD RID: 6861
		SFX_Ability_DeadlyFocus_Travel,
		// Token: 0x04001ACE RID: 6862
		SFX_Ability_DeadlyFocus_Hit,
		// Token: 0x04001ACF RID: 6863
		SFX_Ability_BlindingCloud_Cast,
		// Token: 0x04001AD0 RID: 6864
		SFX_Ability_BlindingCloud_Loop,
		// Token: 0x04001AD1 RID: 6865
		SFX_Ability_BlindingCloud_Travel,
		// Token: 0x04001AD2 RID: 6866
		SFX_Ability_BlindingCloud_Hit,
		// Token: 0x04001AD3 RID: 6867
		SFX_Ability_Anatomy_Cast,
		// Token: 0x04001AD4 RID: 6868
		SFX_Ability_Anatomy_Loop,
		// Token: 0x04001AD5 RID: 6869
		SFX_Ability_Anatomy_Travel,
		// Token: 0x04001AD6 RID: 6870
		SFX_Ability_Anatomy_Hit,
		// Token: 0x04001AD7 RID: 6871
		SFX_Ability_LeapingVeermok_Cast,
		// Token: 0x04001AD8 RID: 6872
		SFX_Ability_LeapingVeermok_Loop,
		// Token: 0x04001AD9 RID: 6873
		SFX_Ability_LeapingVeermok_Travel,
		// Token: 0x04001ADA RID: 6874
		SFX_Ability_LeapingVeermok_Hit,
		// Token: 0x04001ADB RID: 6875
		SFX_Ability_ThrowingKnives_Cast,
		// Token: 0x04001ADC RID: 6876
		SFX_Ability_ThrowingKnives_Loop,
		// Token: 0x04001ADD RID: 6877
		SFX_Ability_ThrowingKnives_Travel,
		// Token: 0x04001ADE RID: 6878
		SFX_Ability_ThrowingKnives_Hit,
		// Token: 0x04001ADF RID: 6879
		SFX_Ability_Brawler_Cast,
		// Token: 0x04001AE0 RID: 6880
		SFX_Ability_Brawler_Loop,
		// Token: 0x04001AE1 RID: 6881
		SFX_Ability_Brawler_Travel,
		// Token: 0x04001AE2 RID: 6882
		SFX_Ability_Brawler_Hit,
		// Token: 0x04001AE3 RID: 6883
		SFX_Ability_Counterpunch_Cast,
		// Token: 0x04001AE4 RID: 6884
		SFX_Ability_Counterpunch_Loop,
		// Token: 0x04001AE5 RID: 6885
		SFX_Ability_Counterpunch_Travel,
		// Token: 0x04001AE6 RID: 6886
		SFX_Ability_Counterpunch_Hit,
		// Token: 0x04001AE7 RID: 6887
		SFX_Ability_Broker_Cast,
		// Token: 0x04001AE8 RID: 6888
		SFX_Ability_Broker_Loop,
		// Token: 0x04001AE9 RID: 6889
		SFX_Ability_Broker_Travel,
		// Token: 0x04001AEA RID: 6890
		SFX_Ability_Broker_Hit,
		// Token: 0x04001AEB RID: 6891
		SFX_Ability_Charismatic_Cast,
		// Token: 0x04001AEC RID: 6892
		SFX_Ability_Charismatic_Loop,
		// Token: 0x04001AED RID: 6893
		SFX_Ability_Charismatic_Travel,
		// Token: 0x04001AEE RID: 6894
		SFX_Ability_Charismatic_Hit,
		// Token: 0x04001AEF RID: 6895
		SFX_Ability_Inspirational_Cast,
		// Token: 0x04001AF0 RID: 6896
		SFX_Ability_Inspirational_Loop,
		// Token: 0x04001AF1 RID: 6897
		SFX_Ability_Inspirational_Travel,
		// Token: 0x04001AF2 RID: 6898
		SFX_Ability_Inspirational_Hit,
		// Token: 0x04001AF3 RID: 6899
		SFX_Ability_DiplomaticImmunity_Cast,
		// Token: 0x04001AF4 RID: 6900
		SFX_Ability_DiplomaticImmunity_Loop,
		// Token: 0x04001AF5 RID: 6901
		SFX_Ability_DiplomaticImmunity_Travel,
		// Token: 0x04001AF6 RID: 6902
		SFX_Ability_DiplomaticImmunity_Hit,
		// Token: 0x04001AF7 RID: 6903
		SFX_Ability_Profiteer_Cast,
		// Token: 0x04001AF8 RID: 6904
		SFX_Ability_Profiteer_Loop,
		// Token: 0x04001AF9 RID: 6905
		SFX_Ability_Profiteer_Travel,
		// Token: 0x04001AFA RID: 6906
		SFX_Ability_Profiteer_Hit,
		// Token: 0x04001AFB RID: 6907
		SFX_Ability_CorellianLuck_Cast,
		// Token: 0x04001AFC RID: 6908
		SFX_Ability_CorellianLuck_Loop,
		// Token: 0x04001AFD RID: 6909
		SFX_Ability_CorellianLuck_Travel,
		// Token: 0x04001AFE RID: 6910
		SFX_Ability_CorellianLuck_Hit,
		// Token: 0x04001AFF RID: 6911
		SFX_Ability_CorellianLuck_End,
		// Token: 0x04001B00 RID: 6912
		SFX_Ability_TrashTalk_Cast,
		// Token: 0x04001B01 RID: 6913
		SFX_Ability_TrashTalk_Loop,
		// Token: 0x04001B02 RID: 6914
		SFX_Ability_TrashTalk_Travel,
		// Token: 0x04001B03 RID: 6915
		SFX_Ability_TrashTalk_Hit,
		// Token: 0x04001B04 RID: 6916
		SFX_Ability_StackedDeck_Cast,
		// Token: 0x04001B05 RID: 6917
		SFX_Ability_StackedDeck_Loop,
		// Token: 0x04001B06 RID: 6918
		SFX_Ability_StackedDeck_Travel,
		// Token: 0x04001B07 RID: 6919
		SFX_Ability_StackedDeck_Hit,
		// Token: 0x04001B08 RID: 6920
		SFX_Ability_Resources_Cast,
		// Token: 0x04001B09 RID: 6921
		SFX_Ability_Resources_Loop,
		// Token: 0x04001B0A RID: 6922
		SFX_Ability_Resources_Travel,
		// Token: 0x04001B0B RID: 6923
		SFX_Ability_Resources_Hit,
		// Token: 0x04001B0C RID: 6924
		SFX_Ability_BodyDouble_Cast,
		// Token: 0x04001B0D RID: 6925
		SFX_Ability_BodyDouble_Loop,
		// Token: 0x04001B0E RID: 6926
		SFX_Ability_BodyDouble_Travel,
		// Token: 0x04001B0F RID: 6927
		SFX_Ability_BodyDouble_Hit,
		// Token: 0x04001B10 RID: 6928
		SFX_Ability_Inspire_Cast,
		// Token: 0x04001B11 RID: 6929
		SFX_Ability_Inspire_Loop,
		// Token: 0x04001B12 RID: 6930
		SFX_Ability_Inspire_Travel,
		// Token: 0x04001B13 RID: 6931
		SFX_Ability_Inspire_Hit,
		// Token: 0x04001B14 RID: 6932
		SFX_Ability_Persuasion_Cast,
		// Token: 0x04001B15 RID: 6933
		SFX_Ability_Persuasion_Loop,
		// Token: 0x04001B16 RID: 6934
		SFX_Ability_Persuasion_Travel,
		// Token: 0x04001B17 RID: 6935
		SFX_Ability_Persuasion_Hit,
		// Token: 0x04001B18 RID: 6936
		SFX_Ability_TemporaryKnighthood_Cast,
		// Token: 0x04001B19 RID: 6937
		SFX_Ability_TemporaryKnighthood_Loop,
		// Token: 0x04001B1A RID: 6938
		SFX_Ability_TemporaryKnighthood_Travel,
		// Token: 0x04001B1B RID: 6939
		SFX_Ability_TemporaryKnighthood_Hit,
		// Token: 0x04001B1C RID: 6940
		SFX_Ability_HitandFade_Cast,
		// Token: 0x04001B1D RID: 6941
		SFX_Ability_HitandFade_Loop,
		// Token: 0x04001B1E RID: 6942
		SFX_Ability_HitandFade_Travel,
		// Token: 0x04001B1F RID: 6943
		SFX_Ability_HitandFade_Hit,
		// Token: 0x04001B20 RID: 6944
		SFX_Ability_Reposition_Cast,
		// Token: 0x04001B21 RID: 6945
		SFX_Ability_Reposition_Loop,
		// Token: 0x04001B22 RID: 6946
		SFX_Ability_Reposition_Travel,
		// Token: 0x04001B23 RID: 6947
		SFX_Ability_Reposition_Hit,
		// Token: 0x04001B24 RID: 6948
		SFX_Ability_FlashbangGrenade_Cast,
		// Token: 0x04001B25 RID: 6949
		SFX_Ability_FlashbangGrenade_Loop,
		// Token: 0x04001B26 RID: 6950
		SFX_Ability_FlashbangGrenade_Travel,
		// Token: 0x04001B27 RID: 6951
		SFX_Ability_FlashbangGrenade_Hit,
		// Token: 0x04001B28 RID: 6952
		SFX_Ability_Caltrops_Cast,
		// Token: 0x04001B29 RID: 6953
		SFX_Ability_Caltrops_Loop,
		// Token: 0x04001B2A RID: 6954
		SFX_Ability_Caltrops_Travel,
		// Token: 0x04001B2B RID: 6955
		SFX_Ability_Caltrops_Hit,
		// Token: 0x04001B2C RID: 6956
		SFX_Ability_CombatMedic_Cast,
		// Token: 0x04001B2D RID: 6957
		SFX_Ability_CombatMedic_Loop,
		// Token: 0x04001B2E RID: 6958
		SFX_Ability_CombatMedic_Travel,
		// Token: 0x04001B2F RID: 6959
		SFX_Ability_CombatMedic_Hit,
		// Token: 0x04001B30 RID: 6960
		SFX_Ability_Mortar_Cast,
		// Token: 0x04001B31 RID: 6961
		SFX_Ability_Mortar_Loop,
		// Token: 0x04001B32 RID: 6962
		SFX_Ability_Mortar_Travel,
		// Token: 0x04001B33 RID: 6963
		SFX_Ability_Mortar_Hit,
		// Token: 0x04001B34 RID: 6964
		SFX_Ability_TacticalFire_Cast,
		// Token: 0x04001B35 RID: 6965
		SFX_Ability_TacticalFire_Loop,
		// Token: 0x04001B36 RID: 6966
		SFX_Ability_TacticalFire_Travel,
		// Token: 0x04001B37 RID: 6967
		SFX_Ability_TacticalFire_Hit,
		// Token: 0x04001B38 RID: 6968
		SFX_Ability_DefensivePosition_Cast,
		// Token: 0x04001B39 RID: 6969
		SFX_Ability_DefensivePosition_Loop,
		// Token: 0x04001B3A RID: 6970
		SFX_Ability_DefensivePosition_Travel,
		// Token: 0x04001B3B RID: 6971
		SFX_Ability_DefensivePosition_Hit,
		// Token: 0x04001B3C RID: 6972
		SFX_Ability_MicroDetonator_Cast,
		// Token: 0x04001B3D RID: 6973
		SFX_Ability_MicroDetonator_Loop,
		// Token: 0x04001B3E RID: 6974
		SFX_Ability_MicroDetonator_Travel,
		// Token: 0x04001B3F RID: 6975
		SFX_Ability_MicroDetonator_Hit,
		// Token: 0x04001B40 RID: 6976
		SFX_Ability_MagneticScrapgun_Cast,
		// Token: 0x04001B41 RID: 6977
		SFX_Ability_MagneticScrapgun_Loop,
		// Token: 0x04001B42 RID: 6978
		SFX_Ability_MagneticScrapgun_Travel,
		// Token: 0x04001B43 RID: 6979
		SFX_Ability_MagneticScrapgun_Hit,
		// Token: 0x04001B44 RID: 6980
		SFX_Ability_BallLightning_Cast,
		// Token: 0x04001B45 RID: 6981
		SFX_Ability_BallLightning_Loop,
		// Token: 0x04001B46 RID: 6982
		SFX_Ability_BallLightning_Travel,
		// Token: 0x04001B47 RID: 6983
		SFX_Ability_BallLightning_Hit,
		// Token: 0x04001B48 RID: 6984
		SFX_Ability_BouncingBetty_Cast,
		// Token: 0x04001B49 RID: 6985
		SFX_Ability_BouncingBetty_Loop,
		// Token: 0x04001B4A RID: 6986
		SFX_Ability_BouncingBetty_Travel,
		// Token: 0x04001B4B RID: 6987
		SFX_Ability_BouncingBetty_Hit,
		// Token: 0x04001B4C RID: 6988
		SFX_Ability_Preparation_Cast,
		// Token: 0x04001B4D RID: 6989
		SFX_Ability_Preparation_Loop,
		// Token: 0x04001B4E RID: 6990
		SFX_Ability_Preparation_Travel,
		// Token: 0x04001B4F RID: 6991
		SFX_Ability_Preparation_Hit,
		// Token: 0x04001B50 RID: 6992
		SFX_Ability_Autoturret_Cast,
		// Token: 0x04001B51 RID: 6993
		SFX_Ability_Autoturret_Loop,
		// Token: 0x04001B52 RID: 6994
		SFX_Ability_Autoturret_Travel,
		// Token: 0x04001B53 RID: 6995
		SFX_Ability_Autoturret_Hit,
		// Token: 0x04001B54 RID: 6996
		SFX_Ability_Opportunist_Cast,
		// Token: 0x04001B55 RID: 6997
		SFX_Ability_Opportunist_Loop,
		// Token: 0x04001B56 RID: 6998
		SFX_Ability_Opportunist_Travel,
		// Token: 0x04001B57 RID: 6999
		SFX_Ability_Opportunist_Hit,
		// Token: 0x04001B58 RID: 7000
		SFX_Ability_HologramTrap_Cast,
		// Token: 0x04001B59 RID: 7001
		SFX_Ability_HologramTrap_Loop,
		// Token: 0x04001B5A RID: 7002
		SFX_Ability_HologramTrap_Travel,
		// Token: 0x04001B5B RID: 7003
		SFX_Ability_HologramTrap_Hit,
		// Token: 0x04001B5C RID: 7004
		SFX_Ability_LimpetMine_Cast,
		// Token: 0x04001B5D RID: 7005
		SFX_Ability_LimpetMine_Loop,
		// Token: 0x04001B5E RID: 7006
		SFX_Ability_LimpetMine_Travel,
		// Token: 0x04001B5F RID: 7007
		SFX_Ability_LimpetMine_Hit,
		// Token: 0x04001B60 RID: 7008
		SFX_Ability_RocketVolley_Cast,
		// Token: 0x04001B61 RID: 7009
		SFX_Ability_RocketVolley_Loop,
		// Token: 0x04001B62 RID: 7010
		SFX_Ability_RocketVolley_Travel,
		// Token: 0x04001B63 RID: 7011
		SFX_Ability_RocketVolley_Hit,
		// Token: 0x04001B64 RID: 7012
		SFX_Ability_Pursuit_Cast,
		// Token: 0x04001B65 RID: 7013
		SFX_Ability_Pursuit_Loop,
		// Token: 0x04001B66 RID: 7014
		SFX_Ability_Pursuit_Travel,
		// Token: 0x04001B67 RID: 7015
		SFX_Ability_Pursuit_Hit,
		// Token: 0x04001B68 RID: 7016
		SFX_Ability_MarkedTarget_Cast,
		// Token: 0x04001B69 RID: 7017
		SFX_Ability_MarkedTarget_Loop,
		// Token: 0x04001B6A RID: 7018
		SFX_Ability_MarkedTarget_Travel,
		// Token: 0x04001B6B RID: 7019
		SFX_Ability_MarkedTarget_Hit,
		// Token: 0x04001B6C RID: 7020
		SFX_Ability_MarkedTarget_End,
		// Token: 0x04001B6D RID: 7021
		SFX_Ability_Reload_Cast,
		// Token: 0x04001B6E RID: 7022
		SFX_Ability_Reload_Loop,
		// Token: 0x04001B6F RID: 7023
		SFX_Ability_Reload_Travel,
		// Token: 0x04001B70 RID: 7024
		SFX_Ability_Reload_Hit,
		// Token: 0x04001B71 RID: 7025
		SFX_Ability_SeekerDroidSwarm_Cast,
		// Token: 0x04001B72 RID: 7026
		SFX_Ability_SeekerDroidSwarm_Loop,
		// Token: 0x04001B73 RID: 7027
		SFX_Ability_SeekerDroidSwarm_Travel,
		// Token: 0x04001B74 RID: 7028
		SFX_Ability_SeekerDroidSwarm_Hit,
		// Token: 0x04001B75 RID: 7029
		SFX_Ability_DualWield_Cast,
		// Token: 0x04001B76 RID: 7030
		SFX_Ability_DualWield_Loop,
		// Token: 0x04001B77 RID: 7031
		SFX_Ability_DualWield_Travel,
		// Token: 0x04001B78 RID: 7032
		SFX_Ability_DualWield_Hit,
		// Token: 0x04001B79 RID: 7033
		SFX_Ability_BladeDash_Cast,
		// Token: 0x04001B7A RID: 7034
		SFX_Ability_BladeDash_Loop,
		// Token: 0x04001B7B RID: 7035
		SFX_Ability_BladeDash_Travel,
		// Token: 0x04001B7C RID: 7036
		SFX_Ability_BladeDash_Hit,
		// Token: 0x04001B7D RID: 7037
		SFX_Ability_Riposte_Cast,
		// Token: 0x04001B7E RID: 7038
		SFX_Ability_Riposte_Loop,
		// Token: 0x04001B7F RID: 7039
		SFX_Ability_Riposte_Travel,
		// Token: 0x04001B80 RID: 7040
		SFX_Ability_Riposte_Hit,
		// Token: 0x04001B81 RID: 7041
		SFX_Ability_DefenseBreak_Cast,
		// Token: 0x04001B82 RID: 7042
		SFX_Ability_DefenseBreak_Loop,
		// Token: 0x04001B83 RID: 7043
		SFX_Ability_DefenseBreak_Travel,
		// Token: 0x04001B84 RID: 7044
		SFX_Ability_DefenseBreak_Hit,
		// Token: 0x04001B85 RID: 7045
		SFX_Ability_Durable_Cast,
		// Token: 0x04001B86 RID: 7046
		SFX_Ability_Durable_Loop,
		// Token: 0x04001B87 RID: 7047
		SFX_Ability_Durable_Travel,
		// Token: 0x04001B88 RID: 7048
		SFX_Ability_Durable_Hit,
		// Token: 0x04001B89 RID: 7049
		SFX_Ability_CombatRoll_Cast,
		// Token: 0x04001B8A RID: 7050
		SFX_Ability_CombatRoll_Loop,
		// Token: 0x04001B8B RID: 7051
		SFX_Ability_CombatRoll_Travel,
		// Token: 0x04001B8C RID: 7052
		SFX_Ability_CombatRoll_Hit,
		// Token: 0x04001B8D RID: 7053
		SFX_Ability_FlechetteGun_Cast,
		// Token: 0x04001B8E RID: 7054
		SFX_Ability_FlechetteGun_Loop,
		// Token: 0x04001B8F RID: 7055
		SFX_Ability_FlechetteGun_Travel,
		// Token: 0x04001B90 RID: 7056
		SFX_Ability_FlechetteGun_Hit,
		// Token: 0x04001B91 RID: 7057
		SFX_Ability_CleartheWay_Cast,
		// Token: 0x04001B92 RID: 7058
		SFX_Ability_CleartheWay_Loop,
		// Token: 0x04001B93 RID: 7059
		SFX_Ability_CleartheWay_Travel,
		// Token: 0x04001B94 RID: 7060
		SFX_Ability_CleartheWay_Hit,
		// Token: 0x04001B95 RID: 7061
		SFX_Ability_PowerKnuckles_Cast,
		// Token: 0x04001B96 RID: 7062
		SFX_Ability_PowerKnuckles_Loop,
		// Token: 0x04001B97 RID: 7063
		SFX_Ability_PowerKnuckles_Travel,
		// Token: 0x04001B98 RID: 7064
		SFX_Ability_PowerKnuckles_Hit,
		// Token: 0x04001B99 RID: 7065
		SFX_Ability_Charge_Cast,
		// Token: 0x04001B9A RID: 7066
		SFX_Ability_Charge_Loop,
		// Token: 0x04001B9B RID: 7067
		SFX_Ability_Charge_Travel,
		// Token: 0x04001B9C RID: 7068
		SFX_Ability_Charge_Hit,
		// Token: 0x04001B9D RID: 7069
		SFX_Ability_WildSwing_Cast,
		// Token: 0x04001B9E RID: 7070
		SFX_Ability_WildSwing_Loop,
		// Token: 0x04001B9F RID: 7071
		SFX_Ability_WildSwing_Travel,
		// Token: 0x04001BA0 RID: 7072
		SFX_Ability_WildSwing_Hit,
		// Token: 0x04001BA1 RID: 7073
		SFX_Ability_Frenzy_Cast,
		// Token: 0x04001BA2 RID: 7074
		SFX_Ability_Frenzy_Loop,
		// Token: 0x04001BA3 RID: 7075
		SFX_Ability_Frenzy_Travel,
		// Token: 0x04001BA4 RID: 7076
		SFX_Ability_Frenzy_Hit,
		// Token: 0x04001BA5 RID: 7077
		SFX_Ability_Bully_Cast,
		// Token: 0x04001BA6 RID: 7078
		SFX_Ability_Bully_Loop,
		// Token: 0x04001BA7 RID: 7079
		SFX_Ability_Bully_Travel,
		// Token: 0x04001BA8 RID: 7080
		SFX_Ability_Bully_Hit,
		// Token: 0x04001BA9 RID: 7081
		SFX_Ability_Streetwise_Cast,
		// Token: 0x04001BAA RID: 7082
		SFX_Ability_Streetwise_Loop,
		// Token: 0x04001BAB RID: 7083
		SFX_Ability_Streetwise_Travel,
		// Token: 0x04001BAC RID: 7084
		SFX_Ability_Streetwise_Hit,
		// Token: 0x04001BAD RID: 7085
		SFX_Ability_RunandGun_Cast,
		// Token: 0x04001BAE RID: 7086
		SFX_Ability_RunandGun_Loop,
		// Token: 0x04001BAF RID: 7087
		SFX_Ability_RunandGun_Travel,
		// Token: 0x04001BB0 RID: 7088
		SFX_Ability_RunandGun_Hit,
		// Token: 0x04001BB1 RID: 7089
		SFX_Ability_HoldoutBlasters_Cast,
		// Token: 0x04001BB2 RID: 7090
		SFX_Ability_HoldoutBlasters_Loop,
		// Token: 0x04001BB3 RID: 7091
		SFX_Ability_HoldoutBlasters_Travel,
		// Token: 0x04001BB4 RID: 7092
		SFX_Ability_HoldoutBlasters_Hit,
		// Token: 0x04001BB5 RID: 7093
		SFX_Ability_Suckerpunch_Cast,
		// Token: 0x04001BB6 RID: 7094
		SFX_Ability_Suckerpunch_Loop,
		// Token: 0x04001BB7 RID: 7095
		SFX_Ability_Suckerpunch_Travel,
		// Token: 0x04001BB8 RID: 7096
		SFX_Ability_Suckerpunch_Hit,
		// Token: 0x04001BB9 RID: 7097
		SFX_Ability_Targeting_Cast,
		// Token: 0x04001BBA RID: 7098
		SFX_Ability_Targeting_Loop,
		// Token: 0x04001BBB RID: 7099
		SFX_Ability_Targeting_Travel,
		// Token: 0x04001BBC RID: 7100
		SFX_Ability_Targeting_Hit,
		// Token: 0x04001BBD RID: 7101
		SFX_Ability_ElectrostaticPulse_Cast,
		// Token: 0x04001BBE RID: 7102
		SFX_Ability_ElectrostaticPulse_Loop,
		// Token: 0x04001BBF RID: 7103
		SFX_Ability_ElectrostaticPulse_Travel,
		// Token: 0x04001BC0 RID: 7104
		SFX_Ability_ElectrostaticPulse_Hit,
		// Token: 0x04001BC1 RID: 7105
		SFX_Ability_PositionalAdvantage_Cast,
		// Token: 0x04001BC2 RID: 7106
		SFX_Ability_PositionalAdvantage_Loop,
		// Token: 0x04001BC3 RID: 7107
		SFX_Ability_PositionalAdvantage_Travel,
		// Token: 0x04001BC4 RID: 7108
		SFX_Ability_PositionalAdvantage_Hit,
		// Token: 0x04001BC5 RID: 7109
		SFX_Ability_ConcussionLauncher_Cast,
		// Token: 0x04001BC6 RID: 7110
		SFX_Ability_ConcussionLauncher_Loop,
		// Token: 0x04001BC7 RID: 7111
		SFX_Ability_ConcussionLauncher_Travel,
		// Token: 0x04001BC8 RID: 7112
		SFX_Ability_ConcussionLauncher_Hit,
		// Token: 0x04001BC9 RID: 7113
		SFX_Ability_ShieldsUp_Cast,
		// Token: 0x04001BCA RID: 7114
		SFX_Ability_ShieldsUp_Loop,
		// Token: 0x04001BCB RID: 7115
		SFX_Ability_ShieldsUp_Travel,
		// Token: 0x04001BCC RID: 7116
		SFX_Ability_ShieldsUp_Hit,
		// Token: 0x04001BCD RID: 7117
		SFX_Ability_BeskarPlating_Cast,
		// Token: 0x04001BCE RID: 7118
		SFX_Ability_BeskarPlating_Loop,
		// Token: 0x04001BCF RID: 7119
		SFX_Ability_BeskarPlating_Travel,
		// Token: 0x04001BD0 RID: 7120
		SFX_Ability_BeskarPlating_Hit,
		// Token: 0x04001BD1 RID: 7121
		SFX_Ability_Jetpack_Cast,
		// Token: 0x04001BD2 RID: 7122
		SFX_Ability_Jetpack_Loop,
		// Token: 0x04001BD3 RID: 7123
		SFX_Ability_Jetpack_Travel,
		// Token: 0x04001BD4 RID: 7124
		SFX_Ability_Jetpack_Hit,
		// Token: 0x04001BD5 RID: 7125
		SFX_Ability_GrappleCable_Cast,
		// Token: 0x04001BD6 RID: 7126
		SFX_Ability_GrappleCable_Loop,
		// Token: 0x04001BD7 RID: 7127
		SFX_Ability_GrappleCable_Travel,
		// Token: 0x04001BD8 RID: 7128
		SFX_Ability_GrappleCable_Hit,
		// Token: 0x04001BD9 RID: 7129
		SFX_Ability_DisciplinedAttacks_Cast,
		// Token: 0x04001BDA RID: 7130
		SFX_Ability_DisciplinedAttacks_Loop,
		// Token: 0x04001BDB RID: 7131
		SFX_Ability_DisciplinedAttacks_Travel,
		// Token: 0x04001BDC RID: 7132
		SFX_Ability_DisciplinedAttacks_Hit,
		// Token: 0x04001BDD RID: 7133
		SFX_Ability_BolaLauncher_Cast,
		// Token: 0x04001BDE RID: 7134
		SFX_Ability_BolaLauncher_Loop,
		// Token: 0x04001BDF RID: 7135
		SFX_Ability_BolaLauncher_Travel,
		// Token: 0x04001BE0 RID: 7136
		SFX_Ability_BolaLauncher_Hit,
		// Token: 0x04001BE1 RID: 7137
		SFX_Ability_ScatterGun_Cast,
		// Token: 0x04001BE2 RID: 7138
		SFX_Ability_ScatterGun_Loop,
		// Token: 0x04001BE3 RID: 7139
		SFX_Ability_ScatterGun_Travel,
		// Token: 0x04001BE4 RID: 7140
		SFX_Ability_ScatterGun_Hit,
		// Token: 0x04001BE5 RID: 7141
		SFX_Ability_GravitonBlast_Cast,
		// Token: 0x04001BE6 RID: 7142
		SFX_Ability_GravitonBlast_Loop,
		// Token: 0x04001BE7 RID: 7143
		SFX_Ability_GravitonBlast_Travel,
		// Token: 0x04001BE8 RID: 7144
		SFX_Ability_GravitonBlast_Hit,
		// Token: 0x04001BE9 RID: 7145
		SFX_Ability_Resolve_Cast,
		// Token: 0x04001BEA RID: 7146
		SFX_Ability_Resolve_Loop,
		// Token: 0x04001BEB RID: 7147
		SFX_Ability_Resolve_Travel,
		// Token: 0x04001BEC RID: 7148
		SFX_Ability_Resolve_Hit,
		// Token: 0x04001BED RID: 7149
		SFX_Ability_CrowdControl_Cast,
		// Token: 0x04001BEE RID: 7150
		SFX_Ability_CrowdControl_Loop,
		// Token: 0x04001BEF RID: 7151
		SFX_Ability_CrowdControl_Travel,
		// Token: 0x04001BF0 RID: 7152
		SFX_Ability_CrowdControl_Hit,
		// Token: 0x04001BF1 RID: 7153
		SFX_Ability_Cleave_Cast,
		// Token: 0x04001BF2 RID: 7154
		SFX_Ability_Cleave_Loop,
		// Token: 0x04001BF3 RID: 7155
		SFX_Ability_Cleave_Travel,
		// Token: 0x04001BF4 RID: 7156
		SFX_Ability_Cleave_Hit,
		// Token: 0x04001BF5 RID: 7157
		SFX_Ability_Berserk_Cast,
		// Token: 0x04001BF6 RID: 7158
		SFX_Ability_Berserk_Loop,
		// Token: 0x04001BF7 RID: 7159
		SFX_Ability_Berserk_Travel,
		// Token: 0x04001BF8 RID: 7160
		SFX_Ability_Berserk_Hit,
		// Token: 0x04001BF9 RID: 7161
		SFX_Ability_CoverSmoke_Cast,
		// Token: 0x04001BFA RID: 7162
		SFX_Ability_CoverSmoke_Loop,
		// Token: 0x04001BFB RID: 7163
		SFX_Ability_CoverSmoke_Travel,
		// Token: 0x04001BFC RID: 7164
		SFX_Ability_CoverSmoke_Hit,
		// Token: 0x04001BFD RID: 7165
		SFX_Ability_SnareTrap_Cast,
		// Token: 0x04001BFE RID: 7166
		SFX_Ability_SnareTrap_Loop,
		// Token: 0x04001BFF RID: 7167
		SFX_Ability_SnareTrap_Travel,
		// Token: 0x04001C00 RID: 7168
		SFX_Ability_SnareTrap_Hit,
		// Token: 0x04001C01 RID: 7169
		SFX_Ability_CryoGrenade_Cast,
		// Token: 0x04001C02 RID: 7170
		SFX_Ability_CryoGrenade_Loop,
		// Token: 0x04001C03 RID: 7171
		SFX_Ability_CryoGrenade_Travel,
		// Token: 0x04001C04 RID: 7172
		SFX_Ability_CryoGrenade_Hit,
		// Token: 0x04001C05 RID: 7173
		SFX_Ability_StickyBomb_Cast,
		// Token: 0x04001C06 RID: 7174
		SFX_Ability_StickyBomb_Loop,
		// Token: 0x04001C07 RID: 7175
		SFX_Ability_StickyBomb_Travel,
		// Token: 0x04001C08 RID: 7176
		SFX_Ability_StickyBomb_Hit,
		// Token: 0x04001C09 RID: 7177
		SFX_Ability_StasisField_Cast,
		// Token: 0x04001C0A RID: 7178
		SFX_Ability_StasisField_Loop,
		// Token: 0x04001C0B RID: 7179
		SFX_Ability_StasisField_Travel,
		// Token: 0x04001C0C RID: 7180
		SFX_Ability_StasisField_Hit,
		// Token: 0x04001C0D RID: 7181
		SFX_Ability_DefenseScreen_Cast,
		// Token: 0x04001C0E RID: 7182
		SFX_Ability_DefenseScreen_Loop,
		// Token: 0x04001C0F RID: 7183
		SFX_Ability_DefenseScreen_End,
		// Token: 0x04001C10 RID: 7184
		SFX_Ability_DefenseScreen_Hit,
		// Token: 0x04001C11 RID: 7185
		SFX_Ability_Taunt_Cast,
		// Token: 0x04001C12 RID: 7186
		SFX_Ability_Taunt_Loop,
		// Token: 0x04001C13 RID: 7187
		SFX_Ability_Taunt_Travel,
		// Token: 0x04001C14 RID: 7188
		SFX_Ability_Taunt_Hit,
		// Token: 0x04001C15 RID: 7189
		SFX_Ability_ShockStrikes_Cast,
		// Token: 0x04001C16 RID: 7190
		SFX_Ability_ShockStrikes_Loop,
		// Token: 0x04001C17 RID: 7191
		SFX_Ability_ShockStrikes_Travel,
		// Token: 0x04001C18 RID: 7192
		SFX_Ability_ShockStrikes_Hit,
		// Token: 0x04001C19 RID: 7193
		SFX_Ability_ThinkFastKid_Cast,
		// Token: 0x04001C1A RID: 7194
		SFX_Ability_ThinkFastKid_Loop,
		// Token: 0x04001C1B RID: 7195
		SFX_Ability_ThinkFastKid_Travel,
		// Token: 0x04001C1C RID: 7196
		SFX_Ability_ThinkFastKid_Hit,
		// Token: 0x04001C1D RID: 7197
		SFX_Ability_ThinkFastKid_End,
		// Token: 0x04001C1E RID: 7198
		SFX_Ability_MineField_Cast,
		// Token: 0x04001C1F RID: 7199
		SFX_Ability_MineField_Loop,
		// Token: 0x04001C20 RID: 7200
		SFX_Ability_MineField_Travel,
		// Token: 0x04001C21 RID: 7201
		SFX_Ability_MineField_Hit,
		// Token: 0x04001C22 RID: 7202
		SFX_Ability_MineField_LoopEnd,
		// Token: 0x04001C23 RID: 7203
		SFX_Ability_FanTheTrigger_Cast,
		// Token: 0x04001C24 RID: 7204
		SFX_Ability_FanTheTrigger_Travel,
		// Token: 0x04001C25 RID: 7205
		SFX_Ability_FanTheTrigger_Hit,
		// Token: 0x04001C26 RID: 7206
		SFX_Ability_PersonalShield_Cast,
		// Token: 0x04001C27 RID: 7207
		SFX_Ability_PersonalShield_Loop,
		// Token: 0x04001C28 RID: 7208
		SFX_Ability_PersonalShield_End,
		// Token: 0x04001C29 RID: 7209
		SFX_Ability_PersonalShield_Hit,
		// Token: 0x04001C2A RID: 7210
		SFX_Ability_Powercell_Cast,
		// Token: 0x04001C2B RID: 7211
		SFX_Ability_Powercell_Loop,
		// Token: 0x04001C2C RID: 7212
		SFX_Ability_Powercell_End,
		// Token: 0x04001C2D RID: 7213
		SFX_Ability_Powercell_Hit,
		// Token: 0x04001C2E RID: 7214
		SFX_Ability_StickyBomb_LoopEffected,
		// Token: 0x04001C2F RID: 7215
		SFX_FTE_R2D2,
		// Token: 0x04001C30 RID: 7216
		SFX_Ability_StickyBomb_BigHit,
		// Token: 0x04001C31 RID: 7217
		SFX_Ability_Biogrenade_Cast,
		// Token: 0x04001C32 RID: 7218
		SFX_Ability_Biogrenade_Travel,
		// Token: 0x04001C33 RID: 7219
		SFX_Ability_Biogrenade_Hit,
		// Token: 0x04001C34 RID: 7220
		SFX_Ability_ShieldSlam_Cast,
		// Token: 0x04001C35 RID: 7221
		SFX_Ability_ShieldSlam_Travel,
		// Token: 0x04001C36 RID: 7222
		SFX_Ability_ShieldSlam_Hit,
		// Token: 0x04001C37 RID: 7223
		SFX_Ability_ShieldCharge_Cast,
		// Token: 0x04001C38 RID: 7224
		SFX_Ability_ShieldCharge_Travel,
		// Token: 0x04001C39 RID: 7225
		SFX_Ability_ShieldCharge_Hit,
		// Token: 0x04001C3A RID: 7226
		SFX_Ability_3SnareGrenade_Cast,
		// Token: 0x04001C3B RID: 7227
		SFX_Ability_3SnareGrenade_Travel,
		// Token: 0x04001C3C RID: 7228
		SFX_Ability_3SnareGrenade_Hit,
		// Token: 0x04001C3D RID: 7229
		SFX_Ability_SupplyCache_Cast,
		// Token: 0x04001C3E RID: 7230
		SFX_Ability_SupplyCache_Hit,
		// Token: 0x04001C3F RID: 7231
		SFX_Ability_SupplyCache_End,
		// Token: 0x04001C40 RID: 7232
		SFX_Ability_SupplyCache_Loop,
		// Token: 0x04001C41 RID: 7233
		SFX_Ability_BurningGround_Cast,
		// Token: 0x04001C42 RID: 7234
		SFX_Ability_BurningGround_Loop,
		// Token: 0x04001C43 RID: 7235
		SFX_Ability_BurningGround_Travel,
		// Token: 0x04001C44 RID: 7236
		SFX_Ability_BurningGround_Hit,
		// Token: 0x04001C45 RID: 7237
		SFX_Ability_XGrenadeFire_Cast,
		// Token: 0x04001C46 RID: 7238
		SFX_Ability_XGrenadeFire_Loop,
		// Token: 0x04001C47 RID: 7239
		SFX_Ability_XGrenadeFire_Travel,
		// Token: 0x04001C48 RID: 7240
		SFX_Ability_XGrenadeFire_Hit,
		// Token: 0x04001C49 RID: 7241
		SFX_Ability_LaserFlurry_Cast,
		// Token: 0x04001C4A RID: 7242
		SFX_Ability_LaserFlurry_Travel,
		// Token: 0x04001C4B RID: 7243
		SFX_Ability_LaserFlurry_Hit,
		// Token: 0x04001C4C RID: 7244
		SFX_Ability_BoulderThrow_Cast,
		// Token: 0x04001C4D RID: 7245
		SFX_Ability_BoulderThrow_Travel,
		// Token: 0x04001C4E RID: 7246
		SFX_Ability_BoulderThrow_Hit,
		// Token: 0x04001C4F RID: 7247
		SFX_Ability_WampaCharge_Cast,
		// Token: 0x04001C50 RID: 7248
		SFX_Ability_WampaCharge_Travel,
		// Token: 0x04001C51 RID: 7249
		SFX_Ability_WampaCharge_Hit,
		// Token: 0x04001C52 RID: 7250
		SFX_Ability_SnareTrap_HitEnemy,
		// Token: 0x04001C53 RID: 7251
		SFX_Ability_ThermalDetonator_Explode,
		// Token: 0x04001C54 RID: 7252
		SFX_Ability_Blaster_Heavy_Cast,
		// Token: 0x04001C55 RID: 7253
		SFX_Ability_MissileVolley_R2_cast,
		// Token: 0x04001C56 RID: 7254
		SFX_Ability_MissileVolley_R2_Travel,
		// Token: 0x04001C57 RID: 7255
		SFX_Ability_MissileVolley_R2_Hit,
		// Token: 0x04001C58 RID: 7256
		SFX_Ability_Vibrosword_R2_cast,
		// Token: 0x04001C59 RID: 7257
		SFX_Ability_Vibrosword_R2_Hit,
		// Token: 0x04001C5A RID: 7258
		SFX_Ability_R2_Blaster_Rifle_R2_cast,
		// Token: 0x04001C5B RID: 7259
		SFX_Ability_R2_Blaster_Rifle_R2_Hit,
		// Token: 0x04001C5C RID: 7260
		SFX_Ability_R2_Blaster_R2_cast,
		// Token: 0x04001C5D RID: 7261
		SFX_Ability_R2_Blaster_R2_Hit,
		// Token: 0x04001C5E RID: 7262
		SFX_Ability_Roll_R2_cast,
		// Token: 0x04001C5F RID: 7263
		SFX_Ability_Grenade_R2_cast,
		// Token: 0x04001C60 RID: 7264
		SFX_Ability_Grenade_R2_Travel,
		// Token: 0x04001C61 RID: 7265
		SFX_Ability_Grenade_R2_Hit,
		// Token: 0x04001C62 RID: 7266
		SFX_Ability_BlackoutSmokeGrenade_R2_cast,
		// Token: 0x04001C63 RID: 7267
		SFX_Ability_BlackoutSmokeGrenade_R2_Hit,
		// Token: 0x04001C64 RID: 7268
		SFX_Ability_BlackoutSmokeGrenade_R2_Loop,
		// Token: 0x04001C65 RID: 7269
		SFX_Ability_Stimpack_R2_Loop,
		// Token: 0x04001C66 RID: 7270
		SFX_Ability_Stimpack_R2_Hit,
		// Token: 0x04001C67 RID: 7271
		SFX_Ability_Stimpack_R2_cast,
		// Token: 0x04001C68 RID: 7272
		SFX_Ability_ClusterBomb_R2_Blast,
		// Token: 0x04001C69 RID: 7273
		SFX_Ability_ClusterBomb_R2_cast,
		// Token: 0x04001C6A RID: 7274
		SFX_Ability_IncendiaryGrenade_R2_Hit,
		// Token: 0x04001C6B RID: 7275
		SFX_Ability_IncendiaryGrenade_R2_Loop,
		// Token: 0x04001C6C RID: 7276
		SFX_Ability_IncendiaryGrenade_R2_cast,
		// Token: 0x04001C6D RID: 7277
		SFX_Ability_PersonalCloak_R2_Hit,
		// Token: 0x04001C6E RID: 7278
		SFX_Ability_PersonalCloak_R2_cast,
		// Token: 0x04001C6F RID: 7279
		SFX_Ability_PersonalCloak_R2_End,
		// Token: 0x04001C70 RID: 7280
		SFX_Ability_UltimateEMP_R2_Hit,
		// Token: 0x04001C71 RID: 7281
		SFX_Ability_UltimateEMP_R2_cast,
		// Token: 0x04001C72 RID: 7282
		SFX_Ability_FlameThrower_R2_Hit,
		// Token: 0x04001C73 RID: 7283
		SFX_Ability_FlameThrower_R2_Loop,
		// Token: 0x04001C74 RID: 7284
		SFX_Ability_FlameThrower_R2_End,
		// Token: 0x04001C75 RID: 7285
		SFX_Ability_Lightsaber_R2_cast1,
		// Token: 0x04001C76 RID: 7286
		SFX_Ability_Lightsaber_R2_cast2,
		// Token: 0x04001C77 RID: 7287
		SFX_Ability_Lightsaber_R2_cast3,
		// Token: 0x04001C78 RID: 7288
		SFX_Ability_Lightsaber_R2_Hit,
		// Token: 0x04001C79 RID: 7289
		SFX_Ability_GrenadeGoo_R2_cast,
		// Token: 0x04001C7A RID: 7290
		SFX_Ability_GrenadeGoo_R2_Travel,
		// Token: 0x04001C7B RID: 7291
		SFX_Ability_GrenadeGoo_R2_Hit,
		// Token: 0x04001C7C RID: 7292
		SFX_Ability_ShockMines_R2_cast,
		// Token: 0x04001C7D RID: 7293
		SFX_Ability_ShockMines_R2_Travel,
		// Token: 0x04001C7E RID: 7294
		SFX_Ability_ShockMines_R2_Hit,
		// Token: 0x04001C7F RID: 7295
		SFX_Ability_SniperShot_R2_Hit,
		// Token: 0x04001C80 RID: 7296
		SFX_Ability_SniperShot_R2_Travel,
		// Token: 0x04001C81 RID: 7297
		SFX_Ability_RocketsChanneled_R2_Travel,
		// Token: 0x04001C82 RID: 7298
		SFX_Ability_RocketsChanneled_R2_Hit,
		// Token: 0x04001C83 RID: 7299
		SFX_Ability_RocketsChanneled_R2_cast,
		// Token: 0x04001C84 RID: 7300
		SFX_Ability_MissileSwarm_R2_cast,
		// Token: 0x04001C85 RID: 7301
		SFX_Ability_MissileSwarm_R2_Hit,
		// Token: 0x04001C86 RID: 7302
		SFX_Ability_AssaultCharge_R2_cast,
		// Token: 0x04001C87 RID: 7303
		SFX_Ability_AssaultCharge_R2_Hit,
		// Token: 0x04001C88 RID: 7304
		SFX_Ability_Disruptor_R2_cast,
		// Token: 0x04001C89 RID: 7305
		SFX_Ability_Disruptor_R2_Loop,
		// Token: 0x04001C8A RID: 7306
		SFX_Ability_Disruptor_R2_Travel,
		// Token: 0x04001C8B RID: 7307
		SFX_Ability_Disruptor_R2_Hit,
		// Token: 0x04001C8C RID: 7308
		SFX_Ability_FocusedAim_R2_cast,
		// Token: 0x04001C8D RID: 7309
		SFX_Ability_FocusedAim_R2_Loop,
		// Token: 0x04001C8E RID: 7310
		SFX_Ability_FocusedAim_R2_Hit,
		// Token: 0x04001C8F RID: 7311
		SFX_Ability_StunBlaster_R2_cast,
		// Token: 0x04001C90 RID: 7312
		SFX_Ability_StunBlaster_R2_Loop,
		// Token: 0x04001C91 RID: 7313
		SFX_Ability_StunBlaster_R2_Travel,
		// Token: 0x04001C92 RID: 7314
		SFX_Ability_StunBlaster_R2_Hit,
		// Token: 0x04001C93 RID: 7315
		SFX_Ability_Barrage_R2_cast,
		// Token: 0x04001C94 RID: 7316
		SFX_Ability_Barrage_R2_Loop,
		// Token: 0x04001C95 RID: 7317
		SFX_Ability_Barrage_R2_Travel,
		// Token: 0x04001C96 RID: 7318
		SFX_Ability_Barrage_R2_Hit,
		// Token: 0x04001C97 RID: 7319
		SFX_Ability_TripodRifle_R2_cast,
		// Token: 0x04001C98 RID: 7320
		SFX_Ability_TripodRifle_R2_Loop,
		// Token: 0x04001C99 RID: 7321
		SFX_Ability_TripodRifle_R2_Travel,
		// Token: 0x04001C9A RID: 7322
		SFX_Ability_TripodRifle_R2_Hit,
		// Token: 0x04001C9B RID: 7323
		SFX_Ability_FireCoordination_R2_cast,
		// Token: 0x04001C9C RID: 7324
		SFX_Ability_FireCoordination_R2_Loop,
		// Token: 0x04001C9D RID: 7325
		SFX_Ability_FireCoordination_R2_Travel,
		// Token: 0x04001C9E RID: 7326
		SFX_Ability_FireCoordination_R2_Hit,
		// Token: 0x04001C9F RID: 7327
		SFX_Ability_TacticalRetreat_R2_cast,
		// Token: 0x04001CA0 RID: 7328
		SFX_Ability_TacticalRetreat_R2_Loop,
		// Token: 0x04001CA1 RID: 7329
		SFX_Ability_TacticalRetreat_R2_Travel,
		// Token: 0x04001CA2 RID: 7330
		SFX_Ability_TacticalRetreat_R2_Hit,
		// Token: 0x04001CA3 RID: 7331
		SFX_Ability_Rally_R2_cast,
		// Token: 0x04001CA4 RID: 7332
		SFX_Ability_Rally_R2_Loop,
		// Token: 0x04001CA5 RID: 7333
		SFX_Ability_Rally_R2_Travel,
		// Token: 0x04001CA6 RID: 7334
		SFX_Ability_Rally_R2_Hit,
		// Token: 0x04001CA7 RID: 7335
		SFX_Ability_BattleDroid_R2_cast,
		// Token: 0x04001CA8 RID: 7336
		SFX_Ability_BattleDroid_R2_Loop,
		// Token: 0x04001CA9 RID: 7337
		SFX_Ability_BattleDroid_R2_Travel,
		// Token: 0x04001CAA RID: 7338
		SFX_Ability_BattleDroid_R2_Hit,
		// Token: 0x04001CAB RID: 7339
		SFX_Ability_Juggernaut_R2_cast,
		// Token: 0x04001CAC RID: 7340
		SFX_Ability_Juggernaut_R2_Loop,
		// Token: 0x04001CAD RID: 7341
		SFX_Ability_Juggernaut_R2_Travel,
		// Token: 0x04001CAE RID: 7342
		SFX_Ability_Juggernaut_R2_Hit,
		// Token: 0x04001CAF RID: 7343
		SFX_Ability_PulseCannon_R2_cast,
		// Token: 0x04001CB0 RID: 7344
		SFX_Ability_PulseCannon_R2_Loop,
		// Token: 0x04001CB1 RID: 7345
		SFX_Ability_PulseCannon_R2_Travel,
		// Token: 0x04001CB2 RID: 7346
		SFX_Ability_PulseCannon_R2_Hit,
		// Token: 0x04001CB3 RID: 7347
		SFX_Ability_Sadism_R2_cast,
		// Token: 0x04001CB4 RID: 7348
		SFX_Ability_Sadism_R2_Loop,
		// Token: 0x04001CB5 RID: 7349
		SFX_Ability_Sadism_R2_Travel,
		// Token: 0x04001CB6 RID: 7350
		SFX_Ability_Sadism_R2_Hit,
		// Token: 0x04001CB7 RID: 7351
		SFX_Ability_Ruthless_R2_cast,
		// Token: 0x04001CB8 RID: 7352
		SFX_Ability_Ruthless_R2_Loop,
		// Token: 0x04001CB9 RID: 7353
		SFX_Ability_Ruthless_R2_Travel,
		// Token: 0x04001CBA RID: 7354
		SFX_Ability_Ruthless_R2_Hit,
		// Token: 0x04001CBB RID: 7355
		SFX_Ability_Intimidate_R2_cast,
		// Token: 0x04001CBC RID: 7356
		SFX_Ability_Intimidate_R2_Loop,
		// Token: 0x04001CBD RID: 7357
		SFX_Ability_Intimidate_R2_Travel,
		// Token: 0x04001CBE RID: 7358
		SFX_Ability_Intimidate_R2_Hit,
		// Token: 0x04001CBF RID: 7359
		SFX_Ability_DisintegrationBeam_R2_cast,
		// Token: 0x04001CC0 RID: 7360
		SFX_Ability_DisintegrationBeam_R2_Loop,
		// Token: 0x04001CC1 RID: 7361
		SFX_Ability_DisintegrationBeam_R2_Travel,
		// Token: 0x04001CC2 RID: 7362
		SFX_Ability_DisintegrationBeam_R2_Hit,
		// Token: 0x04001CC3 RID: 7363
		SFX_Ability_Brutality_R2_cast,
		// Token: 0x04001CC4 RID: 7364
		SFX_Ability_Brutality_R2_Loop,
		// Token: 0x04001CC5 RID: 7365
		SFX_Ability_Brutality_R2_Travel,
		// Token: 0x04001CC6 RID: 7366
		SFX_Ability_Brutality_R2_Hit,
		// Token: 0x04001CC7 RID: 7367
		SFX_Ability_MassiveStrike_R2_cast,
		// Token: 0x04001CC8 RID: 7368
		SFX_Ability_MassiveStrike_R2_Loop,
		// Token: 0x04001CC9 RID: 7369
		SFX_Ability_MassiveStrike_R2_Travel,
		// Token: 0x04001CCA RID: 7370
		SFX_Ability_MassiveStrike_R2_Hit,
		// Token: 0x04001CCB RID: 7371
		SFX_Ability_Accuracy_R2_cast,
		// Token: 0x04001CCC RID: 7372
		SFX_Ability_Accuracy_R2_Loop,
		// Token: 0x04001CCD RID: 7373
		SFX_Ability_Accuracy_R2_Travel,
		// Token: 0x04001CCE RID: 7374
		SFX_Ability_Accuracy_R2_Hit,
		// Token: 0x04001CCF RID: 7375
		SFX_Ability_Ambush_R2_cast,
		// Token: 0x04001CD0 RID: 7376
		SFX_Ability_Ambush_R2_Loop,
		// Token: 0x04001CD1 RID: 7377
		SFX_Ability_Ambush_R2_Travel,
		// Token: 0x04001CD2 RID: 7378
		SFX_Ability_Ambush_R2_Hit,
		// Token: 0x04001CD3 RID: 7379
		SFX_Ability_DartSpray_R2_cast,
		// Token: 0x04001CD4 RID: 7380
		SFX_Ability_DartSpray_R2_Loop,
		// Token: 0x04001CD5 RID: 7381
		SFX_Ability_DartSpray_R2_Travel,
		// Token: 0x04001CD6 RID: 7382
		SFX_Ability_DartSpray_R2_Hit,
		// Token: 0x04001CD7 RID: 7383
		SFX_Ability_DeadlyFocus_R2_cast,
		// Token: 0x04001CD8 RID: 7384
		SFX_Ability_DeadlyFocus_R2_Loop,
		// Token: 0x04001CD9 RID: 7385
		SFX_Ability_DeadlyFocus_R2_Travel,
		// Token: 0x04001CDA RID: 7386
		SFX_Ability_DeadlyFocus_R2_Hit,
		// Token: 0x04001CDB RID: 7387
		SFX_Ability_BlindingCloud_R2_cast,
		// Token: 0x04001CDC RID: 7388
		SFX_Ability_BlindingCloud_R2_Loop,
		// Token: 0x04001CDD RID: 7389
		SFX_Ability_BlindingCloud_R2_Travel,
		// Token: 0x04001CDE RID: 7390
		SFX_Ability_BlindingCloud_R2_Hit,
		// Token: 0x04001CDF RID: 7391
		SFX_Ability_Anatomy_R2_cast,
		// Token: 0x04001CE0 RID: 7392
		SFX_Ability_Anatomy_R2_Loop,
		// Token: 0x04001CE1 RID: 7393
		SFX_Ability_Anatomy_R2_Travel,
		// Token: 0x04001CE2 RID: 7394
		SFX_Ability_Anatomy_R2_Hit,
		// Token: 0x04001CE3 RID: 7395
		SFX_Ability_LeapingVeermok_R2_cast,
		// Token: 0x04001CE4 RID: 7396
		SFX_Ability_LeapingVeermok_R2_Loop,
		// Token: 0x04001CE5 RID: 7397
		SFX_Ability_LeapingVeermok_R2_Travel,
		// Token: 0x04001CE6 RID: 7398
		SFX_Ability_LeapingVeermok_R2_Hit,
		// Token: 0x04001CE7 RID: 7399
		SFX_Ability_ThrowingKnives_R2_cast,
		// Token: 0x04001CE8 RID: 7400
		SFX_Ability_ThrowingKnives_R2_Loop,
		// Token: 0x04001CE9 RID: 7401
		SFX_Ability_ThrowingKnives_R2_Travel,
		// Token: 0x04001CEA RID: 7402
		SFX_Ability_ThrowingKnives_R2_Hit,
		// Token: 0x04001CEB RID: 7403
		SFX_Ability_Brawler_R2_cast,
		// Token: 0x04001CEC RID: 7404
		SFX_Ability_Brawler_R2_Loop,
		// Token: 0x04001CED RID: 7405
		SFX_Ability_Brawler_R2_Travel,
		// Token: 0x04001CEE RID: 7406
		SFX_Ability_Brawler_R2_Hit,
		// Token: 0x04001CEF RID: 7407
		SFX_Ability_Counterpunch_R2_cast,
		// Token: 0x04001CF0 RID: 7408
		SFX_Ability_Counterpunch_R2_Loop,
		// Token: 0x04001CF1 RID: 7409
		SFX_Ability_Counterpunch_R2_Travel,
		// Token: 0x04001CF2 RID: 7410
		SFX_Ability_Counterpunch_R2_Hit,
		// Token: 0x04001CF3 RID: 7411
		SFX_Ability_Broker_R2_cast,
		// Token: 0x04001CF4 RID: 7412
		SFX_Ability_Broker_R2_Loop,
		// Token: 0x04001CF5 RID: 7413
		SFX_Ability_Broker_R2_Travel,
		// Token: 0x04001CF6 RID: 7414
		SFX_Ability_Broker_R2_Hit,
		// Token: 0x04001CF7 RID: 7415
		SFX_Ability_Charismatic_R2_cast,
		// Token: 0x04001CF8 RID: 7416
		SFX_Ability_Charismatic_R2_Loop,
		// Token: 0x04001CF9 RID: 7417
		SFX_Ability_Charismatic_R2_Travel,
		// Token: 0x04001CFA RID: 7418
		SFX_Ability_Charismatic_R2_Hit,
		// Token: 0x04001CFB RID: 7419
		SFX_Ability_Inspirational_R2_cast,
		// Token: 0x04001CFC RID: 7420
		SFX_Ability_Inspirational_R2_Loop,
		// Token: 0x04001CFD RID: 7421
		SFX_Ability_Inspirational_R2_Travel,
		// Token: 0x04001CFE RID: 7422
		SFX_Ability_Inspirational_R2_Hit,
		// Token: 0x04001CFF RID: 7423
		SFX_Ability_DiplomaticImmunity_R2_cast,
		// Token: 0x04001D00 RID: 7424
		SFX_Ability_DiplomaticImmunity_R2_Loop,
		// Token: 0x04001D01 RID: 7425
		SFX_Ability_DiplomaticImmunity_R2_Travel,
		// Token: 0x04001D02 RID: 7426
		SFX_Ability_DiplomaticImmunity_R2_Hit,
		// Token: 0x04001D03 RID: 7427
		SFX_Ability_Profiteer_R2_cast,
		// Token: 0x04001D04 RID: 7428
		SFX_Ability_Profiteer_R2_Loop,
		// Token: 0x04001D05 RID: 7429
		SFX_Ability_Profiteer_R2_Travel,
		// Token: 0x04001D06 RID: 7430
		SFX_Ability_Profiteer_R2_Hit,
		// Token: 0x04001D07 RID: 7431
		SFX_Ability_CorellianLuck_R2_cast,
		// Token: 0x04001D08 RID: 7432
		SFX_Ability_CorellianLuck_R2_Loop,
		// Token: 0x04001D09 RID: 7433
		SFX_Ability_CorellianLuck_R2_Travel,
		// Token: 0x04001D0A RID: 7434
		SFX_Ability_CorellianLuck_R2_Hit,
		// Token: 0x04001D0B RID: 7435
		SFX_Ability_CorellianLuck_R2_End,
		// Token: 0x04001D0C RID: 7436
		SFX_Ability_TrashTalk_R2_cast,
		// Token: 0x04001D0D RID: 7437
		SFX_Ability_TrashTalk_R2_Loop,
		// Token: 0x04001D0E RID: 7438
		SFX_Ability_TrashTalk_R2_Travel,
		// Token: 0x04001D0F RID: 7439
		SFX_Ability_TrashTalk_R2_Hit,
		// Token: 0x04001D10 RID: 7440
		SFX_Ability_StackedDeck_R2_cast,
		// Token: 0x04001D11 RID: 7441
		SFX_Ability_StackedDeck_R2_Loop,
		// Token: 0x04001D12 RID: 7442
		SFX_Ability_StackedDeck_R2_Travel,
		// Token: 0x04001D13 RID: 7443
		SFX_Ability_StackedDeck_R2_Hit,
		// Token: 0x04001D14 RID: 7444
		SFX_Ability_Resources_R2_cast,
		// Token: 0x04001D15 RID: 7445
		SFX_Ability_Resources_R2_Loop,
		// Token: 0x04001D16 RID: 7446
		SFX_Ability_Resources_R2_Travel,
		// Token: 0x04001D17 RID: 7447
		SFX_Ability_Resources_R2_Hit,
		// Token: 0x04001D18 RID: 7448
		SFX_Ability_BodyDouble_R2_cast,
		// Token: 0x04001D19 RID: 7449
		SFX_Ability_BodyDouble_R2_Loop,
		// Token: 0x04001D1A RID: 7450
		SFX_Ability_BodyDouble_R2_Travel,
		// Token: 0x04001D1B RID: 7451
		SFX_Ability_BodyDouble_R2_Hit,
		// Token: 0x04001D1C RID: 7452
		SFX_Ability_Inspire_R2_cast,
		// Token: 0x04001D1D RID: 7453
		SFX_Ability_Inspire_R2_Loop,
		// Token: 0x04001D1E RID: 7454
		SFX_Ability_Inspire_R2_Travel,
		// Token: 0x04001D1F RID: 7455
		SFX_Ability_Inspire_R2_Hit,
		// Token: 0x04001D20 RID: 7456
		SFX_Ability_Persuasion_R2_cast,
		// Token: 0x04001D21 RID: 7457
		SFX_Ability_Persuasion_R2_Loop,
		// Token: 0x04001D22 RID: 7458
		SFX_Ability_Persuasion_R2_Travel,
		// Token: 0x04001D23 RID: 7459
		SFX_Ability_Persuasion_R2_Hit,
		// Token: 0x04001D24 RID: 7460
		SFX_Ability_TemporaryKnighthood_R2_cast,
		// Token: 0x04001D25 RID: 7461
		SFX_Ability_TemporaryKnighthood_R2_Loop,
		// Token: 0x04001D26 RID: 7462
		SFX_Ability_TemporaryKnighthood_R2_Travel,
		// Token: 0x04001D27 RID: 7463
		SFX_Ability_TemporaryKnighthood_R2_Hit,
		// Token: 0x04001D28 RID: 7464
		SFX_Ability_R2_HitandFade_R2_cast,
		// Token: 0x04001D29 RID: 7465
		SFX_Ability_R2_HitandFade_R2_Loop,
		// Token: 0x04001D2A RID: 7466
		SFX_Ability_R2_HitandFade_R2_Travel,
		// Token: 0x04001D2B RID: 7467
		SFX_Ability_R2_HitandFade_R2_Hit,
		// Token: 0x04001D2C RID: 7468
		SFX_Ability_Reposition_R2_cast,
		// Token: 0x04001D2D RID: 7469
		SFX_Ability_Reposition_R2_Loop,
		// Token: 0x04001D2E RID: 7470
		SFX_Ability_Reposition_R2_Travel,
		// Token: 0x04001D2F RID: 7471
		SFX_Ability_Reposition_R2_Hit,
		// Token: 0x04001D30 RID: 7472
		SFX_Ability_FlashbangGrenade_R2_cast,
		// Token: 0x04001D31 RID: 7473
		SFX_Ability_FlashbangGrenade_R2_Loop,
		// Token: 0x04001D32 RID: 7474
		SFX_Ability_FlashbangGrenade_R2_Travel,
		// Token: 0x04001D33 RID: 7475
		SFX_Ability_FlashbangGrenade_R2_Hit,
		// Token: 0x04001D34 RID: 7476
		SFX_Ability_Caltrops_R2_cast,
		// Token: 0x04001D35 RID: 7477
		SFX_Ability_Caltrops_R2_Loop,
		// Token: 0x04001D36 RID: 7478
		SFX_Ability_Caltrops_R2_Travel,
		// Token: 0x04001D37 RID: 7479
		SFX_Ability_Caltrops_R2_Hit,
		// Token: 0x04001D38 RID: 7480
		SFX_Ability_CombatMedic_R2_cast,
		// Token: 0x04001D39 RID: 7481
		SFX_Ability_CombatMedic_R2_Loop,
		// Token: 0x04001D3A RID: 7482
		SFX_Ability_CombatMedic_R2_Travel,
		// Token: 0x04001D3B RID: 7483
		SFX_Ability_CombatMedic_R2_Hit,
		// Token: 0x04001D3C RID: 7484
		SFX_Ability_Mortar_R2_cast,
		// Token: 0x04001D3D RID: 7485
		SFX_Ability_Mortar_R2_Loop,
		// Token: 0x04001D3E RID: 7486
		SFX_Ability_Mortar_R2_Travel,
		// Token: 0x04001D3F RID: 7487
		SFX_Ability_Mortar_R2_Hit,
		// Token: 0x04001D40 RID: 7488
		SFX_Ability_TacticalFire_R2_cast,
		// Token: 0x04001D41 RID: 7489
		SFX_Ability_TacticalFire_R2_Loop,
		// Token: 0x04001D42 RID: 7490
		SFX_Ability_TacticalFire_R2_Travel,
		// Token: 0x04001D43 RID: 7491
		SFX_Ability_TacticalFire_R2_Hit,
		// Token: 0x04001D44 RID: 7492
		SFX_Ability_DefensivePosition_R2_cast,
		// Token: 0x04001D45 RID: 7493
		SFX_Ability_DefensivePosition_R2_Loop,
		// Token: 0x04001D46 RID: 7494
		SFX_Ability_DefensivePosition_R2_Travel,
		// Token: 0x04001D47 RID: 7495
		SFX_Ability_DefensivePosition_R2_Hit,
		// Token: 0x04001D48 RID: 7496
		SFX_Ability_MicroDetonator_R2_cast,
		// Token: 0x04001D49 RID: 7497
		SFX_Ability_MicroDetonator_R2_Loop,
		// Token: 0x04001D4A RID: 7498
		SFX_Ability_MicroDetonator_R2_Travel,
		// Token: 0x04001D4B RID: 7499
		SFX_Ability_MicroDetonator_R2_Hit,
		// Token: 0x04001D4C RID: 7500
		SFX_Ability_MagneticScrapgun_R2_cast,
		// Token: 0x04001D4D RID: 7501
		SFX_Ability_MagneticScrapgun_R2_Loop,
		// Token: 0x04001D4E RID: 7502
		SFX_Ability_MagneticScrapgun_R2_Travel,
		// Token: 0x04001D4F RID: 7503
		SFX_Ability_MagneticScrapgun_R2_Hit,
		// Token: 0x04001D50 RID: 7504
		SFX_Ability_BallLightning_R2_cast,
		// Token: 0x04001D51 RID: 7505
		SFX_Ability_BallLightning_R2_Loop,
		// Token: 0x04001D52 RID: 7506
		SFX_Ability_BallLightning_R2_Travel,
		// Token: 0x04001D53 RID: 7507
		SFX_Ability_BallLightning_R2_Hit,
		// Token: 0x04001D54 RID: 7508
		SFX_Ability_BouncingBetty_R2_cast,
		// Token: 0x04001D55 RID: 7509
		SFX_Ability_BouncingBetty_R2_Loop,
		// Token: 0x04001D56 RID: 7510
		SFX_Ability_BouncingBetty_R2_Travel,
		// Token: 0x04001D57 RID: 7511
		SFX_Ability_BouncingBetty_R2_Hit,
		// Token: 0x04001D58 RID: 7512
		SFX_Ability_Preparation_R2_cast,
		// Token: 0x04001D59 RID: 7513
		SFX_Ability_Preparation_R2_Loop,
		// Token: 0x04001D5A RID: 7514
		SFX_Ability_Preparation_R2_Travel,
		// Token: 0x04001D5B RID: 7515
		SFX_Ability_Preparation_R2_Hit,
		// Token: 0x04001D5C RID: 7516
		SFX_Ability_Autoturret_R2_cast,
		// Token: 0x04001D5D RID: 7517
		SFX_Ability_Autoturret_R2_Loop,
		// Token: 0x04001D5E RID: 7518
		SFX_Ability_Autoturret_R2_Travel,
		// Token: 0x04001D5F RID: 7519
		SFX_Ability_Autoturret_R2_Hit,
		// Token: 0x04001D60 RID: 7520
		SFX_Ability_Opportunist_R2_cast,
		// Token: 0x04001D61 RID: 7521
		SFX_Ability_Opportunist_R2_Loop,
		// Token: 0x04001D62 RID: 7522
		SFX_Ability_Opportunist_R2_Travel,
		// Token: 0x04001D63 RID: 7523
		SFX_Ability_Opportunist_R2_Hit,
		// Token: 0x04001D64 RID: 7524
		SFX_Ability_HologramTrap_R2_cast,
		// Token: 0x04001D65 RID: 7525
		SFX_Ability_HologramTrap_R2_Loop,
		// Token: 0x04001D66 RID: 7526
		SFX_Ability_HologramTrap_R2_Travel,
		// Token: 0x04001D67 RID: 7527
		SFX_Ability_HologramTrap_R2_Hit,
		// Token: 0x04001D68 RID: 7528
		SFX_Ability_LimpetMine_R2_cast,
		// Token: 0x04001D69 RID: 7529
		SFX_Ability_LimpetMine_R2_Loop,
		// Token: 0x04001D6A RID: 7530
		SFX_Ability_LimpetMine_R2_Travel,
		// Token: 0x04001D6B RID: 7531
		SFX_Ability_LimpetMine_R2_Hit,
		// Token: 0x04001D6C RID: 7532
		SFX_Ability_RocketVolley_R2_cast,
		// Token: 0x04001D6D RID: 7533
		SFX_Ability_RocketVolley_R2_Loop,
		// Token: 0x04001D6E RID: 7534
		SFX_Ability_RocketVolley_R2_Travel,
		// Token: 0x04001D6F RID: 7535
		SFX_Ability_RocketVolley_R2_Hit,
		// Token: 0x04001D70 RID: 7536
		SFX_Ability_Pursuit_R2_cast,
		// Token: 0x04001D71 RID: 7537
		SFX_Ability_Pursuit_R2_Loop,
		// Token: 0x04001D72 RID: 7538
		SFX_Ability_Pursuit_R2_Travel,
		// Token: 0x04001D73 RID: 7539
		SFX_Ability_Pursuit_R2_Hit,
		// Token: 0x04001D74 RID: 7540
		SFX_Ability_MarkedTarget_R2_cast,
		// Token: 0x04001D75 RID: 7541
		SFX_Ability_MarkedTarget_R2_Loop,
		// Token: 0x04001D76 RID: 7542
		SFX_Ability_MarkedTarget_R2_Travel,
		// Token: 0x04001D77 RID: 7543
		SFX_Ability_MarkedTarget_R2_Hit,
		// Token: 0x04001D78 RID: 7544
		SFX_Ability_MarkedTarget_R2_End,
		// Token: 0x04001D79 RID: 7545
		SFX_Ability_Reload_R2_cast,
		// Token: 0x04001D7A RID: 7546
		SFX_Ability_Reload_R2_Loop,
		// Token: 0x04001D7B RID: 7547
		SFX_Ability_Reload_R2_Travel,
		// Token: 0x04001D7C RID: 7548
		SFX_Ability_Reload_R2_Hit,
		// Token: 0x04001D7D RID: 7549
		SFX_Ability_SeekerDroidSwarm_R2_cast,
		// Token: 0x04001D7E RID: 7550
		SFX_Ability_SeekerDroidSwarm_R2_Loop,
		// Token: 0x04001D7F RID: 7551
		SFX_Ability_SeekerDroidSwarm_R2_Travel,
		// Token: 0x04001D80 RID: 7552
		SFX_Ability_SeekerDroidSwarm_R2_Hit,
		// Token: 0x04001D81 RID: 7553
		SFX_Ability_DualWield_R2_cast,
		// Token: 0x04001D82 RID: 7554
		SFX_Ability_DualWield_R2_Loop,
		// Token: 0x04001D83 RID: 7555
		SFX_Ability_DualWield_R2_Travel,
		// Token: 0x04001D84 RID: 7556
		SFX_Ability_DualWield_R2_Hit,
		// Token: 0x04001D85 RID: 7557
		SFX_Ability_BladeDash_R2_cast,
		// Token: 0x04001D86 RID: 7558
		SFX_Ability_BladeDash_R2_Loop,
		// Token: 0x04001D87 RID: 7559
		SFX_Ability_BladeDash_R2_Travel,
		// Token: 0x04001D88 RID: 7560
		SFX_Ability_BladeDash_R2_Hit,
		// Token: 0x04001D89 RID: 7561
		SFX_Ability_Riposte_R2_cast,
		// Token: 0x04001D8A RID: 7562
		SFX_Ability_Riposte_R2_Loop,
		// Token: 0x04001D8B RID: 7563
		SFX_Ability_Riposte_R2_Travel,
		// Token: 0x04001D8C RID: 7564
		SFX_Ability_Riposte_R2_Hit,
		// Token: 0x04001D8D RID: 7565
		SFX_Ability_DefenseBreak_R2_cast,
		// Token: 0x04001D8E RID: 7566
		SFX_Ability_DefenseBreak_R2_Loop,
		// Token: 0x04001D8F RID: 7567
		SFX_Ability_DefenseBreak_R2_Travel,
		// Token: 0x04001D90 RID: 7568
		SFX_Ability_DefenseBreak_R2_Hit,
		// Token: 0x04001D91 RID: 7569
		SFX_Ability_Durable_R2_cast,
		// Token: 0x04001D92 RID: 7570
		SFX_Ability_Durable_R2_Loop,
		// Token: 0x04001D93 RID: 7571
		SFX_Ability_Durable_R2_Travel,
		// Token: 0x04001D94 RID: 7572
		SFX_Ability_Durable_R2_Hit,
		// Token: 0x04001D95 RID: 7573
		SFX_Ability_CombatRoll_R2_cast,
		// Token: 0x04001D96 RID: 7574
		SFX_Ability_CombatRoll_R2_Loop,
		// Token: 0x04001D97 RID: 7575
		SFX_Ability_CombatRoll_R2_Travel,
		// Token: 0x04001D98 RID: 7576
		SFX_Ability_CombatRoll_R2_Hit,
		// Token: 0x04001D99 RID: 7577
		SFX_Ability_FlechetteGun_R2_cast,
		// Token: 0x04001D9A RID: 7578
		SFX_Ability_FlechetteGun_R2_Loop,
		// Token: 0x04001D9B RID: 7579
		SFX_Ability_FlechetteGun_R2_Travel,
		// Token: 0x04001D9C RID: 7580
		SFX_Ability_FlechetteGun_R2_Hit,
		// Token: 0x04001D9D RID: 7581
		SFX_Ability_CleartheWay_R2_cast,
		// Token: 0x04001D9E RID: 7582
		SFX_Ability_CleartheWay_R2_Loop,
		// Token: 0x04001D9F RID: 7583
		SFX_Ability_CleartheWay_R2_Travel,
		// Token: 0x04001DA0 RID: 7584
		SFX_Ability_CleartheWay_R2_Hit,
		// Token: 0x04001DA1 RID: 7585
		SFX_Ability_PowerKnuckles_R2_cast,
		// Token: 0x04001DA2 RID: 7586
		SFX_Ability_PowerKnuckles_R2_Loop,
		// Token: 0x04001DA3 RID: 7587
		SFX_Ability_PowerKnuckles_R2_Travel,
		// Token: 0x04001DA4 RID: 7588
		SFX_Ability_PowerKnuckles_R2_Hit,
		// Token: 0x04001DA5 RID: 7589
		SFX_Ability_Charge_R2_cast,
		// Token: 0x04001DA6 RID: 7590
		SFX_Ability_Charge_R2_Loop,
		// Token: 0x04001DA7 RID: 7591
		SFX_Ability_Charge_R2_Travel,
		// Token: 0x04001DA8 RID: 7592
		SFX_Ability_Charge_R2_Hit,
		// Token: 0x04001DA9 RID: 7593
		SFX_Ability_WildSwing_R2_cast,
		// Token: 0x04001DAA RID: 7594
		SFX_Ability_WildSwing_R2_Loop,
		// Token: 0x04001DAB RID: 7595
		SFX_Ability_WildSwing_R2_Travel,
		// Token: 0x04001DAC RID: 7596
		SFX_Ability_WildSwing_R2_Hit,
		// Token: 0x04001DAD RID: 7597
		SFX_Ability_Frenzy_R2_cast,
		// Token: 0x04001DAE RID: 7598
		SFX_Ability_Frenzy_R2_Loop,
		// Token: 0x04001DAF RID: 7599
		SFX_Ability_Frenzy_R2_Travel,
		// Token: 0x04001DB0 RID: 7600
		SFX_Ability_Frenzy_R2_Hit,
		// Token: 0x04001DB1 RID: 7601
		SFX_Ability_Bully_R2_cast,
		// Token: 0x04001DB2 RID: 7602
		SFX_Ability_Bully_R2_Loop,
		// Token: 0x04001DB3 RID: 7603
		SFX_Ability_Bully_R2_Travel,
		// Token: 0x04001DB4 RID: 7604
		SFX_Ability_Bully_R2_Hit,
		// Token: 0x04001DB5 RID: 7605
		SFX_Ability_Streetwise_R2_cast,
		// Token: 0x04001DB6 RID: 7606
		SFX_Ability_Streetwise_R2_Loop,
		// Token: 0x04001DB7 RID: 7607
		SFX_Ability_Streetwise_R2_Travel,
		// Token: 0x04001DB8 RID: 7608
		SFX_Ability_Streetwise_R2_Hit,
		// Token: 0x04001DB9 RID: 7609
		SFX_Ability_RunandGun_R2_cast,
		// Token: 0x04001DBA RID: 7610
		SFX_Ability_RunandGun_R2_Loop,
		// Token: 0x04001DBB RID: 7611
		SFX_Ability_RunandGun_R2_Travel,
		// Token: 0x04001DBC RID: 7612
		SFX_Ability_RunandGun_R2_Hit,
		// Token: 0x04001DBD RID: 7613
		SFX_Ability_HoldoutBlasters_R2_cast,
		// Token: 0x04001DBE RID: 7614
		SFX_Ability_HoldoutBlasters_R2_Loop,
		// Token: 0x04001DBF RID: 7615
		SFX_Ability_HoldoutBlasters_R2_Travel,
		// Token: 0x04001DC0 RID: 7616
		SFX_Ability_HoldoutBlasters_R2_Hit,
		// Token: 0x04001DC1 RID: 7617
		SFX_Ability_Suckerpunch_R2_cast,
		// Token: 0x04001DC2 RID: 7618
		SFX_Ability_Suckerpunch_R2_Loop,
		// Token: 0x04001DC3 RID: 7619
		SFX_Ability_Suckerpunch_R2_Travel,
		// Token: 0x04001DC4 RID: 7620
		SFX_Ability_Suckerpunch_R2_Hit,
		// Token: 0x04001DC5 RID: 7621
		SFX_Ability_Targeting_R2_cast,
		// Token: 0x04001DC6 RID: 7622
		SFX_Ability_Targeting_R2_Loop,
		// Token: 0x04001DC7 RID: 7623
		SFX_Ability_Targeting_R2_Travel,
		// Token: 0x04001DC8 RID: 7624
		SFX_Ability_Targeting_R2_Hit,
		// Token: 0x04001DC9 RID: 7625
		SFX_Ability_ElectrostaticPulse_R2_cast,
		// Token: 0x04001DCA RID: 7626
		SFX_Ability_ElectrostaticPulse_R2_Loop,
		// Token: 0x04001DCB RID: 7627
		SFX_Ability_ElectrostaticPulse_R2_Travel,
		// Token: 0x04001DCC RID: 7628
		SFX_Ability_ElectrostaticPulse_R2_Hit,
		// Token: 0x04001DCD RID: 7629
		SFX_Ability_PositionalAdvantage_R2_cast,
		// Token: 0x04001DCE RID: 7630
		SFX_Ability_PositionalAdvantage_R2_Loop,
		// Token: 0x04001DCF RID: 7631
		SFX_Ability_PositionalAdvantage_R2_Travel,
		// Token: 0x04001DD0 RID: 7632
		SFX_Ability_PositionalAdvantage_R2_Hit,
		// Token: 0x04001DD1 RID: 7633
		SFX_Ability_ConcussionLauncher_R2_cast,
		// Token: 0x04001DD2 RID: 7634
		SFX_Ability_ConcussionLauncher_R2_Loop,
		// Token: 0x04001DD3 RID: 7635
		SFX_Ability_ConcussionLauncher_R2_Travel,
		// Token: 0x04001DD4 RID: 7636
		SFX_Ability_ConcussionLauncher_R2_Hit,
		// Token: 0x04001DD5 RID: 7637
		SFX_Ability_ShieldsUp_R2_cast,
		// Token: 0x04001DD6 RID: 7638
		SFX_Ability_ShieldsUp_R2_Loop,
		// Token: 0x04001DD7 RID: 7639
		SFX_Ability_ShieldsUp_R2_Travel,
		// Token: 0x04001DD8 RID: 7640
		SFX_Ability_ShieldsUp_R2_Hit,
		// Token: 0x04001DD9 RID: 7641
		SFX_Ability_BeskarPlating_R2_cast,
		// Token: 0x04001DDA RID: 7642
		SFX_Ability_BeskarPlating_R2_Loop,
		// Token: 0x04001DDB RID: 7643
		SFX_Ability_BeskarPlating_R2_Travel,
		// Token: 0x04001DDC RID: 7644
		SFX_Ability_BeskarPlating_R2_Hit,
		// Token: 0x04001DDD RID: 7645
		SFX_Ability_Jetpack_R2_cast,
		// Token: 0x04001DDE RID: 7646
		SFX_Ability_Jetpack_R2_Loop,
		// Token: 0x04001DDF RID: 7647
		SFX_Ability_Jetpack_R2_Travel,
		// Token: 0x04001DE0 RID: 7648
		SFX_Ability_Jetpack_R2_Hit,
		// Token: 0x04001DE1 RID: 7649
		SFX_Ability_GrappleCable_R2_cast,
		// Token: 0x04001DE2 RID: 7650
		SFX_Ability_GrappleCable_R2_Loop,
		// Token: 0x04001DE3 RID: 7651
		SFX_Ability_GrappleCable_R2_Travel,
		// Token: 0x04001DE4 RID: 7652
		SFX_Ability_GrappleCable_R2_Hit,
		// Token: 0x04001DE5 RID: 7653
		SFX_Ability_DisciplinedAttacks_R2_cast,
		// Token: 0x04001DE6 RID: 7654
		SFX_Ability_DisciplinedAttacks_R2_Loop,
		// Token: 0x04001DE7 RID: 7655
		SFX_Ability_DisciplinedAttacks_R2_Travel,
		// Token: 0x04001DE8 RID: 7656
		SFX_Ability_DisciplinedAttacks_R2_Hit,
		// Token: 0x04001DE9 RID: 7657
		SFX_Ability_BolaLauncher_R2_cast,
		// Token: 0x04001DEA RID: 7658
		SFX_Ability_BolaLauncher_R2_Loop,
		// Token: 0x04001DEB RID: 7659
		SFX_Ability_BolaLauncher_R2_Travel,
		// Token: 0x04001DEC RID: 7660
		SFX_Ability_BolaLauncher_R2_Hit,
		// Token: 0x04001DED RID: 7661
		SFX_Ability_ScatterGun_R2_cast,
		// Token: 0x04001DEE RID: 7662
		SFX_Ability_ScatterGun_R2_Loop,
		// Token: 0x04001DEF RID: 7663
		SFX_Ability_ScatterGun_R2_Travel,
		// Token: 0x04001DF0 RID: 7664
		SFX_Ability_ScatterGun_R2_Hit,
		// Token: 0x04001DF1 RID: 7665
		SFX_Ability_GravitonBlast_R2_cast,
		// Token: 0x04001DF2 RID: 7666
		SFX_Ability_GravitonBlast_R2_Loop,
		// Token: 0x04001DF3 RID: 7667
		SFX_Ability_GravitonBlast_R2_Travel,
		// Token: 0x04001DF4 RID: 7668
		SFX_Ability_GravitonBlast_R2_Hit,
		// Token: 0x04001DF5 RID: 7669
		SFX_Ability_Resolve_R2_cast,
		// Token: 0x04001DF6 RID: 7670
		SFX_Ability_Resolve_R2_Loop,
		// Token: 0x04001DF7 RID: 7671
		SFX_Ability_Resolve_R2_Travel,
		// Token: 0x04001DF8 RID: 7672
		SFX_Ability_Resolve_R2_Hit,
		// Token: 0x04001DF9 RID: 7673
		SFX_Ability_CrowdControl_R2_cast,
		// Token: 0x04001DFA RID: 7674
		SFX_Ability_CrowdControl_R2_Loop,
		// Token: 0x04001DFB RID: 7675
		SFX_Ability_CrowdControl_R2_Travel,
		// Token: 0x04001DFC RID: 7676
		SFX_Ability_CrowdControl_R2_Hit,
		// Token: 0x04001DFD RID: 7677
		SFX_Ability_Cleave_R2_cast,
		// Token: 0x04001DFE RID: 7678
		SFX_Ability_Cleave_R2_Loop,
		// Token: 0x04001DFF RID: 7679
		SFX_Ability_Cleave_R2_Travel,
		// Token: 0x04001E00 RID: 7680
		SFX_Ability_Cleave_R2_Hit,
		// Token: 0x04001E01 RID: 7681
		SFX_Ability_Berserk_R2_cast,
		// Token: 0x04001E02 RID: 7682
		SFX_Ability_Berserk_R2_Loop,
		// Token: 0x04001E03 RID: 7683
		SFX_Ability_Berserk_R2_Travel,
		// Token: 0x04001E04 RID: 7684
		SFX_Ability_Berserk_R2_Hit,
		// Token: 0x04001E05 RID: 7685
		SFX_Ability_CoverSmoke_R2_cast,
		// Token: 0x04001E06 RID: 7686
		SFX_Ability_CoverSmoke_R2_Loop,
		// Token: 0x04001E07 RID: 7687
		SFX_Ability_CoverSmoke_R2_Travel,
		// Token: 0x04001E08 RID: 7688
		SFX_Ability_CoverSmoke_R2_Hit,
		// Token: 0x04001E09 RID: 7689
		SFX_Ability_SnareTrap_R2_cast,
		// Token: 0x04001E0A RID: 7690
		SFX_Ability_SnareTrap_R2_Loop,
		// Token: 0x04001E0B RID: 7691
		SFX_Ability_SnareTrap_R2_Travel,
		// Token: 0x04001E0C RID: 7692
		SFX_Ability_SnareTrap_R2_Hit,
		// Token: 0x04001E0D RID: 7693
		SFX_Ability_CryoGrenade_R2_cast,
		// Token: 0x04001E0E RID: 7694
		SFX_Ability_CryoGrenade_R2_Loop,
		// Token: 0x04001E0F RID: 7695
		SFX_Ability_CryoGrenade_R2_Travel,
		// Token: 0x04001E10 RID: 7696
		SFX_Ability_CryoGrenade_R2_Hit,
		// Token: 0x04001E11 RID: 7697
		SFX_Ability_StickyBomb_R2_cast,
		// Token: 0x04001E12 RID: 7698
		SFX_Ability_StickyBomb_R2_Loop,
		// Token: 0x04001E13 RID: 7699
		SFX_Ability_StickyBomb_R2_Travel,
		// Token: 0x04001E14 RID: 7700
		SFX_Ability_StickyBomb_R2_Hit,
		// Token: 0x04001E15 RID: 7701
		SFX_Ability_StasisField_R2_cast,
		// Token: 0x04001E16 RID: 7702
		SFX_Ability_StasisField_R2_Loop,
		// Token: 0x04001E17 RID: 7703
		SFX_Ability_StasisField_R2_Travel,
		// Token: 0x04001E18 RID: 7704
		SFX_Ability_StasisField_R2_Hit,
		// Token: 0x04001E19 RID: 7705
		SFX_Ability_DefenseScreen_R2_cast,
		// Token: 0x04001E1A RID: 7706
		SFX_Ability_DefenseScreen_R2_Loop,
		// Token: 0x04001E1B RID: 7707
		SFX_Ability_DefenseScreen_R2_End,
		// Token: 0x04001E1C RID: 7708
		SFX_Ability_DefenseScreen_R2_Hit,
		// Token: 0x04001E1D RID: 7709
		SFX_Ability_Taunt_R2_cast,
		// Token: 0x04001E1E RID: 7710
		SFX_Ability_Taunt_R2_Loop,
		// Token: 0x04001E1F RID: 7711
		SFX_Ability_Taunt_R2_Travel,
		// Token: 0x04001E20 RID: 7712
		SFX_Ability_Taunt_R2_Hit,
		// Token: 0x04001E21 RID: 7713
		SFX_Ability_ShockStrikes_R2_cast,
		// Token: 0x04001E22 RID: 7714
		SFX_Ability_ShockStrikes_R2_Loop,
		// Token: 0x04001E23 RID: 7715
		SFX_Ability_ShockStrikes_R2_Travel,
		// Token: 0x04001E24 RID: 7716
		SFX_Ability_ShockStrikes_R2_Hit,
		// Token: 0x04001E25 RID: 7717
		SFX_Ability_ThinkFastKid_R2_cast,
		// Token: 0x04001E26 RID: 7718
		SFX_Ability_ThinkFastKid_R2_Loop,
		// Token: 0x04001E27 RID: 7719
		SFX_Ability_ThinkFastKid_R2_Travel,
		// Token: 0x04001E28 RID: 7720
		SFX_Ability_ThinkFastKid_R2_Hit,
		// Token: 0x04001E29 RID: 7721
		SFX_Ability_ThinkFastKid_R2_End,
		// Token: 0x04001E2A RID: 7722
		SFX_Ability_MineField_R2_cast,
		// Token: 0x04001E2B RID: 7723
		SFX_Ability_MineField_R2_Loop,
		// Token: 0x04001E2C RID: 7724
		SFX_Ability_MineField_R2_Travel,
		// Token: 0x04001E2D RID: 7725
		SFX_Ability_MineField_R2_Hit,
		// Token: 0x04001E2E RID: 7726
		SFX_Ability_MineField_R2_LoopEnd,
		// Token: 0x04001E2F RID: 7727
		SFX_Ability_FanTheTrigger_R2_cast,
		// Token: 0x04001E30 RID: 7728
		SFX_Ability_FanTheTrigger_R2_Travel,
		// Token: 0x04001E31 RID: 7729
		SFX_Ability_FanTheTrigger_R2_Hit,
		// Token: 0x04001E32 RID: 7730
		SFX_Ability_PersonalShield_R2_cast,
		// Token: 0x04001E33 RID: 7731
		SFX_Ability_PersonalShield_R2_Loop,
		// Token: 0x04001E34 RID: 7732
		SFX_Ability_PersonalShield_R2_End,
		// Token: 0x04001E35 RID: 7733
		SFX_Ability_PersonalShield_R2_Hit,
		// Token: 0x04001E36 RID: 7734
		SFX_Ability_Powercell_R2_cast,
		// Token: 0x04001E37 RID: 7735
		SFX_Ability_Powercell_R2_Loop,
		// Token: 0x04001E38 RID: 7736
		SFX_Ability_Powercell_R2_End,
		// Token: 0x04001E39 RID: 7737
		SFX_Ability_Powercell_R2_Hit,
		// Token: 0x04001E3A RID: 7738
		SFX_Ability_StickyBomb_R2_LoopEffected,
		// Token: 0x04001E3B RID: 7739
		SFX_Ability_Biogrenade_R2_cast,
		// Token: 0x04001E3C RID: 7740
		SFX_Ability_Biogrenade_R2_Travel,
		// Token: 0x04001E3D RID: 7741
		SFX_Ability_Biogrenade_R2_Hit,
		// Token: 0x04001E3E RID: 7742
		SFX_Ability_ShieldSlam_R2_cast,
		// Token: 0x04001E3F RID: 7743
		SFX_Ability_ShieldSlam_R2_Travel,
		// Token: 0x04001E40 RID: 7744
		SFX_Ability_ShieldSlam_R2_Hit,
		// Token: 0x04001E41 RID: 7745
		SFX_Ability_ShieldCharge_R2_cast,
		// Token: 0x04001E42 RID: 7746
		SFX_Ability_ShieldCharge_R2_Travel,
		// Token: 0x04001E43 RID: 7747
		SFX_Ability_ShieldCharge_R2_Hit,
		// Token: 0x04001E44 RID: 7748
		SFX_Ability_3SnareGrenade_R2_cast,
		// Token: 0x04001E45 RID: 7749
		SFX_Ability_3SnareGrenade_R2_Travel,
		// Token: 0x04001E46 RID: 7750
		SFX_Ability_3SnareGrenade_R2_Hit,
		// Token: 0x04001E47 RID: 7751
		SFX_Ability_SupplyCache_R2_cast,
		// Token: 0x04001E48 RID: 7752
		SFX_Ability_SupplyCache_R2_Hit,
		// Token: 0x04001E49 RID: 7753
		SFX_Ability_SupplyCache_R2_End,
		// Token: 0x04001E4A RID: 7754
		SFX_Ability_SupplyCache_R2_Loop,
		// Token: 0x04001E4B RID: 7755
		SFX_Ability_BurningGround_R2_cast,
		// Token: 0x04001E4C RID: 7756
		SFX_Ability_BurningGround_R2_Loop,
		// Token: 0x04001E4D RID: 7757
		SFX_Ability_BurningGround_R2_Travel,
		// Token: 0x04001E4E RID: 7758
		SFX_Ability_BurningGround_R2_Hit,
		// Token: 0x04001E4F RID: 7759
		SFX_Ability_XGrenadeFire_R2_cast,
		// Token: 0x04001E50 RID: 7760
		SFX_Ability_XGrenadeFire_R2_Loop,
		// Token: 0x04001E51 RID: 7761
		SFX_Ability_XGrenadeFire_R2_Travel,
		// Token: 0x04001E52 RID: 7762
		SFX_Ability_XGrenadeFire_R2_Hit,
		// Token: 0x04001E53 RID: 7763
		SFX_Ability_LaserFlurry_R2_cast,
		// Token: 0x04001E54 RID: 7764
		SFX_Ability_LaserFlurry_R2_Travel,
		// Token: 0x04001E55 RID: 7765
		SFX_Ability_LaserFlurry_R2_Hit,
		// Token: 0x04001E56 RID: 7766
		SFX_Ability_BoulderThrow_R2_cast,
		// Token: 0x04001E57 RID: 7767
		SFX_Ability_BoulderThrow_R2_Travel,
		// Token: 0x04001E58 RID: 7768
		SFX_Ability_BoulderThrow_R2_Hit,
		// Token: 0x04001E59 RID: 7769
		SFX_Ability_WampaCharge_R2_cast,
		// Token: 0x04001E5A RID: 7770
		SFX_Ability_WampaCharge_R2_Travel,
		// Token: 0x04001E5B RID: 7771
		SFX_Ability_WampaCharge_R2_Hit,
		// Token: 0x04001E5C RID: 7772
		SFX_Ability_SnareTrap_R2_HitEnemy,
		// Token: 0x04001E5D RID: 7773
		SFX_Ability_R2_Blaster_Heavy_R2_cast,
		// Token: 0x04001E5E RID: 7774
		SFX_Ability_MissileVolley_R3_cast,
		// Token: 0x04001E5F RID: 7775
		SFX_Ability_MissileVolley_R3_Travel,
		// Token: 0x04001E60 RID: 7776
		SFX_Ability_MissileVolley_R3_Hit,
		// Token: 0x04001E61 RID: 7777
		SFX_Ability_Vibrosword_R3_cast,
		// Token: 0x04001E62 RID: 7778
		SFX_Ability_Vibrosword_R3_Hit,
		// Token: 0x04001E63 RID: 7779
		SFX_Ability_R3_Blaster_Rifle_R3_cast,
		// Token: 0x04001E64 RID: 7780
		SFX_Ability_R3_Blaster_Rifle_R3_Hit,
		// Token: 0x04001E65 RID: 7781
		SFX_Ability_R3_Blaster_R3_cast,
		// Token: 0x04001E66 RID: 7782
		SFX_Ability_R3_Blaster_R3_Hit,
		// Token: 0x04001E67 RID: 7783
		SFX_Ability_Roll_R3_cast,
		// Token: 0x04001E68 RID: 7784
		SFX_Ability_Grenade_R3_cast,
		// Token: 0x04001E69 RID: 7785
		SFX_Ability_Grenade_R3_Travel,
		// Token: 0x04001E6A RID: 7786
		SFX_Ability_Grenade_R3_Hit,
		// Token: 0x04001E6B RID: 7787
		SFX_Ability_BlackoutSmokeGrenade_R3_cast,
		// Token: 0x04001E6C RID: 7788
		SFX_Ability_BlackoutSmokeGrenade_R3_Hit,
		// Token: 0x04001E6D RID: 7789
		SFX_Ability_BlackoutSmokeGrenade_R3_Loop,
		// Token: 0x04001E6E RID: 7790
		SFX_Ability_Stimpack_R3_Loop,
		// Token: 0x04001E6F RID: 7791
		SFX_Ability_Stimpack_R3_Hit,
		// Token: 0x04001E70 RID: 7792
		SFX_Ability_Stimpack_R3_cast,
		// Token: 0x04001E71 RID: 7793
		SFX_Ability_ClusterBomb_R3_Blast,
		// Token: 0x04001E72 RID: 7794
		SFX_Ability_ClusterBomb_R3_cast,
		// Token: 0x04001E73 RID: 7795
		SFX_Ability_IncendiaryGrenade_R3_Hit,
		// Token: 0x04001E74 RID: 7796
		SFX_Ability_IncendiaryGrenade_R3_Loop,
		// Token: 0x04001E75 RID: 7797
		SFX_Ability_IncendiaryGrenade_R3_cast,
		// Token: 0x04001E76 RID: 7798
		SFX_Ability_PersonalCloak_R3_Hit,
		// Token: 0x04001E77 RID: 7799
		SFX_Ability_PersonalCloak_R3_cast,
		// Token: 0x04001E78 RID: 7800
		SFX_Ability_PersonalCloak_R3_End,
		// Token: 0x04001E79 RID: 7801
		SFX_Ability_UltimateEMP_R3_Hit,
		// Token: 0x04001E7A RID: 7802
		SFX_Ability_UltimateEMP_R3_cast,
		// Token: 0x04001E7B RID: 7803
		SFX_Ability_FlameThrower_R3_Hit,
		// Token: 0x04001E7C RID: 7804
		SFX_Ability_FlameThrower_R3_Loop,
		// Token: 0x04001E7D RID: 7805
		SFX_Ability_FlameThrower_R3_End,
		// Token: 0x04001E7E RID: 7806
		SFX_Ability_Lightsaber_R3_cast1,
		// Token: 0x04001E7F RID: 7807
		SFX_Ability_Lightsaber_R3_cast2,
		// Token: 0x04001E80 RID: 7808
		SFX_Ability_Lightsaber_R3_cast3,
		// Token: 0x04001E81 RID: 7809
		SFX_Ability_Lightsaber_R3_Hit,
		// Token: 0x04001E82 RID: 7810
		SFX_Ability_GrenadeGoo_R3_cast,
		// Token: 0x04001E83 RID: 7811
		SFX_Ability_GrenadeGoo_R3_Travel,
		// Token: 0x04001E84 RID: 7812
		SFX_Ability_GrenadeGoo_R3_Hit,
		// Token: 0x04001E85 RID: 7813
		SFX_Ability_ShockMines_R3_cast,
		// Token: 0x04001E86 RID: 7814
		SFX_Ability_ShockMines_R3_Travel,
		// Token: 0x04001E87 RID: 7815
		SFX_Ability_ShockMines_R3_Hit,
		// Token: 0x04001E88 RID: 7816
		SFX_Ability_SniperShot_R3_Hit,
		// Token: 0x04001E89 RID: 7817
		SFX_Ability_SniperShot_R3_Travel,
		// Token: 0x04001E8A RID: 7818
		SFX_Ability_RocketsChanneled_R3_Travel,
		// Token: 0x04001E8B RID: 7819
		SFX_Ability_RocketsChanneled_R3_Hit,
		// Token: 0x04001E8C RID: 7820
		SFX_Ability_RocketsChanneled_R3_cast,
		// Token: 0x04001E8D RID: 7821
		SFX_Ability_MissileSwarm_R3_cast,
		// Token: 0x04001E8E RID: 7822
		SFX_Ability_MissileSwarm_R3_Hit,
		// Token: 0x04001E8F RID: 7823
		SFX_Ability_AssaultCharge_R3_cast,
		// Token: 0x04001E90 RID: 7824
		SFX_Ability_AssaultCharge_R3_Hit,
		// Token: 0x04001E91 RID: 7825
		SFX_Ability_Disruptor_R3_cast,
		// Token: 0x04001E92 RID: 7826
		SFX_Ability_Disruptor_R3_Loop,
		// Token: 0x04001E93 RID: 7827
		SFX_Ability_Disruptor_R3_Travel,
		// Token: 0x04001E94 RID: 7828
		SFX_Ability_Disruptor_R3_Hit,
		// Token: 0x04001E95 RID: 7829
		SFX_Ability_FocusedAim_R3_cast,
		// Token: 0x04001E96 RID: 7830
		SFX_Ability_FocusedAim_R3_Loop,
		// Token: 0x04001E97 RID: 7831
		SFX_Ability_FocusedAim_R3_Hit,
		// Token: 0x04001E98 RID: 7832
		SFX_Ability_StunBlaster_R3_cast,
		// Token: 0x04001E99 RID: 7833
		SFX_Ability_StunBlaster_R3_Loop,
		// Token: 0x04001E9A RID: 7834
		SFX_Ability_StunBlaster_R3_Travel,
		// Token: 0x04001E9B RID: 7835
		SFX_Ability_StunBlaster_R3_Hit,
		// Token: 0x04001E9C RID: 7836
		SFX_Ability_Barrage_R3_cast,
		// Token: 0x04001E9D RID: 7837
		SFX_Ability_Barrage_R3_Loop,
		// Token: 0x04001E9E RID: 7838
		SFX_Ability_Barrage_R3_Travel,
		// Token: 0x04001E9F RID: 7839
		SFX_Ability_Barrage_R3_Hit,
		// Token: 0x04001EA0 RID: 7840
		SFX_Ability_TripodRifle_R3_cast,
		// Token: 0x04001EA1 RID: 7841
		SFX_Ability_TripodRifle_R3_Loop,
		// Token: 0x04001EA2 RID: 7842
		SFX_Ability_TripodRifle_R3_Travel,
		// Token: 0x04001EA3 RID: 7843
		SFX_Ability_TripodRifle_R3_Hit,
		// Token: 0x04001EA4 RID: 7844
		SFX_Ability_FireCoordination_R3_cast,
		// Token: 0x04001EA5 RID: 7845
		SFX_Ability_FireCoordination_R3_Loop,
		// Token: 0x04001EA6 RID: 7846
		SFX_Ability_FireCoordination_R3_Travel,
		// Token: 0x04001EA7 RID: 7847
		SFX_Ability_FireCoordination_R3_Hit,
		// Token: 0x04001EA8 RID: 7848
		SFX_Ability_TacticalRetreat_R3_cast,
		// Token: 0x04001EA9 RID: 7849
		SFX_Ability_TacticalRetreat_R3_Loop,
		// Token: 0x04001EAA RID: 7850
		SFX_Ability_TacticalRetreat_R3_Travel,
		// Token: 0x04001EAB RID: 7851
		SFX_Ability_TacticalRetreat_R3_Hit,
		// Token: 0x04001EAC RID: 7852
		SFX_Ability_Rally_R3_cast,
		// Token: 0x04001EAD RID: 7853
		SFX_Ability_Rally_R3_Loop,
		// Token: 0x04001EAE RID: 7854
		SFX_Ability_Rally_R3_Travel,
		// Token: 0x04001EAF RID: 7855
		SFX_Ability_Rally_R3_Hit,
		// Token: 0x04001EB0 RID: 7856
		SFX_Ability_BattleDroid_R3_cast,
		// Token: 0x04001EB1 RID: 7857
		SFX_Ability_BattleDroid_R3_Loop,
		// Token: 0x04001EB2 RID: 7858
		SFX_Ability_BattleDroid_R3_Travel,
		// Token: 0x04001EB3 RID: 7859
		SFX_Ability_BattleDroid_R3_Hit,
		// Token: 0x04001EB4 RID: 7860
		SFX_Ability_Juggernaut_R3_cast,
		// Token: 0x04001EB5 RID: 7861
		SFX_Ability_Juggernaut_R3_Loop,
		// Token: 0x04001EB6 RID: 7862
		SFX_Ability_Juggernaut_R3_Travel,
		// Token: 0x04001EB7 RID: 7863
		SFX_Ability_Juggernaut_R3_Hit,
		// Token: 0x04001EB8 RID: 7864
		SFX_Ability_PulseCannon_R3_cast,
		// Token: 0x04001EB9 RID: 7865
		SFX_Ability_PulseCannon_R3_Loop,
		// Token: 0x04001EBA RID: 7866
		SFX_Ability_PulseCannon_R3_Travel,
		// Token: 0x04001EBB RID: 7867
		SFX_Ability_PulseCannon_R3_Hit,
		// Token: 0x04001EBC RID: 7868
		SFX_Ability_Sadism_R3_cast,
		// Token: 0x04001EBD RID: 7869
		SFX_Ability_Sadism_R3_Loop,
		// Token: 0x04001EBE RID: 7870
		SFX_Ability_Sadism_R3_Travel,
		// Token: 0x04001EBF RID: 7871
		SFX_Ability_Sadism_R3_Hit,
		// Token: 0x04001EC0 RID: 7872
		SFX_Ability_Ruthless_R3_cast,
		// Token: 0x04001EC1 RID: 7873
		SFX_Ability_Ruthless_R3_Loop,
		// Token: 0x04001EC2 RID: 7874
		SFX_Ability_Ruthless_R3_Travel,
		// Token: 0x04001EC3 RID: 7875
		SFX_Ability_Ruthless_R3_Hit,
		// Token: 0x04001EC4 RID: 7876
		SFX_Ability_Intimidate_R3_cast,
		// Token: 0x04001EC5 RID: 7877
		SFX_Ability_Intimidate_R3_Loop,
		// Token: 0x04001EC6 RID: 7878
		SFX_Ability_Intimidate_R3_Travel,
		// Token: 0x04001EC7 RID: 7879
		SFX_Ability_Intimidate_R3_Hit,
		// Token: 0x04001EC8 RID: 7880
		SFX_Ability_DisintegrationBeam_R3_cast,
		// Token: 0x04001EC9 RID: 7881
		SFX_Ability_DisintegrationBeam_R3_Loop,
		// Token: 0x04001ECA RID: 7882
		SFX_Ability_DisintegrationBeam_R3_Travel,
		// Token: 0x04001ECB RID: 7883
		SFX_Ability_DisintegrationBeam_R3_Hit,
		// Token: 0x04001ECC RID: 7884
		SFX_Ability_Brutality_R3_cast,
		// Token: 0x04001ECD RID: 7885
		SFX_Ability_Brutality_R3_Loop,
		// Token: 0x04001ECE RID: 7886
		SFX_Ability_Brutality_R3_Travel,
		// Token: 0x04001ECF RID: 7887
		SFX_Ability_Brutality_R3_Hit,
		// Token: 0x04001ED0 RID: 7888
		SFX_Ability_MassiveStrike_R3_cast,
		// Token: 0x04001ED1 RID: 7889
		SFX_Ability_MassiveStrike_R3_Loop,
		// Token: 0x04001ED2 RID: 7890
		SFX_Ability_MassiveStrike_R3_Travel,
		// Token: 0x04001ED3 RID: 7891
		SFX_Ability_MassiveStrike_R3_Hit,
		// Token: 0x04001ED4 RID: 7892
		SFX_Ability_Accuracy_R3_cast,
		// Token: 0x04001ED5 RID: 7893
		SFX_Ability_Accuracy_R3_Loop,
		// Token: 0x04001ED6 RID: 7894
		SFX_Ability_Accuracy_R3_Travel,
		// Token: 0x04001ED7 RID: 7895
		SFX_Ability_Accuracy_R3_Hit,
		// Token: 0x04001ED8 RID: 7896
		SFX_Ability_Ambush_R3_cast,
		// Token: 0x04001ED9 RID: 7897
		SFX_Ability_Ambush_R3_Loop,
		// Token: 0x04001EDA RID: 7898
		SFX_Ability_Ambush_R3_Travel,
		// Token: 0x04001EDB RID: 7899
		SFX_Ability_Ambush_R3_Hit,
		// Token: 0x04001EDC RID: 7900
		SFX_Ability_DartSpray_R3_cast,
		// Token: 0x04001EDD RID: 7901
		SFX_Ability_DartSpray_R3_Loop,
		// Token: 0x04001EDE RID: 7902
		SFX_Ability_DartSpray_R3_Travel,
		// Token: 0x04001EDF RID: 7903
		SFX_Ability_DartSpray_R3_Hit,
		// Token: 0x04001EE0 RID: 7904
		SFX_Ability_DeadlyFocus_R3_cast,
		// Token: 0x04001EE1 RID: 7905
		SFX_Ability_DeadlyFocus_R3_Loop,
		// Token: 0x04001EE2 RID: 7906
		SFX_Ability_DeadlyFocus_R3_Travel,
		// Token: 0x04001EE3 RID: 7907
		SFX_Ability_DeadlyFocus_R3_Hit,
		// Token: 0x04001EE4 RID: 7908
		SFX_Ability_BlindingCloud_R3_cast,
		// Token: 0x04001EE5 RID: 7909
		SFX_Ability_BlindingCloud_R3_Loop,
		// Token: 0x04001EE6 RID: 7910
		SFX_Ability_BlindingCloud_R3_Travel,
		// Token: 0x04001EE7 RID: 7911
		SFX_Ability_BlindingCloud_R3_Hit,
		// Token: 0x04001EE8 RID: 7912
		SFX_Ability_Anatomy_R3_cast,
		// Token: 0x04001EE9 RID: 7913
		SFX_Ability_Anatomy_R3_Loop,
		// Token: 0x04001EEA RID: 7914
		SFX_Ability_Anatomy_R3_Travel,
		// Token: 0x04001EEB RID: 7915
		SFX_Ability_Anatomy_R3_Hit,
		// Token: 0x04001EEC RID: 7916
		SFX_Ability_LeapingVeermok_R3_cast,
		// Token: 0x04001EED RID: 7917
		SFX_Ability_LeapingVeermok_R3_Loop,
		// Token: 0x04001EEE RID: 7918
		SFX_Ability_LeapingVeermok_R3_Travel,
		// Token: 0x04001EEF RID: 7919
		SFX_Ability_LeapingVeermok_R3_Hit,
		// Token: 0x04001EF0 RID: 7920
		SFX_Ability_ThrowingKnives_R3_cast,
		// Token: 0x04001EF1 RID: 7921
		SFX_Ability_ThrowingKnives_R3_Loop,
		// Token: 0x04001EF2 RID: 7922
		SFX_Ability_ThrowingKnives_R3_Travel,
		// Token: 0x04001EF3 RID: 7923
		SFX_Ability_ThrowingKnives_R3_Hit,
		// Token: 0x04001EF4 RID: 7924
		SFX_Ability_Brawler_R3_cast,
		// Token: 0x04001EF5 RID: 7925
		SFX_Ability_Brawler_R3_Loop,
		// Token: 0x04001EF6 RID: 7926
		SFX_Ability_Brawler_R3_Travel,
		// Token: 0x04001EF7 RID: 7927
		SFX_Ability_Brawler_R3_Hit,
		// Token: 0x04001EF8 RID: 7928
		SFX_Ability_Counterpunch_R3_cast,
		// Token: 0x04001EF9 RID: 7929
		SFX_Ability_Counterpunch_R3_Loop,
		// Token: 0x04001EFA RID: 7930
		SFX_Ability_Counterpunch_R3_Travel,
		// Token: 0x04001EFB RID: 7931
		SFX_Ability_Counterpunch_R3_Hit,
		// Token: 0x04001EFC RID: 7932
		SFX_Ability_Broker_R3_cast,
		// Token: 0x04001EFD RID: 7933
		SFX_Ability_Broker_R3_Loop,
		// Token: 0x04001EFE RID: 7934
		SFX_Ability_Broker_R3_Travel,
		// Token: 0x04001EFF RID: 7935
		SFX_Ability_Broker_R3_Hit,
		// Token: 0x04001F00 RID: 7936
		SFX_Ability_Charismatic_R3_cast,
		// Token: 0x04001F01 RID: 7937
		SFX_Ability_Charismatic_R3_Loop,
		// Token: 0x04001F02 RID: 7938
		SFX_Ability_Charismatic_R3_Travel,
		// Token: 0x04001F03 RID: 7939
		SFX_Ability_Charismatic_R3_Hit,
		// Token: 0x04001F04 RID: 7940
		SFX_Ability_Inspirational_R3_cast,
		// Token: 0x04001F05 RID: 7941
		SFX_Ability_Inspirational_R3_Loop,
		// Token: 0x04001F06 RID: 7942
		SFX_Ability_Inspirational_R3_Travel,
		// Token: 0x04001F07 RID: 7943
		SFX_Ability_Inspirational_R3_Hit,
		// Token: 0x04001F08 RID: 7944
		SFX_Ability_DiplomaticImmunity_R3_cast,
		// Token: 0x04001F09 RID: 7945
		SFX_Ability_DiplomaticImmunity_R3_Loop,
		// Token: 0x04001F0A RID: 7946
		SFX_Ability_DiplomaticImmunity_R3_Travel,
		// Token: 0x04001F0B RID: 7947
		SFX_Ability_DiplomaticImmunity_R3_Hit,
		// Token: 0x04001F0C RID: 7948
		SFX_Ability_Profiteer_R3_cast,
		// Token: 0x04001F0D RID: 7949
		SFX_Ability_Profiteer_R3_Loop,
		// Token: 0x04001F0E RID: 7950
		SFX_Ability_Profiteer_R3_Travel,
		// Token: 0x04001F0F RID: 7951
		SFX_Ability_Profiteer_R3_Hit,
		// Token: 0x04001F10 RID: 7952
		SFX_Ability_CorellianLuck_R3_cast,
		// Token: 0x04001F11 RID: 7953
		SFX_Ability_CorellianLuck_R3_Loop,
		// Token: 0x04001F12 RID: 7954
		SFX_Ability_CorellianLuck_R3_Travel,
		// Token: 0x04001F13 RID: 7955
		SFX_Ability_CorellianLuck_R3_Hit,
		// Token: 0x04001F14 RID: 7956
		SFX_Ability_CorellianLuck_R3_End,
		// Token: 0x04001F15 RID: 7957
		SFX_Ability_TrashTalk_R3_cast,
		// Token: 0x04001F16 RID: 7958
		SFX_Ability_TrashTalk_R3_Loop,
		// Token: 0x04001F17 RID: 7959
		SFX_Ability_TrashTalk_R3_Travel,
		// Token: 0x04001F18 RID: 7960
		SFX_Ability_TrashTalk_R3_Hit,
		// Token: 0x04001F19 RID: 7961
		SFX_Ability_StackedDeck_R3_cast,
		// Token: 0x04001F1A RID: 7962
		SFX_Ability_StackedDeck_R3_Loop,
		// Token: 0x04001F1B RID: 7963
		SFX_Ability_StackedDeck_R3_Travel,
		// Token: 0x04001F1C RID: 7964
		SFX_Ability_StackedDeck_R3_Hit,
		// Token: 0x04001F1D RID: 7965
		SFX_Ability_Resources_R3_cast,
		// Token: 0x04001F1E RID: 7966
		SFX_Ability_Resources_R3_Loop,
		// Token: 0x04001F1F RID: 7967
		SFX_Ability_Resources_R3_Travel,
		// Token: 0x04001F20 RID: 7968
		SFX_Ability_Resources_R3_Hit,
		// Token: 0x04001F21 RID: 7969
		SFX_Ability_BodyDouble_R3_cast,
		// Token: 0x04001F22 RID: 7970
		SFX_Ability_BodyDouble_R3_Loop,
		// Token: 0x04001F23 RID: 7971
		SFX_Ability_BodyDouble_R3_Travel,
		// Token: 0x04001F24 RID: 7972
		SFX_Ability_BodyDouble_R3_Hit,
		// Token: 0x04001F25 RID: 7973
		SFX_Ability_Inspire_R3_cast,
		// Token: 0x04001F26 RID: 7974
		SFX_Ability_Inspire_R3_Loop,
		// Token: 0x04001F27 RID: 7975
		SFX_Ability_Inspire_R3_Travel,
		// Token: 0x04001F28 RID: 7976
		SFX_Ability_Inspire_R3_Hit,
		// Token: 0x04001F29 RID: 7977
		SFX_Ability_Persuasion_R3_cast,
		// Token: 0x04001F2A RID: 7978
		SFX_Ability_Persuasion_R3_Loop,
		// Token: 0x04001F2B RID: 7979
		SFX_Ability_Persuasion_R3_Travel,
		// Token: 0x04001F2C RID: 7980
		SFX_Ability_Persuasion_R3_Hit,
		// Token: 0x04001F2D RID: 7981
		SFX_Ability_TemporaryKnighthood_R3_cast,
		// Token: 0x04001F2E RID: 7982
		SFX_Ability_TemporaryKnighthood_R3_Loop,
		// Token: 0x04001F2F RID: 7983
		SFX_Ability_TemporaryKnighthood_R3_Travel,
		// Token: 0x04001F30 RID: 7984
		SFX_Ability_TemporaryKnighthood_R3_Hit,
		// Token: 0x04001F31 RID: 7985
		SFX_Ability_R3_HitandFade_R3_cast,
		// Token: 0x04001F32 RID: 7986
		SFX_Ability_R3_HitandFade_R3_Loop,
		// Token: 0x04001F33 RID: 7987
		SFX_Ability_R3_HitandFade_R3_Travel,
		// Token: 0x04001F34 RID: 7988
		SFX_Ability_R3_HitandFade_R3_Hit,
		// Token: 0x04001F35 RID: 7989
		SFX_Ability_Reposition_R3_cast,
		// Token: 0x04001F36 RID: 7990
		SFX_Ability_Reposition_R3_Loop,
		// Token: 0x04001F37 RID: 7991
		SFX_Ability_Reposition_R3_Travel,
		// Token: 0x04001F38 RID: 7992
		SFX_Ability_Reposition_R3_Hit,
		// Token: 0x04001F39 RID: 7993
		SFX_Ability_FlashbangGrenade_R3_cast,
		// Token: 0x04001F3A RID: 7994
		SFX_Ability_FlashbangGrenade_R3_Loop,
		// Token: 0x04001F3B RID: 7995
		SFX_Ability_FlashbangGrenade_R3_Travel,
		// Token: 0x04001F3C RID: 7996
		SFX_Ability_FlashbangGrenade_R3_Hit,
		// Token: 0x04001F3D RID: 7997
		SFX_Ability_Caltrops_R3_cast,
		// Token: 0x04001F3E RID: 7998
		SFX_Ability_Caltrops_R3_Loop,
		// Token: 0x04001F3F RID: 7999
		SFX_Ability_Caltrops_R3_Travel,
		// Token: 0x04001F40 RID: 8000
		SFX_Ability_Caltrops_R3_Hit,
		// Token: 0x04001F41 RID: 8001
		SFX_Ability_CombatMedic_R3_cast,
		// Token: 0x04001F42 RID: 8002
		SFX_Ability_CombatMedic_R3_Loop,
		// Token: 0x04001F43 RID: 8003
		SFX_Ability_CombatMedic_R3_Travel,
		// Token: 0x04001F44 RID: 8004
		SFX_Ability_CombatMedic_R3_Hit,
		// Token: 0x04001F45 RID: 8005
		SFX_Ability_Mortar_R3_cast,
		// Token: 0x04001F46 RID: 8006
		SFX_Ability_Mortar_R3_Loop,
		// Token: 0x04001F47 RID: 8007
		SFX_Ability_Mortar_R3_Travel,
		// Token: 0x04001F48 RID: 8008
		SFX_Ability_Mortar_R3_Hit,
		// Token: 0x04001F49 RID: 8009
		SFX_Ability_TacticalFire_R3_cast,
		// Token: 0x04001F4A RID: 8010
		SFX_Ability_TacticalFire_R3_Loop,
		// Token: 0x04001F4B RID: 8011
		SFX_Ability_TacticalFire_R3_Travel,
		// Token: 0x04001F4C RID: 8012
		SFX_Ability_TacticalFire_R3_Hit,
		// Token: 0x04001F4D RID: 8013
		SFX_Ability_DefensivePosition_R3_cast,
		// Token: 0x04001F4E RID: 8014
		SFX_Ability_DefensivePosition_R3_Loop,
		// Token: 0x04001F4F RID: 8015
		SFX_Ability_DefensivePosition_R3_Travel,
		// Token: 0x04001F50 RID: 8016
		SFX_Ability_DefensivePosition_R3_Hit,
		// Token: 0x04001F51 RID: 8017
		SFX_Ability_MicroDetonator_R3_cast,
		// Token: 0x04001F52 RID: 8018
		SFX_Ability_MicroDetonator_R3_Loop,
		// Token: 0x04001F53 RID: 8019
		SFX_Ability_MicroDetonator_R3_Travel,
		// Token: 0x04001F54 RID: 8020
		SFX_Ability_MicroDetonator_R3_Hit,
		// Token: 0x04001F55 RID: 8021
		SFX_Ability_MagneticScrapgun_R3_cast,
		// Token: 0x04001F56 RID: 8022
		SFX_Ability_MagneticScrapgun_R3_Loop,
		// Token: 0x04001F57 RID: 8023
		SFX_Ability_MagneticScrapgun_R3_Travel,
		// Token: 0x04001F58 RID: 8024
		SFX_Ability_MagneticScrapgun_R3_Hit,
		// Token: 0x04001F59 RID: 8025
		SFX_Ability_BallLightning_R3_cast,
		// Token: 0x04001F5A RID: 8026
		SFX_Ability_BallLightning_R3_Loop,
		// Token: 0x04001F5B RID: 8027
		SFX_Ability_BallLightning_R3_Travel,
		// Token: 0x04001F5C RID: 8028
		SFX_Ability_BallLightning_R3_Hit,
		// Token: 0x04001F5D RID: 8029
		SFX_Ability_BouncingBetty_R3_cast,
		// Token: 0x04001F5E RID: 8030
		SFX_Ability_BouncingBetty_R3_Loop,
		// Token: 0x04001F5F RID: 8031
		SFX_Ability_BouncingBetty_R3_Travel,
		// Token: 0x04001F60 RID: 8032
		SFX_Ability_BouncingBetty_R3_Hit,
		// Token: 0x04001F61 RID: 8033
		SFX_Ability_Preparation_R3_cast,
		// Token: 0x04001F62 RID: 8034
		SFX_Ability_Preparation_R3_Loop,
		// Token: 0x04001F63 RID: 8035
		SFX_Ability_Preparation_R3_Travel,
		// Token: 0x04001F64 RID: 8036
		SFX_Ability_Preparation_R3_Hit,
		// Token: 0x04001F65 RID: 8037
		SFX_Ability_Autoturret_R3_cast,
		// Token: 0x04001F66 RID: 8038
		SFX_Ability_Autoturret_R3_Loop,
		// Token: 0x04001F67 RID: 8039
		SFX_Ability_Autoturret_R3_Travel,
		// Token: 0x04001F68 RID: 8040
		SFX_Ability_Autoturret_R3_Hit,
		// Token: 0x04001F69 RID: 8041
		SFX_Ability_Opportunist_R3_cast,
		// Token: 0x04001F6A RID: 8042
		SFX_Ability_Opportunist_R3_Loop,
		// Token: 0x04001F6B RID: 8043
		SFX_Ability_Opportunist_R3_Travel,
		// Token: 0x04001F6C RID: 8044
		SFX_Ability_Opportunist_R3_Hit,
		// Token: 0x04001F6D RID: 8045
		SFX_Ability_HologramTrap_R3_cast,
		// Token: 0x04001F6E RID: 8046
		SFX_Ability_HologramTrap_R3_Loop,
		// Token: 0x04001F6F RID: 8047
		SFX_Ability_HologramTrap_R3_Travel,
		// Token: 0x04001F70 RID: 8048
		SFX_Ability_HologramTrap_R3_Hit,
		// Token: 0x04001F71 RID: 8049
		SFX_Ability_LimpetMine_R3_cast,
		// Token: 0x04001F72 RID: 8050
		SFX_Ability_LimpetMine_R3_Loop,
		// Token: 0x04001F73 RID: 8051
		SFX_Ability_LimpetMine_R3_Travel,
		// Token: 0x04001F74 RID: 8052
		SFX_Ability_LimpetMine_R3_Hit,
		// Token: 0x04001F75 RID: 8053
		SFX_Ability_RocketVolley_R3_cast,
		// Token: 0x04001F76 RID: 8054
		SFX_Ability_RocketVolley_R3_Loop,
		// Token: 0x04001F77 RID: 8055
		SFX_Ability_RocketVolley_R3_Travel,
		// Token: 0x04001F78 RID: 8056
		SFX_Ability_RocketVolley_R3_Hit,
		// Token: 0x04001F79 RID: 8057
		SFX_Ability_Pursuit_R3_cast,
		// Token: 0x04001F7A RID: 8058
		SFX_Ability_Pursuit_R3_Loop,
		// Token: 0x04001F7B RID: 8059
		SFX_Ability_Pursuit_R3_Travel,
		// Token: 0x04001F7C RID: 8060
		SFX_Ability_Pursuit_R3_Hit,
		// Token: 0x04001F7D RID: 8061
		SFX_Ability_MarkedTarget_R3_cast,
		// Token: 0x04001F7E RID: 8062
		SFX_Ability_MarkedTarget_R3_Loop,
		// Token: 0x04001F7F RID: 8063
		SFX_Ability_MarkedTarget_R3_Travel,
		// Token: 0x04001F80 RID: 8064
		SFX_Ability_MarkedTarget_R3_Hit,
		// Token: 0x04001F81 RID: 8065
		SFX_Ability_MarkedTarget_R3_End,
		// Token: 0x04001F82 RID: 8066
		SFX_Ability_Reload_R3_cast,
		// Token: 0x04001F83 RID: 8067
		SFX_Ability_Reload_R3_Loop,
		// Token: 0x04001F84 RID: 8068
		SFX_Ability_Reload_R3_Travel,
		// Token: 0x04001F85 RID: 8069
		SFX_Ability_Reload_R3_Hit,
		// Token: 0x04001F86 RID: 8070
		SFX_Ability_SeekerDroidSwarm_R3_cast,
		// Token: 0x04001F87 RID: 8071
		SFX_Ability_SeekerDroidSwarm_R3_Loop,
		// Token: 0x04001F88 RID: 8072
		SFX_Ability_SeekerDroidSwarm_R3_Travel,
		// Token: 0x04001F89 RID: 8073
		SFX_Ability_SeekerDroidSwarm_R3_Hit,
		// Token: 0x04001F8A RID: 8074
		SFX_Ability_DualWield_R3_cast,
		// Token: 0x04001F8B RID: 8075
		SFX_Ability_DualWield_R3_Loop,
		// Token: 0x04001F8C RID: 8076
		SFX_Ability_DualWield_R3_Travel,
		// Token: 0x04001F8D RID: 8077
		SFX_Ability_DualWield_R3_Hit,
		// Token: 0x04001F8E RID: 8078
		SFX_Ability_BladeDash_R3_cast,
		// Token: 0x04001F8F RID: 8079
		SFX_Ability_BladeDash_R3_Loop,
		// Token: 0x04001F90 RID: 8080
		SFX_Ability_BladeDash_R3_Travel,
		// Token: 0x04001F91 RID: 8081
		SFX_Ability_BladeDash_R3_Hit,
		// Token: 0x04001F92 RID: 8082
		SFX_Ability_Riposte_R3_cast,
		// Token: 0x04001F93 RID: 8083
		SFX_Ability_Riposte_R3_Loop,
		// Token: 0x04001F94 RID: 8084
		SFX_Ability_Riposte_R3_Travel,
		// Token: 0x04001F95 RID: 8085
		SFX_Ability_Riposte_R3_Hit,
		// Token: 0x04001F96 RID: 8086
		SFX_Ability_DefenseBreak_R3_cast,
		// Token: 0x04001F97 RID: 8087
		SFX_Ability_DefenseBreak_R3_Loop,
		// Token: 0x04001F98 RID: 8088
		SFX_Ability_DefenseBreak_R3_Travel,
		// Token: 0x04001F99 RID: 8089
		SFX_Ability_DefenseBreak_R3_Hit,
		// Token: 0x04001F9A RID: 8090
		SFX_Ability_Durable_R3_cast,
		// Token: 0x04001F9B RID: 8091
		SFX_Ability_Durable_R3_Loop,
		// Token: 0x04001F9C RID: 8092
		SFX_Ability_Durable_R3_Travel,
		// Token: 0x04001F9D RID: 8093
		SFX_Ability_Durable_R3_Hit,
		// Token: 0x04001F9E RID: 8094
		SFX_Ability_CombatRoll_R3_cast,
		// Token: 0x04001F9F RID: 8095
		SFX_Ability_CombatRoll_R3_Loop,
		// Token: 0x04001FA0 RID: 8096
		SFX_Ability_CombatRoll_R3_Travel,
		// Token: 0x04001FA1 RID: 8097
		SFX_Ability_CombatRoll_R3_Hit,
		// Token: 0x04001FA2 RID: 8098
		SFX_Ability_FlechetteGun_R3_cast,
		// Token: 0x04001FA3 RID: 8099
		SFX_Ability_FlechetteGun_R3_Loop,
		// Token: 0x04001FA4 RID: 8100
		SFX_Ability_FlechetteGun_R3_Travel,
		// Token: 0x04001FA5 RID: 8101
		SFX_Ability_FlechetteGun_R3_Hit,
		// Token: 0x04001FA6 RID: 8102
		SFX_Ability_CleartheWay_R3_cast,
		// Token: 0x04001FA7 RID: 8103
		SFX_Ability_CleartheWay_R3_Loop,
		// Token: 0x04001FA8 RID: 8104
		SFX_Ability_CleartheWay_R3_Travel,
		// Token: 0x04001FA9 RID: 8105
		SFX_Ability_CleartheWay_R3_Hit,
		// Token: 0x04001FAA RID: 8106
		SFX_Ability_PowerKnuckles_R3_cast,
		// Token: 0x04001FAB RID: 8107
		SFX_Ability_PowerKnuckles_R3_Loop,
		// Token: 0x04001FAC RID: 8108
		SFX_Ability_PowerKnuckles_R3_Travel,
		// Token: 0x04001FAD RID: 8109
		SFX_Ability_PowerKnuckles_R3_Hit,
		// Token: 0x04001FAE RID: 8110
		SFX_Ability_Charge_R3_cast,
		// Token: 0x04001FAF RID: 8111
		SFX_Ability_Charge_R3_Loop,
		// Token: 0x04001FB0 RID: 8112
		SFX_Ability_Charge_R3_Travel,
		// Token: 0x04001FB1 RID: 8113
		SFX_Ability_Charge_R3_Hit,
		// Token: 0x04001FB2 RID: 8114
		SFX_Ability_WildSwing_R3_cast,
		// Token: 0x04001FB3 RID: 8115
		SFX_Ability_WildSwing_R3_Loop,
		// Token: 0x04001FB4 RID: 8116
		SFX_Ability_WildSwing_R3_Travel,
		// Token: 0x04001FB5 RID: 8117
		SFX_Ability_WildSwing_R3_Hit,
		// Token: 0x04001FB6 RID: 8118
		SFX_Ability_Frenzy_R3_cast,
		// Token: 0x04001FB7 RID: 8119
		SFX_Ability_Frenzy_R3_Loop,
		// Token: 0x04001FB8 RID: 8120
		SFX_Ability_Frenzy_R3_Travel,
		// Token: 0x04001FB9 RID: 8121
		SFX_Ability_Frenzy_R3_Hit,
		// Token: 0x04001FBA RID: 8122
		SFX_Ability_Bully_R3_cast,
		// Token: 0x04001FBB RID: 8123
		SFX_Ability_Bully_R3_Loop,
		// Token: 0x04001FBC RID: 8124
		SFX_Ability_Bully_R3_Travel,
		// Token: 0x04001FBD RID: 8125
		SFX_Ability_Bully_R3_Hit,
		// Token: 0x04001FBE RID: 8126
		SFX_Ability_Streetwise_R3_cast,
		// Token: 0x04001FBF RID: 8127
		SFX_Ability_Streetwise_R3_Loop,
		// Token: 0x04001FC0 RID: 8128
		SFX_Ability_Streetwise_R3_Travel,
		// Token: 0x04001FC1 RID: 8129
		SFX_Ability_Streetwise_R3_Hit,
		// Token: 0x04001FC2 RID: 8130
		SFX_Ability_RunandGun_R3_cast,
		// Token: 0x04001FC3 RID: 8131
		SFX_Ability_RunandGun_R3_Loop,
		// Token: 0x04001FC4 RID: 8132
		SFX_Ability_RunandGun_R3_Travel,
		// Token: 0x04001FC5 RID: 8133
		SFX_Ability_RunandGun_R3_Hit,
		// Token: 0x04001FC6 RID: 8134
		SFX_Ability_HoldoutBlasters_R3_cast,
		// Token: 0x04001FC7 RID: 8135
		SFX_Ability_HoldoutBlasters_R3_Loop,
		// Token: 0x04001FC8 RID: 8136
		SFX_Ability_HoldoutBlasters_R3_Travel,
		// Token: 0x04001FC9 RID: 8137
		SFX_Ability_HoldoutBlasters_R3_Hit,
		// Token: 0x04001FCA RID: 8138
		SFX_Ability_Suckerpunch_R3_cast,
		// Token: 0x04001FCB RID: 8139
		SFX_Ability_Suckerpunch_R3_Loop,
		// Token: 0x04001FCC RID: 8140
		SFX_Ability_Suckerpunch_R3_Travel,
		// Token: 0x04001FCD RID: 8141
		SFX_Ability_Suckerpunch_R3_Hit,
		// Token: 0x04001FCE RID: 8142
		SFX_Ability_Targeting_R3_cast,
		// Token: 0x04001FCF RID: 8143
		SFX_Ability_Targeting_R3_Loop,
		// Token: 0x04001FD0 RID: 8144
		SFX_Ability_Targeting_R3_Travel,
		// Token: 0x04001FD1 RID: 8145
		SFX_Ability_Targeting_R3_Hit,
		// Token: 0x04001FD2 RID: 8146
		SFX_Ability_ElectrostaticPulse_R3_cast,
		// Token: 0x04001FD3 RID: 8147
		SFX_Ability_ElectrostaticPulse_R3_Loop,
		// Token: 0x04001FD4 RID: 8148
		SFX_Ability_ElectrostaticPulse_R3_Travel,
		// Token: 0x04001FD5 RID: 8149
		SFX_Ability_ElectrostaticPulse_R3_Hit,
		// Token: 0x04001FD6 RID: 8150
		SFX_Ability_PositionalAdvantage_R3_cast,
		// Token: 0x04001FD7 RID: 8151
		SFX_Ability_PositionalAdvantage_R3_Loop,
		// Token: 0x04001FD8 RID: 8152
		SFX_Ability_PositionalAdvantage_R3_Travel,
		// Token: 0x04001FD9 RID: 8153
		SFX_Ability_PositionalAdvantage_R3_Hit,
		// Token: 0x04001FDA RID: 8154
		SFX_Ability_ConcussionLauncher_R3_cast,
		// Token: 0x04001FDB RID: 8155
		SFX_Ability_ConcussionLauncher_R3_Loop,
		// Token: 0x04001FDC RID: 8156
		SFX_Ability_ConcussionLauncher_R3_Travel,
		// Token: 0x04001FDD RID: 8157
		SFX_Ability_ConcussionLauncher_R3_Hit,
		// Token: 0x04001FDE RID: 8158
		SFX_Ability_ShieldsUp_R3_cast,
		// Token: 0x04001FDF RID: 8159
		SFX_Ability_ShieldsUp_R3_Loop,
		// Token: 0x04001FE0 RID: 8160
		SFX_Ability_ShieldsUp_R3_Travel,
		// Token: 0x04001FE1 RID: 8161
		SFX_Ability_ShieldsUp_R3_Hit,
		// Token: 0x04001FE2 RID: 8162
		SFX_Ability_BeskarPlating_R3_cast,
		// Token: 0x04001FE3 RID: 8163
		SFX_Ability_BeskarPlating_R3_Loop,
		// Token: 0x04001FE4 RID: 8164
		SFX_Ability_BeskarPlating_R3_Travel,
		// Token: 0x04001FE5 RID: 8165
		SFX_Ability_BeskarPlating_R3_Hit,
		// Token: 0x04001FE6 RID: 8166
		SFX_Ability_Jetpack_R3_cast,
		// Token: 0x04001FE7 RID: 8167
		SFX_Ability_Jetpack_R3_Loop,
		// Token: 0x04001FE8 RID: 8168
		SFX_Ability_Jetpack_R3_Travel,
		// Token: 0x04001FE9 RID: 8169
		SFX_Ability_Jetpack_R3_Hit,
		// Token: 0x04001FEA RID: 8170
		SFX_Ability_GrappleCable_R3_cast,
		// Token: 0x04001FEB RID: 8171
		SFX_Ability_GrappleCable_R3_Loop,
		// Token: 0x04001FEC RID: 8172
		SFX_Ability_GrappleCable_R3_Travel,
		// Token: 0x04001FED RID: 8173
		SFX_Ability_GrappleCable_R3_Hit,
		// Token: 0x04001FEE RID: 8174
		SFX_Ability_DisciplinedAttacks_R3_cast,
		// Token: 0x04001FEF RID: 8175
		SFX_Ability_DisciplinedAttacks_R3_Loop,
		// Token: 0x04001FF0 RID: 8176
		SFX_Ability_DisciplinedAttacks_R3_Travel,
		// Token: 0x04001FF1 RID: 8177
		SFX_Ability_DisciplinedAttacks_R3_Hit,
		// Token: 0x04001FF2 RID: 8178
		SFX_Ability_BolaLauncher_R3_cast,
		// Token: 0x04001FF3 RID: 8179
		SFX_Ability_BolaLauncher_R3_Loop,
		// Token: 0x04001FF4 RID: 8180
		SFX_Ability_BolaLauncher_R3_Travel,
		// Token: 0x04001FF5 RID: 8181
		SFX_Ability_BolaLauncher_R3_Hit,
		// Token: 0x04001FF6 RID: 8182
		SFX_Ability_ScatterGun_R3_cast,
		// Token: 0x04001FF7 RID: 8183
		SFX_Ability_ScatterGun_R3_Loop,
		// Token: 0x04001FF8 RID: 8184
		SFX_Ability_ScatterGun_R3_Travel,
		// Token: 0x04001FF9 RID: 8185
		SFX_Ability_ScatterGun_R3_Hit,
		// Token: 0x04001FFA RID: 8186
		SFX_Ability_GravitonBlast_R3_cast,
		// Token: 0x04001FFB RID: 8187
		SFX_Ability_GravitonBlast_R3_Loop,
		// Token: 0x04001FFC RID: 8188
		SFX_Ability_GravitonBlast_R3_Travel,
		// Token: 0x04001FFD RID: 8189
		SFX_Ability_GravitonBlast_R3_Hit,
		// Token: 0x04001FFE RID: 8190
		SFX_Ability_Resolve_R3_cast,
		// Token: 0x04001FFF RID: 8191
		SFX_Ability_Resolve_R3_Loop,
		// Token: 0x04002000 RID: 8192
		SFX_Ability_Resolve_R3_Travel,
		// Token: 0x04002001 RID: 8193
		SFX_Ability_Resolve_R3_Hit,
		// Token: 0x04002002 RID: 8194
		SFX_Ability_CrowdControl_R3_cast,
		// Token: 0x04002003 RID: 8195
		SFX_Ability_CrowdControl_R3_Loop,
		// Token: 0x04002004 RID: 8196
		SFX_Ability_CrowdControl_R3_Travel,
		// Token: 0x04002005 RID: 8197
		SFX_Ability_CrowdControl_R3_Hit,
		// Token: 0x04002006 RID: 8198
		SFX_Ability_Cleave_R3_cast,
		// Token: 0x04002007 RID: 8199
		SFX_Ability_Cleave_R3_Loop,
		// Token: 0x04002008 RID: 8200
		SFX_Ability_Cleave_R3_Travel,
		// Token: 0x04002009 RID: 8201
		SFX_Ability_Cleave_R3_Hit,
		// Token: 0x0400200A RID: 8202
		SFX_Ability_Berserk_R3_cast,
		// Token: 0x0400200B RID: 8203
		SFX_Ability_Berserk_R3_Loop,
		// Token: 0x0400200C RID: 8204
		SFX_Ability_Berserk_R3_Travel,
		// Token: 0x0400200D RID: 8205
		SFX_Ability_Berserk_R3_Hit,
		// Token: 0x0400200E RID: 8206
		SFX_Ability_CoverSmoke_R3_cast,
		// Token: 0x0400200F RID: 8207
		SFX_Ability_CoverSmoke_R3_Loop,
		// Token: 0x04002010 RID: 8208
		SFX_Ability_CoverSmoke_R3_Travel,
		// Token: 0x04002011 RID: 8209
		SFX_Ability_CoverSmoke_R3_Hit,
		// Token: 0x04002012 RID: 8210
		SFX_Ability_SnareTrap_R3_cast,
		// Token: 0x04002013 RID: 8211
		SFX_Ability_SnareTrap_R3_Loop,
		// Token: 0x04002014 RID: 8212
		SFX_Ability_SnareTrap_R3_Travel,
		// Token: 0x04002015 RID: 8213
		SFX_Ability_SnareTrap_R3_Hit,
		// Token: 0x04002016 RID: 8214
		SFX_Ability_CryoGrenade_R3_cast,
		// Token: 0x04002017 RID: 8215
		SFX_Ability_CryoGrenade_R3_Loop,
		// Token: 0x04002018 RID: 8216
		SFX_Ability_CryoGrenade_R3_Travel,
		// Token: 0x04002019 RID: 8217
		SFX_Ability_CryoGrenade_R3_Hit,
		// Token: 0x0400201A RID: 8218
		SFX_Ability_StickyBomb_R3_cast,
		// Token: 0x0400201B RID: 8219
		SFX_Ability_StickyBomb_R3_Loop,
		// Token: 0x0400201C RID: 8220
		SFX_Ability_StickyBomb_R3_Travel,
		// Token: 0x0400201D RID: 8221
		SFX_Ability_StickyBomb_R3_Hit,
		// Token: 0x0400201E RID: 8222
		SFX_Ability_StasisField_R3_cast,
		// Token: 0x0400201F RID: 8223
		SFX_Ability_StasisField_R3_Loop,
		// Token: 0x04002020 RID: 8224
		SFX_Ability_StasisField_R3_Travel,
		// Token: 0x04002021 RID: 8225
		SFX_Ability_StasisField_R3_Hit,
		// Token: 0x04002022 RID: 8226
		SFX_Ability_DefenseScreen_R3_cast,
		// Token: 0x04002023 RID: 8227
		SFX_Ability_DefenseScreen_R3_Loop,
		// Token: 0x04002024 RID: 8228
		SFX_Ability_DefenseScreen_R3_End,
		// Token: 0x04002025 RID: 8229
		SFX_Ability_DefenseScreen_R3_Hit,
		// Token: 0x04002026 RID: 8230
		SFX_Ability_Taunt_R3_cast,
		// Token: 0x04002027 RID: 8231
		SFX_Ability_Taunt_R3_Loop,
		// Token: 0x04002028 RID: 8232
		SFX_Ability_Taunt_R3_Travel,
		// Token: 0x04002029 RID: 8233
		SFX_Ability_Taunt_R3_Hit,
		// Token: 0x0400202A RID: 8234
		SFX_Ability_ShockStrikes_R3_cast,
		// Token: 0x0400202B RID: 8235
		SFX_Ability_ShockStrikes_R3_Loop,
		// Token: 0x0400202C RID: 8236
		SFX_Ability_ShockStrikes_R3_Travel,
		// Token: 0x0400202D RID: 8237
		SFX_Ability_ShockStrikes_R3_Hit,
		// Token: 0x0400202E RID: 8238
		SFX_Ability_ThinkFastKid_R3_cast,
		// Token: 0x0400202F RID: 8239
		SFX_Ability_ThinkFastKid_R3_Loop,
		// Token: 0x04002030 RID: 8240
		SFX_Ability_ThinkFastKid_R3_Travel,
		// Token: 0x04002031 RID: 8241
		SFX_Ability_ThinkFastKid_R3_Hit,
		// Token: 0x04002032 RID: 8242
		SFX_Ability_ThinkFastKid_R3_End,
		// Token: 0x04002033 RID: 8243
		SFX_Ability_MineField_R3_cast,
		// Token: 0x04002034 RID: 8244
		SFX_Ability_MineField_R3_Loop,
		// Token: 0x04002035 RID: 8245
		SFX_Ability_MineField_R3_Travel,
		// Token: 0x04002036 RID: 8246
		SFX_Ability_MineField_R3_Hit,
		// Token: 0x04002037 RID: 8247
		SFX_Ability_MineField_R3_LoopEnd,
		// Token: 0x04002038 RID: 8248
		SFX_Ability_FanTheTrigger_R3_cast,
		// Token: 0x04002039 RID: 8249
		SFX_Ability_FanTheTrigger_R3_Travel,
		// Token: 0x0400203A RID: 8250
		SFX_Ability_FanTheTrigger_R3_Hit,
		// Token: 0x0400203B RID: 8251
		SFX_Ability_PersonalShield_R3_cast,
		// Token: 0x0400203C RID: 8252
		SFX_Ability_PersonalShield_R3_Loop,
		// Token: 0x0400203D RID: 8253
		SFX_Ability_PersonalShield_R3_End,
		// Token: 0x0400203E RID: 8254
		SFX_Ability_PersonalShield_R3_Hit,
		// Token: 0x0400203F RID: 8255
		SFX_Ability_Powercell_R3_cast,
		// Token: 0x04002040 RID: 8256
		SFX_Ability_Powercell_R3_Loop,
		// Token: 0x04002041 RID: 8257
		SFX_Ability_Powercell_R3_End,
		// Token: 0x04002042 RID: 8258
		SFX_Ability_Powercell_R3_Hit,
		// Token: 0x04002043 RID: 8259
		SFX_Ability_StickyBomb_R3_LoopEffected,
		// Token: 0x04002044 RID: 8260
		SFX_Ability_Biogrenade_R3_cast,
		// Token: 0x04002045 RID: 8261
		SFX_Ability_Biogrenade_R3_Travel,
		// Token: 0x04002046 RID: 8262
		SFX_Ability_Biogrenade_R3_Hit,
		// Token: 0x04002047 RID: 8263
		SFX_Ability_ShieldSlam_R3_cast,
		// Token: 0x04002048 RID: 8264
		SFX_Ability_ShieldSlam_R3_Travel,
		// Token: 0x04002049 RID: 8265
		SFX_Ability_ShieldSlam_R3_Hit,
		// Token: 0x0400204A RID: 8266
		SFX_Ability_ShieldCharge_R3_cast,
		// Token: 0x0400204B RID: 8267
		SFX_Ability_ShieldCharge_R3_Travel,
		// Token: 0x0400204C RID: 8268
		SFX_Ability_ShieldCharge_R3_Hit,
		// Token: 0x0400204D RID: 8269
		SFX_Ability_3SnareGrenade_R3_cast,
		// Token: 0x0400204E RID: 8270
		SFX_Ability_3SnareGrenade_R3_Travel,
		// Token: 0x0400204F RID: 8271
		SFX_Ability_3SnareGrenade_R3_Hit,
		// Token: 0x04002050 RID: 8272
		SFX_Ability_SupplyCache_R3_cast,
		// Token: 0x04002051 RID: 8273
		SFX_Ability_SupplyCache_R3_Hit,
		// Token: 0x04002052 RID: 8274
		SFX_Ability_SupplyCache_R3_End,
		// Token: 0x04002053 RID: 8275
		SFX_Ability_SupplyCache_R3_Loop,
		// Token: 0x04002054 RID: 8276
		SFX_Ability_BurningGround_R3_cast,
		// Token: 0x04002055 RID: 8277
		SFX_Ability_BurningGround_R3_Loop,
		// Token: 0x04002056 RID: 8278
		SFX_Ability_BurningGround_R3_Travel,
		// Token: 0x04002057 RID: 8279
		SFX_Ability_BurningGround_R3_Hit,
		// Token: 0x04002058 RID: 8280
		SFX_Ability_XGrenadeFire_R3_cast,
		// Token: 0x04002059 RID: 8281
		SFX_Ability_XGrenadeFire_R3_Loop,
		// Token: 0x0400205A RID: 8282
		SFX_Ability_XGrenadeFire_R3_Travel,
		// Token: 0x0400205B RID: 8283
		SFX_Ability_XGrenadeFire_R3_Hit,
		// Token: 0x0400205C RID: 8284
		SFX_Ability_LaserFlurry_R3_cast,
		// Token: 0x0400205D RID: 8285
		SFX_Ability_LaserFlurry_R3_Travel,
		// Token: 0x0400205E RID: 8286
		SFX_Ability_LaserFlurry_R3_Hit,
		// Token: 0x0400205F RID: 8287
		SFX_Ability_BoulderThrow_R3_cast,
		// Token: 0x04002060 RID: 8288
		SFX_Ability_BoulderThrow_R3_Travel,
		// Token: 0x04002061 RID: 8289
		SFX_Ability_BoulderThrow_R3_Hit,
		// Token: 0x04002062 RID: 8290
		SFX_Ability_WampaCharge_R3_cast,
		// Token: 0x04002063 RID: 8291
		SFX_Ability_WampaCharge_R3_Travel,
		// Token: 0x04002064 RID: 8292
		SFX_Ability_WampaCharge_R3_Hit,
		// Token: 0x04002065 RID: 8293
		SFX_Ability_SnareTrap_R3_HitEnemy,
		// Token: 0x04002066 RID: 8294
		SFX_Ability_R3_Blaster_Heavy_R3_cast,
		// Token: 0x04002067 RID: 8295
		SFX_Ability_FullAuto_1_Cast,
		// Token: 0x04002068 RID: 8296
		SFX_Ability_FullAuto_1_Travel,
		// Token: 0x04002069 RID: 8297
		SFX_Ability_FullAuto_1_Hit,
		// Token: 0x0400206A RID: 8298
		SFX_Ability_FullAuto_2_Cast,
		// Token: 0x0400206B RID: 8299
		SFX_Ability_FullAuto_2_Travel,
		// Token: 0x0400206C RID: 8300
		SFX_Ability_FullAuto_2_Hit,
		// Token: 0x0400206D RID: 8301
		SFX_Ability_FullAuto_3_Cast,
		// Token: 0x0400206E RID: 8302
		SFX_Ability_FullAuto_3_Travel,
		// Token: 0x0400206F RID: 8303
		SFX_Ability_FullAuto_3_Hit,
		// Token: 0x04002070 RID: 8304
		SFX_Ability_FullAuto_4_Cast,
		// Token: 0x04002071 RID: 8305
		SFX_Ability_FullAuto_4_Travel,
		// Token: 0x04002072 RID: 8306
		SFX_Ability_FullAuto_4_Hit,
		// Token: 0x04002073 RID: 8307
		SFX_Ability_Roll_FTE2,
		// Token: 0x04002074 RID: 8308
		SFX_Ability_ShockStrikes_Channel,
		// Token: 0x04002075 RID: 8309
		SFX_Ability_Taser_Loop,
		// Token: 0x04002076 RID: 8310
		SFX_Ability_Taser_Hit,
		// Token: 0x04002077 RID: 8311
		SFX_Ability_Taser_End,
		// Token: 0x04002078 RID: 8312
		SFX_Ability_Taser_Cast,
		// Token: 0x04002079 RID: 8313
		SFX_Ability_Biogrenade_Loop,
		// Token: 0x0400207A RID: 8314
		SFX_Ability_Lightning_Large_Hit,
		// Token: 0x0400207B RID: 8315
		SFX_Ability_Lightning_Small_Hit,
		// Token: 0x0400207C RID: 8316
		SFX_Ability_Snipe_Cast,
		// Token: 0x0400207D RID: 8317
		SFX_Ability_Snipe_Travel,
		// Token: 0x0400207E RID: 8318
		SFX_Ability_Snipe_Hit,
		// Token: 0x0400207F RID: 8319
		SFX_Ability_SniperShot_Mana_Loop,
		// Token: 0x04002080 RID: 8320
		SFX_Ability_IonWave_Cast,
		// Token: 0x04002081 RID: 8321
		SFX_Ability_IonWave_Loop,
		// Token: 0x04002082 RID: 8322
		SFX_Ability_IonWave_Hit,
		// Token: 0x04002083 RID: 8323
		SFX_Ability_IonWave_End,
		// Token: 0x04002084 RID: 8324
		SFX_Ability_DuraSteele_Cast,
		// Token: 0x04002085 RID: 8325
		SFX_Ability_DuraSteele_Loop,
		// Token: 0x04002086 RID: 8326
		SFX_Ability_DuraSteele_Hit,
		// Token: 0x04002087 RID: 8327
		SFX_Ability_DuraSteele_End,
		// Token: 0x04002088 RID: 8328
		SFX_Ability_ExploitWeakness_Cast,
		// Token: 0x04002089 RID: 8329
		SFX_Ability_ExploitWeakness_Loop,
		// Token: 0x0400208A RID: 8330
		SFX_Ability_ExploitWeakness_Hit,
		// Token: 0x0400208B RID: 8331
		SFX_Ability_ExploitWeakness_End,
		// Token: 0x0400208C RID: 8332
		SFX_Ability_IonWave_R2_Cast,
		// Token: 0x0400208D RID: 8333
		SFX_Ability_IonWave_R2_Loop,
		// Token: 0x0400208E RID: 8334
		SFX_Ability_IonWave_R2_Hit,
		// Token: 0x0400208F RID: 8335
		SFX_Ability_IonWave_R2_End,
		// Token: 0x04002090 RID: 8336
		SFX_Ability_DuraSteele_R2_Cast,
		// Token: 0x04002091 RID: 8337
		SFX_Ability_DuraSteele_R2_Loop,
		// Token: 0x04002092 RID: 8338
		SFX_Ability_DuraSteele_R2_Hit,
		// Token: 0x04002093 RID: 8339
		SFX_Ability_DuraSteele_R2_End,
		// Token: 0x04002094 RID: 8340
		SFX_Ability_ExploitWeakness_R2_Cast,
		// Token: 0x04002095 RID: 8341
		SFX_Ability_ExploitWeakness_R2_Loop,
		// Token: 0x04002096 RID: 8342
		SFX_Ability_ExploitWeakness_R2_Hit,
		// Token: 0x04002097 RID: 8343
		SFX_Ability_ExploitWeakness_R2_End,
		// Token: 0x04002098 RID: 8344
		SFX_Ability_IonWave_R3_Cast,
		// Token: 0x04002099 RID: 8345
		SFX_Ability_IonWave_R3_Loop,
		// Token: 0x0400209A RID: 8346
		SFX_Ability_IonWave_R3_Hit,
		// Token: 0x0400209B RID: 8347
		SFX_Ability_IonWave_R3_End,
		// Token: 0x0400209C RID: 8348
		SFX_Ability_DuraSteele_R3_Cast,
		// Token: 0x0400209D RID: 8349
		SFX_Ability_DuraSteele_R3_Loop,
		// Token: 0x0400209E RID: 8350
		SFX_Ability_DuraSteele_R3_Hit,
		// Token: 0x0400209F RID: 8351
		SFX_Ability_DuraSteele_R3_End,
		// Token: 0x040020A0 RID: 8352
		SFX_Ability_ExploitWeakness_R3_Cast,
		// Token: 0x040020A1 RID: 8353
		SFX_Ability_ExploitWeakness_R3_Loop,
		// Token: 0x040020A2 RID: 8354
		SFX_Ability_ExploitWeakness_R3_Hit,
		// Token: 0x040020A3 RID: 8355
		SFX_Ability_ExploitWeakness_R3_End,
		// Token: 0x040020A4 RID: 8356
		SFX_Ability_AOE_Start,
		// Token: 0x040020A5 RID: 8357
		SFX_Ability_AOE_Loop,
		// Token: 0x040020A6 RID: 8358
		SFX_Barbarian_Female_Inventory_Helmet = 5000,
		// Token: 0x040020A7 RID: 8359
		SFX_Barbarian_Female_Inventory_Hands,
		// Token: 0x040020A8 RID: 8360
		SFX_Barbarian_Female_Inventory_Torso,
		// Token: 0x040020A9 RID: 8361
		SFX_Barbarian_Female_Inventory_LowerBody,
		// Token: 0x040020AA RID: 8362
		SFX_Barbarian_Female_Inventory_Weapon,
		// Token: 0x040020AB RID: 8363
		Unused_0050,
		// Token: 0x040020AC RID: 8364
		Unused_0051,
		// Token: 0x040020AD RID: 8365
		Unused_0052,
		// Token: 0x040020AE RID: 8366
		Unused_0053,
		// Token: 0x040020AF RID: 8367
		SFX_Barbarian_Female_Interact_LeverFloorPull,
		// Token: 0x040020B0 RID: 8368
		SFX_Barbarian_Female_Interact_LeverFloorPush,
		// Token: 0x040020B1 RID: 8369
		SFX_Barbarian_Female_Interact_LeverWallPull,
		// Token: 0x040020B2 RID: 8370
		SFX_Barbarian_Female_Interact_LeverWallPush,
		// Token: 0x040020B3 RID: 8371
		SFX_Barbarian_Female_Interact_ChestOpen,
		// Token: 0x040020B4 RID: 8372
		SFX_Barbarian_Female_Death,
		// Token: 0x040020B5 RID: 8373
		SFX_Barbarian_Female_Revive,
		// Token: 0x040020B6 RID: 8374
		SFX_Barbarian_Female_Dungeon_Start,
		// Token: 0x040020B7 RID: 8375
		SFX_Barbarian_Female_Dungeon_End,
		// Token: 0x040020B8 RID: 8376
		SFX_Barbarian_Female_Idle_Flourish01,
		// Token: 0x040020B9 RID: 8377
		SFX_Barbarian_Female_Interact_Dig,
		// Token: 0x040020BA RID: 8378
		SFX_Inventory_Helmet = 5500,
		// Token: 0x040020BB RID: 8379
		SFX_Inventory_Hands,
		// Token: 0x040020BC RID: 8380
		SFX_Inventory_Torso,
		// Token: 0x040020BD RID: 8381
		SFX_Inventory_LowerBody,
		// Token: 0x040020BE RID: 8382
		NOTE,
		// Token: 0x040020BF RID: 8383
		SFX_Inventory_Weapon,
		// Token: 0x040020C0 RID: 8384
		Unused_0054,
		// Token: 0x040020C1 RID: 8385
		Unused_0055,
		// Token: 0x040020C2 RID: 8386
		Unused_0056,
		// Token: 0x040020C3 RID: 8387
		Unused_0057,
		// Token: 0x040020C4 RID: 8388
		SFX_Barbarian_Male_Interact_LeverFloorPull = 5513,
		// Token: 0x040020C5 RID: 8389
		SFX_Barbarian_Male_Interact_LeverFloorPush,
		// Token: 0x040020C6 RID: 8390
		SFX_Barbarian_Male_Interact_LeverWallPull,
		// Token: 0x040020C7 RID: 8391
		SFX_Barbarian_Male_Interact_LeverWallPush,
		// Token: 0x040020C8 RID: 8392
		SFX_Barbarian_Male_Interact_ChestOpen,
		// Token: 0x040020C9 RID: 8393
		SFX_Barbarian_Male_Death,
		// Token: 0x040020CA RID: 8394
		SFX_Revive,
		// Token: 0x040020CB RID: 8395
		SFX_Dungeon_Start,
		// Token: 0x040020CC RID: 8396
		SFX_Dungeon_End,
		// Token: 0x040020CD RID: 8397
		SFX_Barbarian_Male_Idle_Flourish01,
		// Token: 0x040020CE RID: 8398
		SFX_Barbarian_Male_Interact_Dig,
		// Token: 0x040020CF RID: 8399
		SFX_Inventory_Utility,
		// Token: 0x040020D0 RID: 8400
		SFX_Inventory_Lightsaber,
		// Token: 0x040020D1 RID: 8401
		SFX_Inventory_Lightsaber_Activate,
		// Token: 0x040020D2 RID: 8402
		SFX_Inventory_Lightsaber_Deactivate,
		// Token: 0x040020D3 RID: 8403
		SFX_Inventory_Lightsaber_Idle,
		// Token: 0x040020D4 RID: 8404
		SFX_Sorcerer_Female_Inventory_Helmet = 6000,
		// Token: 0x040020D5 RID: 8405
		SFX_Sorcerer_Female_Inventory_Hands,
		// Token: 0x040020D6 RID: 8406
		SFX_Sorcerer_Female_Inventory_Torso,
		// Token: 0x040020D7 RID: 8407
		SFX_Sorcerer_Female_Inventory_LowerBody,
		// Token: 0x040020D8 RID: 8408
		SFX_Sorcerer_Female_Inventory_Weapon,
		// Token: 0x040020D9 RID: 8409
		SFX_Sorcerer_Female_Interact_LeverFloorPull,
		// Token: 0x040020DA RID: 8410
		SFX_Sorcerer_Female_Interact_LeverFloorPush,
		// Token: 0x040020DB RID: 8411
		SFX_Sorcerer_Female_Interact_LeverWallPull,
		// Token: 0x040020DC RID: 8412
		SFX_Sorcerer_Female_Interact_LeverWallPush,
		// Token: 0x040020DD RID: 8413
		SFX_Sorcerer_Female_Interact_ChestOpen,
		// Token: 0x040020DE RID: 8414
		SFX_Sorcerer_Female_Death,
		// Token: 0x040020DF RID: 8415
		SFX_Sorcerer_Female_Revive,
		// Token: 0x040020E0 RID: 8416
		SFX_Sorcerer_Misc_Female_Inventory_Flourish1,
		// Token: 0x040020E1 RID: 8417
		SFX_Sorcerer_Misc_Female_Inventory_Idle1,
		// Token: 0x040020E2 RID: 8418
		SFX_Sorcerer_Misc_Female_Inventory_Idle2,
		// Token: 0x040020E3 RID: 8419
		SFX_Sorcerer_Misc_Female_Inventory_Idle3,
		// Token: 0x040020E4 RID: 8420
		SFX_Sorcerer_Female_Dungeon_Start,
		// Token: 0x040020E5 RID: 8421
		SFX_Sorcerer_Female_Dungeon_End,
		// Token: 0x040020E6 RID: 8422
		SFX_Sorcerer_Female_Idle_Flourish01,
		// Token: 0x040020E7 RID: 8423
		SFX_Sorcerer_Female_Idle_Flourish02,
		// Token: 0x040020E8 RID: 8424
		SFX_Sorcerer_Female_Idle_Flourish03,
		// Token: 0x040020E9 RID: 8425
		SFX_Sorcerer_Female_Interact_Dig,
		// Token: 0x040020EA RID: 8426
		SFX_Sorcerer_Male_Inventory_Helmet = 6500,
		// Token: 0x040020EB RID: 8427
		SFX_Sorcerer_Male_Inventory_Hands,
		// Token: 0x040020EC RID: 8428
		SFX_Sorcerer_Male_Inventory_Torso,
		// Token: 0x040020ED RID: 8429
		SFX_Sorcerer_Male_Inventory_LowerBody,
		// Token: 0x040020EE RID: 8430
		SFX_Sorcerer_Male_Inventory_Weapon,
		// Token: 0x040020EF RID: 8431
		SFX_Sorcerer_Male_Interact_LeverFloorPull,
		// Token: 0x040020F0 RID: 8432
		SFX_Sorcerer_Male_Interact_LeverFloorPush,
		// Token: 0x040020F1 RID: 8433
		SFX_Sorcerer_Male_Interact_LeverWallPull,
		// Token: 0x040020F2 RID: 8434
		SFX_Sorcerer_Male_Interact_LeverWallPush,
		// Token: 0x040020F3 RID: 8435
		SFX_Sorcerer_Male_Interact_ChestOpen,
		// Token: 0x040020F4 RID: 8436
		SFX_Sorcerer_Male_Death,
		// Token: 0x040020F5 RID: 8437
		SFX_Sorcerer_Male_Revive,
		// Token: 0x040020F6 RID: 8438
		SFX_Sorcerer_Misc_Male_Inventory_Flourish1,
		// Token: 0x040020F7 RID: 8439
		SFX_Sorcerer_Misc_Male_Inventory_Idle1,
		// Token: 0x040020F8 RID: 8440
		SFX_Sorcerer_Misc_Male_Inventory_Idle2,
		// Token: 0x040020F9 RID: 8441
		SFX_Sorcerer_Misc_Male_Inventory_Idle3,
		// Token: 0x040020FA RID: 8442
		SFX_Sorcerer_Male_Dungeon_Start,
		// Token: 0x040020FB RID: 8443
		SFX_Sorcerer_Male_Dungeon_End,
		// Token: 0x040020FC RID: 8444
		SFX_Sorcerer_Male_Idle_Flourish01,
		// Token: 0x040020FD RID: 8445
		SFX_Sorcerer_Male_Idle_Flourish02,
		// Token: 0x040020FE RID: 8446
		SFX_Sorcerer_Male_Idle_Flourish03,
		// Token: 0x040020FF RID: 8447
		SFX_Sorcerer_Male_Interact_Dig,
		// Token: 0x04002100 RID: 8448
		SFX_GlobalBuff_Fire,
		// Token: 0x04002101 RID: 8449
		SFX_GlobalBuff_Ice,
		// Token: 0x04002102 RID: 8450
		SFX_GlobalBuff_Root,
		// Token: 0x04002103 RID: 8451
		SFX_GlobalBuff_Bleed,
		// Token: 0x04002104 RID: 8452
		SFX_GlobalBuff_Poison,
		// Token: 0x04002105 RID: 8453
		SFX_GlobalBuff_Slow,
		// Token: 0x04002106 RID: 8454
		SFX_Monster_GuardDroid_Melee_AA1_Cast = 8000,
		// Token: 0x04002107 RID: 8455
		SFX_Monster_GuardDroid_Melee_AA1_Travel,
		// Token: 0x04002108 RID: 8456
		SFX_Monster_GuardDroid_Melee_AA1_Hit,
		// Token: 0x04002109 RID: 8457
		SFX_Monster_GuardDroid_Melee_AA1_Loop,
		// Token: 0x0400210A RID: 8458
		SFX_Monster_GuardDroid_Melee_AA2_Cast,
		// Token: 0x0400210B RID: 8459
		SFX_Monster_GuardDroid_Melee_AA2_Travel,
		// Token: 0x0400210C RID: 8460
		SFX_Monster_GuardDroid_Melee_AA2_Hit,
		// Token: 0x0400210D RID: 8461
		SFX_Monster_GuardDroid_Melee_AA2_Loop,
		// Token: 0x0400210E RID: 8462
		SFX_Monster_GuardDroid_Melee_AA3_Cast,
		// Token: 0x0400210F RID: 8463
		SFX_Monster_GuardDroid_Melee_AA3_Travel,
		// Token: 0x04002110 RID: 8464
		SFX_Monster_GuardDroid_Melee_AA3_Hit,
		// Token: 0x04002111 RID: 8465
		SFX_Monster_GuardDroid_Melee_AA3_Loop,
		// Token: 0x04002112 RID: 8466
		SFX_Monster_GuardDroid_Ranged_AA1_Cast,
		// Token: 0x04002113 RID: 8467
		SFX_Monster_GuardDroid_Ranged_AA1_Travel,
		// Token: 0x04002114 RID: 8468
		SFX_Monster_GuardDroid_Ranged_AA1_Hit,
		// Token: 0x04002115 RID: 8469
		SFX_Monster_GuardDroid_Ranged_AA1_Loop,
		// Token: 0x04002116 RID: 8470
		SFX_Monster_GuardDroid_Ability_ChannelBeam_Cast,
		// Token: 0x04002117 RID: 8471
		SFX_Monster_GuardDroid_Ability_ChannelBeam_Travel,
		// Token: 0x04002118 RID: 8472
		SFX_Monster_GuardDroid_Ability_ChannelBeam_Hit,
		// Token: 0x04002119 RID: 8473
		SFX_Monster_GuardDroid_Ability_ChannelBeam_Loop,
		// Token: 0x0400211A RID: 8474
		SFX_Monster_GuardDroid_Blastbot_Ability_Chargeup_Cast,
		// Token: 0x0400211B RID: 8475
		SFX_Monster_GuardDroid_Blastbot_Ability_Chargeup_Hit,
		// Token: 0x0400211C RID: 8476
		SFX_Monster_GuardDroid_Blastbot_Ability_Chargeup_Travel,
		// Token: 0x0400211D RID: 8477
		SFX_Monster_GuardDroid_Blastbot_Ability_SelfCast_Cast,
		// Token: 0x0400211E RID: 8478
		SFX_Monster_GuardDroid_Blastbot_Ability_SelfCast_Hit,
		// Token: 0x0400211F RID: 8479
		SFX_Monster_GuardDroid_Blastbot_Melee_AA1_Cast,
		// Token: 0x04002120 RID: 8480
		SFX_Monster_GuardDroid_Blastbot_Melee_AA1_Hit,
		// Token: 0x04002121 RID: 8481
		SFX_Monster_GuardDroid_Blastbot_Melee_AA2_Cast,
		// Token: 0x04002122 RID: 8482
		SFX_Monster_GuardDroid_Blastbot_Melee_AA2_Hit,
		// Token: 0x04002123 RID: 8483
		SFX_Monster_SecurityDroid_Melee_AA1_Cast,
		// Token: 0x04002124 RID: 8484
		SFX_Monster_SecurityDroid_Melee_AA1_Hit,
		// Token: 0x04002125 RID: 8485
		SFX_Monster_SecurityDroid_Melee_AA1_Travel,
		// Token: 0x04002126 RID: 8486
		SFX_Monster_SecurityDroid_Melee_AA2_Cast,
		// Token: 0x04002127 RID: 8487
		SFX_Monster_SecurityDroid_Melee_AA2_Hit,
		// Token: 0x04002128 RID: 8488
		SFX_Monster_SecurityDroid_Melee_AA2_Travel,
		// Token: 0x04002129 RID: 8489
		SFX_Monster_SecurityDroid_Ranged_Cast,
		// Token: 0x0400212A RID: 8490
		SFX_Monster_SecurityDroid_Ranged_Hit,
		// Token: 0x0400212B RID: 8491
		SFX_Monster_SecurityDroid_Ranged_Travel,
		// Token: 0x0400212C RID: 8492
		SFX_Monster_SecurityDroid_Ranged_End,
		// Token: 0x0400212D RID: 8493
		SFX_Monster_SecurityDroid_ChannelBeam_Cast,
		// Token: 0x0400212E RID: 8494
		SFX_Monster_SecurityDroid_ChannelBeam_Hit,
		// Token: 0x0400212F RID: 8495
		SFX_Monster_SecurityDroid_ChannelBeam_Travel,
		// Token: 0x04002130 RID: 8496
		SFX_Monster_SecurityDroid_ChannelBeam_End,
		// Token: 0x04002131 RID: 8497
		SFX_Monster_Scavenger_Melee_AA1_Cast,
		// Token: 0x04002132 RID: 8498
		SFX_Monster_Scavenger_Melee_AA1_Hit,
		// Token: 0x04002133 RID: 8499
		SFX_Monster_Scavenger_Melee_AA1_Travel,
		// Token: 0x04002134 RID: 8500
		SFX_Monster_Scavenger_Melee_AA2_Cast,
		// Token: 0x04002135 RID: 8501
		SFX_Monster_Scavenger_Melee_AA2_Hit,
		// Token: 0x04002136 RID: 8502
		SFX_Monster_Scavenger_Melee_AA2_Travel,
		// Token: 0x04002137 RID: 8503
		SFX_Monster_Scavenger_Melee_AA4_Cast,
		// Token: 0x04002138 RID: 8504
		SFX_Monster_Scavenger_Melee_AA4_Hit,
		// Token: 0x04002139 RID: 8505
		SFX_Monster_Scavenger_Melee_AA4_Travel,
		// Token: 0x0400213A RID: 8506
		SFX_Monster_Scavenger_Ranged_BlockToss_Cast,
		// Token: 0x0400213B RID: 8507
		SFX_Monster_Scavenger_Ranged_BlockToss_Hit,
		// Token: 0x0400213C RID: 8508
		SFX_Monster_Scavenger_Ranged_BlockToss_Travel,
		// Token: 0x0400213D RID: 8509
		SFX_Monster_GuardDroid_Blastbot_Melee_Death,
		// Token: 0x0400213E RID: 8510
		SFX_Monster_ImperialDroid_Death,
		// Token: 0x0400213F RID: 8511
		SFX_Monster_RoHypaSnake_SpitVolley_Cast,
		// Token: 0x04002140 RID: 8512
		SFX_Monster_RoHypaSnake_SpitVolley_Travel,
		// Token: 0x04002141 RID: 8513
		SFX_Monster_RoHypaSnake_SpitVolley_Hit,
		// Token: 0x04002142 RID: 8514
		SFX_Monster_RoHypaSnake_Spit_Cast,
		// Token: 0x04002143 RID: 8515
		SFX_Monster_RoHypaSnake_Death,
		// Token: 0x04002144 RID: 8516
		SFX_Monster_RoHypaSnake_PoisonBreath_Cast,
		// Token: 0x04002145 RID: 8517
		SFX_Monster_RoHypaSnake_PoisonBreath_Loop,
		// Token: 0x04002146 RID: 8518
		SFX_Monster_RoHypaSnake_PoisonBreath_End,
		// Token: 0x04002147 RID: 8519
		SFX_Monster_Rohypa_FS,
		// Token: 0x04002148 RID: 8520
		SFX_Monster_Akkdog_AA1_Cast,
		// Token: 0x04002149 RID: 8521
		SFX_Monster_Akkdog_AA1_Hit,
		// Token: 0x0400214A RID: 8522
		SFX_Monster_Akkdog_Idle,
		// Token: 0x0400214B RID: 8523
		SFX_Monster_Akkdog_Death,
		// Token: 0x0400214C RID: 8524
		SFX_Monster_Stormtrooper_Male_Death,
		// Token: 0x0400214D RID: 8525
		SFX_Monster_Stormtrooper_Female_Death,
		// Token: 0x0400214E RID: 8526
		SFX_Monster_Stormtrooper_Male_Attack_Melee,
		// Token: 0x0400214F RID: 8527
		SFX_Monster_Tryken_Death,
		// Token: 0x04002150 RID: 8528
		SFX_Monster_Tryken_Attack,
		// Token: 0x04002151 RID: 8529
		SFX_Monster_ImperialOfficer_Death,
		// Token: 0x04002152 RID: 8530
		SFX_Monster_ImperialOfficer_Ability,
		// Token: 0x04002153 RID: 8531
		SFX_Monster_ImperialOfficer_Buff,
		// Token: 0x04002154 RID: 8532
		SFX_Monster_Humanoid_Death,
		// Token: 0x04002155 RID: 8533
		SFX_Monster_SecurityDroid_Boss_Death,
		// Token: 0x04002156 RID: 8534
		SFX_Monster_SecurityDroid_Boss_Move,
		// Token: 0x04002157 RID: 8535
		SFX_Monster_HumanoidF_Death,
		// Token: 0x04002158 RID: 8536
		SFX_Monster_FS_Droid,
		// Token: 0x04002159 RID: 8537
		SFX_Monster_SecurityDroid_Boss_Melee_Cast,
		// Token: 0x0400215A RID: 8538
		SFX_Monster_SecurityDroid_Boss_Melee_Hit,
		// Token: 0x0400215B RID: 8539
		SFX_Monster_RoHypaSnake_Envenom_Channel,
		// Token: 0x0400215C RID: 8540
		SFX_Monster_CombatDroid_Ultimate_BossMissileField_Cast,
		// Token: 0x0400215D RID: 8541
		SFX_Monster_CombatDroid_Ultimate_BossMissileField_Travel,
		// Token: 0x0400215E RID: 8542
		SFX_Monster_CombatDroid_Ultimate_BossMissileField_Hit,
		// Token: 0x0400215F RID: 8543
		SFX_Monster_SecurityDroid_Boss_Ranged_Loop,
		// Token: 0x04002160 RID: 8544
		SFX_Monster_SecurityDroid_ChannelBeam_Loop,
		// Token: 0x04002161 RID: 8545
		SFX_Monster_AkkDog_AkkHowl_Cast,
		// Token: 0x04002162 RID: 8546
		SFX_Monster_AkkDog_AkkHowl_Loop,
		// Token: 0x04002163 RID: 8547
		SFX_Monster_AkkDog_AkkHowl_Hit,
		// Token: 0x04002164 RID: 8548
		SFX_Monster_InterrogatorDroid_Loop,
		// Token: 0x04002165 RID: 8549
		SFX_Monster_InterrogatorDroid_Death,
		// Token: 0x04002166 RID: 8550
		SFX_Monster_Gundark_Howl,
		// Token: 0x04002167 RID: 8551
		SFX_Monster_Gundark_AA1_Cast,
		// Token: 0x04002168 RID: 8552
		SFX_Monster_Gundark_AA1_Hit,
		// Token: 0x04002169 RID: 8553
		SFX_Monster_Gundark_AA1_Death,
		// Token: 0x0400216A RID: 8554
		SFX_Monster_AkkDog_Bite_Cast,
		// Token: 0x0400216B RID: 8555
		SFX_Monster_AkkDog_Bite_Hit,
		// Token: 0x0400216C RID: 8556
		SFX_Monster_ProbeDroid_Death,
		// Token: 0x0400216D RID: 8557
		SFX_Monster_SecurityDroid_Chatter,
		// Token: 0x0400216E RID: 8558
		SFX_Monster_ProbeDroid_Chatter,
		// Token: 0x0400216F RID: 8559
		SFX_Monster_MiningDroid_VacuumGrenade_Cast,
		// Token: 0x04002170 RID: 8560
		SFX_Monster_MiningDroid_VacuumGrenade_Loop,
		// Token: 0x04002171 RID: 8561
		SFX_Monster_MiningDroid_VacuumGrenade_End,
		// Token: 0x04002172 RID: 8562
		SFX_Monster_MiningDroid_VacuumGrenade_Hit,
		// Token: 0x04002173 RID: 8563
		SFX_Monster_MiningDroid_Chatter,
		// Token: 0x04002174 RID: 8564
		SFX_Monster_MiningDroid_Death,
		// Token: 0x04002175 RID: 8565
		SFX_Monster_WookiePirate_Death,
		// Token: 0x04002176 RID: 8566
		SFX_Monster_WookiePirate_Swipe,
		// Token: 0x04002177 RID: 8567
		SFX_Monster_WookiePirate_Snipe,
		// Token: 0x04002178 RID: 8568
		SFX_Monster_WookiePirate_Grenade,
		// Token: 0x04002179 RID: 8569
		SFX_Monster_FS_5MDroid,
		// Token: 0x0400217A RID: 8570
		SFX_Monster_FS_5MDroidMini,
		// Token: 0x0400217B RID: 8571
		SFX_Monster_5MDroid_Death,
		// Token: 0x0400217C RID: 8572
		SFX_Monster_Shelish_Death,
		// Token: 0x0400217D RID: 8573
		SFX_large_turret_fire_stardestroyer,
		// Token: 0x0400217E RID: 8574
		SFX_large_turret_fire_tiefighters,
		// Token: 0x0400217F RID: 8575
		AMB_StarDestryoer_Alarm_Oneshot,
		// Token: 0x04002180 RID: 8576
		Ambience_Level_Coruscant = 20000,
		// Token: 0x04002181 RID: 8577
		Ambience_Level_BurninKonn,
		// Token: 0x04002182 RID: 8578
		Ambience_Level_Hoth,
		// Token: 0x04002183 RID: 8579
		Ambience_Level_Mataou,
		// Token: 0x04002184 RID: 8580
		Ambience_Level_Anoat,
		// Token: 0x04002185 RID: 8581
		Ambience_Level_Ison,
		// Token: 0x04002186 RID: 8582
		Ambience_Level_CloudCity,
		// Token: 0x04002187 RID: 8583
		Ambience_Level_Ozu,
		// Token: 0x04002188 RID: 8584
		Ambience_Level_Council,
		// Token: 0x04002189 RID: 8585
		Ambience_Level_Delphon,
		// Token: 0x0400218A RID: 8586
		Ambience_Level_ImperialExt,
		// Token: 0x0400218B RID: 8587
		Ambience_Level_GenericOutdoors,
		// Token: 0x0400218C RID: 8588
		Ambience_SpiritRealm_Lightning,
		// Token: 0x0400218D RID: 8589
		Ambience_Level_11,
		// Token: 0x0400218E RID: 8590
		Ambience_Level_10,
		// Token: 0x0400218F RID: 8591
		Ambience_Emitter_DustDevil,
		// Token: 0x04002190 RID: 8592
		Ambience_SocialSpace_Cantina_Loop,
		// Token: 0x04002191 RID: 8593
		Ambience_SocialSpace_Cantina_Bar,
		// Token: 0x04002192 RID: 8594
		Ambience_OW_Coruscant,
		// Token: 0x04002193 RID: 8595
		Ambience_Dungeon_Anoat,
		// Token: 0x04002194 RID: 8596
		Ambience_Emitter_Radio,
		// Token: 0x04002195 RID: 8597
		Ambience_Emitter_HealthStation,
		// Token: 0x04002196 RID: 8598
		Ambience_Emitter_Walla,
		// Token: 0x04002197 RID: 8599
		Ambience_OW_10,
		// Token: 0x04002198 RID: 8600
		Ambience_Emitter_Computer,
		// Token: 0x04002199 RID: 8601
		Ambience_Emitter_TieFighter,
		// Token: 0x0400219A RID: 8602
		Ambience_Emitter_HothSafetyLight,
		// Token: 0x0400219B RID: 8603
		Ambience_SectorMap,
		// Token: 0x0400219C RID: 8604
		Ambience_FTE_MineCollapse_Build,
		// Token: 0x0400219D RID: 8605
		Ambience_FTE_Electricity_Loop,
		// Token: 0x0400219E RID: 8606
		Ambience_FTE_MineCollapse_Explode,
		// Token: 0x0400219F RID: 8607
		Ambience_FTE_Electricity_Start,
		// Token: 0x040021A0 RID: 8608
		Ambience_FTE_Rocks_Fall,
		// Token: 0x040021A1 RID: 8609
		Ambience_FTE_Rocks_Impact,
		// Token: 0x040021A2 RID: 8610
		Ambience_Level_Empire,
		// Token: 0x040021A3 RID: 8611
		Ambience_Emitter_ImperialConsole,
		// Token: 0x040021A4 RID: 8612
		Ambience_Emitter_Steam,
		// Token: 0x040021A5 RID: 8613
		Ambience_CharacterSelect,
		// Token: 0x040021A6 RID: 8614
		Ambience_Gacha,
		// Token: 0x040021A7 RID: 8615
		Ambience_Emitter_MiningMachine1,
		// Token: 0x040021A8 RID: 8616
		Ambience_Emitter_MiningMachine2,
		// Token: 0x040021A9 RID: 8617
		Ambience_Emitter_MiningImpact,
		// Token: 0x040021AA RID: 8618
		Ambience_Level_Imperial,
		// Token: 0x040021AB RID: 8619
		Ambience_Emitter_Steam_On,
		// Token: 0x040021AC RID: 8620
		Ambience_Emitter_Steam_Off,
		// Token: 0x040021AD RID: 8621
		Ambience_Emitter_Steam_Loop_On,
		// Token: 0x040021AE RID: 8622
		Ambience_Emitter_Steam_Loop_Off,
		// Token: 0x040021AF RID: 8623
		Ambience_OW_Empire,
		// Token: 0x040021B0 RID: 8624
		Ambience_Level_StarDestroyer,
		// Token: 0x040021B1 RID: 8625
		Ambience_Level_Bespin,
		// Token: 0x040021B2 RID: 8626
		Ambience_Title_Space,
		// Token: 0x040021B3 RID: 8627
		Ambience_Title_StarDestroyer,
		// Token: 0x040021B4 RID: 8628
		Ambience_Emitter_Cantina_Light,
		// Token: 0x040021B5 RID: 8629
		Ambience_Emitter_FlamingBarrel,
		// Token: 0x040021B6 RID: 8630
		Ambience_Emitter_Cantina_Bar,
		// Token: 0x040021B7 RID: 8631
		Ambience_CharacterSelect_Stop,
		// Token: 0x040021B8 RID: 8632
		Ambience_FTE_Normal,
		// Token: 0x040021B9 RID: 8633
		Ambience_FTE_Scared,
		// Token: 0x040021BA RID: 8634
		Ambience_OW_Marketplace,
		// Token: 0x040021BB RID: 8635
		Ambience_OW_Spaceport,
		// Token: 0x040021BC RID: 8636
		Ambience_OW_BurninKonn_Social_01,
		// Token: 0x040021BD RID: 8637
		Ambience_OW_BurninKonn_Social_02,
		// Token: 0x040021BE RID: 8638
		Ambience_OW_BurninKonn_Social_03,
		// Token: 0x040021BF RID: 8639
		Ambience_OW_Bespin_Social_01,
		// Token: 0x040021C0 RID: 8640
		Ambience_OW_Bespin_Social_02,
		// Token: 0x040021C1 RID: 8641
		Ambience_OW_Bespin_Social_03,
		// Token: 0x040021C2 RID: 8642
		Ambience_OW_Jukebox,
		// Token: 0x040021C3 RID: 8643
		Ambience_FTE_Concerned,
		// Token: 0x040021C4 RID: 8644
		Ambience_Emitter_Glow,
		// Token: 0x040021C5 RID: 8645
		Ambience_Emitter_GlowStop,
		// Token: 0x040021C6 RID: 8646
		Ambience_Emitter_Cantina_Steam,
		// Token: 0x040021C7 RID: 8647
		Ambience_Emitter_Cantina_Steam2,
		// Token: 0x040021C8 RID: 8648
		Ambience_Emitter_Marketplace_SteamVent,
		// Token: 0x040021C9 RID: 8649
		Ambience_Emitter_Marketplace_SteamBarrel,
		// Token: 0x040021CA RID: 8650
		Ambience_Emitter_MouseDroid_Loop,
		// Token: 0x040021CB RID: 8651
		Ambience_Emitter_MouseDroid_Oneshots,
		// Token: 0x040021CC RID: 8652
		Ambience_Emitter_ProtocolDroid_Oneshots,
		// Token: 0x040021CD RID: 8653
		Ambience_Emitter_ProtocolDroid_Loop,
		// Token: 0x040021CE RID: 8654
		Ambience_Emitter_StarDestroyer_ExplosionBig,
		// Token: 0x040021CF RID: 8655
		Ambience_Emitter_StarDestroyer_ExplosionSmall,
		// Token: 0x040021D0 RID: 8656
		Ambience_Emitter_StarDestroyer_ExplosionLaser,
		// Token: 0x040021D1 RID: 8657
		Ambience_FTE_Crystal,
		// Token: 0x040021D2 RID: 8658
		Ambience_Emitter_Hologram_Adelhard,
		// Token: 0x040021D3 RID: 8659
		Ambience_OW_Bespin_Social,
		// Token: 0x040021D4 RID: 8660
		Ambience_Emitter_GonkDroid_Loop,
		// Token: 0x040021D5 RID: 8661
		Ambience_Emitter_GonkDroid_Oneshots,
		// Token: 0x040021D6 RID: 8662
		Ambience_Emitter_GonkDroid_FS,
		// Token: 0x040021D7 RID: 8663
		Ambience_Emitter_PlanetSensor,
		// Token: 0x040021D8 RID: 8664
		Ambience_Emitter_NPC_Kubaz,
		// Token: 0x040021D9 RID: 8665
		Ambience_Emitter_NPC_Duros,
		// Token: 0x040021DA RID: 8666
		Ambience_Emitter_NPC_Twilek,
		// Token: 0x040021DB RID: 8667
		Ambience_Emitter_NPC_Rodian,
		// Token: 0x040021DC RID: 8668
		Ambience_Emitter_NPC_Mirialan,
		// Token: 0x040021DD RID: 8669
		Ambience_Emitter_NPC_Zabrak,
		// Token: 0x040021DE RID: 8670
		Ambience_Emitter_NPC_Human,
		// Token: 0x040021DF RID: 8671
		Ambience_Emitter_NPC_Bartender,
		// Token: 0x040021E0 RID: 8672
		Ambience_Emitter_NPC_Bith,
		// Token: 0x040021E1 RID: 8673
		Ambience_Emitter_NPC_Human_M,
		// Token: 0x040021E2 RID: 8674
		Ambience_Emitter_NPC_Human_F,
		// Token: 0x040021E3 RID: 8675
		Ambience_Emitter_Electricity,
		// Token: 0x040021E4 RID: 8676
		Ambience_Emitter_GasCloud,
		// Token: 0x040021E5 RID: 8677
		Ambience_Emitter_Fountain,
		// Token: 0x040021E6 RID: 8678
		Ambience_Level_BurninKonn_Social_01_Destroyed,
		// Token: 0x040021E7 RID: 8679
		Ambience_Emitter_Flyby,
		// Token: 0x040021E8 RID: 8680
		Ambience_Emitter_BKMachine_Impact,
		// Token: 0x040021E9 RID: 8681
		Ambience_Emitter_BKMachine_Loop,
		// Token: 0x040021EA RID: 8682
		Ambience_Emitter_CloudCar,
		// Token: 0x040021EB RID: 8683
		Ambience_Emitter_Turret_Start,
		// Token: 0x040021EC RID: 8684
		Ambience_Emitter_Turret_Loop,
		// Token: 0x040021ED RID: 8685
		Ambience_Emitter_Turret_Stop,
		// Token: 0x040021EE RID: 8686
		Ambience_Emitter_HealthStation_Rise,
		// Token: 0x040021EF RID: 8687
		Ambience_Emitter_TreeRoots,
		// Token: 0x040021F0 RID: 8688
		Ambience_OW_ForgottenRuins_Social_01,
		// Token: 0x040021F1 RID: 8689
		Ambience_OW_JhasKrill_Social_01,
		// Token: 0x040021F2 RID: 8690
		Ambience_Emitter_Torch_1,
		// Token: 0x040021F3 RID: 8691
		Ambience_Emitter_Torch_2,
		// Token: 0x040021F4 RID: 8692
		Ambience_Emitter_Alarm,
		// Token: 0x040021F5 RID: 8693
		Ambience_Emitter_BrokenPipe_Loop,
		// Token: 0x040021F6 RID: 8694
		Ambience_Emitter_BrokenPipe_Stop,
		// Token: 0x040021F7 RID: 8695
		Ambience_Emitter_ElectricityCloud,
		// Token: 0x040021F8 RID: 8696
		Ambience_Emitter_BridgeBreak_Start,
		// Token: 0x040021F9 RID: 8697
		Ambience_Emitter_Hologram_On,
		// Token: 0x040021FA RID: 8698
		Ambience_Emitter_Hologram_Loop,
		// Token: 0x040021FB RID: 8699
		Ambience_Emitter_Hologram_Off,
		// Token: 0x040021FC RID: 8700
		Ambience_Emitter_Sparks,
		// Token: 0x040021FD RID: 8701
		Ambience_Emitter_Lamp,
		// Token: 0x040021FE RID: 8702
		Ambience_Emitter_DebrisFall_Start,
		// Token: 0x040021FF RID: 8703
		Ambience_Emitter_DebrisFall_Distant,
		// Token: 0x04002200 RID: 8704
		Ambience_Emitter_DebrisFall_Hit,
		// Token: 0x04002201 RID: 8705
		Ambience_Emitter_BridgeBreak_Falling,
		// Token: 0x04002202 RID: 8706
		Ambience_Emitter_BridgeBreak_Hit,
		// Token: 0x04002203 RID: 8707
		Ambience_Emitter_Speeder,
		// Token: 0x04002204 RID: 8708
		Ambience_Emitter_BrokenR2,
		// Token: 0x04002205 RID: 8709
		Ambience_Emitter_Firepit,
		// Token: 0x04002206 RID: 8710
		Ambience_Emitter_Generator_Loop,
		// Token: 0x04002207 RID: 8711
		Ambience_Emitter_Generator_Stop,
		// Token: 0x04002208 RID: 8712
		Ambience_FTE01_Blasters,
		// Token: 0x04002209 RID: 8713
		Ambience_FTE02_Stormtroopers,
		// Token: 0x0400220A RID: 8714
		Ambience_Emitter_MiningLaser,
		// Token: 0x0400220B RID: 8715
		Ambience_Emitter_MiningLaser_Off,
		// Token: 0x0400220C RID: 8716
		Ambience_Emitter_MiningLaser02,
		// Token: 0x0400220D RID: 8717
		Ambience_Emitter_MiningLaser02_Off,
		// Token: 0x0400220E RID: 8718
		Ambience_OW_Badlands = 21000,
		// Token: 0x0400220F RID: 8719
		SFX_Loot_Gold_Dropped = 22000,
		// Token: 0x04002210 RID: 8720
		SFX_Loot_Gold_PickedUp,
		// Token: 0x04002211 RID: 8721
		Unused_0095,
		// Token: 0x04002212 RID: 8722
		SFX_Orb_Health_PickedUp,
		// Token: 0x04002213 RID: 8723
		Unused_0096,
		// Token: 0x04002214 RID: 8724
		SFX_Orb_Mana_PickedUp,
		// Token: 0x04002215 RID: 8725
		Unused_0097,
		// Token: 0x04002216 RID: 8726
		Unused_0098,
		// Token: 0x04002217 RID: 8727
		SFX_Health_Potion_Used,
		// Token: 0x04002218 RID: 8728
		SFX_DamageEmitter_Gas,
		// Token: 0x04002219 RID: 8729
		SFX_DamageEmitter_Fire,
		// Token: 0x0400221A RID: 8730
		Unused_0099,
		// Token: 0x0400221B RID: 8731
		SFX_Loot_Collect,
		// Token: 0x0400221C RID: 8732
		SFX_Loot_Chainmail,
		// Token: 0x0400221D RID: 8733
		SFX_Loot_Cloth,
		// Token: 0x0400221E RID: 8734
		SFX_Loot_Leather,
		// Token: 0x0400221F RID: 8735
		SFX_Misc_Emitters_BushRustling,
		// Token: 0x04002220 RID: 8736
		SFX_Loot_WeaponMetalDull,
		// Token: 0x04002221 RID: 8737
		SFX_Loot_MetalHelm,
		// Token: 0x04002222 RID: 8738
		SFX_Loot_WeaponMetalSharp,
		// Token: 0x04002223 RID: 8739
		SFX_Loot_Scepter,
		// Token: 0x04002224 RID: 8740
		SFX_Loot_WeaponWood,
		// Token: 0x04002225 RID: 8741
		SFX_Nana_Door,
		// Token: 0x04002226 RID: 8742
		SFX_Pix_Hover,
		// Token: 0x04002227 RID: 8743
		SFX_Emitter_Generator_Crackle,
		// Token: 0x04002228 RID: 8744
		SFX_Emitter_Generator_Explode,
		// Token: 0x04002229 RID: 8745
		SFX_Emitter_Fan,
		// Token: 0x0400222A RID: 8746
		SFX_Interact_Door_BurninKonn_Open,
		// Token: 0x0400222B RID: 8747
		SFX_Interact_Door_BurninKonn_Close,
		// Token: 0x0400222C RID: 8748
		SFX_Emitter_Freighter,
		// Token: 0x0400222D RID: 8749
		SFX_SpiritRun_Success,
		// Token: 0x0400222E RID: 8750
		SFX_SpiritRun_Fail,
		// Token: 0x0400222F RID: 8751
		SFX_Interact_Door_Hoth_Open,
		// Token: 0x04002230 RID: 8752
		SFX_Interact_Door_Hoth_Close,
		// Token: 0x04002231 RID: 8753
		SFX_Interact_Door_Anoat_Open,
		// Token: 0x04002232 RID: 8754
		SFX_Interact_Door_Anoat_Close,
		// Token: 0x04002233 RID: 8755
		SFX_Interact_Door_Mataou_Open,
		// Token: 0x04002234 RID: 8756
		SFX_Interact_Door_Mataou_Close,
		// Token: 0x04002235 RID: 8757
		SFX_Interact_Door_TurboLift_Open,
		// Token: 0x04002236 RID: 8758
		SFX_Interact_Door_TurboLift_Close,
		// Token: 0x04002237 RID: 8759
		SFX_Interact_Door_Imperial_Open,
		// Token: 0x04002238 RID: 8760
		SFX_Interact_Door_Imperial_Close,
		// Token: 0x04002239 RID: 8761
		SFX_Interact_Door_Bespin_Open,
		// Token: 0x0400223A RID: 8762
		SFX_Interact_Door_Bespin_Close,
		// Token: 0x0400223B RID: 8763
		SFX_Interact_Door_Hoth_Floor_Open,
		// Token: 0x0400223C RID: 8764
		SFX_Interact_Door_Hoth_Floor_Close,
		// Token: 0x0400223D RID: 8765
		SFX_Interact_Door_Switch,
		// Token: 0x0400223E RID: 8766
		SFX_Interact_Door_Light,
		// Token: 0x0400223F RID: 8767
		SFX_Interact_Door_StarDestroyer_Floor_Open,
		// Token: 0x04002240 RID: 8768
		SFX_Interact_Door_StarDestroyer_Floor_Close,
		// Token: 0x04002241 RID: 8769
		SFX_Idle_Intercom_Start,
		// Token: 0x04002242 RID: 8770
		SFX_Idle_Intercom_End,
		// Token: 0x04002243 RID: 8771
		SFX_VictoryDoor,
		// Token: 0x04002244 RID: 8772
		SFX_Interact_Grate_Anoat_Close,
		// Token: 0x04002245 RID: 8773
		SFX_Interact_Grate_Anoat_Open,
		// Token: 0x04002246 RID: 8774
		SFX_Interact_Pillar_Anoat_Close,
		// Token: 0x04002247 RID: 8775
		SFX_Interact_Pillar_Anoat_Open,
		// Token: 0x04002248 RID: 8776
		SFX_Interact_Door_Anoat_Open_2,
		// Token: 0x04002249 RID: 8777
		SFX_Interact_Door_Anoat_Open_Pillar,
		// Token: 0x0400224A RID: 8778
		SFX_Interact_Door_Anoat_Close_2,
		// Token: 0x0400224B RID: 8779
		SFX_Stinger_FTE02_HappyIntro,
		// Token: 0x0400224C RID: 8780
		SFX_Stinger_FTE02_HappyOutro,
		// Token: 0x0400224D RID: 8781
		SFX_Interact_MachineBridge_1_Start,
		// Token: 0x0400224E RID: 8782
		SFX_Interact_MachineBridge_1_Stop,
		// Token: 0x0400224F RID: 8783
		SFX_Interact_MachineBridge_2_Start,
		// Token: 0x04002250 RID: 8784
		SFX_Interact_MachineBridge_2_Stop,
		// Token: 0x04002251 RID: 8785
		SFX_Interact_Anoat_Pillar1_Open,
		// Token: 0x04002252 RID: 8786
		SFX_Interact_Anoat_Pillar2_Open,
		// Token: 0x04002253 RID: 8787
		SFX_Interact_Anoat_Pillar3_Open,
		// Token: 0x04002254 RID: 8788
		SFX_Interact_Anoat_Pillar4_Open,
		// Token: 0x04002255 RID: 8789
		SFX_UI_ButtonClick = 30000,
		// Token: 0x04002256 RID: 8790
		Unused_0100,
		// Token: 0x04002257 RID: 8791
		SFX_UI_PanelSlideIn,
		// Token: 0x04002258 RID: 8792
		SFX_UI_PanelSlideOut,
		// Token: 0x04002259 RID: 8793
		SFX_UI_LevelUp,
		// Token: 0x0400225A RID: 8794
		SFX_UI_QuestComplete,
		// Token: 0x0400225B RID: 8795
		Unused_0101,
		// Token: 0x0400225C RID: 8796
		SFX_UI_Revive,
		// Token: 0x0400225D RID: 8797
		SFX_UI_Inventory_Leather,
		// Token: 0x0400225E RID: 8798
		SFX_UI_Inventory_Cloth,
		// Token: 0x0400225F RID: 8799
		SFX_UI_Inventory_MetalHelm,
		// Token: 0x04002260 RID: 8800
		SFX_UI_Inventory_Chainmail,
		// Token: 0x04002261 RID: 8801
		SFX_UI_Inventory_WeaponMetalDull,
		// Token: 0x04002262 RID: 8802
		SFX_UI_Inventory_Select,
		// Token: 0x04002263 RID: 8803
		UI_CharacterCreate_Barbarian,
		// Token: 0x04002264 RID: 8804
		UI_CharacterCreate_Sorcerer,
		// Token: 0x04002265 RID: 8805
		Unused_0102,
		// Token: 0x04002266 RID: 8806
		SFX_UI_Countdown_XP,
		// Token: 0x04002267 RID: 8807
		SFX_UI_Countdown_Gold,
		// Token: 0x04002268 RID: 8808
		SFX_UI_Inventory_Deselect,
		// Token: 0x04002269 RID: 8809
		Unused_0103,
		// Token: 0x0400226A RID: 8810
		Unused_0104,
		// Token: 0x0400226B RID: 8811
		Unused_0105,
		// Token: 0x0400226C RID: 8812
		SFX_UI_ChatPanelOpen,
		// Token: 0x0400226D RID: 8813
		SFX_UI_ChatEnter,
		// Token: 0x0400226E RID: 8814
		SFX_UI_ChatReceived,
		// Token: 0x0400226F RID: 8815
		SFX_UI_Inventory_TrashItem,
		// Token: 0x04002270 RID: 8816
		SFX_UI_Inventory_Barbarian_WeaponWood,
		// Token: 0x04002271 RID: 8817
		SFX_UI_Inventory_Barbarian_WeaponMetalDull,
		// Token: 0x04002272 RID: 8818
		SFX_UI_Inventory_Barbarian_WeaponMetalSharp,
		// Token: 0x04002273 RID: 8819
		SFX_UI_Inventory_Sorcerer_Scepter,
		// Token: 0x04002274 RID: 8820
		Unused_0106,
		// Token: 0x04002275 RID: 8821
		SFX_UI_Inventory_Armor_Cloth,
		// Token: 0x04002276 RID: 8822
		SFX_UI_Inventory_Armor_Leather,
		// Token: 0x04002277 RID: 8823
		SFX_UI_Inventory_Armor_Chainmail,
		// Token: 0x04002278 RID: 8824
		SFX_UI_Inventory_Armor_MetalHelm,
		// Token: 0x04002279 RID: 8825
		SFX_UI_Inventory_Collection,
		// Token: 0x0400227A RID: 8826
		SFX_UI_Dialogue_Open,
		// Token: 0x0400227B RID: 8827
		SFX_UI_Dialogue_Close,
		// Token: 0x0400227C RID: 8828
		SFX_UI_EnergyFull,
		// Token: 0x0400227D RID: 8829
		SFX_UI_CarouselMovement,
		// Token: 0x0400227E RID: 8830
		SFX_UI_Pix_IconClick,
		// Token: 0x0400227F RID: 8831
		SFX_UI_Pix_SparkleButton,
		// Token: 0x04002280 RID: 8832
		SFX_UI_Inventory_SellItem,
		// Token: 0x04002281 RID: 8833
		SFX_UI_CameraButton,
		// Token: 0x04002282 RID: 8834
		SFX_DailyLogin_Stamp,
		// Token: 0x04002283 RID: 8835
		SFX_DailyLogin_StampAwarded,
		// Token: 0x04002284 RID: 8836
		SFX_DailyLogin_StampSheet,
		// Token: 0x04002285 RID: 8837
		SFX_UI_Victory_XPScreenEnter,
		// Token: 0x04002286 RID: 8838
		SFX_UI_Victory_LevelUpEnter,
		// Token: 0x04002287 RID: 8839
		SFX_UI_Victory_XPLevelNumber,
		// Token: 0x04002288 RID: 8840
		SFX_UI_Victory_Stats,
		// Token: 0x04002289 RID: 8841
		SFX_UI_Release,
		// Token: 0x0400228A RID: 8842
		SFX_UI_Close,
		// Token: 0x0400228B RID: 8843
		SFX_UI_Tab,
		// Token: 0x0400228C RID: 8844
		SFX_UI_DLGNext,
		// Token: 0x0400228D RID: 8845
		SFX_UI_Back,
		// Token: 0x0400228E RID: 8846
		SFX_UI_DropDown,
		// Token: 0x0400228F RID: 8847
		SFX_UI_ButtonClickRelease,
		// Token: 0x04002290 RID: 8848
		SFX_UI_Left,
		// Token: 0x04002291 RID: 8849
		SFX_UI_Right,
		// Token: 0x04002292 RID: 8850
		SFX_UI_BackRelease,
		// Token: 0x04002293 RID: 8851
		SFX_UI_CloseRelease,
		// Token: 0x04002294 RID: 8852
		SFX_UI_Buyclick,
		// Token: 0x04002295 RID: 8853
		SFX_UI_Buyrelease,
		// Token: 0x04002296 RID: 8854
		SFX_UI_InformationClick,
		// Token: 0x04002297 RID: 8855
		SFX_UI_InformationRelease,
		// Token: 0x04002298 RID: 8856
		SFX_UI_CharacterSelect_Highlight,
		// Token: 0x04002299 RID: 8857
		SFX_UI_CharacterSelect_Tap,
		// Token: 0x0400229A RID: 8858
		SFX_UI_CharacterSelect_Drag,
		// Token: 0x0400229B RID: 8859
		SFX_UI_Inventory_Press,
		// Token: 0x0400229C RID: 8860
		SFX_UI_Help,
		// Token: 0x0400229D RID: 8861
		SFX_UI_Train,
		// Token: 0x0400229E RID: 8862
		SFX_UI_SpeciesSelect_Toast,
		// Token: 0x0400229F RID: 8863
		SFX_UI_SpeciesSelect_Walk,
		// Token: 0x040022A0 RID: 8864
		SFX_UI_Gacha_Slide,
		// Token: 0x040022A1 RID: 8865
		SFX_UI_LevelUp_Fill,
		// Token: 0x040022A2 RID: 8866
		SFX_UI_BossNotification,
		// Token: 0x040022A3 RID: 8867
		SFX_UI_Inventory_Blaster,
		// Token: 0x040022A4 RID: 8868
		SFX_UI_Inventory_Blade,
		// Token: 0x040022A5 RID: 8869
		SFX_UI_Inventory_Ligtsaber,
		// Token: 0x040022A6 RID: 8870
		SFX_UI_Gender,
		// Token: 0x040022A7 RID: 8871
		SFX_UI_CharacterSelect_Confirm,
		// Token: 0x040022A8 RID: 8872
		SFX_UI_CharacterCustomize_Tabs,
		// Token: 0x040022A9 RID: 8873
		SFX_UI_CharacterCustomize_Randomize,
		// Token: 0x040022AA RID: 8874
		SFX_UI_CharacterCustomize_Confirm,
		// Token: 0x040022AB RID: 8875
		SFX_UI_SectorBattleBar_Fill,
		// Token: 0x040022AC RID: 8876
		SFX_UI_SectorBattleBar_Countdown,
		// Token: 0x040022AD RID: 8877
		SFX_UI_ToolTip,
		// Token: 0x040022AE RID: 8878
		SFX_UI_Inventory_BlasterRifle,
		// Token: 0x040022AF RID: 8879
		SFX_SpiritRealm_Anchor,
		// Token: 0x040022B0 RID: 8880
		SFX_SpiritRealm_Advance,
		// Token: 0x040022B1 RID: 8881
		SFX_SpiritRealm_FlashActiveNode,
		// Token: 0x040022B2 RID: 8882
		SFX_SpiritRealm_FlashCompletedNode,
		// Token: 0x040022B3 RID: 8883
		SFX_Interact_ChestOpen = 31000,
		// Token: 0x040022B4 RID: 8884
		SFX_Interact_Switch,
		// Token: 0x040022B5 RID: 8885
		SFX_Interact_FloorFenceDoor_Open,
		// Token: 0x040022B6 RID: 8886
		SFX_Interact_PropDestroy_Clay,
		// Token: 0x040022B7 RID: 8887
		SFX_Interact_PropDestroy_Stone,
		// Token: 0x040022B8 RID: 8888
		SFX_Interact_PropDestroy_Wood,
		// Token: 0x040022B9 RID: 8889
		SFX_Interact_FloorPressurePlate_On,
		// Token: 0x040022BA RID: 8890
		SFX_Interact_FloorPressurePlate_Off,
		// Token: 0x040022BB RID: 8891
		SFX_Interact_PushPillarLoop,
		// Token: 0x040022BC RID: 8892
		SFX_Interact_CryptDoor_Open,
		// Token: 0x040022BD RID: 8893
		SFX_Interact_CryptDoor_Close,
		// Token: 0x040022BE RID: 8894
		SFX_Interact_PushPillar,
		// Token: 0x040022BF RID: 8895
		SFX_Interact_LevelExit,
		// Token: 0x040022C0 RID: 8896
		SFX_Stinger_Win,
		// Token: 0x040022C1 RID: 8897
		SFX_Stinger_Lose,
		// Token: 0x040022C2 RID: 8898
		SFX_Interact_Spirit_RelicOpen_Fast,
		// Token: 0x040022C3 RID: 8899
		Unused_0109,
		// Token: 0x040022C4 RID: 8900
		SFX_Interact_KeySpawning,
		// Token: 0x040022C5 RID: 8901
		Unused_0107,
		// Token: 0x040022C6 RID: 8902
		SFX_Interact_TownGate_Left_Close,
		// Token: 0x040022C7 RID: 8903
		SFX_Interact_Teleport,
		// Token: 0x040022C8 RID: 8904
		SFX_Interact_TownGate_Left_Open,
		// Token: 0x040022C9 RID: 8905
		SFX_Interact_TownGate_Right_Close,
		// Token: 0x040022CA RID: 8906
		SFX_Interact_TownGate_Right_Open,
		// Token: 0x040022CB RID: 8907
		SFX_Interact_FloorFenceDoor_Close,
		// Token: 0x040022CC RID: 8908
		SFX_Interact_OW_POI,
		// Token: 0x040022CD RID: 8909
		SFX_Interact_OW_PortalAppear,
		// Token: 0x040022CE RID: 8910
		SFX_Interact_PropDestroy_Poision,
		// Token: 0x040022CF RID: 8911
		SFX_FTE_Turblift_Open,
		// Token: 0x040022D0 RID: 8912
		SFX_FTE_Turblift_Close,
		// Token: 0x040022D1 RID: 8913
		SFX_FTE_Turblift_Lights,
		// Token: 0x040022D2 RID: 8914
		SFX_Interact_Gacha_Door_Close,
		// Token: 0x040022D3 RID: 8915
		SFX_Interact_Gacha_Door_Open,
		// Token: 0x040022D4 RID: 8916
		SFX_Interact_Transition_Hyperspeed,
		// Token: 0x040022D5 RID: 8917
		SFX_Interact_Gacha_Star,
		// Token: 0x040022D6 RID: 8918
		SFX_Interact_Gacha_Celebrate_White,
		// Token: 0x040022D7 RID: 8919
		SFX_Interact_Gacha_Celebrate_Green,
		// Token: 0x040022D8 RID: 8920
		SFX_Interact_Gacha_Celebrate_Blue,
		// Token: 0x040022D9 RID: 8921
		SFX_Interact_Gacha_Celebrate_Purple,
		// Token: 0x040022DA RID: 8922
		SFX_Interact_Gacha_Celebrate_Grey,
		// Token: 0x040022DB RID: 8923
		SFX_Interact_Gacha_Celebrate_Orange,
		// Token: 0x040022DC RID: 8924
		SFX_Interact_Gacha_Celebrate_Gold,
		// Token: 0x040022DD RID: 8925
		SFX_Interact_Gacha_Celebrate_Generic,
		// Token: 0x040022DE RID: 8926
		SFX_Interact_Gacha_Celebrate_Loop,
		// Token: 0x040022DF RID: 8927
		SFX_Interact_Gacha_Star_White,
		// Token: 0x040022E0 RID: 8928
		SFX_Interact_Gacha_Star_Green,
		// Token: 0x040022E1 RID: 8929
		SFX_Interact_Gacha_Star_Blue,
		// Token: 0x040022E2 RID: 8930
		SFX_Interact_Gacha_Star_Purple,
		// Token: 0x040022E3 RID: 8931
		SFX_Interact_Gacha_Star_Grey,
		// Token: 0x040022E4 RID: 8932
		SFX_Interact_Gacha_Star_Orange,
		// Token: 0x040022E5 RID: 8933
		SFX_Interact_Gacha_Star_Gold,
		// Token: 0x040022E6 RID: 8934
		SFX_Interact_Door_Big_Close,
		// Token: 0x040022E7 RID: 8935
		SFX_Stinger_Win_Boss,
		// Token: 0x040022E8 RID: 8936
		SFX_FTE_Turblift_Open_FTE2,
		// Token: 0x040022E9 RID: 8937
		SFX_FTE_Turblift_Close_FTE2,
		// Token: 0x040022EA RID: 8938
		SFX_Interact_BKMachine_Start,
		// Token: 0x040022EB RID: 8939
		SFX_Interact_BKMachine_Stop,
		// Token: 0x040022EC RID: 8940
		SFX_SpiritRealm_ProgressBar_Countdown,
		// Token: 0x040022ED RID: 8941
		SFX_SpiritRealm_IdleBeamComet,
		// Token: 0x040022EE RID: 8942
		Misc_QuestCompleteRewards = 32000,
		// Token: 0x040022EF RID: 8943
		Misc_QuestObjectiveComplete,
		// Token: 0x040022F0 RID: 8944
		Footstep_Warrior_Bush,
		// Token: 0x040022F1 RID: 8945
		Footstep_Warrior_Dirt,
		// Token: 0x040022F2 RID: 8946
		Footstep_Warrior_Grass,
		// Token: 0x040022F3 RID: 8947
		Footstep_Warrior_Puddle,
		// Token: 0x040022F4 RID: 8948
		Footstep_Warrior_Sand,
		// Token: 0x040022F5 RID: 8949
		Footstep_Warrior_StoneBridge,
		// Token: 0x040022F6 RID: 8950
		Footstep_Warrior_StoneTile,
		// Token: 0x040022F7 RID: 8951
		Footstep_Warrior_Wood,
		// Token: 0x040022F8 RID: 8952
		SFX_FS_Dirt,
		// Token: 0x040022F9 RID: 8953
		SFX_FS_Snow,
		// Token: 0x040022FA RID: 8954
		SFX_FS_Metal,
		// Token: 0x040022FB RID: 8955
		SFX_FS_Grate,
		// Token: 0x040022FC RID: 8956
		SFX_FS_StoneTile,
		// Token: 0x040022FD RID: 8957
		SFX_FS_Sand,
		// Token: 0x040022FE RID: 8958
		SFX_FS_Wood,
		// Token: 0x040022FF RID: 8959
		SFX_FS_Stormtrooper,
		// Token: 0x04002300 RID: 8960
		SFX_FS_OfficerFTE,
		// Token: 0x04002301 RID: 8961
		SFX_Misc_Emitters_Campfire,
		// Token: 0x04002302 RID: 8962
		SFX_Misc_Emitters_StreamLarge,
		// Token: 0x04002303 RID: 8963
		SFX_Misc_Emitters_StreamSmall,
		// Token: 0x04002304 RID: 8964
		SFX_Misc_Emitters_Torch,
		// Token: 0x04002305 RID: 8965
		SFX_Misc_Emitters_TorchChandelier,
		// Token: 0x04002306 RID: 8966
		SFX_Misc_Emitters_WaterfallLarge,
		// Token: 0x04002307 RID: 8967
		SFX_Misc_Emitters_WaterfallMedium,
		// Token: 0x04002308 RID: 8968
		SFX_Misc_Emitters_WaterfallSmall,
		// Token: 0x04002309 RID: 8969
		SFX_Misc_Emitters_WoodBridge,
		// Token: 0x0400230A RID: 8970
		SFX_Misc_Emitters_Candle,
		// Token: 0x0400230B RID: 8971
		SFX_Misc_Emitters_CandleChandelier,
		// Token: 0x0400230C RID: 8972
		SFX_Misc_Emitters_Brazier,
		// Token: 0x0400230D RID: 8973
		SFX_Misc_Emitters_Fountain,
		// Token: 0x0400230E RID: 8974
		SFX_Misc_Emitters_FTEGnolls,
		// Token: 0x0400230F RID: 8975
		SFX_Misc_Emitters_TorchPuzzle,
		// Token: 0x04002310 RID: 8976
		SFX_Interact_Spirit_RelicOpen_Common = 44000,
		// Token: 0x04002311 RID: 8977
		SFX_Interact_Spirit_RelicOpen_Uncommon,
		// Token: 0x04002312 RID: 8978
		SFX_Interact_Spirit_RelicOpen_Rare,
		// Token: 0x04002313 RID: 8979
		SFX_Loot_RelicDrop1,
		// Token: 0x04002314 RID: 8980
		SFX_Loot_RelicDrop2,
		// Token: 0x04002315 RID: 8981
		SFX_Loot_RelicDrop3,
		// Token: 0x04002316 RID: 8982
		SFX_Loot_RelicDrop4,
		// Token: 0x04002317 RID: 8983
		SFX_Loot_RelicDrop5,
		// Token: 0x04002318 RID: 8984
		SFX_Interact_CelestialEnter,
		// Token: 0x04002319 RID: 8985
		SFX_Interact_CelestialExit,
		// Token: 0x0400231A RID: 8986
		SFX_UI_RelicPurchase,
		// Token: 0x0400231B RID: 8987
		SFX_Interact_Spirit_MachineSmall,
		// Token: 0x0400231C RID: 8988
		SFX_Interact_Spirit_MachineBig,
		// Token: 0x0400231D RID: 8989
		SFX_Interact_Spirit_Evolve,
		// Token: 0x0400231E RID: 8990
		SFX_Interact_Spirit_PowerUp,
		// Token: 0x0400231F RID: 8991
		SFX_UI_Inventory_Spirit_Drop_Fire,
		// Token: 0x04002320 RID: 8992
		SFX_UI_Inventory_Spirit_Drop_Ice,
		// Token: 0x04002321 RID: 8993
		SFX_UI_Inventory_Spirit_Drop_Arcane,
		// Token: 0x04002322 RID: 8994
		SFX_UI_Inventory_Spirit_Drop_Void,
		// Token: 0x04002323 RID: 8995
		SFX_UI_Inventory_Spirit_Drop_Nature,
		// Token: 0x04002324 RID: 8996
		SFX_UI_Inventory_Spirit_Drop_Neutral,
		// Token: 0x04002325 RID: 8997
		SFX_UI_Purchase,
		// Token: 0x04002326 RID: 8998
		SFX_UI_Inventory_Spirit_Drop_FireLayer1,
		// Token: 0x04002327 RID: 8999
		SFX_UI_Inventory_Spirit_Drop_IceLayer1,
		// Token: 0x04002328 RID: 9000
		SFX_UI_Inventory_Spirit_Drop_ArcaneLayer1,
		// Token: 0x04002329 RID: 9001
		SFX_UI_Inventory_Spirit_Drop_VoidLayer1,
		// Token: 0x0400232A RID: 9002
		SFX_UI_Inventory_Spirit_Drop_NatureLayer1,
		// Token: 0x0400232B RID: 9003
		SFX_UI_Inventory_Spirit_Drop_NeutralLayer1,
		// Token: 0x0400232C RID: 9004
		SFX_UI_TreasureBox_LowQuality_Open,
		// Token: 0x0400232D RID: 9005
		SFX_UI_TreasureBox_HighQuality_Open,
		// Token: 0x0400232E RID: 9006
		SFX_Interact_HealthStation,
		// Token: 0x0400232F RID: 9007
		SFX_Interact_Spirit_RelicOpen_Crew,
		// Token: 0x04002330 RID: 9008
		SFX_Interact_Spirit_RelicOpen_Crew_Hologram,
		// Token: 0x04002331 RID: 9009
		SFX_ElecBarrier_Pop_OneShot,
		// Token: 0x04002332 RID: 9010
		SFX_interact_Satellite_Start,
		// Token: 0x04002333 RID: 9011
		SFX_interact_floor_lasers_up,
		// Token: 0x04002334 RID: 9012
		SFX_interact_satellite_end,
		// Token: 0x04002335 RID: 9013
		SFX_interact_door_huge_open,
		// Token: 0x04002336 RID: 9014
		SFX_impact_earth_rumble,
		// Token: 0x04002337 RID: 9015
		SFX_exp_tiefighter,
		// Token: 0x04002338 RID: 9016
		SFX_shuttle_landing,
		// Token: 0x04002339 RID: 9017
		SFX_Tiefighter_Flyby_Oneshots,
		// Token: 0x0400233A RID: 9018
		SFX_Shuttle_landing,
		// Token: 0x0400233B RID: 9019
		SFX_Interact_PropDestroy_Metal,
		// Token: 0x0400233C RID: 9020
		Ambience_Emitter_ElecBarrier_Loop,
		// Token: 0x0400233D RID: 9021
		SFX_Spaceport_Ship_Takeoff,
		// Token: 0x0400233E RID: 9022
		SFX_Spaceport_Ship_Land,
		// Token: 0x0400233F RID: 9023
		SFX_Spaceport_Tiefighters,
		// Token: 0x04002340 RID: 9024
		SFX_FTE02_Mine_Player_Fire,
		// Token: 0x04002341 RID: 9025
		SFX_FTE02_Mine_Enemy_Fire,
		// Token: 0x04002342 RID: 9026
		SFX_Barge_Land,
		// Token: 0x04002343 RID: 9027
		SFX_VictoryScreen_Enter = 44100,
		// Token: 0x04002344 RID: 9028
		SFX_VictoryScreen_Spirit,
		// Token: 0x04002345 RID: 9029
		SFX_VictoryScreen_Equipment,
		// Token: 0x04002346 RID: 9030
		SFX_VictoryScreen_Slide,
		// Token: 0x04002347 RID: 9031
		SFX_VictoryScreen_StaminaBar,
		// Token: 0x04002348 RID: 9032
		SFX_LevelStart_IconColorSplash,
		// Token: 0x04002349 RID: 9033
		SFX_LevelStart_IconSwish,
		// Token: 0x0400234A RID: 9034
		SFX_VictoryScreen_Doors,
		// Token: 0x0400234B RID: 9035
		SFX_UI_PowerUpResults_Countdown = 44150,
		// Token: 0x0400234C RID: 9036
		SFX_UI_PowerUpResults_LevelUp,
		// Token: 0x0400234D RID: 9037
		SFX_UI_PowerUpResults_SuccessBanner,
		// Token: 0x0400234E RID: 9038
		DLG_common = 44200,
		// Token: 0x0400234F RID: 9039
		DLG_R2D2_FTE,
		// Token: 0x04002350 RID: 9040
		DLG_Comm_Activate,
		// Token: 0x04002351 RID: 9041
		DLG_Comm_Deactivate,
		// Token: 0x04002352 RID: 9042
		DLG_Comm_Static,
		// Token: 0x04002353 RID: 9043
		SFX_Monster_Wampa_FS = 44300,
		// Token: 0x04002354 RID: 9044
		SFX_Monster_Wampa_Swing_Cast,
		// Token: 0x04002355 RID: 9045
		SFX_Monster_Wampa_Swing_Hit,
		// Token: 0x04002356 RID: 9046
		SFX_Monster_Wampa_Dive,
		// Token: 0x04002357 RID: 9047
		SFX_Monster_Wampa_Death,
		// Token: 0x04002358 RID: 9048
		SFX_Monster_Wampa_Target,
		// Token: 0x04002359 RID: 9049
		SFX_Monster_Wampa_Smash,
		// Token: 0x0400235A RID: 9050
		Ambience_Stop = 44500,
		// Token: 0x0400235B RID: 9051
		Music_Stop,
		// Token: 0x0400235C RID: 9052
		SFX_Stop,
		// Token: 0x0400235D RID: 9053
		UI_Stop,
		// Token: 0x0400235E RID: 9054
		UIMusic_Stop,
		// Token: 0x0400235F RID: 9055
		UI_CrewRun_Stop,
		// Token: 0x04002360 RID: 9056
		FX_Interact_Gacha_Celebrate_Generic,
		// Token: 0x04002361 RID: 9057
		GameState_LevelStart = 44600,
		// Token: 0x04002362 RID: 9058
		GameState_LevelEnd,
		// Token: 0x04002363 RID: 9059
		GameState_ToMainMenu,
		// Token: 0x04002364 RID: 9060
		GameState_ToCharacterSelect,
		// Token: 0x04002365 RID: 9061
		GameState_ToDungeon,
		// Token: 0x04002366 RID: 9062
		GameState_StartDungeonExit,
		// Token: 0x04002367 RID: 9063
		GameState_ToOverworld,
		// Token: 0x04002368 RID: 9064
		GameState_ToGatchaMachine,
		// Token: 0x04002369 RID: 9065
		GameState_ToSpiritRealm,
		// Token: 0x0400236A RID: 9066
		GameState_LoadingScreen,
		// Token: 0x0400236B RID: 9067
		SFX_Ability_ShieldGenerator_Cast = 44800,
		// Token: 0x0400236C RID: 9068
		SFX_Ability_ShieldGenerator_Loop,
		// Token: 0x0400236D RID: 9069
		SFX_Ability_ShieldGenerator_End,
		// Token: 0x0400236E RID: 9070
		SFX_Ability_RocketLauncher_Cast,
		// Token: 0x0400236F RID: 9071
		SFX_Ability_RocketLauncher_Travel,
		// Token: 0x04002370 RID: 9072
		SFX_Ability_RocketLauncher_Hit,
		// Token: 0x04002371 RID: 9073
		SFX_Ability_RocketLauncher_R2_Cast,
		// Token: 0x04002372 RID: 9074
		SFX_Ability_RocketLauncher_R2_Travel,
		// Token: 0x04002373 RID: 9075
		SFX_Ability_RocketLauncher_R2_Hit,
		// Token: 0x04002374 RID: 9076
		SFX_Ability_RocketLauncher_R3_Cast,
		// Token: 0x04002375 RID: 9077
		SFX_Ability_RocketLauncher_R3_Travel,
		// Token: 0x04002376 RID: 9078
		SFX_Ability_RocketLauncher_R3_Hit,
		// Token: 0x04002377 RID: 9079
		SFX_Ability_VFX_Aim_Telegraph,
		// Token: 0x04002378 RID: 9080
		SFX_Ability_VFX_Spiral_Telegraph,
		// Token: 0x04002379 RID: 9081
		SFX_Ability_VFX_EMPGrenade_Projectile,
		// Token: 0x0400237A RID: 9082
		SFX_Ability_VFX_Cadomaccus_Pepperspray_Channel,
		// Token: 0x0400237B RID: 9083
		SFX_Ability_VFX_ForceField_120,
		// Token: 0x0400237C RID: 9084
		SFX_Ability_VFX_Alert_Cast,
		// Token: 0x0400237D RID: 9085
		SFX_Ability_VFX_Diplomat_Decoy_Hologram,
		// Token: 0x0400237E RID: 9086
		SFX_Ability_VFX_Diplomat_Absolve_Channel,
		// Token: 0x0400237F RID: 9087
		SFX_Ability_VFX_Diplomat_Decoy_Hologram_End,
		// Token: 0x04002380 RID: 9088
		SFX_Ability_VFX_Diplomat_Absolve_End,
		// Token: 0x04002381 RID: 9089
		SFX_Ability_VFX_Diplomat_Absolve_Cast,
		// Token: 0x04002382 RID: 9090
		SFX_Ability_VFX_Diplomat_Decoy_Hologram_Cast,
		// Token: 0x04002383 RID: 9091
		SFX_Ability_VFX_Diplomat_Decoy_Hologram_Start,
		// Token: 0x04002384 RID: 9092
		SFX_Ability_VFX_Cloak_Splash,
		// Token: 0x04002385 RID: 9093
		SFX_Ability_VFX_IntDroid_Loop,
		// Token: 0x04002386 RID: 9094
		SFX_Ability_VFX_IntDroid_End,
		// Token: 0x04002387 RID: 9095
		SFX_Ability_DiplomaticProtection_Cast,
		// Token: 0x04002388 RID: 9096
		SFX_Ability_DiplomaticProtection_Loop,
		// Token: 0x04002389 RID: 9097
		SFX_Ability_DiplomaticProtection_Hit,
		// Token: 0x0400238A RID: 9098
		SFX_Ability_CryoGrenade_End,
		// Token: 0x0400238B RID: 9099
		SFX_Ability_IncendiaryGrenade_End,
		// Token: 0x0400238C RID: 9100
		SFX_Ability_MineField_Land,
		// Token: 0x0400238D RID: 9101
		SFX_Ability_DiplomaticProtection_End,
		// Token: 0x0400238E RID: 9102
		SFX_Ability_DirtyTricks_Cast,
		// Token: 0x0400238F RID: 9103
		SFX_Ability_DirtyTricks_Hit,
		// Token: 0x04002390 RID: 9104
		SFX_Ability_Powercell_End2,
		// Token: 0x04002391 RID: 9105
		SFX_Ability_Powercell_End3,
		// Token: 0x04002392 RID: 9106
		SFX_Ability_RingofFire_Cast,
		// Token: 0x04002393 RID: 9107
		SFX_Ability_RingofFire_Travel,
		// Token: 0x04002394 RID: 9108
		SFX_Ability_RingofFire_Hit,
		// Token: 0x04002395 RID: 9109
		SFX_Ability_RingofFire_Loop,
		// Token: 0x04002396 RID: 9110
		SFX_Ability_RingofFire_End,
		// Token: 0x04002397 RID: 9111
		SFX_Ability_FullAuto_Heavy_Cast,
		// Token: 0x04002398 RID: 9112
		SFX_Ability_Lightsaber_Idle,
		// Token: 0x04002399 RID: 9113
		SFX_Ability_FesteringShaman_RockToss_Travel,
		// Token: 0x0400239A RID: 9114
		SFX_Ability_FesteringShaman_RockToss_Hit,
		// Token: 0x0400239B RID: 9115
		SFX_Ability_FesteringShaman_RockToss_Cast,
		// Token: 0x0400239C RID: 9116
		SFX_Ability_FesteringShaman_RockToss_AOE,
		// Token: 0x0400239D RID: 9117
		SFX_Ability_FesteringShaman_Enrage_Cast,
		// Token: 0x0400239E RID: 9118
		SFX_Ability_FesteringShaman_Enrage_Loop,
		// Token: 0x0400239F RID: 9119
		SFX_Ability_FesteringShaman_Enrage_Hit,
		// Token: 0x040023A0 RID: 9120
		SFX_Ability_FesteringShaman_Enrage_End,
		// Token: 0x040023A1 RID: 9121
		SFX_Ability_FesteringShaman_Slash_Loop,
		// Token: 0x040023A2 RID: 9122
		SFX_Ability_FesteringShaman_Slash_Cast,
		// Token: 0x040023A3 RID: 9123
		SFX_Ability_FesteringShaman_Slash_Impact,
		// Token: 0x040023A4 RID: 9124
		SFX_Ability_Teleport1_Cast,
		// Token: 0x040023A5 RID: 9125
		SFX_Ability_Teleport1_Hit,
		// Token: 0x040023A6 RID: 9126
		SFX_Ability_Teleport1_Loop,
		// Token: 0x040023A7 RID: 9127
		SFX_Ability_Teleport1_End,
		// Token: 0x040023A8 RID: 9128
		SFX_Ability_Teleport2_Cast,
		// Token: 0x040023A9 RID: 9129
		SFX_Ability_Teleport2_Hit,
		// Token: 0x040023AA RID: 9130
		SFX_Ability_Teleport2_Loop,
		// Token: 0x040023AB RID: 9131
		SFX_Ability_Teleport2_End,
		// Token: 0x040023AC RID: 9132
		SFX_Ability_ThrowingDaggers_Cast,
		// Token: 0x040023AD RID: 9133
		SFX_Ability_ThrowingDaggers_Travel,
		// Token: 0x040023AE RID: 9134
		SFX_Ability_ThrowingDaggers_Hit,
		// Token: 0x040023AF RID: 9135
		SFX_Ability_DeathStickCharge_Cast,
		// Token: 0x040023B0 RID: 9136
		SFX_Ability_DeathStickCharge_Travel,
		// Token: 0x040023B1 RID: 9137
		SFX_Ability_DeathStickCharge_Hit,
		// Token: 0x040023B2 RID: 9138
		SFX_Ability_CloudMinds_Cast,
		// Token: 0x040023B3 RID: 9139
		SFX_Ability_CloudMinds_Hit,
		// Token: 0x040023B4 RID: 9140
		SFX_Ability_DeceptiveLeap_Prepare,
		// Token: 0x040023B5 RID: 9141
		SFX_Ability_DeceptiveLeap_Cast,
		// Token: 0x040023B6 RID: 9142
		SFX_Ability_DeceptiveLeap_Loop,
		// Token: 0x040023B7 RID: 9143
		SFX_Ability_DeceptiveLeap_End,
		// Token: 0x040023B8 RID: 9144
		SFX_Ability_WhirlingStrikes_Cast,
		// Token: 0x040023B9 RID: 9145
		SFX_Ability_WhirlingStrikes_Loop,
		// Token: 0x040023BA RID: 9146
		SFX_Ability_WhirlingStrikes_Hit,
		// Token: 0x040023BB RID: 9147
		SFX_Ability_ForcePull_Cast,
		// Token: 0x040023BC RID: 9148
		SFX_Ability_ForcePull_Loop,
		// Token: 0x040023BD RID: 9149
		SFX_Ability_ForcePull_End,
		// Token: 0x040023BE RID: 9150
		SFX_Ability_ForceHeal_Cast,
		// Token: 0x040023BF RID: 9151
		SFX_Ability_ForceHeal_Hit,
		// Token: 0x040023C0 RID: 9152
		SFX_Ability_MaliciousFury_Cast,
		// Token: 0x040023C1 RID: 9153
		SFX_Ability_MaliciousFury_Loop,
		// Token: 0x040023C2 RID: 9154
		SFX_Ability_MaliciousFury_Hit,
		// Token: 0x040023C3 RID: 9155
		SFX_Ability_MaliciousFury_End,
		// Token: 0x040023C4 RID: 9156
		SFX_Ability_Lightsaber_Cast4,
		// Token: 0x040023C5 RID: 9157
		SFX_Ability_Lightsaber_Cast5,
		// Token: 0x040023C6 RID: 9158
		SFX_Ability_Lightsaber_Activate,
		// Token: 0x040023C7 RID: 9159
		SFX_Ability_Lightsaber_Deactivate,
		// Token: 0x040023C8 RID: 9160
		SFX_Ability_DebrisBarrier_Cast,
		// Token: 0x040023C9 RID: 9161
		SFX_Ability_DebrisBarrier_Travel,
		// Token: 0x040023CA RID: 9162
		SFX_Ability_DebrisBarrier_Loop,
		// Token: 0x040023CB RID: 9163
		SFX_Ability_DebrisBarrier_Hit,
		// Token: 0x040023CC RID: 9164
		SFX_Ability_DebrisBarrier_End,
		// Token: 0x040023CD RID: 9165
		SFX_Ability_DebrisBarrier_R2_Cast,
		// Token: 0x040023CE RID: 9166
		SFX_Ability_DebrisBarrier_R2_Travel,
		// Token: 0x040023CF RID: 9167
		SFX_Ability_DebrisBarrier_R2_Loop,
		// Token: 0x040023D0 RID: 9168
		SFX_Ability_DebrisBarrier_R2_Hit,
		// Token: 0x040023D1 RID: 9169
		SFX_Ability_DebrisBarrier_R2_End,
		// Token: 0x040023D2 RID: 9170
		SFX_Ability_DebrisBarrier_R3_Cast,
		// Token: 0x040023D3 RID: 9171
		SFX_Ability_DebrisBarrier_R3_Travel,
		// Token: 0x040023D4 RID: 9172
		SFX_Ability_DebrisBarrier_R3_Loop,
		// Token: 0x040023D5 RID: 9173
		SFX_Ability_DebrisBarrier_R3_Hit,
		// Token: 0x040023D6 RID: 9174
		SFX_Ability_DebrisBarrier_R3_End,
		// Token: 0x040023D7 RID: 9175
		SFX_Ability_Shockwave_Cast,
		// Token: 0x040023D8 RID: 9176
		SFX_Ability_Shockwave_Travel,
		// Token: 0x040023D9 RID: 9177
		SFX_Ability_Shockwave_Loop,
		// Token: 0x040023DA RID: 9178
		SFX_Ability_Shockwave_Hit,
		// Token: 0x040023DB RID: 9179
		SFX_Ability_Shockwave_End,
		// Token: 0x040023DC RID: 9180
		SFX_Ability_Shockwave_R2_Cast,
		// Token: 0x040023DD RID: 9181
		SFX_Ability_Shockwave_R2_Travel,
		// Token: 0x040023DE RID: 9182
		SFX_Ability_Shockwave_R2_Loop,
		// Token: 0x040023DF RID: 9183
		SFX_Ability_Shockwave_R2_Hit,
		// Token: 0x040023E0 RID: 9184
		SFX_Ability_Shockwave_R2_End,
		// Token: 0x040023E1 RID: 9185
		SFX_Ability_Shockwave_R3_Cast,
		// Token: 0x040023E2 RID: 9186
		SFX_Ability_Shockwave_R3_Travel,
		// Token: 0x040023E3 RID: 9187
		SFX_Ability_Shockwave_R3_Loop,
		// Token: 0x040023E4 RID: 9188
		SFX_Ability_Shockwave_R3_Hit,
		// Token: 0x040023E5 RID: 9189
		SFX_Ability_Shockwave_R3_End,
		// Token: 0x040023E6 RID: 9190
		SFX_Ability_DisruptionGrenade_Cast,
		// Token: 0x040023E7 RID: 9191
		SFX_Ability_DisruptionGrenade_Travel,
		// Token: 0x040023E8 RID: 9192
		SFX_Ability_DisruptionGrenade_Loop,
		// Token: 0x040023E9 RID: 9193
		SFX_Ability_DisruptionGrenade_Hit,
		// Token: 0x040023EA RID: 9194
		SFX_Ability_DisruptionGrenade_End,
		// Token: 0x040023EB RID: 9195
		SFX_Ability_DisruptionGrenade_R2_Cast,
		// Token: 0x040023EC RID: 9196
		SFX_Ability_DisruptionGrenade_R2_Travel,
		// Token: 0x040023ED RID: 9197
		SFX_Ability_DisruptionGrenade_R2_Loop,
		// Token: 0x040023EE RID: 9198
		SFX_Ability_DisruptionGrenade_R2_Hit,
		// Token: 0x040023EF RID: 9199
		SFX_Ability_DisruptionGrenade_R2_End,
		// Token: 0x040023F0 RID: 9200
		SFX_Ability_DisruptionGrenade_R3_Cast,
		// Token: 0x040023F1 RID: 9201
		SFX_Ability_DisruptionGrenade_R3_Travel,
		// Token: 0x040023F2 RID: 9202
		SFX_Ability_DisruptionGrenade_R3_Loop,
		// Token: 0x040023F3 RID: 9203
		SFX_Ability_DisruptionGrenade_R3_Hit,
		// Token: 0x040023F4 RID: 9204
		SFX_Ability_DisruptionGrenade_R3_End,
		// Token: 0x040023F5 RID: 9205
		SFX_Ability_ForceCharge_Cast,
		// Token: 0x040023F6 RID: 9206
		SFX_Ability_ForceCharge_Travel,
		// Token: 0x040023F7 RID: 9207
		SFX_Ability_ForceCharge_Loop,
		// Token: 0x040023F8 RID: 9208
		SFX_Ability_ForceCharge_Hit,
		// Token: 0x040023F9 RID: 9209
		SFX_Ability_ForceCharge_End,
		// Token: 0x040023FA RID: 9210
		SFX_Ability_ForceCharge_R2_Cast,
		// Token: 0x040023FB RID: 9211
		SFX_Ability_ForceCharge_R2_Travel,
		// Token: 0x040023FC RID: 9212
		SFX_Ability_ForceCharge_R2_Loop,
		// Token: 0x040023FD RID: 9213
		SFX_Ability_ForceCharge_R2_Hit,
		// Token: 0x040023FE RID: 9214
		SFX_Ability_ForceCharge_R2_End,
		// Token: 0x040023FF RID: 9215
		SFX_Ability_ForceCharge_R3_Cast,
		// Token: 0x04002400 RID: 9216
		SFX_Ability_ForceCharge_R3_Travel,
		// Token: 0x04002401 RID: 9217
		SFX_Ability_ForceCharge_R3_Loop,
		// Token: 0x04002402 RID: 9218
		SFX_Ability_ForceCharge_R3_Hit,
		// Token: 0x04002403 RID: 9219
		SFX_Ability_ForceCharge_R3_End,
		// Token: 0x04002404 RID: 9220
		SFX_Ability_ConcentratedStrikes_Cast,
		// Token: 0x04002405 RID: 9221
		SFX_Ability_ConcentratedStrikes_Travel,
		// Token: 0x04002406 RID: 9222
		SFX_Ability_ConcentratedStrikes_Loop,
		// Token: 0x04002407 RID: 9223
		SFX_Ability_ConcentratedStrikes_Hit,
		// Token: 0x04002408 RID: 9224
		SFX_Ability_ConcentratedStrikes_End,
		// Token: 0x04002409 RID: 9225
		SFX_Ability_ConcentratedStrikes_R2_Cast,
		// Token: 0x0400240A RID: 9226
		SFX_Ability_ConcentratedStrikes_R2_Travel,
		// Token: 0x0400240B RID: 9227
		SFX_Ability_ConcentratedStrikes_R2_Loop,
		// Token: 0x0400240C RID: 9228
		SFX_Ability_ConcentratedStrikes_R2_Hit,
		// Token: 0x0400240D RID: 9229
		SFX_Ability_ConcentratedStrikes_R2_End,
		// Token: 0x0400240E RID: 9230
		SFX_Ability_ConcentratedStrikes_R3_Cast,
		// Token: 0x0400240F RID: 9231
		SFX_Ability_ConcentratedStrikes_R3_Travel,
		// Token: 0x04002410 RID: 9232
		SFX_Ability_ConcentratedStrikes_R3_Loop,
		// Token: 0x04002411 RID: 9233
		SFX_Ability_ConcentratedStrikes_R3_Hit,
		// Token: 0x04002412 RID: 9234
		SFX_Ability_ConcentratedStrikes_R3_End,
		// Token: 0x04002413 RID: 9235
		SFX_Ability_ForceLeap_Cast,
		// Token: 0x04002414 RID: 9236
		SFX_Ability_ForceLeap_Travel,
		// Token: 0x04002415 RID: 9237
		SFX_Ability_ForceLeap_Loop,
		// Token: 0x04002416 RID: 9238
		SFX_Ability_ForceLeap_Hit,
		// Token: 0x04002417 RID: 9239
		SFX_Ability_ForceLeap_End,
		// Token: 0x04002418 RID: 9240
		SFX_Ability_ForceLeap_R2_Cast,
		// Token: 0x04002419 RID: 9241
		SFX_Ability_ForceLeap_R2_Travel,
		// Token: 0x0400241A RID: 9242
		SFX_Ability_ForceLeap_R2_Loop,
		// Token: 0x0400241B RID: 9243
		SFX_Ability_ForceLeap_R2_Hit,
		// Token: 0x0400241C RID: 9244
		SFX_Ability_ForceLeap_R2_End,
		// Token: 0x0400241D RID: 9245
		SFX_Ability_ForceLeap_R3_Cast,
		// Token: 0x0400241E RID: 9246
		SFX_Ability_ForceLeap_R3_Travel,
		// Token: 0x0400241F RID: 9247
		SFX_Ability_ForceLeap_R3_Loop,
		// Token: 0x04002420 RID: 9248
		SFX_Ability_ForceLeap_R3_Hit,
		// Token: 0x04002421 RID: 9249
		SFX_Ability_ForceLeap_R3_End,
		// Token: 0x04002422 RID: 9250
		SFX_Ability_Whirlwind_Cast,
		// Token: 0x04002423 RID: 9251
		SFX_Ability_Whirlwind_Travel,
		// Token: 0x04002424 RID: 9252
		SFX_Ability_Whirlwind_Loop,
		// Token: 0x04002425 RID: 9253
		SFX_Ability_Whirlwind_Hit,
		// Token: 0x04002426 RID: 9254
		SFX_Ability_Whirlwind_End,
		// Token: 0x04002427 RID: 9255
		SFX_Ability_Whirlwind_R2_Cast,
		// Token: 0x04002428 RID: 9256
		SFX_Ability_Whirlwind_R2_Travel,
		// Token: 0x04002429 RID: 9257
		SFX_Ability_Whirlwind_R2_Loop,
		// Token: 0x0400242A RID: 9258
		SFX_Ability_Whirlwind_R2_Hit,
		// Token: 0x0400242B RID: 9259
		SFX_Ability_Whirlwind_R2_End,
		// Token: 0x0400242C RID: 9260
		SFX_Ability_Whirlwind_R3_Cast,
		// Token: 0x0400242D RID: 9261
		SFX_Ability_Whirlwind_R3_Travel,
		// Token: 0x0400242E RID: 9262
		SFX_Ability_Whirlwind_R3_Loop,
		// Token: 0x0400242F RID: 9263
		SFX_Ability_Whirlwind_R3_Hit,
		// Token: 0x04002430 RID: 9264
		SFX_Ability_Whirlwind_R3_End,
		// Token: 0x04002431 RID: 9265
		SFX_Ability_DarkPoison_Cast,
		// Token: 0x04002432 RID: 9266
		SFX_Ability_DarkPoison_Travel,
		// Token: 0x04002433 RID: 9267
		SFX_Ability_DarkPoison_Loop,
		// Token: 0x04002434 RID: 9268
		SFX_Ability_DarkPoison_Hit,
		// Token: 0x04002435 RID: 9269
		SFX_Ability_DarkPoison_End,
		// Token: 0x04002436 RID: 9270
		SFX_Ability_DarkPoison_R2_Cast,
		// Token: 0x04002437 RID: 9271
		SFX_Ability_DarkPoison_R2_Travel,
		// Token: 0x04002438 RID: 9272
		SFX_Ability_DarkPoison_R2_Loop,
		// Token: 0x04002439 RID: 9273
		SFX_Ability_DarkPoison_R2_Hit,
		// Token: 0x0400243A RID: 9274
		SFX_Ability_DarkPoison_R2_End,
		// Token: 0x0400243B RID: 9275
		SFX_Ability_DarkPoison_R3_Cast,
		// Token: 0x0400243C RID: 9276
		SFX_Ability_DarkPoison_R3_Travel,
		// Token: 0x0400243D RID: 9277
		SFX_Ability_DarkPoison_R3_Loop,
		// Token: 0x0400243E RID: 9278
		SFX_Ability_DarkPoison_R3_Hit,
		// Token: 0x0400243F RID: 9279
		SFX_Ability_DarkPoison_R3_End,
		// Token: 0x04002440 RID: 9280
		SFX_Ability_EnergyTheft_Cast,
		// Token: 0x04002441 RID: 9281
		SFX_Ability_EnergyTheft_Travel,
		// Token: 0x04002442 RID: 9282
		SFX_Ability_EnergyTheft_Loop,
		// Token: 0x04002443 RID: 9283
		SFX_Ability_EnergyTheft_Hit,
		// Token: 0x04002444 RID: 9284
		SFX_Ability_EnergyTheft_End,
		// Token: 0x04002445 RID: 9285
		SFX_Ability_EnergyTheft_R2_Cast,
		// Token: 0x04002446 RID: 9286
		SFX_Ability_EnergyTheft_R2_Travel,
		// Token: 0x04002447 RID: 9287
		SFX_Ability_EnergyTheft_R2_Loop,
		// Token: 0x04002448 RID: 9288
		SFX_Ability_EnergyTheft_R2_Hit,
		// Token: 0x04002449 RID: 9289
		SFX_Ability_EnergyTheft_R2_End,
		// Token: 0x0400244A RID: 9290
		SFX_Ability_EnergyTheft_R3_Cast,
		// Token: 0x0400244B RID: 9291
		SFX_Ability_EnergyTheft_R3_Travel,
		// Token: 0x0400244C RID: 9292
		SFX_Ability_EnergyTheft_R3_Loop,
		// Token: 0x0400244D RID: 9293
		SFX_Ability_EnergyTheft_R3_Hit,
		// Token: 0x0400244E RID: 9294
		SFX_Ability_EnergyTheft_R3_End,
		// Token: 0x0400244F RID: 9295
		SFX_Ability_VortexLeap_Cast,
		// Token: 0x04002450 RID: 9296
		SFX_Ability_VortexLeap_Travel,
		// Token: 0x04002451 RID: 9297
		SFX_Ability_VortexLeap_Loop,
		// Token: 0x04002452 RID: 9298
		SFX_Ability_VortexLeap_Hit,
		// Token: 0x04002453 RID: 9299
		SFX_Ability_VortexLeap_End,
		// Token: 0x04002454 RID: 9300
		SFX_Ability_VortexLeap_R2_Cast,
		// Token: 0x04002455 RID: 9301
		SFX_Ability_VortexLeap_R2_Travel,
		// Token: 0x04002456 RID: 9302
		SFX_Ability_VortexLeap_R2_Loop,
		// Token: 0x04002457 RID: 9303
		SFX_Ability_VortexLeap_R2_Hit,
		// Token: 0x04002458 RID: 9304
		SFX_Ability_VortexLeap_R2_End,
		// Token: 0x04002459 RID: 9305
		SFX_Ability_VortexLeap_R3_Cast,
		// Token: 0x0400245A RID: 9306
		SFX_Ability_VortexLeap_R3_Travel,
		// Token: 0x0400245B RID: 9307
		SFX_Ability_VortexLeap_R3_Loop,
		// Token: 0x0400245C RID: 9308
		SFX_Ability_VortexLeap_R3_Hit,
		// Token: 0x0400245D RID: 9309
		SFX_Ability_VortexLeap_R3_End,
		// Token: 0x0400245E RID: 9310
		SFX_Ability_SwampLightning_Cast,
		// Token: 0x0400245F RID: 9311
		SFX_Ability_SwampLightning_Travel,
		// Token: 0x04002460 RID: 9312
		SFX_Ability_SwampLightning_Loop,
		// Token: 0x04002461 RID: 9313
		SFX_Ability_SwampLightning_Hit,
		// Token: 0x04002462 RID: 9314
		SFX_Ability_SwampLightning_End,
		// Token: 0x04002463 RID: 9315
		SFX_Ability_SwampLightning_R2_Cast,
		// Token: 0x04002464 RID: 9316
		SFX_Ability_SwampLightning_R2_Travel,
		// Token: 0x04002465 RID: 9317
		SFX_Ability_SwampLightning_R2_Loop,
		// Token: 0x04002466 RID: 9318
		SFX_Ability_SwampLightning_R2_Hit,
		// Token: 0x04002467 RID: 9319
		SFX_Ability_SwampLightning_R2_End,
		// Token: 0x04002468 RID: 9320
		SFX_Ability_SwampLightning_R3_Cast,
		// Token: 0x04002469 RID: 9321
		SFX_Ability_SwampLightning_R3_Travel,
		// Token: 0x0400246A RID: 9322
		SFX_Ability_SwampLightning_R3_Loop,
		// Token: 0x0400246B RID: 9323
		SFX_Ability_SwampLightning_R3_Hit,
		// Token: 0x0400246C RID: 9324
		SFX_Ability_SwampLightning_R3_End,
		// Token: 0x0400246D RID: 9325
		SFX_Ability_LightningStorm_Cast,
		// Token: 0x0400246E RID: 9326
		SFX_Ability_LightningStorm_Travel,
		// Token: 0x0400246F RID: 9327
		SFX_Ability_LightningStorm_Loop,
		// Token: 0x04002470 RID: 9328
		SFX_Ability_LightningStorm_Hit,
		// Token: 0x04002471 RID: 9329
		SFX_Ability_LightningStorm_End,
		// Token: 0x04002472 RID: 9330
		SFX_Ability_LightningStorm_R2_Cast,
		// Token: 0x04002473 RID: 9331
		SFX_Ability_LightningStorm_R2_Travel,
		// Token: 0x04002474 RID: 9332
		SFX_Ability_LightningStorm_R2_Loop,
		// Token: 0x04002475 RID: 9333
		SFX_Ability_LightningStorm_R2_Hit,
		// Token: 0x04002476 RID: 9334
		SFX_Ability_LightningStorm_R2_End,
		// Token: 0x04002477 RID: 9335
		SFX_Ability_LightningStorm_R3_Cast,
		// Token: 0x04002478 RID: 9336
		SFX_Ability_LightningStorm_R3_Travel,
		// Token: 0x04002479 RID: 9337
		SFX_Ability_LightningStorm_R3_Loop,
		// Token: 0x0400247A RID: 9338
		SFX_Ability_LightningStorm_R3_Hit,
		// Token: 0x0400247B RID: 9339
		SFX_Ability_LightningStorm_R3_End,
		// Token: 0x0400247C RID: 9340
		SFX_Ability_LightsaberThrow_Cast,
		// Token: 0x0400247D RID: 9341
		SFX_Ability_LightsaberThrow_Travel,
		// Token: 0x0400247E RID: 9342
		SFX_Ability_LightsaberThrow_Loop,
		// Token: 0x0400247F RID: 9343
		SFX_Ability_LightsaberThrow_Hit,
		// Token: 0x04002480 RID: 9344
		SFX_Ability_LightsaberThrow_End,
		// Token: 0x04002481 RID: 9345
		SFX_Ability_LightsaberThrow_R2_Cast,
		// Token: 0x04002482 RID: 9346
		SFX_Ability_LightsaberThrow_R2_Travel,
		// Token: 0x04002483 RID: 9347
		SFX_Ability_LightsaberThrow_R2_Loop,
		// Token: 0x04002484 RID: 9348
		SFX_Ability_LightsaberThrow_R2_Hit,
		// Token: 0x04002485 RID: 9349
		SFX_Ability_LightsaberThrow_R2_End,
		// Token: 0x04002486 RID: 9350
		SFX_Ability_LightsaberThrow_R3_Cast,
		// Token: 0x04002487 RID: 9351
		SFX_Ability_LightsaberThrow_R3_Travel,
		// Token: 0x04002488 RID: 9352
		SFX_Ability_LightsaberThrow_R3_Loop,
		// Token: 0x04002489 RID: 9353
		SFX_Ability_LightsaberThrow_R3_Hit,
		// Token: 0x0400248A RID: 9354
		SFX_Ability_LightsaberThrow_R3_End,
		// Token: 0x0400248B RID: 9355
		SFX_Ability_ConcentratedStrikes_Swipe_1,
		// Token: 0x0400248C RID: 9356
		SFX_Ability_ConcentratedStrikes_Swipe_2,
		// Token: 0x0400248D RID: 9357
		SFX_Ability_ConcentratedStrikes_Swipe_3,
		// Token: 0x0400248E RID: 9358
		SFX_Ability_ConcentratedStrikes_Swipe_4,
		// Token: 0x0400248F RID: 9359
		SFX_Ability_ConcentratedStrikes_Swipe_5,
		// Token: 0x04002490 RID: 9360
		SFX_Ability_ShieldCheck_Cast,
		// Token: 0x04002491 RID: 9361
		SFX_Ability_ShieldCheck_Loop,
		// Token: 0x04002492 RID: 9362
		SFX_Ability_ShieldCheck_End,
		// Token: 0x04002493 RID: 9363
		SFX_Ability_PersonalCloak_Loop,
		// Token: 0x04002494 RID: 9364
		SFX_Ability_FireMissiles_Toxic_Cast,
		// Token: 0x04002495 RID: 9365
		SFX_Ability_FireMissiles_Toxic_Travel,
		// Token: 0x04002496 RID: 9366
		SFX_Ability_FireMissiles_Toxic_End,
		// Token: 0x04002497 RID: 9367
		SFX_Ability_AA_Kick,
		// Token: 0x04002498 RID: 9368
		SFX_Ability_DroidekaCharge_Cast,
		// Token: 0x04002499 RID: 9369
		SFX_Ability_DroidekaCharge_Travel,
		// Token: 0x0400249A RID: 9370
		SFX_Ability_DroidekaCharge_Hit,
		// Token: 0x0400249B RID: 9371
		SFX_Character_Humanoid_Interact_Keypad = 50000,
		// Token: 0x0400249C RID: 9372
		SFX_Character_Humanoid_Interact_Button,
		// Token: 0x0400249D RID: 9373
		SFX_Character_Humanoid_Interact_Self,
		// Token: 0x0400249E RID: 9374
		SFX_Character_Humanoid_Foley_Short_Soft,
		// Token: 0x0400249F RID: 9375
		SFX_Character_Humanoid_Foley_Short_Hard,
		// Token: 0x040024A0 RID: 9376
		SFX_Character_Humanoid_Foley_Medium,
		// Token: 0x040024A1 RID: 9377
		SFX_Character_Humanoid_Foley_Long,
		// Token: 0x040024A2 RID: 9378
		SFX_Character_Humanoid_Pistol_Draw,
		// Token: 0x040024A3 RID: 9379
		SFX_Character_Humanoid_Pistol_Twirl,
		// Token: 0x040024A4 RID: 9380
		SFX_Character_Humanoid_Pistol_Toss,
		// Token: 0x040024A5 RID: 9381
		SFX_Character_Humanoid_Pistol_Catch,
		// Token: 0x040024A6 RID: 9382
		SFX_Character_Humanoid_Pistol_Handle,
		// Token: 0x040024A7 RID: 9383
		SFX_Character_Humanoid_Pistol_Holster,
		// Token: 0x040024A8 RID: 9384
		SFX_Character_Humanoid_Pistol_HitGround_1,
		// Token: 0x040024A9 RID: 9385
		SFX_Character_Humanoid_Pistol_HitGround_2,
		// Token: 0x040024AA RID: 9386
		SFX_Character_Humanoid_Melee_Draw,
		// Token: 0x040024AB RID: 9387
		SFX_Character_Humanoid_Melee_Twirl,
		// Token: 0x040024AC RID: 9388
		SFX_Character_Humanoid_Melee_Toss,
		// Token: 0x040024AD RID: 9389
		SFX_Character_Humanoid_Melee_Handle,
		// Token: 0x040024AE RID: 9390
		SFX_Character_Humanoid_Melee_Swipe,
		// Token: 0x040024AF RID: 9391
		SFX_Character_Humanoid_Melee_Holster,
		// Token: 0x040024B0 RID: 9392
		SFX_Character_Humanoid_Melee_HitGround_1,
		// Token: 0x040024B1 RID: 9393
		SFX_Character_Humanoid_Melee_HitGround_2,
		// Token: 0x040024B2 RID: 9394
		SFX_Character_Humanoid_Rifle_Draw,
		// Token: 0x040024B3 RID: 9395
		SFX_Character_Humanoid_Rifle_Twirl,
		// Token: 0x040024B4 RID: 9396
		SFX_Character_Humanoid_Rifle_Toss,
		// Token: 0x040024B5 RID: 9397
		SFX_Character_Humanoid_Rifle_Catch,
		// Token: 0x040024B6 RID: 9398
		SFX_Character_Humanoid_Rifle_Handle,
		// Token: 0x040024B7 RID: 9399
		SFX_Character_Humanoid_Rifle_Holster,
		// Token: 0x040024B8 RID: 9400
		SFX_Character_Humanoid_Rifle_HitGround_1,
		// Token: 0x040024B9 RID: 9401
		SFX_Character_Humanoid_Rifle_HitGround_2,
		// Token: 0x040024BA RID: 9402
		SFX_Character_Humanoid_Heavy_Draw,
		// Token: 0x040024BB RID: 9403
		SFX_Character_Humanoid_Heavy_Twirl,
		// Token: 0x040024BC RID: 9404
		SFX_Character_Humanoid_Heavy_Toss,
		// Token: 0x040024BD RID: 9405
		SFX_Character_Humanoid_Heavy_Catch,
		// Token: 0x040024BE RID: 9406
		SFX_Character_Humanoid_Heavy_Handle,
		// Token: 0x040024BF RID: 9407
		SFX_Character_Humanoid_Heavy_Holster,
		// Token: 0x040024C0 RID: 9408
		SFX_Character_Humanoid_Heavy_HitGround_1,
		// Token: 0x040024C1 RID: 9409
		SFX_Character_Humanoid_Heavy_HitGround_2,
		// Token: 0x040024C2 RID: 9410
		SFX_Character_Humanoid_Lightsaber_Draw,
		// Token: 0x040024C3 RID: 9411
		SFX_Character_Humanoid_Lightsaber_Twirl,
		// Token: 0x040024C4 RID: 9412
		SFX_Character_Humanoid_Lightsaber_Toss,
		// Token: 0x040024C5 RID: 9413
		SFX_Character_Humanoid_Lightsaber_Handle,
		// Token: 0x040024C6 RID: 9414
		SFX_Character_Humanoid_Lightsaber_Swipe,
		// Token: 0x040024C7 RID: 9415
		SFX_Character_Humanoid_Lightsaber_Holster,
		// Token: 0x040024C8 RID: 9416
		SFX_Character_Humanoid_Lightsaber_HitGround_1,
		// Token: 0x040024C9 RID: 9417
		SFX_Character_Humanoid_Lightsaber_HitGround_2,
		// Token: 0x040024CA RID: 9418
		SFX_Character_Humanoid_BodyHit_Light,
		// Token: 0x040024CB RID: 9419
		SFX_Character_Humanoid_BodyHit_Heavy,
		// Token: 0x040024CC RID: 9420
		SFX_Character_Humanoid_Revive_Hand,
		// Token: 0x040024CD RID: 9421
		SFX_Character_Humanoid_Revive_Foot,
		// Token: 0x040024CE RID: 9422
		SFX_Character_InterrogatorDroid_BodyHit_Light,
		// Token: 0x040024CF RID: 9423
		SFX_Character_InterrogatorDroid_BodyHit_Heavy,
		// Token: 0x040024D0 RID: 9424
		SFX_Character_Gundark_BodyHit_Light,
		// Token: 0x040024D1 RID: 9425
		SFX_Character_Gundark_BodyHit_Heavy,
		// Token: 0x040024D2 RID: 9426
		SFX_Character_AkkDog_BodyHit_Light,
		// Token: 0x040024D3 RID: 9427
		SFX_Character_AkkDog_BodyHit_Heavy,
		// Token: 0x040024D4 RID: 9428
		SFX_Character_Wampa_BodyHit_Light,
		// Token: 0x040024D5 RID: 9429
		SFX_Character_Wampa_BodyHit_Heavy,
		// Token: 0x040024D6 RID: 9430
		SFX_Character_Wampa_GrabBoulder,
		// Token: 0x040024D7 RID: 9431
		SFX_Character_Wookie_BodyHit_Light,
		// Token: 0x040024D8 RID: 9432
		SFX_Character_Wookie_BodyHit_Heavy,
		// Token: 0x040024D9 RID: 9433
		SFX_Character_Humanoid_Human_Select,
		// Token: 0x040024DA RID: 9434
		SFX_Cine_FTE02_Mine,
		// Token: 0x040024DB RID: 9435
		SFX_Cine_Mataou_2_1,
		// Token: 0x040024DC RID: 9436
		SFX_Cine_Mataou_2_2,
		// Token: 0x040024DD RID: 9437
		SFX_Character_Nexu_Attack,
		// Token: 0x040024DE RID: 9438
		SFX_Character_Nexu_Taunt,
		// Token: 0x040024DF RID: 9439
		SFX_Character_Nexu_Death,
		// Token: 0x040024E0 RID: 9440
		SFX_Character_Nexu_Exert,
		// Token: 0x040024E1 RID: 9441
		SFX_Character_Nexu_Damage
	}

	// Token: 0x0200042F RID: 1071
	public enum eDialogueEvent
	{
		// Token: 0x040024E3 RID: 9443
		None,
		// Token: 0x040024E4 RID: 9444
		DLG_Barb_A1_Q1_010_F = 1000,
		// Token: 0x040024E5 RID: 9445
		DLG_Barb_A1_Q1_020_F,
		// Token: 0x040024E6 RID: 9446
		DLG_Barb_A1_Q1_030_F,
		// Token: 0x040024E7 RID: 9447
		DLG_Barb_A1_Q1_040_F,
		// Token: 0x040024E8 RID: 9448
		DLG_Barb_A1_Q1_050_F,
		// Token: 0x040024E9 RID: 9449
		DLG_Barb_A1_Q1_060_F,
		// Token: 0x040024EA RID: 9450
		DLG_Barb_A1_Q1_070_F,
		// Token: 0x040024EB RID: 9451
		DLG_Barb_A1_Q1_080_F,
		// Token: 0x040024EC RID: 9452
		DLG_Barb_A1_Q1_090_F,
		// Token: 0x040024ED RID: 9453
		DLG_Barb_A1_Q1_100_F,
		// Token: 0x040024EE RID: 9454
		DLG_Barb_A1_Q1_110_F,
		// Token: 0x040024EF RID: 9455
		DLG_Barb_A1_Q1_120_F,
		// Token: 0x040024F0 RID: 9456
		DLG_Barb_A1_Q1_130_F,
		// Token: 0x040024F1 RID: 9457
		DLG_Barb_A1_Q1_140_F,
		// Token: 0x040024F2 RID: 9458
		DLG_Barb_A1_Q1_150_F,
		// Token: 0x040024F3 RID: 9459
		DLG_Barb_A1_Q1_160_F,
		// Token: 0x040024F4 RID: 9460
		DLG_Barb_A1_Q1_170_F,
		// Token: 0x040024F5 RID: 9461
		DLG_Barb_A1_Q1_180_F,
		// Token: 0x040024F6 RID: 9462
		DLG_Barb_A1_Q1_190_F,
		// Token: 0x040024F7 RID: 9463
		DLG_Barb_A1_Q2_010_F,
		// Token: 0x040024F8 RID: 9464
		DLG_Barb_A1_Q2_020_F,
		// Token: 0x040024F9 RID: 9465
		DLG_Barb_A1_Q2_030_F,
		// Token: 0x040024FA RID: 9466
		DLG_Barb_A1_Q2_040_F,
		// Token: 0x040024FB RID: 9467
		DLG_Barb_A1_Q2_050_F,
		// Token: 0x040024FC RID: 9468
		DLG_Barb_A1_Q2_060_F,
		// Token: 0x040024FD RID: 9469
		DLG_Barb_A1_Q2_070_F,
		// Token: 0x040024FE RID: 9470
		DLG_Barb_A1_Q2_080_F,
		// Token: 0x040024FF RID: 9471
		DLG_Barb_A1_Q2_090_F,
		// Token: 0x04002500 RID: 9472
		DLG_Barb_A1_Q2_100_F,
		// Token: 0x04002501 RID: 9473
		DLG_Barb_A1_Q2_110_F,
		// Token: 0x04002502 RID: 9474
		DLG_Barb_A1_Q2_120_F,
		// Token: 0x04002503 RID: 9475
		DLG_Barb_A1_Q2_130_F,
		// Token: 0x04002504 RID: 9476
		DLG_Barb_A1_Q3_010_F,
		// Token: 0x04002505 RID: 9477
		DLG_Barb_A1_Q3_020_F,
		// Token: 0x04002506 RID: 9478
		DLG_Barb_A1_Q3_030_F,
		// Token: 0x04002507 RID: 9479
		DLG_Barb_A1_Q1_200_F,
		// Token: 0x04002508 RID: 9480
		DLG_Barb_A1_Q3_040_F,
		// Token: 0x04002509 RID: 9481
		DLG_Barb_A1_Q3_050_F,
		// Token: 0x0400250A RID: 9482
		DLG_Barb_A1_Q3_060_F,
		// Token: 0x0400250B RID: 9483
		DLG_Barb_A1_Q3_070_F,
		// Token: 0x0400250C RID: 9484
		DLG_Barb_A1_Q3_080_F,
		// Token: 0x0400250D RID: 9485
		DLG_Barb_A1_Q3_090_F,
		// Token: 0x0400250E RID: 9486
		DLG_Barb_A1_Q3_100_F,
		// Token: 0x0400250F RID: 9487
		DLG_Barb_A1_Q3_110_F,
		// Token: 0x04002510 RID: 9488
		DLG_Mysterious_FP_000,
		// Token: 0x04002511 RID: 9489
		DLG_Mysterious_FP_001,
		// Token: 0x04002512 RID: 9490
		DLG_Mysterious_FP_002,
		// Token: 0x04002513 RID: 9491
		DLG_Mysterious_FP_003,
		// Token: 0x04002514 RID: 9492
		DLG_Mysterious_FP_004,
		// Token: 0x04002515 RID: 9493
		DLG_Mysterious_FP_005,
		// Token: 0x04002516 RID: 9494
		DLG_Mysterious_FP_006,
		// Token: 0x04002517 RID: 9495
		DLG_Mysterious_FP_007,
		// Token: 0x04002518 RID: 9496
		DLG_Mysterious_FP_008,
		// Token: 0x04002519 RID: 9497
		DLG_Mysterious_FP_009,
		// Token: 0x0400251A RID: 9498
		DLG_Mysterious_FP_010,
		// Token: 0x0400251B RID: 9499
		DLG_Mysterious_FP_011,
		// Token: 0x0400251C RID: 9500
		DLG_Mysterious_FP_012,
		// Token: 0x0400251D RID: 9501
		DLG_Mysterious_FP_013,
		// Token: 0x0400251E RID: 9502
		DLG_Mysterious_FP_014,
		// Token: 0x0400251F RID: 9503
		DLG_Mysterious_FP_015,
		// Token: 0x04002520 RID: 9504
		DLG_Mysterious_FP_016,
		// Token: 0x04002521 RID: 9505
		DLG_Mysterious_FP_017,
		// Token: 0x04002522 RID: 9506
		DLG_Mysterious_FP_018,
		// Token: 0x04002523 RID: 9507
		DLG_Mysterious_FP_019,
		// Token: 0x04002524 RID: 9508
		DLG_Mysterious_FP_020,
		// Token: 0x04002525 RID: 9509
		DLG_Mysterious_FP_021,
		// Token: 0x04002526 RID: 9510
		DLG_Mysterious_FP_022,
		// Token: 0x04002527 RID: 9511
		DLG_Mysterious_FP_023,
		// Token: 0x04002528 RID: 9512
		DLG_Mysterious_FP_024,
		// Token: 0x04002529 RID: 9513
		DLG_Mysterious_FP_025,
		// Token: 0x0400252A RID: 9514
		DLG_Mysterious_FP_026,
		// Token: 0x0400252B RID: 9515
		DLG_Mysterious_FP_027,
		// Token: 0x0400252C RID: 9516
		DLG_Mysterious_FP_028,
		// Token: 0x0400252D RID: 9517
		DLG_Mysterious_FP_029,
		// Token: 0x0400252E RID: 9518
		DLG_Mysterious_FP_030,
		// Token: 0x0400252F RID: 9519
		DLG_Orion_FP_000,
		// Token: 0x04002530 RID: 9520
		DLG_Orion_FP_001,
		// Token: 0x04002531 RID: 9521
		DLG_Orion_FP_002,
		// Token: 0x04002532 RID: 9522
		DLG_Orion_FP_003,
		// Token: 0x04002533 RID: 9523
		DLG_Orion_FP_004,
		// Token: 0x04002534 RID: 9524
		DLG_Orion_FP_005,
		// Token: 0x04002535 RID: 9525
		DLG_Orion_FP_006,
		// Token: 0x04002536 RID: 9526
		DLG_Orion_FP_007,
		// Token: 0x04002537 RID: 9527
		DLG_Orion_FP_008,
		// Token: 0x04002538 RID: 9528
		DLG_Orion_FP_009,
		// Token: 0x04002539 RID: 9529
		DLG_Orion_FP_010,
		// Token: 0x0400253A RID: 9530
		DLG_Adelhard_FP_000,
		// Token: 0x0400253B RID: 9531
		DLG_Adelhard_FP_001,
		// Token: 0x0400253C RID: 9532
		DLG_Adelhard_FP_002,
		// Token: 0x0400253D RID: 9533
		DLG_Adelhard_FP_003,
		// Token: 0x0400253E RID: 9534
		DLG_Adelhard_FP_004,
		// Token: 0x0400253F RID: 9535
		DLG_Adelhard_FP_005,
		// Token: 0x04002540 RID: 9536
		DLG_Adelhard_FP_006,
		// Token: 0x04002541 RID: 9537
		DLG_Adelhard_FP_007,
		// Token: 0x04002542 RID: 9538
		DLG_Adelhard_FP_008,
		// Token: 0x04002543 RID: 9539
		DLG_Adelhard_FP_009,
		// Token: 0x04002544 RID: 9540
		DLG_Adelhard_FP_010,
		// Token: 0x04002545 RID: 9541
		DLG_Bragh_FP_000,
		// Token: 0x04002546 RID: 9542
		DLG_Bragh_FP_001,
		// Token: 0x04002547 RID: 9543
		DLG_Bragh_FP_002,
		// Token: 0x04002548 RID: 9544
		DLG_Bragh_FP_003,
		// Token: 0x04002549 RID: 9545
		DLG_Bragh_FP_004,
		// Token: 0x0400254A RID: 9546
		DLG_Bragh_FP_005,
		// Token: 0x0400254B RID: 9547
		DLG_Bragh_FP_006,
		// Token: 0x0400254C RID: 9548
		DLG_Bragh_FP_007,
		// Token: 0x0400254D RID: 9549
		DLG_Bragh_FP_008,
		// Token: 0x0400254E RID: 9550
		DLG_Bragh_FP_009,
		// Token: 0x0400254F RID: 9551
		DLG_Bragh_FP_010,
		// Token: 0x04002550 RID: 9552
		DLG_Barb_A1_Q1_010_M = 2000,
		// Token: 0x04002551 RID: 9553
		DLG_Barb_A1_Q1_020_M,
		// Token: 0x04002552 RID: 9554
		DLG_Barb_A1_Q1_030_M,
		// Token: 0x04002553 RID: 9555
		DLG_Barb_A1_Q1_040_M,
		// Token: 0x04002554 RID: 9556
		DLG_Barb_A1_Q1_050_M,
		// Token: 0x04002555 RID: 9557
		DLG_Barb_A1_Q1_060_M,
		// Token: 0x04002556 RID: 9558
		DLG_Barb_A1_Q1_070_M,
		// Token: 0x04002557 RID: 9559
		DLG_Barb_A1_Q1_080_M,
		// Token: 0x04002558 RID: 9560
		DLG_Barb_A1_Q1_090_M,
		// Token: 0x04002559 RID: 9561
		DLG_Barb_A1_Q1_100_M,
		// Token: 0x0400255A RID: 9562
		DLG_Barb_A1_Q1_110_M,
		// Token: 0x0400255B RID: 9563
		DLG_Barb_A1_Q1_120_M,
		// Token: 0x0400255C RID: 9564
		DLG_Barb_A1_Q1_130_M,
		// Token: 0x0400255D RID: 9565
		DLG_Barb_A1_Q1_140_M,
		// Token: 0x0400255E RID: 9566
		DLG_Barb_A1_Q1_150_M,
		// Token: 0x0400255F RID: 9567
		DLG_Barb_A1_Q1_160_M,
		// Token: 0x04002560 RID: 9568
		DLG_Barb_A1_Q1_170_M,
		// Token: 0x04002561 RID: 9569
		DLG_Barb_A1_Q1_180_M,
		// Token: 0x04002562 RID: 9570
		DLG_Barb_A1_Q1_190_M,
		// Token: 0x04002563 RID: 9571
		DLG_Barb_A1_Q2_010_M,
		// Token: 0x04002564 RID: 9572
		DLG_Barb_A1_Q2_020_M,
		// Token: 0x04002565 RID: 9573
		DLG_Barb_A1_Q2_030_M,
		// Token: 0x04002566 RID: 9574
		DLG_Barb_A1_Q2_040_M,
		// Token: 0x04002567 RID: 9575
		DLG_Barb_A1_Q2_050_M,
		// Token: 0x04002568 RID: 9576
		DLG_Barb_A1_Q2_060_M,
		// Token: 0x04002569 RID: 9577
		DLG_Barb_A1_Q2_070_M,
		// Token: 0x0400256A RID: 9578
		DLG_Barb_A1_Q2_080_M,
		// Token: 0x0400256B RID: 9579
		DLG_Barb_A1_Q2_090_M,
		// Token: 0x0400256C RID: 9580
		DLG_Barb_A1_Q2_100_M,
		// Token: 0x0400256D RID: 9581
		DLG_Barb_A1_Q2_110_M,
		// Token: 0x0400256E RID: 9582
		DLG_Barb_A1_Q2_120_M,
		// Token: 0x0400256F RID: 9583
		DLG_Barb_A1_Q2_130_M,
		// Token: 0x04002570 RID: 9584
		DLG_Barb_A1_Q3_010_M,
		// Token: 0x04002571 RID: 9585
		DLG_Barb_A1_Q3_020_M,
		// Token: 0x04002572 RID: 9586
		DLG_Barb_A1_Q3_030_M,
		// Token: 0x04002573 RID: 9587
		DLG_Barb_A1_Q1_200_M,
		// Token: 0x04002574 RID: 9588
		DLG_Barb_A1_Q3_040_M,
		// Token: 0x04002575 RID: 9589
		DLG_Barb_A1_Q3_050_M,
		// Token: 0x04002576 RID: 9590
		DLG_Barb_A1_Q3_060_M,
		// Token: 0x04002577 RID: 9591
		DLG_Barb_A1_Q3_070_M,
		// Token: 0x04002578 RID: 9592
		DLG_Barb_A1_Q3_080_M,
		// Token: 0x04002579 RID: 9593
		DLG_Barb_A1_Q3_090_M,
		// Token: 0x0400257A RID: 9594
		DLG_Barb_A1_Q3_100_M,
		// Token: 0x0400257B RID: 9595
		DLG_Barb_A1_Q3_110_M,
		// Token: 0x0400257C RID: 9596
		DLG_Captain_A1_Q1_010 = 3000,
		// Token: 0x0400257D RID: 9597
		DLG_Captain_A1_Q1_020,
		// Token: 0x0400257E RID: 9598
		DLG_Captain_A1_Q1_030,
		// Token: 0x0400257F RID: 9599
		DLG_Durham_A1_Q2_010 = 3100,
		// Token: 0x04002580 RID: 9600
		DLG_Durham_A1_Q2_020,
		// Token: 0x04002581 RID: 9601
		DLG_Durham_A1_Q2_030,
		// Token: 0x04002582 RID: 9602
		DLG_Durham_A1_Q2_040,
		// Token: 0x04002583 RID: 9603
		DLG_Durham_A1_Q2_050,
		// Token: 0x04002584 RID: 9604
		DLG_Durham_A1_Q3_010,
		// Token: 0x04002585 RID: 9605
		DLG_Durham_A1_Q3_020,
		// Token: 0x04002586 RID: 9606
		DLG_Mara_A1_Q1_010 = 3200,
		// Token: 0x04002587 RID: 9607
		DLG_Mara_A1_Q1_020,
		// Token: 0x04002588 RID: 9608
		DLG_Mara_A1_Q1_030,
		// Token: 0x04002589 RID: 9609
		DLG_Mara_A1_Q1_040,
		// Token: 0x0400258A RID: 9610
		DLG_Mara_A1_Q1_050,
		// Token: 0x0400258B RID: 9611
		DLG_Mara_A1_Q1_060,
		// Token: 0x0400258C RID: 9612
		DLG_Mara_A1_Q1_070,
		// Token: 0x0400258D RID: 9613
		DLG_Mara_A1_Q1_080,
		// Token: 0x0400258E RID: 9614
		DLG_Mara_A1_Q1_090,
		// Token: 0x0400258F RID: 9615
		DLG_Mara_A1_Q1_100,
		// Token: 0x04002590 RID: 9616
		DLG_Mara_A1_Q3_010,
		// Token: 0x04002591 RID: 9617
		DLG_Mara_A1_Q3_020,
		// Token: 0x04002592 RID: 9618
		DLG_Mara_A1_Q3_030,
		// Token: 0x04002593 RID: 9619
		DLG_Nana_A1_Q1_010 = 3300,
		// Token: 0x04002594 RID: 9620
		DLG_Nana_A1_Q1_020,
		// Token: 0x04002595 RID: 9621
		DLG_Nana_A1_Q1_030,
		// Token: 0x04002596 RID: 9622
		DLG_Nana_A1_Q1_040,
		// Token: 0x04002597 RID: 9623
		DLG_Nana_A1_Q1_050,
		// Token: 0x04002598 RID: 9624
		DLG_Nana_A1_Q1_060,
		// Token: 0x04002599 RID: 9625
		DLG_Pix_A1_Q1_010 = 3400,
		// Token: 0x0400259A RID: 9626
		DLG_Pix_A1_Q1_020,
		// Token: 0x0400259B RID: 9627
		DLG_Pix_A1_Q1_030,
		// Token: 0x0400259C RID: 9628
		DLG_Pix_A1_Q1_040,
		// Token: 0x0400259D RID: 9629
		DLG_Pix_A1_Q1_050,
		// Token: 0x0400259E RID: 9630
		DLG_Pix_A1_Q1_060,
		// Token: 0x0400259F RID: 9631
		DLG_Pix_A1_Q1_070,
		// Token: 0x040025A0 RID: 9632
		DLG_Pix_A1_Q1_080,
		// Token: 0x040025A1 RID: 9633
		DLG_Pix_A1_Q1_090,
		// Token: 0x040025A2 RID: 9634
		DLG_Pix_A1_Q1_100,
		// Token: 0x040025A3 RID: 9635
		DLG_Pix_A1_Q1_110,
		// Token: 0x040025A4 RID: 9636
		DLG_Pix_A1_Q1_120,
		// Token: 0x040025A5 RID: 9637
		DLG_Pix_A1_Q1_130,
		// Token: 0x040025A6 RID: 9638
		DLG_Pix_A1_Q1_140,
		// Token: 0x040025A7 RID: 9639
		DLG_Pix_A1_Q1_150,
		// Token: 0x040025A8 RID: 9640
		DLG_Pix_A1_Q1_160,
		// Token: 0x040025A9 RID: 9641
		DLG_Pix_A1_Q1_170,
		// Token: 0x040025AA RID: 9642
		DLG_Pix_A1_Q1_180,
		// Token: 0x040025AB RID: 9643
		DLG_Pix_A1_Q1_190,
		// Token: 0x040025AC RID: 9644
		DLG_Pix_A1_Q1_200,
		// Token: 0x040025AD RID: 9645
		DLG_Pix_A1_Q1_210,
		// Token: 0x040025AE RID: 9646
		DLG_Pix_A1_Q1_220,
		// Token: 0x040025AF RID: 9647
		DLG_Pix_A1_Q1_230,
		// Token: 0x040025B0 RID: 9648
		DLG_Pix_A1_Q1_240,
		// Token: 0x040025B1 RID: 9649
		DLG_Pix_A1_Q1_250,
		// Token: 0x040025B2 RID: 9650
		DLG_Pix_A1_Q1_260,
		// Token: 0x040025B3 RID: 9651
		DLG_Pix_A1_Q1_270,
		// Token: 0x040025B4 RID: 9652
		DLG_Pix_A1_Q1_280,
		// Token: 0x040025B5 RID: 9653
		DLG_Pix_A1_Q1_290,
		// Token: 0x040025B6 RID: 9654
		DLG_Pix_A1_Q1_300,
		// Token: 0x040025B7 RID: 9655
		DLG_Pix_A1_Q1_310,
		// Token: 0x040025B8 RID: 9656
		DLG_Pix_A1_Q1_320,
		// Token: 0x040025B9 RID: 9657
		DLG_Pix_A1_Q1_330,
		// Token: 0x040025BA RID: 9658
		DLG_Pix_A1_Q1_340,
		// Token: 0x040025BB RID: 9659
		DLG_Pix_A1_Q1_350,
		// Token: 0x040025BC RID: 9660
		DLG_Pix_A1_Q1_360,
		// Token: 0x040025BD RID: 9661
		DLG_Pix_A1_Q1_370,
		// Token: 0x040025BE RID: 9662
		DLG_Pix_A1_Q2_010,
		// Token: 0x040025BF RID: 9663
		DLG_Pix_A1_Q2_020,
		// Token: 0x040025C0 RID: 9664
		DLG_Pix_A1_Q2_030,
		// Token: 0x040025C1 RID: 9665
		DLG_Pix_A1_Q2_040,
		// Token: 0x040025C2 RID: 9666
		DLG_Pix_A1_Q2_050,
		// Token: 0x040025C3 RID: 9667
		DLG_Pix_A1_Q2_060,
		// Token: 0x040025C4 RID: 9668
		DLG_Pix_A1_Q2_070,
		// Token: 0x040025C5 RID: 9669
		DLG_Pix_A1_Q2_080,
		// Token: 0x040025C6 RID: 9670
		DLG_Pix_A1_Q2_090,
		// Token: 0x040025C7 RID: 9671
		DLG_Pix_A1_Q2_100,
		// Token: 0x040025C8 RID: 9672
		DLG_Pix_A1_Q2_110,
		// Token: 0x040025C9 RID: 9673
		DLG_Pix_A1_Q2_120,
		// Token: 0x040025CA RID: 9674
		DLG_Pix_A1_Q2_130,
		// Token: 0x040025CB RID: 9675
		DLG_Pix_A1_Q2_140,
		// Token: 0x040025CC RID: 9676
		DLG_Pix_A1_Q2_150,
		// Token: 0x040025CD RID: 9677
		DLG_Pix_A1_Q2_160,
		// Token: 0x040025CE RID: 9678
		DLG_Pix_A1_Q2_170,
		// Token: 0x040025CF RID: 9679
		DLG_Pix_A1_Q2_180,
		// Token: 0x040025D0 RID: 9680
		DLG_Pix_A1_Q2_190,
		// Token: 0x040025D1 RID: 9681
		DLG_Pix_A1_Q2_200,
		// Token: 0x040025D2 RID: 9682
		DLG_Pix_A1_Q2_210,
		// Token: 0x040025D3 RID: 9683
		DLG_Pix_A1_Q2_220,
		// Token: 0x040025D4 RID: 9684
		DLG_Pix_A1_Q3_010,
		// Token: 0x040025D5 RID: 9685
		DLG_Pix_A1_Q3_020,
		// Token: 0x040025D6 RID: 9686
		DLG_Pix_A1_Q3_030,
		// Token: 0x040025D7 RID: 9687
		DLG_Pix_A1_Q3_040,
		// Token: 0x040025D8 RID: 9688
		DLG_Pix_A1_Q3_050,
		// Token: 0x040025D9 RID: 9689
		DLG_Pix_A1_Q3_060,
		// Token: 0x040025DA RID: 9690
		DLG_Pix_A1_Q3_070,
		// Token: 0x040025DB RID: 9691
		DLG_Pix_A1_Q3_080,
		// Token: 0x040025DC RID: 9692
		DLG_Pix_A1_Q3_090,
		// Token: 0x040025DD RID: 9693
		DLG_Pix_A1_Q3_100,
		// Token: 0x040025DE RID: 9694
		DLG_Pix_A1_Q3_110,
		// Token: 0x040025DF RID: 9695
		DLG_Pix_A1_Q3_120,
		// Token: 0x040025E0 RID: 9696
		DLG_Pix_A1_Q3_130,
		// Token: 0x040025E1 RID: 9697
		DLG_Pix_A1_Q3_140,
		// Token: 0x040025E2 RID: 9698
		DLG_Sorc_A1_Q1_010_F = 4000,
		// Token: 0x040025E3 RID: 9699
		DLG_Sorc_A1_Q1_020_F,
		// Token: 0x040025E4 RID: 9700
		DLG_Sorc_A1_Q1_030_F,
		// Token: 0x040025E5 RID: 9701
		DLG_Sorc_A1_Q1_040_F,
		// Token: 0x040025E6 RID: 9702
		DLG_Sorc_A1_Q1_050_F,
		// Token: 0x040025E7 RID: 9703
		DLG_Sorc_A1_Q1_060_F,
		// Token: 0x040025E8 RID: 9704
		DLG_Sorc_A1_Q1_070_F,
		// Token: 0x040025E9 RID: 9705
		DLG_Sorc_A1_Q1_080_F,
		// Token: 0x040025EA RID: 9706
		DLG_Sorc_A1_Q1_090_F,
		// Token: 0x040025EB RID: 9707
		DLG_Sorc_A1_Q1_100_F,
		// Token: 0x040025EC RID: 9708
		DLG_Sorc_A1_Q1_110_F,
		// Token: 0x040025ED RID: 9709
		DLG_Sorc_A1_Q1_120_F,
		// Token: 0x040025EE RID: 9710
		DLG_Sorc_A1_Q1_130_F,
		// Token: 0x040025EF RID: 9711
		DLG_Sorc_A1_Q1_140_F,
		// Token: 0x040025F0 RID: 9712
		DLG_Sorc_A1_Q1_150_F,
		// Token: 0x040025F1 RID: 9713
		DLG_Sorc_A1_Q1_160_F,
		// Token: 0x040025F2 RID: 9714
		DLG_Sorc_A1_Q1_170_F,
		// Token: 0x040025F3 RID: 9715
		DLG_Sorc_A1_Q1_180_F,
		// Token: 0x040025F4 RID: 9716
		DLG_Sorc_A1_Q1_190_F,
		// Token: 0x040025F5 RID: 9717
		DLG_Sorc_A1_Q2_010_F,
		// Token: 0x040025F6 RID: 9718
		DLG_Sorc_A1_Q2_020_F,
		// Token: 0x040025F7 RID: 9719
		DLG_Sorc_A1_Q2_030_F,
		// Token: 0x040025F8 RID: 9720
		DLG_Sorc_A1_Q2_040_F,
		// Token: 0x040025F9 RID: 9721
		DLG_Sorc_A1_Q2_050_F,
		// Token: 0x040025FA RID: 9722
		DLG_Sorc_A1_Q2_060_F,
		// Token: 0x040025FB RID: 9723
		DLG_Sorc_A1_Q2_070_F,
		// Token: 0x040025FC RID: 9724
		DLG_Sorc_A1_Q2_080_F,
		// Token: 0x040025FD RID: 9725
		DLG_Sorc_A1_Q2_090_F,
		// Token: 0x040025FE RID: 9726
		DLG_Sorc_A1_Q2_100_F,
		// Token: 0x040025FF RID: 9727
		DLG_Sorc_A1_Q2_110_F,
		// Token: 0x04002600 RID: 9728
		DLG_Sorc_A1_Q2_120_F,
		// Token: 0x04002601 RID: 9729
		DLG_Sorc_A1_Q2_130_F,
		// Token: 0x04002602 RID: 9730
		DLG_Sorc_A1_Q3_010_F,
		// Token: 0x04002603 RID: 9731
		DLG_Sorc_A1_Q3_020_F,
		// Token: 0x04002604 RID: 9732
		DLG_Sorc_A1_Q3_030_F,
		// Token: 0x04002605 RID: 9733
		DLG_Sorc_A1_Q1_200_F,
		// Token: 0x04002606 RID: 9734
		DLG_Sorc_A1_Q3_040_F,
		// Token: 0x04002607 RID: 9735
		DLG_Sorc_A1_Q3_050_F,
		// Token: 0x04002608 RID: 9736
		DLG_Sorc_A1_Q3_060_F,
		// Token: 0x04002609 RID: 9737
		DLG_Sorc_A1_Q3_070_F,
		// Token: 0x0400260A RID: 9738
		DLG_Sorc_A1_Q3_080_F,
		// Token: 0x0400260B RID: 9739
		DLG_Sorc_A1_Q3_090_F,
		// Token: 0x0400260C RID: 9740
		DLG_Sorc_A1_Q3_100_F,
		// Token: 0x0400260D RID: 9741
		DLG_Sorc_A1_Q3_110_F,
		// Token: 0x0400260E RID: 9742
		DLG_Sorc_A1_Q1_010_M = 5000,
		// Token: 0x0400260F RID: 9743
		DLG_Sorc_A1_Q1_020_M,
		// Token: 0x04002610 RID: 9744
		DLG_Sorc_A1_Q1_030_M,
		// Token: 0x04002611 RID: 9745
		DLG_Sorc_A1_Q1_040_M,
		// Token: 0x04002612 RID: 9746
		DLG_Sorc_A1_Q1_050_M,
		// Token: 0x04002613 RID: 9747
		DLG_Sorc_A1_Q1_060_M,
		// Token: 0x04002614 RID: 9748
		DLG_Sorc_A1_Q1_070_M,
		// Token: 0x04002615 RID: 9749
		DLG_Sorc_A1_Q1_080_M,
		// Token: 0x04002616 RID: 9750
		DLG_Sorc_A1_Q1_090_M,
		// Token: 0x04002617 RID: 9751
		DLG_Sorc_A1_Q1_100_M,
		// Token: 0x04002618 RID: 9752
		DLG_Sorc_A1_Q1_110_M,
		// Token: 0x04002619 RID: 9753
		DLG_Sorc_A1_Q1_120_M,
		// Token: 0x0400261A RID: 9754
		DLG_Sorc_A1_Q1_130_M,
		// Token: 0x0400261B RID: 9755
		DLG_Sorc_A1_Q1_140_M,
		// Token: 0x0400261C RID: 9756
		DLG_Sorc_A1_Q1_150_M,
		// Token: 0x0400261D RID: 9757
		DLG_Sorc_A1_Q1_160_M,
		// Token: 0x0400261E RID: 9758
		DLG_Sorc_A1_Q1_170_M,
		// Token: 0x0400261F RID: 9759
		DLG_Sorc_A1_Q1_180_M,
		// Token: 0x04002620 RID: 9760
		DLG_Sorc_A1_Q1_190_M,
		// Token: 0x04002621 RID: 9761
		DLG_Sorc_A1_Q2_010_M,
		// Token: 0x04002622 RID: 9762
		DLG_Sorc_A1_Q2_020_M,
		// Token: 0x04002623 RID: 9763
		DLG_Sorc_A1_Q2_030_M,
		// Token: 0x04002624 RID: 9764
		DLG_Sorc_A1_Q2_040_M,
		// Token: 0x04002625 RID: 9765
		DLG_Sorc_A1_Q2_050_M,
		// Token: 0x04002626 RID: 9766
		DLG_Sorc_A1_Q2_060_M,
		// Token: 0x04002627 RID: 9767
		DLG_Sorc_A1_Q2_070_M,
		// Token: 0x04002628 RID: 9768
		DLG_Sorc_A1_Q2_080_M,
		// Token: 0x04002629 RID: 9769
		DLG_Sorc_A1_Q2_090_M,
		// Token: 0x0400262A RID: 9770
		DLG_Sorc_A1_Q2_100_M,
		// Token: 0x0400262B RID: 9771
		DLG_Sorc_A1_Q2_110_M,
		// Token: 0x0400262C RID: 9772
		DLG_Sorc_A1_Q2_120_M,
		// Token: 0x0400262D RID: 9773
		DLG_Sorc_A1_Q2_130_M,
		// Token: 0x0400262E RID: 9774
		DLG_Sorc_A1_Q3_010_M,
		// Token: 0x0400262F RID: 9775
		DLG_Sorc_A1_Q3_020_M,
		// Token: 0x04002630 RID: 9776
		DLG_Sorc_A1_Q3_030_M,
		// Token: 0x04002631 RID: 9777
		DLG_Sorc_A1_Q1_200_M,
		// Token: 0x04002632 RID: 9778
		DLG_Sorc_A1_Q3_040_M,
		// Token: 0x04002633 RID: 9779
		DLG_Sorc_A1_Q3_050_M,
		// Token: 0x04002634 RID: 9780
		DLG_Sorc_A1_Q3_060_M,
		// Token: 0x04002635 RID: 9781
		DLG_Sorc_A1_Q3_070_M,
		// Token: 0x04002636 RID: 9782
		DLG_Sorc_A1_Q3_080_M,
		// Token: 0x04002637 RID: 9783
		DLG_Sorc_A1_Q3_090_M,
		// Token: 0x04002638 RID: 9784
		DLG_Sorc_A1_Q3_100_M,
		// Token: 0x04002639 RID: 9785
		DLG_Sorc_A1_Q3_110_M,
		// Token: 0x0400263A RID: 9786
		DLG_Ketra_A1_Q3_010 = 6000,
		// Token: 0x0400263B RID: 9787
		DLG_Ketra_A1_Q3_020,
		// Token: 0x0400263C RID: 9788
		DLG_Ketra_A1_Q3_030,
		// Token: 0x0400263D RID: 9789
		DLG_Ketra_A1_Q3_040,
		// Token: 0x0400263E RID: 9790
		DLG_Ketra_A1_Q3_050,
		// Token: 0x0400263F RID: 9791
		DLG_Ketra_A1_Q3_060,
		// Token: 0x04002640 RID: 9792
		DLG_A1_Shortpaw_BurninKonn_D1_0p1_2_003 = 7000,
		// Token: 0x04002641 RID: 9793
		DLG_A1_Shortpaw_Mataou_D1_2p1_1_009,
		// Token: 0x04002642 RID: 9794
		DLG_A1_Shortpaw_Mataou_D5_2p5_1_001,
		// Token: 0x04002643 RID: 9795
		DLG_A1_Shortpaw_Hoth_D4_4p4_1_001,
		// Token: 0x04002644 RID: 9796
		DLG_A2_Shortpaw_BurninKonn_10p4_1_013,
		// Token: 0x04002645 RID: 9797
		DLG_A2_Shortpaw_ImperialPrison_Dp1_14p9_1_021,
		// Token: 0x04002646 RID: 9798
		DLG_Shortpaw_Generic_001,
		// Token: 0x04002647 RID: 9799
		DLG_Shortpaw_Generic_002,
		// Token: 0x04002648 RID: 9800
		DLG_Shortpaw_Generic_004,
		// Token: 0x04002649 RID: 9801
		DLG_Shortpaw_Generic_005,
		// Token: 0x0400264A RID: 9802
		DLG_Shortpaw_Generic_006,
		// Token: 0x0400264B RID: 9803
		DLG_Shortpaw_Generic_007,
		// Token: 0x0400264C RID: 9804
		DLG_Shortpaw_Generic_008,
		// Token: 0x0400264D RID: 9805
		DLG_Shortpaw_Opp_001,
		// Token: 0x0400264E RID: 9806
		DLG_Shortpaw_Opp_002,
		// Token: 0x0400264F RID: 9807
		DLG_Shortpaw_CP_001,
		// Token: 0x04002650 RID: 9808
		DLG_Shortpaw_CP_002,
		// Token: 0x04002651 RID: 9809
		DLG_A1_Leeka_Mataou_D1_2p1_1_006,
		// Token: 0x04002652 RID: 9810
		DLG_A1_Leeka_Mataou_D1_2p1_1_018,
		// Token: 0x04002653 RID: 9811
		DLG_A1_Leeka_Mataou_D5_2p5_4_003,
		// Token: 0x04002654 RID: 9812
		DLG_Leeka_Generic_001,
		// Token: 0x04002655 RID: 9813
		DLG_Leeka_Generic_002,
		// Token: 0x04002656 RID: 9814
		DLG_Leeka_Generic_003,
		// Token: 0x04002657 RID: 9815
		DLG_Leeka_Generic_004,
		// Token: 0x04002658 RID: 9816
		DLG_Leeka_Generic_005,
		// Token: 0x04002659 RID: 9817
		DLG_Leeka_Generic_006,
		// Token: 0x0400265A RID: 9818
		DLG_Leeka_Generic_007,
		// Token: 0x0400265B RID: 9819
		DLG_Leeka_Generic_008,
		// Token: 0x0400265C RID: 9820
		DLG_Leeka_Generic_009,
		// Token: 0x0400265D RID: 9821
		DLG_Leeka_Generic_010,
		// Token: 0x0400265E RID: 9822
		DLG_Leeka_Opp_001,
		// Token: 0x0400265F RID: 9823
		DLG_Leeka_Opp_002,
		// Token: 0x04002660 RID: 9824
		DLG_Leeka_Opp_003,
		// Token: 0x04002661 RID: 9825
		DLG_Leeka_CP_001,
		// Token: 0x04002662 RID: 9826
		DLG_Leeka_CP_002,
		// Token: 0x04002663 RID: 9827
		DLG_A1_Bastion_Anoat_D1_5p1_1_003,
		// Token: 0x04002664 RID: 9828
		DLG_A1_Bastion_Anoat_D8_5p8_1_001,
		// Token: 0x04002665 RID: 9829
		DLG_A1_Bastion_Anoat_D11_5p11_5_020,
		// Token: 0x04002666 RID: 9830
		DLG_A2_Bastion_Anoat_12p8_053,
		// Token: 0x04002667 RID: 9831
		DLG_A2_Bastion_ImperialPrison_D1_13p1_2_004,
		// Token: 0x04002668 RID: 9832
		DLG_A2_Bastion_ImperialPrison_Dp1_14p9_1_030,
		// Token: 0x04002669 RID: 9833
		DLG_Bastion_Generic_001,
		// Token: 0x0400266A RID: 9834
		DLG_Bastion_Generic_002,
		// Token: 0x0400266B RID: 9835
		DLG_Bastion_Generic_003,
		// Token: 0x0400266C RID: 9836
		DLG_Bastion_Generic_004,
		// Token: 0x0400266D RID: 9837
		DLG_Bastion_Generic_005,
		// Token: 0x0400266E RID: 9838
		DLG_Bastion_Generic_006,
		// Token: 0x0400266F RID: 9839
		DLG_Bastion_Generic_007,
		// Token: 0x04002670 RID: 9840
		DLG_Bastion_Generic_008,
		// Token: 0x04002671 RID: 9841
		DLG_Bastion_Opp_001,
		// Token: 0x04002672 RID: 9842
		DLG_Bastion_Opp_002,
		// Token: 0x04002673 RID: 9843
		DLG_Bastion_CP_001,
		// Token: 0x04002674 RID: 9844
		DLG_Bastion_CP_002,
		// Token: 0x04002675 RID: 9845
		DLG_A1_Okuvim_Mataou_D7_5p7_2_001,
		// Token: 0x04002676 RID: 9846
		DLG_A1_Okuvim_Mataou_D7_5p7_3_001,
		// Token: 0x04002677 RID: 9847
		DLG_A2_Okuvim_ImperialPrison_D1_13p7_2_001,
		// Token: 0x04002678 RID: 9848
		DLG_Okuvim_Generic_001,
		// Token: 0x04002679 RID: 9849
		DLG_Okuvim_Generic_002,
		// Token: 0x0400267A RID: 9850
		DLG_Okuvim_Generic_003,
		// Token: 0x0400267B RID: 9851
		DLG_Okuvim_Generic_004,
		// Token: 0x0400267C RID: 9852
		DLG_Okuvim_Generic_005,
		// Token: 0x0400267D RID: 9853
		DLG_Okuvim_Generic_006,
		// Token: 0x0400267E RID: 9854
		DLG_Okuvim_Generic_007,
		// Token: 0x0400267F RID: 9855
		DLG_Okuvim_Generic_008,
		// Token: 0x04002680 RID: 9856
		DLG_Okuvim_Generic_009,
		// Token: 0x04002681 RID: 9857
		DLG_Okuvim_Generic_010,
		// Token: 0x04002682 RID: 9858
		DLG_Okuvim_Opp_001,
		// Token: 0x04002683 RID: 9859
		DLG_Okuvim_Opp_002,
		// Token: 0x04002684 RID: 9860
		DLG_Okuvim_Opp_003,
		// Token: 0x04002685 RID: 9861
		DLG_Okuvim_CP_001,
		// Token: 0x04002686 RID: 9862
		DLG_Okuvim_CP_002,
		// Token: 0x04002687 RID: 9863
		DLG_A2_Majesty_Anoat_8p8_016,
		// Token: 0x04002688 RID: 9864
		DLG_A2_Majesty_Anoat_8p8_021,
		// Token: 0x04002689 RID: 9865
		DLG_A2_Majesty_Anoat_12p7_004,
		// Token: 0x0400268A RID: 9866
		DLG_A2_Majesty_Anoat_12p8_024,
		// Token: 0x0400268B RID: 9867
		DLG_A2_Majesty_ImperialPrison_Dp1_14p6_2_002,
		// Token: 0x0400268C RID: 9868
		DLG_A2_Majesty_ImperialPrison_Dp1_14p9_1_025,
		// Token: 0x0400268D RID: 9869
		DLG_Majesty_Generic_001,
		// Token: 0x0400268E RID: 9870
		DLG_Majesty_Generic_002,
		// Token: 0x0400268F RID: 9871
		DLG_Majesty_Generic_003,
		// Token: 0x04002690 RID: 9872
		DLG_Majesty_Generic_004,
		// Token: 0x04002691 RID: 9873
		DLG_Majesty_Generic_005,
		// Token: 0x04002692 RID: 9874
		DLG_Majesty_Generic_006,
		// Token: 0x04002693 RID: 9875
		DLG_Majesty_Generic_007,
		// Token: 0x04002694 RID: 9876
		DLG_Majesty_Generic_008,
		// Token: 0x04002695 RID: 9877
		DLG_Majesty_Opp_001,
		// Token: 0x04002696 RID: 9878
		DLG_Majesty_Opp_002,
		// Token: 0x04002697 RID: 9879
		DLG_Majesty_CP_001,
		// Token: 0x04002698 RID: 9880
		DLG_Majesty_CP_002,
		// Token: 0x04002699 RID: 9881
		DLG_A2_Corto_Anoat_D1_8p1_1_002,
		// Token: 0x0400269A RID: 9882
		DLG_A2_Corto_Anoat_D2_8p2_1_003,
		// Token: 0x0400269B RID: 9883
		DLG_A2_Corto_Anoat_8p7_004,
		// Token: 0x0400269C RID: 9884
		DLG_A2_Corto_Hoth_11p7_007,
		// Token: 0x0400269D RID: 9885
		DLG_A2_Corto_Anoat_12p5_019,
		// Token: 0x0400269E RID: 9886
		DLG_A2_Corto_ImperialPrison_D1_13p6_2_007,
		// Token: 0x0400269F RID: 9887
		DLG_Corto_Generic_001,
		// Token: 0x040026A0 RID: 9888
		DLG_Corto_Generic_002,
		// Token: 0x040026A1 RID: 9889
		DLG_Corto_Generic_003,
		// Token: 0x040026A2 RID: 9890
		DLG_Corto_Generic_004,
		// Token: 0x040026A3 RID: 9891
		DLG_Corto_Generic_005,
		// Token: 0x040026A4 RID: 9892
		DLG_Corto_Generic_006,
		// Token: 0x040026A5 RID: 9893
		DLG_Corto_Generic_007,
		// Token: 0x040026A6 RID: 9894
		DLG_Corto_Generic_008,
		// Token: 0x040026A7 RID: 9895
		DLG_Corto_Opp_001,
		// Token: 0x040026A8 RID: 9896
		DLG_Corto_Opp_002,
		// Token: 0x040026A9 RID: 9897
		DLG_Corto_CP_001,
		// Token: 0x040026AA RID: 9898
		DLG_Corto_CP_002,
		// Token: 0x040026AB RID: 9899
		DLG_A2_Deathstick_Mataou_9p1_005,
		// Token: 0x040026AC RID: 9900
		DLG_A2_Deathstick_Mataou_9p8_044,
		// Token: 0x040026AD RID: 9901
		DLG_A2_Deathstick_Hoth_11p8_036,
		// Token: 0x040026AE RID: 9902
		DLG_A2_Deathstick_Anoat_018,
		// Token: 0x040026AF RID: 9903
		DLG_A2_Deathstick_ImperialPrison_D1_13p5_2_005,
		// Token: 0x040026B0 RID: 9904
		DLG_A2_Deathstick_ImperialPrison_D1_14p9_1_027,
		// Token: 0x040026B1 RID: 9905
		DLG_Deathstick_Generic_001,
		// Token: 0x040026B2 RID: 9906
		DLG_Deathstick_Generic_002,
		// Token: 0x040026B3 RID: 9907
		DLG_Deathstick_Generic_003,
		// Token: 0x040026B4 RID: 9908
		DLG_Deathstick_Generic_004,
		// Token: 0x040026B5 RID: 9909
		DLG_Deathstick_Generic_005,
		// Token: 0x040026B6 RID: 9910
		DLG_Deathstick_Generic_006,
		// Token: 0x040026B7 RID: 9911
		DLG_Deathstick_Generic_007,
		// Token: 0x040026B8 RID: 9912
		DLG_Deathstick_Generic_008,
		// Token: 0x040026B9 RID: 9913
		DLG_Deathstick_Opp_001,
		// Token: 0x040026BA RID: 9914
		DLG_Deathstick_Opp_002,
		// Token: 0x040026BB RID: 9915
		DLG_Deathstick_CP_001,
		// Token: 0x040026BC RID: 9916
		DLG_Deathstick_CP_002,
		// Token: 0x040026BD RID: 9917
		DLG_A2_Cyst_Mataou_9p1_004,
		// Token: 0x040026BE RID: 9918
		DLG_A2_Cyst_Mataou_9p5_011,
		// Token: 0x040026BF RID: 9919
		DLG_A2_Cyst_Mataou_9p8_028,
		// Token: 0x040026C0 RID: 9920
		DLG_Cyst_Generic_001,
		// Token: 0x040026C1 RID: 9921
		DLG_Cyst_Generic_002,
		// Token: 0x040026C2 RID: 9922
		DLG_Cyst_Generic_003,
		// Token: 0x040026C3 RID: 9923
		DLG_Cyst_Generic_004,
		// Token: 0x040026C4 RID: 9924
		DLG_Cyst_Generic_005,
		// Token: 0x040026C5 RID: 9925
		DLG_Cyst_Generic_006,
		// Token: 0x040026C6 RID: 9926
		DLG_Cyst_Generic_007,
		// Token: 0x040026C7 RID: 9927
		DLG_Cyst_Generic_008,
		// Token: 0x040026C8 RID: 9928
		DLG_Cyst_Generic_009,
		// Token: 0x040026C9 RID: 9929
		DLG_Cyst_Generic_010,
		// Token: 0x040026CA RID: 9930
		DLG_Cyst_Opp_001,
		// Token: 0x040026CB RID: 9931
		DLG_Cyst_Opp_002,
		// Token: 0x040026CC RID: 9932
		DLG_Cyst_Opp_003,
		// Token: 0x040026CD RID: 9933
		DLG_Cyst_CP_001,
		// Token: 0x040026CE RID: 9934
		DLG_Cyst_CP_002,
		// Token: 0x040026CF RID: 9935
		DLG_A1_Happy_BurninKonn_D1_0p1_11_001,
		// Token: 0x040026D0 RID: 9936
		DLG_A1_Happy_BurninKonn_D1_0p1_11_008,
		// Token: 0x040026D1 RID: 9937
		DLG_A1_Happy_Hoth_D1_4p1_1_006,
		// Token: 0x040026D2 RID: 9938
		DLG_A1_Happy_Hoth_D1_4p1_1_022,
		// Token: 0x040026D3 RID: 9939
		DLG_A1_Happy_Hoth_D7_4p8_3_001,
		// Token: 0x040026D4 RID: 9940
		DLG_A1_Happy_BurninKonn_D1_6p1_1_018,
		// Token: 0x040026D5 RID: 9941
		DLG_A1_Happy_Imperial_D3_6p8_1_010,
		// Token: 0x040026D6 RID: 9942
		DLG_Happy_Generic_001,
		// Token: 0x040026D7 RID: 9943
		DLG_Happy_Generic_002,
		// Token: 0x040026D8 RID: 9944
		DLG_Happy_Generic_003,
		// Token: 0x040026D9 RID: 9945
		DLG_Happy_Generic_004,
		// Token: 0x040026DA RID: 9946
		DLG_Happy_Generic_005,
		// Token: 0x040026DB RID: 9947
		DLG_Happy_Generic_006,
		// Token: 0x040026DC RID: 9948
		DLG_Happy_Generic_007,
		// Token: 0x040026DD RID: 9949
		DLG_Happy_Generic_008,
		// Token: 0x040026DE RID: 9950
		DLG_Happy_Generic_009,
		// Token: 0x040026DF RID: 9951
		DLG_Happy_CP_001,
		// Token: 0x040026E0 RID: 9952
		DLG_Happy_CP_002,
		// Token: 0x040026E1 RID: 9953
		DLG_A1_Adelhard_BurninKonn_D4_1p4_2_004,
		// Token: 0x040026E2 RID: 9954
		DLG_A1_Adelhard_BurninKonn_D4_1p4_2_006,
		// Token: 0x040026E3 RID: 9955
		DLG_A1_Adelhard_Anoat_D1_5p1_1_001,
		// Token: 0x040026E4 RID: 9956
		DLG_A1_Adelhard_Anoat_D1_5p1_1_002,
		// Token: 0x040026E5 RID: 9957
		DLG_A2_Adelhard_ImperialPrison_Dp1_14p8_2_002,
		// Token: 0x040026E6 RID: 9958
		DLG_A1_Leia_Imperial_D3_6p8_3_8,
		// Token: 0x040026E7 RID: 9959
		DLG_A1_Leia_Imperial_D3_6p8_3_9,
		// Token: 0x040026E8 RID: 9960
		DLG_A1_Leia_Imperial_D3_6p8_3_13,
		// Token: 0x040026E9 RID: 9961
		DLG_A1_Leia_Imperial_D3_6p8_3_14,
		// Token: 0x040026EA RID: 9962
		DLG_A1_Leia_Imperial_D3_6p8_3_15,
		// Token: 0x040026EB RID: 9963
		DLG_A2_Loathe_Anoat_8p5_010,
		// Token: 0x040026EC RID: 9964
		DLG_A2_Loathe_Anoat_9p1_001,
		// Token: 0x040026ED RID: 9965
		DLG_A2_Loathe_Mataou_9p4_010,
		// Token: 0x040026EE RID: 9966
		DLG_A2_Loathe_Mataou_9p8_004,
		// Token: 0x040026EF RID: 9967
		DLG_A2_Loathe_Anoat_12p8_017,
		// Token: 0x040026F0 RID: 9968
		DLG_A2_Loathe_ImperialPrison_Dp1_14p4_3_004,
		// Token: 0x040026F1 RID: 9969
		DLG_A2_Loathe_ImperialPrison_Dp1_14p5_3_009,
		// Token: 0x040026F2 RID: 9970
		DLG_Loathe_Generic_001,
		// Token: 0x040026F3 RID: 9971
		DLG_Loathe_Generic_002,
		// Token: 0x040026F4 RID: 9972
		DLG_Loathe_Generic_003,
		// Token: 0x040026F5 RID: 9973
		DLG_Loathe_Generic_004,
		// Token: 0x040026F6 RID: 9974
		DLG_Loathe_Generic_005,
		// Token: 0x040026F7 RID: 9975
		DLG_Loathe_Generic_006,
		// Token: 0x040026F8 RID: 9976
		DLG_Loathe_Generic_007,
		// Token: 0x040026F9 RID: 9977
		DLG_Loathe_Generic_008,
		// Token: 0x040026FA RID: 9978
		DLG_Loathe_Generic_009,
		// Token: 0x040026FB RID: 9979
		DLG_Loathe_CP_001,
		// Token: 0x040026FC RID: 9980
		DLG_Loathe_CP_002,
		// Token: 0x040026FD RID: 9981
		DLG_A2_Bragh_Anoat_12p6_018,
		// Token: 0x040026FE RID: 9982
		DLG_A2_Bragh_Anoat_12p6_023,
		// Token: 0x040026FF RID: 9983
		DLG_A2_Bragh_ImperialPrison_Dp1_14p1_2_001,
		// Token: 0x04002700 RID: 9984
		DLG_A2_Bragh_ImperialPrison_Dp1_14p1_2_002,
		// Token: 0x04002701 RID: 9985
		DLG_A2_Bragh_ImperialPrison_Dp1_14p2_2_001,
		// Token: 0x04002702 RID: 9986
		DLG_A2_Bragh_ImperialPrison_Dp1_14p4_2_001,
		// Token: 0x04002703 RID: 9987
		DLG_A2_Bragh_ImperialPrison_Dp1_14p6_1_001,
		// Token: 0x04002704 RID: 9988
		DLG_A2_Bragh_ImperialPrison_Dp1_14p8_2_010,
		// Token: 0x04002705 RID: 9989
		DLG_Bragh_Barks_001,
		// Token: 0x04002706 RID: 9990
		DLG_Bragh_Barks_002,
		// Token: 0x04002707 RID: 9991
		DLG_FS_Shelish_Hoth_DS1_003,
		// Token: 0x04002708 RID: 9992
		DLG_FS_Shelish_Hoth_DS1_012,
		// Token: 0x04002709 RID: 9993
		DLG_FS_Shelish_Hoth_DS1_026,
		// Token: 0x0400270A RID: 9994
		DLG_FS_Shelish_Anoat_DS3_004,
		// Token: 0x0400270B RID: 9995
		DLG_FS_Shelish_Anoat_DS3_025,
		// Token: 0x0400270C RID: 9996
		DLG_FS_Shelish_CloudCity_DS4_019,
		// Token: 0x0400270D RID: 9997
		DLG_FS_Shelish_Hoth_DS5_011,
		// Token: 0x0400270E RID: 9998
		DLG_FS_Shelish_Hoth_DS5_028,
		// Token: 0x0400270F RID: 9999
		DLG_Shelish_Generic_001,
		// Token: 0x04002710 RID: 10000
		DLG_Shelish_Generic_002,
		// Token: 0x04002711 RID: 10001
		DLG_Shelish_Generic_003,
		// Token: 0x04002712 RID: 10002
		DLG_Shelish_Generic_004,
		// Token: 0x04002713 RID: 10003
		DLG_Shelish_Generic_005,
		// Token: 0x04002714 RID: 10004
		DLG_Shelish_Generic_006,
		// Token: 0x04002715 RID: 10005
		DLG_Shelish_Generic_007,
		// Token: 0x04002716 RID: 10006
		DLG_Shelish_Generic_008,
		// Token: 0x04002717 RID: 10007
		DLG_Shelish_CP_001,
		// Token: 0x04002718 RID: 10008
		DLG_Shelish_CP_002,
		// Token: 0x04002719 RID: 10009
		DLG_LS_Xiath_Mataou_LS1_001,
		// Token: 0x0400271A RID: 10010
		DLG_LS_Xiath_Mataou_LS1_007,
		// Token: 0x0400271B RID: 10011
		DLG_LS_Xiath_Mataou_LS2_003,
		// Token: 0x0400271C RID: 10012
		DLG_LS_Xiath_CloudCity_LS3_025,
		// Token: 0x0400271D RID: 10013
		DLG_LS_Xiath_Anoat_LS4_006,
		// Token: 0x0400271E RID: 10014
		DLG_LS_Xiath_BurninKonn_LS5_008,
		// Token: 0x0400271F RID: 10015
		DLG_LS_Xiath_BurninKonn_LS5_036,
		// Token: 0x04002720 RID: 10016
		DLG_Xiath_Generic_001,
		// Token: 0x04002721 RID: 10017
		DLG_Xiath_Generic_002,
		// Token: 0x04002722 RID: 10018
		DLG_Xiath_Generic_003,
		// Token: 0x04002723 RID: 10019
		DLG_Xiath_Generic_004,
		// Token: 0x04002724 RID: 10020
		DLG_Xiath_Generic_005,
		// Token: 0x04002725 RID: 10021
		DLG_Xiath_Generic_006,
		// Token: 0x04002726 RID: 10022
		DLG_Xiath_Generic_007,
		// Token: 0x04002727 RID: 10023
		DLG_Xiath_Generic_008,
		// Token: 0x04002728 RID: 10024
		DLG_Xiath_Generic_009,
		// Token: 0x04002729 RID: 10025
		DLG_Xiath_CP_001,
		// Token: 0x0400272A RID: 10026
		DLG_Xiath_CP_002,
		// Token: 0x0400272B RID: 10027
		DLG_Thenn_Generic_001,
		// Token: 0x0400272C RID: 10028
		DLG_Thenn_Generic_002,
		// Token: 0x0400272D RID: 10029
		DLG_Thenn_Generic_003,
		// Token: 0x0400272E RID: 10030
		DLG_Thenn_Generic_004,
		// Token: 0x0400272F RID: 10031
		DLG_Thenn_Generic_005,
		// Token: 0x04002730 RID: 10032
		DLG_Thenn_Generic_006,
		// Token: 0x04002731 RID: 10033
		DLG_Thenn_Generic_007,
		// Token: 0x04002732 RID: 10034
		DLG_Thenn_Generic_008,
		// Token: 0x04002733 RID: 10035
		DLG_Thenn_Generic_009,
		// Token: 0x04002734 RID: 10036
		DLG_Thenn_Generic_010,
		// Token: 0x04002735 RID: 10037
		DLG_Thenn_Generic_011,
		// Token: 0x04002736 RID: 10038
		DLG_Thenn_Opp_001,
		// Token: 0x04002737 RID: 10039
		DLG_Thenn_Opp_002,
		// Token: 0x04002738 RID: 10040
		DLG_Thenn_Opp_003,
		// Token: 0x04002739 RID: 10041
		DLG_Thenn_CP_001,
		// Token: 0x0400273A RID: 10042
		DLG_Thenn_CP_002,
		// Token: 0x0400273B RID: 10043
		DLG_Mamu_Generic_001,
		// Token: 0x0400273C RID: 10044
		DLG_Mamu_Generic_002,
		// Token: 0x0400273D RID: 10045
		DLG_Mamu_Generic_003,
		// Token: 0x0400273E RID: 10046
		DLG_Mamu_Generic_004,
		// Token: 0x0400273F RID: 10047
		DLG_Mamu_Generic_005,
		// Token: 0x04002740 RID: 10048
		DLG_Mamu_Generic_006,
		// Token: 0x04002741 RID: 10049
		DLG_Mamu_Generic_007,
		// Token: 0x04002742 RID: 10050
		DLG_Mamu_Generic_008,
		// Token: 0x04002743 RID: 10051
		DLG_Mamu_Generic_009,
		// Token: 0x04002744 RID: 10052
		DLG_Mamu_Generic_010,
		// Token: 0x04002745 RID: 10053
		DLG_Mamu_Generic_011,
		// Token: 0x04002746 RID: 10054
		DLG_Mamu_Opp_001,
		// Token: 0x04002747 RID: 10055
		DLG_Mamu_Opp_002,
		// Token: 0x04002748 RID: 10056
		DLG_Mamu_Opp_003,
		// Token: 0x04002749 RID: 10057
		DLG_Mamu_CP_001,
		// Token: 0x0400274A RID: 10058
		DLG_Mamu_CP_002,
		// Token: 0x0400274B RID: 10059
		DLG_Soussho_Generic_001,
		// Token: 0x0400274C RID: 10060
		DLG_Soussho_Generic_002,
		// Token: 0x0400274D RID: 10061
		DLG_Soussho_Generic_003,
		// Token: 0x0400274E RID: 10062
		DLG_Soussho_Generic_004,
		// Token: 0x0400274F RID: 10063
		DLG_Soussho_Generic_005,
		// Token: 0x04002750 RID: 10064
		DLG_Soussho_Generic_006,
		// Token: 0x04002751 RID: 10065
		DLG_Soussho_Generic_007,
		// Token: 0x04002752 RID: 10066
		DLG_Soussho_Generic_008,
		// Token: 0x04002753 RID: 10067
		DLG_Soussho_Generic_009,
		// Token: 0x04002754 RID: 10068
		DLG_Soussho_Generic_010,
		// Token: 0x04002755 RID: 10069
		DLG_Soussho_Generic_011,
		// Token: 0x04002756 RID: 10070
		DLG_Soussho_Opp_001,
		// Token: 0x04002757 RID: 10071
		DLG_Soussho_Opp_002,
		// Token: 0x04002758 RID: 10072
		DLG_Soussho_Opp_003,
		// Token: 0x04002759 RID: 10073
		DLG_Soussho_CP_001,
		// Token: 0x0400275A RID: 10074
		DLG_Soussho_CP_002,
		// Token: 0x0400275B RID: 10075
		DLG_A1_Riley_BurninKonn_D1_0p1_003,
		// Token: 0x0400275C RID: 10076
		DLG_A1_Riley_BurninKonn_D1_0p1_9_004,
		// Token: 0x0400275D RID: 10077
		DLG_A1_Riley_BurninKonn_D4_1p4_1p2_001,
		// Token: 0x0400275E RID: 10078
		DLG_A1_Riley_Mataou_D1_2p1_2_004,
		// Token: 0x0400275F RID: 10079
		DLG_A1_Riley_Mataou_D4_2p4_2_002,
		// Token: 0x04002760 RID: 10080
		DLG_A1_Riley_BurninKonn_D1_3p1_1_016,
		// Token: 0x04002761 RID: 10081
		DLG_A1_Riley_BurninKonn_D6_3p6_1_004,
		// Token: 0x04002762 RID: 10082
		DLG_A1_Riley_BurninKonn_D6_3p6_3_005,
		// Token: 0x04002763 RID: 10083
		DLG_A1_Riley_Hoth_D7_4p8_3_005,
		// Token: 0x04002764 RID: 10084
		DLG_A1_Riley_Anoat_D3_5p3_3_004,
		// Token: 0x04002765 RID: 10085
		DLG_A1_Riley_BurninKonn_D1_6p1_3_004,
		// Token: 0x04002766 RID: 10086
		DLG_A1_Riley_Imperial_D3_6p8_4_005,
		// Token: 0x04002767 RID: 10087
		DLG_A1_Riley_Imperial_D3_6p8_4_024,
		// Token: 0x04002768 RID: 10088
		DLG_A2_Riley_CloudCity_D1_7p1_1_012,
		// Token: 0x04002769 RID: 10089
		DLG_A2_Riley_CloudCity_D1_7p8_5_022,
		// Token: 0x0400276A RID: 10090
		DLG_A2_Riley_Mataou_9p7_007,
		// Token: 0x0400276B RID: 10091
		DLG_A2_Riley_BurninKonn_10p1_010,
		// Token: 0x0400276C RID: 10092
		DLG_A2_Riley_Hoth_11p1_020,
		// Token: 0x0400276D RID: 10093
		DLG_A2_Riley_Anoat_12p8_006,
		// Token: 0x0400276E RID: 10094
		DLG_A2_Riley_Anoat_12p8_007,
		// Token: 0x0400276F RID: 10095
		DLG_A2_Riley_ImperialPrison_D1_13p8_4_004,
		// Token: 0x04002770 RID: 10096
		DLG_A2_Riley_ImperialPrison_Dp1_14p1_1_011,
		// Token: 0x04002771 RID: 10097
		DLG_A2_Riley_ImperialPrison_Dp1_14p8_1_006,
		// Token: 0x04002772 RID: 10098
		DLG_A2_Riley_ImperialPrison_Dp1_14p9_1_029,
		// Token: 0x04002773 RID: 10099
		DLG_Riley_Generic_001,
		// Token: 0x04002774 RID: 10100
		DLG_Riley_Generic_002,
		// Token: 0x04002775 RID: 10101
		DLG_Riley_Generic_003,
		// Token: 0x04002776 RID: 10102
		DLG_Riley_Generic_004,
		// Token: 0x04002777 RID: 10103
		DLG_Riley_Generic_005,
		// Token: 0x04002778 RID: 10104
		DLG_Riley_Generic_006,
		// Token: 0x04002779 RID: 10105
		DLG_Riley_Generic_007,
		// Token: 0x0400277A RID: 10106
		DLG_Riley_Generic_008,
		// Token: 0x0400277B RID: 10107
		DLG_Riley_Generic_009,
		// Token: 0x0400277C RID: 10108
		DLG_Riley_Generic_010,
		// Token: 0x0400277D RID: 10109
		DLG_Riley_Generic_011,
		// Token: 0x0400277E RID: 10110
		DLG_Riley_CP_001,
		// Token: 0x0400277F RID: 10111
		DLG_Riley_CP_002,
		// Token: 0x04002780 RID: 10112
		DLG_GS1_TLM_001,
		// Token: 0x04002781 RID: 10113
		DLG_GS1_TLM_002,
		// Token: 0x04002782 RID: 10114
		DLG_GS1_TLM_003,
		// Token: 0x04002783 RID: 10115
		DLG_GS1_TLM_004,
		// Token: 0x04002784 RID: 10116
		DLG_GS1_TLM_005,
		// Token: 0x04002785 RID: 10117
		DLG_GS1_TLM_006,
		// Token: 0x04002786 RID: 10118
		DLG_GS1_TLM_007,
		// Token: 0x04002787 RID: 10119
		DLG_GS1_TLM_008,
		// Token: 0x04002788 RID: 10120
		DLG_GS1_TLM_009,
		// Token: 0x04002789 RID: 10121
		DLG_GS1_TLM_010,
		// Token: 0x0400278A RID: 10122
		DLG_GS1_TLM_011,
		// Token: 0x0400278B RID: 10123
		DLG_GS1_TLM_012,
		// Token: 0x0400278C RID: 10124
		DLG_GS1_TLM_013,
		// Token: 0x0400278D RID: 10125
		DLG_GS2_TLF_001,
		// Token: 0x0400278E RID: 10126
		DLG_GS2_TLF_002,
		// Token: 0x0400278F RID: 10127
		DLG_GS2_TLF_003,
		// Token: 0x04002790 RID: 10128
		DLG_GS2_TLF_004,
		// Token: 0x04002791 RID: 10129
		DLG_GS2_TLF_005,
		// Token: 0x04002792 RID: 10130
		DLG_GS2_TLF_006,
		// Token: 0x04002793 RID: 10131
		DLG_GS2_TLF_007,
		// Token: 0x04002794 RID: 10132
		DLG_GS2_TLF_008,
		// Token: 0x04002795 RID: 10133
		DLG_GS2_TLF_009,
		// Token: 0x04002796 RID: 10134
		DLG_GS2_TLF_010,
		// Token: 0x04002797 RID: 10135
		DLG_GS2_TLF_011,
		// Token: 0x04002798 RID: 10136
		DLG_GS2_TLF_012,
		// Token: 0x04002799 RID: 10137
		DLG_GS2_TLF_013,
		// Token: 0x0400279A RID: 10138
		DLG_GS3_ISM_001,
		// Token: 0x0400279B RID: 10139
		DLG_GS3_ISM_002,
		// Token: 0x0400279C RID: 10140
		DLG_GS3_ISM_003,
		// Token: 0x0400279D RID: 10141
		DLG_GS3_ISM_004,
		// Token: 0x0400279E RID: 10142
		DLG_GS3_ISM_005,
		// Token: 0x0400279F RID: 10143
		DLG_GS3_ISM_006,
		// Token: 0x040027A0 RID: 10144
		DLG_GS3_ISM_007,
		// Token: 0x040027A1 RID: 10145
		DLG_GS3_ISM_008,
		// Token: 0x040027A2 RID: 10146
		DLG_GS3_ISM_009,
		// Token: 0x040027A3 RID: 10147
		DLG_GS3_ISM_010,
		// Token: 0x040027A4 RID: 10148
		DLG_GS3_ISM_011,
		// Token: 0x040027A5 RID: 10149
		DLG_GS3_ISM_012,
		// Token: 0x040027A6 RID: 10150
		DLG_GS3_ISM_013,
		// Token: 0x040027A7 RID: 10151
		DLG_GS4_ISF_001,
		// Token: 0x040027A8 RID: 10152
		DLG_GS4_ISF_002,
		// Token: 0x040027A9 RID: 10153
		DLG_GS4_ISF_003,
		// Token: 0x040027AA RID: 10154
		DLG_GS4_ISF_004,
		// Token: 0x040027AB RID: 10155
		DLG_GS4_ISF_005,
		// Token: 0x040027AC RID: 10156
		DLG_GS4_ISF_006,
		// Token: 0x040027AD RID: 10157
		DLG_GS4_ISF_007,
		// Token: 0x040027AE RID: 10158
		DLG_GS4_ISF_008,
		// Token: 0x040027AF RID: 10159
		DLG_GS4_ISF_009,
		// Token: 0x040027B0 RID: 10160
		DLG_GS4_ISF_010,
		// Token: 0x040027B1 RID: 10161
		DLG_GS4_ISF_011,
		// Token: 0x040027B2 RID: 10162
		DLG_GS4_ISF_012,
		// Token: 0x040027B3 RID: 10163
		DLG_GS4_ISF_013,
		// Token: 0x040027B4 RID: 10164
		DLG_GS5_RM_001,
		// Token: 0x040027B5 RID: 10165
		DLG_GS5_RM_002,
		// Token: 0x040027B6 RID: 10166
		DLG_GS5_RM_003,
		// Token: 0x040027B7 RID: 10167
		DLG_GS5_RM_004,
		// Token: 0x040027B8 RID: 10168
		DLG_GS5_RM_005,
		// Token: 0x040027B9 RID: 10169
		DLG_GS5_RM_006,
		// Token: 0x040027BA RID: 10170
		DLG_GS5_RM_007,
		// Token: 0x040027BB RID: 10171
		DLG_GS5_RM_008,
		// Token: 0x040027BC RID: 10172
		DLG_GS5_RM_009,
		// Token: 0x040027BD RID: 10173
		DLG_GS5_RM_010,
		// Token: 0x040027BE RID: 10174
		DLG_GS5_RM_011,
		// Token: 0x040027BF RID: 10175
		DLG_GS5_RM_012,
		// Token: 0x040027C0 RID: 10176
		DLG_GS5_RM_013,
		// Token: 0x040027C1 RID: 10177
		DLG_GS6_RF_001,
		// Token: 0x040027C2 RID: 10178
		DLG_GS6_RF_002,
		// Token: 0x040027C3 RID: 10179
		DLG_GS6_RF_003,
		// Token: 0x040027C4 RID: 10180
		DLG_GS6_RF_004,
		// Token: 0x040027C5 RID: 10181
		DLG_GS6_RF_005,
		// Token: 0x040027C6 RID: 10182
		DLG_GS6_RF_006,
		// Token: 0x040027C7 RID: 10183
		DLG_GS6_RF_007,
		// Token: 0x040027C8 RID: 10184
		DLG_GS6_RF_008,
		// Token: 0x040027C9 RID: 10185
		DLG_GS6_RF_009,
		// Token: 0x040027CA RID: 10186
		DLG_GS6_RF_010,
		// Token: 0x040027CB RID: 10187
		DLG_GS6_RF_011,
		// Token: 0x040027CC RID: 10188
		DLG_GS6_RF_012,
		// Token: 0x040027CD RID: 10189
		DLG_GS6_RF_013,
		// Token: 0x040027CE RID: 10190
		DLG_GS7_NM_001,
		// Token: 0x040027CF RID: 10191
		DLG_GS7_NM_002,
		// Token: 0x040027D0 RID: 10192
		DLG_GS7_NM_003,
		// Token: 0x040027D1 RID: 10193
		DLG_GS7_NM_004,
		// Token: 0x040027D2 RID: 10194
		DLG_GS7_NM_005,
		// Token: 0x040027D3 RID: 10195
		DLG_GS7_NM_006,
		// Token: 0x040027D4 RID: 10196
		DLG_GS7_NM_007,
		// Token: 0x040027D5 RID: 10197
		DLG_GS7_NM_008,
		// Token: 0x040027D6 RID: 10198
		DLG_GS7_NM_009,
		// Token: 0x040027D7 RID: 10199
		DLG_GS7_NM_010,
		// Token: 0x040027D8 RID: 10200
		DLG_GS7_NM_011,
		// Token: 0x040027D9 RID: 10201
		DLG_GS7_NM_012,
		// Token: 0x040027DA RID: 10202
		DLG_GS7_NM_013,
		// Token: 0x040027DB RID: 10203
		DLG_GS8_NF_001,
		// Token: 0x040027DC RID: 10204
		DLG_GS8_NF_002,
		// Token: 0x040027DD RID: 10205
		DLG_GS8_NF_003,
		// Token: 0x040027DE RID: 10206
		DLG_GS8_NF_004,
		// Token: 0x040027DF RID: 10207
		DLG_GS8_NF_005,
		// Token: 0x040027E0 RID: 10208
		DLG_GS8_NF_006,
		// Token: 0x040027E1 RID: 10209
		DLG_GS8_NF_007,
		// Token: 0x040027E2 RID: 10210
		DLG_GS8_NF_008,
		// Token: 0x040027E3 RID: 10211
		DLG_GS8_NF_009,
		// Token: 0x040027E4 RID: 10212
		DLG_GS8_NF_010,
		// Token: 0x040027E5 RID: 10213
		DLG_GS8_NF_011,
		// Token: 0x040027E6 RID: 10214
		DLG_GS8_NF_012,
		// Token: 0x040027E7 RID: 10215
		DLG_GS8_NF_013,
		// Token: 0x040027E8 RID: 10216
		DLG_GS9_KM_001,
		// Token: 0x040027E9 RID: 10217
		DLG_GS9_KM_002,
		// Token: 0x040027EA RID: 10218
		DLG_GS9_KM_003,
		// Token: 0x040027EB RID: 10219
		DLG_GS9_KM_004,
		// Token: 0x040027EC RID: 10220
		DLG_GS9_KM_005,
		// Token: 0x040027ED RID: 10221
		DLG_GS9_KM_006,
		// Token: 0x040027EE RID: 10222
		DLG_GS9_KM_007,
		// Token: 0x040027EF RID: 10223
		DLG_GS9_KM_008,
		// Token: 0x040027F0 RID: 10224
		DLG_GS9_KM_009,
		// Token: 0x040027F1 RID: 10225
		DLG_GS9_KM_010,
		// Token: 0x040027F2 RID: 10226
		DLG_GS9_KM_011,
		// Token: 0x040027F3 RID: 10227
		DLG_GS9_KM_012,
		// Token: 0x040027F4 RID: 10228
		DLG_GS9_KM_013,
		// Token: 0x040027F5 RID: 10229
		DLG_GS10_KF_001,
		// Token: 0x040027F6 RID: 10230
		DLG_GS10_KF_002,
		// Token: 0x040027F7 RID: 10231
		DLG_GS10_KF_003,
		// Token: 0x040027F8 RID: 10232
		DLG_GS10_KF_004,
		// Token: 0x040027F9 RID: 10233
		DLG_GS10_KF_005,
		// Token: 0x040027FA RID: 10234
		DLG_GS10_KF_006,
		// Token: 0x040027FB RID: 10235
		DLG_GS10_KF_007,
		// Token: 0x040027FC RID: 10236
		DLG_GS10_KF_008,
		// Token: 0x040027FD RID: 10237
		DLG_GS10_KF_009,
		// Token: 0x040027FE RID: 10238
		DLG_GS10_KF_010,
		// Token: 0x040027FF RID: 10239
		DLG_GS10_KF_011,
		// Token: 0x04002800 RID: 10240
		DLG_GS10_KF_012,
		// Token: 0x04002801 RID: 10241
		DLG_GS10_KF_013,
		// Token: 0x04002802 RID: 10242
		DLG_GS11_IM_001,
		// Token: 0x04002803 RID: 10243
		DLG_GS11_IM_002,
		// Token: 0x04002804 RID: 10244
		DLG_GS11_IM_003,
		// Token: 0x04002805 RID: 10245
		DLG_GS11_IM_004,
		// Token: 0x04002806 RID: 10246
		DLG_GS11_IM_005,
		// Token: 0x04002807 RID: 10247
		DLG_GS11_IM_006,
		// Token: 0x04002808 RID: 10248
		DLG_GS11_IM_007,
		// Token: 0x04002809 RID: 10249
		DLG_GS11_IM_008,
		// Token: 0x0400280A RID: 10250
		DLG_GS11_IM_009,
		// Token: 0x0400280B RID: 10251
		DLG_GS11_IM_010,
		// Token: 0x0400280C RID: 10252
		DLG_GS11_IM_011,
		// Token: 0x0400280D RID: 10253
		DLG_GS11_IM_012,
		// Token: 0x0400280E RID: 10254
		DLG_GS11_IM_013,
		// Token: 0x0400280F RID: 10255
		DLG_GS12_IF_001,
		// Token: 0x04002810 RID: 10256
		DLG_GS12_IF_002,
		// Token: 0x04002811 RID: 10257
		DLG_GS12_IF_003,
		// Token: 0x04002812 RID: 10258
		DLG_GS12_IF_004,
		// Token: 0x04002813 RID: 10259
		DLG_GS12_IF_005,
		// Token: 0x04002814 RID: 10260
		DLG_GS12_IF_006,
		// Token: 0x04002815 RID: 10261
		DLG_GS12_IF_007,
		// Token: 0x04002816 RID: 10262
		DLG_GS12_IF_008,
		// Token: 0x04002817 RID: 10263
		DLG_GS12_IF_009,
		// Token: 0x04002818 RID: 10264
		DLG_GS12_IF_010,
		// Token: 0x04002819 RID: 10265
		DLG_GS12_IF_011,
		// Token: 0x0400281A RID: 10266
		DLG_GS12_IF_012,
		// Token: 0x0400281B RID: 10267
		DLG_GS12_IF_013,
		// Token: 0x0400281C RID: 10268
		DLG_GS13_CM_001,
		// Token: 0x0400281D RID: 10269
		DLG_GS13_CM_002,
		// Token: 0x0400281E RID: 10270
		DLG_GS13_CM_003,
		// Token: 0x0400281F RID: 10271
		DLG_GS13_CM_004,
		// Token: 0x04002820 RID: 10272
		DLG_GS13_CM_005,
		// Token: 0x04002821 RID: 10273
		DLG_GS13_CM_006,
		// Token: 0x04002822 RID: 10274
		DLG_GS13_CM_007,
		// Token: 0x04002823 RID: 10275
		DLG_GS13_CM_008,
		// Token: 0x04002824 RID: 10276
		DLG_GS13_CM_009,
		// Token: 0x04002825 RID: 10277
		DLG_GS13_CM_010,
		// Token: 0x04002826 RID: 10278
		DLG_GS13_CM_011,
		// Token: 0x04002827 RID: 10279
		DLG_GS13_CM_012,
		// Token: 0x04002828 RID: 10280
		DLG_GS13_CM_013,
		// Token: 0x04002829 RID: 10281
		DLG_GS14_CF_001,
		// Token: 0x0400282A RID: 10282
		DLG_GS14_CF_002,
		// Token: 0x0400282B RID: 10283
		DLG_GS14_CF_003,
		// Token: 0x0400282C RID: 10284
		DLG_GS14_CF_004,
		// Token: 0x0400282D RID: 10285
		DLG_GS14_CF_005,
		// Token: 0x0400282E RID: 10286
		DLG_GS14_CF_006,
		// Token: 0x0400282F RID: 10287
		DLG_GS14_CF_007,
		// Token: 0x04002830 RID: 10288
		DLG_GS14_CF_008,
		// Token: 0x04002831 RID: 10289
		DLG_GS14_CF_009,
		// Token: 0x04002832 RID: 10290
		DLG_GS14_CF_010,
		// Token: 0x04002833 RID: 10291
		DLG_GS14_CF_011,
		// Token: 0x04002834 RID: 10292
		DLG_GS14_CF_012,
		// Token: 0x04002835 RID: 10293
		DLG_GS14_CF_013,
		// Token: 0x04002836 RID: 10294
		DLG_GS15_PMD_001,
		// Token: 0x04002837 RID: 10295
		DLG_GS15_PMD_002,
		// Token: 0x04002838 RID: 10296
		DLG_GS15_PMD_003,
		// Token: 0x04002839 RID: 10297
		DLG_GS15_PMD_004,
		// Token: 0x0400283A RID: 10298
		DLG_GS15_PMD_005,
		// Token: 0x0400283B RID: 10299
		DLG_GS15_PMD_006,
		// Token: 0x0400283C RID: 10300
		DLG_GS15_PMD_007,
		// Token: 0x0400283D RID: 10301
		DLG_GS15_PMD_008,
		// Token: 0x0400283E RID: 10302
		DLG_GS15_PMD_009,
		// Token: 0x0400283F RID: 10303
		DLG_GS15_PMD_010,
		// Token: 0x04002840 RID: 10304
		DLG_GS15_PMD_011,
		// Token: 0x04002841 RID: 10305
		DLG_GS15_PMD_012,
		// Token: 0x04002842 RID: 10306
		DLG_GS15_PMD_013,
		// Token: 0x04002843 RID: 10307
		DLG_GS16_TM_001,
		// Token: 0x04002844 RID: 10308
		DLG_GS16_TM_002,
		// Token: 0x04002845 RID: 10309
		DLG_GS16_TM_003,
		// Token: 0x04002846 RID: 10310
		DLG_GS16_TM_004,
		// Token: 0x04002847 RID: 10311
		DLG_GS16_TM_005,
		// Token: 0x04002848 RID: 10312
		DLG_GS16_TM_006,
		// Token: 0x04002849 RID: 10313
		DLG_GS16_TM_007,
		// Token: 0x0400284A RID: 10314
		DLG_GS16_TM_008,
		// Token: 0x0400284B RID: 10315
		DLG_GS16_TM_009,
		// Token: 0x0400284C RID: 10316
		DLG_GS16_TM_010,
		// Token: 0x0400284D RID: 10317
		DLG_GS16_TM_011,
		// Token: 0x0400284E RID: 10318
		DLG_GS16_TM_012,
		// Token: 0x0400284F RID: 10319
		DLG_GS16_TM_013,
		// Token: 0x04002850 RID: 10320
		DLG_CS1_MST_001,
		// Token: 0x04002851 RID: 10321
		DLG_CS1_MST_002,
		// Token: 0x04002852 RID: 10322
		DLG_CS1_MST_003,
		// Token: 0x04002853 RID: 10323
		DLG_CS1_MST_004,
		// Token: 0x04002854 RID: 10324
		DLG_CS1_MST_005,
		// Token: 0x04002855 RID: 10325
		DLG_CS1_MST_006,
		// Token: 0x04002856 RID: 10326
		DLG_CS1_MST_007,
		// Token: 0x04002857 RID: 10327
		DLG_CS1_MST_008,
		// Token: 0x04002858 RID: 10328
		DLG_CS1_MST_009,
		// Token: 0x04002859 RID: 10329
		DLG_CS1_MST_010,
		// Token: 0x0400285A RID: 10330
		DLG_CS1_MST_011,
		// Token: 0x0400285B RID: 10331
		DLG_CS1_MST_012,
		// Token: 0x0400285C RID: 10332
		DLG_CS1_MST_013,
		// Token: 0x0400285D RID: 10333
		DLG_CS1_MST_014,
		// Token: 0x0400285E RID: 10334
		DLG_CS2_FST_001,
		// Token: 0x0400285F RID: 10335
		DLG_CS2_FST_002,
		// Token: 0x04002860 RID: 10336
		DLG_CS2_FST_003,
		// Token: 0x04002861 RID: 10337
		DLG_CS2_FST_004,
		// Token: 0x04002862 RID: 10338
		DLG_CS2_FST_005,
		// Token: 0x04002863 RID: 10339
		DLG_CS2_FST_006,
		// Token: 0x04002864 RID: 10340
		DLG_CS2_FST_007,
		// Token: 0x04002865 RID: 10341
		DLG_CS2_FST_008,
		// Token: 0x04002866 RID: 10342
		DLG_CS2_FST_009,
		// Token: 0x04002867 RID: 10343
		DLG_CS2_FST_010,
		// Token: 0x04002868 RID: 10344
		DLG_CS2_FST_011,
		// Token: 0x04002869 RID: 10345
		DLG_CS2_FST_012,
		// Token: 0x0400286A RID: 10346
		DLG_CS2_FST_013,
		// Token: 0x0400286B RID: 10347
		DLG_CS2_FST_014,
		// Token: 0x0400286C RID: 10348
		DLG_CS3_MIO_001,
		// Token: 0x0400286D RID: 10349
		DLG_CS3_MIO_002,
		// Token: 0x0400286E RID: 10350
		DLG_CS3_MIO_003,
		// Token: 0x0400286F RID: 10351
		DLG_CS3_MIO_004,
		// Token: 0x04002870 RID: 10352
		DLG_CS3_MIO_005,
		// Token: 0x04002871 RID: 10353
		DLG_CS3_MIO_006,
		// Token: 0x04002872 RID: 10354
		DLG_CS3_MIO_007,
		// Token: 0x04002873 RID: 10355
		DLG_CS3_MIO_008,
		// Token: 0x04002874 RID: 10356
		DLG_CS3_MIO_009,
		// Token: 0x04002875 RID: 10357
		DLG_CS3_MIO_010,
		// Token: 0x04002876 RID: 10358
		DLG_CS3_MIO_011,
		// Token: 0x04002877 RID: 10359
		DLG_CS3_MIO_012,
		// Token: 0x04002878 RID: 10360
		DLG_CS3_MIO_013,
		// Token: 0x04002879 RID: 10361
		DLG_CS3_MIO_014,
		// Token: 0x0400287A RID: 10362
		DLG_CS4_FIO_001,
		// Token: 0x0400287B RID: 10363
		DLG_CS4_FIO_002,
		// Token: 0x0400287C RID: 10364
		DLG_CS4_FIO_003,
		// Token: 0x0400287D RID: 10365
		DLG_CS4_FIO_004,
		// Token: 0x0400287E RID: 10366
		DLG_CS4_FIO_005,
		// Token: 0x0400287F RID: 10367
		DLG_CS4_FIO_006,
		// Token: 0x04002880 RID: 10368
		DLG_CS4_FIO_007,
		// Token: 0x04002881 RID: 10369
		DLG_CS4_FIO_008,
		// Token: 0x04002882 RID: 10370
		DLG_CS4_FIO_009,
		// Token: 0x04002883 RID: 10371
		DLG_CS4_FIO_010,
		// Token: 0x04002884 RID: 10372
		DLG_CS4_FIO_011,
		// Token: 0x04002885 RID: 10373
		DLG_CS4_FIO_012,
		// Token: 0x04002886 RID: 10374
		DLG_CS4_FIO_013,
		// Token: 0x04002887 RID: 10375
		DLG_CS4_FIO_014,
		// Token: 0x04002888 RID: 10376
		DLG_CS5_UM_001,
		// Token: 0x04002889 RID: 10377
		DLG_CS5_UM_002,
		// Token: 0x0400288A RID: 10378
		DLG_CS5_UM_003,
		// Token: 0x0400288B RID: 10379
		DLG_CS5_UM_004,
		// Token: 0x0400288C RID: 10380
		DLG_CS5_UM_005,
		// Token: 0x0400288D RID: 10381
		DLG_CS5_UM_006,
		// Token: 0x0400288E RID: 10382
		DLG_CS5_UM_007,
		// Token: 0x0400288F RID: 10383
		DLG_CS5_UM_008,
		// Token: 0x04002890 RID: 10384
		DLG_CS5_UM_009,
		// Token: 0x04002891 RID: 10385
		DLG_CS5_UM_010,
		// Token: 0x04002892 RID: 10386
		DLG_CS5_UM_011,
		// Token: 0x04002893 RID: 10387
		DLG_CS5_UM_012,
		// Token: 0x04002894 RID: 10388
		DLG_CS5_UM_013,
		// Token: 0x04002895 RID: 10389
		DLG_CS5_UM_014,
		// Token: 0x04002896 RID: 10390
		DLG_CS6_UF_001,
		// Token: 0x04002897 RID: 10391
		DLG_CS6_UF_002,
		// Token: 0x04002898 RID: 10392
		DLG_CS6_UF_003,
		// Token: 0x04002899 RID: 10393
		DLG_CS6_UF_004,
		// Token: 0x0400289A RID: 10394
		DLG_CS6_UF_005,
		// Token: 0x0400289B RID: 10395
		DLG_CS6_UF_006,
		// Token: 0x0400289C RID: 10396
		DLG_CS6_UF_007,
		// Token: 0x0400289D RID: 10397
		DLG_CS6_UF_008,
		// Token: 0x0400289E RID: 10398
		DLG_CS6_UF_009,
		// Token: 0x0400289F RID: 10399
		DLG_CS6_UF_010,
		// Token: 0x040028A0 RID: 10400
		DLG_CS6_UF_011,
		// Token: 0x040028A1 RID: 10401
		DLG_CS6_UF_012,
		// Token: 0x040028A2 RID: 10402
		DLG_CS6_UF_013,
		// Token: 0x040028A3 RID: 10403
		DLG_CS6_UF_014,
		// Token: 0x040028A4 RID: 10404
		DLG_CS7_STM_001,
		// Token: 0x040028A5 RID: 10405
		DLG_CS7_STM_002,
		// Token: 0x040028A6 RID: 10406
		DLG_CS7_STM_003,
		// Token: 0x040028A7 RID: 10407
		DLG_CS7_STM_004,
		// Token: 0x040028A8 RID: 10408
		DLG_CS7_STM_005,
		// Token: 0x040028A9 RID: 10409
		DLG_CS7_STM_006,
		// Token: 0x040028AA RID: 10410
		DLG_CS7_STM_007,
		// Token: 0x040028AB RID: 10411
		DLG_CS7_STM_008,
		// Token: 0x040028AC RID: 10412
		DLG_CS7_STM_009,
		// Token: 0x040028AD RID: 10413
		DLG_CS7_STM_010,
		// Token: 0x040028AE RID: 10414
		DLG_CS7_STM_011,
		// Token: 0x040028AF RID: 10415
		DLG_CS7_STM_012,
		// Token: 0x040028B0 RID: 10416
		DLG_CS7_STM_013,
		// Token: 0x040028B1 RID: 10417
		DLG_CS7_STM_014,
		// Token: 0x040028B2 RID: 10418
		DLG_CS8_STF_001,
		// Token: 0x040028B3 RID: 10419
		DLG_CS8_STF_002,
		// Token: 0x040028B4 RID: 10420
		DLG_CS8_STF_003,
		// Token: 0x040028B5 RID: 10421
		DLG_CS8_STF_004,
		// Token: 0x040028B6 RID: 10422
		DLG_CS8_STF_005,
		// Token: 0x040028B7 RID: 10423
		DLG_CS8_STF_006,
		// Token: 0x040028B8 RID: 10424
		DLG_CS8_STF_007,
		// Token: 0x040028B9 RID: 10425
		DLG_CS8_STF_008,
		// Token: 0x040028BA RID: 10426
		DLG_CS8_STF_009,
		// Token: 0x040028BB RID: 10427
		DLG_CS8_STF_010,
		// Token: 0x040028BC RID: 10428
		DLG_CS8_STF_011,
		// Token: 0x040028BD RID: 10429
		DLG_CS8_STF_012,
		// Token: 0x040028BE RID: 10430
		DLG_CS8_STF_013,
		// Token: 0x040028BF RID: 10431
		DLG_CS8_STF_014,
		// Token: 0x040028C0 RID: 10432
		DLG_CS9_SOM_001,
		// Token: 0x040028C1 RID: 10433
		DLG_CS9_SOM_002,
		// Token: 0x040028C2 RID: 10434
		DLG_CS9_SOM_003,
		// Token: 0x040028C3 RID: 10435
		DLG_CS9_SOM_004,
		// Token: 0x040028C4 RID: 10436
		DLG_CS9_SOM_005,
		// Token: 0x040028C5 RID: 10437
		DLG_CS9_SOM_006,
		// Token: 0x040028C6 RID: 10438
		DLG_CS9_SOM_007,
		// Token: 0x040028C7 RID: 10439
		DLG_CS9_SOM_008,
		// Token: 0x040028C8 RID: 10440
		DLG_CS9_SOM_009,
		// Token: 0x040028C9 RID: 10441
		DLG_CS9_SOM_010,
		// Token: 0x040028CA RID: 10442
		DLG_CS9_SOM_011,
		// Token: 0x040028CB RID: 10443
		DLG_CS9_SOM_012,
		// Token: 0x040028CC RID: 10444
		DLG_CS9_SOM_013,
		// Token: 0x040028CD RID: 10445
		DLG_CS9_SOM_014,
		// Token: 0x040028CE RID: 10446
		DLG_CS10_SOF_001,
		// Token: 0x040028CF RID: 10447
		DLG_CS10_SOF_002,
		// Token: 0x040028D0 RID: 10448
		DLG_CS10_SOF_003,
		// Token: 0x040028D1 RID: 10449
		DLG_CS10_SOF_004,
		// Token: 0x040028D2 RID: 10450
		DLG_CS10_SOF_005,
		// Token: 0x040028D3 RID: 10451
		DLG_CS10_SOF_006,
		// Token: 0x040028D4 RID: 10452
		DLG_CS10_SOF_007,
		// Token: 0x040028D5 RID: 10453
		DLG_CS10_SOF_008,
		// Token: 0x040028D6 RID: 10454
		DLG_CS10_SOF_009,
		// Token: 0x040028D7 RID: 10455
		DLG_CS10_SOF_010,
		// Token: 0x040028D8 RID: 10456
		DLG_CS10_SOF_011,
		// Token: 0x040028D9 RID: 10457
		DLG_CS10_SOF_012,
		// Token: 0x040028DA RID: 10458
		DLG_CS10_SOF_013,
		// Token: 0x040028DB RID: 10459
		DLG_CS10_SOF_014,
		// Token: 0x040028DC RID: 10460
		DLG_CS11_BHM_001,
		// Token: 0x040028DD RID: 10461
		DLG_CS11_BHM_002,
		// Token: 0x040028DE RID: 10462
		DLG_CS11_BHM_003,
		// Token: 0x040028DF RID: 10463
		DLG_CS11_BHM_004,
		// Token: 0x040028E0 RID: 10464
		DLG_CS11_BHM_005,
		// Token: 0x040028E1 RID: 10465
		DLG_CS11_BHM_006,
		// Token: 0x040028E2 RID: 10466
		DLG_CS11_BHM_007,
		// Token: 0x040028E3 RID: 10467
		DLG_CS11_BHM_008,
		// Token: 0x040028E4 RID: 10468
		DLG_CS11_BHM_009,
		// Token: 0x040028E5 RID: 10469
		DLG_CS11_BHM_010,
		// Token: 0x040028E6 RID: 10470
		DLG_CS11_BHM_011,
		// Token: 0x040028E7 RID: 10471
		DLG_CS11_BHM_012,
		// Token: 0x040028E8 RID: 10472
		DLG_CS11_BHM_013,
		// Token: 0x040028E9 RID: 10473
		DLG_CS11_BHM_014,
		// Token: 0x040028EA RID: 10474
		DLG_CS12_BHF_001,
		// Token: 0x040028EB RID: 10475
		DLG_CS12_BHF_002,
		// Token: 0x040028EC RID: 10476
		DLG_CS12_BHF_003,
		// Token: 0x040028ED RID: 10477
		DLG_CS12_BHF_004,
		// Token: 0x040028EE RID: 10478
		DLG_CS12_BHF_005,
		// Token: 0x040028EF RID: 10479
		DLG_CS12_BHF_006,
		// Token: 0x040028F0 RID: 10480
		DLG_CS12_BHF_007,
		// Token: 0x040028F1 RID: 10481
		DLG_CS12_BHF_008,
		// Token: 0x040028F2 RID: 10482
		DLG_CS12_BHF_009,
		// Token: 0x040028F3 RID: 10483
		DLG_CS12_BHF_010,
		// Token: 0x040028F4 RID: 10484
		DLG_CS12_BHF_011,
		// Token: 0x040028F5 RID: 10485
		DLG_CS12_BHF_012,
		// Token: 0x040028F6 RID: 10486
		DLG_CS12_BHF_013,
		// Token: 0x040028F7 RID: 10487
		DLG_CS12_BHF_014,
		// Token: 0x040028F8 RID: 10488
		DLG_CS13_LDM_001,
		// Token: 0x040028F9 RID: 10489
		DLG_CS13_LDM_002,
		// Token: 0x040028FA RID: 10490
		DLG_CS13_LDM_003,
		// Token: 0x040028FB RID: 10491
		DLG_CS13_LDM_004,
		// Token: 0x040028FC RID: 10492
		DLG_CS13_LDM_005,
		// Token: 0x040028FD RID: 10493
		DLG_CS13_LDM_006,
		// Token: 0x040028FE RID: 10494
		DLG_CS13_LDM_007,
		// Token: 0x040028FF RID: 10495
		DLG_CS13_LDM_008,
		// Token: 0x04002900 RID: 10496
		DLG_CS13_LDM_009,
		// Token: 0x04002901 RID: 10497
		DLG_CS13_LDM_010,
		// Token: 0x04002902 RID: 10498
		DLG_CS13_LDM_011,
		// Token: 0x04002903 RID: 10499
		DLG_CS13_LDM_012,
		// Token: 0x04002904 RID: 10500
		DLG_CS13_LDM_013,
		// Token: 0x04002905 RID: 10501
		DLG_CS13_LDM_014,
		// Token: 0x04002906 RID: 10502
		DLG_CS14_HDM_001,
		// Token: 0x04002907 RID: 10503
		DLG_CS14_HDM_002,
		// Token: 0x04002908 RID: 10504
		DLG_CS14_HDM_003,
		// Token: 0x04002909 RID: 10505
		DLG_CS14_HDM_004,
		// Token: 0x0400290A RID: 10506
		DLG_CS14_HDM_005,
		// Token: 0x0400290B RID: 10507
		DLG_CS14_HDM_006,
		// Token: 0x0400290C RID: 10508
		DLG_CS14_HDM_007,
		// Token: 0x0400290D RID: 10509
		DLG_CS14_HDM_008,
		// Token: 0x0400290E RID: 10510
		DLG_CS14_HDM_009,
		// Token: 0x0400290F RID: 10511
		DLG_CS14_HDM_010,
		// Token: 0x04002910 RID: 10512
		DLG_CS14_HDM_011,
		// Token: 0x04002911 RID: 10513
		DLG_CS14_HDM_012,
		// Token: 0x04002912 RID: 10514
		DLG_CS14_HDM_013,
		// Token: 0x04002913 RID: 10515
		DLG_CS14_HDM_014,
		// Token: 0x04002914 RID: 10516
		DLG_CS15_AIM_001,
		// Token: 0x04002915 RID: 10517
		DLG_CS15_AIM_002,
		// Token: 0x04002916 RID: 10518
		DLG_CS15_AIM_003,
		// Token: 0x04002917 RID: 10519
		DLG_CS15_AIM_004,
		// Token: 0x04002918 RID: 10520
		DLG_CS15_AIM_005,
		// Token: 0x04002919 RID: 10521
		DLG_CS15_AIM_006,
		// Token: 0x0400291A RID: 10522
		DLG_CS15_AIM_007,
		// Token: 0x0400291B RID: 10523
		DLG_CS15_AIM_008,
		// Token: 0x0400291C RID: 10524
		DLG_CS15_AIM_009,
		// Token: 0x0400291D RID: 10525
		DLG_CS15_AIM_010,
		// Token: 0x0400291E RID: 10526
		DLG_CS15_AIM_011,
		// Token: 0x0400291F RID: 10527
		DLG_CS15_AIM_012,
		// Token: 0x04002920 RID: 10528
		DLG_CS15_AIM_013,
		// Token: 0x04002921 RID: 10529
		DLG_CS15_AIM_014,
		// Token: 0x04002922 RID: 10530
		DLG_CS16_AIF_001,
		// Token: 0x04002923 RID: 10531
		DLG_CS16_AIF_002,
		// Token: 0x04002924 RID: 10532
		DLG_CS16_AIF_003,
		// Token: 0x04002925 RID: 10533
		DLG_CS16_AIF_004,
		// Token: 0x04002926 RID: 10534
		DLG_CS16_AIF_005,
		// Token: 0x04002927 RID: 10535
		DLG_CS16_AIF_006,
		// Token: 0x04002928 RID: 10536
		DLG_CS16_AIF_007,
		// Token: 0x04002929 RID: 10537
		DLG_CS16_AIF_008,
		// Token: 0x0400292A RID: 10538
		DLG_CS16_AIF_009,
		// Token: 0x0400292B RID: 10539
		DLG_CS16_AIF_010,
		// Token: 0x0400292C RID: 10540
		DLG_CS16_AIF_011,
		// Token: 0x0400292D RID: 10541
		DLG_CS16_AIF_012,
		// Token: 0x0400292E RID: 10542
		DLG_CS16_AIF_013,
		// Token: 0x0400292F RID: 10543
		DLG_CS16_AIF_014,
		// Token: 0x04002930 RID: 10544
		DLG_CS17_RM_001,
		// Token: 0x04002931 RID: 10545
		DLG_CS17_RM_002,
		// Token: 0x04002932 RID: 10546
		DLG_CS17_RM_003,
		// Token: 0x04002933 RID: 10547
		DLG_CS17_RM_004,
		// Token: 0x04002934 RID: 10548
		DLG_CS17_RM_005,
		// Token: 0x04002935 RID: 10549
		DLG_CS17_RM_006,
		// Token: 0x04002936 RID: 10550
		DLG_CS17_RM_007,
		// Token: 0x04002937 RID: 10551
		DLG_CS17_RM_008,
		// Token: 0x04002938 RID: 10552
		DLG_CS17_RM_009,
		// Token: 0x04002939 RID: 10553
		DLG_CS17_RM_010,
		// Token: 0x0400293A RID: 10554
		DLG_CS17_RM_011,
		// Token: 0x0400293B RID: 10555
		DLG_CS17_RM_012,
		// Token: 0x0400293C RID: 10556
		DLG_CS17_RM_013,
		// Token: 0x0400293D RID: 10557
		DLG_CS17_RM_014,
		// Token: 0x0400293E RID: 10558
		DLG_CS18_RF_001,
		// Token: 0x0400293F RID: 10559
		DLG_CS18_RF_002,
		// Token: 0x04002940 RID: 10560
		DLG_CS18_RF_003,
		// Token: 0x04002941 RID: 10561
		DLG_CS18_RF_004,
		// Token: 0x04002942 RID: 10562
		DLG_CS18_RF_005,
		// Token: 0x04002943 RID: 10563
		DLG_CS18_RF_006,
		// Token: 0x04002944 RID: 10564
		DLG_CS18_RF_007,
		// Token: 0x04002945 RID: 10565
		DLG_CS18_RF_008,
		// Token: 0x04002946 RID: 10566
		DLG_CS18_RF_009,
		// Token: 0x04002947 RID: 10567
		DLG_CS18_RF_010,
		// Token: 0x04002948 RID: 10568
		DLG_CS18_RF_011,
		// Token: 0x04002949 RID: 10569
		DLG_CS18_RF_012,
		// Token: 0x0400294A RID: 10570
		DLG_CS18_RF_013,
		// Token: 0x0400294B RID: 10571
		DLG_CS18_RF_014,
		// Token: 0x0400294C RID: 10572
		DLG_AS1_TT_001,
		// Token: 0x0400294D RID: 10573
		DLG_AS1_TT_002,
		// Token: 0x0400294E RID: 10574
		DLG_AS1_TT_003,
		// Token: 0x0400294F RID: 10575
		DLG_AS1_TT_004,
		// Token: 0x04002950 RID: 10576
		DLG_AS1_TT_005,
		// Token: 0x04002951 RID: 10577
		DLG_AS1_TT_006,
		// Token: 0x04002952 RID: 10578
		DLG_AS1_TT_007,
		// Token: 0x04002953 RID: 10579
		DLG_AS1_TT_008,
		// Token: 0x04002954 RID: 10580
		DLG_AS1_TT_009,
		// Token: 0x04002955 RID: 10581
		DLG_AS1_TT_010,
		// Token: 0x04002956 RID: 10582
		DLG_AS1_TT_011,
		// Token: 0x04002957 RID: 10583
		DLG_AS1_TT_012,
		// Token: 0x04002958 RID: 10584
		DLG_AS2_TG_001,
		// Token: 0x04002959 RID: 10585
		DLG_AS2_TG_002,
		// Token: 0x0400295A RID: 10586
		DLG_AS2_TG_003,
		// Token: 0x0400295B RID: 10587
		DLG_AS2_TG_004,
		// Token: 0x0400295C RID: 10588
		DLG_AS2_TG_005,
		// Token: 0x0400295D RID: 10589
		DLG_AS2_TG_006,
		// Token: 0x0400295E RID: 10590
		DLG_AS2_TG_007,
		// Token: 0x0400295F RID: 10591
		DLG_AS2_TG_008,
		// Token: 0x04002960 RID: 10592
		DLG_AS2_TG_Grunts_001,
		// Token: 0x04002961 RID: 10593
		DLG_AS2_TG_Grunts_002,
		// Token: 0x04002962 RID: 10594
		DLG_AS2_TG_Grunts_003,
		// Token: 0x04002963 RID: 10595
		DLG_AS2_TG_Grunts_004,
		// Token: 0x04002964 RID: 10596
		DLG_AS2_TG_Grunts_005,
		// Token: 0x04002965 RID: 10597
		DLG_AS2_TG_Grunts_006,
		// Token: 0x04002966 RID: 10598
		DLG_AS2_TG_Grunts_007,
		// Token: 0x04002967 RID: 10599
		DLG_AS2_TG_Grunts_008,
		// Token: 0x04002968 RID: 10600
		DLG_AS2_TG_Grunts_009,
		// Token: 0x04002969 RID: 10601
		DLG_AS2_TG_Grunts_010,
		// Token: 0x0400296A RID: 10602
		DLG_AS2_TG_Grunts_011,
		// Token: 0x0400296B RID: 10603
		DLG_AS2_TG_Grunts_012,
		// Token: 0x0400296C RID: 10604
		DLG_AS3_AD_001,
		// Token: 0x0400296D RID: 10605
		DLG_AS3_AD_002,
		// Token: 0x0400296E RID: 10606
		DLG_AS3_AD_003,
		// Token: 0x0400296F RID: 10607
		DLG_AS3_AD_004,
		// Token: 0x04002970 RID: 10608
		DLG_AS3_AD_005,
		// Token: 0x04002971 RID: 10609
		DLG_AS3_AD_006,
		// Token: 0x04002972 RID: 10610
		DLG_AS3_AD_007,
		// Token: 0x04002973 RID: 10611
		DLG_AS3_AD_008,
		// Token: 0x04002974 RID: 10612
		DLG_AS3_AD_009,
		// Token: 0x04002975 RID: 10613
		DLG_AS3_AD_010,
		// Token: 0x04002976 RID: 10614
		DLG_AS3_AD_011,
		// Token: 0x04002977 RID: 10615
		DLG_AS3_AD_012,
		// Token: 0x04002978 RID: 10616
		DLG_AS4_GT_001,
		// Token: 0x04002979 RID: 10617
		DLG_AS4_GT_002,
		// Token: 0x0400297A RID: 10618
		DLG_AS4_GT_003,
		// Token: 0x0400297B RID: 10619
		DLG_AS4_GT_004,
		// Token: 0x0400297C RID: 10620
		DLG_AS4_GT_005,
		// Token: 0x0400297D RID: 10621
		DLG_AS4_GT_006,
		// Token: 0x0400297E RID: 10622
		DLG_AS4_GT_007,
		// Token: 0x0400297F RID: 10623
		DLG_AS4_GT_008,
		// Token: 0x04002980 RID: 10624
		DLG_AS4_GT_Grunts_001,
		// Token: 0x04002981 RID: 10625
		DLG_AS4_GT_Grunts_002,
		// Token: 0x04002982 RID: 10626
		DLG_AS4_GT_Grunts_003,
		// Token: 0x04002983 RID: 10627
		DLG_AS4_GT_Grunts_004,
		// Token: 0x04002984 RID: 10628
		DLG_AS4_GT_Grunts_005,
		// Token: 0x04002985 RID: 10629
		DLG_AS4_GT_Grunts_006,
		// Token: 0x04002986 RID: 10630
		DLG_AS4_GT_Grunts_007,
		// Token: 0x04002987 RID: 10631
		DLG_AS4_GT_Grunts_008,
		// Token: 0x04002988 RID: 10632
		DLG_AS4_GT_Grunts_009,
		// Token: 0x04002989 RID: 10633
		DLG_AS4_GT_Grunts_010,
		// Token: 0x0400298A RID: 10634
		DLG_AS4_GT_Grunts_011,
		// Token: 0x0400298B RID: 10635
		DLG_AS4_GT_Grunts_012,
		// Token: 0x0400298C RID: 10636
		DLG_AS5_RG_001,
		// Token: 0x0400298D RID: 10637
		DLG_AS5_RG_002,
		// Token: 0x0400298E RID: 10638
		DLG_AS5_RG_003,
		// Token: 0x0400298F RID: 10639
		DLG_AS5_RG_004,
		// Token: 0x04002990 RID: 10640
		DLG_AS5_RG_005,
		// Token: 0x04002991 RID: 10641
		DLG_AS5_RG_006,
		// Token: 0x04002992 RID: 10642
		DLG_AS5_RG_007,
		// Token: 0x04002993 RID: 10643
		DLG_AS5_RG_008,
		// Token: 0x04002994 RID: 10644
		DLG_AS5_RG_Grunts_001,
		// Token: 0x04002995 RID: 10645
		DLG_AS5_RG_Grunts_002,
		// Token: 0x04002996 RID: 10646
		DLG_AS5_RG_Grunts_003,
		// Token: 0x04002997 RID: 10647
		DLG_AS5_RG_Grunts_004,
		// Token: 0x04002998 RID: 10648
		DLG_AS5_RG_Grunts_005,
		// Token: 0x04002999 RID: 10649
		DLG_AS5_RG_Grunts_006,
		// Token: 0x0400299A RID: 10650
		DLG_AS5_RG_Grunts_007,
		// Token: 0x0400299B RID: 10651
		DLG_AS5_RG_Grunts_008,
		// Token: 0x0400299C RID: 10652
		DLG_AS5_RG_Grunts_009,
		// Token: 0x0400299D RID: 10653
		DLG_AS5_RG_Grunts_010,
		// Token: 0x0400299E RID: 10654
		DLG_AS5_RG_Grunts_011,
		// Token: 0x0400299F RID: 10655
		DLG_AS5_RG_Grunts_012,
		// Token: 0x040029A0 RID: 10656
		DLG_AS6_GH_001,
		// Token: 0x040029A1 RID: 10657
		DLG_AS6_GH_002,
		// Token: 0x040029A2 RID: 10658
		DLG_AS6_GH_003,
		// Token: 0x040029A3 RID: 10659
		DLG_AS6_GH_004,
		// Token: 0x040029A4 RID: 10660
		DLG_AS6_GH_005,
		// Token: 0x040029A5 RID: 10661
		DLG_AS6_GH_006,
		// Token: 0x040029A6 RID: 10662
		DLG_AS6_GH_007,
		// Token: 0x040029A7 RID: 10663
		DLG_AS6_GH_008,
		// Token: 0x040029A8 RID: 10664
		DLG_AS6_GH_Grunts_001,
		// Token: 0x040029A9 RID: 10665
		DLG_AS6_GH_Grunts_002,
		// Token: 0x040029AA RID: 10666
		DLG_AS6_GH_Grunts_003,
		// Token: 0x040029AB RID: 10667
		DLG_AS6_GH_Grunts_004,
		// Token: 0x040029AC RID: 10668
		DLG_AS6_GH_Grunts_005,
		// Token: 0x040029AD RID: 10669
		DLG_AS6_GH_Grunts_006,
		// Token: 0x040029AE RID: 10670
		DLG_AS6_GH_Grunts_007,
		// Token: 0x040029AF RID: 10671
		DLG_AS6_GH_Grunts_008,
		// Token: 0x040029B0 RID: 10672
		DLG_AS6_GH_Grunts_009,
		// Token: 0x040029B1 RID: 10673
		DLG_AS6_GH_Grunts_010,
		// Token: 0x040029B2 RID: 10674
		DLG_AS6_GH_Grunts_011,
		// Token: 0x040029B3 RID: 10675
		DLG_AS6_GH_Grunts_012,
		// Token: 0x040029B4 RID: 10676
		DLG_AS7_HH_001,
		// Token: 0x040029B5 RID: 10677
		DLG_AS7_HH_002,
		// Token: 0x040029B6 RID: 10678
		DLG_AS7_HH_003,
		// Token: 0x040029B7 RID: 10679
		DLG_AS7_HH_004,
		// Token: 0x040029B8 RID: 10680
		DLG_AS7_HH_005,
		// Token: 0x040029B9 RID: 10681
		DLG_AS7_HH_006,
		// Token: 0x040029BA RID: 10682
		DLG_AS7_HH_007,
		// Token: 0x040029BB RID: 10683
		DLG_AS7_HH_008,
		// Token: 0x040029BC RID: 10684
		DLG_AS7_HH_009,
		// Token: 0x040029BD RID: 10685
		DLG_AS7_HH_010,
		// Token: 0x040029BE RID: 10686
		DLG_AS7_HH_011,
		// Token: 0x040029BF RID: 10687
		DLG_AS7_HH_012,
		// Token: 0x040029C0 RID: 10688
		DLG_AS8_UG_001,
		// Token: 0x040029C1 RID: 10689
		DLG_AS8_UG_002,
		// Token: 0x040029C2 RID: 10690
		DLG_AS8_UG_003,
		// Token: 0x040029C3 RID: 10691
		DLG_AS8_UG_004,
		// Token: 0x040029C4 RID: 10692
		DLG_AS8_UG_005,
		// Token: 0x040029C5 RID: 10693
		DLG_AS8_UG_006,
		// Token: 0x040029C6 RID: 10694
		DLG_AS8_UG_007,
		// Token: 0x040029C7 RID: 10695
		DLG_AS8_UG_008,
		// Token: 0x040029C8 RID: 10696
		DLG_AS8_UG_Grunts_001,
		// Token: 0x040029C9 RID: 10697
		DLG_AS8_UG_Grunts_002,
		// Token: 0x040029CA RID: 10698
		DLG_AS8_UG_Grunts_003,
		// Token: 0x040029CB RID: 10699
		DLG_AS8_UG_Grunts_004,
		// Token: 0x040029CC RID: 10700
		DLG_AS8_UG_Grunts_005,
		// Token: 0x040029CD RID: 10701
		DLG_AS8_UG_Grunts_006,
		// Token: 0x040029CE RID: 10702
		DLG_AS8_UG_Grunts_007,
		// Token: 0x040029CF RID: 10703
		DLG_AS8_UG_Grunts_008,
		// Token: 0x040029D0 RID: 10704
		DLG_AS8_UG_Grunts_009,
		// Token: 0x040029D1 RID: 10705
		DLG_AS8_UG_Grunts_010,
		// Token: 0x040029D2 RID: 10706
		DLG_AS8_UG_Grunts_011,
		// Token: 0x040029D3 RID: 10707
		DLG_AS8_UG_Grunts_012,
		// Token: 0x040029D4 RID: 10708
		DLG_AS9_UO_001_001,
		// Token: 0x040029D5 RID: 10709
		DLG_AS9_UO_001_002,
		// Token: 0x040029D6 RID: 10710
		DLG_AS9_UO_001_003,
		// Token: 0x040029D7 RID: 10711
		DLG_AS9_UO_001_004,
		// Token: 0x040029D8 RID: 10712
		DLG_AS9_UO_001_005,
		// Token: 0x040029D9 RID: 10713
		DLG_AS9_UO_001_006,
		// Token: 0x040029DA RID: 10714
		DLG_AS9_UO_001_007,
		// Token: 0x040029DB RID: 10715
		DLG_AS9_UO_001_008,
		// Token: 0x040029DC RID: 10716
		DLG_AS9_UO_Grunts_001,
		// Token: 0x040029DD RID: 10717
		DLG_AS9_UO_Grunts_002,
		// Token: 0x040029DE RID: 10718
		DLG_AS9_UO_Grunts_003,
		// Token: 0x040029DF RID: 10719
		DLG_AS9_UO_Grunts_004,
		// Token: 0x040029E0 RID: 10720
		DLG_AS9_UO_Grunts_005,
		// Token: 0x040029E1 RID: 10721
		DLG_AS9_UO_Grunts_006,
		// Token: 0x040029E2 RID: 10722
		DLG_AS9_UO_Grunts_007,
		// Token: 0x040029E3 RID: 10723
		DLG_AS9_UO_Grunts_008,
		// Token: 0x040029E4 RID: 10724
		DLG_AS9_UO_Grunts_009,
		// Token: 0x040029E5 RID: 10725
		DLG_AS9_UO_Grunts_010,
		// Token: 0x040029E6 RID: 10726
		DLG_AS9_UO_Grunts_011,
		// Token: 0x040029E7 RID: 10727
		DLG_AS9_UO_Grunts_012,
		// Token: 0x040029E8 RID: 10728
		DLG_AS10_HD_001,
		// Token: 0x040029E9 RID: 10729
		DLG_AS10_HD_002,
		// Token: 0x040029EA RID: 10730
		DLG_AS10_HD_003,
		// Token: 0x040029EB RID: 10731
		DLG_AS10_HD_004,
		// Token: 0x040029EC RID: 10732
		DLG_AS10_HD_005,
		// Token: 0x040029ED RID: 10733
		DLG_AS10_HD_006,
		// Token: 0x040029EE RID: 10734
		DLG_AS10_HD_007,
		// Token: 0x040029EF RID: 10735
		DLG_AS10_HD_008,
		// Token: 0x040029F0 RID: 10736
		DLG_AS10_HD_Grunts_001,
		// Token: 0x040029F1 RID: 10737
		DLG_AS10_HD_Grunts_002,
		// Token: 0x040029F2 RID: 10738
		DLG_AS10_HD_Grunts_003,
		// Token: 0x040029F3 RID: 10739
		DLG_AS10_HD_Grunts_004,
		// Token: 0x040029F4 RID: 10740
		DLG_AS10_HD_Grunts_005,
		// Token: 0x040029F5 RID: 10741
		DLG_AS10_HD_Grunts_006,
		// Token: 0x040029F6 RID: 10742
		DLG_AS10_HD_Grunts_007,
		// Token: 0x040029F7 RID: 10743
		DLG_AS10_HD_Grunts_008,
		// Token: 0x040029F8 RID: 10744
		DLG_AS10_HD_Grunts_009,
		// Token: 0x040029F9 RID: 10745
		DLG_AS10_HD_Grunts_010,
		// Token: 0x040029FA RID: 10746
		DLG_AS10_HD_Grunts_011,
		// Token: 0x040029FB RID: 10747
		DLG_AS10_HD_Grunts_012,
		// Token: 0x040029FC RID: 10748
		DLG_AS11_LD_001,
		// Token: 0x040029FD RID: 10749
		DLG_AS11_LD_002,
		// Token: 0x040029FE RID: 10750
		DLG_AS11_LD_003,
		// Token: 0x040029FF RID: 10751
		DLG_AS11_LD_004,
		// Token: 0x04002A00 RID: 10752
		DLG_AS11_LD_005,
		// Token: 0x04002A01 RID: 10753
		DLG_AS11_LD_006,
		// Token: 0x04002A02 RID: 10754
		DLG_AS11_LD_007,
		// Token: 0x04002A03 RID: 10755
		DLG_AS11_LD_008,
		// Token: 0x04002A04 RID: 10756
		DLG_AS11_LD_009,
		// Token: 0x04002A05 RID: 10757
		DLG_AS11_LD_010,
		// Token: 0x04002A06 RID: 10758
		DLG_AS11_LD_011,
		// Token: 0x04002A07 RID: 10759
		DLG_AS11_LD_012,
		// Token: 0x04002A08 RID: 10760
		DLG_AS12_SW_001,
		// Token: 0x04002A09 RID: 10761
		DLG_AS12_SW_002,
		// Token: 0x04002A0A RID: 10762
		DLG_AS12_SW_003,
		// Token: 0x04002A0B RID: 10763
		DLG_AS12_SW_004,
		// Token: 0x04002A0C RID: 10764
		DLG_AS12_SW_005,
		// Token: 0x04002A0D RID: 10765
		DLG_AS12_SW_006,
		// Token: 0x04002A0E RID: 10766
		DLG_AS12_SW_007,
		// Token: 0x04002A0F RID: 10767
		DLG_AS12_SW_008,
		// Token: 0x04002A10 RID: 10768
		DLG_AS12_SW_Grunts_001,
		// Token: 0x04002A11 RID: 10769
		DLG_AS12_SW_Grunts_002,
		// Token: 0x04002A12 RID: 10770
		DLG_AS12_SW_Grunts_003,
		// Token: 0x04002A13 RID: 10771
		DLG_AS12_SW_Grunts_004,
		// Token: 0x04002A14 RID: 10772
		DLG_AS12_SW_Grunts_005,
		// Token: 0x04002A15 RID: 10773
		DLG_AS12_SW_Grunts_006,
		// Token: 0x04002A16 RID: 10774
		DLG_AS12_SW_Grunts_007,
		// Token: 0x04002A17 RID: 10775
		DLG_AS12_SW_Grunts_008,
		// Token: 0x04002A18 RID: 10776
		DLG_AS12_SW_Grunts_009,
		// Token: 0x04002A19 RID: 10777
		DLG_AS12_SW_Grunts_010,
		// Token: 0x04002A1A RID: 10778
		DLG_AS12_SW_Grunts_011,
		// Token: 0x04002A1B RID: 10779
		DLG_AS12_SW_Grunts_012,
		// Token: 0x04002A1C RID: 10780
		DLG_AS13_KU_001,
		// Token: 0x04002A1D RID: 10781
		DLG_AS13_KU_002,
		// Token: 0x04002A1E RID: 10782
		DLG_AS13_KU_003,
		// Token: 0x04002A1F RID: 10783
		DLG_AS13_KU_004,
		// Token: 0x04002A20 RID: 10784
		DLG_AS13_KU_005,
		// Token: 0x04002A21 RID: 10785
		DLG_AS13_KU_006,
		// Token: 0x04002A22 RID: 10786
		DLG_AS13_KU_007,
		// Token: 0x04002A23 RID: 10787
		DLG_AS13_KU_008,
		// Token: 0x04002A24 RID: 10788
		DLG_AS13_KU_Grunts_001,
		// Token: 0x04002A25 RID: 10789
		DLG_AS13_KU_Grunts_002,
		// Token: 0x04002A26 RID: 10790
		DLG_AS13_KU_Grunts_003,
		// Token: 0x04002A27 RID: 10791
		DLG_AS13_KU_Grunts_004,
		// Token: 0x04002A28 RID: 10792
		DLG_AS13_KU_Grunts_005,
		// Token: 0x04002A29 RID: 10793
		DLG_AS13_KU_Grunts_006,
		// Token: 0x04002A2A RID: 10794
		DLG_AS13_KU_Grunts_007,
		// Token: 0x04002A2B RID: 10795
		DLG_AS13_KU_Grunts_008,
		// Token: 0x04002A2C RID: 10796
		DLG_AS13_KU_Grunts_009,
		// Token: 0x04002A2D RID: 10797
		DLG_AS13_KU_Grunts_010,
		// Token: 0x04002A2E RID: 10798
		DLG_AS13_KU_Grunts_011,
		// Token: 0x04002A2F RID: 10799
		DLG_AS13_KU_Grunts_012,
		// Token: 0x04002A30 RID: 10800
		DLG_Stinger_Imperial_001,
		// Token: 0x04002A31 RID: 10801
		DLG_Blank,
		// Token: 0x04002A32 RID: 10802
		DLG_Shortpaw_Generic_003,
		// Token: 0x04002A33 RID: 10803
		DLG_Riley_CP_004,
		// Token: 0x04002A34 RID: 10804
		DLG_Stinger_01,
		// Token: 0x04002A35 RID: 10805
		DLG_Stinger_02,
		// Token: 0x04002A36 RID: 10806
		DLG_Stinger_03,
		// Token: 0x04002A37 RID: 10807
		DLG_Stinger_04,
		// Token: 0x04002A38 RID: 10808
		DLG_Stinger_05,
		// Token: 0x04002A39 RID: 10809
		DLG_Stinger_06,
		// Token: 0x04002A3A RID: 10810
		DLG_Stinger_07,
		// Token: 0x04002A3B RID: 10811
		DLG_Stinger_08,
		// Token: 0x04002A3C RID: 10812
		DLG_Stinger_09,
		// Token: 0x04002A3D RID: 10813
		DLG_Stinger_10,
		// Token: 0x04002A3E RID: 10814
		DLG_Stinger_11,
		// Token: 0x04002A3F RID: 10815
		DLG_Stinger_12,
		// Token: 0x04002A40 RID: 10816
		DLG_A1_Shortpaw_BurninKonn_D1_0p1_2_003_comm,
		// Token: 0x04002A41 RID: 10817
		DLG_A1_Shortpaw_Mataou_D1_2p1_1_009_comm,
		// Token: 0x04002A42 RID: 10818
		DLG_A1_Shortpaw_Mataou_D5_2p5_1_001_comm,
		// Token: 0x04002A43 RID: 10819
		DLG_A1_Shortpaw_Hoth_D4_4p4_1_001_comm,
		// Token: 0x04002A44 RID: 10820
		DLG_A2_Shortpaw_BurninKonn_10p4_1_013_comm,
		// Token: 0x04002A45 RID: 10821
		DLG_A2_Shortpaw_ImperialPrison_Dp1_14p9_1_021_comm,
		// Token: 0x04002A46 RID: 10822
		DLG_Shortpaw_Generic_001_comm,
		// Token: 0x04002A47 RID: 10823
		DLG_Shortpaw_Generic_002_comm,
		// Token: 0x04002A48 RID: 10824
		DLG_Shortpaw_Generic_004_comm,
		// Token: 0x04002A49 RID: 10825
		DLG_Shortpaw_Generic_005_comm,
		// Token: 0x04002A4A RID: 10826
		DLG_Shortpaw_Generic_006_comm,
		// Token: 0x04002A4B RID: 10827
		DLG_Shortpaw_Generic_007_comm,
		// Token: 0x04002A4C RID: 10828
		DLG_Shortpaw_Generic_008_comm,
		// Token: 0x04002A4D RID: 10829
		DLG_Shortpaw_Opp_001_comm,
		// Token: 0x04002A4E RID: 10830
		DLG_Shortpaw_Opp_002_comm,
		// Token: 0x04002A4F RID: 10831
		DLG_Shortpaw_CP_001_comm,
		// Token: 0x04002A50 RID: 10832
		DLG_Shortpaw_CP_002_comm,
		// Token: 0x04002A51 RID: 10833
		DLG_A1_Leeka_Mataou_D1_2p1_1_006_comm,
		// Token: 0x04002A52 RID: 10834
		DLG_A1_Leeka_Mataou_D1_2p1_1_018_comm,
		// Token: 0x04002A53 RID: 10835
		DLG_A1_Leeka_Mataou_D5_2p5_4_003_comm,
		// Token: 0x04002A54 RID: 10836
		DLG_Leeka_Generic_001_comm,
		// Token: 0x04002A55 RID: 10837
		DLG_Leeka_Generic_002_comm,
		// Token: 0x04002A56 RID: 10838
		DLG_Leeka_Generic_003_comm,
		// Token: 0x04002A57 RID: 10839
		DLG_Leeka_Generic_004_comm,
		// Token: 0x04002A58 RID: 10840
		DLG_Leeka_Generic_005_comm,
		// Token: 0x04002A59 RID: 10841
		DLG_Leeka_Generic_006_comm,
		// Token: 0x04002A5A RID: 10842
		DLG_Leeka_Generic_007_comm,
		// Token: 0x04002A5B RID: 10843
		DLG_Leeka_Generic_008_comm,
		// Token: 0x04002A5C RID: 10844
		DLG_Leeka_Generic_009_comm,
		// Token: 0x04002A5D RID: 10845
		DLG_Leeka_Generic_010_comm,
		// Token: 0x04002A5E RID: 10846
		DLG_Leeka_Opp_001_comm,
		// Token: 0x04002A5F RID: 10847
		DLG_Leeka_Opp_002_comm,
		// Token: 0x04002A60 RID: 10848
		DLG_Leeka_Opp_003_comm,
		// Token: 0x04002A61 RID: 10849
		DLG_Leeka_CP_001_comm,
		// Token: 0x04002A62 RID: 10850
		DLG_Leeka_CP_002_comm,
		// Token: 0x04002A63 RID: 10851
		DLG_A1_Bastion_Anoat_D1_5p1_1_003_comm,
		// Token: 0x04002A64 RID: 10852
		DLG_A1_Bastion_Anoat_D8_5p8_1_001_comm,
		// Token: 0x04002A65 RID: 10853
		DLG_A1_Bastion_Anoat_D11_5p11_5_020_comm,
		// Token: 0x04002A66 RID: 10854
		DLG_A2_Bastion_Anoat_12p8_053_comm,
		// Token: 0x04002A67 RID: 10855
		DLG_A2_Bastion_ImperialPrison_D1_13p1_2_004_comm,
		// Token: 0x04002A68 RID: 10856
		DLG_A2_Bastion_ImperialPrison_Dp1_14p9_1_030_comm,
		// Token: 0x04002A69 RID: 10857
		DLG_Bastion_Generic_001_comm,
		// Token: 0x04002A6A RID: 10858
		DLG_Bastion_Generic_002_comm,
		// Token: 0x04002A6B RID: 10859
		DLG_Bastion_Generic_003_comm,
		// Token: 0x04002A6C RID: 10860
		DLG_Bastion_Generic_004_comm,
		// Token: 0x04002A6D RID: 10861
		DLG_Bastion_Generic_005_comm,
		// Token: 0x04002A6E RID: 10862
		DLG_Bastion_Generic_006_comm,
		// Token: 0x04002A6F RID: 10863
		DLG_Bastion_Generic_007_comm,
		// Token: 0x04002A70 RID: 10864
		DLG_Bastion_Generic_008_comm,
		// Token: 0x04002A71 RID: 10865
		DLG_Bastion_Opp_001_comm,
		// Token: 0x04002A72 RID: 10866
		DLG_Bastion_Opp_002_comm,
		// Token: 0x04002A73 RID: 10867
		DLG_Bastion_CP_001_comm,
		// Token: 0x04002A74 RID: 10868
		DLG_Bastion_CP_002_comm,
		// Token: 0x04002A75 RID: 10869
		DLG_A1_Okuvim_Mataou_D7_5p7_2_001_comm,
		// Token: 0x04002A76 RID: 10870
		DLG_A1_Okuvim_Mataou_D7_5p7_3_001_comm,
		// Token: 0x04002A77 RID: 10871
		DLG_A2_Okuvim_ImperialPrison_D1_13p7_2_001_comm,
		// Token: 0x04002A78 RID: 10872
		DLG_Okuvim_Generic_001_comm,
		// Token: 0x04002A79 RID: 10873
		DLG_Okuvim_Generic_002_comm,
		// Token: 0x04002A7A RID: 10874
		DLG_Okuvim_Generic_003_comm,
		// Token: 0x04002A7B RID: 10875
		DLG_Okuvim_Generic_004_comm,
		// Token: 0x04002A7C RID: 10876
		DLG_Okuvim_Generic_005_comm,
		// Token: 0x04002A7D RID: 10877
		DLG_Okuvim_Generic_006_comm,
		// Token: 0x04002A7E RID: 10878
		DLG_Okuvim_Generic_007_comm,
		// Token: 0x04002A7F RID: 10879
		DLG_Okuvim_Generic_008_comm,
		// Token: 0x04002A80 RID: 10880
		DLG_Okuvim_Generic_009_comm,
		// Token: 0x04002A81 RID: 10881
		DLG_Okuvim_Generic_010_comm,
		// Token: 0x04002A82 RID: 10882
		DLG_Okuvim_Opp_001_comm,
		// Token: 0x04002A83 RID: 10883
		DLG_Okuvim_Opp_002_comm,
		// Token: 0x04002A84 RID: 10884
		DLG_Okuvim_Opp_003_comm,
		// Token: 0x04002A85 RID: 10885
		DLG_Okuvim_CP_001_comm,
		// Token: 0x04002A86 RID: 10886
		DLG_Okuvim_CP_002_comm,
		// Token: 0x04002A87 RID: 10887
		DLG_A2_Majesty_Anoat_8p8_016_comm,
		// Token: 0x04002A88 RID: 10888
		DLG_A2_Majesty_Anoat_8p8_021_comm,
		// Token: 0x04002A89 RID: 10889
		DLG_A2_Majesty_Anoat_12p7_004_comm,
		// Token: 0x04002A8A RID: 10890
		DLG_A2_Majesty_Anoat_12p8_024_comm,
		// Token: 0x04002A8B RID: 10891
		DLG_A2_Majesty_ImperialPrison_Dp1_14p6_2_002_comm,
		// Token: 0x04002A8C RID: 10892
		DLG_A2_Majesty_ImperialPrison_Dp1_14p9_1_025_comm,
		// Token: 0x04002A8D RID: 10893
		DLG_Majesty_Generic_001_comm,
		// Token: 0x04002A8E RID: 10894
		DLG_Majesty_Generic_002_comm,
		// Token: 0x04002A8F RID: 10895
		DLG_Majesty_Generic_003_comm,
		// Token: 0x04002A90 RID: 10896
		DLG_Majesty_Generic_004_comm,
		// Token: 0x04002A91 RID: 10897
		DLG_Majesty_Generic_005_comm,
		// Token: 0x04002A92 RID: 10898
		DLG_Majesty_Generic_006_comm,
		// Token: 0x04002A93 RID: 10899
		DLG_Majesty_Generic_007_comm,
		// Token: 0x04002A94 RID: 10900
		DLG_Majesty_Generic_008_comm,
		// Token: 0x04002A95 RID: 10901
		DLG_Majesty_Opp_001_comm,
		// Token: 0x04002A96 RID: 10902
		DLG_Majesty_Opp_002_comm,
		// Token: 0x04002A97 RID: 10903
		DLG_Majesty_CP_001_comm,
		// Token: 0x04002A98 RID: 10904
		DLG_Majesty_CP_002_comm,
		// Token: 0x04002A99 RID: 10905
		DLG_A2_Corto_Anoat_D1_8p1_1_002_comm,
		// Token: 0x04002A9A RID: 10906
		DLG_A2_Corto_Anoat_D2_8p2_1_003_comm,
		// Token: 0x04002A9B RID: 10907
		DLG_A2_Corto_Anoat_8p7_004_comm,
		// Token: 0x04002A9C RID: 10908
		DLG_A2_Corto_Hoth_11p7_007_comm,
		// Token: 0x04002A9D RID: 10909
		DLG_A2_Corto_Anoat_12p5_019_comm,
		// Token: 0x04002A9E RID: 10910
		DLG_A2_Corto_ImperialPrison_D1_13p6_2_007_comm,
		// Token: 0x04002A9F RID: 10911
		DLG_Corto_Generic_001_comm,
		// Token: 0x04002AA0 RID: 10912
		DLG_Corto_Generic_002_comm,
		// Token: 0x04002AA1 RID: 10913
		DLG_Corto_Generic_003_comm,
		// Token: 0x04002AA2 RID: 10914
		DLG_Corto_Generic_004_comm,
		// Token: 0x04002AA3 RID: 10915
		DLG_Corto_Generic_005_comm,
		// Token: 0x04002AA4 RID: 10916
		DLG_Corto_Generic_006_comm,
		// Token: 0x04002AA5 RID: 10917
		DLG_Corto_Generic_007_comm,
		// Token: 0x04002AA6 RID: 10918
		DLG_Corto_Generic_008_comm,
		// Token: 0x04002AA7 RID: 10919
		DLG_Corto_Opp_001_comm,
		// Token: 0x04002AA8 RID: 10920
		DLG_Corto_Opp_002_comm,
		// Token: 0x04002AA9 RID: 10921
		DLG_Corto_CP_001_comm,
		// Token: 0x04002AAA RID: 10922
		DLG_Corto_CP_002_comm,
		// Token: 0x04002AAB RID: 10923
		DLG_A2_Deathstick_Mataou_9p1_005_comm,
		// Token: 0x04002AAC RID: 10924
		DLG_A2_Deathstick_Mataou_9p8_044_comm,
		// Token: 0x04002AAD RID: 10925
		DLG_A2_Deathstick_Hoth_11p8_036_comm,
		// Token: 0x04002AAE RID: 10926
		DLG_A2_Deathstick_Anoat_018_comm,
		// Token: 0x04002AAF RID: 10927
		DLG_A2_Deathstick_ImperialPrison_D1_13p5_2_005_comm,
		// Token: 0x04002AB0 RID: 10928
		DLG_A2_Deathstick_ImperialPrison_D1_14p9_1_027_comm,
		// Token: 0x04002AB1 RID: 10929
		DLG_Deathstick_Generic_001_comm,
		// Token: 0x04002AB2 RID: 10930
		DLG_Deathstick_Generic_002_comm,
		// Token: 0x04002AB3 RID: 10931
		DLG_Deathstick_Generic_003_comm,
		// Token: 0x04002AB4 RID: 10932
		DLG_Deathstick_Generic_004_comm,
		// Token: 0x04002AB5 RID: 10933
		DLG_Deathstick_Generic_005_comm,
		// Token: 0x04002AB6 RID: 10934
		DLG_Deathstick_Generic_006_comm,
		// Token: 0x04002AB7 RID: 10935
		DLG_Deathstick_Generic_007_comm,
		// Token: 0x04002AB8 RID: 10936
		DLG_Deathstick_Generic_008_comm,
		// Token: 0x04002AB9 RID: 10937
		DLG_Deathstick_Opp_001_comm,
		// Token: 0x04002ABA RID: 10938
		DLG_Deathstick_Opp_002_comm,
		// Token: 0x04002ABB RID: 10939
		DLG_Deathstick_CP_001_comm,
		// Token: 0x04002ABC RID: 10940
		DLG_Deathstick_CP_002_comm,
		// Token: 0x04002ABD RID: 10941
		DLG_A2_Cyst_Mataou_9p1_004_comm,
		// Token: 0x04002ABE RID: 10942
		DLG_A2_Cyst_Mataou_9p5_011_comm,
		// Token: 0x04002ABF RID: 10943
		DLG_A2_Cyst_Mataou_9p8_028_comm,
		// Token: 0x04002AC0 RID: 10944
		DLG_Cyst_Generic_001_comm,
		// Token: 0x04002AC1 RID: 10945
		DLG_Cyst_Generic_002_comm,
		// Token: 0x04002AC2 RID: 10946
		DLG_Cyst_Generic_003_comm,
		// Token: 0x04002AC3 RID: 10947
		DLG_Cyst_Generic_004_comm,
		// Token: 0x04002AC4 RID: 10948
		DLG_Cyst_Generic_005_comm,
		// Token: 0x04002AC5 RID: 10949
		DLG_Cyst_Generic_006_comm,
		// Token: 0x04002AC6 RID: 10950
		DLG_Cyst_Generic_007_comm,
		// Token: 0x04002AC7 RID: 10951
		DLG_Cyst_Generic_008_comm,
		// Token: 0x04002AC8 RID: 10952
		DLG_Cyst_Generic_009_comm,
		// Token: 0x04002AC9 RID: 10953
		DLG_Cyst_Generic_010_comm,
		// Token: 0x04002ACA RID: 10954
		DLG_Cyst_Opp_001_comm,
		// Token: 0x04002ACB RID: 10955
		DLG_Cyst_Opp_002_comm,
		// Token: 0x04002ACC RID: 10956
		DLG_Cyst_Opp_003_comm,
		// Token: 0x04002ACD RID: 10957
		DLG_Cyst_CP_001_comm,
		// Token: 0x04002ACE RID: 10958
		DLG_Cyst_CP_002_comm,
		// Token: 0x04002ACF RID: 10959
		DLG_A1_Happy_BurninKonn_D1_0p1_11_001_comm,
		// Token: 0x04002AD0 RID: 10960
		DLG_A1_Happy_BurninKonn_D1_0p1_11_008_comm,
		// Token: 0x04002AD1 RID: 10961
		DLG_A1_Happy_Hoth_D1_4p1_1_006_comm,
		// Token: 0x04002AD2 RID: 10962
		DLG_A1_Happy_Hoth_D1_4p1_1_022_comm,
		// Token: 0x04002AD3 RID: 10963
		DLG_A1_Happy_Hoth_D7_4p8_3_001_comm,
		// Token: 0x04002AD4 RID: 10964
		DLG_A1_Happy_BurninKonn_D1_6p1_1_018_comm,
		// Token: 0x04002AD5 RID: 10965
		DLG_A1_Happy_Imperial_D3_6p8_1_010_comm,
		// Token: 0x04002AD6 RID: 10966
		DLG_Happy_Generic_001_comm,
		// Token: 0x04002AD7 RID: 10967
		DLG_Happy_Generic_002_comm,
		// Token: 0x04002AD8 RID: 10968
		DLG_Happy_Generic_003_comm,
		// Token: 0x04002AD9 RID: 10969
		DLG_Happy_Generic_004_comm,
		// Token: 0x04002ADA RID: 10970
		DLG_Happy_Generic_005_comm,
		// Token: 0x04002ADB RID: 10971
		DLG_Happy_Generic_006_comm,
		// Token: 0x04002ADC RID: 10972
		DLG_Happy_Generic_007_comm,
		// Token: 0x04002ADD RID: 10973
		DLG_Happy_Generic_008_comm,
		// Token: 0x04002ADE RID: 10974
		DLG_Happy_Generic_009_comm,
		// Token: 0x04002ADF RID: 10975
		DLG_Happy_CP_001_comm,
		// Token: 0x04002AE0 RID: 10976
		DLG_Happy_CP_002_comm,
		// Token: 0x04002AE1 RID: 10977
		DLG_A1_Adelhard_BurninKonn_D4_1p4_2_004_comm,
		// Token: 0x04002AE2 RID: 10978
		DLG_A1_Adelhard_BurninKonn_D4_1p4_2_006_comm,
		// Token: 0x04002AE3 RID: 10979
		DLG_A1_Adelhard_Anoat_D1_5p1_1_001_comm,
		// Token: 0x04002AE4 RID: 10980
		DLG_A1_Adelhard_Anoat_D1_5p1_1_002_comm,
		// Token: 0x04002AE5 RID: 10981
		DLG_A2_Adelhard_ImperialPrison_Dp1_14p8_2_002_comm,
		// Token: 0x04002AE6 RID: 10982
		DLG_A1_Leia_Imperial_D3_6p8_3_8_comm,
		// Token: 0x04002AE7 RID: 10983
		DLG_A1_Leia_Imperial_D3_6p8_3_9_comm,
		// Token: 0x04002AE8 RID: 10984
		DLG_A1_Leia_Imperial_D3_6p8_3_13_comm,
		// Token: 0x04002AE9 RID: 10985
		DLG_A1_Leia_Imperial_D3_6p8_3_14_comm,
		// Token: 0x04002AEA RID: 10986
		DLG_A1_Leia_Imperial_D3_6p8_3_15_comm,
		// Token: 0x04002AEB RID: 10987
		DLG_A2_Loathe_Anoat_8p5_010_comm,
		// Token: 0x04002AEC RID: 10988
		DLG_A2_Loathe_Anoat_9p1_001_comm,
		// Token: 0x04002AED RID: 10989
		DLG_A2_Loathe_Mataou_9p4_010_comm,
		// Token: 0x04002AEE RID: 10990
		DLG_A2_Loathe_Mataou_9p8_004_comm,
		// Token: 0x04002AEF RID: 10991
		DLG_A2_Loathe_Anoat_12p8_017_comm,
		// Token: 0x04002AF0 RID: 10992
		DLG_A2_Loathe_ImperialPrison_Dp1_14p4_3_004_comm,
		// Token: 0x04002AF1 RID: 10993
		DLG_A2_Loathe_ImperialPrison_Dp1_14p5_3_009_comm,
		// Token: 0x04002AF2 RID: 10994
		DLG_Loathe_Generic_001_comm,
		// Token: 0x04002AF3 RID: 10995
		DLG_Loathe_Generic_002_comm,
		// Token: 0x04002AF4 RID: 10996
		DLG_Loathe_Generic_003_comm,
		// Token: 0x04002AF5 RID: 10997
		DLG_Loathe_Generic_004_comm,
		// Token: 0x04002AF6 RID: 10998
		DLG_Loathe_Generic_005_comm,
		// Token: 0x04002AF7 RID: 10999
		DLG_Loathe_Generic_006_comm,
		// Token: 0x04002AF8 RID: 11000
		DLG_Loathe_Generic_007_comm,
		// Token: 0x04002AF9 RID: 11001
		DLG_Loathe_Generic_008_comm,
		// Token: 0x04002AFA RID: 11002
		DLG_Loathe_Generic_009_comm,
		// Token: 0x04002AFB RID: 11003
		DLG_Loathe_CP_001_comm,
		// Token: 0x04002AFC RID: 11004
		DLG_Loathe_CP_002_comm,
		// Token: 0x04002AFD RID: 11005
		DLG_A2_Bragh_Anoat_12p6_018_comm,
		// Token: 0x04002AFE RID: 11006
		DLG_A2_Bragh_Anoat_12p6_023_comm,
		// Token: 0x04002AFF RID: 11007
		DLG_A2_Bragh_ImperialPrison_Dp1_14p1_2_001_comm,
		// Token: 0x04002B00 RID: 11008
		DLG_A2_Bragh_ImperialPrison_Dp1_14p1_2_002_comm,
		// Token: 0x04002B01 RID: 11009
		DLG_A2_Bragh_ImperialPrison_Dp1_14p2_2_001_comm,
		// Token: 0x04002B02 RID: 11010
		DLG_A2_Bragh_ImperialPrison_Dp1_14p4_2_001_comm,
		// Token: 0x04002B03 RID: 11011
		DLG_A2_Bragh_ImperialPrison_Dp1_14p6_1_001_comm,
		// Token: 0x04002B04 RID: 11012
		DLG_A2_Bragh_ImperialPrison_Dp1_14p8_2_010_comm,
		// Token: 0x04002B05 RID: 11013
		DLG_Bragh_Barks_001_comm,
		// Token: 0x04002B06 RID: 11014
		DLG_Bragh_Barks_002_comm,
		// Token: 0x04002B07 RID: 11015
		DLG_FS_Shelish_Hoth_DS1_003_comm,
		// Token: 0x04002B08 RID: 11016
		DLG_FS_Shelish_Hoth_DS1_012_comm,
		// Token: 0x04002B09 RID: 11017
		DLG_FS_Shelish_Hoth_DS1_026_comm,
		// Token: 0x04002B0A RID: 11018
		DLG_FS_Shelish_Anoat_DS3_004_comm,
		// Token: 0x04002B0B RID: 11019
		DLG_FS_Shelish_Anoat_DS3_025_comm,
		// Token: 0x04002B0C RID: 11020
		DLG_FS_Shelish_CloudCity_DS4_019_comm,
		// Token: 0x04002B0D RID: 11021
		DLG_FS_Shelish_Hoth_DS5_011_comm,
		// Token: 0x04002B0E RID: 11022
		DLG_FS_Shelish_Hoth_DS5_028_comm,
		// Token: 0x04002B0F RID: 11023
		DLG_Shelish_Generic_001_comm,
		// Token: 0x04002B10 RID: 11024
		DLG_Shelish_Generic_002_comm,
		// Token: 0x04002B11 RID: 11025
		DLG_Shelish_Generic_003_comm,
		// Token: 0x04002B12 RID: 11026
		DLG_Shelish_Generic_004_comm,
		// Token: 0x04002B13 RID: 11027
		DLG_Shelish_Generic_005_comm,
		// Token: 0x04002B14 RID: 11028
		DLG_Shelish_Generic_006_comm,
		// Token: 0x04002B15 RID: 11029
		DLG_Shelish_Generic_007_comm,
		// Token: 0x04002B16 RID: 11030
		DLG_Shelish_Generic_008_comm,
		// Token: 0x04002B17 RID: 11031
		DLG_Shelish_CP_001_comm,
		// Token: 0x04002B18 RID: 11032
		DLG_Shelish_CP_002_comm,
		// Token: 0x04002B19 RID: 11033
		DLG_LS_Xiath_Mataou_LS1_001_comm,
		// Token: 0x04002B1A RID: 11034
		DLG_LS_Xiath_Mataou_LS1_007_comm,
		// Token: 0x04002B1B RID: 11035
		DLG_LS_Xiath_Mataou_LS2_003_comm,
		// Token: 0x04002B1C RID: 11036
		DLG_LS_Xiath_CloudCity_LS3_025_comm,
		// Token: 0x04002B1D RID: 11037
		DLG_LS_Xiath_Anoat_LS4_006_comm,
		// Token: 0x04002B1E RID: 11038
		DLG_LS_Xiath_BurninKonn_LS5_008_comm,
		// Token: 0x04002B1F RID: 11039
		DLG_LS_Xiath_BurninKonn_LS5_036_comm,
		// Token: 0x04002B20 RID: 11040
		DLG_Xiath_Generic_001_comm,
		// Token: 0x04002B21 RID: 11041
		DLG_Xiath_Generic_002_comm,
		// Token: 0x04002B22 RID: 11042
		DLG_Xiath_Generic_003_comm,
		// Token: 0x04002B23 RID: 11043
		DLG_Xiath_Generic_004_comm,
		// Token: 0x04002B24 RID: 11044
		DLG_Xiath_Generic_005_comm,
		// Token: 0x04002B25 RID: 11045
		DLG_Xiath_Generic_006_comm,
		// Token: 0x04002B26 RID: 11046
		DLG_Xiath_Generic_007_comm,
		// Token: 0x04002B27 RID: 11047
		DLG_Xiath_Generic_008_comm,
		// Token: 0x04002B28 RID: 11048
		DLG_Xiath_Generic_009_comm,
		// Token: 0x04002B29 RID: 11049
		DLG_Xiath_CP_001_comm,
		// Token: 0x04002B2A RID: 11050
		DLG_Xiath_CP_002_comm,
		// Token: 0x04002B2B RID: 11051
		DLG_Thenn_Generic_001_comm,
		// Token: 0x04002B2C RID: 11052
		DLG_Thenn_Generic_002_comm,
		// Token: 0x04002B2D RID: 11053
		DLG_Thenn_Generic_003_comm,
		// Token: 0x04002B2E RID: 11054
		DLG_Thenn_Generic_004_comm,
		// Token: 0x04002B2F RID: 11055
		DLG_Thenn_Generic_005_comm,
		// Token: 0x04002B30 RID: 11056
		DLG_Thenn_Generic_006_comm,
		// Token: 0x04002B31 RID: 11057
		DLG_Thenn_Generic_007_comm,
		// Token: 0x04002B32 RID: 11058
		DLG_Thenn_Generic_008_comm,
		// Token: 0x04002B33 RID: 11059
		DLG_Thenn_Generic_009_comm,
		// Token: 0x04002B34 RID: 11060
		DLG_Thenn_Generic_010_comm,
		// Token: 0x04002B35 RID: 11061
		DLG_Thenn_Generic_011_comm,
		// Token: 0x04002B36 RID: 11062
		DLG_Thenn_Opp_001_comm,
		// Token: 0x04002B37 RID: 11063
		DLG_Thenn_Opp_002_comm,
		// Token: 0x04002B38 RID: 11064
		DLG_Thenn_Opp_003_comm,
		// Token: 0x04002B39 RID: 11065
		DLG_Thenn_CP_001_comm,
		// Token: 0x04002B3A RID: 11066
		DLG_Thenn_CP_002_comm,
		// Token: 0x04002B3B RID: 11067
		DLG_Mamu_Generic_001_comm,
		// Token: 0x04002B3C RID: 11068
		DLG_Mamu_Generic_002_comm,
		// Token: 0x04002B3D RID: 11069
		DLG_Mamu_Generic_003_comm,
		// Token: 0x04002B3E RID: 11070
		DLG_Mamu_Generic_004_comm,
		// Token: 0x04002B3F RID: 11071
		DLG_Mamu_Generic_005_comm,
		// Token: 0x04002B40 RID: 11072
		DLG_Mamu_Generic_006_comm,
		// Token: 0x04002B41 RID: 11073
		DLG_Mamu_Generic_007_comm,
		// Token: 0x04002B42 RID: 11074
		DLG_Mamu_Generic_008_comm,
		// Token: 0x04002B43 RID: 11075
		DLG_Mamu_Generic_009_comm,
		// Token: 0x04002B44 RID: 11076
		DLG_Mamu_Generic_010_comm,
		// Token: 0x04002B45 RID: 11077
		DLG_Mamu_Generic_011_comm,
		// Token: 0x04002B46 RID: 11078
		DLG_Mamu_Opp_001_comm,
		// Token: 0x04002B47 RID: 11079
		DLG_Mamu_Opp_002_comm,
		// Token: 0x04002B48 RID: 11080
		DLG_Mamu_Opp_003_comm,
		// Token: 0x04002B49 RID: 11081
		DLG_Mamu_CP_001_comm,
		// Token: 0x04002B4A RID: 11082
		DLG_Mamu_CP_002_comm,
		// Token: 0x04002B4B RID: 11083
		DLG_Soussho_Generic_001_comm,
		// Token: 0x04002B4C RID: 11084
		DLG_Soussho_Generic_002_comm,
		// Token: 0x04002B4D RID: 11085
		DLG_Soussho_Generic_003_comm,
		// Token: 0x04002B4E RID: 11086
		DLG_Soussho_Generic_004_comm,
		// Token: 0x04002B4F RID: 11087
		DLG_Soussho_Generic_005_comm,
		// Token: 0x04002B50 RID: 11088
		DLG_Soussho_Generic_006_comm,
		// Token: 0x04002B51 RID: 11089
		DLG_Soussho_Generic_007_comm,
		// Token: 0x04002B52 RID: 11090
		DLG_Soussho_Generic_008_comm,
		// Token: 0x04002B53 RID: 11091
		DLG_Soussho_Generic_009_comm,
		// Token: 0x04002B54 RID: 11092
		DLG_Soussho_Generic_010_comm,
		// Token: 0x04002B55 RID: 11093
		DLG_Soussho_Generic_011_comm,
		// Token: 0x04002B56 RID: 11094
		DLG_Soussho_Opp_001_comm,
		// Token: 0x04002B57 RID: 11095
		DLG_Soussho_Opp_002_comm,
		// Token: 0x04002B58 RID: 11096
		DLG_Soussho_Opp_003_comm,
		// Token: 0x04002B59 RID: 11097
		DLG_Soussho_CP_001_comm,
		// Token: 0x04002B5A RID: 11098
		DLG_Soussho_CP_002_comm,
		// Token: 0x04002B5B RID: 11099
		DLG_A1_Riley_BurninKonn_D1_0p1_003_comm,
		// Token: 0x04002B5C RID: 11100
		DLG_A1_Riley_BurninKonn_D1_0p1_9_004_comm,
		// Token: 0x04002B5D RID: 11101
		DLG_A1_Riley_BurninKonn_D4_1p4_1p2_001_comm,
		// Token: 0x04002B5E RID: 11102
		DLG_A1_Riley_Mataou_D1_2p1_2_004_comm,
		// Token: 0x04002B5F RID: 11103
		DLG_A1_Riley_Mataou_D4_2p4_2_002_comm,
		// Token: 0x04002B60 RID: 11104
		DLG_A1_Riley_BurninKonn_D1_3p1_1_016_comm,
		// Token: 0x04002B61 RID: 11105
		DLG_A1_Riley_BurninKonn_D6_3p6_1_004_comm,
		// Token: 0x04002B62 RID: 11106
		DLG_A1_Riley_BurninKonn_D6_3p6_3_005_comm,
		// Token: 0x04002B63 RID: 11107
		DLG_A1_Riley_Hoth_D7_4p8_3_005_comm,
		// Token: 0x04002B64 RID: 11108
		DLG_A1_Riley_Anoat_D3_5p3_3_004_comm,
		// Token: 0x04002B65 RID: 11109
		DLG_A1_Riley_BurninKonn_D1_6p1_3_004_comm,
		// Token: 0x04002B66 RID: 11110
		DLG_A1_Riley_Imperial_D3_6p8_4_005_comm,
		// Token: 0x04002B67 RID: 11111
		DLG_A1_Riley_Imperial_D3_6p8_4_024_comm,
		// Token: 0x04002B68 RID: 11112
		DLG_A2_Riley_CloudCity_D1_7p1_1_012_comm,
		// Token: 0x04002B69 RID: 11113
		DLG_A2_Riley_CloudCity_D1_7p8_5_022_comm,
		// Token: 0x04002B6A RID: 11114
		DLG_A2_Riley_Mataou_9p7_007_comm,
		// Token: 0x04002B6B RID: 11115
		DLG_A2_Riley_BurninKonn_10p1_010_comm,
		// Token: 0x04002B6C RID: 11116
		DLG_A2_Riley_Hoth_11p1_020_comm,
		// Token: 0x04002B6D RID: 11117
		DLG_A2_Riley_Anoat_12p8_006_comm,
		// Token: 0x04002B6E RID: 11118
		DLG_A2_Riley_Anoat_12p8_007_comm,
		// Token: 0x04002B6F RID: 11119
		DLG_A2_Riley_ImperialPrison_D1_13p8_4_004_comm,
		// Token: 0x04002B70 RID: 11120
		DLG_A2_Riley_ImperialPrison_Dp1_14p1_1_011_comm,
		// Token: 0x04002B71 RID: 11121
		DLG_A2_Riley_ImperialPrison_Dp1_14p8_1_006_comm,
		// Token: 0x04002B72 RID: 11122
		DLG_A2_Riley_ImperialPrison_Dp1_14p9_1_029_comm,
		// Token: 0x04002B73 RID: 11123
		DLG_Riley_Generic_001_comm,
		// Token: 0x04002B74 RID: 11124
		DLG_Riley_Generic_002_comm,
		// Token: 0x04002B75 RID: 11125
		DLG_Riley_Generic_003_comm,
		// Token: 0x04002B76 RID: 11126
		DLG_Riley_Generic_004_comm,
		// Token: 0x04002B77 RID: 11127
		DLG_Riley_Generic_005_comm,
		// Token: 0x04002B78 RID: 11128
		DLG_Riley_Generic_006_comm,
		// Token: 0x04002B79 RID: 11129
		DLG_Riley_Generic_007_comm,
		// Token: 0x04002B7A RID: 11130
		DLG_Riley_Generic_008_comm,
		// Token: 0x04002B7B RID: 11131
		DLG_Riley_Generic_009_comm,
		// Token: 0x04002B7C RID: 11132
		DLG_Riley_Generic_010_comm,
		// Token: 0x04002B7D RID: 11133
		DLG_Riley_Generic_011_comm,
		// Token: 0x04002B7E RID: 11134
		DLG_Riley_CP_001_comm,
		// Token: 0x04002B7F RID: 11135
		DLG_Riley_CP_002_comm,
		// Token: 0x04002B80 RID: 11136
		DLG_GS1_TLM_001_comm,
		// Token: 0x04002B81 RID: 11137
		DLG_GS1_TLM_002_comm,
		// Token: 0x04002B82 RID: 11138
		DLG_GS1_TLM_003_comm,
		// Token: 0x04002B83 RID: 11139
		DLG_GS1_TLM_004_comm,
		// Token: 0x04002B84 RID: 11140
		DLG_GS1_TLM_005_comm,
		// Token: 0x04002B85 RID: 11141
		DLG_GS1_TLM_006_comm,
		// Token: 0x04002B86 RID: 11142
		DLG_GS1_TLM_007_comm,
		// Token: 0x04002B87 RID: 11143
		DLG_GS1_TLM_008_comm,
		// Token: 0x04002B88 RID: 11144
		DLG_GS1_TLM_009_comm,
		// Token: 0x04002B89 RID: 11145
		DLG_GS1_TLM_010_comm,
		// Token: 0x04002B8A RID: 11146
		DLG_GS1_TLM_011_comm,
		// Token: 0x04002B8B RID: 11147
		DLG_GS1_TLM_012_comm,
		// Token: 0x04002B8C RID: 11148
		DLG_GS1_TLM_013_comm,
		// Token: 0x04002B8D RID: 11149
		DLG_GS2_TLF_001_comm,
		// Token: 0x04002B8E RID: 11150
		DLG_GS2_TLF_002_comm,
		// Token: 0x04002B8F RID: 11151
		DLG_GS2_TLF_003_comm,
		// Token: 0x04002B90 RID: 11152
		DLG_GS2_TLF_004_comm,
		// Token: 0x04002B91 RID: 11153
		DLG_GS2_TLF_005_comm,
		// Token: 0x04002B92 RID: 11154
		DLG_GS2_TLF_006_comm,
		// Token: 0x04002B93 RID: 11155
		DLG_GS2_TLF_007_comm,
		// Token: 0x04002B94 RID: 11156
		DLG_GS2_TLF_008_comm,
		// Token: 0x04002B95 RID: 11157
		DLG_GS2_TLF_009_comm,
		// Token: 0x04002B96 RID: 11158
		DLG_GS2_TLF_010_comm,
		// Token: 0x04002B97 RID: 11159
		DLG_GS2_TLF_011_comm,
		// Token: 0x04002B98 RID: 11160
		DLG_GS2_TLF_012_comm,
		// Token: 0x04002B99 RID: 11161
		DLG_GS2_TLF_013_comm,
		// Token: 0x04002B9A RID: 11162
		DLG_GS3_ISM_001_comm,
		// Token: 0x04002B9B RID: 11163
		DLG_GS3_ISM_002_comm,
		// Token: 0x04002B9C RID: 11164
		DLG_GS3_ISM_003_comm,
		// Token: 0x04002B9D RID: 11165
		DLG_GS3_ISM_004_comm,
		// Token: 0x04002B9E RID: 11166
		DLG_GS3_ISM_005_comm,
		// Token: 0x04002B9F RID: 11167
		DLG_GS3_ISM_006_comm,
		// Token: 0x04002BA0 RID: 11168
		DLG_GS3_ISM_007_comm,
		// Token: 0x04002BA1 RID: 11169
		DLG_GS3_ISM_008_comm,
		// Token: 0x04002BA2 RID: 11170
		DLG_GS3_ISM_009_comm,
		// Token: 0x04002BA3 RID: 11171
		DLG_GS3_ISM_010_comm,
		// Token: 0x04002BA4 RID: 11172
		DLG_GS3_ISM_011_comm,
		// Token: 0x04002BA5 RID: 11173
		DLG_GS3_ISM_012_comm,
		// Token: 0x04002BA6 RID: 11174
		DLG_GS3_ISM_013_comm,
		// Token: 0x04002BA7 RID: 11175
		DLG_GS4_ISF_001_comm,
		// Token: 0x04002BA8 RID: 11176
		DLG_GS4_ISF_002_comm,
		// Token: 0x04002BA9 RID: 11177
		DLG_GS4_ISF_003_comm,
		// Token: 0x04002BAA RID: 11178
		DLG_GS4_ISF_004_comm,
		// Token: 0x04002BAB RID: 11179
		DLG_GS4_ISF_005_comm,
		// Token: 0x04002BAC RID: 11180
		DLG_GS4_ISF_006_comm,
		// Token: 0x04002BAD RID: 11181
		DLG_GS4_ISF_007_comm,
		// Token: 0x04002BAE RID: 11182
		DLG_GS4_ISF_008_comm,
		// Token: 0x04002BAF RID: 11183
		DLG_GS4_ISF_009_comm,
		// Token: 0x04002BB0 RID: 11184
		DLG_GS4_ISF_010_comm,
		// Token: 0x04002BB1 RID: 11185
		DLG_GS4_ISF_011_comm,
		// Token: 0x04002BB2 RID: 11186
		DLG_GS4_ISF_012_comm,
		// Token: 0x04002BB3 RID: 11187
		DLG_GS4_ISF_013_comm,
		// Token: 0x04002BB4 RID: 11188
		DLG_GS5_RM_001_comm,
		// Token: 0x04002BB5 RID: 11189
		DLG_GS5_RM_002_comm,
		// Token: 0x04002BB6 RID: 11190
		DLG_GS5_RM_003_comm,
		// Token: 0x04002BB7 RID: 11191
		DLG_GS5_RM_004_comm,
		// Token: 0x04002BB8 RID: 11192
		DLG_GS5_RM_005_comm,
		// Token: 0x04002BB9 RID: 11193
		DLG_GS5_RM_006_comm,
		// Token: 0x04002BBA RID: 11194
		DLG_GS5_RM_007_comm,
		// Token: 0x04002BBB RID: 11195
		DLG_GS5_RM_008_comm,
		// Token: 0x04002BBC RID: 11196
		DLG_GS5_RM_009_comm,
		// Token: 0x04002BBD RID: 11197
		DLG_GS5_RM_010_comm,
		// Token: 0x04002BBE RID: 11198
		DLG_GS5_RM_011_comm,
		// Token: 0x04002BBF RID: 11199
		DLG_GS5_RM_012_comm,
		// Token: 0x04002BC0 RID: 11200
		DLG_GS5_RM_013_comm,
		// Token: 0x04002BC1 RID: 11201
		DLG_GS6_RF_001_comm,
		// Token: 0x04002BC2 RID: 11202
		DLG_GS6_RF_002_comm,
		// Token: 0x04002BC3 RID: 11203
		DLG_GS6_RF_003_comm,
		// Token: 0x04002BC4 RID: 11204
		DLG_GS6_RF_004_comm,
		// Token: 0x04002BC5 RID: 11205
		DLG_GS6_RF_005_comm,
		// Token: 0x04002BC6 RID: 11206
		DLG_GS6_RF_006_comm,
		// Token: 0x04002BC7 RID: 11207
		DLG_GS6_RF_007_comm,
		// Token: 0x04002BC8 RID: 11208
		DLG_GS6_RF_008_comm,
		// Token: 0x04002BC9 RID: 11209
		DLG_GS6_RF_009_comm,
		// Token: 0x04002BCA RID: 11210
		DLG_GS6_RF_010_comm,
		// Token: 0x04002BCB RID: 11211
		DLG_GS6_RF_011_comm,
		// Token: 0x04002BCC RID: 11212
		DLG_GS6_RF_012_comm,
		// Token: 0x04002BCD RID: 11213
		DLG_GS6_RF_013_comm,
		// Token: 0x04002BCE RID: 11214
		DLG_GS7_NM_001_comm,
		// Token: 0x04002BCF RID: 11215
		DLG_GS7_NM_002_comm,
		// Token: 0x04002BD0 RID: 11216
		DLG_GS7_NM_003_comm,
		// Token: 0x04002BD1 RID: 11217
		DLG_GS7_NM_004_comm,
		// Token: 0x04002BD2 RID: 11218
		DLG_GS7_NM_005_comm,
		// Token: 0x04002BD3 RID: 11219
		DLG_GS7_NM_006_comm,
		// Token: 0x04002BD4 RID: 11220
		DLG_GS7_NM_007_comm,
		// Token: 0x04002BD5 RID: 11221
		DLG_GS7_NM_008_comm,
		// Token: 0x04002BD6 RID: 11222
		DLG_GS7_NM_009_comm,
		// Token: 0x04002BD7 RID: 11223
		DLG_GS7_NM_010_comm,
		// Token: 0x04002BD8 RID: 11224
		DLG_GS7_NM_011_comm,
		// Token: 0x04002BD9 RID: 11225
		DLG_GS7_NM_012_comm,
		// Token: 0x04002BDA RID: 11226
		DLG_GS7_NM_013_comm,
		// Token: 0x04002BDB RID: 11227
		DLG_GS8_NF_001_comm,
		// Token: 0x04002BDC RID: 11228
		DLG_GS8_NF_002_comm,
		// Token: 0x04002BDD RID: 11229
		DLG_GS8_NF_003_comm,
		// Token: 0x04002BDE RID: 11230
		DLG_GS8_NF_004_comm,
		// Token: 0x04002BDF RID: 11231
		DLG_GS8_NF_005_comm,
		// Token: 0x04002BE0 RID: 11232
		DLG_GS8_NF_006_comm,
		// Token: 0x04002BE1 RID: 11233
		DLG_GS8_NF_007_comm,
		// Token: 0x04002BE2 RID: 11234
		DLG_GS8_NF_008_comm,
		// Token: 0x04002BE3 RID: 11235
		DLG_GS8_NF_009_comm,
		// Token: 0x04002BE4 RID: 11236
		DLG_GS8_NF_010_comm,
		// Token: 0x04002BE5 RID: 11237
		DLG_GS8_NF_011_comm,
		// Token: 0x04002BE6 RID: 11238
		DLG_GS8_NF_012_comm,
		// Token: 0x04002BE7 RID: 11239
		DLG_GS8_NF_013_comm,
		// Token: 0x04002BE8 RID: 11240
		DLG_GS9_KM_001_comm,
		// Token: 0x04002BE9 RID: 11241
		DLG_GS9_KM_002_comm,
		// Token: 0x04002BEA RID: 11242
		DLG_GS9_KM_003_comm,
		// Token: 0x04002BEB RID: 11243
		DLG_GS9_KM_004_comm,
		// Token: 0x04002BEC RID: 11244
		DLG_GS9_KM_005_comm,
		// Token: 0x04002BED RID: 11245
		DLG_GS9_KM_006_comm,
		// Token: 0x04002BEE RID: 11246
		DLG_GS9_KM_007_comm,
		// Token: 0x04002BEF RID: 11247
		DLG_GS9_KM_008_comm,
		// Token: 0x04002BF0 RID: 11248
		DLG_GS9_KM_009_comm,
		// Token: 0x04002BF1 RID: 11249
		DLG_GS9_KM_010_comm,
		// Token: 0x04002BF2 RID: 11250
		DLG_GS9_KM_011_comm,
		// Token: 0x04002BF3 RID: 11251
		DLG_GS9_KM_012_comm,
		// Token: 0x04002BF4 RID: 11252
		DLG_GS9_KM_013_comm,
		// Token: 0x04002BF5 RID: 11253
		DLG_GS10_KF_001_comm,
		// Token: 0x04002BF6 RID: 11254
		DLG_GS10_KF_002_comm,
		// Token: 0x04002BF7 RID: 11255
		DLG_GS10_KF_003_comm,
		// Token: 0x04002BF8 RID: 11256
		DLG_GS10_KF_004_comm,
		// Token: 0x04002BF9 RID: 11257
		DLG_GS10_KF_005_comm,
		// Token: 0x04002BFA RID: 11258
		DLG_GS10_KF_006_comm,
		// Token: 0x04002BFB RID: 11259
		DLG_GS10_KF_007_comm,
		// Token: 0x04002BFC RID: 11260
		DLG_GS10_KF_008_comm,
		// Token: 0x04002BFD RID: 11261
		DLG_GS10_KF_009_comm,
		// Token: 0x04002BFE RID: 11262
		DLG_GS10_KF_010_comm,
		// Token: 0x04002BFF RID: 11263
		DLG_GS10_KF_011_comm,
		// Token: 0x04002C00 RID: 11264
		DLG_GS10_KF_012_comm,
		// Token: 0x04002C01 RID: 11265
		DLG_GS10_KF_013_comm,
		// Token: 0x04002C02 RID: 11266
		DLG_GS11_IM_001_comm,
		// Token: 0x04002C03 RID: 11267
		DLG_GS11_IM_002_comm,
		// Token: 0x04002C04 RID: 11268
		DLG_GS11_IM_003_comm,
		// Token: 0x04002C05 RID: 11269
		DLG_GS11_IM_004_comm,
		// Token: 0x04002C06 RID: 11270
		DLG_GS11_IM_005_comm,
		// Token: 0x04002C07 RID: 11271
		DLG_GS11_IM_006_comm,
		// Token: 0x04002C08 RID: 11272
		DLG_GS11_IM_007_comm,
		// Token: 0x04002C09 RID: 11273
		DLG_GS11_IM_008_comm,
		// Token: 0x04002C0A RID: 11274
		DLG_GS11_IM_009_comm,
		// Token: 0x04002C0B RID: 11275
		DLG_GS11_IM_010_comm,
		// Token: 0x04002C0C RID: 11276
		DLG_GS11_IM_011_comm,
		// Token: 0x04002C0D RID: 11277
		DLG_GS11_IM_012_comm,
		// Token: 0x04002C0E RID: 11278
		DLG_GS11_IM_013_comm,
		// Token: 0x04002C0F RID: 11279
		DLG_GS12_IF_001_comm,
		// Token: 0x04002C10 RID: 11280
		DLG_GS12_IF_002_comm,
		// Token: 0x04002C11 RID: 11281
		DLG_GS12_IF_003_comm,
		// Token: 0x04002C12 RID: 11282
		DLG_GS12_IF_004_comm,
		// Token: 0x04002C13 RID: 11283
		DLG_GS12_IF_005_comm,
		// Token: 0x04002C14 RID: 11284
		DLG_GS12_IF_006_comm,
		// Token: 0x04002C15 RID: 11285
		DLG_GS12_IF_007_comm,
		// Token: 0x04002C16 RID: 11286
		DLG_GS12_IF_008_comm,
		// Token: 0x04002C17 RID: 11287
		DLG_GS12_IF_009_comm,
		// Token: 0x04002C18 RID: 11288
		DLG_GS12_IF_010_comm,
		// Token: 0x04002C19 RID: 11289
		DLG_GS12_IF_011_comm,
		// Token: 0x04002C1A RID: 11290
		DLG_GS12_IF_012_comm,
		// Token: 0x04002C1B RID: 11291
		DLG_GS12_IF_013_comm,
		// Token: 0x04002C1C RID: 11292
		DLG_GS13_CM_001_comm,
		// Token: 0x04002C1D RID: 11293
		DLG_GS13_CM_002_comm,
		// Token: 0x04002C1E RID: 11294
		DLG_GS13_CM_003_comm,
		// Token: 0x04002C1F RID: 11295
		DLG_GS13_CM_004_comm,
		// Token: 0x04002C20 RID: 11296
		DLG_GS13_CM_005_comm,
		// Token: 0x04002C21 RID: 11297
		DLG_GS13_CM_006_comm,
		// Token: 0x04002C22 RID: 11298
		DLG_GS13_CM_007_comm,
		// Token: 0x04002C23 RID: 11299
		DLG_GS13_CM_008_comm,
		// Token: 0x04002C24 RID: 11300
		DLG_GS13_CM_009_comm,
		// Token: 0x04002C25 RID: 11301
		DLG_GS13_CM_010_comm,
		// Token: 0x04002C26 RID: 11302
		DLG_GS13_CM_011_comm,
		// Token: 0x04002C27 RID: 11303
		DLG_GS13_CM_012_comm,
		// Token: 0x04002C28 RID: 11304
		DLG_GS13_CM_013_comm,
		// Token: 0x04002C29 RID: 11305
		DLG_GS14_CF_001_comm,
		// Token: 0x04002C2A RID: 11306
		DLG_GS14_CF_002_comm,
		// Token: 0x04002C2B RID: 11307
		DLG_GS14_CF_003_comm,
		// Token: 0x04002C2C RID: 11308
		DLG_GS14_CF_004_comm,
		// Token: 0x04002C2D RID: 11309
		DLG_GS14_CF_005_comm,
		// Token: 0x04002C2E RID: 11310
		DLG_GS14_CF_006_comm,
		// Token: 0x04002C2F RID: 11311
		DLG_GS14_CF_007_comm,
		// Token: 0x04002C30 RID: 11312
		DLG_GS14_CF_008_comm,
		// Token: 0x04002C31 RID: 11313
		DLG_GS14_CF_009_comm,
		// Token: 0x04002C32 RID: 11314
		DLG_GS14_CF_010_comm,
		// Token: 0x04002C33 RID: 11315
		DLG_GS14_CF_011_comm,
		// Token: 0x04002C34 RID: 11316
		DLG_GS14_CF_012_comm,
		// Token: 0x04002C35 RID: 11317
		DLG_GS14_CF_013_comm,
		// Token: 0x04002C36 RID: 11318
		DLG_GS15_PMD_001_comm,
		// Token: 0x04002C37 RID: 11319
		DLG_GS15_PMD_002_comm,
		// Token: 0x04002C38 RID: 11320
		DLG_GS15_PMD_003_comm,
		// Token: 0x04002C39 RID: 11321
		DLG_GS15_PMD_004_comm,
		// Token: 0x04002C3A RID: 11322
		DLG_GS15_PMD_005_comm,
		// Token: 0x04002C3B RID: 11323
		DLG_GS15_PMD_006_comm,
		// Token: 0x04002C3C RID: 11324
		DLG_GS15_PMD_007_comm,
		// Token: 0x04002C3D RID: 11325
		DLG_GS15_PMD_008_comm,
		// Token: 0x04002C3E RID: 11326
		DLG_GS15_PMD_009_comm,
		// Token: 0x04002C3F RID: 11327
		DLG_GS15_PMD_010_comm,
		// Token: 0x04002C40 RID: 11328
		DLG_GS15_PMD_011_comm,
		// Token: 0x04002C41 RID: 11329
		DLG_GS15_PMD_012_comm,
		// Token: 0x04002C42 RID: 11330
		DLG_GS15_PMD_013_comm,
		// Token: 0x04002C43 RID: 11331
		DLG_GS16_TM_001_comm,
		// Token: 0x04002C44 RID: 11332
		DLG_GS16_TM_002_comm,
		// Token: 0x04002C45 RID: 11333
		DLG_GS16_TM_003_comm,
		// Token: 0x04002C46 RID: 11334
		DLG_GS16_TM_004_comm,
		// Token: 0x04002C47 RID: 11335
		DLG_GS16_TM_005_comm,
		// Token: 0x04002C48 RID: 11336
		DLG_GS16_TM_006_comm,
		// Token: 0x04002C49 RID: 11337
		DLG_GS16_TM_007_comm,
		// Token: 0x04002C4A RID: 11338
		DLG_GS16_TM_008_comm,
		// Token: 0x04002C4B RID: 11339
		DLG_GS16_TM_009_comm,
		// Token: 0x04002C4C RID: 11340
		DLG_GS16_TM_010_comm,
		// Token: 0x04002C4D RID: 11341
		DLG_GS16_TM_011_comm,
		// Token: 0x04002C4E RID: 11342
		DLG_GS16_TM_012_comm,
		// Token: 0x04002C4F RID: 11343
		DLG_GS16_TM_013_comm,
		// Token: 0x04002C50 RID: 11344
		DLG_CS1_MST_001_comm,
		// Token: 0x04002C51 RID: 11345
		DLG_CS1_MST_002_comm,
		// Token: 0x04002C52 RID: 11346
		DLG_CS1_MST_003_comm,
		// Token: 0x04002C53 RID: 11347
		DLG_CS1_MST_004_comm,
		// Token: 0x04002C54 RID: 11348
		DLG_CS1_MST_005_comm,
		// Token: 0x04002C55 RID: 11349
		DLG_CS1_MST_006_comm,
		// Token: 0x04002C56 RID: 11350
		DLG_CS1_MST_007_comm,
		// Token: 0x04002C57 RID: 11351
		DLG_CS1_MST_008_comm,
		// Token: 0x04002C58 RID: 11352
		DLG_CS1_MST_009_comm,
		// Token: 0x04002C59 RID: 11353
		DLG_CS1_MST_010_comm,
		// Token: 0x04002C5A RID: 11354
		DLG_CS1_MST_011_comm,
		// Token: 0x04002C5B RID: 11355
		DLG_CS1_MST_012_comm,
		// Token: 0x04002C5C RID: 11356
		DLG_CS1_MST_013_comm,
		// Token: 0x04002C5D RID: 11357
		DLG_CS1_MST_014_comm,
		// Token: 0x04002C5E RID: 11358
		DLG_CS2_FST_001_comm,
		// Token: 0x04002C5F RID: 11359
		DLG_CS2_FST_002_comm,
		// Token: 0x04002C60 RID: 11360
		DLG_CS2_FST_003_comm,
		// Token: 0x04002C61 RID: 11361
		DLG_CS2_FST_004_comm,
		// Token: 0x04002C62 RID: 11362
		DLG_CS2_FST_005_comm,
		// Token: 0x04002C63 RID: 11363
		DLG_CS2_FST_006_comm,
		// Token: 0x04002C64 RID: 11364
		DLG_CS2_FST_007_comm,
		// Token: 0x04002C65 RID: 11365
		DLG_CS2_FST_008_comm,
		// Token: 0x04002C66 RID: 11366
		DLG_CS2_FST_009_comm,
		// Token: 0x04002C67 RID: 11367
		DLG_CS2_FST_010_comm,
		// Token: 0x04002C68 RID: 11368
		DLG_CS2_FST_011_comm,
		// Token: 0x04002C69 RID: 11369
		DLG_CS2_FST_012_comm,
		// Token: 0x04002C6A RID: 11370
		DLG_CS2_FST_013_comm,
		// Token: 0x04002C6B RID: 11371
		DLG_CS2_FST_014_comm,
		// Token: 0x04002C6C RID: 11372
		DLG_CS3_MIO_001_comm,
		// Token: 0x04002C6D RID: 11373
		DLG_CS3_MIO_002_comm,
		// Token: 0x04002C6E RID: 11374
		DLG_CS3_MIO_003_comm,
		// Token: 0x04002C6F RID: 11375
		DLG_CS3_MIO_004_comm,
		// Token: 0x04002C70 RID: 11376
		DLG_CS3_MIO_005_comm,
		// Token: 0x04002C71 RID: 11377
		DLG_CS3_MIO_006_comm,
		// Token: 0x04002C72 RID: 11378
		DLG_CS3_MIO_007_comm,
		// Token: 0x04002C73 RID: 11379
		DLG_CS3_MIO_008_comm,
		// Token: 0x04002C74 RID: 11380
		DLG_CS3_MIO_009_comm,
		// Token: 0x04002C75 RID: 11381
		DLG_CS3_MIO_010_comm,
		// Token: 0x04002C76 RID: 11382
		DLG_CS3_MIO_011_comm,
		// Token: 0x04002C77 RID: 11383
		DLG_CS3_MIO_012_comm,
		// Token: 0x04002C78 RID: 11384
		DLG_CS3_MIO_013_comm,
		// Token: 0x04002C79 RID: 11385
		DLG_CS3_MIO_014_comm,
		// Token: 0x04002C7A RID: 11386
		DLG_CS4_FIO_001_comm,
		// Token: 0x04002C7B RID: 11387
		DLG_CS4_FIO_002_comm,
		// Token: 0x04002C7C RID: 11388
		DLG_CS4_FIO_003_comm,
		// Token: 0x04002C7D RID: 11389
		DLG_CS4_FIO_004_comm,
		// Token: 0x04002C7E RID: 11390
		DLG_CS4_FIO_005_comm,
		// Token: 0x04002C7F RID: 11391
		DLG_CS4_FIO_006_comm,
		// Token: 0x04002C80 RID: 11392
		DLG_CS4_FIO_007_comm,
		// Token: 0x04002C81 RID: 11393
		DLG_CS4_FIO_008_comm,
		// Token: 0x04002C82 RID: 11394
		DLG_CS4_FIO_009_comm,
		// Token: 0x04002C83 RID: 11395
		DLG_CS4_FIO_010_comm,
		// Token: 0x04002C84 RID: 11396
		DLG_CS4_FIO_011_comm,
		// Token: 0x04002C85 RID: 11397
		DLG_CS4_FIO_012_comm,
		// Token: 0x04002C86 RID: 11398
		DLG_CS4_FIO_013_comm,
		// Token: 0x04002C87 RID: 11399
		DLG_CS4_FIO_014_comm,
		// Token: 0x04002C88 RID: 11400
		DLG_CS5_UM_001_comm,
		// Token: 0x04002C89 RID: 11401
		DLG_CS5_UM_002_comm,
		// Token: 0x04002C8A RID: 11402
		DLG_CS5_UM_003_comm,
		// Token: 0x04002C8B RID: 11403
		DLG_CS5_UM_004_comm,
		// Token: 0x04002C8C RID: 11404
		DLG_CS5_UM_005_comm,
		// Token: 0x04002C8D RID: 11405
		DLG_CS5_UM_006_comm,
		// Token: 0x04002C8E RID: 11406
		DLG_CS5_UM_007_comm,
		// Token: 0x04002C8F RID: 11407
		DLG_CS5_UM_008_comm,
		// Token: 0x04002C90 RID: 11408
		DLG_CS5_UM_009_comm,
		// Token: 0x04002C91 RID: 11409
		DLG_CS5_UM_010_comm,
		// Token: 0x04002C92 RID: 11410
		DLG_CS5_UM_011_comm,
		// Token: 0x04002C93 RID: 11411
		DLG_CS5_UM_012_comm,
		// Token: 0x04002C94 RID: 11412
		DLG_CS5_UM_013_comm,
		// Token: 0x04002C95 RID: 11413
		DLG_CS5_UM_014_comm,
		// Token: 0x04002C96 RID: 11414
		DLG_CS6_UF_001_comm,
		// Token: 0x04002C97 RID: 11415
		DLG_CS6_UF_002_comm,
		// Token: 0x04002C98 RID: 11416
		DLG_CS6_UF_003_comm,
		// Token: 0x04002C99 RID: 11417
		DLG_CS6_UF_004_comm,
		// Token: 0x04002C9A RID: 11418
		DLG_CS6_UF_005_comm,
		// Token: 0x04002C9B RID: 11419
		DLG_CS6_UF_006_comm,
		// Token: 0x04002C9C RID: 11420
		DLG_CS6_UF_007_comm,
		// Token: 0x04002C9D RID: 11421
		DLG_CS6_UF_008_comm,
		// Token: 0x04002C9E RID: 11422
		DLG_CS6_UF_009_comm,
		// Token: 0x04002C9F RID: 11423
		DLG_CS6_UF_010_comm,
		// Token: 0x04002CA0 RID: 11424
		DLG_CS6_UF_011_comm,
		// Token: 0x04002CA1 RID: 11425
		DLG_CS6_UF_012_comm,
		// Token: 0x04002CA2 RID: 11426
		DLG_CS6_UF_013_comm,
		// Token: 0x04002CA3 RID: 11427
		DLG_CS6_UF_014_comm,
		// Token: 0x04002CA4 RID: 11428
		DLG_CS7_STM_001_comm,
		// Token: 0x04002CA5 RID: 11429
		DLG_CS7_STM_002_comm,
		// Token: 0x04002CA6 RID: 11430
		DLG_CS7_STM_003_comm,
		// Token: 0x04002CA7 RID: 11431
		DLG_CS7_STM_004_comm,
		// Token: 0x04002CA8 RID: 11432
		DLG_CS7_STM_005_comm,
		// Token: 0x04002CA9 RID: 11433
		DLG_CS7_STM_006_comm,
		// Token: 0x04002CAA RID: 11434
		DLG_CS7_STM_007_comm,
		// Token: 0x04002CAB RID: 11435
		DLG_CS7_STM_008_comm,
		// Token: 0x04002CAC RID: 11436
		DLG_CS7_STM_009_comm,
		// Token: 0x04002CAD RID: 11437
		DLG_CS7_STM_010_comm,
		// Token: 0x04002CAE RID: 11438
		DLG_CS7_STM_011_comm,
		// Token: 0x04002CAF RID: 11439
		DLG_CS7_STM_012_comm,
		// Token: 0x04002CB0 RID: 11440
		DLG_CS7_STM_013_comm,
		// Token: 0x04002CB1 RID: 11441
		DLG_CS7_STM_014_comm,
		// Token: 0x04002CB2 RID: 11442
		DLG_CS8_STF_001_comm,
		// Token: 0x04002CB3 RID: 11443
		DLG_CS8_STF_002_comm,
		// Token: 0x04002CB4 RID: 11444
		DLG_CS8_STF_003_comm,
		// Token: 0x04002CB5 RID: 11445
		DLG_CS8_STF_004_comm,
		// Token: 0x04002CB6 RID: 11446
		DLG_CS8_STF_005_comm,
		// Token: 0x04002CB7 RID: 11447
		DLG_CS8_STF_006_comm,
		// Token: 0x04002CB8 RID: 11448
		DLG_CS8_STF_007_comm,
		// Token: 0x04002CB9 RID: 11449
		DLG_CS8_STF_008_comm,
		// Token: 0x04002CBA RID: 11450
		DLG_CS8_STF_009_comm,
		// Token: 0x04002CBB RID: 11451
		DLG_CS8_STF_010_comm,
		// Token: 0x04002CBC RID: 11452
		DLG_CS8_STF_011_comm,
		// Token: 0x04002CBD RID: 11453
		DLG_CS8_STF_012_comm,
		// Token: 0x04002CBE RID: 11454
		DLG_CS8_STF_013_comm,
		// Token: 0x04002CBF RID: 11455
		DLG_CS8_STF_014_comm,
		// Token: 0x04002CC0 RID: 11456
		DLG_CS9_SOM_001_comm,
		// Token: 0x04002CC1 RID: 11457
		DLG_CS9_SOM_002_comm,
		// Token: 0x04002CC2 RID: 11458
		DLG_CS9_SOM_003_comm,
		// Token: 0x04002CC3 RID: 11459
		DLG_CS9_SOM_004_comm,
		// Token: 0x04002CC4 RID: 11460
		DLG_CS9_SOM_005_comm,
		// Token: 0x04002CC5 RID: 11461
		DLG_CS9_SOM_006_comm,
		// Token: 0x04002CC6 RID: 11462
		DLG_CS9_SOM_007_comm,
		// Token: 0x04002CC7 RID: 11463
		DLG_CS9_SOM_008_comm,
		// Token: 0x04002CC8 RID: 11464
		DLG_CS9_SOM_009_comm,
		// Token: 0x04002CC9 RID: 11465
		DLG_CS9_SOM_010_comm,
		// Token: 0x04002CCA RID: 11466
		DLG_CS9_SOM_011_comm,
		// Token: 0x04002CCB RID: 11467
		DLG_CS9_SOM_012_comm,
		// Token: 0x04002CCC RID: 11468
		DLG_CS9_SOM_013_comm,
		// Token: 0x04002CCD RID: 11469
		DLG_CS9_SOM_014_comm,
		// Token: 0x04002CCE RID: 11470
		DLG_CS10_SOF_001_comm,
		// Token: 0x04002CCF RID: 11471
		DLG_CS10_SOF_002_comm,
		// Token: 0x04002CD0 RID: 11472
		DLG_CS10_SOF_003_comm,
		// Token: 0x04002CD1 RID: 11473
		DLG_CS10_SOF_004_comm,
		// Token: 0x04002CD2 RID: 11474
		DLG_CS10_SOF_005_comm,
		// Token: 0x04002CD3 RID: 11475
		DLG_CS10_SOF_006_comm,
		// Token: 0x04002CD4 RID: 11476
		DLG_CS10_SOF_007_comm,
		// Token: 0x04002CD5 RID: 11477
		DLG_CS10_SOF_008_comm,
		// Token: 0x04002CD6 RID: 11478
		DLG_CS10_SOF_009_comm,
		// Token: 0x04002CD7 RID: 11479
		DLG_CS10_SOF_010_comm,
		// Token: 0x04002CD8 RID: 11480
		DLG_CS10_SOF_011_comm,
		// Token: 0x04002CD9 RID: 11481
		DLG_CS10_SOF_012_comm,
		// Token: 0x04002CDA RID: 11482
		DLG_CS10_SOF_013_comm,
		// Token: 0x04002CDB RID: 11483
		DLG_CS10_SOF_014_comm,
		// Token: 0x04002CDC RID: 11484
		DLG_CS11_BHM_001_comm,
		// Token: 0x04002CDD RID: 11485
		DLG_CS11_BHM_002_comm,
		// Token: 0x04002CDE RID: 11486
		DLG_CS11_BHM_003_comm,
		// Token: 0x04002CDF RID: 11487
		DLG_CS11_BHM_004_comm,
		// Token: 0x04002CE0 RID: 11488
		DLG_CS11_BHM_005_comm,
		// Token: 0x04002CE1 RID: 11489
		DLG_CS11_BHM_006_comm,
		// Token: 0x04002CE2 RID: 11490
		DLG_CS11_BHM_007_comm,
		// Token: 0x04002CE3 RID: 11491
		DLG_CS11_BHM_008_comm,
		// Token: 0x04002CE4 RID: 11492
		DLG_CS11_BHM_009_comm,
		// Token: 0x04002CE5 RID: 11493
		DLG_CS11_BHM_010_comm,
		// Token: 0x04002CE6 RID: 11494
		DLG_CS11_BHM_011_comm,
		// Token: 0x04002CE7 RID: 11495
		DLG_CS11_BHM_012_comm,
		// Token: 0x04002CE8 RID: 11496
		DLG_CS11_BHM_013_comm,
		// Token: 0x04002CE9 RID: 11497
		DLG_CS11_BHM_014_comm,
		// Token: 0x04002CEA RID: 11498
		DLG_CS12_BHF_001_comm,
		// Token: 0x04002CEB RID: 11499
		DLG_CS12_BHF_002_comm,
		// Token: 0x04002CEC RID: 11500
		DLG_CS12_BHF_003_comm,
		// Token: 0x04002CED RID: 11501
		DLG_CS12_BHF_004_comm,
		// Token: 0x04002CEE RID: 11502
		DLG_CS12_BHF_005_comm,
		// Token: 0x04002CEF RID: 11503
		DLG_CS12_BHF_006_comm,
		// Token: 0x04002CF0 RID: 11504
		DLG_CS12_BHF_007_comm,
		// Token: 0x04002CF1 RID: 11505
		DLG_CS12_BHF_008_comm,
		// Token: 0x04002CF2 RID: 11506
		DLG_CS12_BHF_009_comm,
		// Token: 0x04002CF3 RID: 11507
		DLG_CS12_BHF_010_comm,
		// Token: 0x04002CF4 RID: 11508
		DLG_CS12_BHF_011_comm,
		// Token: 0x04002CF5 RID: 11509
		DLG_CS12_BHF_012_comm,
		// Token: 0x04002CF6 RID: 11510
		DLG_CS12_BHF_013_comm,
		// Token: 0x04002CF7 RID: 11511
		DLG_CS12_BHF_014_comm,
		// Token: 0x04002CF8 RID: 11512
		DLG_CS13_LDM_001_comm,
		// Token: 0x04002CF9 RID: 11513
		DLG_CS13_LDM_002_comm,
		// Token: 0x04002CFA RID: 11514
		DLG_CS13_LDM_003_comm,
		// Token: 0x04002CFB RID: 11515
		DLG_CS13_LDM_004_comm,
		// Token: 0x04002CFC RID: 11516
		DLG_CS13_LDM_005_comm,
		// Token: 0x04002CFD RID: 11517
		DLG_CS13_LDM_006_comm,
		// Token: 0x04002CFE RID: 11518
		DLG_CS13_LDM_007_comm,
		// Token: 0x04002CFF RID: 11519
		DLG_CS13_LDM_008_comm,
		// Token: 0x04002D00 RID: 11520
		DLG_CS13_LDM_009_comm,
		// Token: 0x04002D01 RID: 11521
		DLG_CS13_LDM_010_comm,
		// Token: 0x04002D02 RID: 11522
		DLG_CS13_LDM_011_comm,
		// Token: 0x04002D03 RID: 11523
		DLG_CS13_LDM_012_comm,
		// Token: 0x04002D04 RID: 11524
		DLG_CS13_LDM_013_comm,
		// Token: 0x04002D05 RID: 11525
		DLG_CS13_LDM_014_comm,
		// Token: 0x04002D06 RID: 11526
		DLG_CS14_HDM_001_comm,
		// Token: 0x04002D07 RID: 11527
		DLG_CS14_HDM_002_comm,
		// Token: 0x04002D08 RID: 11528
		DLG_CS14_HDM_003_comm,
		// Token: 0x04002D09 RID: 11529
		DLG_CS14_HDM_004_comm,
		// Token: 0x04002D0A RID: 11530
		DLG_CS14_HDM_005_comm,
		// Token: 0x04002D0B RID: 11531
		DLG_CS14_HDM_006_comm,
		// Token: 0x04002D0C RID: 11532
		DLG_CS14_HDM_007_comm,
		// Token: 0x04002D0D RID: 11533
		DLG_CS14_HDM_008_comm,
		// Token: 0x04002D0E RID: 11534
		DLG_CS14_HDM_009_comm,
		// Token: 0x04002D0F RID: 11535
		DLG_CS14_HDM_010_comm,
		// Token: 0x04002D10 RID: 11536
		DLG_CS14_HDM_011_comm,
		// Token: 0x04002D11 RID: 11537
		DLG_CS14_HDM_012_comm,
		// Token: 0x04002D12 RID: 11538
		DLG_CS14_HDM_013_comm,
		// Token: 0x04002D13 RID: 11539
		DLG_CS14_HDM_014_comm,
		// Token: 0x04002D14 RID: 11540
		DLG_CS15_AIM_001_comm,
		// Token: 0x04002D15 RID: 11541
		DLG_CS15_AIM_002_comm,
		// Token: 0x04002D16 RID: 11542
		DLG_CS15_AIM_003_comm,
		// Token: 0x04002D17 RID: 11543
		DLG_CS15_AIM_004_comm,
		// Token: 0x04002D18 RID: 11544
		DLG_CS15_AIM_005_comm,
		// Token: 0x04002D19 RID: 11545
		DLG_CS15_AIM_006_comm,
		// Token: 0x04002D1A RID: 11546
		DLG_CS15_AIM_007_comm,
		// Token: 0x04002D1B RID: 11547
		DLG_CS15_AIM_008_comm,
		// Token: 0x04002D1C RID: 11548
		DLG_CS15_AIM_009_comm,
		// Token: 0x04002D1D RID: 11549
		DLG_CS15_AIM_010_comm,
		// Token: 0x04002D1E RID: 11550
		DLG_CS15_AIM_011_comm,
		// Token: 0x04002D1F RID: 11551
		DLG_CS15_AIM_012_comm,
		// Token: 0x04002D20 RID: 11552
		DLG_CS15_AIM_013_comm,
		// Token: 0x04002D21 RID: 11553
		DLG_CS15_AIM_014_comm,
		// Token: 0x04002D22 RID: 11554
		DLG_CS16_AIF_001_comm,
		// Token: 0x04002D23 RID: 11555
		DLG_CS16_AIF_002_comm,
		// Token: 0x04002D24 RID: 11556
		DLG_CS16_AIF_003_comm,
		// Token: 0x04002D25 RID: 11557
		DLG_CS16_AIF_004_comm,
		// Token: 0x04002D26 RID: 11558
		DLG_CS16_AIF_005_comm,
		// Token: 0x04002D27 RID: 11559
		DLG_CS16_AIF_006_comm,
		// Token: 0x04002D28 RID: 11560
		DLG_CS16_AIF_007_comm,
		// Token: 0x04002D29 RID: 11561
		DLG_CS16_AIF_008_comm,
		// Token: 0x04002D2A RID: 11562
		DLG_CS16_AIF_009_comm,
		// Token: 0x04002D2B RID: 11563
		DLG_CS16_AIF_010_comm,
		// Token: 0x04002D2C RID: 11564
		DLG_CS16_AIF_011_comm,
		// Token: 0x04002D2D RID: 11565
		DLG_CS16_AIF_012_comm,
		// Token: 0x04002D2E RID: 11566
		DLG_CS16_AIF_013_comm,
		// Token: 0x04002D2F RID: 11567
		DLG_CS16_AIF_014_comm,
		// Token: 0x04002D30 RID: 11568
		DLG_CS17_RM_001_comm,
		// Token: 0x04002D31 RID: 11569
		DLG_CS17_RM_002_comm,
		// Token: 0x04002D32 RID: 11570
		DLG_CS17_RM_003_comm,
		// Token: 0x04002D33 RID: 11571
		DLG_CS17_RM_004_comm,
		// Token: 0x04002D34 RID: 11572
		DLG_CS17_RM_005_comm,
		// Token: 0x04002D35 RID: 11573
		DLG_CS17_RM_006_comm,
		// Token: 0x04002D36 RID: 11574
		DLG_CS17_RM_007_comm,
		// Token: 0x04002D37 RID: 11575
		DLG_CS17_RM_008_comm,
		// Token: 0x04002D38 RID: 11576
		DLG_CS17_RM_009_comm,
		// Token: 0x04002D39 RID: 11577
		DLG_CS17_RM_010_comm,
		// Token: 0x04002D3A RID: 11578
		DLG_CS17_RM_011_comm,
		// Token: 0x04002D3B RID: 11579
		DLG_CS17_RM_012_comm,
		// Token: 0x04002D3C RID: 11580
		DLG_CS17_RM_013_comm,
		// Token: 0x04002D3D RID: 11581
		DLG_CS17_RM_014_comm,
		// Token: 0x04002D3E RID: 11582
		DLG_CS18_RF_001_comm,
		// Token: 0x04002D3F RID: 11583
		DLG_CS18_RF_002_comm,
		// Token: 0x04002D40 RID: 11584
		DLG_CS18_RF_003_comm,
		// Token: 0x04002D41 RID: 11585
		DLG_CS18_RF_004_comm,
		// Token: 0x04002D42 RID: 11586
		DLG_CS18_RF_005_comm,
		// Token: 0x04002D43 RID: 11587
		DLG_CS18_RF_006_comm,
		// Token: 0x04002D44 RID: 11588
		DLG_CS18_RF_007_comm,
		// Token: 0x04002D45 RID: 11589
		DLG_CS18_RF_008_comm,
		// Token: 0x04002D46 RID: 11590
		DLG_CS18_RF_009_comm,
		// Token: 0x04002D47 RID: 11591
		DLG_CS18_RF_010_comm,
		// Token: 0x04002D48 RID: 11592
		DLG_CS18_RF_011_comm,
		// Token: 0x04002D49 RID: 11593
		DLG_CS18_RF_012_comm,
		// Token: 0x04002D4A RID: 11594
		DLG_CS18_RF_013_comm,
		// Token: 0x04002D4B RID: 11595
		DLG_CS18_RF_014_comm,
		// Token: 0x04002D4C RID: 11596
		DLG_AS1_TT_001_comm,
		// Token: 0x04002D4D RID: 11597
		DLG_AS1_TT_002_comm,
		// Token: 0x04002D4E RID: 11598
		DLG_AS1_TT_003_comm,
		// Token: 0x04002D4F RID: 11599
		DLG_AS1_TT_004_comm,
		// Token: 0x04002D50 RID: 11600
		DLG_AS1_TT_005_comm,
		// Token: 0x04002D51 RID: 11601
		DLG_AS1_TT_006_comm,
		// Token: 0x04002D52 RID: 11602
		DLG_AS1_TT_007_comm,
		// Token: 0x04002D53 RID: 11603
		DLG_AS1_TT_008_comm,
		// Token: 0x04002D54 RID: 11604
		DLG_AS1_TT_009_comm,
		// Token: 0x04002D55 RID: 11605
		DLG_AS1_TT_010_comm,
		// Token: 0x04002D56 RID: 11606
		DLG_AS1_TT_011_comm,
		// Token: 0x04002D57 RID: 11607
		DLG_AS1_TT_012_comm,
		// Token: 0x04002D58 RID: 11608
		DLG_AS2_TG_001_comm,
		// Token: 0x04002D59 RID: 11609
		DLG_AS2_TG_002_comm,
		// Token: 0x04002D5A RID: 11610
		DLG_AS2_TG_003_comm,
		// Token: 0x04002D5B RID: 11611
		DLG_AS2_TG_004_comm,
		// Token: 0x04002D5C RID: 11612
		DLG_AS2_TG_005_comm,
		// Token: 0x04002D5D RID: 11613
		DLG_AS2_TG_006_comm,
		// Token: 0x04002D5E RID: 11614
		DLG_AS2_TG_007_comm,
		// Token: 0x04002D5F RID: 11615
		DLG_AS2_TG_008_comm,
		// Token: 0x04002D60 RID: 11616
		DLG_AS2_TG_Grunts_001_comm,
		// Token: 0x04002D61 RID: 11617
		DLG_AS2_TG_Grunts_002_comm,
		// Token: 0x04002D62 RID: 11618
		DLG_AS2_TG_Grunts_003_comm,
		// Token: 0x04002D63 RID: 11619
		DLG_AS2_TG_Grunts_004_comm,
		// Token: 0x04002D64 RID: 11620
		DLG_AS2_TG_Grunts_005_comm,
		// Token: 0x04002D65 RID: 11621
		DLG_AS2_TG_Grunts_006_comm,
		// Token: 0x04002D66 RID: 11622
		DLG_AS2_TG_Grunts_007_comm,
		// Token: 0x04002D67 RID: 11623
		DLG_AS2_TG_Grunts_008_comm,
		// Token: 0x04002D68 RID: 11624
		DLG_AS2_TG_Grunts_009_comm,
		// Token: 0x04002D69 RID: 11625
		DLG_AS2_TG_Grunts_010_comm,
		// Token: 0x04002D6A RID: 11626
		DLG_AS2_TG_Grunts_011_comm,
		// Token: 0x04002D6B RID: 11627
		DLG_AS2_TG_Grunts_012_comm,
		// Token: 0x04002D6C RID: 11628
		DLG_AS3_AD_001_comm,
		// Token: 0x04002D6D RID: 11629
		DLG_AS3_AD_002_comm,
		// Token: 0x04002D6E RID: 11630
		DLG_AS3_AD_003_comm,
		// Token: 0x04002D6F RID: 11631
		DLG_AS3_AD_004_comm,
		// Token: 0x04002D70 RID: 11632
		DLG_AS3_AD_005_comm,
		// Token: 0x04002D71 RID: 11633
		DLG_AS3_AD_006_comm,
		// Token: 0x04002D72 RID: 11634
		DLG_AS3_AD_007_comm,
		// Token: 0x04002D73 RID: 11635
		DLG_AS3_AD_008_comm,
		// Token: 0x04002D74 RID: 11636
		DLG_AS3_AD_009_comm,
		// Token: 0x04002D75 RID: 11637
		DLG_AS3_AD_010_comm,
		// Token: 0x04002D76 RID: 11638
		DLG_AS3_AD_011_comm,
		// Token: 0x04002D77 RID: 11639
		DLG_AS3_AD_012_comm,
		// Token: 0x04002D78 RID: 11640
		DLG_AS4_GT_001_comm,
		// Token: 0x04002D79 RID: 11641
		DLG_AS4_GT_002_comm,
		// Token: 0x04002D7A RID: 11642
		DLG_AS4_GT_003_comm,
		// Token: 0x04002D7B RID: 11643
		DLG_AS4_GT_004_comm,
		// Token: 0x04002D7C RID: 11644
		DLG_AS4_GT_005_comm,
		// Token: 0x04002D7D RID: 11645
		DLG_AS4_GT_006_comm,
		// Token: 0x04002D7E RID: 11646
		DLG_AS4_GT_007_comm,
		// Token: 0x04002D7F RID: 11647
		DLG_AS4_GT_008_comm,
		// Token: 0x04002D80 RID: 11648
		DLG_AS4_GT_Grunts_001_comm,
		// Token: 0x04002D81 RID: 11649
		DLG_AS4_GT_Grunts_002_comm,
		// Token: 0x04002D82 RID: 11650
		DLG_AS4_GT_Grunts_003_comm,
		// Token: 0x04002D83 RID: 11651
		DLG_AS4_GT_Grunts_004_comm,
		// Token: 0x04002D84 RID: 11652
		DLG_AS4_GT_Grunts_005_comm,
		// Token: 0x04002D85 RID: 11653
		DLG_AS4_GT_Grunts_006_comm,
		// Token: 0x04002D86 RID: 11654
		DLG_AS4_GT_Grunts_007_comm,
		// Token: 0x04002D87 RID: 11655
		DLG_AS4_GT_Grunts_008_comm,
		// Token: 0x04002D88 RID: 11656
		DLG_AS4_GT_Grunts_009_comm,
		// Token: 0x04002D89 RID: 11657
		DLG_AS4_GT_Grunts_010_comm,
		// Token: 0x04002D8A RID: 11658
		DLG_AS4_GT_Grunts_011_comm,
		// Token: 0x04002D8B RID: 11659
		DLG_AS4_GT_Grunts_012_comm,
		// Token: 0x04002D8C RID: 11660
		DLG_AS5_RG_001_comm,
		// Token: 0x04002D8D RID: 11661
		DLG_AS5_RG_002_comm,
		// Token: 0x04002D8E RID: 11662
		DLG_AS5_RG_003_comm,
		// Token: 0x04002D8F RID: 11663
		DLG_AS5_RG_004_comm,
		// Token: 0x04002D90 RID: 11664
		DLG_AS5_RG_005_comm,
		// Token: 0x04002D91 RID: 11665
		DLG_AS5_RG_006_comm,
		// Token: 0x04002D92 RID: 11666
		DLG_AS5_RG_007_comm,
		// Token: 0x04002D93 RID: 11667
		DLG_AS5_RG_008_comm,
		// Token: 0x04002D94 RID: 11668
		DLG_AS5_RG_Grunts_001_comm,
		// Token: 0x04002D95 RID: 11669
		DLG_AS5_RG_Grunts_002_comm,
		// Token: 0x04002D96 RID: 11670
		DLG_AS5_RG_Grunts_003_comm,
		// Token: 0x04002D97 RID: 11671
		DLG_AS5_RG_Grunts_004_comm,
		// Token: 0x04002D98 RID: 11672
		DLG_AS5_RG_Grunts_005_comm,
		// Token: 0x04002D99 RID: 11673
		DLG_AS5_RG_Grunts_006_comm,
		// Token: 0x04002D9A RID: 11674
		DLG_AS5_RG_Grunts_007_comm,
		// Token: 0x04002D9B RID: 11675
		DLG_AS5_RG_Grunts_008_comm,
		// Token: 0x04002D9C RID: 11676
		DLG_AS5_RG_Grunts_009_comm,
		// Token: 0x04002D9D RID: 11677
		DLG_AS5_RG_Grunts_010_comm,
		// Token: 0x04002D9E RID: 11678
		DLG_AS5_RG_Grunts_011_comm,
		// Token: 0x04002D9F RID: 11679
		DLG_AS5_RG_Grunts_012_comm,
		// Token: 0x04002DA0 RID: 11680
		DLG_AS6_GH_001_comm,
		// Token: 0x04002DA1 RID: 11681
		DLG_AS6_GH_002_comm,
		// Token: 0x04002DA2 RID: 11682
		DLG_AS6_GH_003_comm,
		// Token: 0x04002DA3 RID: 11683
		DLG_AS6_GH_004_comm,
		// Token: 0x04002DA4 RID: 11684
		DLG_AS6_GH_005_comm,
		// Token: 0x04002DA5 RID: 11685
		DLG_AS6_GH_006_comm,
		// Token: 0x04002DA6 RID: 11686
		DLG_AS6_GH_007_comm,
		// Token: 0x04002DA7 RID: 11687
		DLG_AS6_GH_008_comm,
		// Token: 0x04002DA8 RID: 11688
		DLG_AS6_GH_Grunts_001_comm,
		// Token: 0x04002DA9 RID: 11689
		DLG_AS6_GH_Grunts_002_comm,
		// Token: 0x04002DAA RID: 11690
		DLG_AS6_GH_Grunts_003_comm,
		// Token: 0x04002DAB RID: 11691
		DLG_AS6_GH_Grunts_004_comm,
		// Token: 0x04002DAC RID: 11692
		DLG_AS6_GH_Grunts_005_comm,
		// Token: 0x04002DAD RID: 11693
		DLG_AS6_GH_Grunts_006_comm,
		// Token: 0x04002DAE RID: 11694
		DLG_AS6_GH_Grunts_007_comm,
		// Token: 0x04002DAF RID: 11695
		DLG_AS6_GH_Grunts_008_comm,
		// Token: 0x04002DB0 RID: 11696
		DLG_AS6_GH_Grunts_009_comm,
		// Token: 0x04002DB1 RID: 11697
		DLG_AS6_GH_Grunts_010_comm,
		// Token: 0x04002DB2 RID: 11698
		DLG_AS6_GH_Grunts_011_comm,
		// Token: 0x04002DB3 RID: 11699
		DLG_AS6_GH_Grunts_012_comm,
		// Token: 0x04002DB4 RID: 11700
		DLG_AS7_HH_001_comm,
		// Token: 0x04002DB5 RID: 11701
		DLG_AS7_HH_002_comm,
		// Token: 0x04002DB6 RID: 11702
		DLG_AS7_HH_003_comm,
		// Token: 0x04002DB7 RID: 11703
		DLG_AS7_HH_004_comm,
		// Token: 0x04002DB8 RID: 11704
		DLG_AS7_HH_005_comm,
		// Token: 0x04002DB9 RID: 11705
		DLG_AS7_HH_006_comm,
		// Token: 0x04002DBA RID: 11706
		DLG_AS7_HH_007_comm,
		// Token: 0x04002DBB RID: 11707
		DLG_AS7_HH_008_comm,
		// Token: 0x04002DBC RID: 11708
		DLG_AS7_HH_009_comm,
		// Token: 0x04002DBD RID: 11709
		DLG_AS7_HH_010_comm,
		// Token: 0x04002DBE RID: 11710
		DLG_AS7_HH_011_comm,
		// Token: 0x04002DBF RID: 11711
		DLG_AS7_HH_012_comm,
		// Token: 0x04002DC0 RID: 11712
		DLG_AS8_UG_001_comm,
		// Token: 0x04002DC1 RID: 11713
		DLG_AS8_UG_002_comm,
		// Token: 0x04002DC2 RID: 11714
		DLG_AS8_UG_003_comm,
		// Token: 0x04002DC3 RID: 11715
		DLG_AS8_UG_004_comm,
		// Token: 0x04002DC4 RID: 11716
		DLG_AS8_UG_005_comm,
		// Token: 0x04002DC5 RID: 11717
		DLG_AS8_UG_006_comm,
		// Token: 0x04002DC6 RID: 11718
		DLG_AS8_UG_007_comm,
		// Token: 0x04002DC7 RID: 11719
		DLG_AS8_UG_008_comm,
		// Token: 0x04002DC8 RID: 11720
		DLG_AS8_UG_Grunts_001_comm,
		// Token: 0x04002DC9 RID: 11721
		DLG_AS8_UG_Grunts_002_comm,
		// Token: 0x04002DCA RID: 11722
		DLG_AS8_UG_Grunts_003_comm,
		// Token: 0x04002DCB RID: 11723
		DLG_AS8_UG_Grunts_004_comm,
		// Token: 0x04002DCC RID: 11724
		DLG_AS8_UG_Grunts_005_comm,
		// Token: 0x04002DCD RID: 11725
		DLG_AS8_UG_Grunts_006_comm,
		// Token: 0x04002DCE RID: 11726
		DLG_AS8_UG_Grunts_007_comm,
		// Token: 0x04002DCF RID: 11727
		DLG_AS8_UG_Grunts_008_comm,
		// Token: 0x04002DD0 RID: 11728
		DLG_AS8_UG_Grunts_009_comm,
		// Token: 0x04002DD1 RID: 11729
		DLG_AS8_UG_Grunts_010_comm,
		// Token: 0x04002DD2 RID: 11730
		DLG_AS8_UG_Grunts_011_comm,
		// Token: 0x04002DD3 RID: 11731
		DLG_AS8_UG_Grunts_012_comm,
		// Token: 0x04002DD4 RID: 11732
		DLG_AS9_UO_001_001_comm,
		// Token: 0x04002DD5 RID: 11733
		DLG_AS9_UO_001_002_comm,
		// Token: 0x04002DD6 RID: 11734
		DLG_AS9_UO_001_003_comm,
		// Token: 0x04002DD7 RID: 11735
		DLG_AS9_UO_001_004_comm,
		// Token: 0x04002DD8 RID: 11736
		DLG_AS9_UO_001_005_comm,
		// Token: 0x04002DD9 RID: 11737
		DLG_AS9_UO_001_006_comm,
		// Token: 0x04002DDA RID: 11738
		DLG_AS9_UO_001_007_comm,
		// Token: 0x04002DDB RID: 11739
		DLG_AS9_UO_001_008_comm,
		// Token: 0x04002DDC RID: 11740
		DLG_AS9_UO_Grunts_001_comm,
		// Token: 0x04002DDD RID: 11741
		DLG_AS9_UO_Grunts_002_comm,
		// Token: 0x04002DDE RID: 11742
		DLG_AS9_UO_Grunts_003_comm,
		// Token: 0x04002DDF RID: 11743
		DLG_AS9_UO_Grunts_004_comm,
		// Token: 0x04002DE0 RID: 11744
		DLG_AS9_UO_Grunts_005_comm,
		// Token: 0x04002DE1 RID: 11745
		DLG_AS9_UO_Grunts_006_comm,
		// Token: 0x04002DE2 RID: 11746
		DLG_AS9_UO_Grunts_007_comm,
		// Token: 0x04002DE3 RID: 11747
		DLG_AS9_UO_Grunts_008_comm,
		// Token: 0x04002DE4 RID: 11748
		DLG_AS9_UO_Grunts_009_comm,
		// Token: 0x04002DE5 RID: 11749
		DLG_AS9_UO_Grunts_010_comm,
		// Token: 0x04002DE6 RID: 11750
		DLG_AS9_UO_Grunts_011_comm,
		// Token: 0x04002DE7 RID: 11751
		DLG_AS9_UO_Grunts_012_comm,
		// Token: 0x04002DE8 RID: 11752
		DLG_AS10_HD_001_comm,
		// Token: 0x04002DE9 RID: 11753
		DLG_AS10_HD_002_comm,
		// Token: 0x04002DEA RID: 11754
		DLG_AS10_HD_003_comm,
		// Token: 0x04002DEB RID: 11755
		DLG_AS10_HD_004_comm,
		// Token: 0x04002DEC RID: 11756
		DLG_AS10_HD_005_comm,
		// Token: 0x04002DED RID: 11757
		DLG_AS10_HD_006_comm,
		// Token: 0x04002DEE RID: 11758
		DLG_AS10_HD_007_comm,
		// Token: 0x04002DEF RID: 11759
		DLG_AS10_HD_008_comm,
		// Token: 0x04002DF0 RID: 11760
		DLG_AS10_HD_Grunts_001_comm,
		// Token: 0x04002DF1 RID: 11761
		DLG_AS10_HD_Grunts_002_comm,
		// Token: 0x04002DF2 RID: 11762
		DLG_AS10_HD_Grunts_003_comm,
		// Token: 0x04002DF3 RID: 11763
		DLG_AS10_HD_Grunts_004_comm,
		// Token: 0x04002DF4 RID: 11764
		DLG_AS10_HD_Grunts_005_comm,
		// Token: 0x04002DF5 RID: 11765
		DLG_AS10_HD_Grunts_006_comm,
		// Token: 0x04002DF6 RID: 11766
		DLG_AS10_HD_Grunts_007_comm,
		// Token: 0x04002DF7 RID: 11767
		DLG_AS10_HD_Grunts_008_comm,
		// Token: 0x04002DF8 RID: 11768
		DLG_AS10_HD_Grunts_009_comm,
		// Token: 0x04002DF9 RID: 11769
		DLG_AS10_HD_Grunts_010_comm,
		// Token: 0x04002DFA RID: 11770
		DLG_AS10_HD_Grunts_011_comm,
		// Token: 0x04002DFB RID: 11771
		DLG_AS10_HD_Grunts_012_comm,
		// Token: 0x04002DFC RID: 11772
		DLG_AS11_LD_001_comm,
		// Token: 0x04002DFD RID: 11773
		DLG_AS11_LD_002_comm,
		// Token: 0x04002DFE RID: 11774
		DLG_AS11_LD_003_comm,
		// Token: 0x04002DFF RID: 11775
		DLG_AS11_LD_004_comm,
		// Token: 0x04002E00 RID: 11776
		DLG_AS11_LD_005_comm,
		// Token: 0x04002E01 RID: 11777
		DLG_AS11_LD_006_comm,
		// Token: 0x04002E02 RID: 11778
		DLG_AS11_LD_007_comm,
		// Token: 0x04002E03 RID: 11779
		DLG_AS11_LD_008_comm,
		// Token: 0x04002E04 RID: 11780
		DLG_AS11_LD_009_comm,
		// Token: 0x04002E05 RID: 11781
		DLG_AS11_LD_010_comm,
		// Token: 0x04002E06 RID: 11782
		DLG_AS11_LD_011_comm,
		// Token: 0x04002E07 RID: 11783
		DLG_AS11_LD_012_comm,
		// Token: 0x04002E08 RID: 11784
		DLG_AS12_SW_001_comm,
		// Token: 0x04002E09 RID: 11785
		DLG_AS12_SW_002_comm,
		// Token: 0x04002E0A RID: 11786
		DLG_AS12_SW_003_comm,
		// Token: 0x04002E0B RID: 11787
		DLG_AS12_SW_004_comm,
		// Token: 0x04002E0C RID: 11788
		DLG_AS12_SW_005_comm,
		// Token: 0x04002E0D RID: 11789
		DLG_AS12_SW_006_comm,
		// Token: 0x04002E0E RID: 11790
		DLG_AS12_SW_007_comm,
		// Token: 0x04002E0F RID: 11791
		DLG_AS12_SW_008_comm,
		// Token: 0x04002E10 RID: 11792
		DLG_AS12_SW_Grunts_001_comm,
		// Token: 0x04002E11 RID: 11793
		DLG_AS12_SW_Grunts_002_comm,
		// Token: 0x04002E12 RID: 11794
		DLG_AS12_SW_Grunts_003_comm,
		// Token: 0x04002E13 RID: 11795
		DLG_AS12_SW_Grunts_004_comm,
		// Token: 0x04002E14 RID: 11796
		DLG_AS12_SW_Grunts_005_comm,
		// Token: 0x04002E15 RID: 11797
		DLG_AS12_SW_Grunts_006_comm,
		// Token: 0x04002E16 RID: 11798
		DLG_AS12_SW_Grunts_007_comm,
		// Token: 0x04002E17 RID: 11799
		DLG_AS12_SW_Grunts_008_comm,
		// Token: 0x04002E18 RID: 11800
		DLG_AS12_SW_Grunts_009_comm,
		// Token: 0x04002E19 RID: 11801
		DLG_AS12_SW_Grunts_010_comm,
		// Token: 0x04002E1A RID: 11802
		DLG_AS12_SW_Grunts_011_comm,
		// Token: 0x04002E1B RID: 11803
		DLG_AS12_SW_Grunts_012_comm,
		// Token: 0x04002E1C RID: 11804
		DLG_AS13_KU_001_comm,
		// Token: 0x04002E1D RID: 11805
		DLG_AS13_KU_002_comm,
		// Token: 0x04002E1E RID: 11806
		DLG_AS13_KU_003_comm,
		// Token: 0x04002E1F RID: 11807
		DLG_AS13_KU_004_comm,
		// Token: 0x04002E20 RID: 11808
		DLG_AS13_KU_005_comm,
		// Token: 0x04002E21 RID: 11809
		DLG_AS13_KU_006_comm,
		// Token: 0x04002E22 RID: 11810
		DLG_AS13_KU_007_comm,
		// Token: 0x04002E23 RID: 11811
		DLG_AS13_KU_008_comm,
		// Token: 0x04002E24 RID: 11812
		DLG_AS13_KU_Grunts_001_comm,
		// Token: 0x04002E25 RID: 11813
		DLG_AS13_KU_Grunts_002_comm,
		// Token: 0x04002E26 RID: 11814
		DLG_AS13_KU_Grunts_003_comm,
		// Token: 0x04002E27 RID: 11815
		DLG_AS13_KU_Grunts_004_comm,
		// Token: 0x04002E28 RID: 11816
		DLG_AS13_KU_Grunts_005_comm,
		// Token: 0x04002E29 RID: 11817
		DLG_AS13_KU_Grunts_006_comm,
		// Token: 0x04002E2A RID: 11818
		DLG_AS13_KU_Grunts_007_comm,
		// Token: 0x04002E2B RID: 11819
		DLG_AS13_KU_Grunts_008_comm,
		// Token: 0x04002E2C RID: 11820
		DLG_AS13_KU_Grunts_009_comm,
		// Token: 0x04002E2D RID: 11821
		DLG_AS13_KU_Grunts_010_comm,
		// Token: 0x04002E2E RID: 11822
		DLG_AS13_KU_Grunts_011_comm,
		// Token: 0x04002E2F RID: 11823
		DLG_AS13_KU_Grunts_012_comm,
		// Token: 0x04002E30 RID: 11824
		DLG_Shortpaw_Generic_003_comm,
		// Token: 0x04002E31 RID: 11825
		DLG_Riley_CP_004_comm,
		// Token: 0x04002E32 RID: 11826
		DLG_AS7_HH_013,
		// Token: 0x04002E33 RID: 11827
		DLG_AS7_HH_014,
		// Token: 0x04002E34 RID: 11828
		DLG_AS7_HH_015,
		// Token: 0x04002E35 RID: 11829
		DLG_AS7_HH_016,
		// Token: 0x04002E36 RID: 11830
		DLG_AS7_HH_017,
		// Token: 0x04002E37 RID: 11831
		DLG_AS7_HH_018,
		// Token: 0x04002E38 RID: 11832
		DLG_AS7_HH_019,
		// Token: 0x04002E39 RID: 11833
		DLG_AS7_HH_020,
		// Token: 0x04002E3A RID: 11834
		DLG_AS7_HH_021,
		// Token: 0x04002E3B RID: 11835
		DLG_AS7_HH_022,
		// Token: 0x04002E3C RID: 11836
		DLG_AS7_HH_023,
		// Token: 0x04002E3D RID: 11837
		DLG_AS7_HH_024,
		// Token: 0x04002E3E RID: 11838
		DLG_TrainerRebelGuerilla_Greeting,
		// Token: 0x04002E3F RID: 11839
		DLG_TrainerRebelGuerilla_Purchased,
		// Token: 0x04002E40 RID: 11840
		DLG_TrainerSmuggler2_Greeting,
		// Token: 0x04002E41 RID: 11841
		DLG_TrainerSmuggler2_Purchased,
		// Token: 0x04002E42 RID: 11842
		DLG_TrainerBountyHunter_Greeting,
		// Token: 0x04002E43 RID: 11843
		DLG_TrainerBountyHunter_Purchased,
		// Token: 0x04002E44 RID: 11844
		DLG_TrainerSmuggler1_Greeting,
		// Token: 0x04002E45 RID: 11845
		DLG_TrainerSmuggler1_Purchased,
		// Token: 0x04002E46 RID: 11846
		DLG_TrainerBodyguard2_Greeting,
		// Token: 0x04002E47 RID: 11847
		DLG_TrainerBodyguard2_Purchased,
		// Token: 0x04002E48 RID: 11848
		DLG_TrainerCommando_Greeting,
		// Token: 0x04002E49 RID: 11849
		DLG_TrainerCommando_Purchased,
		// Token: 0x04002E4A RID: 11850
		DLG_TrainerBodyguard1_Greeting,
		// Token: 0x04002E4B RID: 11851
		DLG_TrainerBodyguard1_Purchased,
		// Token: 0x04002E4C RID: 11852
		DLG_TrainerEnforcer_Greeting,
		// Token: 0x04002E4D RID: 11853
		DLG_TrainerEnforcer_Purchased,
		// Token: 0x04002E4E RID: 11854
		DLG_TrainerContractAssassin_Greeting,
		// Token: 0x04002E4F RID: 11855
		DLG_TrainerContractAssassin_Purchased,
		// Token: 0x04002E50 RID: 11856
		DLG_GS1_TLM_014,
		// Token: 0x04002E51 RID: 11857
		DLG_GS1_TLM_015,
		// Token: 0x04002E52 RID: 11858
		DLG_Riley_Distorted,
		// Token: 0x04002E53 RID: 11859
		DLG_Riley_Injured,
		// Token: 0x04002E54 RID: 11860
		DLG_A2_Adelhard_ImperialPrison_Dp1_14p8_3_003,
		// Token: 0x04002E55 RID: 11861
		DLG_TrainerDiplomat_Greeting,
		// Token: 0x04002E56 RID: 11862
		DLG_TrainerDiplomat_Purchased,
		// Token: 0x04002E57 RID: 11863
		DLG_TrainerSaboteur_Greeting,
		// Token: 0x04002E58 RID: 11864
		DLG_TrainerSaboteur_Purchased,
		// Token: 0x04002E59 RID: 11865
		DLG_Cinematic_CloudCityFalling_Cymbal,
		// Token: 0x04002E5A RID: 11866
		DLG_Stinger_13,
		// Token: 0x04002E5B RID: 11867
		DLG_Stinger_14,
		// Token: 0x04002E5C RID: 11868
		DLG_Stinger_15,
		// Token: 0x04002E5D RID: 11869
		DLG_Stinger_16,
		// Token: 0x04002E5E RID: 11870
		DLG_Stinger_17,
		// Token: 0x04002E5F RID: 11871
		DLG_Stinger_18,
		// Token: 0x04002E60 RID: 11872
		DLG_Stinger_19,
		// Token: 0x04002E61 RID: 11873
		DLG_Stinger_20,
		// Token: 0x04002E62 RID: 11874
		DLG_Stinger_21,
		// Token: 0x04002E63 RID: 11875
		DLG_Stinger_22,
		// Token: 0x04002E64 RID: 11876
		DLG_Stinger_23,
		// Token: 0x04002E65 RID: 11877
		DLG_Stinger_24,
		// Token: 0x04002E66 RID: 11878
		DLG_Stinger_25,
		// Token: 0x04002E67 RID: 11879
		DLG_Stinger_26,
		// Token: 0x04002E68 RID: 11880
		DLG_Stinger_27,
		// Token: 0x04002E69 RID: 11881
		DLG_Stinger_28,
		// Token: 0x04002E6A RID: 11882
		DLG_Stinger_29,
		// Token: 0x04002E6B RID: 11883
		DLG_Stinger_30,
		// Token: 0x04002E6C RID: 11884
		DLG_Stinger_31,
		// Token: 0x04002E6D RID: 11885
		DLG_Stinger_32,
		// Token: 0x04002E6E RID: 11886
		DLG_Stinger_33,
		// Token: 0x04002E6F RID: 11887
		DLG_Stinger_34,
		// Token: 0x04002E70 RID: 11888
		DLG_Stinger_35,
		// Token: 0x04002E71 RID: 11889
		DLG_Stinger_36,
		// Token: 0x04002E72 RID: 11890
		DLG_Stinger_37,
		// Token: 0x04002E73 RID: 11891
		DLG_Stinger_38,
		// Token: 0x04002E74 RID: 11892
		DLG_Stinger_39,
		// Token: 0x04002E75 RID: 11893
		DLG_Stinger_40,
		// Token: 0x04002E76 RID: 11894
		DLG_Stinger_41,
		// Token: 0x04002E77 RID: 11895
		DLG_Stinger_42,
		// Token: 0x04002E78 RID: 11896
		DLG_Stinger_43,
		// Token: 0x04002E79 RID: 11897
		DLG_Stinger_44,
		// Token: 0x04002E7A RID: 11898
		DLG_Stinger_45,
		// Token: 0x04002E7B RID: 11899
		DLG_Stinger_46,
		// Token: 0x04002E7C RID: 11900
		DLG_Stinger_47,
		// Token: 0x04002E7D RID: 11901
		DLG_Stinger_48,
		// Token: 0x04002E7E RID: 11902
		DLG_VendorDataBroker_Greeting,
		// Token: 0x04002E7F RID: 11903
		DLG_VendorDataBroker_Purchased,
		// Token: 0x04002E80 RID: 11904
		DLG_TrainerLightSide_Greeting,
		// Token: 0x04002E81 RID: 11905
		DLG_TrainerLightSide_Purchased,
		// Token: 0x04002E82 RID: 11906
		DLG_TrainerDarkSide_Greeting,
		// Token: 0x04002E83 RID: 11907
		DLG_TrainerDarkSide_Purchased,
		// Token: 0x04002E84 RID: 11908
		DLG_Stinger_49,
		// Token: 0x04002E85 RID: 11909
		DLG_Stinger_50,
		// Token: 0x04002E86 RID: 11910
		DLG_Stinger_51,
		// Token: 0x04002E87 RID: 11911
		DLG_Stinger_52,
		// Token: 0x04002E88 RID: 11912
		DLG_Stinger_53,
		// Token: 0x04002E89 RID: 11913
		DLG_Stinger_54,
		// Token: 0x04002E8A RID: 11914
		DLG_Stinger_55,
		// Token: 0x04002E8B RID: 11915
		DLG_Stinger_56,
		// Token: 0x04002E8C RID: 11916
		DLG_Stinger_57,
		// Token: 0x04002E8D RID: 11917
		DLG_Stinger_58,
		// Token: 0x04002E8E RID: 11918
		DLG_Stinger_59,
		// Token: 0x04002E8F RID: 11919
		DLG_Stinger_60,
		// Token: 0x04002E90 RID: 11920
		DLG_Stinger_61,
		// Token: 0x04002E91 RID: 11921
		DLG_Stinger_62,
		// Token: 0x04002E92 RID: 11922
		DLG_Stinger_63,
		// Token: 0x04002E93 RID: 11923
		DLG_Stinger_64,
		// Token: 0x04002E94 RID: 11924
		DLG_Stinger_65,
		// Token: 0x04002E95 RID: 11925
		DLG_Stinger_66,
		// Token: 0x04002E96 RID: 11926
		DLG_Stinger_67,
		// Token: 0x04002E97 RID: 11927
		DLG_Stinger_68,
		// Token: 0x04002E98 RID: 11928
		DLG_Stinger_69,
		// Token: 0x04002E99 RID: 11929
		DLG_Happy_CP_001_Effected,
		// Token: 0x04002E9A RID: 11930
		DLG_Riley_Generic_009_Effected,
		// Token: 0x04002E9B RID: 11931
		DLG_LS_Xiath_CloudCity_LS3_025_Effected,
		// Token: 0x04002E9C RID: 11932
		DLG_AS6_GH_005_Effected,
		// Token: 0x04002E9D RID: 11933
		DLG_GS11_IM_007_Effected,
		// Token: 0x04002E9E RID: 11934
		DLG_AS8_UG_003_Effected,
		// Token: 0x04002E9F RID: 11935
		DLG_FS_Shelish_Hoth_DS1_026_Effected,
		// Token: 0x04002EA0 RID: 11936
		DLG_FS_Shelish_Anoat_DS3_025_Effected,
		// Token: 0x04002EA1 RID: 11937
		DLG_FS_Shelish_CloudCity_DS4_019_Effected,
		// Token: 0x04002EA2 RID: 11938
		DLG_Shelish_Generic_006_Effected,
		// Token: 0x04002EA3 RID: 11939
		DLG_Shelish_Generic_005_Effected,
		// Token: 0x04002EA4 RID: 11940
		DLG_VendorCrystal1_Greeting,
		// Token: 0x04002EA5 RID: 11941
		DLG_VendorCrystal2_Greeting,
		// Token: 0x04002EA6 RID: 11942
		DLG_VendorCrystal3_Greeting,
		// Token: 0x04002EA7 RID: 11943
		DLG_VendorCrystal1_Purchased,
		// Token: 0x04002EA8 RID: 11944
		DLG_VendorCrystal2_Purchased,
		// Token: 0x04002EA9 RID: 11945
		DLG_VendorCrystal3_Purchased,
		// Token: 0x04002EAA RID: 11946
		DLG_VendorSpecialty_Greeting,
		// Token: 0x04002EAB RID: 11947
		DLG_VendorSpecialty_Purchased,
		// Token: 0x04002EAC RID: 11948
		DLG_TrainerBodyguard3_Greeting,
		// Token: 0x04002EAD RID: 11949
		DLG_TrainerBodyguard3_Purchased,
		// Token: 0x04002EAE RID: 11950
		DLG_Stinger_FTE02_HappyLP,
		// Token: 0x04002EAF RID: 11951
		DLG_Stinger_FTE02_HappyOutro,
		// Token: 0x04002EB0 RID: 11952
		DLG_VendorLandoMerchant_Greeting,
		// Token: 0x04002EB1 RID: 11953
		DLG_VendorLandoMerchant_Purchased,
		// Token: 0x04002EB2 RID: 11954
		DLG_Cine_FTE02_Mine,
		// Token: 0x04002EB3 RID: 11955
		DLG_Cine_FTE02_Mine2,
		// Token: 0x04002EB4 RID: 11956
		DLG_Cine_Mataou_2_1,
		// Token: 0x04002EB5 RID: 11957
		DLG_Cine_Mataou_2_2
	}

	// Token: 0x02000430 RID: 1072
	public enum eDungeonMusicLevel
	{
		// Token: 0x04002EB7 RID: 11959
		Unknown = -1,
		// Token: 0x04002EB8 RID: 11960
		Lo,
		// Token: 0x04002EB9 RID: 11961
		Med,
		// Token: 0x04002EBA RID: 11962
		Hi,
		// Token: 0x04002EBB RID: 11963
		Resolution
	}

	// Token: 0x02000431 RID: 1073
	public enum eGroundType
	{
		// Token: 0x04002EBD RID: 11965
		Untagged = -1,
		// Token: 0x04002EBE RID: 11966
		Bush,
		// Token: 0x04002EBF RID: 11967
		Dirt,
		// Token: 0x04002EC0 RID: 11968
		Grass,
		// Token: 0x04002EC1 RID: 11969
		Puddle,
		// Token: 0x04002EC2 RID: 11970
		Sand,
		// Token: 0x04002EC3 RID: 11971
		StoneBridge,
		// Token: 0x04002EC4 RID: 11972
		StoneTile,
		// Token: 0x04002EC5 RID: 11973
		Wood,
		// Token: 0x04002EC6 RID: 11974
		Metal,
		// Token: 0x04002EC7 RID: 11975
		Grate,
		// Token: 0x04002EC8 RID: 11976
		Snow
	}
}
