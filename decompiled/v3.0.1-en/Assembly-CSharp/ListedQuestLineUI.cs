using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000753 RID: 1875
[Tutorial("Listed Quest Line", "SelectQuestLine", "EditQuestType", true, -1, null)]
public class ListedQuestLineUI : MonoBehaviour
{
	// Token: 0x1700076C RID: 1900
	// (get) Token: 0x060036CC RID: 14028 RVA: 0x0013466C File Offset: 0x0013286C
	// (set) Token: 0x060036CD RID: 14029 RVA: 0x00134674 File Offset: 0x00132874
	public QuestGiver questGiver { get; private set; }

	// Token: 0x1700076D RID: 1901
	// (get) Token: 0x060036CE RID: 14030 RVA: 0x00134680 File Offset: 0x00132880
	// (set) Token: 0x060036CF RID: 14031 RVA: 0x00134688 File Offset: 0x00132888
	public QuestLine questLine { get; private set; }

	// Token: 0x060036D0 RID: 14032 RVA: 0x00134694 File Offset: 0x00132894
	public void SetQuestGroup(QuestLine line, System.Action<ListedQuestLineUI, bool> actionCallback)
	{
		this._actionCallback = actionCallback;
		this.questLine = line;
		this.questLineNameLabel.LiteralText = line.LocalizedGroupName;
		this.Unhighlight();
		if (null != this.dungeonInfo)
		{
			this.dungeonInfo.SetActive(false);
		}
		this.Indent(false);
	}

	// Token: 0x060036D1 RID: 14033 RVA: 0x001346EC File Offset: 0x001328EC
	public void SetQuestLine(QuestGiver questGiver, QuestLine line, TaskBase task, System.Action<ListedQuestLineUI, bool> actionCallback, bool indent = false)
	{
		this._actionCallback = actionCallback;
		this.questGiver = questGiver;
		this.questLine = line;
		this.questLineNameLabel.LiteralText = line.DisplayName;
		SectorMapContentDescriptor sectorMapContentDescriptor = new SectorMapContentDescriptor();
		SectorMapHelper.CheckQuestForContent(line, ref sectorMapContentDescriptor);
		SectorMapIcon anyIcon = sectorMapContentDescriptor.GetAnyIcon();
		this.missionTypeIcon.spriteName = anyIcon.icon;
		this.missionTypeIcon.color = anyIcon.color;
		this.missionTypeLabel.text = anyIcon.text;
		this.missionTypeLabel.color = anyIcon.color;
		this.Unhighlight();
		StoryQuestProgressHUDLogic.DungeonStatus.eQuestState dungeonQuestStatus = StoryQuestProgressHUDLogic.DungeonStatus.CalculateDungeonQuestStatus(this.questLine);
		this.SetUpActionButton(task, dungeonQuestStatus);
		this.SetUpDungeonInfo(task, dungeonQuestStatus);
		if (this.questProgress != null && this.questProgress.SetUpMenuItem(this.questLine, dungeonQuestStatus))
		{
			this._isExpanded = true;
		}
		if (StoryTaskMonitor.Instance.NeedRefeshDailyQuest)
		{
			StoryLog.Instance.RefreshQuests(task, indent, new StoryLog.OnRefreshQuestsComplete(this.DrawBanner));
			StoryTaskMonitor.Instance.NeedRefeshDailyQuest = false;
		}
		else
		{
			this.DrawBanner(task, indent);
		}
	}

	// Token: 0x060036D2 RID: 14034 RVA: 0x00134810 File Offset: 0x00132A10
	private void DrawBanner(TaskBase task, bool indent)
	{
		ActiveFusionOpportunity activeFusionOpportunity;
		if (this.questLine.Type == QuestLine.eType.Daily && StoryLogQuery.HasQuestLineEverBeenCompleted(this.questLine.Id))
		{
			int endOfDayTimestamp = Hub.Instance.GetManager<SparxFusionLoginRewardsManager>().endOfDayTimestamp;
			if (EB.Time.Now < endOfDayTimestamp)
			{
				this.dailyContainer.SetActive(true);
				this._isLocked = true;
				this.dailyCountdown.SetExpiration("ID_UI_REFRESHES", endOfDayTimestamp, "ID_UI_EXPIRED");
				UICountdown uicountdown = this.dailyCountdown;
				uicountdown.onExpired = (System.Action)Delegate.Combine(uicountdown.onExpired, new System.Action(delegate()
				{
					if (this.dailyContainer != null)
					{
						this.dailyContainer.SetActive(false);
						this._isLocked = false;
					}
				}));
			}
			else
			{
				this.dailyContainer.SetActive(false);
			}
		}
		else if (OpportunityController.GetSparxOpportunityManager().ActiveOpportunitiesByQuestLine.TryGetValue(this.questLine, out activeFusionOpportunity) && EB.Time.Now < activeFusionOpportunity.ExpiresAt)
		{
			this.dailyContainer.SetActive(true);
			this._isLocked = false;
			if (this.lockIcon != null)
			{
				this.lockIcon.gameObject.SetActive(false);
			}
			this.dailyCountdown.SetExpiration("ID_UI_Expires", activeFusionOpportunity.ExpiresAt, "ID_UI_EXPIRED");
			UICountdown uicountdown2 = this.dailyCountdown;
			uicountdown2.onExpired = (System.Action)Delegate.Combine(uicountdown2.onExpired, new System.Action(delegate()
			{
				if (this.dailyContainer != null)
				{
					this._isLocked = true;
					if (this.lockIcon != null)
					{
						this.lockIcon.gameObject.SetActive(true);
					}
				}
			}));
		}
		else
		{
			this.dailyContainer.SetActive(false);
		}
		int taskBattlePlanCost = StoryLogQuery.GetTaskBattlePlanCost(task);
		if (taskBattlePlanCost > 0 && this.costContainer != null && this.costLabel != null)
		{
			this.costContainer.SetActive(true);
			this.costLabel.LiteralText = taskBattlePlanCost.ToString();
		}
		if (!this._isExpanded)
		{
			UIWidget component = base.GetComponent<UIWidget>();
			component.height = this.minimizedHeight;
			component.UpdateAnchors();
		}
		this.UpdateNewBanner();
		this.Indent(indent);
	}

