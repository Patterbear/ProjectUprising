using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A9E RID: 2718
[Tutorial("Quest Log", null, null, false, -1, null)]
public class StoryQuestLogHUDLogic : FusionScreenUI
{
	// Token: 0x140000E8 RID: 232
	// (add) Token: 0x06005387 RID: 21383 RVA: 0x001AEEA4 File Offset: 0x001AD0A4
	// (remove) Token: 0x06005388 RID: 21384 RVA: 0x001AEEC0 File Offset: 0x001AD0C0
	[HideInInspector]
	public event System.Action<QuestLine.eType> OnScreenSwitched;

	// Token: 0x17000D68 RID: 3432
	// (get) Token: 0x06005389 RID: 21385 RVA: 0x001AEEDC File Offset: 0x001AD0DC
	// (set) Token: 0x0600538A RID: 21386 RVA: 0x001AEEE4 File Offset: 0x001AD0E4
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

	// Token: 0x17000D69 RID: 3433
	// (get) Token: 0x0600538B RID: 21387 RVA: 0x001AEEF0 File Offset: 0x001AD0F0
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D6A RID: 3434
	// (get) Token: 0x0600538C RID: 21388 RVA: 0x001AEEF4 File Offset: 0x001AD0F4
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000D6B RID: 3435
	// (get) Token: 0x0600538D RID: 21389 RVA: 0x001AEEF8 File Offset: 0x001AD0F8
	public QuestLine.eType ScreenState
	{
		get
		{
			return this._screenState;
		}
	}

	// Token: 0x0600538E RID: 21390 RVA: 0x001AEF00 File Offset: 0x001AD100
	private static void ConsumeQuestLogRequest()
	{
		GameEngine instance = GameEngine.Instance;
		instance.OnReturnToLogin = (System.Action)Delegate.Remove(instance.OnReturnToLogin, new System.Action(StoryQuestLogHUDLogic.ConsumeQuestLogRequest));
		StoryQuestLogHUDLogic._attemptingToShowQuestLog = false;
	}

