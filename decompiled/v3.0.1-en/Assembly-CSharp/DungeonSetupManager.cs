using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000604 RID: 1540
public class DungeonSetupManager
{
	// Token: 0x0600315B RID: 12635 RVA: 0x0011ABC0 File Offset: 0x00118DC0
	private DungeonSetupManager()
	{
		MultiplayerSession.DungeonChanged += this.OnDungeonChanged;
		MultiplayerSession.TaskDifficultyChanged += this.OnTaskDifficultyChanged;
		GameEngine.Instance.LoginListener.LogoffEvent += this.OnLogOff;
	}

	// Token: 0x17000717 RID: 1815
	// (get) Token: 0x0600315C RID: 12636 RVA: 0x0011AC18 File Offset: 0x00118E18
	public static DungeonSetupManager Instance
	{
		get
		{
			if (DungeonSetupManager._instance == null)
			{
				DungeonSetupManager._instance = new DungeonSetupManager();
			}
			return DungeonSetupManager._instance;
		}
	}

	// Token: 0x17000718 RID: 1816
	// (get) Token: 0x0600315D RID: 12637 RVA: 0x0011AC34 File Offset: 0x00118E34
	private static bool GameCreated
	{
		get
		{
			return Hub.Instance != null && Hub.Instance.GameManager != null && Hub.Instance.GameManager.Game != null;
		}
	}

	// Token: 0x17000719 RID: 1817
	// (get) Token: 0x0600315E RID: 12638 RVA: 0x0011AC78 File Offset: 0x00118E78
	private static Game CurrentGame
	{
		get
		{
			if (!DungeonSetupManager.GameCreated)
			{
				return null;
			}
			return Hub.Instance.GameManager.Game;
		}
	}

	// Token: 0x1700071A RID: 1818
	// (get) Token: 0x0600315F RID: 12639 RVA: 0x0011AC98 File Offset: 0x00118E98
	public bool GameStarted
	{
		get
		{
			return this._gameStarted;
		}
	}

	// Token: 0x1700071B RID: 1819
	// (get) Token: 0x06003160 RID: 12640 RVA: 0x0011ACA0 File Offset: 0x00118EA0
	public DungeonModel Dungeon
	{
		get
		{
			return this._dungeon;
		}
	}

	// Token: 0x1700071C RID: 1820
	// (get) Token: 0x06003161 RID: 12641 RVA: 0x0011ACA8 File Offset: 0x00118EA8
	// (set) Token: 0x06003162 RID: 12642 RVA: 0x0011ACB0 File Offset: 0x00118EB0
	public bool ShouldWaitOnTransition
	{
		get
		{
			return this._shouldWaitOnTransition;
		}
		set
		{
			this._shouldWaitOnTransition = value;
			EB.Replication.Manager.BlockLevelLoading = this._shouldWaitOnTransition;
		}
	}

	// Token: 0x1700071D RID: 1821
	// (get) Token: 0x06003163 RID: 12643 RVA: 0x0011ACC4 File Offset: 0x00118EC4
	public bool IsStartingDungeon
	{
		get
		{
			return this._startingDungeon;
		}
	}

	// Token: 0x1700071E RID: 1822
	// (get) Token: 0x06003164 RID: 12644 RVA: 0x0011ACCC File Offset: 0x00118ECC
	// (set) Token: 0x06003165 RID: 12645 RVA: 0x0011ACD4 File Offset: 0x00118ED4
	public TaskBase Task
	{
		get
		{
			return this._taskBase;
		}
		set
		{
			this._taskBase = value;
		}
	}

	// Token: 0x1700071F RID: 1823
	// (get) Token: 0x06003166 RID: 12646 RVA: 0x0011ACE0 File Offset: 0x00118EE0
	// (set) Token: 0x06003167 RID: 12647 RVA: 0x0011ACE8 File Offset: 0x00118EE8
	public QuestDifficulty.QuestDifficultyType TaskDifficulty
	{
		get
		{
			return this._taskDifficulty;
		}
		set
		{
			this._taskDifficulty = value;
		}
	}

	// Token: 0x17000720 RID: 1824
	// (get) Token: 0x06003168 RID: 12648 RVA: 0x0011ACF4 File Offset: 0x00118EF4
	public int MaxCharacters
	{
		get
		{
			return (!(this._dungeon == null)) ? this._dungeon.maxCharacters : 1;
		}
	}

	// Token: 0x06003169 RID: 12649 RVA: 0x0011AD24 File Offset: 0x00118F24
	public void CreateGame(System.Action onComplete)
	{
		if (this._creatingGame || this._joiningGame)
		{
			Coroutines.Run(this.WaitForGame(onComplete));
		}
		else
		{
			this._creatingGame = true;
			Coroutines.Run(this.CreateGameCoroutine(delegate
			{
				this._creatingGame = false;
				onComplete();
			}));
		}
	}

