using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000970 RID: 2416
public class DungeonDifficultyHUDLogic : MonoBehaviour
{
	// Token: 0x17000C0C RID: 3084
	// (get) Token: 0x060048E6 RID: 18662 RVA: 0x001780B8 File Offset: 0x001762B8
	public QuestDifficulty.QuestDifficultyType Difficulty
	{
		get
		{
			return DungeonSetupManager.Instance.TaskDifficulty;
		}
	}

	// Token: 0x17000C0D RID: 3085
	// (get) Token: 0x060048E7 RID: 18663 RVA: 0x001780C4 File Offset: 0x001762C4
	public TaskBase Task
	{
		get
		{
			return this._taskBase;
		}
	}

	// Token: 0x060048E8 RID: 18664 RVA: 0x001780CC File Offset: 0x001762CC
	private void OnDestroy()
	{
		DungeonDifficultyHUDLogic._dungeonEntry = null;
	}

	// Token: 0x060048E9 RID: 18665 RVA: 0x001780D4 File Offset: 0x001762D4
	public static void StartDungeonDifficultyForHost(TaskBase taskBase)
	{
		DungeonDifficultyHUDLogic dungeonDifficultyHUD = DungeonDifficultyHUDLogic.GetDungeonDifficultyHUD();
		GameObject gameObject = (!(null != dungeonDifficultyHUD)) ? null : dungeonDifficultyHUD.gameObject;
		if (null != gameObject)
		{
			NGUITools.SetActive(gameObject, true);
			dungeonDifficultyHUD.SetUpUIForHost(taskBase);
		}
	}

	// Token: 0x060048EA RID: 18666 RVA: 0x0017811C File Offset: 0x0017631C
	public static GameObject StartDungeonDifficultyForMultiplayerNonHost(TaskBase taskBase, QuestDifficulty.QuestDifficultyType difficulty, DungeonModel dungeon)
	{
		NGUITools.SetActive(DungeonDifficultyHUDLogic.GetDungeonDifficultyHUD().gameObject, true);
		DungeonDifficultyHUDLogic.GetDungeonDifficultyHUD().SetUpUIForMultiplayerNonHost(taskBase, difficulty, dungeon);
		return DungeonDifficultyHUDLogic._dungeonEntry.gameObject;
	}

	// Token: 0x060048EB RID: 18667 RVA: 0x00178150 File Offset: 0x00176350
	public void AcceptTask()
	{
		this._dungeonReadyUI.OnEnterDungeon();
	}

	// Token: 0x060048EC RID: 18668 RVA: 0x00178160 File Offset: 0x00176360
	public IEnumerator AcceptTaskAndStartDungeon()
	{
		yield return Coroutines.Run(StoryLog.Instance.AcceptTask(this._taskBase, new QuestDifficulty.QuestDifficultyType?(DungeonSetupManager.Instance.TaskDifficulty), "false"));
		yield break;
	}

	// Token: 0x060048ED RID: 18669 RVA: 0x0017817C File Offset: 0x0017637C
	public void SetUpUIForMultiplayerNonHost(TaskBase taskBase, QuestDifficulty.QuestDifficultyType diffT, DungeonModel dungeon)
	{
		this._taskBase = taskBase;
		QuestDifficulty diff = (taskBase == null) ? null : taskBase.GetDifficulty(new QuestDifficulty.QuestDifficultyType?(diffT));
		this._dungeonReadyUI = base.GetComponent<DungeonReadyUI>();
		this._dungeonReadyUI.Mode = DungeonReadyUI.eMode.MultiplayerJoin;
		this._dungeonReadyUI.SetDungeonModel(dungeon, -1, diff);
		this.difficultySelectionHUDLogic.SetDifficultySelectionForMultiplayerNonHost(this._dungeonReadyUI, diffT);
		if (taskBase != null)
		{
			this.SetupGuaranteedLootOrQuestProgress(diff, StoryDataInterface.FindQuestLineForTask(taskBase));
		}
	}

