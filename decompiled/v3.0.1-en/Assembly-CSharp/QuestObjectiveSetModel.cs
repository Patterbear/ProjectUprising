using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000702 RID: 1794
[Serializable]
public class QuestObjectiveSetModel : ScriptableObject
{
	// Token: 0x0600352F RID: 13615 RVA: 0x0012A910 File Offset: 0x00128B10
	public int GetObjectiveIndex(QuestObjectiveModel objective)
	{
		if (null != objective)
		{
			for (int i = 0; i < this.objectives.Count; i++)
			{
				if (objective == this.objectives[i] || (null != this.objectives[i].subObjectives && QuestObjectiveSetModel.QuestObjectiveInvalidIndex != this.objectives[i].subObjectives.GetObjectiveIndex(objective)))
				{
					return i;
				}
			}
		}
		return QuestObjectiveSetModel.QuestObjectiveInvalidIndex;
	}

	// Token: 0x06003530 RID: 13616 RVA: 0x0012A9A0 File Offset: 0x00128BA0
	public int GetObjectiveIndex(int objectiveID)
	{
		if (objectiveID != -1)
		{
			for (int i = 0; i < this.objectives.Count; i++)
			{
				if (objectiveID == this.objectives[i].GetUniqueIdentifier() || (null != this.objectives[i].subObjectives && QuestObjectiveSetModel.QuestObjectiveInvalidIndex != this.objectives[i].subObjectives.GetObjectiveIndex(objectiveID)))
				{
					return i;
				}
			}
		}
		return QuestObjectiveSetModel.QuestObjectiveInvalidIndex;
	}

	// Token: 0x06003531 RID: 13617 RVA: 0x0012AA2C File Offset: 0x00128C2C
	public void GetAllObjectives(bool includeSubObjectives, ref List<QuestObjectiveModel> outObjectives)
	{
		for (int i = 0; i < this.objectives.Count; i++)
		{
			outObjectives.Add(this.objectives[i]);
			if (includeSubObjectives && null != this.objectives[i].subObjectives)
			{
				this.objectives[i].subObjectives.GetAllObjectives(includeSubObjectives, ref outObjectives);
			}
		}
	}

	// Token: 0x06003532 RID: 13618 RVA: 0x0012AAA4 File Offset: 0x00128CA4
	public void RegenerateIds()
	{
		foreach (QuestObjectiveModel questObjectiveModel in this.objectives)
		{
			questObjectiveModel.GenerateId();
		}
	}

	// Token: 0x04003D3D RID: 15677
	public static int QuestObjectiveInvalidIndex = -1;

	// Token: 0x04003D3E RID: 15678
	public bool isExpanded;

	// Token: 0x04003D3F RID: 15679
	public QuestObjectiveSetModel.eCompletionOrder objectiveCompletionOrder;

	// Token: 0x04003D40 RID: 15680
	public List<QuestObjectiveModel> objectives = new List<QuestObjectiveModel>();

	// Token: 0x02000703 RID: 1795
	public enum eCompletionOrder
	{
		// Token: 0x04003D42 RID: 15682
		linear,
		// Token: 0x04003D43 RID: 15683
		concurrent
	}
}
