using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006FD RID: 1789
[Serializable]
public class QuestModel : BaseDataModel
{
	// Token: 0x1700073C RID: 1852
	// (get) Token: 0x0600350B RID: 13579 RVA: 0x0012A158 File Offset: 0x00128358
	public int QuestIndex
	{
		get
		{
			return ModelLoader.Instance.StoryQuestsOrdered.Get().FindIndex((int entry) => entry == this.GetId());
		}
	}

	// Token: 0x0600350C RID: 13580 RVA: 0x0012A188 File Offset: 0x00128388
	public override void CreateId()
	{
		Guid a;
		do
		{
			a = Guid.NewGuid();
		}
		while (!(a != Guid.Empty));
		this.questGuid = a.ToString();
		if (this.questObjectives != null)
		{
			this.questObjectives.RegenerateIds();
		}
	}

	// Token: 0x0600350D RID: 13581 RVA: 0x0012A1E0 File Offset: 0x001283E0
	public override void SetId(int id)
	{
		throw new Exception("SetID is not supported in QuestModel at the moment!");
	}

	// Token: 0x0600350E RID: 13582 RVA: 0x0012A1EC File Offset: 0x001283EC
	public override int GetId()
	{
		Guid guid = new Guid(this.questGuid);
		return guid.GetHashCode();
	}

	// Token: 0x0600350F RID: 13583 RVA: 0x0012A210 File Offset: 0x00128410
	public override string GetName()
	{
		return this.questName;
	}