	// Token: 0x060048EE RID: 18670 RVA: 0x001781F4 File Offset: 0x001763F4
	private void SetUpUIForHost(TaskBase taskBase)
	{
		this._taskBase = taskBase;
		this._dungeonReadyUI = base.GetComponent<DungeonReadyUI>();
		this._dungeonReadyUI.Mode = DungeonReadyUI.eMode.Host;
		this.difficultySelectionHUDLogic.StartDifficultySelectionForHost(this._taskBase, this._dungeonReadyUI);
		QuestLine questLine = StoryDataInterface.FindQuestLineForTask(taskBase);
		if (this.questLineName != null)
		{
			this.questLineName.LiteralText = questLine.DisplayName;
		}
		QuestDifficulty.QuestDifficultyType difficulty = this.Difficulty;
		QuestDifficulty difficulty2 = taskBase.GetDifficulty(new QuestDifficulty.QuestDifficultyType?(difficulty));
		DungeonModel model = DungeonCatalog.Instance.GetModel(difficulty2.DungeonId);
		this.dungeonPower.SetUp(model, difficulty);
		this.actionButton.text = "ID_UI_START";
		if (this.dungeonStats != null)
		{
			this.dungeonStats.SetActive(true);
		}
		if (this.dungeonMonsterDetails != null)
		{
			this.dungeonMonsterDetails.SetActive(false);
		}
		if (this.taskBriefingInfo != null)
		{
			this.taskBriefingInfo.SetActive(false);
		}
		this.taskDifficultySetting.SetActive(true);
		this.dungeonLoot.SetActive(true);
		this.dungeonSpirits.SetActive(true);
		this.SetupGuaranteedLootOrQuestProgress(difficulty2, questLine);
	}

	// Token: 0x060048EF RID: 18671 RVA: 0x00178328 File Offset: 0x00176528
	private void SetupGuaranteedLootOrQuestProgress(QuestDifficulty diff, QuestLine questLine)
	{
		if (diff.Rewards.Count > 0 || questLine.XpRequired <= 1)
		{
			if (this.guaranteedLootContainer != null)
			{
				this.guaranteedLootContainer.SetActive(true);
			}
			if (this.questProgress != null)
			{
				this.questProgress.gameObject.SetActive(false);
			}
		}
		else
		{
			if (this.guaranteedLootContainer != null)
			{
				this.guaranteedLootContainer.SetActive(false);
			}
			if (this.questProgress != null)
			{
				this.questProgress.gameObject.SetActive(true);
				this.questProgress.SetUpXP(questLine, (diff == null) ? 1 : diff.Xp);
			}
		}
		if (this._dungeonReadyUI != null && this._dungeonReadyUI.countdown != null)
		{
			ActiveFusionOpportunity activeFusionOpportunity;
			if (OpportunityController.GetSparxOpportunityManager().ActiveOpportunitiesByQuestLine.TryGetValue(questLine, out activeFusionOpportunity))
			{
				this._dungeonReadyUI.countdown.gameObject.SetActive(true);
				this._dungeonReadyUI.countdown.SetExpiration(string.Empty, activeFusionOpportunity.ExpiresAt, "ID_UI_EXPIRED");
			}
			else
			{
				this._dungeonReadyUI.countdown.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060048F0 RID: 18672 RVA: 0x00178484 File Offset: 0x00176684
	private static DungeonDifficultyHUDLogic GetDungeonDifficultyHUD()
	{
		if (null == DungeonDifficultyHUDLogic._dungeonEntry)
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(GlobalStoryData.Instance.dungeonDifficultySelectionUI.PathWithoutExtension, UIHierarchyHelper.eUIType.NewPanel, null, false);
			if (null != gameObject)
			{
				DungeonDifficultyHUDLogic._dungeonEntry = gameObject.GetComponent<DungeonDifficultyHUDLogic>();
			}
		}
		return DungeonDifficultyHUDLogic._dungeonEntry;
	}

	// Token: 0x04004E13 RID: 19987
	private DungeonReadyUI _dungeonReadyUI;

	// Token: 0x04004E14 RID: 19988
	public UILabel actionButton;

	// Token: 0x04004E15 RID: 19989
	public GameObject dungeonStats;

	// Token: 0x04004E16 RID: 19990
	public GameObject dungeonMonsterDetails;

	// Token: 0x04004E17 RID: 19991
	public GameObject taskBriefingInfo;

	// Token: 0x04004E18 RID: 19992
	public GameObject taskDifficultySetting;

	// Token: 0x04004E19 RID: 19993
	public GameObject dungeonLoot;

	// Token: 0x04004E1A RID: 19994
	public GameObject dungeonSpirits;

	// Token: 0x04004E1B RID: 19995
	public DungeonDifficultySelectionHUDLogic difficultySelectionHUDLogic;

	// Token: 0x04004E1C RID: 19996
	public StoryQuestProgressHUDLogic questProgress;

	// Token: 0x04004E1D RID: 19997
	public GameObject guaranteedLootContainer;

	// Token: 0x04004E1E RID: 19998
	public DungeonPowerDisplayHUDLogic dungeonPower;

	// Token: 0x04004E1F RID: 19999
	public UILabel questLineName;

	// Token: 0x04004E20 RID: 20000
	private TaskBase _taskBase;

	// Token: 0x04004E21 RID: 20001
	private static DungeonDifficultyHUDLogic _dungeonEntry;
}
