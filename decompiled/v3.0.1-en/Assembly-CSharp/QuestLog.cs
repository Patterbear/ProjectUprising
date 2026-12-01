using System;
using UnityEngine;

// Token: 0x02000483 RID: 1155
public class QuestLog
{
	// Token: 0x0600251F RID: 9503 RVA: 0x000E0244 File Offset: 0x000DE444
	public static bool IsQuestComplete(string guidString)
	{
		if (!string.IsNullOrEmpty(guidString))
		{
			Guid guid = new Guid(guidString);
			return QuestLog.IsQuestComplete(guid.GetHashCode());
		}
		return false;
	}

	// Token: 0x06002520 RID: 9504 RVA: 0x000E0274 File Offset: 0x000DE474
	public static bool IsQuestComplete(int questID)
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		return currentCharacterRecord != null && currentCharacterRecord.QuestsRecord.IsQuestComplete(questID);
	}

	// Token: 0x06002521 RID: 9505 RVA: 0x000E02A8 File Offset: 0x000DE4A8
	public static bool IsQuestObjectiveComplete(string questGUID, int questObjectiveIndex)
	{
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		if (currentCharacterRecord == null || questObjectiveIndex == -1)
		{
			return false;
		}
		if (QuestLog.IsQuestComplete(questGUID))
		{
			return true;
		}
		CharacterRecordEntryQuests.QuestRecord currentQuestRecord = QuestLog.GetCurrentQuestRecord();
		return currentQuestRecord != null && currentQuestRecord.IsQuest(questGUID) && currentQuestRecord.CurrentObjectiveIndex > questObjectiveIndex;
	}

	// Token: 0x06002522 RID: 9506 RVA: 0x000E02FC File Offset: 0x000DE4FC
	public static bool IsQuestObjectiveComplete(int questID, int questObjectiveID)
	{
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		if (currentCharacterRecord == null || questID == -1 || questObjectiveID == -1)
		{
			return false;
		}
		if (QuestLog.IsQuestComplete(questID))
		{
			return true;
		}
		CharacterRecordEntryQuests.QuestRecord currentQuestRecord = QuestLog.GetCurrentQuestRecord();
		if (currentQuestRecord != null && currentQuestRecord.IsQuest(questID))
		{
			int questObjectiveIndex = currentQuestRecord.Quest.GetQuestObjectiveIndex(questObjectiveID);
			if (QuestObjectiveSetModel.QuestObjectiveInvalidIndex != questObjectiveIndex)
			{
				return currentQuestRecord.CurrentObjectiveIndex > questObjectiveIndex;
			}
		}
		return false;
	}

	// Token: 0x06002523 RID: 9507 RVA: 0x000E0370 File Offset: 0x000DE570
	public static bool IsCurrentObjective(int objectiveGUID)
	{
		QuestObjectiveModel currentQuestObjective = QuestLog.GetCurrentQuestObjective();
		return null != currentQuestObjective && currentQuestObjective.GetUniqueIdentifier() == objectiveGUID;
	}

	// Token: 0x06002524 RID: 9508 RVA: 0x000E039C File Offset: 0x000DE59C
	public static CharacterRecordEntryQuests.QuestRecord GetCurrentQuestRecord()
	{
		return QuestLog.GetQuestFromLog(0);
	}

	// Token: 0x06002525 RID: 9509 RVA: 0x000E03A4 File Offset: 0x000DE5A4
	public static QuestObjectiveModel GetCurrentQuestObjective()
	{
		CharacterRecordEntryQuests.QuestRecord currentQuestRecord = QuestLog.GetCurrentQuestRecord();
		if (currentQuestRecord != null)
		{
			int objectiveRequired = Mathf.Min(currentQuestRecord.Quest.questObjectives.objectives.Count - 1, currentQuestRecord.CurrentObjectiveIndex);
			return currentQuestRecord.Quest.GetQuestObjective(objectiveRequired);
		}
		return null;
	}

	// Token: 0x06002526 RID: 9510 RVA: 0x000E03F0 File Offset: 0x000DE5F0
	public static CharacterRecordEntryQuests.QuestRecord GetQuestFromLog(int quest)
	{
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		if (currentCharacterRecord == null)
		{
			return null;
		}
		return currentCharacterRecord.QuestsRecord.GetQuestFromLog(quest);
	}

	// Token: 0x06002527 RID: 9511 RVA: 0x000E0418 File Offset: 0x000DE618
	public static CharacterRecord GetCurrentCharacterRecord()
	{
		return CharacterManager.Instance.CurrentCharacter;
	}
}