	// Token: 0x0600538F RID: 21391 RVA: 0x001AEF3C File Offset: 0x001AD13C
	public static IEnumerator ShowQuestLogHUD()
	{
		if (StoryQuestLogHUDLogic._attemptingToShowQuestLog)
		{
			yield break;
		}
		GameEngine instance = GameEngine.Instance;
		instance.OnReturnToLogin = (System.Action)Delegate.Remove(instance.OnReturnToLogin, new System.Action(StoryQuestLogHUDLogic.ConsumeQuestLogRequest));
		GameEngine instance2 = GameEngine.Instance;
		instance2.OnReturnToLogin = (System.Action)Delegate.Combine(instance2.OnReturnToLogin, new System.Action(StoryQuestLogHUDLogic.ConsumeQuestLogRequest));
		StoryQuestLogHUDLogic._attemptingToShowQuestLog = true;
		yield return Coroutines.Run(StoryLog.Instance.ResetEventQuestLines());
		while (UIUtils.IsLoadingScreenUp)
		{
			yield return 0;
		}
		if (StoryQuestLogHUDLogic._attemptingToShowQuestLog)
		{
			StoryQuestLogHUDLogic.ConsumeQuestLogRequest();
			if (UIHierarchyHelper.Instance != null && GlobalStoryData.Instance != null)
			{
				StoryQuestLogHUDLogic.CreateQuestLogHUD();
				if (StoryQuestLogHUDLogic._questLog != null)
				{
					NGUITools.SetActive(StoryQuestLogHUDLogic._questLog.gameObject, true);
				}
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x06005390 RID: 21392 RVA: 0x001AEF50 File Offset: 0x001AD150
	public void Awake()
	{
		this._currentlySelected = null;
		this.SetScreen(QuestLine.eType.Main, true);
	}

	// Token: 0x06005391 RID: 21393 RVA: 0x001AEF64 File Offset: 0x001AD164
	public void SetScreen(QuestLine.eType newScreen)
	{
		this.SetScreen(newScreen, false);
	}

	// Token: 0x06005392 RID: 21394 RVA: 0x001AEF70 File Offset: 0x001AD170
	public void OnRemovePressed()
	{
		new UIModalModel
		{
			visualStyle = eModalVisualStyle.GeneralDialogue,
			textBody = "ID_UI_REMOVE_QUEST_FROM_LOG",
			action = delegate(eModalButtons button)
			{
				if (button == eModalButtons.Accept)
				{
					Coroutines.Run(this.RemoveQuestLineFromLog());
				}
			}
		}.CreateAndShow();
	}

	// Token: 0x06005393 RID: 21395 RVA: 0x001AEFB0 File Offset: 0x001AD1B0
	public void OnGoPressed()
	{
	}

	// Token: 0x06005394 RID: 21396 RVA: 0x001AEFB4 File Offset: 0x001AD1B4
	private void ShowQuestLineChoices(List<QuestLine> availableQuestLines)
	{
		this.grid.MakeAllDisplayLinesInvisible();
		ListedQuestLineUI listedQuestLineUI = null;
		bool flag = false;
		if (availableQuestLines != null)
		{
			availableQuestLines.Sort(delegate(QuestLine x, QuestLine y)
			{
				if (string.IsNullOrEmpty(x.LocalizedGroupName))
				{
					return 1;
				}
				if (string.IsNullOrEmpty(y.LocalizedGroupName))
				{
					return -1;
				}
				return x.LocalizedGroupName.CompareTo(y.LocalizedGroupName);
			});
			HashSet<string> hashSet = new HashSet<string>();
			int i = 0;
			int num = 0;
			while (i < availableQuestLines.Count)
			{
				QuestLine questLine = availableQuestLines[i];
				if (StoryLogQuery.IsQuestLineCompletable(questLine))
				{
					bool flag2 = !string.IsNullOrEmpty(questLine.LocalizedGroupName);
					if (flag2 && hashSet.Add(questLine.LocalizedGroupName))
					{
						ListedQuestLineUI orCreateDisplayLine = this.grid.GetOrCreateDisplayLine(num, this._questLineSelectUI.Value as GameObject);
						orCreateDisplayLine.SetQuestGroup(questLine, new System.Action<ListedQuestLineUI, bool>(this.ActionButtonPressedQuestGroup));
						num++;
						if (num == 1)
						{
							listedQuestLineUI = orCreateDisplayLine;
							flag = true;
						}
					}
					TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(questLine);
					ListedQuestLineUI orCreateDisplayLine2 = this.grid.GetOrCreateDisplayLine(i, this._questLineSelectUI.Value as GameObject);
					orCreateDisplayLine2.SetQuestLine(questLine.QuestGiver, questLine, nextDisplayableTaskFromQuestLine, new System.Action<ListedQuestLineUI, bool>(this.ActionButtonPressed), flag2);
					orCreateDisplayLine2.AnchorToScrollView(this.scrollView);
					num++;
					if (num == 1)
					{
						listedQuestLineUI = orCreateDisplayLine2;
					}
				}
				i++;
			}
		}
		if (listedQuestLineUI != null)
		{
			if (flag)
			{
				this.ActionButtonPressedQuestGroup(listedQuestLineUI, false);
			}
			else
			{
				this.ActionButtonPressed(listedQuestLineUI, false);
			}
		}
		this.grid.Reposition();
		if (this.scrollView != null)
		{
			this.scrollView.ResetPosition();
		}
	}

	// Token: 0x06005395 RID: 21397 RVA: 0x001AF158 File Offset: 0x001AD358
	private IEnumerator RemoveQuestLineFromLog()
	{
		if (this._currentlySelected != null)
		{
			yield return Coroutines.Run(StoryLog.Instance.RemoveQuestLineFromLog(this._currentlySelected.questLine));
			this.SetScreen(this._screenState, true);
		}
		yield break;
	}

	// Token: 0x06005396 RID: 21398 RVA: 0x001AF174 File Offset: 0x001AD374
	private void SetCanCollapseDescription(bool value)
	{
		this._canCollapseDescription = value;
		if (this.collapseButton != null)
		{
			this.collapseButton.SetActive(value);
		}
		this.descriptionExpanded = !value;
	}

	// Token: 0x06005397 RID: 21399 RVA: 0x001AF1B0 File Offset: 0x001AD3B0
	private void ActionButtonPressedQuestGroup(ListedQuestLineUI listed, bool isLocked)
	{
		if (null != this._currentlySelected)
		{
			this._currentlySelected.Unhighlight();
		}
		this._currentlySelected = listed;
		this.removeButton.SetActive(false);
		if (null != this._currentlySelected)
		{
			this.questInfo.SetActive(true);
			this.DisplayInfo(this._currentlySelected.questLine.LocalizedGroupName, this._currentlySelected.questLine.LocalizedGroupDescription);
			this._currentlySelected.Highlight();
			this.SetCanCollapseDescription(false);
		}
	}

	// Token: 0x06005398 RID: 21400 RVA: 0x001AF244 File Offset: 0x001AD444
	private void ActionButtonPressed(ListedQuestLineUI listed, bool isLocked)
	{
		if (null != this._currentlySelected)
		{
			this._currentlySelected.Unhighlight();
		}
		this._currentlySelected = listed;
		if (null != this._currentlySelected && this._screenState == QuestLine.eType.Side)
		{
			this.removeButton.SetActive(true);
		}
		else
		{
			this.removeButton.SetActive(false);
		}
		this.SetCanCollapseDescription(true);
		if (null != this._currentlySelected)
		{
			if (CharacterManager.Instance.CurrentCharacter != null && this._currentlySelected.questLine != null)
			{
				CharacterRecordEntryProgressFlags progressFlagsRecord = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
				if (progressFlagsRecord.newQuests.Remove(this._currentlySelected.questLine.Id))
				{
					EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.viewQuestLine, this._currentlySelected.questLine));
					CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, true, false);
					this._currentlySelected.UpdateNewBanner();
				}
			}
			this.questInfo.SetActive(true);
			if (this.basicInfo != null)
			{
				this.basicInfo.SetActive(false);
			}
			if (this.detailedInfo != null)
			{
				this.detailedInfo.SetActive(false);
			}
			TaskBase highestPriorityTaskBase = StoryPrereqs.GetHighestPriorityTaskBase(this._currentlySelected.questLine);
			string description = (highestPriorityTaskBase != null) ? highestPriorityTaskBase.Briefing : this._currentlySelected.questLine.DefaultTask;
			if (null != this.imageDisplay)
			{
				if (highestPriorityTaskBase.DisplayInfo != null)
				{
					this.imageDisplay.SetUpPOI(highestPriorityTaskBase.DisplayInfo);
				}
				else
				{
					this.SetCanCollapseDescription(false);
				}
			}
			else if (null != this.dungeonImage)
			{
				QuestGiver questGiver = listed.questGiver;
				if (questGiver.POI != null && !string.IsNullOrEmpty(questGiver.POI.DungeonImage))
				{
					this.dungeonImage.gameObject.SetActive(true);
					this.dungeonImage.LoadMainTexture(questGiver.POI.DungeonImage);
				}
			}
			this.DisplayInfo(this._currentlySelected.questLine.DisplayName, description);
			if (this.questProgress != null)
			{
				this.questProgress.gameObject.SetActive(true);
				this.questProgress.SetUpXP(this._currentlySelected.questLine, 0);
			}
			if (highestPriorityTaskBase != null)
			{
				QuestDifficulty firstDifficulty = highestPriorityTaskBase.GetFirstDifficulty();
				int num = (firstDifficulty == null) ? 0 : firstDifficulty.DungeonId;
				DungeonModel dungeonModel = (num == 0) ? null : DungeonCatalog.Instance.GetModel(num);
				if (null != dungeonModel)
				{
					this.numPlayers.SetNumPlayers(dungeonModel.maxCharacters);
				}
				else
				{
					this.numPlayers.SetNumPlayers(1);
				}
			}
			else
			{
				this.numPlayers.SetNumPlayers(1);
			}
			this._currentlySelected.Highlight();
		}
	}

