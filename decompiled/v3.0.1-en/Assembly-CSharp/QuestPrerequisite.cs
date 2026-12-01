using System;

// Token: 0x020005D4 RID: 1492
[Serializable]
public class QuestPrerequisite
{
	// Token: 0x06002F44 RID: 12100 RVA: 0x00110DE0 File Offset: 0x0010EFE0
	public bool HasBeenSet()
	{
		return -1 != this.prerequisiteQuestID;
	}

	// Token: 0x06002F45 RID: 12101 RVA: 0x00110DF0 File Offset: 0x0010EFF0
	public bool IsQuestObjectiveConditionSatisfied()
	{
		string empty = string.Empty;
		bool result = this.IsQuestObjectiveConditionSatisfied(ref empty);
		if (!string.IsNullOrEmpty(empty))
		{
			throw new Exception(empty);
		}
		return result;
	}

	// Token: 0x06002F46 RID: 12102 RVA: 0x00110E20 File Offset: 0x0010F020
	public bool IsQuestObjectiveConditionSatisfied(ref string error)
	{
		return QuestPrerequisite.IsQuestObjectiveConditionSatisfied(this.prerequisiteQuestID, this.prerequisiteQuestObjectiveID, ref error);
	}

	// Token: 0x06002F47 RID: 12103 RVA: 0x00110E34 File Offset: 0x0010F034
	public static bool IsQuestObjectiveConditionSatisfied(int questUniqueID, int questObjectiveUniqueID, ref string error)
	{
		if (questUniqueID == -1)
		{
			return true;
		}
		if (questObjectiveUniqueID == -1)
		{
			return QuestLog.IsQuestComplete(questUniqueID);
		}
		return QuestLog.IsQuestObjectiveComplete(questUniqueID, questObjectiveUniqueID);
	}

	// Token: 0x0400384D RID: 14413
	public int prerequisiteQuestID = -1;

	// Token: 0x0400384E RID: 14414
	public int prerequisiteQuestObjectiveID = -1;
}
