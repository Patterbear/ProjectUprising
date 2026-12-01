using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004B9 RID: 1209
public class StoryLog
{
	// Token: 0x0600274D RID: 10061 RVA: 0x000E9BB4 File Offset: 0x000E7DB4
	private StoryLog()
	{
		this.RegisterForGameCallbacks();
	}

	// Token: 0x14000066 RID: 102
	// (add) Token: 0x0600274F RID: 10063 RVA: 0x000E9BD4 File Offset: 0x000E7DD4
	// (remove) Token: 0x06002750 RID: 10064 RVA: 0x000E9BF0 File Offset: 0x000E7DF0
	public event StoryLog.GrantedPrizeEventHandler onGrantedPrize;

	// Token: 0x17000584 RID: 1412
	// (get) Token: 0x06002751 RID: 10065 RVA: 0x000E9C0C File Offset: 0x000E7E0C
	// (set) Token: 0x06002752 RID: 10066 RVA: 0x000E9C24 File Offset: 0x000E7E24
	public QuestExitLocation NextExit
	{
		get
		{
			return this._nextExit;
		}
		set
		{
			if (value != this._nextExit && value != null && this._nextExit != null)
			{
				DebugSystem.LogWarning("StoryLog.NextExit : assigning an exit when last exit set hasn't been used yet");
			}
			this._nextExit = value;
		}
	}

	// Token: 0x17000585 RID: 1413
	// (get) Token: 0x06002753 RID: 10067 RVA: 0x000E9C60 File Offset: 0x000E7E60
	public bool IsWaitingForServer
	{
		get
		{
			return this._numServerRequestsBeingWaitedOn > 0;
		}
	}

	// Token: 0x17000586 RID: 1414
	// (get) Token: 0x06002754 RID: 10068 RVA: 0x000E9C6C File Offset: 0x000E7E6C
	public StoryLog.StoryLogData Data
	{
		get
		{
			this.UpdateClientCopy();
			return this._data;
		}
	}

	// Token: 0x17000587 RID: 1415
	// (get) Token: 0x06002755 RID: 10069 RVA: 0x000E9C7C File Offset: 0x000E7E7C
	public static StoryLog Instance
	{
		get
		{
			return StoryLog.Create();
		}
	}

	// Token: 0x06002756 RID: 10070 RVA: 0x000E9C84 File Offset: 0x000E7E84
	public static StoryLog Create()
	{
		if (StoryLog._instance == null)
		{
			StoryLog._instance = new StoryLog();
		}
		return StoryLog._instance;
	}

	// Token: 0x06002757 RID: 10071 RVA: 0x000E9CA0 File Offset: 0x000E7EA0
	public void OnDisconnect()
	{
		this._numServerRequestsBeingWaitedOn = 0;
	}

