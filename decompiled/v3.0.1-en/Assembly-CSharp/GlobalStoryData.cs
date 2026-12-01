using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020006FA RID: 1786
[System.Serializable]
public class GlobalStoryData : ScriptableObject
{
	// Token: 0x17000739 RID: 1849
	// (get) Token: 0x060034FC RID: 13564 RVA: 0x00129F00 File Offset: 0x00128100
	public static GlobalStoryData Instance
	{
		get
		{
			if (GlobalStoryData._instance == null)
			{
				GlobalStoryData._instance = Assets.Load<GlobalStoryData>("Bundles/DataModels/GlobalStoryData");
			}
			return GlobalStoryData._instance;
		}
	}

	// Token: 0x1700073A RID: 1850
	// (get) Token: 0x060034FD RID: 13565 RVA: 0x00129F34 File Offset: 0x00128134
	public static bool Exists
	{
		get
		{
			return GlobalStoryData._instance != null;
		}
	}

	// Token: 0x060034FE RID: 13566 RVA: 0x00129F44 File Offset: 0x00128144
	public ResourcesReference GetUIForQuestGiver(QuestGiver.eType theType)
	{
		GlobalStoryData.QuestGiverUI questGiverUI = this.questLineSelectionUIs.Find((GlobalStoryData.QuestGiverUI ui) => ui.type == theType);
		if (questGiverUI != null)
		{
			return questGiverUI.UIResource;
		}
		return null;
	}

	// Token: 0x04003CF4 RID: 15604
	public List<GlobalStoryData.QuestGiverUI> questLineSelectionUIs = new List<GlobalStoryData.QuestGiverUI>();

	// Token: 0x04003CF5 RID: 15605
	[Parameter("Story Quest Log UI", "")]
	public ResourcesReference questLogUI = new ResourcesReference();

	// Token: 0x04003CF6 RID: 15606
	[Parameter("Story Mission Details UI", "")]
	public ResourcesReference missionDetailsUI = new ResourcesReference();

	// Token: 0x04003CF7 RID: 15607
	[Parameter("Story Mission Details Is Popup", "")]
	public bool missionDetailsIsPopUp;

	// Token: 0x04003CF8 RID: 15608
	[Parameter("Story Task Briefing UI", "")]
	public ResourcesReference taskBriefingUI = new ResourcesReference();

	// Token: 0x04003CF9 RID: 15609
	[Parameter("Story Quest Rewards UI", "")]
	public ResourcesReference rewardsUI = new ResourcesReference();

	// Token: 0x04003CFA RID: 15610
	[Parameter("Story Dungeon Difficulty Selection UI", "")]
	public ResourcesReference dungeonDifficultySelectionUI = new ResourcesReference();

	// Token: 0x04003CFB RID: 15611
	public static GlobalStoryData _instance;

	// Token: 0x020006FB RID: 1787
	[System.Serializable]
	public class QuestGiverUI
	{
		// Token: 0x04003CFC RID: 15612
		public QuestGiver.eType type;

		// Token: 0x04003CFD RID: 15613
		public ResourcesReference UIResource;
	}
}
