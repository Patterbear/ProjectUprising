using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A4F RID: 2639
public class QuestLineSelectionHUDLogic : FusionScreenUI
{
	// Token: 0x17000CFD RID: 3325
	// (get) Token: 0x06005043 RID: 20547 RVA: 0x0019C2D0 File Offset: 0x0019A4D0
	// (set) Token: 0x06005044 RID: 20548 RVA: 0x0019C2D8 File Offset: 0x0019A4D8
	public ResourcesReference QuestLineSelectUI
	{
		get
		{
			return this._questLineSelectUI;
		}
		set
		{
			this._questLineSelectUI = value;
		}
	}

	// Token: 0x17000CFE RID: 3326
	// (get) Token: 0x06005045 RID: 20549 RVA: 0x0019C2E4 File Offset: 0x0019A4E4
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CFF RID: 3327
	// (get) Token: 0x06005046 RID: 20550 RVA: 0x0019C2E8 File Offset: 0x0019A4E8
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06005047 RID: 20551 RVA: 0x0019C2EC File Offset: 0x0019A4EC
	public static void ShowLineSelectionHUD(QuestGiver questGiverData, List<QuestLine> displayableQuestLines)
	{
		NGUITools.SetActive(QuestLineSelectionHUDLogic.LineSelectionHUDLogic(questGiverData.Type).gameObject, true);
		QuestLineSelectionHUDLogic.LineSelectionHUDLogic(questGiverData.Type).Setup(questGiverData, displayableQuestLines);
	}

	// Token: 0x06005048 RID: 20552 RVA: 0x0019C324 File Offset: 0x0019A524
	public void Awake()
	{
	}

	// Token: 0x06005049 RID: 20553 RVA: 0x0019C328 File Offset: 0x0019A528
	private static QuestLineSelectionHUDLogic LineSelectionHUDLogic(QuestGiver.eType theType)
	{
		QuestLineSelectionHUDLogic.CreateQuestLineSelectionHUD(theType);
		return QuestLineSelectionHUDLogic._questLineSelectionHud[theType];
	}

	// Token: 0x0600504A RID: 20554 RVA: 0x0019C33C File Offset: 0x0019A53C
	public void ShowStoryQuests()
	{
		this.ShowQuestLineType(QuestLine.eType.Main);
	}

	// Token: 0x0600504B RID: 20555 RVA: 0x0019C348 File Offset: 0x0019A548
	public void ShowSideQuests()
	{
		this.ShowQuestLineType(QuestLine.eType.Side);
	}

	// Token: 0x0600504C RID: 20556 RVA: 0x0019C354 File Offset: 0x0019A554
	public void ShowEventQuests()
	{
		this.ShowQuestLineType(QuestLine.eType.Event);
	}

	// Token: 0x0600504D RID: 20557 RVA: 0x0019C360 File Offset: 0x0019A560
	public void ShowOpportunityQuests()
	{
		this.ShowQuestLineType(QuestLine.eType.Opportunity);
	}

	// Token: 0x0600504E RID: 20558 RVA: 0x0019C36C File Offset: 0x0019A56C
	private void Setup(QuestGiver questGiver, List<QuestLine> availableQuestLines)
	{
		this._questGiver = questGiver;
		this._questLines = new Dictionary<QuestLine.eType, List<QuestLine>>();
		this._availableQuestCount = new Dictionary<QuestLine.eType, int>();
		this._allStoryQuestsCompleted = true;
		QuestLine questLine = null;
		foreach (QuestLine questLine2 in availableQuestLines)
		{
			QuestLine.eType eType = questLine2.Type;
			if (eType == QuestLine.eType.Daily || eType == QuestLine.eType.Battle)
			{
				eType = QuestLine.eType.Side;
			}
			if (!this._questLines.ContainsKey(eType))
			{
				this._questLines[eType] = new List<QuestLine>();
				this._availableQuestCount[eType] = 0;
			}
			this._questLines[eType].Add(questLine2);
			switch (StoryQuestProgressHUDLogic.DungeonStatus.CalculateDungeonQuestStatus(questLine2))
			{
			case StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.LOCKED:
				if (eType == QuestLine.eType.Main)
				{
					this._allStoryQuestsCompleted = false;
				}
				break;
			case StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.AVAILABLE:
			{
				if (questLine == null)
				{
					questLine = questLine2;
				}
				if (eType == QuestLine.eType.Main)
				{
					this._allStoryQuestsCompleted = false;
				}
				Dictionary<QuestLine.eType, int> availableQuestCount;
				Dictionary<QuestLine.eType, int> dictionary = availableQuestCount = this._availableQuestCount;
				QuestLine.eType key2;
				QuestLine.eType key = key2 = eType;
				int num = availableQuestCount[key2];
				dictionary[key] = num + 1;
				break;
			}
			case StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.AWAITING_TURNIN:
				if (eType == QuestLine.eType.Main)
				{
					this._allStoryQuestsCompleted = false;
				}
				break;
			}
		}
		QuestLine.eType eType2 = QuestLine.eType.Main;
		if (questLine != null)
		{
			eType2 = questLine.Type;
			if (eType2 == QuestLine.eType.Daily)
			{
				eType2 = QuestLine.eType.Side;
			}
		}
		this.UpdateTabs();
		this.ShowQuestLineType(eType2);
	}

