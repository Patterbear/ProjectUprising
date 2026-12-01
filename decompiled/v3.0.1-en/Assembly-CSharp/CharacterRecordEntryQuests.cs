using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020005EF RID: 1519
public class CharacterRecordEntryQuests : ICharacterRecordEntry
{
	// Token: 0x06003049 RID: 12361 RVA: 0x00115B78 File Offset: 0x00113D78
	public void Initialize()
	{
		this.questDesignVersion = GlobalQuestData.Instance.currentQuestVersion;
	}

	// Token: 0x0600304A RID: 12362 RVA: 0x00115B8C File Offset: 0x00113D8C
	public void PrepareData()
	{
	}

	// Token: 0x0600304B RID: 12363 RVA: 0x00115B90 File Offset: 0x00113D90
	public void SaveUniqueData(Hashtable record)
	{
		record["QuestDataVersionEntry"] = 2;
		record["questDesignVersion"] = GlobalQuestData.Instance.currentQuestVersion;
		record["2DFVNumQuestsCompleted"] = this.allQuestsLog.Count;
		record["2DFVActiveQuestObjective"] = -1;
		if (this.allQuestsLog.Count == 0)
		{
			record["2DFVNumActiveQuestObjectivesCompleted"] = 0;
		}
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < this.allQuestsLog.Count; i++)
		{
			CharacterRecordEntryQuests.QuestRecord questRecord = this.allQuestsLog[i];
			if (questRecord == this.GetCurrentQuestRecord())
			{
				if (this.IsQuestComplete(questRecord.Guid))
				{
					record["2DFVNumActiveQuestObjectivesCompleted"] = 0;
				}
				else
				{
					List<QuestObjectiveModel> objectives = questRecord.Quest.questObjectives.objectives;
					int num = Mathf.Min(questRecord.CurrentObjectiveIndex, objectives.Count);
					record["2DFVNumActiveQuestObjectivesCompleted"] = num;
					record["2DFVNActiveQuest"] = questRecord.Guid;
					if (num >= 0 && num < objectives.Count)
					{
						record["2DFVActiveQuestObjective"] = objectives[num].GetUniqueIdentifier();
					}
					if (num > 0)
					{
						for (int j = 0; j < num; j++)
						{
							record[string.Format("{0}{1}", "2DFVQuestObjectiveCompleted", j)] = objectives[j].GetUniqueIdentifier();
						}
					}
				}
			}
			if (this.IsQuestComplete(questRecord.Guid))
			{
				record[string.Format("{0}{1}", "2DFVQuestCompleted", i)] = questRecord.Guid;
				hashtable[questRecord.Guid] = 1;
			}
			else
			{
				record[string.Format("{0}{1}", "2DFVQuestCompleted", i)] = -1;
			}
		}
		record["2DFVAllQuestsCompleted"] = hashtable;
	}

	// Token: 0x0600304C RID: 12364 RVA: 0x00115DC4 File Offset: 0x00113FC4
	public void LoadUniqueData(Hashtable record)
	{
		this.allQuestsLog.Clear();
		int num = Dot.Integer("QuestDataVersionEntry", record, -10000);
		int num2 = num;
		if (num2 != 1)
		{
			if (num2 != 2)
			{
				this.LoadUniqueDataVersion0(record);
			}
			else
			{
				this.LoadUniqueDataVersionCurrent(record);
			}
		}
		else
		{
			this.LoadUniqueDataVersion1(record);
		}
	}

	// Token: 0x0600304D RID: 12365 RVA: 0x00115E28 File Offset: 0x00114028
	public CharacterRecordEntryQuests.QuestRecord GetQuestFromLog(int quest)
	{
		if (quest >= 0 && quest < this.allQuestsLog.Count)
		{
			return this.allQuestsLog[quest];
		}
		return null;
	}

	// Token: 0x0600304E RID: 12366 RVA: 0x00115E5C File Offset: 0x0011405C
	public CharacterRecordEntryQuests.QuestRecord GetCurrentQuestRecord()
	{
		return this.GetQuestFromLog(0);
	}

	// Token: 0x0600304F RID: 12367 RVA: 0x00115E70 File Offset: 0x00114070
	public bool IsQuestComplete(int questID)
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		CharacterRecordEntryQuests.QuestRecord currentLog = this.GetCurrentQuestRecord();
		if (currentLog == null)
		{
			return false;
		}
		if (currentLog.IsQuest(questID))
		{
			return currentLog.CurrentObjectiveIndex >= currentLog.Quest.questObjectives.objectives.Count;
		}
		int num = ModelLoader.Instance.StoryQuestsOrdered.Get().FindIndex((int entry) => entry == currentLog.Guid);
		int num2 = ModelLoader.Instance.StoryQuestsOrdered.Get().FindIndex((int entry) => entry == questID);
		return num2 != -1 && num != -1 && num > num2;
	}

	// Token: 0x06003050 RID: 12368 RVA: 0x00115F48 File Offset: 0x00114148
	public QuestObjectiveModel ContinueToNextObjective(bool continueToNextQuestIfRequired)
	{
		CharacterRecordEntryQuests.QuestRecord currentQuestRecord = this.GetCurrentQuestRecord();
		if (currentQuestRecord == null || this.IsQuestComplete(currentQuestRecord.Guid))
		{
			return null;
		}
		currentQuestRecord.CurrentObjectiveIndex++;
		QuestObjectiveModel questObjective = currentQuestRecord.Quest.GetQuestObjective(currentQuestRecord.CurrentObjectiveIndex);
		if (null == questObjective && continueToNextQuestIfRequired && this.ContinueToNextQuest())
		{
			return this.ContinueToNextObjective(continueToNextQuestIfRequired);
		}
		return questObjective;
	}

	// Token: 0x06003051 RID: 12369 RVA: 0x00115FBC File Offset: 0x001141BC
	public bool ContinueToNextQuest()
	{
		CharacterRecordEntryQuests.QuestRecord currentQuestRecord = this.GetCurrentQuestRecord();
		QuestModel questModel;
		if (currentQuestRecord != null)
		{
			questModel = QuestCatalog.Instance.CalculateQuestFromGUID(currentQuestRecord.Quest.nextGuid);
		}
		else
		{
			questModel = this.CalculateFirstQuest();
		}
		if (null != questModel)
		{
			this.allQuestsLog.Insert(0, new CharacterRecordEntryQuests.QuestRecord(questModel));
			return true;
		}
		return false;
	}

	// Token: 0x06003052 RID: 12370 RVA: 0x0011601C File Offset: 0x0011421C
	private QuestModel CalculateFirstQuest()
	{
		return QuestCatalog.Instance.GetModel(ModelLoader.Instance.StoryQuestsOrdered.Get()[0]);
	}

	// Token: 0x06003053 RID: 12371 RVA: 0x00116048 File Offset: 0x00114248
	private void LoadUniqueDataVersionCurrent(Hashtable record)
	{
		int num = Dot.Integer("2DFVNumActiveQuestObjectivesCompleted", record, 0);
		if (num > 0)
		{
			int num2 = Dot.Integer("2DFVNActiveQuest", record, -1);
			if (num2 != -1)
			{
				QuestModel model = QuestCatalog.Instance.GetModel(num2);
				if (null != model)
				{
					List<int> list = new List<int>();
					for (int i = 0; i < num; i++)
					{
						int num3 = Dot.Integer(string.Format("{0}{1}", "2DFVQuestObjectiveCompleted", i), record, -1);
						if (num3 != -1)
						{
							list.Add(num3);
						}
					}
					List<QuestObjectiveModel> objectives = model.questObjectives.objectives;
					for (int j = objectives.Count - 1; j >= 0; j--)
					{
						if (list.Contains(objectives[j].GetUniqueIdentifier()))
						{
							this.allQuestsLog.Add(new CharacterRecordEntryQuests.QuestRecord(model, j));
							break;
						}
					}
				}
			}
		}
		List<int> list2 = new List<int>();
		int num4 = Dot.Integer("2DFVNumQuestsCompleted", record, -10000);
		if (num4 != -10000)
		{
			for (int k = 0; k < num4; k++)
			{
				int num5 = Dot.Integer(string.Format("{0}{1}", "2DFVQuestCompleted", k), record, -1);
				if (num5 != -1)
				{
					list2.Add(num5);
				}
			}
		}
		int num6 = (this.GetCurrentQuestRecord() == null) ? ModelLoader.Instance.StoryQuestsOrdered.Get().Count : this.GetCurrentQuestRecord().Quest.QuestIndex;
		for (int l = num6 - 1; l >= 0; l--)
		{
			int num7 = ModelLoader.Instance.StoryQuestsOrdered.Get()[l];
			if (this.GetCurrentQuestRecord() != null)
			{
				this.allQuestsLog.Add(new CharacterRecordEntryQuests.QuestRecord(num7, int.MaxValue));
			}
			else if (list2.Contains(num7))
			{
				QuestModel model2 = QuestCatalog.Instance.GetModel(num7);
				if (null != model2)
				{
					this.allQuestsLog.Add(new CharacterRecordEntryQuests.QuestRecord(model2, model2.questObjectives.objectives.Count - 1));
				}
			}
		}
		this.ContinueToNextObjective(true);
	}

	// Token: 0x06003054 RID: 12372 RVA: 0x0011628C File Offset: 0x0011448C
	private void LoadUniqueDataVersion1(Hashtable record)
	{
		bool flag = false;
		int count = ModelLoader.Instance.StoryQuestsOrdered.Get().Count;
		for (int i = count - 1; i >= 0; i--)
		{
			QuestModel model = QuestCatalog.Instance.GetModel(ModelLoader.Instance.StoryQuestsOrdered.Get()[i]);
			if (flag)
			{
				this.allQuestsLog.Add(new CharacterRecordEntryQuests.QuestRecord(model, model.questObjectives.objectives.Count));
			}
			else
			{
				string name = string.Format("{0}{1}", "1DFVQuestCompleted", model.questGuid);
				int num = Dot.Integer(name, record, -10000);
				if (num == 1)
				{
					this.allQuestsLog.Add(new CharacterRecordEntryQuests.QuestRecord(model, model.questObjectives.objectives.Count - 1));
					flag = true;
				}
				else
				{
					List<QuestObjectiveModel> objectives = model.questObjectives.objectives;
					for (int j = objectives.Count - 1; j >= 0; j--)
					{
						string name2 = string.Format("{0}{1}", "1DFVQuestObjectiveCompleted", objectives[j].GetUniqueIdentifier());
						int num2 = Dot.Integer(name2, record, -10000);
						if (num2 == 1)
						{
							this.allQuestsLog.Add(new CharacterRecordEntryQuests.QuestRecord(model, j));
							flag = true;
							break;
						}
					}
				}
			}
		}
		this.ContinueToNextObjective(true);
	}

	// Token: 0x06003055 RID: 12373 RVA: 0x001163F8 File Offset: 0x001145F8
	private void LoadUniqueDataVersion0(Hashtable record)
	{
		bool flag = false;
		int count = ModelLoader.Instance.StoryQuestsOrdered.Get().Count;
		for (int i = count - 1; i >= 0; i--)
		{
			QuestModel model = QuestCatalog.Instance.GetModel(ModelLoader.Instance.StoryQuestsOrdered.Get()[i]);
			if (flag)
			{
				this.allQuestsLog.Add(new CharacterRecordEntryQuests.QuestRecord(model, model.questObjectives.objectives.Count));
			}
			else
			{
				int num = Dot.Integer("QuestLogCurrentObjectiveEntry_" + model.questGuid, record, -10000);
				if (num != -10000)
				{
					num = Mathf.Clamp(num, 0, model.questObjectives.objectives.Count);
					this.allQuestsLog.Add(new CharacterRecordEntryQuests.QuestRecord(model, num));
					flag = true;
				}
			}
		}
	}

	// Token: 0x04003906 RID: 14598
	private const string _questDataVersionEntry = "QuestDataVersionEntry";

	// Token: 0x04003907 RID: 14599
	private const int _currentQuestDataVersion = 2;

	// Token: 0x04003908 RID: 14600
	private const string _DFVQuestCompleted = "DFVQuestCompleted";

	// Token: 0x04003909 RID: 14601
	private const string _DFVQuestObjectiveCompleted = "DFVQuestObjectiveCompleted";

	// Token: 0x0400390A RID: 14602
	private const string _DFVNumQuestsCompleted = "DFVNumQuestsCompleted";

	// Token: 0x0400390B RID: 14603
	private const string _DFVNumActiveQuestObjectivesCompleted = "DFVNumActiveQuestObjectivesCompleted";

	// Token: 0x0400390C RID: 14604
	private const string _DFVActiveQuest = "DFVNActiveQuest";

	// Token: 0x0400390D RID: 14605
	private const string _DFVActiveQuestObjective = "DFVActiveQuestObjective";

	// Token: 0x0400390E RID: 14606
	private const string _DFVAllQuestsCompleted = "DFVAllQuestsCompleted";

	// Token: 0x0400390F RID: 14607
	private const string _CurrentDataFormatVersionNumQuestsCompleted = "2DFVNumQuestsCompleted";

	// Token: 0x04003910 RID: 14608
	private const string _CurrentDataFormatVersionActiveQuest = "2DFVNActiveQuest";

	// Token: 0x04003911 RID: 14609
	private const string _CurrentDataFormatVersionActiveQuestObjective = "2DFVActiveQuestObjective";

	// Token: 0x04003912 RID: 14610
	private const string _CurrentDataFormatVersionNumActiveQuestObjectivesCompleted = "2DFVNumActiveQuestObjectivesCompleted";

	// Token: 0x04003913 RID: 14611
	private const string _CurrentDataFormatVersionQuestCompleted = "2DFVQuestCompleted";

	// Token: 0x04003914 RID: 14612
	private const string _CurrentDataFormatVersionQuestObjectiveCompleted = "2DFVQuestObjectiveCompleted";

	// Token: 0x04003915 RID: 14613
	private const string _CurrentDataFormatVersionAllQuestsCompleted = "2DFVAllQuestsCompleted";

	// Token: 0x04003916 RID: 14614
	private const string _1DataFormatVersionQuestCompleted = "1DFVQuestCompleted";

	// Token: 0x04003917 RID: 14615
	private const string _1DataFormatVersionQuestObjectiveCompleted = "1DFVQuestObjectiveCompleted";

	// Token: 0x04003918 RID: 14616
	private const string _questLogCurrentObjectiveEntry = "QuestLogCurrentObjectiveEntry_";

	// Token: 0x04003919 RID: 14617
	private const int NotFound = -10000;

	// Token: 0x0400391A RID: 14618
	private const int QuestNotFound = -1;

	// Token: 0x0400391B RID: 14619
	private const int QuestObjectiveNotFound = -1;

	// Token: 0x0400391C RID: 14620
	public List<CharacterRecordEntryQuests.QuestRecord> allQuestsLog = new List<CharacterRecordEntryQuests.QuestRecord>();

	// Token: 0x0400391D RID: 14621
	public int questDesignVersion;

	// Token: 0x020005F0 RID: 1520
	public class QuestRecord
	{
		// Token: 0x06003056 RID: 12374 RVA: 0x001164D4 File Offset: 0x001146D4
		public QuestRecord(QuestModel model, int currentObjectiveIndex)
		{
			this.theQuest = model;
			this.questGuid = model.GetId();
			this.currentObjectiveIndex = currentObjectiveIndex;
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x00116510 File Offset: 0x00114710
		public QuestRecord(QuestModel model)
		{
			this.theQuest = model;
			this.questGuid = model.GetId();
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x0011653C File Offset: 0x0011473C
		public QuestRecord(int questGuid, int currentObjectiveIndex)
		{
			this.questGuid = questGuid;
			this.currentObjectiveIndex = currentObjectiveIndex;
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x0011656C File Offset: 0x0011476C
		public QuestRecord()
		{
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x00116584 File Offset: 0x00114784
		public QuestModel Quest
		{
			get
			{
				if (null == this.theQuest)
				{
					this.theQuest = QuestCatalog.Instance.GetModel(this.questGuid);
				}
				return this.theQuest;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x001165B4 File Offset: 0x001147B4
		public int Guid
		{
			get
			{
				return this.questGuid;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x001165BC File Offset: 0x001147BC
		// (set) Token: 0x0600305D RID: 12381 RVA: 0x001165C4 File Offset: 0x001147C4
		public int CurrentObjectiveIndex
		{
			get
			{
				return this.currentObjectiveIndex;
			}
			set
			{
				this.currentObjectiveIndex = value;
			}
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x001165D0 File Offset: 0x001147D0
		public bool IsQuest(string guidString)
		{
			if (!string.IsNullOrEmpty(guidString))
			{
				Guid guid = new Guid(guidString);
				return this.IsQuest(guid.GetHashCode());
			}
			return false;
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x00116600 File Offset: 0x00114800
		public bool IsQuest(int guid)
		{
			return this.questGuid == guid;
		}

		// Token: 0x0400391E RID: 14622
		private QuestModel theQuest;

		// Token: 0x0400391F RID: 14623
		private int currentObjectiveIndex = -1;

		// Token: 0x04003920 RID: 14624
		private int questGuid = -1;
	}
}
