using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004C5 RID: 1221
public class StoryTaskMonitor
{
	// Token: 0x06002802 RID: 10242 RVA: 0x000ED908 File Offset: 0x000EBB08
	private StoryTaskMonitor()
	{
		this.RegisterForGameCallbacks();
	}

	// Token: 0x17000590 RID: 1424
	// (get) Token: 0x06002804 RID: 10244 RVA: 0x000ED91C File Offset: 0x000EBB1C
	// (set) Token: 0x06002805 RID: 10245 RVA: 0x000ED924 File Offset: 0x000EBB24
	public bool NeedRefeshDailyQuest { get; set; }

	// Token: 0x17000591 RID: 1425
	// (get) Token: 0x06002806 RID: 10246 RVA: 0x000ED930 File Offset: 0x000EBB30
	public static StoryTaskMonitor Instance
	{
		get
		{
			StoryTaskMonitor.Create();
			return StoryTaskMonitor._instance;
		}
	}

	// Token: 0x06002807 RID: 10247 RVA: 0x000ED93C File Offset: 0x000EBB3C
	public static void Create()
	{
		if (StoryTaskMonitor._instance == null)
		{
			StoryTaskMonitor._instance = new StoryTaskMonitor();
		}
	}

	// Token: 0x06002808 RID: 10248 RVA: 0x000ED954 File Offset: 0x000EBB54
	public GameObject GetLocationForTask(QuestGiver questGiverForTask, TaskBase baseTask)
	{
		if (baseTask != null)
		{
			if (StoryLogQuery.IsTaskAwaitingTurnIn(baseTask))
			{
				return StoryQuestGiverManager.GetQuestGiverGameObject(StoryDataInterface.FindQuestGiver(baseTask.TurnInNpc), true);
			}
			if (baseTask.Objective != null)
			{
				QuestObjective.eType type = baseTask.Objective.type;
				if (type == QuestObjective.eType.TalkTo)
				{
					if (null != baseTask.Objective.QuestGiver)
					{
						return StoryQuestGiverManager.GetQuestGiverGameObject(baseTask.Objective.QuestGiver, true);
					}
				}
			}
		}
		return StoryQuestGiverManager.GetQuestGiverGameObject(questGiverForTask, true);
	}

