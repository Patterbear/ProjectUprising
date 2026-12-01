using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000971 RID: 2417
[Tutorial("Dungeon Difficulty Screen", null, null, false, -1, null)]
public class DungeonDifficultySelectionHUDLogic : MonoBehaviour
{
	// Token: 0x17000C0E RID: 3086
	// (set) Token: 0x060048F2 RID: 18674 RVA: 0x001784F4 File Offset: 0x001766F4
	public QuestDifficulty.QuestDifficultyType ChangeDifficulty
	{
		set
		{
			if (DungeonSetupManager.Instance.Task != null)
			{
				QuestDifficulty difficulty = DungeonSetupManager.Instance.Task.GetDifficulty(new QuestDifficulty.QuestDifficultyType?(value));
				if (difficulty != null)
				{
					DungeonSetupManager.Instance.TaskDifficulty = difficulty.DifficultyType;
					this.dungeonReadyUI.SetDifficulty(DungeonSetupManager.Instance.Task, difficulty);
				}
			}
			this.SetWidgets();
		}
	}

	// Token: 0x060048F3 RID: 18675 RVA: 0x00178558 File Offset: 0x00176758
	private void Awake()
	{
		this._pulseTween = new UITweenActivator(base.gameObject, 0, true);
		if (this.shine != null)
		{
			this.shine.SetActive(false);
		}
	}

	// Token: 0x060048F4 RID: 18676 RVA: 0x00178598 File Offset: 0x00176798
	private IEnumerator Start()
	{
		if (this.shine != null)
		{
			yield return base.StartCoroutine(UIHierarchyHelper.Instance.WaitForLoadAndPlace());
			this.shine.SetActive(true);
			this._pulseTween.PlayForward();
		}
		yield break;
	}

