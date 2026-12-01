using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x020004BD RID: 1213
public static class StoryLogQuery
{
	// Token: 0x06002785 RID: 10117 RVA: 0x000EB568 File Offset: 0x000E9768
	public static bool AreQuestLinesInProgress()
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		return data.questLinesInLog.Count > 0;
	}

	// Token: 0x06002786 RID: 10118 RVA: 0x000EB590 File Offset: 0x000E9790
	public static List<TaskBase> GetAllTasksMatchingPredicate(Func<TaskBase, QuestLine, StoryLog.StoryLogData.CurrentTaskData.eActiveState, bool> predicate)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		List<TaskBase> list = null;
		if (data.currentTasks.Count > 0)
		{
			foreach (KeyValuePair<string, StoryLog.StoryLogData.CurrentTaskData> keyValuePair in data.currentTasks)
			{
				TaskBase taskBase = null;
				QuestLine arg = null;
				StoryDataInterface.FindQuestAndTaskBase(keyValuePair.Key, ref taskBase, ref arg);
				if (predicate(taskBase, arg, keyValuePair.Value.state))
				{
					if (list == null)
					{
						list = new List<TaskBase>();
					}
					list.Add(taskBase);
				}
			}
		}
		return list;
	}

	// Token: 0x06002787 RID: 10119 RVA: 0x000EB654 File Offset: 0x000E9854
	public static List<TaskBase> GetAllTasksCurrentlyInProgress(QuestLine requiredLine, StoryLog.StoryLogData.CurrentTaskData.eActiveState? activeState)
	{
		return StoryLogQuery.GetAllTasksMatchingPredicate((TaskBase task, QuestLine line, StoryLog.StoryLogData.CurrentTaskData.eActiveState state) => task != null && (null == requiredLine || requiredLine == line) && (activeState == null || state == activeState.Value));
	}

	// Token: 0x06002788 RID: 10120 RVA: 0x000EB688 File Offset: 0x000E9888
	public static TaskBase GetFirstTaskCurrentlyInProgress(QuestLine requiredLine, StoryLog.StoryLogData.CurrentTaskData.eActiveState? activeState)
	{
		return StoryLogQuery.GetFirstTaskMatchingPredicate((TaskBase task, QuestLine line, StoryLog.StoryLogData.CurrentTaskData.eActiveState state) => task != null && (null == requiredLine || requiredLine == line) && (activeState == null || state == activeState.Value));
	}

	// Token: 0x06002789 RID: 10121 RVA: 0x000EB6BC File Offset: 0x000E98BC
	public static TaskBase GetFirstTaskMatchingPredicate(Func<TaskBase, QuestLine, StoryLog.StoryLogData.CurrentTaskData.eActiveState, bool> predicate)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		if (data.currentTasks.Count > 0)
		{
			foreach (KeyValuePair<string, StoryLog.StoryLogData.CurrentTaskData> keyValuePair in data.currentTasks)
			{
				TaskBase taskBase = null;
				QuestLine arg = null;
				StoryDataInterface.FindQuestAndTaskBase(keyValuePair.Key, ref taskBase, ref arg);
				if (predicate(taskBase, arg, keyValuePair.Value.state))
				{
					return taskBase;
				}
			}
		}
		return null;
	}

	// Token: 0x0600278A RID: 10122 RVA: 0x000EB774 File Offset: 0x000E9974
	public static List<TaskBase> GetAllTasksCurrentlyInProgress(QuestObjective.eType requiredType, StoryLog.StoryLogData.CurrentTaskData.eActiveState? activeState)
	{
		return StoryLogQuery.GetAllTasksMatchingPredicate((TaskBase task, QuestLine line, StoryLog.StoryLogData.CurrentTaskData.eActiveState state) => task != null && requiredType == task.Objective.type && (activeState == null || state == activeState.Value));
	}

	// Token: 0x0600278B RID: 10123 RVA: 0x000EB7A8 File Offset: 0x000E99A8
	public static List<TaskBase> GetInProgressTasksAwaitingTurnInToQuestGiver(QuestGiver questGiverForLine)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		if (null == questGiverForLine || questGiverForLine.Type != QuestGiver.eType.Character || data.currentTasks.Count == 0)
		{
			return null;
		}
		return StoryLogQuery.GetInProgressTasksAwaitingTurnInTo(questGiverForLine.CharacterName);
	}

	// Token: 0x0600278C RID: 10124 RVA: 0x000EB7F8 File Offset: 0x000E99F8
	public static List<TaskBase> GetInProgressTasksAwaitingTurnInTo(string characterName)
	{
		return StoryLogQuery.GetAllTasksMatchingPredicate((TaskBase task, QuestLine line, StoryLog.StoryLogData.CurrentTaskData.eActiveState state) => task != null && state == StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingTurnIn && string.Equals(task.TurnInNpc, characterName));
	}

	// Token: 0x0600278D RID: 10125 RVA: 0x000EB824 File Offset: 0x000E9A24
	public static bool IsQuestAwaitingTurnIn(QuestLine q)
	{
		List<TaskBase> allTasksMatchingPredicate = StoryLogQuery.GetAllTasksMatchingPredicate((TaskBase task, QuestLine line, StoryLog.StoryLogData.CurrentTaskData.eActiveState state) => null != q && state == StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingTurnIn && line != null && q.Id == line.Id);
		return allTasksMatchingPredicate != null && allTasksMatchingPredicate.Count > 0;
	}

	// Token: 0x0600278E RID: 10126 RVA: 0x000EB864 File Offset: 0x000E9A64
	public static bool IsTaskAwaitingTurnIn(TaskBase t)
	{
		List<TaskBase> allTasksMatchingPredicate = StoryLogQuery.GetAllTasksMatchingPredicate((TaskBase task, QuestLine line, StoryLog.StoryLogData.CurrentTaskData.eActiveState state) => t != null && state == StoryLog.StoryLogData.CurrentTaskData.eActiveState.AwaitingTurnIn && task != null && t.Id == task.Id);
		return allTasksMatchingPredicate != null && allTasksMatchingPredicate.Count > 0;
	}

	// Token: 0x0600278F RID: 10127 RVA: 0x000EB8A4 File Offset: 0x000E9AA4
	public static List<TaskBase> GetFailedTasksCurrentlyInProgress(QuestLine requiredLine)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		List<TaskBase> list = null;
		for (int i = 0; i < data.failedTasks.Count; i++)
		{
			if (StoryLogQuery.IsTaskInProgress(data.failedTasks[i]))
			{
				TaskBase taskBase = null;
				QuestLine rhs = null;
				StoryDataInterface.FindQuestAndTaskBase(data.failedTasks[i], ref taskBase, ref rhs);
				if (taskBase != null && (null == requiredLine || requiredLine == rhs) && taskBase != null)
				{
					if (list == null)
					{
						list = new List<TaskBase>();
					}
					list.Add(taskBase);
				}
			}
		}
		return list;
	}

	// Token: 0x06002790 RID: 10128 RVA: 0x000EB944 File Offset: 0x000E9B44
	public static List<QuestLine> GetAllQuestLinesInLog()
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		List<QuestLine> list = new List<QuestLine>();
		foreach (string id in data.questLinesInLog)
		{
			list.Add(StoryDataInterface.FindQuestLine(id));
		}
		return list;
	}

	// Token: 0x06002791 RID: 10129 RVA: 0x000EB9C4 File Offset: 0x000E9BC4
	public static List<QuestLine> GetCurrentQuestLinesInLog(QuestLine.eType? requiredType, Func<QuestLine, bool> predicate)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		List<QuestLine> list = new List<QuestLine>();
		for (int i = 0; i < data.questLinesInLog.Count; i++)
		{
			QuestLine questLine = StoryDataInterface.FindQuestLine(data.questLinesInLog[i]);
			if (null != questLine && (requiredType == null || requiredType == questLine.Type) && (predicate == null || predicate(questLine)))
			{
				list.Add(questLine);
			}
		}
		return list;
	}

	// Token: 0x06002792 RID: 10130 RVA: 0x000EBA64 File Offset: 0x000E9C64
	public static List<QuestLine> GetCurrentQuestLinesInLogAwaitingCompletion(QuestLine.eType? requiredType)
	{
		return StoryLogQuery.GetCurrentQuestLinesInLog(requiredType, (QuestLine line) => !StoryLogQuery.HasQuestLineEverBeenCompleted(line.Id) || (!StoryLogQuery.IsCurrentQuestComplete(line) && line.Repeatable));
	}

	// Token: 0x06002793 RID: 10131 RVA: 0x000EBA98 File Offset: 0x000E9C98
	public static int GetQuestLineXPAccrued(QuestLine line)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		return (!(null != line) || !data.questLinesInteractedWith.ContainsKey(line.Id)) ? 0 : data.questLinesInteractedWith[line.Id];
	}

	// Token: 0x06002794 RID: 10132 RVA: 0x000EBAEC File Offset: 0x000E9CEC
	public static bool HasTaskBeenCompleted(string Id)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		return data.completedTasks.Exists((string completedTask) => completedTask.Equals(Id));
	}

	// Token: 0x06002795 RID: 10133 RVA: 0x000EBB28 File Offset: 0x000E9D28
	public static bool HasQuestLineEverBeenCompleted(string Id)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		return data.questLinesComplete.ContainsKey(Id);
	}

	// Token: 0x06002796 RID: 10134 RVA: 0x000EBB4C File Offset: 0x000E9D4C
	public static bool IsActiveQuestLineCompleted(string Id)
	{
		return StoryLogQuery.IsQuestLineInLog(Id) && StoryLogQuery.IsCurrentQuestComplete(StoryDataInterface.FindQuestLine(Id));
	}

	// Token: 0x06002797 RID: 10135 RVA: 0x000EBB74 File Offset: 0x000E9D74
	public static bool IsQuestLineInLog(string lineId)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		return data.questLinesInLog.Contains(lineId);
	}

	// Token: 0x06002798 RID: 10136 RVA: 0x000EBB98 File Offset: 0x000E9D98
	public static bool IsTaskInProgress(string id)
	{
		return StoryLog.Instance.Data.currentTasks.ContainsKey(id);
	}

	// Token: 0x06002799 RID: 10137 RVA: 0x000EBBB0 File Offset: 0x000E9DB0
	public static bool AreAllBeatTasksComplete(QuestLine line)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		if (line.BeatTasks != null)
		{
			for (int i = 0; i < line.BeatTasks.Count; i++)
			{
				if (!data.completedTasks.Contains(line.BeatTasks[i].Id))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600279A RID: 10138 RVA: 0x000EBC14 File Offset: 0x000E9E14
	public static bool HasFTEPrereqQuestsToStart()
	{
		List<QuestLine> fteprereqedQuestLines = StoryDataInterface.GetFTEPrereqedQuestLines();
		if (fteprereqedQuestLines != null)
		{
			for (int i = 0; i < fteprereqedQuestLines.Count; i++)
			{
				QuestLine questLine = fteprereqedQuestLines[i];
				if (StoryLogQuery.IsQuestLineInLog(questLine.Id))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600279B RID: 10139 RVA: 0x000EBC60 File Offset: 0x000E9E60
	public static bool AreFailedTasksWithDialogFromQuestGiverCurrentlyInProgress(QuestGiver questGiver, out QuestLine questLine)
	{
		StoryLog.StoryLogData data = StoryLog.Instance.Data;
		questLine = null;
		if (null == questGiver)
		{
			return false;
		}
		for (int i = 0; i < data.failedTasks.Count; i++)
		{
			if (StoryLogQuery.IsTaskInProgress(data.failedTasks[i]))
			{
				TaskBase taskBase = null;
				QuestLine questLine2 = null;
				StoryDataInterface.FindQuestAndTaskBase(data.failedTasks[i], ref taskBase, ref questLine2);
				if (questGiver == questLine2.QuestGiver && !string.IsNullOrEmpty(taskBase.FailureDialogue))
				{
					questLine = questLine2;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600279C RID: 10140 RVA: 0x000EBCFC File Offset: 0x000E9EFC
	public static bool IsCurrentQuestComplete(QuestLine line)
	{
		int questLineXPAccrued = StoryLogQuery.GetQuestLineXPAccrued(line);
		bool flag = null != line && questLineXPAccrued >= line.XpRequired;
		return flag && StoryLogQuery.AreAllBeatTasksComplete(line);
	}

	// Token: 0x0600279D RID: 10141 RVA: 0x000EBD3C File Offset: 0x000E9F3C
	public static QuestDifficulty.QuestDifficultyType? GetDifficultyForTask(TaskBase task)
	{
		QuestDifficulty.QuestDifficultyType? result = null;
		StoryLog.StoryLogData.CurrentTaskData currentTaskData;
		if (StoryLog.Instance.Data.currentTasks.TryGetValue(task.Id, out currentTaskData))
		{
			result = new QuestDifficulty.QuestDifficultyType?((QuestDifficulty.QuestDifficultyType)currentTaskData.difficulty);
		}
		return result;
	}

	// Token: 0x0600279E RID: 10142 RVA: 0x000EBD84 File Offset: 0x000E9F84
	public static int GetProcStartTimeForLine(QuestLine line)
	{
		int result = 0;
		StoryLog.Instance.Data.questLineProcStarts.TryGetValue(line.Id, out result);
		return result;
	}

	// Token: 0x0600279F RID: 10143 RVA: 0x000EBDB4 File Offset: 0x000E9FB4
	public static bool IsQuestLineCompletable(QuestLine line)
	{
		List<TaskBase> allTasksCurrentlyInProgress = StoryLogQuery.GetAllTasksCurrentlyInProgress(line, null);
		return (line.Type == QuestLine.eType.Daily || line.Repeatable || !StoryLogQuery.HasQuestLineEverBeenCompleted(line.Id) || (allTasksCurrentlyInProgress != null && allTasksCurrentlyInProgress.Count != 0)) && (!line.IsClosed || StoryLogQuery.IsQuestLineInLog(line.Id));
	}

	// Token: 0x060027A0 RID: 10144 RVA: 0x000EBE2C File Offset: 0x000EA02C
	public static int GetQuestLineLevelForParty(QuestLine line)
	{
		TaskBase highestPriorityTaskBase = StoryPrereqs.GetHighestPriorityTaskBase(line);
		QuestDifficulty firstDifficulty = highestPriorityTaskBase.GetFirstDifficulty();
		int num = (firstDifficulty == null) ? 0 : firstDifficulty.DungeonId;
		DungeonModel dungeonModel = (num == 0) ? null : DungeonCatalog.Instance.GetModel(num);
		if (null != dungeonModel)
		{
			return dungeonModel.GetDungeonLevelForParty(line);
		}
		return 0;
	}

	// Token: 0x060027A1 RID: 10145 RVA: 0x000EBE88 File Offset: 0x000EA088
	public static int GetTaskBattlePlanCost(TaskBase task)
	{
		if (task == null || task.BattlePlanCost <= 0)
		{
			return 0;
		}
		if (StoryLog.Instance.Data.currentTasks.ContainsKey(task.Id) || StoryLog.Instance.Data.failedTasks.Contains(task.Id))
		{
			return 0;
		}
		return task.BattlePlanCost;
	}

	// Token: 0x060027A2 RID: 10146 RVA: 0x000EBEF0 File Offset: 0x000EA0F0
	public static DungeonModel GetForcedDungeon(out QuestLine outQuest)
	{
		List<QuestLine> currentQuestLinesInLogAwaitingCompletion = StoryLogQuery.GetCurrentQuestLinesInLogAwaitingCompletion(new QuestLine.eType?(QuestLine.eType.Main));
		foreach (QuestLine questLine in currentQuestLinesInLogAwaitingCompletion)
		{
			if (questLine.ForceIntoDungeonId != -1)
			{
				outQuest = questLine;
				return DungeonCatalog.Instance.GetModel(questLine.ForceIntoDungeonId);
			}
		}
		outQuest = null;
		return null;
	}
}