	// Token: 0x060036D3 RID: 14035 RVA: 0x001349F8 File Offset: 0x00132BF8
	public void UpdateNewBanner()
	{
		if (this.newBanner != null)
		{
			CharacterRecordEntryProgressFlags progressFlagsRecord = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
			this.newBanner.SetActive(progressFlagsRecord.newQuests.Contains(this.questLine.Id));
		}
	}

	// Token: 0x060036D4 RID: 14036 RVA: 0x00134A48 File Offset: 0x00132C48
	private void Indent(bool indent)
	{
		if (this._indented != indent && null != this.questContainer)
		{
			this._indented = indent;
			if (indent)
			{
				this.questContainer.width -= GlobalUIData.Instance.questGroupPixelShrink * 2;
				this.questContainer.cachedTransform.localPosition += Vector3.right * (float)GlobalUIData.Instance.questGroupPixelShrink;
			}
			else
			{
				this.questContainer.cachedTransform.localPosition -= Vector3.right * (float)GlobalUIData.Instance.questGroupPixelShrink;
				this.questContainer.width += GlobalUIData.Instance.questGroupPixelShrink * 2;
			}
		}
	}

	// Token: 0x060036D5 RID: 14037 RVA: 0x00134B20 File Offset: 0x00132D20
	public void OnClicked()
	{
		this.ActionButtonPressed();
	}

	// Token: 0x060036D6 RID: 14038 RVA: 0x00134B28 File Offset: 0x00132D28
	public void ActionButtonPressed()
	{
		if (this._actionCallback != null)
		{
			this._actionCallback(this, this._isLocked);
		}
	}

	// Token: 0x060036D7 RID: 14039 RVA: 0x00134B48 File Offset: 0x00132D48
	public void Highlight()
	{
		if (null != this.highlightBackground)
		{
			this.highlightBackground.SetActive(true);
		}
	}

	// Token: 0x060036D8 RID: 14040 RVA: 0x00134B68 File Offset: 0x00132D68
	public void Unhighlight()
	{
		if (null != this.highlightBackground)
		{
			this.highlightBackground.SetActive(false);
		}
	}

	// Token: 0x060036D9 RID: 14041 RVA: 0x00134B88 File Offset: 0x00132D88
	public bool IsSelectable()
	{
		return true;
	}

	// Token: 0x060036DA RID: 14042 RVA: 0x00134B8C File Offset: 0x00132D8C
	public void AnchorToScrollView(UIScrollView scrollView)
	{
		UIWidget component = base.GetComponent<UIWidget>();
		component.leftAnchor.target = scrollView.transform;
		component.leftAnchor.absolute = 5;
		component.rightAnchor.target = scrollView.transform;
		component.rightAnchor.absolute = -5;
	}

	// Token: 0x060036DB RID: 14043 RVA: 0x00134BDC File Offset: 0x00132DDC
	private void SetUpActionButton(TaskBase task, StoryQuestProgressHUDLogic.DungeonStatus.eQuestState dungeonQuestStatus)
	{
	}

