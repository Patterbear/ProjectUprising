using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004C0 RID: 1216
public static class StoryPrereqs
{
	// Token: 0x060027B7 RID: 10167 RVA: 0x000EC194 File Offset: 0x000EA394
	public static bool AreQuestLinePrereqsMet(QuestLine questLine)
	{
		return null != questLine && ServerConditionTests.ArePrereqsMet(questLine.UserConditions, questLine.CharacterConditions, questLine.DateConditions, questLine.SectorBattleConditions, questLine.StarSystemConditions);
	}

	// Token: 0x060027B8 RID: 10168 RVA: 0x000EC1D4 File Offset: 0x000EA3D4
	public static bool AreQuestLineUserAndCharacterPrereqsMet(QuestLine questLine)
	{
		return null != questLine && ServerConditionTests.ArePrereqsMet(questLine.UserConditions, questLine.CharacterConditions, new List<EB.Sparx.Condition>(), null, null);
	}

	// Token: 0x060027B9 RID: 10169 RVA: 0x000EC208 File Offset: 0x000EA408
	public static bool AreTaskPrereqsMet(Task task)
	{
		return task != null && ServerConditionTests.ArePrereqsMet(task.UserConditions, task.CharacterConditions, task.DateConditions, null, null);
	}

	// Token: 0x060027BA RID: 10170 RVA: 0x000EC238 File Offset: 0x000EA438
	public static bool AreBeatTaskPrereqsMet(QuestLine currentStoryQuestLine, BeatTask beatTask)
	{
		return StoryDataInterface.IsBeatTaskOnQuestLine(currentStoryQuestLine, beatTask) && !StoryLogQuery.HasTaskBeenCompleted(beatTask.Id) && StoryLogQuery.GetQuestLineXPAccrued(currentStoryQuestLine) >= beatTask.PathXpRequiredToUnlock;
	}

	// Token: 0x060027BB RID: 10171 RVA: 0x000EC278 File Offset: 0x000EA478
	public static string GetLocalizedConditions(QuestLine quest, bool colorizePrereqs = true, string postfix = "\n")
	{
		string text = string.Empty;
		if (quest.CharacterConditions != null)
		{
			foreach (EB.Sparx.Condition condition in quest.CharacterConditions)
			{
				text = text + StoryPrereqs.GetLocalizedCondition(condition, eConditionType.Character, colorizePrereqs) + postfix;
			}
		}
		if (quest.UserConditions != null)
		{
			foreach (EB.Sparx.Condition condition2 in quest.UserConditions)
			{
				text = text + StoryPrereqs.GetLocalizedCondition(condition2, eConditionType.User, colorizePrereqs) + postfix;
			}
		}
		if (quest.SectorBattleConditions != null)
		{
			foreach (EB.Sparx.Condition condition3 in quest.SectorBattleConditions)
			{
				text = text + StoryPrereqs.GetLocalizedCondition(condition3, eConditionType.SectorBattle, colorizePrereqs) + postfix;
			}
		}
		if (quest.StarSystemConditions != null)
		{
			foreach (EB.Sparx.Condition condition4 in quest.StarSystemConditions)
			{
				text = text + StoryPrereqs.GetLocalizedCondition(condition4, eConditionType.StarSystem, colorizePrereqs) + postfix;
			}
		}
		if (quest.DateConditions != null)
		{
			foreach (EB.Sparx.Condition condition5 in quest.DateConditions)
			{
				text = text + StoryPrereqs.GetLocalizedCondition(condition5, eConditionType.Date, colorizePrereqs) + postfix;
			}
		}
		return text;
	}

	// Token: 0x060027BC RID: 10172 RVA: 0x000EC4AC File Offset: 0x000EA6AC
	public static string GetLocalizedCondition(EB.Sparx.Condition condition, eConditionType conditionType, bool colorizePrereqs = true)
	{
		string localizedString = GlobalStringData.GetLocalizedString("ID_UI_CONDITION_" + condition.Name.ToUpper(), true);
		string localizedConditionValue = StoryPrereqs.GetLocalizedConditionValue(condition.Name, condition.Value);
		string localizedConditionValue2 = StoryPrereqs.GetLocalizedConditionValue(condition.Name, condition.Value2);
		string str = string.Empty;
		if (colorizePrereqs)
		{
			bool meetsRequirements = ServerConditionTests.IsConditionMet(condition, conditionType);
			str = StringUtils.PrereqTag(meetsRequirements);
		}
		return str + string.Format(localizedString, localizedConditionValue, localizedConditionValue2);
	}

