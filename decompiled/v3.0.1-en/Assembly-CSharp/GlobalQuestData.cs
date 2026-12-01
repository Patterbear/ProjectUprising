using System;
using EB;
using UnityEngine;

// Token: 0x020006F9 RID: 1785
[System.Serializable]
public class GlobalQuestData : ScriptableObject
{
	// Token: 0x17000738 RID: 1848
	// (get) Token: 0x060034FA RID: 13562 RVA: 0x00129E80 File Offset: 0x00128080
	public static GlobalQuestData Instance
	{
		get
		{
			if (GlobalQuestData._instance == null)
			{
				GlobalQuestData._instance = FusionLoader.Load<GlobalQuestData>("Bundles/DataModels/GlobalQuestData", eFileExtension.ASSET);
			}
			return GlobalQuestData._instance;
		}
	}

	// Token: 0x04003CF0 RID: 15600
	[Parameter("Current Quest Version", "Versioning")]
	public int currentQuestVersion;

	// Token: 0x04003CF1 RID: 15601
	[Parameter("Force Complete FTE Version", "Versioning")]
	public int forceCompleteFTEVersion;

	// Token: 0x04003CF2 RID: 15602
	[Parameter("Tut Complete", "Story Flow")]
	public QuestPrerequisite tutorialCompleteStep = new QuestPrerequisite();

	// Token: 0x04003CF3 RID: 15603
	public static GlobalQuestData _instance;
}
