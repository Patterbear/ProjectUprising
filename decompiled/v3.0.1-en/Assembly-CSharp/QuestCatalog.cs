using System;
using System.Collections.Generic;

// Token: 0x020006FC RID: 1788
public class QuestCatalog : ModelCatalog<QuestModel>
{
	// Token: 0x1700073B RID: 1851
	// (get) Token: 0x06003501 RID: 13569 RVA: 0x00129F94 File Offset: 0x00128194
	public static QuestCatalog Instance
	{
		get
		{
			if (QuestCatalog.sInstance == null)
			{
				QuestCatalog.sInstance = new QuestCatalog();
			}
			return QuestCatalog.sInstance;
		}
	}

	// Token: 0x06003502 RID: 13570 RVA: 0x00129FB0 File Offset: 0x001281B0
	public static string GetDefaultQuestAssetPath()
	{
		return ModelCatalog<QuestModel>.GetDefaultAssetPath() + "Quests";
	}

	// Token: 0x06003503 RID: 13571 RVA: 0x00129FC4 File Offset: 0x001281C4
	public override string GetAssetPath()
	{
		return QuestCatalog.GetDefaultQuestAssetPath();
	}

	// Token: 0x06003504 RID: 13572 RVA: 0x00129FCC File Offset: 0x001281CC
	public QuestModel CalculateQuestFromGUID(string questGuid)
	{
		if (!string.IsNullOrEmpty(questGuid))
		{
			Guid guid = new Guid(questGuid);
			return base.GetModel(guid.GetHashCode());
		}
		return null;
	}

	// Token: 0x06003505 RID: 13573 RVA: 0x00129FFC File Offset: 0x001281FC
	public override List<QuestModel> LoadAndGetAllModels()
	{
		List<QuestModel> result = base.LoadAndGetAllModels();
		this.OrderQuests(ref result);
		return result;
	}

	// Token: 0x06003506 RID: 13574 RVA: 0x0012A01C File Offset: 0x0012821C
	public QuestModel CalculatePreReqQuest(QuestModel quest)
	{
		if (!quest)
		{
			return null;
		}
		return this.CalculateQuestFromGUID(quest.preReqGuid);
	}

	// Token: 0x06003507 RID: 13575 RVA: 0x0012A038 File Offset: 0x00128238
	private void OrderQuests(ref List<QuestModel> allModels)
	{
		int num = 0;
		int num2 = this.CalculateNextQuestIndex(allModels, null);
		while (num2 >= 0 && num2 < allModels.Count)
		{
			QuestModel value = allModels[num];
			allModels[num] = allModels[num2];
			allModels[num2] = value;
			num2 = this.CalculateNextQuestIndex(allModels, allModels[num]);
			num++;
		}
	}

	// Token: 0x06003508 RID: 13576 RVA: 0x0012A0A4 File Offset: 0x001282A4
	private int CalculateNextQuestIndex(List<QuestModel> allQuests, QuestModel quest)
	{
		string questGuid = (!(null == quest)) ? quest.questGuid : string.Empty;
		return allQuests.FindIndex((QuestModel model) => questGuid.Equals(model.preReqGuid));
	}

	// Token: 0x04003CFE RID: 15614
	private static QuestCatalog sInstance;
}