	// Token: 0x060027BD RID: 10173 RVA: 0x000EC524 File Offset: 0x000EA724
	public static string GetLocalizedConditionValue(string name, string value)
	{
		if (name.Contains("quest_line"))
		{
			QuestLine questLine = StoryDataInterface.FindQuestLine(value);
			if (questLine == null)
			{
				return value;
			}
			return questLine.DisplayName;
		}
		else
		{
			if (!name.Contains("quest_task"))
			{
				return value;
			}
			TaskBase taskBase = StoryDataInterface.FindTaskBase(value);
			if (taskBase == null)
			{
				return value;
			}
			return taskBase.DisplayName;
		}
	}

	// Token: 0x060027BE RID: 10174 RVA: 0x000EC584 File Offset: 0x000EA784
	public static StoryQuestGiverIndicator.eIndicatorType TryGetIndicatorForGiver(QuestGiver questGiverForLine, out QuestLine outLine)
	{
		List<QuestLine> allQuestLines = StoryDataInterface.GetAllQuestLines();
		StoryQuestGiverIndicator.eIndicatorType eIndicatorType = StoryQuestGiverIndicator.eIndicatorType.NONE;
		outLine = null;
		for (int i = 0; i < allQuestLines.Count; i++)
		{
			QuestLine questLine = allQuestLines[i];
			if (!StoryLogQuery.IsActiveQuestLineCompleted(questLine.Id) && StoryPrereqs.AreQuestLinePrereqsMet(questLine))
			{
				TaskBase highestPriorityTaskBase = StoryPrereqs.GetHighestPriorityTaskBase(questLine);
				if (highestPriorityTaskBase != null && StoryLogQuery.IsTaskInProgress(highestPriorityTaskBase.Id) && highestPriorityTaskBase.Objective.type == QuestObjective.eType.TalkTo)
				{
					if (highestPriorityTaskBase.Objective.QuestGiver == questGiverForLine && eIndicatorType < StoryQuestGiverIndicator.eIndicatorType.TURN_IN)
					{
						eIndicatorType = StoryQuestGiverIndicator.eIndicatorType.TURN_IN;
						outLine = questLine;
					}
				}
				else if (allQuestLines[i].QuestGiver == questGiverForLine)
				{
					if (StoryLogQuery.IsTaskAwaitingTurnIn(highestPriorityTaskBase))
					{
						eIndicatorType = StoryQuestGiverIndicator.eIndicatorType.ACTIVE_NO_QUEST;
						outLine = questLine;
					}
					else if (allQuestLines[i].Repeatable && eIndicatorType < StoryQuestGiverIndicator.eIndicatorType.REPEATABLE)
					{
						eIndicatorType = StoryQuestGiverIndicator.eIndicatorType.REPEATABLE;
						outLine = questLine;
					}
					else if (!allQuestLines[i].Repeatable && eIndicatorType < StoryQuestGiverIndicator.eIndicatorType.AVAILABLE)
					{
						if (StoryLogQuery.IsTaskInProgress(highestPriorityTaskBase.Id))
						{
							QuestObjective.eType type = highestPriorityTaskBase.Objective.type;
							if (type == QuestObjective.eType.CompleteDungeon || type == QuestObjective.eType.EnterDungeon)
							{
								eIndicatorType = StoryQuestGiverIndicator.eIndicatorType.AVAILABLE;
								outLine = questLine;
							}
						}
						else
						{
							eIndicatorType = StoryQuestGiverIndicator.eIndicatorType.AVAILABLE;
							outLine = questLine;
						}
					}
				}
			}
		}
		return eIndicatorType;
	}

	// Token: 0x060027BF RID: 10175 RVA: 0x000EC6E0 File Offset: 0x000EA8E0
	public static QuestLine FindHighestPriorityQuestLinePassingPrereqs(List<QuestLine> unfilteredQuestLines)
	{
		for (int i = 0; i < unfilteredQuestLines.Count; i++)
		{
			if (StoryPrereqs.AreQuestLinePrereqsMet(unfilteredQuestLines[i]))
			{
				return unfilteredQuestLines[i];
			}
		}
		return null;
	}

