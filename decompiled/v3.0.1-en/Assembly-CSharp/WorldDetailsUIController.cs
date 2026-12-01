using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007C5 RID: 1989
[Tutorial("World Details", null, null, false, -1, null)]
public class WorldDetailsUIController : SectorMapBaseUIController<FusionWorld>
{
	// Token: 0x170007B5 RID: 1973
	// (get) Token: 0x060039AB RID: 14763 RVA: 0x00145310 File Offset: 0x00143510
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007B6 RID: 1974
	// (get) Token: 0x060039AC RID: 14764 RVA: 0x00145314 File Offset: 0x00143514
	public override bool ShowTitleBanner
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060039AD RID: 14765 RVA: 0x00145318 File Offset: 0x00143518
	protected override void ChangeMapElement(FusionWorld mapElementBase)
	{
		base.ChangeMapElement(mapElementBase);
		SectorMapHelper.GetContentInWorld(this._mapElement, out this._worldContent, out this._locationContent);
		this.noEntriesLabel.gameObject.SetActive(false);
		this.SetTab(WorldDetailsUIController.eTab.Missions);
		bool flag = false;
		foreach (FusionSocialSpace fusionSocialSpace in this._mapElement.SocialSpaces)
		{
			if (ServerConditionTests.ArePrereqsMet(fusionSocialSpace.Conditions))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			this.locationsTab.gameObject.SetActive(false);
		}
		else
		{
			this.locationsTab.gameObject.SetActive(true);
		}
	}

	// Token: 0x060039AE RID: 14766 RVA: 0x00145400 File Offset: 0x00143600
	public void SetSide(UIAnchor.Side side)
	{
		if (side == UIAnchor.Side.Left)
		{
			this.bgWidget.rawPivot = UIWidget.Pivot.Left;
		}
		else
		{
			this.bgWidget.rawPivot = UIWidget.Pivot.Right;
		}
	}

	// Token: 0x060039AF RID: 14767 RVA: 0x00145434 File Offset: 0x00143634
	public void SetEligibleQuests(List<QuestLine> eligibleQuests)
	{
		this._eligibleQuests = eligibleQuests;
	}

	// Token: 0x060039B0 RID: 14768 RVA: 0x00145440 File Offset: 0x00143640
	public void OnMissionsTabClicked()
	{
		this.SetTab(WorldDetailsUIController.eTab.Missions);
	}

	// Token: 0x060039B1 RID: 14769 RVA: 0x0014544C File Offset: 0x0014364C
	public void OnLocationsTabClicked()
	{
		this.SetTab(WorldDetailsUIController.eTab.Locations);
	}

	// Token: 0x060039B2 RID: 14770 RVA: 0x00145458 File Offset: 0x00143658
	public void OnDescriptionClicked()
	{
		UIDescriptionModalModel model = new UIDescriptionModalModel(this._mapElement.Description);
		model.textTitle = this._mapElement.DisplayName;
		model.hasTextTitleBeenPreLocalized = true;
		model.action = delegate(eModalButtons buttons)
		{
			model.CloseModalWindow();
		};
		model.CreateAndShow();
	}