	// Token: 0x06005399 RID: 21401 RVA: 0x001AF550 File Offset: 0x001AD750
	private void SetScreen(QuestLine.eType newScreen, bool forceRefresh)
	{
		if (this._screenState == newScreen && !forceRefresh)
		{
			return;
		}
		if (this._screenState != newScreen)
		{
			QuestLine.eType lastState = this._screenState;
			base.PushStackAction(delegate
			{
				this.SetScreen(lastState);
			});
		}
		this._screenState = newScreen;
		this._currentlySelected = null;
		this.removeButton.SetActive(false);
		this.questInfo.SetActive(false);
		if (this.questProgress != null)
		{
			this.questProgress.gameObject.SetActive(false);
		}
		List<QuestLine> currentQuestLinesInLog = StoryLogQuery.GetCurrentQuestLinesInLog(new QuestLine.eType?(this._screenState), null);
		if (this._screenState == QuestLine.eType.Side)
		{
			List<QuestLine> currentQuestLinesInLog2 = StoryLogQuery.GetCurrentQuestLinesInLog(new QuestLine.eType?(QuestLine.eType.Daily), null);
			if (currentQuestLinesInLog2 != null)
			{
				currentQuestLinesInLog.AddRange(currentQuestLinesInLog2);
			}
			List<QuestLine> currentQuestLinesInLog3 = StoryLogQuery.GetCurrentQuestLinesInLog(new QuestLine.eType?(QuestLine.eType.Battle), null);
			if (currentQuestLinesInLog3 != null)
			{
				currentQuestLinesInLog.AddRange(currentQuestLinesInLog3);
			}
		}
		this.ShowQuestLineChoices(currentQuestLinesInLog);
		if (this.OnScreenSwitched != null)
		{
			this.OnScreenSwitched(this._screenState);
		}
	}

