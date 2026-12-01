using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AA1 RID: 2721
public class StoryQuestProgressHUDLogic : MonoBehaviour
{
	// Token: 0x060053A5 RID: 21413 RVA: 0x001AFAD0 File Offset: 0x001ADCD0
	public bool SetUpMenuItem(QuestLine line, StoryQuestProgressHUDLogic.DungeonStatus.eQuestState dungeonQuestStatus)
	{
		if (null == line)
		{
			return false;
		}
		this.continuousXPBarData.container.SetActive(false);
		this.checkMarks.container.SetActive(false);
		if (this.rewards.container != null)
		{
			this.rewards.container.SetActive(false);
		}
		this.dungeonStatus.DisableAll();
		if (this.dungeonStatus != null && (line.XpRequired <= 1 || dungeonQuestStatus == StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.LOCKED))
		{
			this.dungeonStatus.Enable(dungeonQuestStatus);
		}
		else
		{
			this.InternalSetupXP(line, 0);
		}
		return this.continuousXPBarData.container.activeSelf || this.checkMarks.container.activeSelf || (this.rewards.container != null && this.rewards.container.activeSelf);
	}

	// Token: 0x060053A6 RID: 21414 RVA: 0x001AFBCC File Offset: 0x001ADDCC
	public void SetUpXP(QuestLine line, int taskXP)
	{
		if (null == line)
		{
			return;
		}
		this.continuousXPBarData.container.SetActive(false);
		this.checkMarks.container.SetActive(false);
		if (this.rewards.container != null)
		{
			this.rewards.container.SetActive(false);
		}
		this.dungeonStatus.DisableAll();
		this.InternalSetupXP(line, taskXP);
	}