	// Token: 0x0600504F RID: 20559 RVA: 0x0019C504 File Offset: 0x0019A704
	private void UpdateTabs()
	{
		bool flag = this._questLines.ContainsKey(QuestLine.eType.Main) && this._questLines[QuestLine.eType.Main].Count > 0;
		this.storyTab.GetComponent<UIButton>().isEnabled = flag;
		this.storyTabCompletedStatusIcon.SetActive(flag && this._allStoryQuestsCompleted);
		this.storyTabAvailableStatusIcon.SetActive(!this._allStoryQuestsCompleted && flag && this._availableQuestCount[QuestLine.eType.Main] > 0);
		this.storyTabUnavailableStatusIcon.SetActive(!this._allStoryQuestsCompleted && flag && this._availableQuestCount[QuestLine.eType.Main] == 0);
		bool flag2 = this._questLines.ContainsKey(QuestLine.eType.Side) && this._questLines[QuestLine.eType.Side].Count > 0;
		this.sideTab.GetComponent<UIButton>().isEnabled = flag2;
		this.sideTabAvailableStatusIcon.SetActive(flag2 && this._availableQuestCount[QuestLine.eType.Side] > 0);
		this.sideTabUnavailableStatusIcon.SetActive(flag2 && this._availableQuestCount[QuestLine.eType.Side] == 0);
		bool flag3 = this._questLines.ContainsKey(QuestLine.eType.Event) && this._questLines[QuestLine.eType.Event].Count > 0;
		this.eventTab.GetComponent<UIButton>().isEnabled = flag3;
		this.eventTabAvailableStatusIcon.SetActive(flag3 && this._availableQuestCount[QuestLine.eType.Event] > 0);
		this.eventTabUnavailableStatusIcon.SetActive(flag3 && this._availableQuestCount[QuestLine.eType.Event] == 0);
		bool flag4 = this._questLines.ContainsKey(QuestLine.eType.Opportunity) && this._questLines[QuestLine.eType.Opportunity].Count > 0;
		this.opportunityTab.GetComponent<UIButton>().isEnabled = flag4;
		this.opportunityTabAvailableStatusIcon.SetActive(flag4 && this._availableQuestCount[QuestLine.eType.Opportunity] > 0);
		this.opportunityTabUnavailableStatusIcon.SetActive(flag4 && this._availableQuestCount[QuestLine.eType.Opportunity] == 0);
	}

	// Token: 0x06005050 RID: 20560 RVA: 0x0019C744 File Offset: 0x0019A944
	private void ShowQuestLineType(QuestLine.eType questType)
	{
		if (this._questLines.ContainsKey(questType))
		{
			this._selectedType = questType;
			this.UpdateQuestGiverInfo();
			this.UpdateQuestLineChoices(this._questLines[this._selectedType]);
			UIUtils.SetTabButtonColors(this.storyTab, questType == QuestLine.eType.Main);
			UIUtils.SetTabButtonColors(this.sideTab, questType == QuestLine.eType.Side || questType == QuestLine.eType.Daily);
			UIUtils.SetTabButtonColors(this.eventTab, questType == QuestLine.eType.Event);
			UIUtils.SetTabButtonColors(this.opportunityTab, questType == QuestLine.eType.Opportunity);
			this.UpdateTabs();
		}
	}

