using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004B8 RID: 1208
public class StoryDataInterface
{
	// Token: 0x06002733 RID: 10035 RVA: 0x000E946C File Offset: 0x000E766C
	public static Dictionary<string, QuestGiver> GetAllQuestGivers()
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog != null)
		{
			return catalog.QuestGiverData;
		}
		return null;
	}

	// Token: 0x06002734 RID: 10036 RVA: 0x000E9494 File Offset: 0x000E7694
	public static List<QuestLine> GetAllQuestLines()
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog != null)
		{
			return catalog.QuestLines;
		}
		return null;
	}

	// Token: 0x06002735 RID: 10037 RVA: 0x000E94BC File Offset: 0x000E76BC
	public static List<QuestLine> GetFTEPrereqedQuestLines()
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog != null)
		{
			return catalog.FTEPrereqedQuestLines;
		}
		return null;
	}

	// Token: 0x06002736 RID: 10038 RVA: 0x000E94E4 File Offset: 0x000E76E4
	public static Dictionary<int, OverworldPOI> GetPOIDictionary()
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog != null)
		{
			return catalog.OverworldPOIData;
		}
		return null;
	}

	// Token: 0x06002737 RID: 10039 RVA: 0x000E950C File Offset: 0x000E770C
	public static OverworldPOI GetOverworldPOIById(string id)
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog != null)
		{
			OverworldPOI result = null;
			catalog.OverworldPOIData.TryGetValue(id.GetHashCode(), out result);
			return result;
		}
		return null;
	}

	// Token: 0x06002738 RID: 10040 RVA: 0x000E9544 File Offset: 0x000E7744
	public static QuestLine FindQuestLine(string id)
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		QuestLine result;
		if (catalog != null && catalog.QuestLinesById != null && catalog.QuestLinesById.TryGetValue(id, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x06002739 RID: 10041 RVA: 0x000E9584 File Offset: 0x000E7784
	public static QuestLine FindQuestLineByName(string name)
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog != null && catalog.QuestLines != null)
		{
			return catalog.QuestLines.Find((QuestLine line) => string.Equals(line.Name, name));
		}
		return null;
	}

	// Token: 0x0600273A RID: 10042 RVA: 0x000E95D4 File Offset: 0x000E77D4
	public static QuestLine FindQuestLineForTask(TaskBase baseTask)
	{
		return (baseTask == null) ? null : baseTask.Line;
	}

	// Token: 0x0600273B RID: 10043 RVA: 0x000E95E8 File Offset: 0x000E77E8
	public static ArrayList GetSideLinesQuestforTask(TaskBase baseTask)
	{
		if (baseTask.Objective.type != QuestObjective.eType.AssociatedSideLines)
		{
			return null;
		}
		return baseTask.Objective.TrackSideLinesData;
	}

	// Token: 0x0600273C RID: 10044 RVA: 0x000E9614 File Offset: 0x000E7814
	public static TaskBase FindTaskBase(string taskId)
	{
		TaskBase result = null;
		QuestLine questLine = null;
		StoryDataInterface.FindQuestAndTaskBase(taskId, ref result, ref questLine);
		return result;
	}

	// Token: 0x0600273D RID: 10045 RVA: 0x000E9630 File Offset: 0x000E7830
	public static void FindQuestAndTaskBase(string taskId, ref TaskBase outBaseTask, ref QuestLine outLine)
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog != null && catalog.TaskData != null && catalog.TaskData.TryGetValue(taskId, out outBaseTask))
		{
			outLine = StoryDataInterface.FindQuestLineForTask(outBaseTask);
		}
		else
		{
			outBaseTask = null;
			outLine = null;
		}
	}

	// Token: 0x0600273E RID: 10046 RVA: 0x000E9680 File Offset: 0x000E7880
	public static void ForEachQuestLineTask(QuestLine questLine, Action<TaskBase> Func)
	{
		if (questLine.BeatTasks != null)
		{
			for (int i = 0; i < questLine.BeatTasks.Count; i++)
			{
				Func(questLine.BeatTasks[i]);
			}
		}
		if (questLine.Tasks != null)
		{
			for (int j = 0; j < questLine.Tasks.Count; j++)
			{
				Func(questLine.Tasks[j]);
			}
		}
		if (questLine.DefaultTasks != null)
		{
			for (int k = 0; k < questLine.DefaultTasks.Count; k++)
			{
				Func(questLine.DefaultTasks[k]);
			}
		}
	}

	// Token: 0x0600273F RID: 10047 RVA: 0x000E9738 File Offset: 0x000E7938
	public static QuestGiver FindQuestGiver(string characterName)
	{
		if (string.IsNullOrEmpty(characterName))
		{
			return null;
		}
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog != null && catalog.QuestGiverData != null)
		{
			foreach (KeyValuePair<string, QuestGiver> keyValuePair in catalog.QuestGiverData)
			{
				if (string.Equals(keyValuePair.Value.CharacterName, characterName))
				{
					return keyValuePair.Value;
				}
			}
		}
		return null;
	}

	// Token: 0x06002740 RID: 10048 RVA: 0x000E97E8 File Offset: 0x000E79E8
	public static int GetTaskXP(TaskBase storyTask, int difficultySettingRequired)
	{
		QuestDifficulty questDifficulty;
		if (storyTask.Difficulties.TryGetValue((QuestDifficulty.QuestDifficultyType)difficultySettingRequired, out questDifficulty))
		{
			return (questDifficulty == null) ? 0 : questDifficulty.Xp;
		}
		return 0;
	}

	// Token: 0x06002741 RID: 10049 RVA: 0x000E981C File Offset: 0x000E7A1C
	public static bool IsTurnInTask(TaskBase task)
	{
		return !string.IsNullOrEmpty(task.TurnInNpc);
	}

	// Token: 0x06002742 RID: 10050 RVA: 0x000E982C File Offset: 0x000E7A2C
	public static bool IsTaskBaseOnQuestLine(QuestLine questLine, TaskBase task)
	{
		return StoryDataInterface.IsBeatTaskOnQuestLine(questLine, task as BeatTask) || StoryDataInterface.IsTaskOnQuestLine(questLine, task as Task);
	}

	// Token: 0x06002743 RID: 10051 RVA: 0x000E9858 File Offset: 0x000E7A58
	public static bool IsBeatTaskOnQuestLine(QuestLine questLine, BeatTask beatTask)
	{
		return !(null == questLine) && beatTask != null && beatTask.Line == questLine;
	}

	// Token: 0x06002744 RID: 10052 RVA: 0x000E9888 File Offset: 0x000E7A88
	public static bool IsTaskOnQuestLine(QuestLine questLine, Task task)
	{
		return !(null == questLine) && task != null && task.Line == questLine;
	}

	// Token: 0x06002745 RID: 10053 RVA: 0x000E98B8 File Offset: 0x000E7AB8
	public static QuestGiver FindQuestGiverForTask(TaskBase baseTask)
	{
		QuestLine questLine = StoryDataInterface.FindQuestLineForTask(baseTask);
		if (null != questLine)
		{
			return questLine.QuestGiver;
		}
		return null;
	}

	// Token: 0x06002746 RID: 10054 RVA: 0x000E98E0 File Offset: 0x000E7AE0
	public static List<QuestLine> GetQuestLinesForQuestGiver(QuestGiver questGiver)
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog == null || catalog.QuestLines == null || null == questGiver)
		{
			return null;
		}
		List<QuestLine> list = null;
		for (int i = 0; i < catalog.QuestLines.Count; i++)
		{
			if (catalog.QuestLines[i].QuestGiver.Id == questGiver.Id)
			{
				if (list == null)
				{
					list = new List<QuestLine>();
				}
				list.Add(catalog.QuestLines[i]);
			}
		}
		return list;
	}

	// Token: 0x06002747 RID: 10055 RVA: 0x000E997C File Offset: 0x000E7B7C
	public static DungeonModel GetDungeonForTask(TaskBase baseTask, QuestDifficulty.QuestDifficultyType difficulty)
	{
		return DungeonCatalog.Instance.GetModel(baseTask.GetDungeonIdForDifficulty(new QuestDifficulty.QuestDifficultyType?(difficulty)));
	}

	// Token: 0x06002748 RID: 10056 RVA: 0x000E9994 File Offset: 0x000E7B94
	public static QuestGiver FindQuestGiverData(GameObject obj)
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog == null || catalog.QuestGiverData == null || null == obj)
		{
			return null;
		}
		CharacterComponent component = obj.GetComponent<CharacterComponent>();
		if (null != component)
		{
			foreach (KeyValuePair<string, QuestGiver> keyValuePair in catalog.QuestGiverData)
			{
				QuestGiver value = keyValuePair.Value;
				QuestGiver.eType type = value.Type;
				if (type == QuestGiver.eType.Character)
				{
					if (null != component && string.Equals(component.Model.name, value.CharacterName))
					{
						return value;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06002749 RID: 10057 RVA: 0x000E9A90 File Offset: 0x000E7C90
	public static List<QuestLine> FindQuestLinesPointedTo(QuestGiver inputLinePointer)
	{
		QuestCatalogData catalog = StoryDataInterface.GetSparxQuestManager().Catalog;
		if (catalog == null || catalog.QuestLines == null || !catalog.HasLinePointers)
		{
			return null;
		}
		List<QuestLine> list = null;
		for (int i = 0; i < catalog.QuestLines.Count; i++)
		{
			QuestLine questLine = catalog.QuestLines[i];
			LinePointer linePointer = StoryDataInterface.FindLinePointer(questLine, inputLinePointer);
			if (linePointer != null)
			{
				if (list == null)
				{
					list = new List<QuestLine>();
				}
				list.Add(questLine);
			}
		}
		return list;
	}

	// Token: 0x0600274A RID: 10058 RVA: 0x000E9B18 File Offset: 0x000E7D18
	public static LinePointer FindLinePointer(QuestLine questLine, QuestGiver inputLinePointer)
	{
		if (questLine.LinePointers == null)
		{
			return null;
		}
		for (int i = 0; i < questLine.LinePointers.Count; i++)
		{
			LinePointer linePointer = questLine.LinePointers[i];
			if (string.Equals(linePointer.QuestGiverId, inputLinePointer.Id))
			{
				return linePointer;
			}
		}
		return null;
	}

	// Token: 0x0600274B RID: 10059 RVA: 0x000E9B74 File Offset: 0x000E7D74
	public static List<RedeemerItem> GetFirstQualifyingRewardsFor(string rewardTableName)
	{
		SparxRewardTableData rewardTable = StoryDataInterface.GetSparxQuestManager().RewardTable;
		return rewardTable.GetFirstQualifyingRewardsFor(rewardTableName);
	}

	// Token: 0x0600274C RID: 10060 RVA: 0x000E9B94 File Offset: 0x000E7D94
	private static EB.Sparx.QuestManager GetSparxQuestManager()
	{
		if (StoryDataInterface._questManager == null)
		{
			StoryDataInterface._questManager = Hub.Instance.GetManager<EB.Sparx.QuestManager>();
		}
		return StoryDataInterface._questManager;
	}

	// Token: 0x0400317A RID: 12666
	private static EB.Sparx.QuestManager _questManager;
}