	// Token: 0x060036DC RID: 14044 RVA: 0x00134BE0 File Offset: 0x00132DE0
	private void SetUpDungeonInfo(TaskBase task, StoryQuestProgressHUDLogic.DungeonStatus.eQuestState dungeonQuestStatus)
	{
		if (this.assaultMissionsContainer != null)
		{
			this.assaultMissionsContainer.SetActive(false);
		}
		if (null != this.dungeonInfo)
		{
			this.dungeonInfo.SetActive(false);
			if (task != null)
			{
				QuestDifficulty firstDifficulty = task.GetFirstDifficulty();
				int num = (firstDifficulty == null) ? 0 : firstDifficulty.DungeonId;
				DungeonModel dungeonModel = (num == 0) ? null : DungeonCatalog.Instance.GetModel(num);
				if (null != dungeonModel)
				{
					this.dungeonInfo.SetActive(true);
					int staminaCost = firstDifficulty.StaminaCost;
					if (this.staminaLabel != null)
					{
						this.staminaLabel.LiteralText = staminaCost.ToString();
					}
					if (this.assaultMissionsContainer != null && staminaCost > 0)
					{
						CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
						if (currentCharacter != null && this.assaultMissionsLabel != null)
						{
							this.assaultMissionsContainer.SetActive(true);
							if (currentCharacter.SparxCharacterData.Stamina == 0)
							{
								this.assaultMissionCountdown.gameObject.SetActive(true);
								this.assaultMissionsTitle.text = "ID_UI_ASSAULTMISSIONS";
								this.assaultMissionCountdown.SetExpiration("ID_UI_AVAILABLEIN", EB.Time.Now + currentCharacter.SparxCharacterData.GetTimeToNextStaminaUnit(), "ID_UI_AVAILABLE");
								UICountdown uicountdown = this.assaultMissionCountdown;
								uicountdown.onExpired = (System.Action)Delegate.Combine(uicountdown.onExpired, new System.Action(delegate()
								{
									this._isLocked = false;
								}));
								this.assaultMissionsLabel.gameObject.SetActive(false);
								this._isLocked = true;
							}
							else
							{
								this.assaultMissionsLabel.SetFormattedText("ID_UI_ASSAULTMISSIONS_COUNT", new object[]
								{
									currentCharacter.SparxCharacterData.Stamina,
									currentCharacter.SparxCharacterData.MaxStamina
								});
								this.assaultMissionsTitle.text = "ID_UI_ASSAULTMISSIONS_REMAINING";
								this.assaultMissionsLabel.gameObject.SetActive(true);
							}
							this._isExpanded = true;
						}
					}
					if (this.numPlayers != null)
					{
						this.numPlayers.SetNumPlayers(dungeonModel.maxCharacters);
					}
					int dungeonLevelForPartyWithTask = dungeonModel.GetDungeonLevelForPartyWithTask(task);
					this.levelLabel.LiteralText = dungeonLevelForPartyWithTask.ToString();
					if (null != this.elementIcon)
					{
						this.elementIcon.spriteName = dungeonModel.element.GetIconName();
					}
				}
			}
		}
	}

	// Token: 0x04003F79 RID: 16249
	protected const int kSideMargin = 5;

	// Token: 0x04003F7A RID: 16250
	public int minimizedHeight = 128;

	// Token: 0x04003F7B RID: 16251
	public UIWidget questContainer;

	// Token: 0x04003F7C RID: 16252
	public UILabel questLineNameLabel;

	// Token: 0x04003F7D RID: 16253
	public UILabel missionTypeLabel;

	// Token: 0x04003F7E RID: 16254
	public UISprite missionTypeIcon;

	// Token: 0x04003F7F RID: 16255
	public GameObject highlightBackground;

	// Token: 0x04003F80 RID: 16256
	public GameObject dungeonInfo;

	// Token: 0x04003F81 RID: 16257
	public UILabel staminaLabel;

	// Token: 0x04003F82 RID: 16258
	public UILabel levelLabel;

	// Token: 0x04003F83 RID: 16259
	public UILabel eventEndLabel;

	// Token: 0x04003F84 RID: 16260
	public UISprite elementIcon;

	// Token: 0x04003F85 RID: 16261
	public StoryQuestProgressHUDLogic questProgress;

	// Token: 0x04003F86 RID: 16262
	public StoryQuestNumPlayers numPlayers;

	// Token: 0x04003F87 RID: 16263
	public UISprite lockIcon;

	// Token: 0x04003F88 RID: 16264
	public GameObject dailyContainer;

	// Token: 0x04003F89 RID: 16265
	public UICountdown dailyCountdown;

	// Token: 0x04003F8A RID: 16266
	public GameObject newBanner;

	// Token: 0x04003F8B RID: 16267
	public GameObject assaultMissionsContainer;

	// Token: 0x04003F8C RID: 16268
	public UILabel assaultMissionsLabel;

	// Token: 0x04003F8D RID: 16269
	public UILabel assaultMissionsTitle;

	// Token: 0x04003F8E RID: 16270
	public UICountdown assaultMissionCountdown;

	// Token: 0x04003F8F RID: 16271
	public GameObject costContainer;

	// Token: 0x04003F90 RID: 16272
	public UILabel costLabel;

	// Token: 0x04003F91 RID: 16273
	private System.Action<ListedQuestLineUI, bool> _actionCallback;

	// Token: 0x04003F92 RID: 16274
	private bool _indented;

	// Token: 0x04003F93 RID: 16275
	private bool _isLocked;

	// Token: 0x04003F94 RID: 16276
	private bool _isExpanded;
}