	// Token: 0x0600316A RID: 12650 RVA: 0x0011AD94 File Offset: 0x00118F94
	public void GetOrCreateGame(System.Action onComplete)
	{
		if (DungeonSetupManager.GameCreated)
		{
			onComplete();
		}
		else
		{
			this.CreateGame(onComplete);
		}
	}

	// Token: 0x0600316B RID: 12651 RVA: 0x0011ADB4 File Offset: 0x00118FB4
	public void JoinGame(string gameKey, System.Action onComplete)
	{
		DebugSystem.Log(string.Concat(new object[]
		{
			"Joingame JoinGame ",
			this._joiningGame,
			" creatingame=",
			this._creatingGame
		}), LogType.Log);
		if (this._joiningGame || this._creatingGame)
		{
			Coroutines.Run(this.WaitForGame(onComplete));
		}
		else
		{
			this._joiningGame = true;
			Coroutines.Run(this.JoinCoroutine(gameKey, delegate
			{
				this._joiningGame = false;
				onComplete();
			}));
		}
	}

	// Token: 0x0600316C RID: 12652 RVA: 0x0011AE60 File Offset: 0x00119060
	public void CleanUp(System.Action onComplete)
	{
		DebugSystem.Log(string.Concat(new object[]
		{
			"Cleanup DungeonSetupManager",
			this._creatingGame,
			" joiningGame=",
			this._joiningGame,
			" GameCreated=",
			DungeonSetupManager.GameCreated
		}), LogType.Log);
		if (this._creatingGame || this._joiningGame)
		{
			Coroutines.Run(this.WaitForGame(delegate
			{
				PartyHandler.Instance.LeaveParty();
				Coroutines.Run(this.CleanUpCoroutine(onComplete));
			}));
		}
		else if (DungeonSetupManager.GameCreated)
		{
			PartyHandler.Instance.LeaveParty();
			Coroutines.Run(this.CleanUpCoroutine(onComplete));
		}
		else
		{
			PartyHandler.Instance.LeaveParty();
			onComplete();
		}
	}

	// Token: 0x0600316D RID: 12653 RVA: 0x0011AF48 File Offset: 0x00119148
	public void StartDungeon(System.Action onComplete, bool needsStoryManagerRefresh = false)
	{
		if (!LoginListenerFusion.IsLoggedIn)
		{
			UnityEngine.Debug.LogWarning("Disconnect during dungeon start");
			return;
		}
		if (!this._startingDungeon)
		{
			if (this._dungeon == null)
			{
				UnityEngine.Debug.LogError("DungeonSetupManager.StartDungeon called with null dungeon selected");
				return;
			}
			this._startingDungeon = true;
			SparxAPI.ShowLoadingSpinner();
			Coroutines.Run(this.StartDungeonCoroutine(delegate
			{
				SparxAPI.HideLoadingSpinner();
				this._startingDungeon = false;
				onComplete();
			}, needsStoryManagerRefresh));
		}
	}

	// Token: 0x0600316E RID: 12654 RVA: 0x0011AFCC File Offset: 0x001191CC
	public void SelectDungeon(DungeonModel dungeon)
	{
		MultiplayerSession.UpdateDungeon(dungeon);
	}

	// Token: 0x0600316F RID: 12655 RVA: 0x0011AFD4 File Offset: 0x001191D4
	public void SelectTaskDifficulty(TaskBase taskBase, QuestDifficulty.QuestDifficultyType difficulty, DungeonModel dungeon)
	{
		MultiplayerSession.UpdateTaskDifficulty(taskBase, difficulty, dungeon);
	}