	// Token: 0x0600539A RID: 21402 RVA: 0x001AF664 File Offset: 0x001AD864
	public void ToggleDescriptionExpansion()
	{
		if (!this._canCollapseDescription)
		{
			return;
		}
		this.descriptionExpanded = !this.descriptionExpanded;
		if (this.basicInfo != null)
		{
			this.basicInfo.SetActive(false);
		}
		if (this.detailedInfo != null)
		{
			this.detailedInfo.SetActive(false);
		}
		this.SetExpansionState();
	}

	// Token: 0x0600539B RID: 21403 RVA: 0x001AF6CC File Offset: 0x001AD8CC
	private void SetExpansionState()
	{
		if (this.detailedInfo != null && !this.descriptionExpanded)
		{
			this.detailedInfo.SetActive(true);
		}
		else if (this.basicInfo != null && this.basicDescription != null)
		{
			this.basicInfo.SetActive(true);
		}
	}

	// Token: 0x0600539C RID: 21404 RVA: 0x001AF734 File Offset: 0x001AD934
	private void DisplayInfo(string title, string description)
	{
		this.questTitle.LiteralText = title;
		if (this.questTitleExpanded != null)
		{
			this.questTitleExpanded.LiteralText = title;
		}
		if (this.questDescription != null)
		{
			this.questDescription.LiteralText = description;
		}
		if (this.basicDescription != null)
		{
			this.basicDescription.LiteralText = description;
		}
		this.SetExpansionState();
	}

