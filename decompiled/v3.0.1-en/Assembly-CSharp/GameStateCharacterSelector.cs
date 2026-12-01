using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x0200055E RID: 1374
[GameState(eGameState.CharacterSelector)]
public class GameStateCharacterSelector : GameState
{
	// Token: 0x06002BA9 RID: 11177 RVA: 0x000FF0E8 File Offset: 0x000FD2E8
	public override IEnumerator Start(eGameState oldStateEnum, System.Action onReady)
	{
		Hashtable eventData = new Hashtable();
		eventData["start_event"] = FusionTelemetry.eStartEvent.CharacterSelectStarted;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, eventData, false);
		if (AudioHierarchyHelper.Instance != null && AudioHierarchyHelper.Instance.enabled)
		{
			AudioHierarchyHelper.Instance.Reload(true, false, false);
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.Ambience_CharacterSelect, true);
		EventManager.instance.AddListener<CharacterSelectionCompleteEvent>(new EventManager.EventDelegate<CharacterSelectionCompleteEvent>(this.OnCharacterSelectorCompleted), 0);
		if (GameStateCharacterSelector.isGoToNewCharacter || CharacterManager.Instance.GetCharacterIdList().Count == 0)
		{
			this.LoadLevel("NewCharacter");
			GameStateCharacterSelector.isGoToNewCharacter = false;
		}
		else if (GameStateCharacterSelector.isGoToCustomization)
		{
			Customization.GoToCustomization();
			GameStateCharacterSelector.isGoToCustomization = false;
		}
		else
		{
			this.LoadLevel("CharacterSelector");
		}
		GameStateManager.ToOverworldEvent += this.GoToOverworld;
		GameStateManager.ToDungeonEvent += this.GoToDungeon;
		if (UIHierarchyHelper.Instance != null && UIHierarchyHelper.Instance.enabled)
		{
			UIHierarchyHelper.Instance.Reload(true, false, false);
		}
		PartyHandler.Initialize();
		PartyHandler.Instance.PartyInfoUpdatedEvent += this.OnPartyInfoUpdated;
		PartyHandler.Instance.UpdatePartyInfo();
		onReady();
		while (Assets.IsLoadingScene)
		{
			yield return null;
		}
		eventData = new Hashtable();
		eventData["start_event"] = FusionTelemetry.eStartEvent.CharacterSelectLoaded;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, eventData, false);
		global::PerformanceManager.Instance.StartFPSCounter();
		yield break;
	}

	// Token: 0x06002BAA RID: 11178 RVA: 0x000FF114 File Offset: 0x000FD314
	public override void End(GameState newState, System.Action onComplete)
	{
		base.End(newState, onComplete);
		global::PerformanceManager.Instance.StopAndReportFPSCounter();
		Coroutines.Run(this.Cleanup(newState, onComplete));
	}

	// Token: 0x06002BAB RID: 11179 RVA: 0x000FF144 File Offset: 0x000FD344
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
		PartyHandler.Instance.PartyInfoUpdatedEvent -= this.OnPartyInfoUpdated;
		EventManager.instance.RemoveListener<CharacterSelectionCompleteEvent>(new EventManager.EventDelegate<CharacterSelectionCompleteEvent>(this.OnCharacterSelectorCompleted));
		GameStateManager.ToOverworldEvent -= this.GoToOverworld;
		GameStateManager.ToDungeonEvent -= this.GoToDungeon;
		Assets.UnloadDynamicBundles();
		Assets.UnloadUnusedAssets();
		onComplete();
		yield break;
	}

	// Token: 0x06002BAC RID: 11180 RVA: 0x000FF170 File Offset: 0x000FD370
	private void GoToOverworld(bool dungeonCompleted, OverworldRegionModel requiredRegion, int spawnAtWaypoint, POILocator? travelTarget, FusionStarSystem mapStarSystem)
	{
		GameState.Mgr.SetGameState<GameStateOverworld>(delegate(GameStateOverworld newState)
		{
			newState.WasPreviousDungeonCompleted = dungeonCompleted;
			newState.Region = requiredRegion;
			newState.SpawnAtWaypoint = spawnAtWaypoint;
			newState.TravelTarget = travelTarget;
			newState.MapStarSystem = mapStarSystem;
		});
	}

	// Token: 0x06002BAD RID: 11181 RVA: 0x000FF1C0 File Offset: 0x000FD3C0
	private void GoToDungeon(DungeonModel dungeon, bool isStoryManagerDungeon)
	{
		DungeonSetupManager.Instance.SelectDungeon(dungeon);
		DungeonSetupManager.Instance.StartDungeon(delegate
		{
		}, isStoryManagerDungeon);
	}

	// Token: 0x06002BAE RID: 11182 RVA: 0x000FF1F8 File Offset: 0x000FD3F8
	private void OnCharacterSelectorCompleted(CharacterSelectionCompleteEvent e)
	{
		CharacterManager.Instance.LatestCharacterId = e.characterID;
		this.OpenCharacter();
	}

	// Token: 0x06002BAF RID: 11183 RVA: 0x000FF210 File Offset: 0x000FD410
	private void OpenCharacter()
	{
		CharacterManager.Instance.OpenCharacter(CharacterManager.Instance.LatestCharacterId, true, new System.Action<eResponseCode>(this.OnCharacterOpened));
	}

	// Token: 0x06002BB0 RID: 11184 RVA: 0x000FF240 File Offset: 0x000FD440
	private void OnCharacterOpened(eResponseCode response)
	{
		if (response.CheckAndShowModal(null))
		{
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			if (string.IsNullOrEmpty(currentCharacter.PortraitId))
			{
				EventManager.instance.AddListener<PlayerPortraitChangedEvent>(new EventManager.EventDelegate<PlayerPortraitChangedEvent>(this.OnCharacterPortraitReady), 0);
				CharacterPortraitManager.Instance.TakeCharacterPortrait(currentCharacter);
			}
			else
			{
				this.OnCharacterOpenedInternal(currentCharacter);
			}
		}
	}

	// Token: 0x06002BB1 RID: 11185 RVA: 0x000FF2A4 File Offset: 0x000FD4A4
	private void OnCharacterPortraitReady(PlayerPortraitChangedEvent evt)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (evt.PlayerID == Hub.Instance.LoginManager.LocalUserId && evt.CharacterID == currentCharacter.Id)
		{
			EventManager.instance.RemoveListener<PlayerPortraitChangedEvent>(new EventManager.EventDelegate<PlayerPortraitChangedEvent>(this.OnCharacterPortraitReady));
			this.OnCharacterOpenedInternal(currentCharacter);
		}
	}

	// Token: 0x06002BB2 RID: 11186 RVA: 0x000FF30C File Offset: 0x000FD50C
	private void OnCharacterOpenedInternal(CharacterRecord characterRecord)
	{
		this.ShowLoadingScreen(delegate
		{
			base.OnOpenedCharacterLoadingScreen();
		});
		QuestModel currentQuest = global::QuestManager.Instance().GetCurrentQuest();
		QuestObjectiveModel currentObjective = global::QuestManager.Instance().GetCurrentObjective();
		Hashtable hashtable = new Hashtable();
		if (currentQuest != null && currentObjective != null)
		{
			hashtable["quest_id"] = currentQuest.questGuid;
			hashtable["quest_index"] = currentQuest.QuestIndex;
			hashtable["quest_name"] = currentQuest.questName;
			hashtable["objective_name"] = currentObjective.objectiveName;
			hashtable["objective_index"] = currentQuest.GetQuestObjectiveIndex(currentObjective);
		}
		if (characterRecord != null)
		{
			hashtable["class"] = characterRecord.GeneralRecord.CharacterRace;
			hashtable["gender"] = characterRecord.GeneralRecord.gender;
			hashtable["level"] = characterRecord.GeneralRecord.level;
			hashtable["created"] = characterRecord.SparxCharacterData.CreatedOn;
			hashtable["last_dungeon_completed"] = characterRecord.SparxCharacterData.LastDungeonCompleted;
			DungeonModel model = DungeonCatalog.Instance.GetModel(characterRecord.SparxCharacterData.LastDungeonCompleted);
			if (model != null)
			{
				hashtable["last_dungeon_completed_name"] = model.biNickname;
			}
		}
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.CHARACTER_SELECT, 1, hashtable, false);
	}

	// Token: 0x06002BB3 RID: 11187 RVA: 0x000FF48C File Offset: 0x000FD68C
	private void OnPartyInfoUpdated(Id leader, List<PartyMemberData> members, List<PartyInviteeData> invitees)
	{
		if (members != null)
		{
			PartyHandler.Instance.LeaveParty();
		}
	}

	// Token: 0x06002BB4 RID: 11188 RVA: 0x000FF4A0 File Offset: 0x000FD6A0
	private void OnRetryConfirmed(eModalButtons button)
	{
		this.OpenCharacter();
	}

	// Token: 0x04003514 RID: 13588
	public static bool isGoToNewCharacter;

	// Token: 0x04003515 RID: 13589
	public static bool isGoToCustomization;

	// Token: 0x04003516 RID: 13590
	public static bool isFromGameToCustomization;
}