	// Token: 0x06002758 RID: 10072 RVA: 0x000E9CAC File Offset: 0x000E7EAC
	public IEnumerator ResetEventQuestLines()
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		if (!LoginListenerFusion.IsLoggedIn)
		{
			yield break;
		}
		this.UpdateClientCopy();
		for (int currentEventQuestLine = 0; currentEventQuestLine < this._data.eventQuestLinesInteractedWith.Count; currentEventQuestLine++)
		{
			QuestLine line = StoryDataInterface.FindQuestLine(this._data.eventQuestLinesInteractedWith[currentEventQuestLine]);
			if (null == line || !StoryPrereqs.AreQuestLinePrereqsMet(line))
			{
				this.SetQuestLineXP(this._data.eventQuestLinesInteractedWith[currentEventQuestLine], 0);
			}
		}
		yield break;
	}

	// Token: 0x06002759 RID: 10073 RVA: 0x000E9CC8 File Offset: 0x000E7EC8
	public IEnumerator StartQuestLine(QuestLine line, string forced = "false")
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		this.UpdateClientCopy();
		if (CharacterManager.Instance.CurrentCharacter == null)
		{
			yield break;
		}
		if (null != line)
		{
			if (!this._data.questLinesInteractedWith.ContainsKey(line.Id))
			{
				this._data.questLinesInteractedWith.Add(line.Id, 0);
				if (line.IsEvent() && !this._data.eventQuestLinesInteractedWith.Contains(line.Id))
				{
					this._data.eventQuestLinesInteractedWith.Add(line.Id);
				}
			}
			bool lineInLog = StoryLogQuery.IsQuestLineInLog(line.Id);
			if (!lineInLog || (StoryLogQuery.IsActiveQuestLineCompleted(line.Id) && line.Repeatable))
			{
				if (!lineInLog)
				{
					this._data.questLinesInLog.Add(line.Id);
				}
				Hub.Instance.GetManager<EB.Sparx.QuestManager>().AddQuestLine(CharacterManager.Instance.CurrentCharacter.Id, line.Id, forced, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
				this.OnServerEndPointCalled();
				while (StoryLog.Instance.IsWaitingForServer)
				{
					yield return null;
				}
				EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.startQuestLine, line));
				TaskBase task = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(line);
				if (task != null)
				{
					QuestObjective.eType type = task.Objective.type;
					if (type == QuestObjective.eType.AssociatedSideLines)
					{
						if (!StoryLogQuery.IsTaskInProgress(task.Id))
						{
							yield return Coroutines.Run(this.AcceptTask(task, null, "false"));
						}
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x0600275A RID: 10074 RVA: 0x000E9D00 File Offset: 0x000E7F00
	private int GetDifficulty(TaskBase task, QuestDifficulty.QuestDifficultyType? difficultyType)
	{
		int num = -1;
		if (difficultyType != null)
		{
			if (!task.Difficulties.ContainsKey(difficultyType.Value))
			{
				EB.Debug.LogWarning("AcceptTask: '{0}' doesn't have difficulty '{1}'", new object[]
				{
					task.DisplayName,
					difficultyType.Value
				});
			}
			else
			{
				num = (int)difficultyType.Value;
			}
		}
		if (num == -1)
		{
			QuestDifficulty firstDifficulty = task.GetFirstDifficulty();
			if (firstDifficulty == null)
			{
				EB.Debug.LogError("AcceptTask: '{0}' doesn't have ANY valid difficulties!", new object[]
				{
					task.DisplayName,
					difficultyType.Value
				});
			}
			else
			{
				num = (int)firstDifficulty.DifficultyType;
			}
		}
		return num;
	}

	// Token: 0x0600275B RID: 10075 RVA: 0x000E9DB0 File Offset: 0x000E7FB0
	public IEnumerator AcceptTask(TaskBase task, QuestDifficulty.QuestDifficultyType? difficultyType, string forced = "false")
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		this.UpdateClientCopy();
		int difficulty = this.GetDifficulty(task, difficultyType);
		QuestLine line = StoryDataInterface.FindQuestLineForTask(task);
		if (null != line)
		{
			if (!this._data.currentTasks.ContainsKey(task.Id))
			{
				this._data.currentTasks.Add(task.Id, new StoryLog.StoryLogData.CurrentTaskData(difficulty, StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
			}
			Hub.Instance.GetManager<EB.Sparx.QuestManager>().AcceptTask(CharacterManager.Instance.CurrentCharacter.Id, line.Id, task.Id, difficulty, forced, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
			this.OnServerEndPointCalled();
			while (StoryLog.Instance.IsWaitingForServer)
			{
				yield return null;
			}
			EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.startTaskBase, task));
		}
		yield break;
	}

	// Token: 0x0600275C RID: 10076 RVA: 0x000E9DF8 File Offset: 0x000E7FF8
	public IEnumerator RemoveFailedQuestLineTasksCurrentlyInProgress(QuestLine line)
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		this.UpdateClientCopy();
		List<TaskBase> failedTasks = StoryLogQuery.GetFailedTasksCurrentlyInProgress(line);
		if (failedTasks != null && failedTasks.Count > 0)
		{
			for (int failed = 0; failed < failedTasks.Count; failed++)
			{
				this.RemoveTask(failedTasks[failed].Id);
				this._data.failedTasks.Remove(failedTasks[failed].Id);
			}
			Hub.Instance.GetManager<EB.Sparx.QuestManager>().CleanUpLineTasks(CharacterManager.Instance.CurrentCharacter.Id, line.Id, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
			this.OnServerEndPointCalled();
			while (StoryLog.Instance.IsWaitingForServer)
			{
				yield return null;
			}
		}
		yield break;
	}

	// Token: 0x0600275D RID: 10077 RVA: 0x000E9E24 File Offset: 0x000E8024
	public IEnumerator CompleteTaskObjectives(TaskBase current)
	{
		bool shouldWaitForPrize = current.Objective.type != QuestObjective.eType.CompleteDungeon;
		if (shouldWaitForPrize)
		{
			StoryQuestLineRewardsModalModel.WaitForPrize();
		}
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		this.UpdateClientCopy();
		if (StoryDataInterface.IsTurnInTask(current) && this._data.currentTasks[current.Id].state == StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion)
		{
			this._data.currentTasks[current.Id].state = StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingTurnIn;
			QuestLine lineForTask = StoryDataInterface.FindQuestLineForTask(current);
			Hub.Instance.GetManager<EB.Sparx.QuestManager>().CompleteTaskObjectives(CharacterManager.Instance.CurrentCharacter.Id, lineForTask.Id, current.Id, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
			this.OnServerEndPointCalled();
			while (StoryLog.Instance.IsWaitingForServer)
			{
				yield return null;
			}
			EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.completeTaskBaseObjectives, current));
		}
		else
		{
			yield return Coroutines.Run(this.CompleteTask(current, "false"));
		}
		if (shouldWaitForPrize)
		{
			StoryQuestLineRewardsModalModel.StopWaitingForPrize();
		}
		yield break;
	}

	// Token: 0x0600275E RID: 10078 RVA: 0x000E9E50 File Offset: 0x000E8050
	public IEnumerator TurnInTask(TaskBase current)
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		this.UpdateClientCopy();
		if (StoryDataInterface.IsTurnInTask(current) && this._data.currentTasks[current.Id].state == StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingTurnIn)
		{
			yield return Coroutines.Run(this.CompleteTask(current, "false"));
		}
		yield break;
	}

	// Token: 0x0600275F RID: 10079 RVA: 0x000E9E7C File Offset: 0x000E807C
	public IEnumerator FailCurrentTask(TaskBase current)
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		this.UpdateClientCopy();
		if (current != null)
		{
			this._data.currentTasks.Remove(current.Id);
			if (!this._data.failedTasks.Contains(current.Id))
			{
				this._data.failedTasks.Add(current.Id);
			}
			QuestLine lineForTask = StoryDataInterface.FindQuestLineForTask(current);
			Hub.Instance.GetManager<EB.Sparx.QuestManager>().FailTask(CharacterManager.Instance.CurrentCharacter.Id, lineForTask.Id, current.Id, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
			this.OnServerEndPointCalled();
			while (StoryLog.Instance.IsWaitingForServer)
			{
				yield return null;
			}
		}
		yield break;
	}

	// Token: 0x06002760 RID: 10080 RVA: 0x000E9EA8 File Offset: 0x000E80A8
	public IEnumerator RemoveQuestLineFromLog(QuestLine line)
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		this.UpdateClientCopy();
		if (this._data.questLinesInLog.Contains(line.Id))
		{
			this._data.questLinesInLog.Remove(line.Id);
			if (!this._data.questLinesCleanedFromLog.Contains(line.Id))
			{
				this._data.questLinesCleanedFromLog.Add(line.Id);
			}
		}
		List<TaskBase> allCurrentTasks = StoryLogQuery.GetAllTasksCurrentlyInProgress(line, null);
		if (allCurrentTasks != null)
		{
			for (int aTask = 0; aTask < allCurrentTasks.Count; aTask++)
			{
				this.RemoveTask(allCurrentTasks[aTask].Id);
			}
		}
		Hub.Instance.GetManager<EB.Sparx.QuestManager>().CancelQuestLine(CharacterManager.Instance.CurrentCharacter.Id, line.Id, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
		this.OnServerEndPointCalled();
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06002761 RID: 10081 RVA: 0x000E9ED4 File Offset: 0x000E80D4
	public IEnumerator RefreshQuests(TaskBase task = null, bool indent = false, StoryLog.OnRefreshQuestsComplete callback = null)
	{
		this.OnServerEndPointCalled();
		Hub.Instance.GetManager<EB.Sparx.QuestManager>().Refresh(CharacterManager.Instance.CurrentCharacter.Id, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		if (callback != null)
		{
			callback(task, indent);
		}
		yield break;
	}

	// Token: 0x06002762 RID: 10082 RVA: 0x000E9F1C File Offset: 0x000E811C
	public void OnCharacterOpened(OnCharacterOpenedEvent e)
	{
		this.UpdateClientCopy();
	}

	// Token: 0x06002763 RID: 10083 RVA: 0x000E9F24 File Offset: 0x000E8124
	public void OnLevelStart(LevelStartEvent e)
	{
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			Coroutines.Run(this.CheckForFailedTasks());
		}
	}

	// Token: 0x06002764 RID: 10084 RVA: 0x000E9F44 File Offset: 0x000E8144
	private void RegisterForGameCallbacks()
	{
		EventManager.instance.AddListener<OnCharacterOpenedEvent>(new EventManager.EventDelegate<OnCharacterOpenedEvent>(this.OnCharacterOpened), 0);
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		GameEngine instance = GameEngine.Instance;
		instance.OnReturnToLogin = (System.Action)Delegate.Combine(instance.OnReturnToLogin, new System.Action(this.OnDisconnect));
	}

	// Token: 0x06002765 RID: 10085 RVA: 0x000E9FA8 File Offset: 0x000E81A8
	private void SetQuestLineXP(string id, int value)
	{
		if (this._data.questLinesInteractedWith.ContainsKey(id))
		{
			this._data.questLinesInteractedWith[id] = value;
		}
	}

	// Token: 0x06002766 RID: 10086 RVA: 0x000E9FE0 File Offset: 0x000E81E0
	private void RemoveTask(string Id)
	{
		this._data.currentTasks.Remove(Id);
	}

	// Token: 0x06002767 RID: 10087 RVA: 0x000E9FF4 File Offset: 0x000E81F4
	private IEnumerator CompleteTask(TaskBase current, string forced = "false")
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		if (!this._data.currentTasks.ContainsKey(current.Id))
		{
			yield break;
		}
		QuestLine lineForTask = StoryDataInterface.FindQuestLineForTask(current);
		int currentQuestLineXP = StoryLogQuery.GetQuestLineXPAccrued(lineForTask);
		int taskXPToAdd = StoryDataInterface.GetTaskXP(current, this._data.currentTasks[current.Id].difficulty);
		this.SetQuestLineXP(lineForTask.Id, currentQuestLineXP + taskXPToAdd);
		this.RemoveTask(current.Id);
		if (!this._data.completedTasks.Contains(current.Id))
		{
			this._data.completedTasks.Add(current.Id);
		}
		bool wasActiveLineCompleted = StoryLogQuery.IsActiveQuestLineCompleted(lineForTask.Id);
		bool wasLinePreviouslyCompleted = StoryLogQuery.HasQuestLineEverBeenCompleted(lineForTask.Id);
		if (!this._data.questLinesComplete.ContainsKey(lineForTask.Id))
		{
			this._data.questLinesComplete.Add(lineForTask.Id, 0);
		}
		Hub.Instance.GetManager<EB.Sparx.QuestManager>().CompleteTask(CharacterManager.Instance.CurrentCharacter.Id, lineForTask.Id, current.Id, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuestPostTaskCompletion), forced);
		this.OnServerEndPointCalled();
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		if (GameStateManager.Instance.State == eGameState.Overworld && (current.Objective.type == QuestObjective.eType.BuyAbility || current.Objective.type == QuestObjective.eType.EquipAbility || current.Objective.type == QuestObjective.eType.SpinGacha || current.Objective.type == QuestObjective.eType.StartMission || current.Objective.type == QuestObjective.eType.ReachFreedomRating))
		{
			UIModalModel.ShowNotification("ID_UI_MISSIONCOMPLETE", current.Line.DisplayName, 4f, true, false);
		}
		EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.completeTaskBase, current));
		if (wasActiveLineCompleted)
		{
			if (!wasLinePreviouslyCompleted && lineForTask.ChildLines != null)
			{
				for (int child = 0; child < lineForTask.ChildLines.Count; child++)
				{
					QuestLine childLine = StoryDataInterface.FindQuestLine(lineForTask.ChildLines[child]);
					if (null != childLine)
					{
						yield return Coroutines.Run(this.StartQuestLine(childLine, "false"));
					}
				}
			}
			if (lineForTask.CleanUpLines != null)
			{
				for (int clean = 0; clean < lineForTask.CleanUpLines.Count; clean++)
				{
					yield return Coroutines.Run(this.RemoveQuestLineFromLog(StoryDataInterface.FindQuestLine(lineForTask.CleanUpLines[clean])));
				}
			}
			if (lineForTask.Repeatable)
			{
				if (lineForTask.Tasks != null)
				{
					for (int task = 0; task < lineForTask.Tasks.Count; task++)
					{
						this.RemoveTask(lineForTask.Tasks[task].Id);
						this._data.completedTasks.Remove(lineForTask.Tasks[task].Id);
					}
				}
				if (lineForTask.BeatTasks != null)
				{
					for (int beat = 0; beat < lineForTask.BeatTasks.Count; beat++)
					{
						this.RemoveTask(lineForTask.BeatTasks[beat].Id);
						this._data.completedTasks.Remove(lineForTask.BeatTasks[beat].Id);
					}
				}
			}
			EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.completeQuestLine, lineForTask));
		}
		yield break;
	}

	// Token: 0x06002768 RID: 10088 RVA: 0x000EA02C File Offset: 0x000E822C
	private IEnumerator TryCompleteTrackSideLinesTaskObjectives(TaskBase current)
	{
		if (current.Objective.type != QuestObjective.eType.AssociatedSideLines)
		{
			yield break;
		}
		ArrayList sideQuestsToMonitor = StoryDataInterface.GetSideLinesQuestforTask(current);
		if (sideQuestsToMonitor == null)
		{
			yield break;
		}
		for (int sideQuest = 0; sideQuest < sideQuestsToMonitor.Count; sideQuest++)
		{
			if (!StoryLogQuery.HasQuestLineEverBeenCompleted((string)sideQuestsToMonitor[sideQuest]))
			{
				yield break;
			}
		}
		yield return Coroutines.Run(this.CompleteTaskObjectives(current));
		yield break;
	}

	// Token: 0x06002769 RID: 10089 RVA: 0x000EA058 File Offset: 0x000E8258
	private void OnServerEndPointCalled()
	{
		this._numServerRequestsBeingWaitedOn++;
	}

	// Token: 0x0600276A RID: 10090 RVA: 0x000EA068 File Offset: 0x000E8268
	private void OnServerEndPointReply()
	{
		this._numServerRequestsBeingWaitedOn--;
		if (this._numServerRequestsBeingWaitedOn < 0)
		{
			DebugSystem.LogError("OnServerEndPointReply Called Too Many Times!");
			this._numServerRequestsBeingWaitedOn = 0;
		}
	}

	// Token: 0x0600276B RID: 10091 RVA: 0x000EA098 File Offset: 0x000E8298
	private void UpdateQuestPostTaskCompletion(eResponseCode response, Hashtable data)
	{
		this.UpdateQuest(response, Dot.Object("quests", data, null));
		this.ParsePrizes(response, data);
	}

	// Token: 0x0600276C RID: 10092 RVA: 0x000EA0B8 File Offset: 0x000E82B8
	private void UpdateQuest(eResponseCode response, Hashtable data)
	{
		if (data != null && CharacterManager.HasBeenCreated && CharacterManager.Instance.CurrentCharacter != null)
		{
			CharacterManager.Instance.CurrentCharacter.SparxCharacterData.FillQuests(data);
			this.UpdateClientCopy();
		}
		if (response != eResponseCode.Success || data == null)
		{
			DebugSystem.LogError("StoryLog.UpdateQuest : " + ((data == null) ? "NO data" : "data present") + ", response code: " + response.ToString());
		}
		this.OnServerEndPointReply();
	}

	// Token: 0x0600276D RID: 10093 RVA: 0x000EA148 File Offset: 0x000E8348
	private void NullResponse(eResponseCode response, Hashtable data)
	{
		if (response != eResponseCode.Success || data == null)
		{
			DebugSystem.LogError("StoryLog.NullResponse : " + ((data == null) ? "NO data" : "data present") + ", response code: " + response.ToString());
		}
		this.OnServerEndPointReply();
	}

	// Token: 0x0600276E RID: 10094 RVA: 0x000EA19C File Offset: 0x000E839C
	private void ParsePrizes(eResponseCode response, Hashtable data)
	{
		if (data == null || response != eResponseCode.Success)
		{
			return;
		}
		ArrayList arrayList = Dot.Array("prizes", data, new ArrayList());
		if (arrayList.Count > 0)
		{
			List<RedeemerItem> list = new List<RedeemerItem>();
			foreach (object obj in arrayList)
			{
				RedeemerItem item = new RedeemerItem(obj as Hashtable);
				list.Add(item);
			}
			SectorMapHelper.CheckForReadinessOrVPs(list);
			if (this.onGrantedPrize != null)
			{
				this.onGrantedPrize(list);
			}
		}
	}

	// Token: 0x0600276F RID: 10095 RVA: 0x000EA260 File Offset: 0x000E8460
	public void UpdateClientCopy()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord == null)
		{
			return;
		}
		if (currentRecord.SparxCharacterData == null)
		{
			DebugSystem.LogError("StoryLog.UpdateClientCopy() : CurrentCharacter.SparxCharacterData should have a value");
			return;
		}
		if (this._lastParsedQuests != null && this._lastParsedQuests == currentRecord.SparxCharacterData.Quests)
		{
			return;
		}
		this._lastParsedQuests = currentRecord.SparxCharacterData.Quests;
		StoryLog.StoryLogData data = this._data;
		this._data = new StoryLog.StoryLogData();
		this._data.associatedCharacterID = currentRecord.Id;
		if (this._lastParsedQuests == null)
		{
			return;
		}
		List<QuestLine> allQuestLines = StoryDataInterface.GetAllQuestLines();
		if (allQuestLines != null)
		{
			List<QuestLine> list = new List<QuestLine>(this._lastParsedQuests.Count);
			foreach (object obj in this._lastParsedQuests)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Hashtable hashtable = (Hashtable)dictionaryEntry.Value;
				QuestLine questLine = StoryDataInterface.FindQuestLine((string)dictionaryEntry.Key);
				if (hashtable != null && null != questLine)
				{
					this.UpdateClientCopyOfQuestLineStatus(questLine, hashtable);
					this.UpdateClientCopyOfQuestLineTasks(questLine, hashtable);
					list.Add(questLine);
				}
			}
			this.TryCompleteSpecialQuestTypes(currentRecord);
			StoryLog.StoryLogData.Diff(this._data, data);
			if (this.CheckAddChildLines(list))
			{
				return;
			}
			if (this.CheckNonDungeonTaskAcceptance(list))
			{
				return;
			}
			if (this.CheckAssociatedTaskCompletion())
			{
				return;
			}
		}
	}

	// Token: 0x06002770 RID: 10096 RVA: 0x000EA3FC File Offset: 0x000E85FC
	public void TryCompleteSpecialQuestTypes(CharacterRecord record)
	{
		if (record == null)
		{
			record = GameUtils.GetCurrentRecord();
			if (record == null || record.SparxCharacterData == null)
			{
				DebugSystem.LogError("StoryLog.TryCompleteSpecialQuestTypes() : CurrentCharacter.SparxCharacterData should have a value");
				return;
			}
		}
		eGameState state = GameStateManager.Instance.State;
		if ((state == eGameState.Dungeon || state == eGameState.GachaMachine || state == eGameState.Overworld) && GameStateManager.Instance.StateIsReady)
		{
			if (record.GeneralRecord.hasRedeemedFTESpirit)
			{
				StoryTaskMonitor.TryCompleteQuestType(QuestObjective.eType.SpinGacha);
			}
			if (record.AbilitiesRecord.abilities.Count > 2)
			{
				StoryTaskMonitor.TryCompleteQuestType(QuestObjective.eType.BuyAbility);
			}
			if (record.AbilitiesRecord.NumEquippedAbilities() > 2)
			{
				StoryTaskMonitor.TryCompleteQuestType(QuestObjective.eType.EquipAbility);
			}
		}
	}

	// Token: 0x06002771 RID: 10097 RVA: 0x000EA4B0 File Offset: 0x000E86B0
	private void UpdateClientCopyOfQuestLineStatus(QuestLine questLine, Hashtable individualQuest)
	{
		int value = GameUtils.SafeCastInt32<object>(individualQuest["xpEarned"], 0);
		if (!this._data.questLinesInteractedWith.ContainsKey(questLine.Id))
		{
			this._data.questLinesInteractedWith.Add(questLine.Id, value);
			if (questLine.Type == QuestLine.eType.Event && !this._data.eventQuestLinesInteractedWith.Contains(questLine.Id))
			{
				this._data.eventQuestLinesInteractedWith.Add(questLine.Id);
			}
		}
		int num = GameUtils.SafeCastInt32<object>(individualQuest["status"], -1);
		if (num == -1)
		{
			DebugSystem.LogError("StoryLog.UpdateClientCopy() : individualQuestStatus has a bad value");
		}
		int num2 = GameUtils.SafeCastInt32<object>(individualQuest["completionCount"], 0);
		bool flag = num2 > 0;
		if (flag && !this._data.questLinesComplete.ContainsKey(questLine.Id))
		{
			this._data.questLinesComplete.Add(questLine.Id, 0);
		}
		switch (num)
		{
		case 1:
			break;
		case 2:
			if (flag)
			{
				if (!StoryLogQuery.IsQuestLineInLog(questLine.Id))
				{
					this._data.questLinesInLog.Add(questLine.Id);
				}
				if (!this._data.questLinesComplete.ContainsKey(questLine.Id))
				{
					this._data.questLinesComplete.Add(questLine.Id, 0);
				}
				return;
			}
			break;
		case 3:
			if (!this._data.questLinesCleanedFromLog.Contains(questLine.Id))
			{
				this._data.questLinesCleanedFromLog.Add(questLine.Id);
			}
			return;
		default:
			return;
		}
		if (!StoryLogQuery.IsQuestLineInLog(questLine.Id))
		{
			this._data.questLinesInLog.Add(questLine.Id);
		}
	}

	// Token: 0x06002772 RID: 10098 RVA: 0x000EA6A8 File Offset: 0x000E88A8
	private void UpdateClientCopyOfQuestLineTasks(QuestLine questLine, Hashtable individualQuest)
	{
		Hashtable hashtable = (Hashtable)individualQuest["tasks"];
		if (questLine.Tasks != null && hashtable != null)
		{
			for (int i = 0; i < questLine.Tasks.Count; i++)
			{
				this.ParseTask(questLine.Tasks[i], hashtable);
			}
		}
		Hashtable hashtable2 = (Hashtable)individualQuest["beatTasks"];
		if (questLine.BeatTasks != null && hashtable2 != null)
		{
			for (int j = 0; j < questLine.BeatTasks.Count; j++)
			{
				this.ParseTask(questLine.BeatTasks[j], hashtable2);
			}
		}
		int value = Dot.Integer("procStartTime", individualQuest, 0);
		this._data.questLineProcStarts[questLine.Id] = value;
	}

	// Token: 0x06002773 RID: 10099 RVA: 0x000EA78C File Offset: 0x000E898C
	private bool CheckAddChildLines(List<QuestLine> processedQuests)
	{
		QuestLine questLine = null;
		for (int i = 0; i < processedQuests.Count; i++)
		{
			QuestLine questLine2 = processedQuests[i];
			if (null != questLine2 && questLine2.ChildLines != null)
			{
				Hashtable hashtable = (Hashtable)this._lastParsedQuests[questLine2.Id];
				if (hashtable != null)
				{
					bool flag = Convert.ToInt32(hashtable["completionCount"]) > 0;
					if (flag)
					{
						foreach (string text in questLine2.ChildLines)
						{
							if (!this._data.questLinesInteractedWith.ContainsKey(text))
							{
								QuestLine questLine3 = StoryDataInterface.FindQuestLine(text);
								if (null != questLine3 && StoryPrereqs.AreQuestLinePrereqsMet(questLine3))
								{
									this._data.questLinesInLog.Add(questLine3.Id);
									this._data.questLinesInteractedWith.Add(questLine3.Id, 0);
									if (questLine3.Type == QuestLine.eType.Event && !this._data.eventQuestLinesInteractedWith.Contains(questLine3.Id))
									{
										this._data.eventQuestLinesInteractedWith.Add(questLine3.Id);
									}
									if (questLine == null)
									{
										questLine = questLine3;
									}
									else
									{
										this.OnServerEndPointCalled();
										Hub.Instance.GetManager<EB.Sparx.QuestManager>().AddQuestLine(CharacterManager.Instance.CurrentCharacter.Id, text, "false", new EB.Action<eResponseCode, Hashtable>(this.NullResponse));
										EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.startQuestLine, questLine3));
									}
								}
							}
						}
					}
				}
			}
		}
		if (questLine != null)
		{
			Coroutines.Run(this.WaitAddFirstChildLine(questLine));
			return true;
		}
		return false;
	}

	// Token: 0x06002774 RID: 10100 RVA: 0x000EA984 File Offset: 0x000E8B84
	private IEnumerator WaitAddFirstChildLine(QuestLine firstAddedChildLine)
	{
		this.OnServerEndPointCalled();
		while (this._numServerRequestsBeingWaitedOn > 1)
		{
			yield return 0;
		}
		Hub.Instance.GetManager<EB.Sparx.QuestManager>().AddQuestLine(CharacterManager.Instance.CurrentCharacter.Id, firstAddedChildLine.Id, "false", new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
		EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.startQuestLine, firstAddedChildLine));
		yield break;
	}

	// Token: 0x06002775 RID: 10101 RVA: 0x000EA9B0 File Offset: 0x000E8BB0
	private bool CheckNonDungeonTaskAcceptance(List<QuestLine> processedQuests)
	{
		TaskBase taskBase = null;
		for (int i = 0; i < processedQuests.Count; i++)
		{
			QuestLine questLine = processedQuests[i];
			if (null != questLine && (questLine.Repeatable || !StoryLogQuery.HasQuestLineEverBeenCompleted(questLine.Id)))
			{
				Hashtable hashtable = (Hashtable)this._lastParsedQuests[questLine.Id];
				if (hashtable != null)
				{
					if (StoryLogQuery.GetAllTasksCurrentlyInProgress(questLine, new StoryLog.StoryLogData.CurrentTaskData.eActiveState?(StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion)) == null)
					{
						TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(questLine);
						if (nextDisplayableTaskFromQuestLine != null)
						{
							switch (nextDisplayableTaskFromQuestLine.Objective.type)
							{
							case QuestObjective.eType.AssociatedSideLines:
							case QuestObjective.eType.CompleteMainLine:
							case QuestObjective.eType.CompleteSideLine:
							case QuestObjective.eType.CompleteEventLine:
							case QuestObjective.eType.CompleteDailyLine:
							case QuestObjective.eType.CompleteRepeatableLine:
							case QuestObjective.eType.CompleteFromGiver:
							case QuestObjective.eType.CompleteMission:
							case QuestObjective.eType.EarnVictoryPoints:
							case QuestObjective.eType.CompleteOpportunity:
								if (!StoryLogQuery.IsTaskInProgress(nextDisplayableTaskFromQuestLine.Id))
								{
									if (taskBase == null)
									{
										taskBase = nextDisplayableTaskFromQuestLine;
									}
									else
									{
										this.OnServerEndPointCalled();
										Hub.Instance.GetManager<EB.Sparx.QuestManager>().AcceptTask(CharacterManager.Instance.CurrentCharacter.Id, questLine.Id, nextDisplayableTaskFromQuestLine.Id, this.GetDifficulty(nextDisplayableTaskFromQuestLine, null), "false", new EB.Action<eResponseCode, Hashtable>(this.NullResponse));
										EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.startTaskBase, nextDisplayableTaskFromQuestLine));
									}
								}
								break;
							}
						}
					}
				}
			}
		}
		if (taskBase != null)
		{
			Coroutines.Run(this.WaitAddFirstAssociatedTask(taskBase));
			return true;
		}
		return false;
	}

	// Token: 0x06002776 RID: 10102 RVA: 0x000EAB30 File Offset: 0x000E8D30
	private IEnumerator WaitAddFirstAssociatedTask(TaskBase firstAcceptedTask)
	{
		this.OnServerEndPointCalled();
		while (this._numServerRequestsBeingWaitedOn > 1)
		{
			yield return 0;
		}
		Hub.Instance.GetManager<EB.Sparx.QuestManager>().AcceptTask(CharacterManager.Instance.CurrentCharacter.Id, firstAcceptedTask.Line.Id, firstAcceptedTask.Id, this.GetDifficulty(firstAcceptedTask, null), "false", new EB.Action<eResponseCode, Hashtable>(this.UpdateQuest));
		EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.startTaskBase, firstAcceptedTask));
		yield break;
	}

	// Token: 0x06002777 RID: 10103 RVA: 0x000EAB5C File Offset: 0x000E8D5C
	private bool CheckAssociatedTaskCompletion()
	{
		TaskBase taskBase = null;
		List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(null, null);
		if (allTasksCurrentlyInProgress != null)
		{
			for (int i = 0; i < allTasksCurrentlyInProgress.Count; i++)
			{
				TaskBase taskBase2 = allTasksCurrentlyInProgress[i];
				QuestLine line = allTasksCurrentlyInProgress[i].Line;
				if (null != line && taskBase2 != null && taskBase2.Objective != null && taskBase2.Objective.type == QuestObjective.eType.AssociatedSideLines)
				{
					ArrayList sideLinesQuestforTask = StoryDataInterface.GetSideLinesQuestforTask(taskBase2);
					if (sideLinesQuestforTask != null)
					{
						int num = 0;
						int numSideLinesRequired = taskBase2.Objective.NumSideLinesRequired;
						for (int j = 0; j < sideLinesQuestforTask.Count; j++)
						{
							if (StoryLogQuery.HasQuestLineEverBeenCompleted((string)sideLinesQuestforTask[j]))
							{
								num++;
							}
						}
						if (num >= numSideLinesRequired)
						{
							if (taskBase == null)
							{
								taskBase = taskBase2;
							}
							else
							{
								this.OnServerEndPointCalled();
								Hub.Instance.GetManager<EB.Sparx.QuestManager>().CompleteTask(CharacterManager.Instance.CurrentCharacter.Id, line.Id, taskBase2.Id, new EB.Action<eResponseCode, Hashtable>(this.NullResponse), "false");
								EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.completeTaskBase, taskBase2));
								EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.completeQuestLine, line));
							}
						}
					}
				}
			}
		}
		if (taskBase != null)
		{
			Coroutines.Run(this.WaitCompleteFirstAssociatedTask(taskBase));
			return true;
		}
		return false;
	}

	// Token: 0x06002778 RID: 10104 RVA: 0x000EACD4 File Offset: 0x000E8ED4
	private IEnumerator WaitCompleteFirstAssociatedTask(TaskBase firstCompletedTask)
	{
		this.OnServerEndPointCalled();
		while (this._numServerRequestsBeingWaitedOn > 1)
		{
			yield return 0;
		}
		Hub.Instance.GetManager<EB.Sparx.QuestManager>().CompleteTask(CharacterManager.Instance.CurrentCharacter.Id, firstCompletedTask.Line.Id, firstCompletedTask.Id, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuestPostTaskCompletion), "false");
		EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.completeTaskBase, firstCompletedTask));
		EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.completeQuestLine, firstCompletedTask.Line));
		yield break;
	}

	// Token: 0x06002779 RID: 10105 RVA: 0x000EAD00 File Offset: 0x000E8F00
	private IEnumerator CheckForFailedTasks()
	{
		while (this.IsWaitingForServer)
		{
			yield return 0;
		}
		List<TaskBase> tasksToFail = StoryLogQuery.GetAllTasksMatchingPredicate((TaskBase task, QuestLine questLine, StoryLog.StoryLogData.CurrentTaskData.eActiveState state) => task != null && !this._data.failedTasks.Contains(task.Id) && task.Objective != null && task.Objective.type == QuestObjective.eType.CompleteDungeon);
		if (tasksToFail != null && tasksToFail.Count > 0)
		{
			for (int index = 1; index < tasksToFail.Count; index++)
			{
				TaskBase task2 = tasksToFail[index];
				this.OnServerEndPointCalled();
				Hub.Instance.GetManager<EB.Sparx.QuestManager>().FailTask(CharacterManager.Instance.CurrentCharacter.Id, task2.Line.Id, task2.Id, new EB.Action<eResponseCode, Hashtable>(this.NullResponse));
				this._data.currentTasks.Remove(task2.Id);
				if (!this._data.failedTasks.Contains(task2.Id))
				{
					this._data.failedTasks.Add(task2.Id);
				}
			}
			Coroutines.Run(this.WaitCompleteFirstTaskToFail(tasksToFail[0]));
		}
		yield break;
	}

	// Token: 0x0600277A RID: 10106 RVA: 0x000EAD1C File Offset: 0x000E8F1C
	private IEnumerator WaitCompleteFirstTaskToFail(TaskBase firstFailedTask)
	{
		this.OnServerEndPointCalled();
		while (this._numServerRequestsBeingWaitedOn > 1)
		{
			yield return 0;
		}
		Hub.Instance.GetManager<EB.Sparx.QuestManager>().FailTask(CharacterManager.Instance.CurrentCharacter.Id, firstFailedTask.Line.Id, firstFailedTask.Id, new EB.Action<eResponseCode, Hashtable>(this.UpdateQuestPostTaskCompletion));
		this._data.currentTasks.Remove(firstFailedTask.Id);
		if (!this._data.failedTasks.Contains(firstFailedTask.Id))
		{
			this._data.failedTasks.Add(firstFailedTask.Id);
		}
		yield break;
	}

	// Token: 0x0600277B RID: 10107 RVA: 0x000EAD48 File Offset: 0x000E8F48
	private void ParseTask(TaskBase baseTask, Hashtable tasks)
	{
		Hashtable hashtable = (Hashtable)tasks[baseTask.Id];
		if (hashtable == null)
		{
			return;
		}
		int num = Convert.ToInt32(hashtable["status"]);
		int difficulty = Convert.ToInt32(hashtable["difficulty"]);
		switch (num)
		{
		case 1:
			if (!this._data.completedTasks.Contains(baseTask.Id))
			{
				this._data.completedTasks.Add(baseTask.Id);
			}
			return;
		case 2:
			break;
		case 3:
			if (!this._data.currentTasks.ContainsKey(baseTask.Id))
			{
				this._data.currentTasks.Add(baseTask.Id, new StoryLog.StoryLogData.CurrentTaskData(difficulty, StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion));
			}
			return;
		case 4:
			return;
		case 5:
			if (!string.IsNullOrEmpty(baseTask.TurnInNpc))
			{
				if (!this._data.currentTasks.ContainsKey(baseTask.Id))
				{
					this._data.currentTasks.Add(baseTask.Id, new StoryLog.StoryLogData.CurrentTaskData(difficulty, StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingTurnIn));
				}
				return;
			}
			UnityEngine.Debug.LogError("Task in invalid state - setting to failed.");
			break;
		default:
			return;
		}
		if (!this._data.failedTasks.Contains(baseTask.Id))
		{
			this._data.failedTasks.Add(baseTask.Id);
		}
	}

	// Token: 0x0400317B RID: 12667
	private StoryLog.StoryLogData _data = new StoryLog.StoryLogData();

	// Token: 0x0400317C RID: 12668
	private Hashtable _lastParsedQuests;

	// Token: 0x0400317D RID: 12669
	private QuestExitLocation _nextExit;

	// Token: 0x0400317E RID: 12670
	private int _numServerRequestsBeingWaitedOn;

	// Token: 0x0400317F RID: 12671
	private static StoryLog _instance;

	// Token: 0x020004BA RID: 1210
	public class StoryLogData
	{
		// Token: 0x0600277D RID: 10109 RVA: 0x000EAF40 File Offset: 0x000E9140
		public static void Diff(StoryLog.StoryLogData newData, StoryLog.StoryLogData oldData)
		{
			if (oldData == null || oldData.questLinesInteractedWith.Count == 0 || oldData.associatedCharacterID != newData.associatedCharacterID)
			{
				return;
			}
			StoryLog.StoryLogData storyLogData = new StoryLog.StoryLogData();
			StoryLog.StoryLogData storyLogData2 = new StoryLog.StoryLogData();
			StoryLog.StoryLogData storyLogData3 = new StoryLog.StoryLogData();
			StoryLog.StoryLogData.CompareDictionary<StoryLog.StoryLogData.CurrentTaskData>(newData.currentTasks, oldData.currentTasks, storyLogData.currentTasks, storyLogData2.currentTasks, storyLogData3.currentTasks);
			StoryLog.StoryLogData.CompareStringList(newData.completedTasks, oldData.completedTasks, storyLogData.completedTasks, storyLogData2.completedTasks);
			StoryLog.StoryLogData.CompareStringList(newData.questLinesInLog, oldData.questLinesInLog, storyLogData.questLinesInLog, storyLogData2.questLinesInLog);
			StoryLog.StoryLogData.CompareDictionary<int>(newData.questLinesComplete, oldData.questLinesComplete, storyLogData.questLinesComplete, storyLogData2.questLinesComplete, storyLogData3.questLinesComplete);
			foreach (string id in storyLogData.questLinesInLog)
			{
				QuestLine questLine = StoryDataInterface.FindQuestLine(id);
				if (questLine != null)
				{
					EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.startQuestLine, questLine));
				}
			}
			foreach (KeyValuePair<string, StoryLog.StoryLogData.CurrentTaskData> keyValuePair in storyLogData.currentTasks)
			{
				TaskBase taskBase = StoryDataInterface.FindTaskBase(keyValuePair.Key);
				if (taskBase != null)
				{
					EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.startTaskBase, taskBase));
				}
			}
			foreach (string taskId in storyLogData.completedTasks)
			{
				TaskBase taskBase2 = StoryDataInterface.FindTaskBase(taskId);
				if (taskBase2 != null)
				{
					EventManager.instance.Raise(new StoryTaskEvent(StoryTaskEvent.EventType.completeTaskBase, taskBase2));
				}
			}
			foreach (KeyValuePair<string, int> keyValuePair2 in storyLogData.questLinesComplete)
			{
				QuestLine questLine2 = StoryDataInterface.FindQuestLine(keyValuePair2.Key);
				if (questLine2 != null)
				{
					for (int i = 0; i < keyValuePair2.Value; i++)
					{
						EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.completeQuestLine, questLine2));
					}
				}
			}
			foreach (KeyValuePair<string, int> keyValuePair3 in storyLogData3.questLinesComplete)
			{
				QuestLine questLine3 = StoryDataInterface.FindQuestLine(keyValuePair3.Key);
				int num = keyValuePair3.Value - oldData.questLinesComplete[keyValuePair3.Key];
				if (questLine3 != null && num > 0)
				{
					for (int j = 0; j < num; j++)
					{
						EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.completeQuestLine, questLine3));
					}
				}
			}
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x000EB2C0 File Offset: 0x000E94C0
		private static void CompareStringList(List<string> newList, List<string> oldList, List<string> added, List<string> removed)
		{
			newList.Sort();
			oldList.Sort();
			int num = 0;
			int num2 = 0;
			while (num < newList.Count || num2 < oldList.Count)
			{
				if (num >= newList.Count)
				{
					removed.Add(oldList[num2]);
					num2++;
				}
				else if (num2 >= oldList.Count)
				{
					added.Add(newList[num]);
					num++;
				}
				else
				{
					int num3 = newList[num].CompareTo(oldList[num2]);
					if (num3 < 0)
					{
						added.Add(newList[num]);
						num++;
					}
					else if (num3 > 0)
					{
						removed.Add(oldList[num2]);
						num2++;
					}
					else
					{
						num++;
						num2++;
					}
				}
			}
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x000EB394 File Offset: 0x000E9594
		private static void CompareDictionary<T>(Dictionary<string, T> newDictionary, Dictionary<string, T> oldDictionary, Dictionary<string, T> added, Dictionary<string, T> removed, Dictionary<string, T> modified)
		{
			foreach (KeyValuePair<string, T> keyValuePair in newDictionary)
			{
				T t;
				if (oldDictionary.TryGetValue(keyValuePair.Key, out t))
				{
					if (!t.Equals(keyValuePair.Value))
					{
						modified.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				else
				{
					added.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			foreach (KeyValuePair<string, T> keyValuePair2 in oldDictionary)
			{
				if (!newDictionary.ContainsKey(keyValuePair2.Key))
				{
					removed.Add(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
		}

		// Token: 0x04003181 RID: 12673
		public int associatedCharacterID;

		// Token: 0x04003182 RID: 12674
		public Dictionary<string, StoryLog.StoryLogData.CurrentTaskData> currentTasks = new Dictionary<string, StoryLog.StoryLogData.CurrentTaskData>();

		// Token: 0x04003183 RID: 12675
		public List<string> completedTasks = new List<string>();

		// Token: 0x04003184 RID: 12676
		public List<string> failedTasks = new List<string>();

		// Token: 0x04003185 RID: 12677
		public Dictionary<string, int> questLinesInteractedWith = new Dictionary<string, int>();

		// Token: 0x04003186 RID: 12678
		public List<string> eventQuestLinesInteractedWith = new List<string>();

		// Token: 0x04003187 RID: 12679
		public List<string> questLinesInLog = new List<string>();

		// Token: 0x04003188 RID: 12680
		public Dictionary<string, int> questLinesComplete = new Dictionary<string, int>();

		// Token: 0x04003189 RID: 12681
		public List<string> questLinesCleanedFromLog = new List<string>();

		// Token: 0x0400318A RID: 12682
		public Dictionary<string, int> questLineProcStarts = new Dictionary<string, int>();

		// Token: 0x020004BB RID: 1211
		public class CurrentTaskData
		{
			// Token: 0x06002780 RID: 10112 RVA: 0x000EB4C0 File Offset: 0x000E96C0
			public CurrentTaskData(int difficulty, StoryLog.StoryLogData.CurrentTaskData.eActiveState state = StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingObjectiveCompletion)
			{
				this.difficulty = difficulty;
				this.state = state;
			}

			// Token: 0x06002781 RID: 10113 RVA: 0x000EB4D8 File Offset: 0x000E96D8
			public override bool Equals(object obj)
			{
				return obj is StoryLog.StoryLogData.CurrentTaskData && (StoryLog.StoryLogData.CurrentTaskData)obj == this;
			}

			// Token: 0x06002782 RID: 10114 RVA: 0x000EB4FC File Offset: 0x000E96FC
			public override int GetHashCode()
			{
				return (int)(this.difficulty * 2 + this.state);
			}

			// Token: 0x06002783 RID: 10115 RVA: 0x000EB510 File Offset: 0x000E9710
			public static bool operator ==(StoryLog.StoryLogData.CurrentTaskData lhs, StoryLog.StoryLogData.CurrentTaskData rhs)
			{
				return object.ReferenceEquals(lhs, rhs) || (lhs != null && rhs != null && lhs.difficulty == rhs.difficulty && lhs.state == rhs.state);
			}

			// Token: 0x06002784 RID: 10116 RVA: 0x000EB55C File Offset: 0x000E975C
			public static bool operator !=(StoryLog.StoryLogData.CurrentTaskData lhs, StoryLog.StoryLogData.CurrentTaskData rhs)
			{
				return !(lhs == rhs);
			}

			// Token: 0x0400318B RID: 12683
			public StoryLog.StoryLogData.CurrentTaskData.eActiveState state;

			// Token: 0x0400318C RID: 12684
			public int difficulty;

			// Token: 0x020004BC RID: 1212
			public enum eActiveState
			{
				// Token: 0x0400318E RID: 12686
				AwaitingObjectiveCompletion,
				// Token: 0x0400318F RID: 12687
				AwaitingTurnIn,
				// Token: 0x04003190 RID: 12688
				NumStates
			}
		}
	}

	// Token: 0x02000B83 RID: 2947
	// (Invoke) Token: 0x06005948 RID: 22856
	public delegate void GrantedPrizeEventHandler(List<RedeemerItem> prizes);

	// Token: 0x02000B84 RID: 2948
	// (Invoke) Token: 0x0600594C RID: 22860
	public delegate void OnRefreshQuestsComplete(TaskBase task, bool indent);
}