	// Token: 0x06002809 RID: 10249 RVA: 0x000ED9E0 File Offset: 0x000EBBE0
	public IEnumerator OnPlayerInteractWithQuestGiver(QuestGiver giverData)
	{
		List<TaskBase> current = StoryLogQuery.GetAllTasksCurrentlyInProgress(QuestObjective.eType.TalkTo, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
		if (current == null || current.Count == 0)
		{
			yield break;
		}
		yield return Coroutines.Run(this.OnTalkTo(current, giverData));
		yield break;
	}

	// Token: 0x0600280A RID: 10250 RVA: 0x000EDA0C File Offset: 0x000EBC0C
	public IEnumerator WaitForTaskMonitor()
	{
		bool doContinue = false;
		System.Action onMonitored = null;
		onMonitored = delegate()
		{
			StoryTaskMonitor storyTaskMonitor = this;
			storyTaskMonitor.onTasksMonitored = (System.Action)Delegate.Remove(storyTaskMonitor.onTasksMonitored, onMonitored);
			doContinue = true;
		};
		this.onTasksMonitored = (System.Action)Delegate.Combine(this.onTasksMonitored, onMonitored);
		while (!doContinue)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600280B RID: 10251 RVA: 0x000EDA28 File Offset: 0x000EBC28
	public IEnumerator OnDungeonComplete(List<RedeemerItem> redeemedItems)
	{
		DungeonModel dungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (null == dungeon || redeemedItems == null)
		{
			yield break;
		}
		GameStateDungeon dungeonState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
		redeemedItems.Clear();
		StoryLog.GrantedPrizeEventHandler prizeDelegate = null;
		prizeDelegate = delegate(List<RedeemerItem> prizes)
		{
			redeemedItems.AddRange(prizes);
			StoryLog.Instance.onGrantedPrize -= prizeDelegate;
		};
		bool setTaskCompleted = false;
		if (dungeonState != null)
		{
			TaskBase currentTask = dungeonState.GetCurrentTask();
			if (currentTask != null)
			{
				if (!setTaskCompleted)
				{
					dungeonState.DungeonTaskCompleted = currentTask;
					setTaskCompleted = true;
					StoryLog.Instance.onGrantedPrize += prizeDelegate;
				}
				yield return Coroutines.Run(StoryLog.Instance.CompleteTaskObjectives(currentTask));
				if (currentTask.ExitLocation.ExitLocationType != QuestExitLocation.eQuestExitLocationType.Unknown)
				{
					StoryLog.Instance.NextExit = currentTask.ExitLocation;
				}
			}
			if (!setTaskCompleted)
			{
				dungeonState.DungeonTaskCompleted = null;
			}
			else
			{
				StoryLog.Instance.onGrantedPrize -= prizeDelegate;
				if (redeemedItems.Count == 0)
				{
					List<TaskBase> awaitingTurnIn = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingTurnIn));
					if (awaitingTurnIn != null && awaitingTurnIn.Count > 0)
					{
						EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStartOverworld), 0);
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x0600280C RID: 10252 RVA: 0x000EDA54 File Offset: 0x000EBC54
	public static ConversationModel GetDungeonStartConversation()
	{
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (null == currentDungeon)
		{
			return null;
		}
		List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
		if (allTasksCurrentlyInProgress != null)
		{
			for (int i = 0; i < allTasksCurrentlyInProgress.Count; i++)
			{
				TaskBase taskBase = allTasksCurrentlyInProgress[i];
				QuestDifficulty.QuestDifficultyType? difficultyForTask = StoryLogQuery.GetDifficultyForTask(taskBase);
				int dungeonIdForDifficulty = taskBase.GetDungeonIdForDifficulty(difficultyForTask);
				if (dungeonIdForDifficulty == currentDungeon.GetId())
				{
					return StoryManager.GetDialogue(taskBase.DungeonStartDialogue);
				}
			}
		}
		return null;
	}

	// Token: 0x0600280D RID: 10253 RVA: 0x000EDAD8 File Offset: 0x000EBCD8
	private IEnumerator OnEnterDungeon(int dungeonId)
	{
		List<TaskBase> current = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
		if (current != null)
		{
			for (int task = 0; task < current.Count; task++)
			{
				TaskBase currentTask = current[task];
				if (currentTask != null)
				{
					QuestObjective.eType type = currentTask.Objective.type;
					if (type == QuestObjective.eType.EnterDungeon)
					{
						QuestDifficulty.QuestDifficultyType? diff = StoryLogQuery.GetDifficultyForTask(currentTask);
						if (currentTask.GetDungeonIdForDifficulty(diff) == dungeonId)
						{
							yield return Coroutines.Run(StoryLog.Instance.CompleteTaskObjectives(currentTask));
						}
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x0600280E RID: 10254 RVA: 0x000EDAFC File Offset: 0x000EBCFC
	private static IEnumerator CompleteTasksWithObjective(List<TaskBase> inProgressTasks, QuestObjective.eType objectiveType, System.Predicate<TaskBase> filter = null)
	{
		if (inProgressTasks != null)
		{
			for (int task = 0; task < inProgressTasks.Count; task++)
			{
				TaskBase currentTask = inProgressTasks[task];
				if (currentTask != null && currentTask.Objective.type == objectiveType && (filter == null || filter(currentTask)))
				{
					yield return Coroutines.Run(StoryLog.Instance.CompleteTaskObjectives(currentTask));
				}
			}
		}
		yield break;
	}

	// Token: 0x0600280F RID: 10255 RVA: 0x000EDB3C File Offset: 0x000EBD3C
	private bool IsInteractionEnabled()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		return playerController != null && playerController.GetInteractEnabled();
	}

	// Token: 0x06002810 RID: 10256 RVA: 0x000EDB64 File Offset: 0x000EBD64
	private IEnumerator OnEnterOverworld()
	{
		while (StoryLog.Instance.IsWaitingForServer || !this.IsInteractionEnabled())
		{
			yield return null;
		}
		List<TaskBase> current = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingTurnIn));
		if (current != null)
		{
			for (int task = 0; task < current.Count; task++)
			{
				TaskBase currentTask = current[task];
				if (currentTask != null)
				{
					StoryQuestLineRewardsModalModel.QueueRewardModal(currentTask.Rewards, QuestGiver.GetRewardString(currentTask.TurnInNpc), false, string.Empty);
					yield break;
				}
			}
		}
		yield break;
	}

	// Token: 0x06002811 RID: 10257 RVA: 0x000EDB80 File Offset: 0x000EBD80
	private void OnFailedDungeon(FailedDungeonEvent evt)
	{
		Coroutines.Run(this.TryFailDungeonTask());
	}

	// Token: 0x06002812 RID: 10258 RVA: 0x000EDB90 File Offset: 0x000EBD90
	public IEnumerator StoryManagerDungeonEnd()
	{
		DungeonModel dungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (null == dungeon)
		{
			yield break;
		}
		List<TaskBase> current = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
		if (current != null)
		{
			for (int task = 0; task < current.Count; task++)
			{
				TaskBase currentTask = current[task];
				QuestDifficulty.QuestDifficultyType? diff = StoryLogQuery.GetDifficultyForTask(currentTask);
				int dungeonID = currentTask.GetDungeonIdForDifficulty(diff);
				if (dungeonID == dungeon.GetId())
				{
					ConversationModel conversation = StoryManager.GetDialogue(currentTask.DungeonEndDialogue);
					if (null != conversation)
					{
						this._endDialogRunning = true;
						EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDungeonEndDialogueStop), 0);
						Dialogue.Play(conversation);
						while (this._endDialogRunning)
						{
							yield return 0;
						}
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x06002813 RID: 10259 RVA: 0x000EDBAC File Offset: 0x000EBDAC
	private void OnDungeonEndDialogueStop(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDungeonEndDialogueStop));
			this._endDialogRunning = false;
		}
	}

	// Token: 0x06002814 RID: 10260 RVA: 0x000EDBD8 File Offset: 0x000EBDD8
	private void OnLevelStart(LevelStartEvent e)
	{
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (null != currentDungeon)
		{
			Coroutines.Run(this.OnEnterDungeon(currentDungeon.GetId()));
		}
		if (!this._isMonitorCoroutineRunning)
		{
			Coroutines.Run(this.MonitorQuestLines());
		}
		StoryLog.Instance.UpdateClientCopy();
		StoryLog.Instance.TryCompleteSpecialQuestTypes(null);
	}

	// Token: 0x06002815 RID: 10261 RVA: 0x000EDC3C File Offset: 0x000EBE3C
	private void OnLevelStartOverworld(LevelStartEvent e)
	{
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStartOverworld));
			Coroutines.Run(this.OnEnterOverworld());
		}
		StoryLog.Instance.UpdateClientCopy();
	}

	// Token: 0x06002816 RID: 10262 RVA: 0x000EDC88 File Offset: 0x000EBE88
	private void OnIntroCompleteEvent(GameEvent evt)
	{
		ConversationModel dungeonStartConversation = StoryTaskMonitor.GetDungeonStartConversation();
		if (null != dungeonStartConversation)
		{
			Coroutines.Run(this.ShowDungeonStartConversationWhenLoadingHasFinished(dungeonStartConversation));
		}
	}

	// Token: 0x06002817 RID: 10263 RVA: 0x000EDCB4 File Offset: 0x000EBEB4
	private IEnumerator ShowDungeonStartConversationWhenLoadingHasFinished(ConversationModel conversation)
	{
		if (null != conversation)
		{
			if (!conversation.CutsIntoFirstCamera)
			{
				while (UIUtils.IsLoadingScreenUp)
				{
					yield return null;
				}
			}
			Dialogue.Play(conversation);
		}
		yield break;
	}

	// Token: 0x06002818 RID: 10264 RVA: 0x000EDCD8 File Offset: 0x000EBED8
	private void RegisterForGameCallbacks()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		EventManager.instance.AddListener<FailedDungeonEvent>(new EventManager.EventDelegate<FailedDungeonEvent>(this.OnFailedDungeon), 0);
		EventManager.instance.AddListener<IntroCompleteEvent>(new EventManager.EventDelegate<IntroCompleteEvent>(this.OnIntroCompleteEvent), 0);
		EventManager.instance.AddListener<SpawnerEnemiesAggroEvent>(new EventManager.EventDelegate<SpawnerEnemiesAggroEvent>(this.OnSpawnerEnemiesAggroEvent), 0);
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent), 0);
		EventManager.instance.AddListener<SpiritMissionEvent>(new EventManager.EventDelegate<SpiritMissionEvent>(this.OnSpiritMissionEvent), 0);
		EventManager.instance.AddListener<AbilityPurchasedEvent>(new EventManager.EventDelegate<AbilityPurchasedEvent>(this.OnAbilityPurchased), 0);
		EventManager.instance.AddListener<AbilityEquippedEvent>(new EventManager.EventDelegate<AbilityEquippedEvent>(this.OnAbilityEquipped), 0);
		EventManager.instance.AddListener<RelicCartPlayEvent>(new EventManager.EventDelegate<RelicCartPlayEvent>(this.OnGachaSpin), 0);
		EventManager.instance.AddListener<OnCharacterOpenedEvent>(new EventManager.EventDelegate<OnCharacterOpenedEvent>(this.OnCharacterOpened), 0);
		FusionSectorBattleManager manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
		manager.OnVictoryPointChanged = (EB.Action<FusionVictoryPointChangedData>)Delegate.Combine(manager.OnVictoryPointChanged, new EB.Action<FusionVictoryPointChangedData>(this.OnVictoryPointChanged));
		Hub.Instance.GetManager<FusionSectorBattleManager>().OnSectorBattleDataUpdated += this.OnSectorBattleDataUpdated;
	}

	// Token: 0x06002819 RID: 10265 RVA: 0x000EDE14 File Offset: 0x000EC014
	private IEnumerator MonitorQuestLines()
	{
		this._isMonitorCoroutineRunning = true;
		SparxFusionLoginRewardsManager loginRewardsManager = Hub.Instance.GetManager<SparxFusionLoginRewardsManager>();
		WaitForSeconds wait = new WaitForSeconds(1f);
		while (StoryTaskMonitor._instance != null)
		{
			while (CharacterManager.Instance.CurrentCharacter == null)
			{
				yield return wait;
			}
			while (StoryLog.Instance.IsWaitingForServer)
			{
				yield return wait;
			}
			if (LoginListenerFusion.IsLoggedIn)
			{
				bool hasPendingDailies = false;
				List<QuestLine> allLines = StoryDataInterface.GetAllQuestLines();
				if (allLines != null)
				{
					for (int i = 0; i < allLines.Count; i++)
					{
						QuestLine line = allLines[i];
						bool startQuest;
						if (this.CanForceQuestIntoLog(line, out startQuest))
						{
							yield return Coroutines.Run(this.ForceQuestIntoLog(line, startQuest));
						}
						if (!hasPendingDailies && line.Type == QuestLine.eType.Daily && StoryLogQuery.HasQuestLineEverBeenCompleted(line.Id))
						{
							hasPendingDailies = true;
						}
					}
				}
				int endOfDay = loginRewardsManager.endOfDayTimestamp;
				if (hasPendingDailies && EB.Time.Now >= endOfDay && this._lastTimeChecked < endOfDay)
				{
					UIModalModel.ShowNotification("ID_UI_NEWDAILY_TITLE", "ID_UI_NEWDAILY_BODY", 6f, true, true);
					this.NeedRefeshDailyQuest = true;
				}
				this._lastTimeChecked = EB.Time.Now;
				this.TrySpawnRewards();
				if (this.onTasksMonitored != null)
				{
					this.onTasksMonitored();
				}
			}
			yield return wait;
		}
		this._isMonitorCoroutineRunning = false;
		yield break;
	}

	// Token: 0x0600281A RID: 10266 RVA: 0x000EDE30 File Offset: 0x000EC030
	public void StartCheckFTEQuestLines()
	{
		if (this._checkFTEQuestsRunning != null)
		{
			Coroutines.Stop(this._checkFTEQuestsRunning);
		}
		this._checkFTEQuestsRunning = this.CheckFTEQuestLines();
		if (this._checkFTEQuestsRunning != null)
		{
			Coroutines.Run(this._checkFTEQuestsRunning);
		}
	}

	// Token: 0x0600281B RID: 10267 RVA: 0x000EDE6C File Offset: 0x000EC06C
	private IEnumerator CheckFTEQuestLines()
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		List<QuestLine> fteLines = StoryDataInterface.GetFTEPrereqedQuestLines();
		if (fteLines != null)
		{
			for (int i = 0; i < fteLines.Count; i++)
			{
				QuestLine line = fteLines[i];
				bool startQuest;
				if (!StoryLogQuery.IsCurrentQuestComplete(line) && this.CanForceQuestIntoLog(line, out startQuest))
				{
					yield return Coroutines.Run(this.ForceQuestIntoLog(line, startQuest));
				}
			}
		}
		this._checkFTEQuestsRunning = null;
		yield break;
	}

	// Token: 0x0600281C RID: 10268 RVA: 0x000EDE88 File Offset: 0x000EC088
	private bool CanAcceptTaskOnForcedQuestLine(QuestLine line, out TaskBase outTask)
	{
		outTask = null;
		if (StoryLogQuery.IsActiveQuestLineCompleted(line.Id) || StoryLogQuery.GetAllTasksCurrentlyInProgress(line, null) != null)
		{
			return false;
		}
		outTask = StoryPrereqs.GetHighestPriorityTaskBase(line);
		return outTask != null && (outTask.Objective.type != QuestObjective.eType.CompleteDungeon || outTask.Line.ForceIntoDungeonId != -1);
	}

	// Token: 0x0600281D RID: 10269 RVA: 0x000EDF00 File Offset: 0x000EC100
	private bool CanForceQuestIntoLog(QuestLine line, out bool startQuest)
	{
		startQuest = false;
		if (line.ForceIntoLog && !line.IsClosed && StoryPrereqs.AreQuestLinePrereqsMet(line))
		{
			startQuest = !StoryLogQuery.IsQuestLineInLog(line.Id);
			TaskBase taskBase;
			return startQuest || this.CanAcceptTaskOnForcedQuestLine(line, out taskBase);
		}
		return false;
	}

	// Token: 0x0600281E RID: 10270 RVA: 0x000EDF58 File Offset: 0x000EC158
	private IEnumerator ForceQuestIntoLog(QuestLine line, bool startQuest)
	{
		if (startQuest)
		{
			yield return Coroutines.Run(StoryLog.Instance.StartQuestLine(line, "false"));
		}
		if (!LoginListenerFusion.IsLoggedIn || CharacterManager.Instance.CurrentCharacter == null)
		{
			yield break;
		}
		TaskBase taskToAccept;
		if (this.CanAcceptTaskOnForcedQuestLine(line, out taskToAccept))
		{
			yield return Coroutines.Run(StoryLog.Instance.AcceptTask(taskToAccept, null, "false"));
		}
		yield break;
	}

	// Token: 0x0600281F RID: 10271 RVA: 0x000EDF90 File Offset: 0x000EC190
	private IEnumerator TryFailDungeonTask()
	{
		DungeonModel dungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (null != dungeon)
		{
			List<TaskBase> current = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
			if (current != null)
			{
				for (int task = 0; task < current.Count; task++)
				{
					TaskBase currentTask = current[task];
					if (currentTask != null)
					{
						QuestObjective.eType type = currentTask.Objective.type;
						if (type == QuestObjective.eType.CompleteDungeon)
						{
							QuestDifficulty.QuestDifficultyType? diff = StoryLogQuery.GetDifficultyForTask(currentTask);
							if (currentTask.GetDungeonIdForDifficulty(diff) == dungeon.GetId())
							{
								yield return Coroutines.Run(StoryLog.Instance.FailCurrentTask(currentTask));
							}
						}
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x06002820 RID: 10272 RVA: 0x000EDFA4 File Offset: 0x000EC1A4
	private IEnumerator OnTalkTo(List<TaskBase> current, QuestGiver giverData)
	{
		for (int task = 0; task < current.Count; task++)
		{
			TaskBase currentTask = current[task];
			if (currentTask != null)
			{
				QuestObjective.eType type = currentTask.Objective.type;
				if (type == QuestObjective.eType.TalkTo)
				{
					if (currentTask.Objective.QuestGiver.Id == giverData.Id)
					{
						StoryQuestLineRewardsModalModel.WaitForPrize();
						yield return Coroutines.Run(StoryLog.Instance.CompleteTaskObjectives(currentTask));
						StoryQuestLineRewardsModalModel.StopWaitingForPrize();
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x06002821 RID: 10273 RVA: 0x000EDFD4 File Offset: 0x000EC1D4
	private void TrySpawnRewards()
	{
		if (GameStateManager.Instance.State == eGameState.Overworld && UIWindowingSystem.Instance.HudOnTop())
		{
			StoryQuestLineRewardsModalModel.ShowRewardModals(null);
		}
	}

	// Token: 0x06002822 RID: 10274 RVA: 0x000EDFFC File Offset: 0x000EC1FC
	private void OnSpawnerEnemiesAggroEvent(SpawnerEnemiesAggroEvent evt)
	{
		GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
		if (gameState == null || gameState.HasBossDialogueAppeared)
		{
			return;
		}
		GameObject instigator = evt.instigator;
		bool isAggroStarting = evt.isAggroStarting;
		SpawnerComponent component = instigator.GetComponent<SpawnerComponent>();
		if (isAggroStarting && component != null && component.SpawnerType == SpawnerComponent.eSpawnerType.Boss)
		{
			DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
			if (null == currentDungeon)
			{
				return;
			}
			List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
			if (allTasksCurrentlyInProgress != null)
			{
				for (int i = 0; i < allTasksCurrentlyInProgress.Count; i++)
				{
					TaskBase taskBase = allTasksCurrentlyInProgress[i];
					QuestDifficulty.QuestDifficultyType? difficultyForTask = StoryLogQuery.GetDifficultyForTask(taskBase);
					int dungeonIdForDifficulty = taskBase.GetDungeonIdForDifficulty(difficultyForTask);
					if (dungeonIdForDifficulty == currentDungeon.GetId())
					{
						ConversationModel dialogue = StoryManager.GetDialogue(taskBase.BossAggroDialogue);
						if (null != dialogue)
						{
							Dialogue.Play(dialogue);
							gameState.HasBossDialogueAppeared = true;
							return;
						}
					}
				}
			}
		}
	}

	// Token: 0x06002823 RID: 10275 RVA: 0x000EE0FC File Offset: 0x000EC2FC
	private void OnStoryQuestEvent(StoryQuestEvent evt)
	{
		if (CharacterManager.Instance.CurrentCharacter == null)
		{
			return;
		}
		StoryQuestEvent.EventType eventType = evt.GetEventType();
		if (eventType != StoryQuestEvent.EventType.startQuestLine)
		{
			if (eventType == StoryQuestEvent.EventType.completeQuestLine)
			{
				if (evt.Line != null)
				{
					List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
					switch (evt.Line.Type)
					{
					case QuestLine.eType.Main:
						Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteMainLine, null));
						break;
					case QuestLine.eType.Side:
						Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteSideLine, null));
						break;
					case QuestLine.eType.Event:
						Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteEventLine, null));
						break;
					case QuestLine.eType.Daily:
						Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteDailyLine, null));
						break;
					}
					QuestLine.eDisplayType displayType = evt.Line.DisplayType;
					if (displayType != QuestLine.eDisplayType.Basic_Repeatable)
					{
						if (displayType == QuestLine.eDisplayType.Assault)
						{
							Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteAssaultMission, null));
						}
					}
					else
					{
						Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteBasicRepeatable, null));
					}
					if (evt.Line.Repeatable)
					{
						Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteRepeatableLine, null));
					}
					Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteFromGiver, (TaskBase task) => task.Objective.QuestGiver == evt.Line.QuestGiver));
					Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteOpportunity, (TaskBase task) => task.Line.Type == QuestLine.eType.Opportunity));
					this.TrySpawnRewards();
				}
			}
		}
		else
		{
			if (evt.Line != null)
			{
				CharacterRecordEntryProgressFlags progressFlagsRecord = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
				if (progressFlagsRecord.newQuests.Add(evt.Line.Id))
				{
					CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, true, false);
				}
			}
			this.CheckFreedomRatingTasks();
		}
	}

	// Token: 0x06002824 RID: 10276 RVA: 0x000EE314 File Offset: 0x000EC514
	private void OnSpiritMissionEvent(SpiritMissionEvent evt)
	{
		List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
		SpiritMissionEvent.eEventType eventType = evt.GetEventType();
		if (eventType != SpiritMissionEvent.eEventType.Claim)
		{
			if (eventType == SpiritMissionEvent.eEventType.Start)
			{
				Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.StartMission, null));
			}
		}
		else
		{
			Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.CompleteMission, null));
		}
	}

	// Token: 0x06002825 RID: 10277 RVA: 0x000EE370 File Offset: 0x000EC570
	private void OnVictoryPointChanged(FusionVictoryPointChangedData evt)
	{
		List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
		if (evt.NewVictoryPoint > evt.OriginalVictoryPoint)
		{
			Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.EarnVictoryPoints, null));
		}
	}

	// Token: 0x06002826 RID: 10278 RVA: 0x000EE3AC File Offset: 0x000EC5AC
	private void OnAbilityPurchased(AbilityPurchasedEvent evt)
	{
		StoryTaskMonitor.TryCompleteQuestType(QuestObjective.eType.BuyAbility);
	}

	// Token: 0x06002827 RID: 10279 RVA: 0x000EE3B8 File Offset: 0x000EC5B8
	private void OnAbilityEquipped(AbilityEquippedEvent evt)
	{
		StoryTaskMonitor.TryCompleteQuestType(QuestObjective.eType.EquipAbility);
	}

	// Token: 0x06002828 RID: 10280 RVA: 0x000EE3C4 File Offset: 0x000EC5C4
	private void OnGachaSpin(RelicCartPlayEvent evt)
	{
		StoryTaskMonitor.TryCompleteQuestType(QuestObjective.eType.SpinGacha);
	}

	// Token: 0x06002829 RID: 10281 RVA: 0x000EE3D0 File Offset: 0x000EC5D0
	public static void TryCompleteQuestType(QuestObjective.eType type)
	{
		List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
		Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, type, null));
	}

	// Token: 0x0600282A RID: 10282 RVA: 0x000EE3F8 File Offset: 0x000EC5F8
	private void OnCharacterOpened(OnCharacterOpenedEvent evt)
	{
		this.CheckFreedomRatingTasks();
	}

	// Token: 0x0600282B RID: 10283 RVA: 0x000EE400 File Offset: 0x000EC600
	private void OnSectorBattleDataUpdated()
	{
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			this.CheckFreedomRatingTasks();
		}
	}

	// Token: 0x0600282C RID: 10284 RVA: 0x000EE418 File Offset: 0x000EC618
	private void CheckFreedomRatingTasks()
	{
		FusionSectorRoot sectorRoot = SectorMapHelper.GetSectorRoot();
		if (sectorRoot != null)
		{
			List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
			Coroutines.Run(StoryTaskMonitor.CompleteTasksWithObjective(allTasksCurrentlyInProgress, QuestObjective.eType.ReachFreedomRating, delegate(TaskBase task)
			{
				FusionStarSystem fusionStarSystem = null;
				sectorRoot.StarSystemsById.TryGetValue(task.Objective.ReachFreedomRatingSystemId, out fusionStarSystem);
				return fusionStarSystem != null && (ulong)fusionStarSystem.FreedomRating >= (ulong)((long)task.Objective.ReachFreedomRatingThreshold);
			}));
		}
	}

	// Token: 0x0600282D RID: 10285 RVA: 0x000EE468 File Offset: 0x000EC668
	public static void Preload()
	{
		ConversationModel dungeonStartConversation = StoryTaskMonitor.GetDungeonStartConversation();
		if (dungeonStartConversation != null)
		{
			dungeonStartConversation.Preload();
		}
		FusionLoader.Load("Bundles/VFX/FX_QuestMarker", eFileExtension.PREFAB);
	}

	// Token: 0x040031BE RID: 12734
	private static StoryTaskMonitor _instance;

	// Token: 0x040031BF RID: 12735
	private bool _isMonitorCoroutineRunning;

	// Token: 0x040031C0 RID: 12736
	private IEnumerator _checkFTEQuestsRunning;

	// Token: 0x040031C1 RID: 12737
	private int _lastTimeChecked;

	// Token: 0x040031C2 RID: 12738
	private System.Action onTasksMonitored;

	// Token: 0x040031C3 RID: 12739
	private bool _endDialogRunning;
}
