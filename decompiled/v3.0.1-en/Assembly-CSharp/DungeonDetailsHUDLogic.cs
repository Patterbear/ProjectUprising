using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200096F RID: 2415
[Tutorial("Mission Description", null, null, false, -1, null)]
public class DungeonDetailsHUDLogic : MonoBehaviour
{
	// Token: 0x060048DD RID: 18653 RVA: 0x00177B28 File Offset: 0x00175D28
	public static void StartDungeonDetails(TaskBase task)
	{
		DungeonModel dungeon = null;
		QuestDifficulty questDifficulty = null;
		if (task != null)
		{
			questDifficulty = task.GetDifficulty(null);
			int id = (questDifficulty == null) ? 0 : questDifficulty.DungeonId;
			dungeon = DungeonCatalog.Instance.GetModel(id);
		}
		if (GlobalStoryData.Instance.missionDetailsIsPopUp)
		{
			if (string.Empty != GlobalStoryData.Instance.missionDetailsUI.PathWithoutExtension)
			{
				GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(GlobalStoryData.Instance.missionDetailsUI.PathWithoutExtension, UIHierarchyHelper.eUIType.None, null, false);
				if (gameObject != null)
				{
					DungeonDetailsHUDLogic dungeonDetailsHUDLogic = gameObject.GetComponent<DungeonDetailsHUDLogic>();
					dungeonDetailsHUDLogic.ShowBriefing(StoryDataInterface.FindQuestLineForTask(task), task, questDifficulty, dungeon);
				}
			}
		}
		else
		{
			DungeonDetailsHUDLogic dungeonDetailsHUDLogic = DungeonDetailsHUDLogic.GetDungeonDetailsHUD();
			if (dungeonDetailsHUDLogic != null)
			{
				dungeonDetailsHUDLogic.ShowBriefing(StoryDataInterface.FindQuestLineForTask(task), task, questDifficulty, dungeon);
				NGUITools.SetActive(dungeonDetailsHUDLogic.gameObject, true);
			}
		}
	}

	// Token: 0x060048DE RID: 18654 RVA: 0x00177C1C File Offset: 0x00175E1C
	public void OnAcceptTaskButtonPressed()
	{
		if (this._dungeon == null)
		{
			this.closeButtonController.OnExitButtonClick();
		}
		DungeonDetailsHUDLogic.StartTaskOrProceedToDungeonDifficulty(this._taskBase, this._dungeon);
	}

	// Token: 0x060048DF RID: 18655 RVA: 0x00177C4C File Offset: 0x00175E4C
	private void setAcceptLocked(bool isLocked)
	{
		if (this.acceptContainer != null)
		{
			this.acceptContainer.SetActive(!isLocked);
		}
		if (this.acceptLockedContainer != null)
		{
			this.acceptLockedContainer.SetActive(isLocked);
		}
	}

	// Token: 0x060048E0 RID: 18656 RVA: 0x00177C8C File Offset: 0x00175E8C
	public static FusionWorld GetWorldInfoByDungeonModel(QuestLine line)
	{
		if (line.QuestGiver.Type == QuestGiver.eType.World)
		{
			FusionSectorRoot sectorRoot = SectorMapHelper.GetSectorRoot();
			if (sectorRoot != null && sectorRoot.WorldsById.ContainsKey(line.QuestGiver.WorldID))
			{
				return sectorRoot.WorldsById[line.QuestGiver.WorldID];
			}
		}
		return null;
	}