	// Token: 0x06005051 RID: 20561 RVA: 0x0019C7D4 File Offset: 0x0019A9D4
	private void UpdateQuestGiverInfo()
	{
		if (null != this.questTypeLabel)
		{
			switch (this._selectedType)
			{
			case QuestLine.eType.Main:
				this.questTypeLabel.text = "ID_STORY_QUEST";
				goto IL_AA;
			case QuestLine.eType.Side:
				this.questTypeLabel.text = "ID_SIDE_QUEST";
				goto IL_AA;
			case QuestLine.eType.Event:
				this.questTypeLabel.text = "ID_EVENT_QUEST";
				goto IL_AA;
			case QuestLine.eType.Opportunity:
				this.questTypeLabel.text = "ID_OPPORTUNITY_QUEST";
				goto IL_AA;
			}
			this.questTypeLabel.LiteralText = string.Empty;
		}
		IL_AA:
		if (null != this.questGiverDescription)
		{
			switch (this._selectedType)
			{
			case QuestLine.eType.Main:
				this.questGiverDescription.LiteralText = this._questGiver.Description;
				goto IL_15A;
			case QuestLine.eType.Side:
				this.questGiverDescription.text = "ID_SIDE_QUEST_DESCRIPTION";
				goto IL_15A;
			case QuestLine.eType.Event:
				this.questGiverDescription.text = "ID_EVENT_QUEST_DESCRIPTION";
				goto IL_15A;
			case QuestLine.eType.Opportunity:
				this.questGiverDescription.text = "ID_OPPORTUNITY_QUEST_DESCRIPTION";
				goto IL_15A;
			}
			this.questGiverDescription.LiteralText = string.Empty;
		}
		IL_15A:
		if (null != this.dungeonImage)
		{
			if (this._questGiver.POI != null && !string.IsNullOrEmpty(this._questGiver.POI.DungeonImage))
			{
				this.dungeonImage.gameObject.SetActive(true);
				this.dungeonImage.LoadMainTexture(this._questGiver.POI.DungeonImage);
			}
			else
			{
				this.dungeonImage.gameObject.SetActive(false);
			}
		}
		QuestGiver.eType type = this._questGiver.Type;
		if (type != QuestGiver.eType.Character)
		{
			if (type == QuestGiver.eType.POI)
			{
				if (null != this.questGiverName)
				{
					this.questGiverName.LiteralText = this._questGiver.POI.DisplayName;
				}
				if (null != this.characterImage)
				{
					this.characterImage.enabled = false;
				}
			}
		}
		else
		{
			CharacterModel questGiverCharacterModel = StoryQuestGiverManager.GetQuestGiverCharacterModel(this._questGiver);
			if (null != questGiverCharacterModel && null != this.questGiverName)
			{
				this.questGiverName.text = questGiverCharacterModel.displayNamesLevelSpecific.GetCurrent().displayName;
			}
			else
			{
				this.questGiverName.LiteralText = string.Empty;
			}
			if (null != questGiverCharacterModel && null != this.characterImage)
			{
				this.characterImage.enabled = true;
			}
			else
			{
				this.characterImage.enabled = false;
			}
		}
	}

	// Token: 0x06005052 RID: 20562 RVA: 0x0019CAC0 File Offset: 0x0019ACC0
	private void UpdateQuestLineChoices(List<QuestLine> questLines)
	{
		this.grid.MakeAllDisplayLinesInvisible();
		int num = -1;
		if (questLines != null)
		{
			for (int i = 0; i < questLines.Count; i++)
			{
				TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(questLines[i]);
				ListedQuestLineUI orCreateDisplayLine = this.grid.GetOrCreateDisplayLine(i, this._questLineSelectUI.Value as GameObject);
				orCreateDisplayLine.SetQuestLine(this._questGiver, questLines[i], nextDisplayableTaskFromQuestLine, new System.Action<ListedQuestLineUI, bool>(this.ActionButtonPressed), false);
				if (num == -1 && orCreateDisplayLine.IsSelectable())
				{
					num = i;
				}
			}
		}
		int index = 0;
		if (num != -1)
		{
			index = Mathf.Max(0, num - 1);
		}
		this.grid.RepositionToElement(index);
	}