	// Token: 0x060053A7 RID: 21415 RVA: 0x001AFC44 File Offset: 0x001ADE44
	private void InternalSetupXP(QuestLine line, int taskXP)
	{
		int questLineXPAccrued = StoryLogQuery.GetQuestLineXPAccrued(line);
		if (line.XpRequired > 10)
		{
			this.continuousXPBarData.container.SetActive(true);
			this.continuousXPBarData.numericalValue.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				questLineXPAccrued,
				line.XpRequired
			});
			this.continuousXPBarData.foregroundBar.value = ((line.XpRequired <= 0) ? 0f : Mathf.Clamp01((float)questLineXPAccrued / (float)line.XpRequired));
			if (this.continuousXPBarData.foregroundPredictBar != null)
			{
				this.continuousXPBarData.foregroundPredictBar.value = ((line.XpRequired <= 0 || taskXP <= 0) ? 0f : Mathf.Clamp01((float)(questLineXPAccrued + taskXP) / (float)line.XpRequired));
			}
		}
		else
		{
			this.checkMarks.container.SetActive(true);
			for (int i = 0; i < this.checkMarks.individualProgressCheckMarks.Count; i++)
			{
				if (null != this.checkMarks.individualProgressCheckMarks[i])
				{
					if (i < line.XpRequired)
					{
						this.checkMarks.individualProgressCheckMarks[i].SetActive(true);
						Transform transform = this.checkMarks.individualProgressCheckMarks[i].transform.FindChild("CheckMark");
						if (null != transform)
						{
							transform.gameObject.SetActive(i < questLineXPAccrued + taskXP);
							transform.GetComponent<UISprite>().color = ((i >= questLineXPAccrued) ? GlobalUIData.Instance.questInProgressColor : GlobalUIData.Instance.questCompleteColor);
						}
					}
					else
					{
						this.checkMarks.individualProgressCheckMarks[i].SetActive(false);
					}
				}
			}
			UIFusionWidgetContainer component = this.checkMarks.container.GetComponent<UIFusionWidgetContainer>();
			if (component != null)
			{
				component.Center();
			}
		}
	}

	// Token: 0x0400583B RID: 22587
	public StoryQuestProgressHUDLogic.ContinuouseXPBar continuousXPBarData = new StoryQuestProgressHUDLogic.ContinuouseXPBar();

	// Token: 0x0400583C RID: 22588
	public StoryQuestProgressHUDLogic.CheckMarksXP checkMarks = new StoryQuestProgressHUDLogic.CheckMarksXP();

	// Token: 0x0400583D RID: 22589
	public StoryQuestProgressHUDLogic.ProgressRewardsXP rewards = new StoryQuestProgressHUDLogic.ProgressRewardsXP();

	// Token: 0x0400583E RID: 22590
	public StoryQuestProgressHUDLogic.DungeonStatus dungeonStatus = new StoryQuestProgressHUDLogic.DungeonStatus();

	// Token: 0x0400583F RID: 22591
	public UILabel lineTitleLabel;

	// Token: 0x04005840 RID: 22592
	public UILabel taskTitleLabel;

	// Token: 0x02000AA2 RID: 2722
	[Serializable]
	public class ContinuouseXPBar
	{
		// Token: 0x04005841 RID: 22593
		public GameObject container;

		// Token: 0x04005842 RID: 22594
		public UILabel numericalValue;

		// Token: 0x04005843 RID: 22595
		public UISlider foregroundBar;

		// Token: 0x04005844 RID: 22596
		public UISlider foregroundPredictBar;
	}

	// Token: 0x02000AA3 RID: 2723
	[Serializable]
	public class CheckMarksXP
	{
		// Token: 0x04005845 RID: 22597
		public const int NumCheckMarks = 10;

		// Token: 0x04005846 RID: 22598
		public GameObject container;

		// Token: 0x04005847 RID: 22599
		public List<GameObject> individualProgressCheckMarks;
	}

	// Token: 0x02000AA4 RID: 2724
	[Serializable]
	public class ProgressRewardsXP
	{
		// Token: 0x04005848 RID: 22600
		public GameObject container;
	}

	// Token: 0x02000AA5 RID: 2725
	[Serializable]
	public class DungeonStatus
	{
		// Token: 0x060053AC RID: 21420 RVA: 0x001AFE70 File Offset: 0x001AE070
		public static StoryQuestProgressHUDLogic.DungeonStatus.eQuestState CalculateDungeonQuestStatus(QuestLine line)
		{
			if (null != line)
			{
				if (StoryLogQuery.HasQuestLineEverBeenCompleted(line.Id) && !line.Repeatable)
				{
					return StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.COMPLETED;
				}
				bool flag = StoryLogQuery.IsQuestLineInLog(line.Id);
				if (flag && StoryLogQuery.IsQuestAwaitingTurnIn(line))
				{
					return StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.AWAITING_TURNIN;
				}
				if (flag || StoryPrereqs.AreQuestLinePrereqsMet(line))
				{
					return StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.AVAILABLE;
				}
			}
			return StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.LOCKED;
		}

		// Token: 0x060053AD RID: 21421 RVA: 0x001AFEDC File Offset: 0x001AE0DC
		public void DisableAll()
		{
			if (this.complete != null)
			{
				this.complete.SetActive(false);
			}
			if (this.available != null)
			{
				this.available.SetActive(false);
			}
			if (this.locked != null)
			{
				this.locked.SetActive(false);
			}
			if (this.awaitingTurnIn != null)
			{
				this.awaitingTurnIn.SetActive(false);
			}
		}

		// Token: 0x060053AE RID: 21422 RVA: 0x001AFF60 File Offset: 0x001AE160
		public void Enable(StoryQuestProgressHUDLogic.DungeonStatus.eQuestState state)
		{
			switch (state)
			{
			case StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.LOCKED:
				if (this.locked != null)
				{
					this.locked.SetActive(true);
				}
				break;
			case StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.AVAILABLE:
				if (this.available != null)
				{
					this.available.SetActive(true);
				}
				break;
			case StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.COMPLETED:
				if (this.complete != null)
				{
					this.complete.SetActive(true);
				}
				break;
			case StoryQuestProgressHUDLogic.DungeonStatus.eQuestState.AWAITING_TURNIN:
				if (this.awaitingTurnIn != null)
				{
					this.awaitingTurnIn.SetActive(true);
				}
				break;
			}
		}

		// Token: 0x04005849 RID: 22601
		public GameObject complete;

		// Token: 0x0400584A RID: 22602
		public GameObject available;

		// Token: 0x0400584B RID: 22603
		public GameObject locked;

		// Token: 0x0400584C RID: 22604
		public GameObject awaitingTurnIn;

		// Token: 0x02000AA6 RID: 2726
		public enum eQuestState
		{
			// Token: 0x0400584E RID: 22606
			LOCKED,
			// Token: 0x0400584F RID: 22607
			AVAILABLE,
			// Token: 0x04005850 RID: 22608
			COMPLETED,
			// Token: 0x04005851 RID: 22609
			AWAITING_TURNIN
		}
	}
}