	// Token: 0x06003170 RID: 12656 RVA: 0x0011AFE0 File Offset: 0x001191E0
	private IEnumerator CreateGameCoroutine(System.Action onComplete)
	{
		this.RegisterEvents();
		MultiplayerSession.InitPlayerReadyStates();
		if (PartyHandler.Instance.PartyName == null)
		{
			PartyHandler.Instance.CreateParty();
			while (PartyHandler.Instance.PartyName == null)
			{
				yield return null;
			}
		}
		GameManager.CreateGameParams pars = default(GameManager.CreateGameParams);
		pars.MaxPlayers = this.MaxCharacters;
		pars.PlayerAttributes = CharacterUtils.GetLocalPlayerAttributes(CharacterUtils.eHashtableUseCase.Multiplayer);
		pars.Attributes = new Hashtable();
		pars.Attributes["GameName"] = PartyHandler.Instance.PartyName.ToString();
		pars.Attributes["Version"] = "fusion_game";
		pars.Attributes["MaxPlayers"] = pars.MaxPlayers;
		Hub.Instance.GameManager.CreatePrivateGame(PartyHandler.Instance.PartyName.ToString(), pars);
		while (!DungeonSetupManager.GameCreated)
		{
			if (this._joinGameFailed)
			{
				DebugSystem.LogError("Failed to create sparx game");
				onComplete();
				yield break;
			}
			yield return null;
		}
		MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.Ready);
		GameUtils.LeaveCrittercismBreadcrumb("Created Sparx game");
		DebugSystem.Log("Finished creating game", LogType.Log);
		onComplete();
		yield break;
	}

	// Token: 0x06003171 RID: 12657 RVA: 0x0011B00C File Offset: 0x0011920C
	private IEnumerator JoinCoroutine(string gameKey, System.Action onComplete)
	{
		if (this._joinerDungeonReady != null && Hub.Instance.GameManager.Game != null)
		{
			this.UnregisterEvents();
			if (EB.Replication.Manager.IsHost)
			{
				DungeonSetupManager.CurrentGame.End();
			}
			Hub.Instance.GameManager.Disconnect(true);
			Hub.Instance.GameManager.LeaveGame();
			UIWindowingSystem.Instance.CloseAllWindows(true);
			this._joinerDungeonReady = null;
			yield return null;
		}
		this.RegisterEvents();
		MultiplayerSession.InitPlayerReadyStates();
		DebugSystem.Log("Finding an existing game " + gameKey + " " + UserData.PlayerName, LogType.Log);
		GameManager.CreateGameParams pars = default(GameManager.CreateGameParams);
		pars.PlayerAttributes = CharacterUtils.GetLocalPlayerAttributes(CharacterUtils.eHashtableUseCase.Multiplayer);
		pars.Attributes = new Hashtable();
		pars.Attributes["GameName"] = gameKey;
		pars.Attributes["Version"] = "fusion_game";
		this._joinGameFailed = false;
		this._fusionGameJoined = false;
		GameEngine.Instance.GameListener.JoinedGameEvent += this.OnFusionGameJoined;
		Hub.Instance.GameManager.JoinPrivateGame(gameKey, pars);
		float joinStartTime = UnityEngine.Time.time;
		while ((DungeonSetupManager.CurrentGame == null || !this._fusionGameJoined || !PartyHandler.IsInParty) && !this._joinGameFailed)
		{
			yield return null;
			if (UnityEngine.Time.time > joinStartTime + 20f)
			{
				DebugSystem.Log("Join Timeout", LogType.Log);
				this._joinGameFailed = true;
				break;
			}
		}
		GameEngine.Instance.GameListener.JoinedGameEvent -= this.OnFusionGameJoined;
		if (DungeonSetupManager.CurrentGame == null || !PartyHandler.IsInParty)
		{
			this._joinGameFailed = true;
		}
		if (this._joinGameFailed)
		{
			GameUtils.LeaveCrittercismBreadcrumb("Join Sparx game failed");
			UnityEngine.Debug.LogError("Join game failed: " + gameKey);
			if (PartyHandler.IsInParty)
			{
				PartyHandler.Instance.LeaveParty();
			}
		}
		else
		{
			GameUtils.LeaveCrittercismBreadcrumb("Joined Sparx game");
			DebugSystem.Log("Finished joining game", LogType.Log);
			if (this._joinerDungeonReady == null)
			{
				this._joinerDungeonReady = DungeonDifficultyHUDLogic.StartDungeonDifficultyForMultiplayerNonHost(this._taskBase, this._taskDifficulty, this._dungeon);
			}
			MultiplayerSession.DetermineReadyState(this._dungeon);
		}
		onComplete();
		yield break;
	}

	// Token: 0x06003172 RID: 12658 RVA: 0x0011B044 File Offset: 0x00119244
	private void OnFusionGameJoined(Game game)
	{
		this._fusionGameJoined = true;
	}

	// Token: 0x06003173 RID: 12659 RVA: 0x0011B050 File Offset: 0x00119250
	private IEnumerator CleanUpCoroutine(System.Action onComplete)
	{
		this.UnregisterEvents();
		DebugSystem.Log("Destroying multiplayer SparxGame", LogType.Log);
		if (EB.Replication.Manager.IsHost)
		{
			DungeonSetupManager.CurrentGame.End();
		}
		Hub.Instance.GameManager.Disconnect(true);
		Hub.Instance.GameManager.LeaveGame();
		onComplete();
		yield break;
	}

	// Token: 0x06003174 RID: 12660 RVA: 0x0011B07C File Offset: 0x0011927C
	private IEnumerator WaitForGame(System.Action onComplete)
	{
		while (!DungeonSetupManager.GameCreated)
		{
			yield return null;
		}
		onComplete();
		yield break;
	}

	// Token: 0x06003175 RID: 12661 RVA: 0x0011B0A0 File Offset: 0x001192A0
	private IEnumerator StartDungeonCoroutine(System.Action onComplete, bool needsStoryManagerRefresh)
	{
		if (needsStoryManagerRefresh)
		{
			List<TaskBase> tasks = StoryLogQuery.GetAllTasksCurrentlyInProgress(QuestObjective.eType.CompleteDungeon, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
			if (tasks != null && tasks.Count > 0)
			{
				this._taskBase = tasks[0];
				QuestDifficulty.QuestDifficultyType? diff = StoryLogQuery.GetDifficultyForTask(this._taskBase);
				this._taskDifficulty = ((diff == null) ? this._taskBase.GetFirstDifficulty().DifficultyType : diff.Value);
			}
			else
			{
				QuestLine quest;
				DungeonModel forcedDungeon = StoryLogQuery.GetForcedDungeon(out quest);
				if (forcedDungeon != null && quest != null && quest.ForceIntoLog)
				{
					this._taskBase = StoryPrereqs.GetHighestPriorityTaskBase(quest);
					this._taskDifficulty = this._taskBase.GetFirstDifficulty().DifficultyType;
					yield return Coroutines.Run(StoryLog.Instance.AcceptTask(this._taskBase, new QuestDifficulty.QuestDifficultyType?(this._taskDifficulty), "false"));
				}
			}
		}
		bool canContinue = false;
		if (this._dungeon.isSafeZone)
		{
			DebugSystem.Log("Cleaning up DungeonSetupManager because entering a safe zone", LogType.Log);
			this.CleanUp(delegate
			{
				canContinue = true;
			});
			while (!canContinue)
			{
				yield return null;
			}
		}
		if (global::QuestManager.Instance().GetCurrentQuest().QuestIndex == 0)
		{
			CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
			if (currentRecord != null)
			{
				canContinue = false;
				for (int i = 0; i < currentRecord.EquipmentRecord.items.Count; i++)
				{
					currentRecord.EquipmentRecord.EquipItem(currentRecord.EquipmentRecord.items[i]);
				}
				currentRecord.EquipmentRecord.ClearNewItems();
				for (int j = 0; j < currentRecord.AbilitiesRecord.abilities.Count; j++)
				{
					currentRecord.AbilitiesRecord.EquipAbility(currentRecord.AbilitiesRecord.abilities[j]);
				}
				currentRecord.AbilitiesRecord.ClearNewAbilities();
				if (currentRecord.EquipmentRecord.IsDirty || currentRecord.AbilitiesRecord.IsDirty)
				{
					CharacterManager.Instance.UpdateCharacter(currentRecord, true, delegate(eResponseCode response)
					{
						canContinue = true;
					}, true, false);
					while (!canContinue)
					{
						yield return null;
					}
				}
			}
		}
		if (!DungeonSetupManager.GameCreated || DungeonSetupManager.CurrentGame.Players.Count == 1)
		{
			yield return Coroutines.Run(this.StartDungeonOnePlayer(onComplete));
			yield break;
		}
		if (!EB.Replication.Manager.IsHost)
		{
			onComplete();
			yield break;
		}
		int numReadyPlayers = 1;
		foreach (Player player in DungeonSetupManager.CurrentGame.Players)
		{
			if (MultiplayerSession.GetPlayerReadyState(player.UserId) == MultiplayerSession.eReadyState.Ready)
			{
				numReadyPlayers++;
			}
			else
			{
				DungeonSetupManager.CurrentGame.KickPlayer(player.PlayerId);
			}
		}
		if (PartyHandler.IsInParty)
		{
			foreach (PartyMemberData partyMember in PartyHandler.PartyMembers)
			{
				if (MultiplayerSession.GetPlayerReadyState(partyMember.UserId) != MultiplayerSession.eReadyState.Ready)
				{
					PartyHandler.Instance.KickMember(partyMember.UserId);
				}
			}
		}
		while (DungeonSetupManager.GameCreated && DungeonSetupManager.CurrentGame.Players.Count > numReadyPlayers)
		{
			DebugSystem.Log("Waiting for kicked players to disconnect: " + (DungeonSetupManager.CurrentGame.Players.Count - numReadyPlayers), LogType.Log);
			yield return null;
		}
		if (numReadyPlayers <= 1)
		{
			yield return Coroutines.Run(this.StartDungeonOnePlayer(onComplete));
		}
		else
		{
			yield return Coroutines.Run(this.StartDungeonHost(onComplete));
		}
		yield break;
	}

	// Token: 0x06003176 RID: 12662 RVA: 0x0011B0D8 File Offset: 0x001192D8
	private IEnumerator StartDungeonOnePlayer(System.Action onComplete)
	{
		if (this._dungeon == null)
		{
			UnityEngine.Debug.LogError("Cannot start a local game without a dungeon");
			onComplete();
			yield break;
		}
		this.CleanUp(delegate
		{
		});
		GameManager.LocalCreateGameParams pars = default(GameManager.LocalCreateGameParams);
		pars.PlayerAttributes = CharacterUtils.GetLocalPlayerAttributes(CharacterUtils.eHashtableUseCase.Multiplayer);
		pars.Attributes = new Hashtable();
		pars.CampaignAttributes = new Hashtable();
		pars.AIPlayers = new ArrayList();
		Hub.Instance.GameManager.CreateLocalGame(pars);
		while (!DungeonSetupManager.GameCreated)
		{
			yield return null;
		}
		Hub.Instance.GameManager.Game.Start();
		while (this.ShouldWaitOnTransition)
		{
			yield return null;
		}
		DebugSystem.Log("Created and started local game", LogType.Log);
		this.LoadManifestAndTransition(delegate
		{
			this.UnregisterEvents();
			onComplete();
		});
		yield break;
	}

	// Token: 0x06003177 RID: 12663 RVA: 0x0011B104 File Offset: 0x00119304
	private IEnumerator StartDungeonHost(System.Action onComplete)
	{
		if (this._dungeon == null)
		{
			UnityEngine.Debug.LogError("Cannot start a multiplayer game without a dungeon");
			yield break;
		}
		DebugSystem.Log("Starting multiplayer game", LogType.Log);
		this._gameStarted = false;
		while (!DungeonSetupManager.GameCreated)
		{
			yield return null;
		}
		DungeonSetupManager.CurrentGame.Start();
		while (!this._gameStarted)
		{
			yield return null;
		}
		while (this.ShouldWaitOnTransition)
		{
			yield return null;
		}
		onComplete();
		yield return null;
		this.LoadManifestAndTransition(delegate
		{
			this.UnregisterEvents();
		});
		yield break;
	}

	// Token: 0x06003178 RID: 12664 RVA: 0x0011B130 File Offset: 0x00119330
	private void LoadManifestAndTransition(System.Action onComplete)
	{
		if (this._dungeon == null)
		{
			DebugSystem.LogError("Cannot start a level without a dungeon.");
			return;
		}
		DebugSystem.Log("Requesting manifest for dungeon " + this._dungeon.displayName, LogType.Log);
		DungeonModel dungeon = this._dungeon;
		LevelManager manager = Hub.Instance.GetManager<LevelManager>();
		bool isManifestFromTask = null != this._taskBase;
		manager.GetSocketInfo(dungeon, DungeonSetupManager.CurrentGame.Players, isManifestFromTask, delegate(eResponseCode response, string levelToLoad, int dungeonLevel, int requiredChangelist, SocketDataSet sockets)
		{
			if (this._dungeon == null)
			{
				this.ResetAndReturnToLogin();
				return;
			}
			if (response.CheckAndShowModal(new System.Action(this.ResetAndReturnToLogin)))
			{
				DebugSystem.Log("Sending the manifest", LogType.Log);
				GameUtils.LeaveCrittercismBreadcrumb("Sent dungeon manifest");
				bool flag = true;
				MultiplayerSession.UpdateSocketData(levelToLoad, dungeonLevel, requiredChangelist, (!flag) ? null : sockets);
				if (!flag)
				{
					Coroutines.Run(this.CancelJoin(1f, delegate
					{
						UIUtils.ShowContentUpdateScreen();
					}));
				}
				else if (this._dungeon.isSafeZone)
				{
					GameStateManager.Instance.SetGameState<GameStateTown>(delegate(GameStateTown newState)
					{
						newState.Dungeon = this._dungeon;
						newState.DungeonLevel = dungeonLevel;
						newState.SocketData = sockets;
						newState.LevelToLoad = levelToLoad;
						this.ResetFields();
					});
				}
				else
				{
					GameStateManager.Instance.SetGameState<GameStateDungeon>(delegate(GameStateDungeon newState)
					{
						newState.Dungeon = this._dungeon;
						newState.DungeonLevel = dungeonLevel;
						newState.SocketData = sockets;
						newState.LevelToLoad = levelToLoad;
						this.ResetFields();
					});
				}
				onComplete();
			}
		});
	}

	// Token: 0x06003179 RID: 12665 RVA: 0x0011B1C8 File Offset: 0x001193C8
	private void RegisterEvents()
	{
		if (this.countRegisterTimes > 0)
		{
			UnityEngine.Debug.Log("RegisterEvents registered Again.  (This is bad)");
			return;
		}
		this.countRegisterTimes++;
		GameEngine.Instance.GameListener.GameStartedEvent += this.OnGameStarted;
		GameEngine.Instance.GameListener.JoinGameFailedEvent += this.OnJoinGameFailed;
		GameEngine.Instance.GameListener.PlayerJoinedEvent += this.OnPlayerJoined;
		GameEngine.Instance.GameListener.PlayerLeftEvent += this.OnPlayerLeft;
		GameEngine.Instance.GameListener.LeaveGameEvent += this.OnLeaveGame;
		CharacterManager.Instance.OnStaminaRefilled += this.OnStaminaRefilled;
		PartyHandler.Instance.KickMemberEvent += this.OnKickMember;
		MultiplayerSession.SocketDataChanged += this.OnSocketDataChanged;
	}

	// Token: 0x0600317A RID: 12666 RVA: 0x0011B2C0 File Offset: 0x001194C0
	private void UnregisterEvents()
	{
		if (this.countRegisterTimes <= 0)
		{
			UnityEngine.Debug.Log("UnRegisterEvents overly unregistered -- bug but believed harmless");
			return;
		}
		this.countRegisterTimes--;
		GameEngine.Instance.GameListener.GameStartedEvent -= this.OnGameStarted;
		GameEngine.Instance.GameListener.JoinGameFailedEvent -= this.OnJoinGameFailed;
		GameEngine.Instance.GameListener.PlayerJoinedEvent -= this.OnPlayerJoined;
		GameEngine.Instance.GameListener.PlayerLeftEvent -= this.OnPlayerLeft;
		GameEngine.Instance.GameListener.LeaveGameEvent -= this.OnLeaveGame;
		CharacterManager.Instance.OnStaminaRefilled -= this.OnStaminaRefilled;
		PartyHandler.Instance.KickMemberEvent -= this.OnKickMember;
		MultiplayerSession.SocketDataChanged -= this.OnSocketDataChanged;
	}

	// Token: 0x0600317B RID: 12667 RVA: 0x0011B3B8 File Offset: 0x001195B8
	private void OnGameStarted(Game game)
	{
		this._gameStarted = true;
		if (!EB.Replication.Manager.IsHost)
		{
			Coroutines.Run(StoryLog.Instance.AcceptTask(this._taskBase, new QuestDifficulty.QuestDifficultyType?(this.TaskDifficulty), "false"));
			this._waitingForSocketData = true;
			TransitionModel transitionForTask = DungeonSetupManager.GetTransitionForTask(this._taskBase);
			this.ShouldWaitOnTransition = true;
			UIUtils.ShowLoadingScreen(delegate
			{
				this.ShouldWaitOnTransition = false;
				UIWindowingSystem.Instance.CloseAllWindows(true);
				this._joinerDungeonReady = null;
			}, null, transitionForTask);
		}
	}

	// Token: 0x0600317C RID: 12668 RVA: 0x0011B42C File Offset: 0x0011962C
	private void OnJoinGameFailed(string err)
	{
		this._joinGameFailed = true;
	}

	// Token: 0x0600317D RID: 12669 RVA: 0x0011B438 File Offset: 0x00119638
	private void OnPlayerJoined(Game game, Player player)
	{
		MultiplayerSession.SyncReadyState();
		if (EB.Replication.Manager.IsHost)
		{
			MultiplayerSession.UpdateTaskDifficulty(this._taskBase, this._taskDifficulty, this._dungeon);
		}
	}

	// Token: 0x0600317E RID: 12670 RVA: 0x0011B46C File Offset: 0x0011966C
	private void OnPlayerLeft(Game game, Player player)
	{
		if (EB.Replication.Manager.IsHost)
		{
			if (PartyHandler.PartyMembers != null)
			{
				foreach (PartyMemberData partyMemberData in PartyHandler.PartyMembers)
				{
					if (partyMemberData.UserId == player.UserId)
					{
						PartyHandler.Instance.KickMember(partyMemberData.UserId);
						break;
					}
				}
			}
			if (this._joinerDungeonReady != null || this._waitingForSocketData)
			{
				Coroutines.Run(this.CancelJoin(0f, null));
			}
		}
	}

	// Token: 0x0600317F RID: 12671 RVA: 0x0011B538 File Offset: 0x00119738
	private IEnumerator CancelJoin(float cancelDelay = 0f, System.Action onComplete = null)
	{
		yield return new WaitForSeconds(cancelDelay);
		UIUtils.HideLoadingScreen(null);
		this.CleanUp(delegate
		{
			if (this._joinerDungeonReady != null)
			{
				UIWindowingSystem.Instance.CloseAllWindows(true);
			}
			else
			{
				UIHierarchyHelper.Instance.ShowRegularHUD(true, 0f);
			}
			PartyHandler.Instance.UpdatePartyInfo();
			if (onComplete != null)
			{
				onComplete();
			}
		});
		yield break;
	}

	// Token: 0x06003180 RID: 12672 RVA: 0x0011B570 File Offset: 0x00119770
	private void OnLeaveGame(Game game, string reason)
	{
		DebugSystem.Log("Left game: " + reason, LogType.Log);
		PartyHandler.Instance.LeaveParty();
		if (this._joinerDungeonReady != null || this._waitingForSocketData)
		{
			Coroutines.Run(this.CancelJoin(0f, null));
		}
	}

	// Token: 0x06003181 RID: 12673 RVA: 0x0011B5C8 File Offset: 0x001197C8
	private void OnStaminaRefilled()
	{
		MultiplayerSession.DetermineReadyState(this._dungeon);
	}

	// Token: 0x06003182 RID: 12674 RVA: 0x0011B5D8 File Offset: 0x001197D8
	private void OnKickMember(Id playerId)
	{
		if (DungeonSetupManager.GameCreated && DungeonSetupManager.CurrentGame.IsHost)
		{
			foreach (Player player in DungeonSetupManager.CurrentGame.Players)
			{
				if (player.UserId == playerId)
				{
					DungeonSetupManager.CurrentGame.KickPlayer(player.PlayerId);
					return;
				}
			}
			DungeonSetupManager.CurrentGame.WaitKickPlayer(playerId);
		}
	}

	// Token: 0x06003183 RID: 12675 RVA: 0x0011B688 File Offset: 0x00119888
	private void OnTaskDifficultyChanged(TaskBase newTaskBase, QuestDifficulty.QuestDifficultyType difficulty, DungeonModel dungeon)
	{
		this._dungeon = dungeon;
		this._taskDifficulty = difficulty;
		this.SetNewTask(newTaskBase);
		if (DungeonSetupManager.GameCreated && !DungeonSetupManager.CurrentGame.IsHost)
		{
			MultiplayerSession.DetermineReadyState(this._dungeon);
			if (this._joinerDungeonReady != null)
			{
				this._joinerDungeonReady.GetComponent<DungeonDifficultyHUDLogic>().SetUpUIForMultiplayerNonHost(this._taskBase, this._taskDifficulty, this._dungeon);
			}
		}
	}

	// Token: 0x06003184 RID: 12676 RVA: 0x0011B704 File Offset: 0x00119904
	private void OnDungeonChanged(DungeonModel dungeon)
	{
		this._dungeon = dungeon;
		this.ResetTaskInfo();
		if (DungeonSetupManager.GameCreated && !DungeonSetupManager.CurrentGame.IsHost)
		{
			MultiplayerSession.DetermineReadyState(this._dungeon);
		}
		if (this._joinerDungeonReady != null)
		{
			this._joinerDungeonReady.GetComponent<DungeonReadyUI>().SetDungeonModel(dungeon, -1);
		}
	}

	// Token: 0x06003185 RID: 12677 RVA: 0x0011B768 File Offset: 0x00119968
	private void OnSocketDataChanged(string levelToLoad, int dungeonLevel, int requiredChangelist, SocketDataSet socketData)
	{
		if (DungeonSetupManager.GameCreated && !EB.Replication.Manager.IsHost)
		{
			if (socketData == null || this._dungeon == null)
			{
				Coroutines.Run(this.CancelJoin(0f, null));
			}
			else
			{
				this._waitingForSocketData = false;
				GameUtils.LeaveCrittercismBreadcrumb("Received dungeon manifest");
				DebugSystem.Log("Received socket data -- transitioning to dungeon state", LogType.Log);
				GameStateManager.Instance.SetGameState<GameStateDungeon>(delegate(GameStateDungeon newState)
				{
					this._joinerDungeonReady = null;
					newState.Dungeon = this._dungeon;
					newState.DungeonLevel = dungeonLevel;
					newState.LevelToLoad = levelToLoad;
					newState.SocketData = socketData;
					this.UnregisterEvents();
					this.ResetFields();
					DebugSystem.Log("DungeonSetupManager Game State Done", LogType.Log);
				});
			}
		}
	}

	// Token: 0x06003186 RID: 12678 RVA: 0x0011B814 File Offset: 0x00119A14
	private void OnLogOff(string error, Response response)
	{
		if (this._startingDungeon)
		{
			this.ResetFields();
		}
	}

	// Token: 0x06003187 RID: 12679 RVA: 0x0011B828 File Offset: 0x00119A28
	private void SetNewTask(TaskBase newTaskBase)
	{
		if (DungeonSetupManager.GameCreated && !DungeonSetupManager.CurrentGame.IsHost)
		{
			QuestLine line = StoryDataInterface.FindQuestLineForTask(newTaskBase);
			Coroutines.Run(StoryLog.Instance.StartQuestLine(line, "false"));
		}
		this._taskBase = newTaskBase;
	}

	// Token: 0x06003188 RID: 12680 RVA: 0x0011B874 File Offset: 0x00119A74
	private void ResetFields()
	{
		this._joiningGame = false;
		this._creatingGame = false;
		this._startingDungeon = false;
		this._joinGameFailed = false;
		this._gameStarted = false;
		this._waitingForSocketData = false;
		this._joinerDungeonReady = null;
		this._dungeon = null;
		this.ResetTaskInfo();
	}

	// Token: 0x06003189 RID: 12681 RVA: 0x0011B8C0 File Offset: 0x00119AC0
	private IEnumerator ForceStoryReset(QuestLine quest)
	{
		this._taskBase = StoryPrereqs.GetHighestPriorityTaskBase(quest);
		this._taskDifficulty = this._taskBase.GetFirstDifficulty().DifficultyType;
		yield return Coroutines.Run(StoryLog.Instance.AcceptTask(this._taskBase, new QuestDifficulty.QuestDifficultyType?(this._taskDifficulty), "false"));
		this.ResetFields();
		GameEngine.Instance.StartReturnToLoginCoroutine(null);
		yield break;
	}

	// Token: 0x0600318A RID: 12682 RVA: 0x0011B8EC File Offset: 0x00119AEC
	private void ResetAndReturnToLogin()
	{
		QuestLine questLine;
		DungeonModel forcedDungeon = StoryLogQuery.GetForcedDungeon(out questLine);
		if (forcedDungeon != null && questLine != null && questLine.ForceIntoLog)
		{
			Coroutines.Run(this.ForceStoryReset(questLine));
		}
		else
		{
			this.ResetFields();
			GameEngine.Instance.StartReturnToLoginCoroutine(null);
		}
	}

	// Token: 0x0600318B RID: 12683 RVA: 0x0011B948 File Offset: 0x00119B48
	private void ResetTaskInfo()
	{
		this._taskBase = null;
		this._taskDifficulty = QuestDifficulty.QuestDifficultyType.Unknown;
	}

	// Token: 0x0600318C RID: 12684 RVA: 0x0011B958 File Offset: 0x00119B58
	public static TransitionModel GetTransitionForTask(TaskBase task)
	{
		TransitionModel transitionModel = null;
		if (task != null && task.Line.QuestGiver.Type == QuestGiver.eType.World)
		{
			FusionWorld fusionWorld = null;
			SectorMapHelper.GetSectorRoot().WorldsById.TryGetValue(task.Line.QuestGiver.WorldID, out fusionWorld);
			if (fusionWorld != null && fusionWorld.Parent != SectorMapHelper.GetCurrentStarSystem())
			{
				transitionModel = new LightspeedTransitionModel();
				(transitionModel as LightspeedTransitionModel).world = fusionWorld;
			}
		}
		return transitionModel;
	}

	// Token: 0x04003997 RID: 14743
	private const float JoinGameTimeout = 20f;

	// Token: 0x04003998 RID: 14744
	private static DungeonSetupManager _instance;

	// Token: 0x04003999 RID: 14745
	private bool _joiningGame;

	// Token: 0x0400399A RID: 14746
	private bool _creatingGame;

	// Token: 0x0400399B RID: 14747
	private bool _startingDungeon;

	// Token: 0x0400399C RID: 14748
	private bool _joinGameFailed;

	// Token: 0x0400399D RID: 14749
	private bool _fusionGameJoined;

	// Token: 0x0400399E RID: 14750
	private bool _gameStarted;

	// Token: 0x0400399F RID: 14751
	private bool _waitingForSocketData;

	// Token: 0x040039A0 RID: 14752
	private GameObject _joinerDungeonReady;

	// Token: 0x040039A1 RID: 14753
	private DungeonModel _dungeon;

	// Token: 0x040039A2 RID: 14754
	private TaskBase _taskBase;

	// Token: 0x040039A3 RID: 14755
	private QuestDifficulty.QuestDifficultyType _taskDifficulty = QuestDifficulty.QuestDifficultyType.Unknown;

	// Token: 0x040039A4 RID: 14756
	private bool _shouldWaitOnTransition;

	// Token: 0x040039A5 RID: 14757
	private int countRegisterTimes;
}