	// Token: 0x06003510 RID: 13584 RVA: 0x0012A218 File Offset: 0x00128418
	public override void SetName(string newName)
	{
		if (this.questName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.questName = newName;
	}

	// Token: 0x06003511 RID: 13585 RVA: 0x0012A238 File Offset: 0x00128438
	public QuestObjectiveModel GetQuestObjective(int objectiveRequired)
	{
		int num = 0;
		if (objectiveRequired - num < this.questObjectives.objectives.Count)
		{
			return this.questObjectives.objectives[objectiveRequired - num];
		}
		return null;
	}

	// Token: 0x06003512 RID: 13586 RVA: 0x0012A274 File Offset: 0x00128474
	public QuestObjectiveModel GetQuestObjectiveByUniqueIdentifier(int objectiveUniqueIdentifier)
	{
		QuestObjectiveModel result = null;
		for (int i = 0; i < this.questObjectives.objectives.Count; i++)
		{
			if (this.questObjectives.objectives[i].GetUniqueIdentifier() == objectiveUniqueIdentifier)
			{
				result = this.questObjectives.objectives[i];
				break;
			}
		}
		return result;
	}

	// Token: 0x06003513 RID: 13587 RVA: 0x0012A2D8 File Offset: 0x001284D8
	public QuestObjectiveModel GetQuestObjectiveByName(string name)
	{
		QuestObjectiveModel result = null;
		for (int i = 0; i < this.questObjectives.objectives.Count; i++)
		{
			if (this.questObjectives.objectives[i].objectiveName == name)
			{
				result = this.questObjectives.objectives[i];
				break;
			}
		}
		return result;
	}

	// Token: 0x06003514 RID: 13588 RVA: 0x0012A344 File Offset: 0x00128544
	public int GetQuestObjectiveIndex(QuestObjectiveModel questObjective)
	{
		if (null != questObjective)
		{
			int num = 0;
			if (null != this.questObjectives)
			{
				int objectiveIndex = this.questObjectives.GetObjectiveIndex(questObjective);
				if (QuestObjectiveSetModel.QuestObjectiveInvalidIndex != objectiveIndex)
				{
					return num + objectiveIndex;
				}
				num += this.questObjectives.objectives.Count;
			}
		}
		return QuestObjectiveSetModel.QuestObjectiveInvalidIndex;
	}

	// Token: 0x06003515 RID: 13589 RVA: 0x0012A3A4 File Offset: 0x001285A4
	public int GetQuestObjectiveIndex(int questObjectiveID)
	{
		if (questObjectiveID != -1)
		{
			int num = 0;
			if (null != this.questObjectives)
			{
				int objectiveIndex = this.questObjectives.GetObjectiveIndex(questObjectiveID);
				if (QuestObjectiveSetModel.QuestObjectiveInvalidIndex != objectiveIndex)
				{
					return num + objectiveIndex;
				}
				num += this.questObjectives.objectives.Count;
			}
		}
		return QuestObjectiveSetModel.QuestObjectiveInvalidIndex;
	}

	// Token: 0x06003516 RID: 13590 RVA: 0x0012A400 File Offset: 0x00128600
	public bool DoesQuestContainObjective(QuestObjectiveModel questObjective)
	{
		return QuestObjectiveSetModel.QuestObjectiveInvalidIndex != this.GetQuestObjectiveIndex(questObjective);
	}

	// Token: 0x06003517 RID: 13591 RVA: 0x0012A414 File Offset: 0x00128614
	public bool DoesQuestContainObjective(int objectiveUniqueIdentifier)
	{
		return this.GetQuestObjectiveByUniqueIdentifier(objectiveUniqueIdentifier) != null;
	}

	// Token: 0x06003518 RID: 13592 RVA: 0x0012A424 File Offset: 0x00128624
	public int CalculateNumQuestObjectives(bool includeSubObjectives)
	{
		if (includeSubObjectives)
		{
			Debug.LogError("QuestModel.CalculateNumQuestObjectives() includeSubObjectives cannot be true");
			return 0;
		}
		int num = 0;
		if (null != this.questObjectives)
		{
			num += this.questObjectives.objectives.Count;
		}
		return num;
	}

	// Token: 0x06003519 RID: 13593 RVA: 0x0012A46C File Offset: 0x0012866C
	public List<QuestObjectiveModel> GetAllObjectives(bool includeSubObjectives)
	{
		List<QuestObjectiveModel> result = new List<QuestObjectiveModel>();
		if (null != this.questObjectives)
		{
			this.questObjectives.GetAllObjectives(includeSubObjectives, ref result);
		}
		return result;
	}

	// Token: 0x0600351A RID: 13594 RVA: 0x0012A4A0 File Offset: 0x001286A0
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		List<QuestObjectiveModel> allObjectives = this.GetAllObjectives(true);
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < allObjectives.Count; i++)
		{
			QuestObjectiveModel questObjectiveModel = allObjectives[i];
			if (null != questObjectiveModel)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["id"] = questObjectiveModel.id;
				hashtable["objectiveName"] = questObjectiveModel.objectiveName;
				arrayList.Add(hashtable);
			}
		}
		serverData["objectives"] = arrayList;
		serverData["questGuid_Integer"] = this.GetId();
		serverData["preReqGuid_Integer"] = this.GetPrereqId();
		serverData["nextGuid_Integer"] = this.GetNextId();
		return serverData;
	}

	// Token: 0x0600351B RID: 13595 RVA: 0x0012A57C File Offset: 0x0012877C
	private int GetPrereqId()
	{
		int result;
		if (string.IsNullOrEmpty(this.preReqGuid))
		{
			result = -1;
		}
		else
		{
			Guid guid = new Guid(this.preReqGuid);
			result = guid.GetHashCode();
		}
		return result;
	}

	// Token: 0x0600351C RID: 13596 RVA: 0x0012A5B4 File Offset: 0x001287B4
	private int GetNextId()
	{
		int result;
		if (string.IsNullOrEmpty(this.nextGuid))
		{
			result = -1;
		}
		else
		{
			Guid guid = new Guid(this.nextGuid);
			result = guid.GetHashCode();
		}
		return result;
	}

	// Token: 0x04003CFF RID: 15615
	public const int InvalidID = -1;

	// Token: 0x04003D00 RID: 15616
	[ServerData]
	public string questDisplayName = "QuestDisplayName";

	// Token: 0x04003D01 RID: 15617
	[ServerData]
	public string questName = "Quest";

	// Token: 0x04003D02 RID: 15618
	[ServerData]
	public string questGuid = string.Empty;

	// Token: 0x04003D03 RID: 15619
	[ServerData]
	public string preReqGuid = string.Empty;

	// Token: 0x04003D04 RID: 15620
	[ServerData]
	public string nextGuid = string.Empty;

	// Token: 0x04003D05 RID: 15621
	public static string DefaultQuestLine = "Story";

	// Token: 0x04003D06 RID: 15622
	public string questLine = QuestModel.DefaultQuestLine;

	// Token: 0x04003D07 RID: 15623
	public QuestObjectiveSetModel questObjectives;

	// Token: 0x04003D08 RID: 15624
	public int xPReward;

	// Token: 0x04003D09 RID: 15625
	public int softcurrencyReward;

	// Token: 0x04003D0A RID: 15626
	public string filename = string.Empty;

	// Token: 0x04003D0B RID: 15627
	public bool debugToolsFoldout;

	// Token: 0x04003D0C RID: 15628
	public DungeonModel dungeonToMarkComplete;
}