	// Token: 0x060039B3 RID: 14771 RVA: 0x001454C8 File Offset: 0x001436C8
	public void SetTab(WorldDetailsUIController.eTab tab)
	{
		if (this._currentTab == tab)
		{
			return;
		}
		this._currentTab = tab;
		if (tab == WorldDetailsUIController.eTab.Missions)
		{
			this.SetButtonSelected(this.missionsTab);
			this.SetButtonDeselected(this.locationsTab);
			this.ShowQuests();
		}
		else
		{
			this.SetButtonDeselected(this.missionsTab);
			this.SetButtonSelected(this.locationsTab);
			this.ShowSocialSpaces();
		}
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.WorldDetailsTabChanged));
	}

	// Token: 0x060039B4 RID: 14772 RVA: 0x00145544 File Offset: 0x00143744
	private void SetButtonSelected(UIButton button)
	{
		button.isEnabled = false;
		button.GetComponentInChildren<UILabel>().color = GlobalUIData.Instance.yellowButtonTextColor;
	}

	// Token: 0x060039B5 RID: 14773 RVA: 0x00145564 File Offset: 0x00143764
	private void SetButtonDeselected(UIButton button)
	{
		button.isEnabled = true;
		button.GetComponentInChildren<UILabel>().color = GlobalUIData.Instance.blueButtonTextColor;
	}

	// Token: 0x060039B6 RID: 14774 RVA: 0x00145584 File Offset: 0x00143784
	private void ShowQuests()
	{
		this.scrollView.ResetPosition();
		this.locationsContent.gameObject.SetActive(true);
		this.missionsContent.gameObject.SetActive(false);
		this.locationsContent.SetContentDescriptor(this._locationContent);
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/UI_StoryManager/UI_ListedLoggedQuest_Container");
		foreach (object obj in this.questListGrid.transform)
		{
			Transform transform = (Transform)obj;
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		bool flag = false;
		if (this._eligibleQuests == null)
		{
			this._eligibleQuests = WorldDetailsUIController.GetEligibleQuestLines(this._mapElement);
		}
		foreach (QuestLine questLine in this._eligibleQuests)
		{
			QuestGiver questGiver = questLine.QuestGiver;
			TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(questLine);
			ListedQuestLineUI component = NGUITools.AddChild(this.questListGrid.gameObject, gameObject).GetComponent<ListedQuestLineUI>();
			component.SetQuestLine(questGiver, questLine, nextDisplayableTaskFromQuestLine, new System.Action<ListedQuestLineUI, bool>(this.ActionButtonPressed), false);
			component.AnchorToScrollView(this.scrollView);
			flag = true;
		}
		Coroutines.NextFrame(delegate
		{
			if (this != null && this.questListGrid != null)
			{
				this.questListGrid.Reposition();
			}
		});
		Assets.Unload(gameObject);
		if (!flag)
		{
			this.noEntriesLabel.gameObject.SetActive(true);
		}
	}

	// Token: 0x060039B7 RID: 14775 RVA: 0x0014573C File Offset: 0x0014393C
	private void ShowSocialSpaces()
	{
		this.scrollView.ResetPosition();
		this.missionsContent.gameObject.SetActive(true);
		this.locationsContent.gameObject.SetActive(false);
		this.missionsContent.SetContentDescriptor(this._worldContent);
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/SectorMap/UI_ListedLocation_Container");
		foreach (object obj in this.questListGrid.transform)
		{
			Transform transform = (Transform)obj;
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		bool flag = false;
		List<FusionSocialSpace> list = new List<FusionSocialSpace>(this._mapElement.SocialSpaces);
		list.Sort(delegate(FusionSocialSpace a, FusionSocialSpace b)
		{
			int value = 0;
			int num = 0;
			int.TryParse(Regex.Match(a.RegionId, "\\d+").Value, out value);
			int.TryParse(Regex.Match(b.RegionId, "\\d+").Value, out num);
			return num.CompareTo(value);
		});
		foreach (FusionSocialSpace fusionSocialSpace in list)
		{
			if (ServerConditionTests.ArePrereqsMet(fusionSocialSpace.Conditions))
			{
				ListedSocialSpaceUIComponent component = NGUITools.AddChild(this.questListGrid.gameObject, gameObject).GetComponent<ListedSocialSpaceUIComponent>();
				component.SetMapElement(fusionSocialSpace);
				component.AnchorToScrollView(this.scrollView);
				flag = true;
			}
		}
		Coroutines.NextFrame(delegate
		{
			if (this != null && this.questListGrid != null)
			{
				this.questListGrid.Reposition();
			}
		});
		Assets.Unload(gameObject);
		if (!flag)
		{
			this.noEntriesLabel.gameObject.SetActive(true);
		}
	}

	// Token: 0x060039B8 RID: 14776 RVA: 0x001458FC File Offset: 0x00143AFC
	private void ActionButtonPressed(ListedQuestLineUI listed, bool isLocked)
	{
		if (!isLocked)
		{
			Coroutines.Run(StoryManager.Instance.UIManager.FailTasksOrStartQuestLine(listed.questLine));
		}
	}

	// Token: 0x060039B9 RID: 14777 RVA: 0x00145920 File Offset: 0x00143B20
	public override bool TakeBackButtonAction()
	{
		if (base.TakeBackButtonAction())
		{
			return true;
		}
		base.Close();
		return true;
	}

	// Token: 0x060039BA RID: 14778 RVA: 0x00145938 File Offset: 0x00143B38
	public static List<QuestLine> GetEligibleQuestLines(FusionWorld world)
	{
		List<QuestLine> allQuestLines = StoryDataInterface.GetAllQuestLines();
		List<QuestLine> list = new List<QuestLine>();
		for (int i = 0; i < allQuestLines.Count; i++)
		{
			QuestLine questLine = allQuestLines[i];
			if (StoryLogQuery.IsQuestLineCompletable(questLine))
			{
				if (SectorMapHelper.IsQuestGiverWorld(questLine, world) && StoryPrereqs.AreQuestLinePrereqsMet(questLine))
				{
					list.Add(questLine);
				}
			}
		}
		list.Sort(delegate(QuestLine a, QuestLine b)
		{
			SectorMapContentDescriptor sectorMapContentDescriptor = new SectorMapContentDescriptor();
			SectorMapContentDescriptor sectorMapContentDescriptor2 = new SectorMapContentDescriptor();
			SectorMapHelper.CheckQuestForContent(a, ref sectorMapContentDescriptor);
			SectorMapHelper.CheckQuestForContent(b, ref sectorMapContentDescriptor2);
			int num = sectorMapContentDescriptor.GetSortOrder();
			int num2 = sectorMapContentDescriptor2.GetSortOrder();
			if (sectorMapContentDescriptor.hasSideMission && sectorMapContentDescriptor2.hasSideMission)
			{
				num = WorldDetailsUIController.GetSideQuestSort(a);
				num2 = WorldDetailsUIController.GetSideQuestSort(b);
			}
			if (num == num2)
			{
				return StoryLogQuery.GetQuestLineLevelForParty(b).CompareTo(StoryLogQuery.GetQuestLineLevelForParty(a));
			}
			return num.CompareTo(num2);
		});
		return list;
	}

	// Token: 0x060039BB RID: 14779 RVA: 0x001459C4 File Offset: 0x00143BC4
	private static int GetSideQuestSort(QuestLine line)
	{
		if (line.Type == QuestLine.eType.Daily)
		{
			return 0;
		}
		TaskBase highestPriorityTaskBase = StoryPrereqs.GetHighestPriorityTaskBase(line);
		QuestDifficulty firstDifficulty = highestPriorityTaskBase.GetFirstDifficulty();
		if (firstDifficulty != null && firstDifficulty.StaminaCost > 0)
		{
			return 1;
		}
		return 2;
	}

	// Token: 0x040042D3 RID: 17107
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference socialSpaceHeaderPrefab;

	// Token: 0x040042D4 RID: 17108
	public UILabel noEntriesLabel;

	// Token: 0x040042D5 RID: 17109
	public UITextureAsync planetTexture;

	// Token: 0x040042D6 RID: 17110
	public UIButton landButton;

	// Token: 0x040042D7 RID: 17111
	public UIScrollView scrollView;

	// Token: 0x040042D8 RID: 17112
	public UITable questListGrid;

	// Token: 0x040042D9 RID: 17113
	public UISprite expandArrow;

	// Token: 0x040042DA RID: 17114
	public UIScrollView descriptionScrollView;

	// Token: 0x040042DB RID: 17115
	public UISprite locationDetailsContainer;

	// Token: 0x040042DC RID: 17116
	public UISprite locationDescriptionContainer;

	// Token: 0x040042DD RID: 17117
	public GameObject hiddenWhenDescExpands;

	// Token: 0x040042DE RID: 17118
	public UIButton missionsTab;

	// Token: 0x040042DF RID: 17119
	[Tutorial("Locations Button", null, null, true, -1, null)]
	public UIButton locationsTab;

	// Token: 0x040042E0 RID: 17120
	public UIWidget bgWidget;

	// Token: 0x040042E1 RID: 17121
	public ContentDescriptorUIComponent missionsContent;

	// Token: 0x040042E2 RID: 17122
	public ContentDescriptorUIComponent locationsContent;

	// Token: 0x040042E3 RID: 17123
	private int previousDescriptionWidth;

	// Token: 0x040042E4 RID: 17124
	private SectorMapContentDescriptor _worldContent;

	// Token: 0x040042E5 RID: 17125
	private SectorMapContentDescriptor _locationContent;

	// Token: 0x040042E6 RID: 17126
	private List<QuestLine> _eligibleQuests;

	// Token: 0x040042E7 RID: 17127
	private WorldDetailsUIController.eTab _currentTab;

	// Token: 0x020007C6 RID: 1990
	public enum eTab
	{
		// Token: 0x040042EB RID: 17131
		None,
		// Token: 0x040042EC RID: 17132
		Missions,
		// Token: 0x040042ED RID: 17133
		Locations
	}
}