	// Token: 0x0600539D RID: 21405 RVA: 0x001AF7AC File Offset: 0x001AD9AC
	private static void CreateQuestLogHUD()
	{
		if (null == StoryQuestLogHUDLogic._questLog && UIHierarchyHelper.Instance != null)
		{
			if (GlobalStoryData.Instance.questLogUI == null)
			{
				DebugSystem.LogError("Missing Quest Log Prefab!");
				return;
			}
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(GlobalStoryData.Instance.questLogUI.PathWithoutExtension, UIHierarchyHelper.eUIType.NewPanel, null, false);
			if (null != gameObject)
			{
				StoryQuestLogHUDLogic._questLog = gameObject.GetComponent<StoryQuestLogHUDLogic>();
			}
		}
	}

	// Token: 0x0400580D RID: 22541
	public UIScrollView scrollView;

	// Token: 0x0400580E RID: 22542
	public GameObject removeButton;

	// Token: 0x0400580F RID: 22543
	public UIGrid grid;

	// Token: 0x04005810 RID: 22544
	[Tutorial("Close Button", null, null, true, -1, null)]
	public CloseButtonController closeController;

	// Token: 0x04005811 RID: 22545
	public UILabel questTitle;

	// Token: 0x04005812 RID: 22546
	public UILabel questTitleExpanded;

	// Token: 0x04005813 RID: 22547
	public UILabel staminaLabel;

	// Token: 0x04005814 RID: 22548
	public UILabel levelLabel;

	// Token: 0x04005815 RID: 22549
	public UILabel lengthLabel;

	// Token: 0x04005816 RID: 22550
	[NonSerialized]
	public bool descriptionExpanded;

	// Token: 0x04005817 RID: 22551
	private bool _canCollapseDescription = true;

	// Token: 0x04005818 RID: 22552
	public GameObject collapseButton;

	// Token: 0x04005819 RID: 22553
	public GameObject basicInfo;

	// Token: 0x0400581A RID: 22554
	public GameObject detailedInfo;

	// Token: 0x0400581B RID: 22555
	public UILabel basicDescription;

	// Token: 0x0400581C RID: 22556
	public UILabel questDescription;

	// Token: 0x0400581D RID: 22557
	public GameObject questInfo;

	// Token: 0x0400581E RID: 22558
	public GameObject dungeonInfo;

	// Token: 0x0400581F RID: 22559
	public UISprite questImage;

	// Token: 0x04005820 RID: 22560
	public UITextureAsync dungeonImage;

	// Token: 0x04005821 RID: 22561
	public UITextureAsync characterImage;

	// Token: 0x04005822 RID: 22562
	public StoryQuestProgressHUDLogic questProgress;

	// Token: 0x04005823 RID: 22563
	public StoryQuestNumPlayers numPlayers;

	// Token: 0x04005824 RID: 22564
	public StoryQuestLogImageDisplay imageDisplay;

	// Token: 0x04005825 RID: 22565
	public bool tabBGValuesFromController;

	// Token: 0x04005826 RID: 22566
	public Color tabBGSelectedColor;

	// Token: 0x04005827 RID: 22567
	public Color tabBGSelectedDisabledColor;

	// Token: 0x04005828 RID: 22568
	public Color tabBGNormalColor;

	// Token: 0x04005829 RID: 22569
	public Color tabBGNormalDisabledColor;

	// Token: 0x0400582A RID: 22570
	public Color labelNormalColor = new Color(0.1764706f, 0.7176471f, 0.95686275f);

	// Token: 0x0400582B RID: 22571
	public Color labelSelectColor = Color.white;

	// Token: 0x0400582C RID: 22572
	[SerializeField]
	[HideInInspector]
	private ResourcesReference _questLineSelectUI = new ResourcesReference();

	// Token: 0x0400582D RID: 22573
	private ListedQuestLineUI _currentlySelected;

	// Token: 0x0400582E RID: 22574
	private static StoryQuestLogHUDLogic _questLog;

	// Token: 0x0400582F RID: 22575
	private QuestLine.eType _screenState;

	// Token: 0x04005830 RID: 22576
	private static bool _attemptingToShowQuestLog;
}