	// Token: 0x060048F5 RID: 18677 RVA: 0x001785B4 File Offset: 0x001767B4
	public void ChangeDifficultyFromTab(QuestDifficulty.QuestDifficultyType newDifficulty)
	{
		if (DungeonSetupManager.Instance == null || DungeonSetupManager.Instance.Task == null)
		{
			return;
		}
		if (this._isHost & DungeonDifficultySelectionHUDLogic.DoesTaskHaveDifficultySetting(DungeonSetupManager.Instance.Task, newDifficulty))
		{
			this.ChangeDifficulty = newDifficulty;
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.DungeonDifficultyButtonPressed));
		}
	}

	// Token: 0x060048F6 RID: 18678 RVA: 0x00178610 File Offset: 0x00176810
	public void IncreaseDifficulty()
	{
		this.ChangeDifficulty = DungeonDifficultySelectionHUDLogic.FindNextDifficulty(DungeonSetupManager.Instance.Task, DungeonSetupManager.Instance.TaskDifficulty, true);
		this._pulseTween.SetDelayTime(0f);
		this._pulseTween.PlayForward();
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.DungeonDifficultyButtonPressed));
	}

	// Token: 0x060048F7 RID: 18679 RVA: 0x00178668 File Offset: 0x00176868
	public void DecreaseDifficulty()
	{
		this.ChangeDifficulty = DungeonDifficultySelectionHUDLogic.FindNextDifficulty(DungeonSetupManager.Instance.Task, DungeonSetupManager.Instance.TaskDifficulty, false);
		this._pulseTween.SetDelayTime(0f);
		this._pulseTween.PlayForward();
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.DungeonDifficultyButtonPressed));
	}

	// Token: 0x060048F8 RID: 18680 RVA: 0x001786C0 File Offset: 0x001768C0
	public void StartDifficultySelectionForHost(TaskBase task, DungeonReadyUI ui)
	{
		this._isHost = true;
		this.dungeonReadyUI = ui;
		DungeonSetupManager.Instance.Task = task;
		DungeonSetupManager.Instance.TaskDifficulty = QuestDifficulty.QuestDifficultyType.Unknown;
		this.ChangeDifficulty = this.FindStartingDifficultyForHost();
	}

	// Token: 0x060048F9 RID: 18681 RVA: 0x00178700 File Offset: 0x00176900
	public void SetDifficultySelectionForMultiplayerNonHost(DungeonReadyUI ui, QuestDifficulty.QuestDifficultyType difficulty)
	{
		this._isHost = false;
		this.dungeonReadyUI = ui;
		this.ChangeDifficulty = difficulty;
	}

	// Token: 0x060048FA RID: 18682 RVA: 0x00178718 File Offset: 0x00176918
	public static bool DoesTaskHaveDifficultySetting(TaskBase task, QuestDifficulty.QuestDifficultyType inputSetting)
	{
		return task != null && task.Difficulties != null && task.Difficulties.ContainsKey(inputSetting);
	}

	// Token: 0x060048FB RID: 18683 RVA: 0x0017873C File Offset: 0x0017693C
	private QuestDifficulty.QuestDifficultyType FindStartingDifficultyForHost()
	{
		return DungeonDifficultySelectionHUDLogic.FindHardestPlayableDifficulty(DungeonSetupManager.Instance.Task);
	}

	// Token: 0x060048FC RID: 18684 RVA: 0x00178750 File Offset: 0x00176950
	public void ToggleTabs(bool enable)
	{
		foreach (DungeonDifficultyTab dungeonDifficultyTab in this.tabs)
		{
			UIButton uibutton = (!(dungeonDifficultyTab == null)) ? dungeonDifficultyTab.GetComponentInChildren<UIButton>() : null;
			if (uibutton != null)
			{
				uibutton.isEnabled = enable;
			}
		}
	}

	// Token: 0x060048FD RID: 18685 RVA: 0x001787A8 File Offset: 0x001769A8
	private void SetTabs(QuestDifficulty.QuestDifficultyType questDifficulty)
	{
		bool flag = true;
		foreach (DungeonDifficultyTab dungeonDifficultyTab in this.tabs)
		{
			if (!DungeonDifficultySelectionHUDLogic.DoesTaskHaveDifficultySetting(DungeonSetupManager.Instance.Task, dungeonDifficultyTab.dungeonDifficulty))
			{
				if (flag)
				{
					dungeonDifficultyTab.button.isEnabled = false;
					dungeonDifficultyTab.SetSelected(false);
				}
				else
				{
					dungeonDifficultyTab.gameObject.SetActive(false);
				}
			}
			else
			{
				flag = false;
				dungeonDifficultyTab.gameObject.SetActive(true);
				if (dungeonDifficultyTab.dungeonDifficulty == questDifficulty)
				{
					dungeonDifficultyTab.SetSelected(true);
				}
				else
				{
					dungeonDifficultyTab.SetSelected(false);
				}
			}
		}
	}

	// Token: 0x060048FE RID: 18686 RVA: 0x0017884C File Offset: 0x00176A4C
	private void SetWidgets()
	{
		if (this.usesSelectArrows)
		{
			if (this._isHost)
			{
				bool active = DungeonSetupManager.Instance.TaskDifficulty != DungeonDifficultySelectionHUDLogic.FindNextDifficulty(DungeonSetupManager.Instance.Task, DungeonSetupManager.Instance.TaskDifficulty, false);
				bool active2 = DungeonSetupManager.Instance.TaskDifficulty != DungeonDifficultySelectionHUDLogic.FindNextDifficulty(DungeonSetupManager.Instance.Task, DungeonSetupManager.Instance.TaskDifficulty, true);
				this.decreaseDifficulty.gameObject.SetActive(active);
				this.increaseDifficulty.gameObject.SetActive(active2);
			}
			else
			{
				this.decreaseDifficulty.gameObject.SetActive(false);
				this.increaseDifficulty.gameObject.SetActive(false);
			}
		}
		else
		{
			this.SetTabs(DungeonSetupManager.Instance.TaskDifficulty);
		}
		if (QuestDifficulty.IsValidDifficultySetting(DungeonSetupManager.Instance.TaskDifficulty))
		{
			this.difficultyLabel.text = string.Format("ID_STORY_TASK_DIFFICULTY_{0}", DungeonSetupManager.Instance.TaskDifficulty.ToString().ToUpper());
		}
		else
		{
			this.difficultyLabel.LiteralText = "----";
		}
	}

	// Token: 0x060048FF RID: 18687 RVA: 0x00178978 File Offset: 0x00176B78
	private static QuestDifficulty.QuestDifficultyType FindNextDifficulty(TaskBase task, QuestDifficulty.QuestDifficultyType inputDifficulty, bool harder)
	{
		if (task == null || task.Difficulties == null || task.Difficulties.Count == 0)
		{
			return QuestDifficulty.QuestDifficultyType.Unknown;
		}
		int num = (!harder) ? -1 : 1;
		QuestDifficulty.QuestDifficultyType questDifficultyType = inputDifficulty + num;
		while (QuestDifficulty.IsValidDifficultySetting(questDifficultyType))
		{
			if (DungeonDifficultySelectionHUDLogic.DoesTaskHaveDifficultySetting(task, questDifficultyType))
			{
				return questDifficultyType;
			}
			questDifficultyType += num;
		}
		return inputDifficulty;
	}

	// Token: 0x06004900 RID: 18688 RVA: 0x001789E0 File Offset: 0x00176BE0
	private static QuestDifficulty.QuestDifficultyType FindHardestPlayableDifficulty(TaskBase task)
	{
		QuestDifficulty.QuestDifficultyType questDifficultyType = DungeonDifficultySelectionHUDLogic.FindNextDifficulty(task, QuestDifficulty.QuestDifficultyType.Unknown, true);
		QuestDifficulty.QuestDifficultyType questDifficultyType2 = questDifficultyType;
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (null == playerController)
		{
			DebugSystem.LogError("DungeonDifficultySelectionHUDLogic.FindHardestPlayableDifficulty() : player controller is null");
			return questDifficultyType;
		}
		StatsComponent stats = playerController.Stats;
		if (null == stats || task.Difficulties == null || task.Difficulties.Count == 0)
		{
			return questDifficultyType;
		}
		while (QuestDifficulty.IsValidDifficultySetting(questDifficultyType))
		{
			if (DungeonDifficultySelectionHUDLogic.DoesTaskHaveDifficultySetting(task, questDifficultyType))
			{
				DungeonModel model = DungeonCatalog.Instance.GetModel(task.Difficulties[questDifficultyType].DungeonId);
				if (null == model)
				{
					DebugSystem.LogError("DungeonDifficultySelectionHUDLogic.FindHardestPlayableDifficulty() : dungeon is null");
					break;
				}
				float dungeonMetaPower = model.GetDungeonMetaPower(model.GetDungeonLevelForPartyWithTask(task), (int)questDifficultyType);
				float num = (float)stats.GetCurrentMetaPower(model.element, 1) * GlobalBalanceData.Instance.autoDifficultyMPMultiplier;
				if (dungeonMetaPower > num)
				{
					break;
				}
				questDifficultyType2 = questDifficultyType;
			}
			questDifficultyType++;
		}
		if (questDifficultyType2 == QuestDifficulty.QuestDifficultyType.Normal)
		{
			return DungeonDifficultySelectionHUDLogic.FindNextDifficulty(task, questDifficultyType2, true);
		}
		return questDifficultyType2;
	}

	// Token: 0x04004E22 RID: 20002
	private DungeonReadyUI dungeonReadyUI;

	// Token: 0x04004E23 RID: 20003
	public UILabel difficultyLabel;

	// Token: 0x04004E24 RID: 20004
	public UIButton decreaseDifficulty;

	// Token: 0x04004E25 RID: 20005
	public UIButton increaseDifficulty;

	// Token: 0x04004E26 RID: 20006
	public bool usesSelectArrows = true;

	// Token: 0x04004E27 RID: 20007
	public GameObject shine;

	// Token: 0x04004E28 RID: 20008
	[Tutorial("Tabs", "SelectDifficultyTab", "EditDifficulty", true, -1, null)]
	public DungeonDifficultyTab[] tabs;

	// Token: 0x04004E29 RID: 20009
	private UITweenActivator _pulseTween;

	// Token: 0x04004E2A RID: 20010
	private bool _isHost;
}