	// Token: 0x06005053 RID: 20563 RVA: 0x0019CB7C File Offset: 0x0019AD7C
	private static void CreateQuestLineSelectionHUD(QuestGiver.eType theType)
	{
		if (!QuestLineSelectionHUDLogic._questLineSelectionHud.ContainsKey(theType) || null == QuestLineSelectionHUDLogic._questLineSelectionHud[theType])
		{
			ResourcesReference uiforQuestGiver = GlobalStoryData.Instance.GetUIForQuestGiver(theType);
			if (uiforQuestGiver != null)
			{
				GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(uiforQuestGiver.PathWithoutExtension, UIHierarchyHelper.eUIType.NewPanel, null, false);
				if (null != gameObject)
				{
					QuestLineSelectionHUDLogic._questLineSelectionHud[theType] = gameObject.GetComponent<QuestLineSelectionHUDLogic>();
				}
			}
		}
	}

	// Token: 0x06005054 RID: 20564 RVA: 0x0019CBFC File Offset: 0x0019ADFC
	private void ActionButtonPressed(ListedQuestLineUI listed, bool isLocked)
	{
		if (!isLocked)
		{
			Coroutines.Run(StoryManager.Instance.UIManager.FailTasksOrStartQuestLine(listed.questLine));
		}
	}

	// Token: 0x040054DA RID: 21722
	public UIGrid grid;

	// Token: 0x040054DB RID: 21723
	public UILabel questGiverName;

	// Token: 0x040054DC RID: 21724
	public UILabel questGiverDescription;

	// Token: 0x040054DD RID: 21725
	public UILabel questTypeLabel;

	// Token: 0x040054DE RID: 21726
	public UITextureAsync dungeonImage;

	// Token: 0x040054DF RID: 21727
	public UITextureAsync characterImage;

	// Token: 0x040054E0 RID: 21728
	public GameObject storyTab;

	// Token: 0x040054E1 RID: 21729
	public GameObject storyTabCompletedStatusIcon;

	// Token: 0x040054E2 RID: 21730
	public GameObject storyTabAvailableStatusIcon;

	// Token: 0x040054E3 RID: 21731
	public GameObject storyTabUnavailableStatusIcon;

	// Token: 0x040054E4 RID: 21732
	public GameObject sideTab;

	// Token: 0x040054E5 RID: 21733
	public GameObject sideTabAvailableStatusIcon;

	// Token: 0x040054E6 RID: 21734
	public GameObject sideTabUnavailableStatusIcon;

	// Token: 0x040054E7 RID: 21735
	public GameObject eventTab;

	// Token: 0x040054E8 RID: 21736
	public GameObject eventTabAvailableStatusIcon;

	// Token: 0x040054E9 RID: 21737
	public GameObject eventTabUnavailableStatusIcon;

	// Token: 0x040054EA RID: 21738
	public GameObject opportunityTab;

	// Token: 0x040054EB RID: 21739
	public GameObject opportunityTabAvailableStatusIcon;

	// Token: 0x040054EC RID: 21740
	public GameObject opportunityTabUnavailableStatusIcon;

	// Token: 0x040054ED RID: 21741
	private QuestGiver _questGiver;

	// Token: 0x040054EE RID: 21742
	private Dictionary<QuestLine.eType, List<QuestLine>> _questLines;

	// Token: 0x040054EF RID: 21743
	private Dictionary<QuestLine.eType, int> _availableQuestCount;

	// Token: 0x040054F0 RID: 21744
	private QuestLine.eType _selectedType;

	// Token: 0x040054F1 RID: 21745
	private bool _allStoryQuestsCompleted;

	// Token: 0x040054F2 RID: 21746
	private static Dictionary<QuestGiver.eType, QuestLineSelectionHUDLogic> _questLineSelectionHud = new Dictionary<QuestGiver.eType, QuestLineSelectionHUDLogic>();

	// Token: 0x040054F3 RID: 21747
	[HideInInspector]
	[SerializeField]
	private ResourcesReference _questLineSelectUI = new ResourcesReference();
}