	// Token: 0x060048E1 RID: 18657 RVA: 0x00177CEC File Offset: 0x00175EEC
	private void ShowBriefing(QuestLine line, TaskBase task, QuestDifficulty diff, DungeonModel dungeon)
	{
		if (task != null)
		{
			this._taskBase = task;
			this.imageDisplay.SetUpPOI(task.DisplayInfo);
			if (this.questLineName != null)
			{
				this.questLineName.LiteralText = line.DisplayName;
			}
			if (this.defaultTask != null)
			{
				this.defaultTask.LiteralText = line.DefaultTask;
			}
			this.taskBriefing.LiteralText = this._taskBase.Briefing;
			if (dungeon != null)
			{
				this._dungeon = dungeon;
				if (this.numPlayers != null)
				{
					this.numPlayers.SetNumPlayers(dungeon.maxCharacters);
				}
				bool flag = global::PlayerManager.LocalPlayerController().Stats.Level < task.Line.DungeonMinLevel;
				if (this.questLevelReq != null)
				{
					this.setAcceptLocked(flag);
					this.questLevelReq.SetLiteralText(this._dungeon.GetDungeonLevelForPartyWithTask(task).ToString());
					if (flag)
					{
						this.questLevelReq.color = GlobalUIData.Instance.genericRed;
					}
				}
				this._dungeonReadyUI = base.GetComponent<DungeonReadyUI>();
				if (this._dungeonReadyUI != null)
				{
					this._dungeonReadyUI.SetDungeonModel(this._dungeon, -1, diff);
				}
				ActiveFusionOpportunity activeFusionOpportunity;
				if (OpportunityController.GetSparxOpportunityManager().ActiveOpportunitiesByQuestLine.TryGetValue(line, out activeFusionOpportunity))
				{
					if (this._dungeonReadyUI != null && this._dungeonReadyUI.countdown != null)
					{
						this._dungeonReadyUI.countdown.gameObject.SetActive(true);
						this._dungeonReadyUI.countdown.SetExpiration(string.Empty, activeFusionOpportunity.ExpiresAt, "ID_UI_EXPIRED");
					}
					if (this.stars != null)
					{
						this.stars.gameObject.SetActive(true);
						this.stars.SetStars(activeFusionOpportunity.Opportunity.Rarity);
					}
				}
				else
				{
					if (this._dungeonReadyUI != null && this._dungeonReadyUI.countdown != null)
					{
						this._dungeonReadyUI.countdown.gameObject.SetActive(false);
					}
					if (this.stars != null)
					{
						this.stars.gameObject.SetActive(false);
					}
				}
				if (this.dungeonMonsterDetails != null)
				{
					this.dungeonMonsterDetails.DisplayMonsters(this._dungeon);
				}
			}
			if (this.questProgress != null)
			{
				this.questProgress.SetUpXP(line, diff.Xp);
			}
			SectorMapContentDescriptor sectorMapContentDescriptor = new SectorMapContentDescriptor();
			SectorMapHelper.CheckQuestForContent(line, ref sectorMapContentDescriptor);
			SectorMapIcon anyIcon = sectorMapContentDescriptor.GetAnyIcon();
			this.missionTypeIcon.spriteName = anyIcon.icon;
			this.missionTypeIcon.color = anyIcon.color;
			this.missionTypeLabel.text = anyIcon.text;
			this.missionTypeLabel.color = anyIcon.color;
		}
	}

	// Token: 0x060048E2 RID: 18658 RVA: 0x00178000 File Offset: 0x00176200
	private static void StartTaskOrProceedToDungeonDifficulty(TaskBase task, DungeonModel dungeon)
	{
		if (dungeon != null)
		{
			DungeonDifficultyHUDLogic.StartDungeonDifficultyForHost(task);
		}
		else
		{
			Coroutines.Run(StoryLog.Instance.AcceptTask(task, null, "false"));
		}
	}

	// Token: 0x060048E3 RID: 18659 RVA: 0x00178044 File Offset: 0x00176244
	private static DungeonDetailsHUDLogic GetDungeonDetailsHUD()
	{
		if (null == DungeonDetailsHUDLogic._missionDetailsHud)
		{
			if (GlobalStoryData.Instance.missionDetailsUI == null)
			{
				return null;
			}
			GameObject newUI = TransitionFactory.CreateWipeTransition(WipeTransitionUIController.eDirection.RightToLeft, GlobalStoryData.Instance.missionDetailsUI.PathWithoutExtension).NewUI;
			if (null != newUI)
			{
				DungeonDetailsHUDLogic._missionDetailsHud = newUI.GetComponent<DungeonDetailsHUDLogic>();
			}
		}
		return DungeonDetailsHUDLogic._missionDetailsHud;
	}

	// Token: 0x04004E00 RID: 19968
	public UILabel taskBriefing;

	// Token: 0x04004E01 RID: 19969
	public DungeonMonstersHUDLogic dungeonMonsterDetails;

	// Token: 0x04004E02 RID: 19970
	public CloseButtonController closeButtonController;

	// Token: 0x04004E03 RID: 19971
	public StoryQuestProgressHUDLogic questProgress;

	// Token: 0x04004E04 RID: 19972
	public UILabel defaultTask;

	// Token: 0x04004E05 RID: 19973
	public UILabel questLineName;

	// Token: 0x04004E06 RID: 19974
	public UILabel questLevelReq;

	// Token: 0x04004E07 RID: 19975
	public UIRarityStars stars;

	// Token: 0x04004E08 RID: 19976
	public GameObject acceptContainer;

	// Token: 0x04004E09 RID: 19977
	public GameObject acceptLockedContainer;

	// Token: 0x04004E0A RID: 19978
	public StoryQuestNumPlayers numPlayers;

	// Token: 0x04004E0B RID: 19979
	public StoryQuestLogImageDisplay imageDisplay;

	// Token: 0x04004E0C RID: 19980
	public UILabel missionTypeLabel;

	// Token: 0x04004E0D RID: 19981
	public UISprite missionTypeIcon;

	// Token: 0x04004E0E RID: 19982
	[Tutorial("Start Button", null, null, true, -1, null)]
	public UIButton startButton;

	// Token: 0x04004E0F RID: 19983
	private TaskBase _taskBase;

	// Token: 0x04004E10 RID: 19984
	private DungeonModel _dungeon;

	// Token: 0x04004E11 RID: 19985
	private DungeonReadyUI _dungeonReadyUI;

	// Token: 0x04004E12 RID: 19986
	private static DungeonDetailsHUDLogic _missionDetailsHud;
}