	// Token: 0x060027C0 RID: 10176 RVA: 0x000EC720 File Offset: 0x000EA920
	public static List<QuestLine> GetDisplayableQuestLinesToBeCompleted(QuestGiver questGiver)
	{
		List<QuestLine> list = null;
		List<QuestLine> questLinesForQuestGiver = StoryDataInterface.GetQuestLinesForQuestGiver(questGiver);
		if (questLinesForQuestGiver == null)
		{
			return null;
		}
		for (int i = 0; i < questLinesForQuestGiver.Count; i++)
		{
			QuestLine questLine = questLinesForQuestGiver[i];
			if (!questLine.IsClosed)
			{
				if (questGiver.Type == QuestGiver.eType.POI || ((questLine.DisplayIfLocked || StoryPrereqs.AreQuestLinePrereqsMet(questLine)) && (questLine.Repeatable || !StoryLogQuery.HasQuestLineEverBeenCompleted(questLine.Id))))
				{
					if (list == null)
					{
						list = new List<QuestLine>();
					}
					list.Add(questLinesForQuestGiver[i]);
				}
			}
		}
		if (list != null)
		{
			list.Sort(delegate(QuestLine x, QuestLine y)
			{
				if (x.Type != y.Type)
				{
					return x.Type.CompareTo(y.Type);
				}
				bool flag = StoryPrereqs.AreQuestLinePrereqsMet(x);
				bool flag2 = StoryPrereqs.AreQuestLinePrereqsMet(y);
				if (flag != flag2)
				{
					return flag2.CompareTo(flag);
				}
				bool flag3 = !StoryLogQuery.IsCurrentQuestComplete(x);
				bool flag4 = !StoryLogQuery.IsCurrentQuestComplete(y);
				if (flag3 != flag4)
				{
					return flag3.CompareTo(flag4);
				}
				if (x.DungeonMinLevel != y.DungeonMinLevel)
				{
					return x.DungeonMinLevel.CompareTo(y.DungeonMinLevel);
				}
				if (x.DungeonMaxLevel != y.DungeonMaxLevel)
				{
					return x.DungeonMaxLevel.CompareTo(y.DungeonMaxLevel);
				}
				return x.Id.CompareTo(y.Id);
			});
		}
		return list;
	}

	// Token: 0x060027C1 RID: 10177 RVA: 0x000EC7F0 File Offset: 0x000EA9F0
	public static TaskBase GetNextDisplayableTaskFromQuestLine(QuestLine line)
	{
		TaskBase firstTaskCurrentlyInProgress = StoryLogQuery.GetFirstTaskCurrentlyInProgress(line, null);
		if (firstTaskCurrentlyInProgress != null)
		{
			return firstTaskCurrentlyInProgress;
		}
		return StoryPrereqs.GetHighestPriorityTaskBase(line);
	}

	// Token: 0x060027C2 RID: 10178 RVA: 0x000EC81C File Offset: 0x000EAA1C
	public static TaskBase GetHighestPriorityTaskBase(QuestLine currentStoryQuestLine)
	{
		if (null == currentStoryQuestLine)
		{
			return null;
		}
		if (currentStoryQuestLine.BeatTasks != null)
		{
			for (int i = 0; i < currentStoryQuestLine.BeatTasks.Count; i++)
			{
				if (StoryPrereqs.AreBeatTaskPrereqsMet(currentStoryQuestLine, currentStoryQuestLine.BeatTasks[i]))
				{
					return currentStoryQuestLine.BeatTasks[i];
				}
			}
		}
		return StoryPrereqs.GetHighestPriorityTask(currentStoryQuestLine);
	}

	// Token: 0x060027C3 RID: 10179 RVA: 0x000EC888 File Offset: 0x000EAA88
	private static Task GetHighestPriorityTask(QuestLine currentStoryQuestLine)
	{
		int num = 0;
		Task result = null;
		if (currentStoryQuestLine.Tasks != null)
		{
			for (int i = 0; i < currentStoryQuestLine.Tasks.Count; i++)
			{
				Task task = currentStoryQuestLine.Tasks[i];
				if (StoryPrereqs.AreTaskPrereqsMet(task))
				{
					num += Mathf.Max(1, task.Weight);
				}
			}
			int num2 = UnityEngine.Random.Range(0, Mathf.Max(1, num));
			int num3 = 0;
			while (num3 < currentStoryQuestLine.Tasks.Count && num2 >= 0)
			{
				Task task2 = currentStoryQuestLine.Tasks[num3];
				if (StoryPrereqs.AreTaskPrereqsMet(task2))
				{
					result = task2;
					num2 -= Mathf.Max(1, task2.Weight);
				}
				num3++;
			}
		}
		return result;
	}
}
