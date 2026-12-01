using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AA7 RID: 2727
public class StoryQuestTrackerHUDLogic : MonoBehaviour
{
	// Token: 0x140000E9 RID: 233
	// (add) Token: 0x060053B0 RID: 21424 RVA: 0x001B001C File Offset: 0x001AE21C
	// (remove) Token: 0x060053B1 RID: 21425 RVA: 0x001B0034 File Offset: 0x001AE234
	public static event System.Action AttractEvent;

	// Token: 0x060053B2 RID: 21426 RVA: 0x001B004C File Offset: 0x001AE24C
	public static void PlayAttract()
	{
		if (StoryQuestTrackerHUDLogic.AttractEvent != null)
		{
			StoryQuestTrackerHUDLogic.AttractEvent();
		}
	}

	// Token: 0x060053B3 RID: 21427 RVA: 0x001B0064 File Offset: 0x001AE264
	private void Start()
	{
		this.UpdateTracker(false);
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent), 0);
		EventManager.instance.AddListener<StoryTaskEvent>(new EventManager.EventDelegate<StoryTaskEvent>(this.OnStoryTaskEvent), 0);
	}

	// Token: 0x060053B4 RID: 21428 RVA: 0x001B00A8 File Offset: 0x001AE2A8
	private void OnEnable()
	{
		MOTDScreen.ClosedEvent += this.Attract;
		StoryQuestTrackerHUDLogic.AttractEvent = (System.Action)Delegate.Combine(StoryQuestTrackerHUDLogic.AttractEvent, new System.Action(this.Attract));
	}

	// Token: 0x060053B5 RID: 21429 RVA: 0x001B00DC File Offset: 0x001AE2DC
	private void OnDisable()
	{
		MOTDScreen.ClosedEvent -= this.Attract;
		StoryQuestTrackerHUDLogic.AttractEvent = (System.Action)Delegate.Remove(StoryQuestTrackerHUDLogic.AttractEvent, new System.Action(this.Attract));
	}

	// Token: 0x060053B6 RID: 21430 RVA: 0x001B0110 File Offset: 0x001AE310
	private void OnDestroy()
	{
		if (EventManager.HasBeenCreated)
		{
			EventManager.instance.RemoveListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent));
			EventManager.instance.RemoveListener<StoryTaskEvent>(new EventManager.EventDelegate<StoryTaskEvent>(this.OnStoryTaskEvent));
		}
	}

	// Token: 0x060053B7 RID: 21431 RVA: 0x001B0154 File Offset: 0x001AE354
	public void Attract()
	{
		if (this.attractTween != null)
		{
			this.attractTween.enabled = true;
			this.attractTween.ResetToBeginning();
			this.attractTween.PlayForward();
		}
	}

	// Token: 0x060053B8 RID: 21432 RVA: 0x001B018C File Offset: 0x001AE38C
	private void OnStoryQuestEvent(StoryQuestEvent evt)
	{
		this.UpdateTracker(true);
	}

	// Token: 0x060053B9 RID: 21433 RVA: 0x001B0198 File Offset: 0x001AE398
	private void OnStoryTaskEvent(StoryTaskEvent evt)
	{
		this.UpdateTracker(true);
	}

	// Token: 0x060053BA RID: 21434 RVA: 0x001B01A4 File Offset: 0x001AE3A4
	public void UpdateTracker(bool forceWaitOneFrame)
	{
		if (!this._startedUpdateTracker)
		{
			Coroutines.Run(this.UpdateTrackerInternal(forceWaitOneFrame));
		}
	}

	// Token: 0x060053BB RID: 21435 RVA: 0x001B01C0 File Offset: 0x001AE3C0
	private IEnumerator UpdateTrackerInternal(bool forceWaitOneFrame)
	{
		if (this._startedUpdateTracker)
		{
			yield break;
		}
		this._startedUpdateTracker = true;
		if (forceWaitOneFrame)
		{
			yield return 0;
		}
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return 0;
		}
		if (this == null)
		{
			yield break;
		}
		this._startedUpdateTracker = false;
		this._currentTask = null;
		this._currentQuest = null;
		List<QuestLine> lines = StoryLogQuery.GetCurrentQuestLinesInLog(new QuestLine.eType?(QuestLine.eType.Main), null);
		if (lines != null)
		{
			foreach (QuestLine line in lines)
			{
				if (!StoryLogQuery.HasQuestLineEverBeenCompleted(line.Id))
				{
					this._currentQuest = line;
					break;
				}
			}
		}
		if (this._currentQuest == null)
		{
			yield break;
		}
		if (this.questProgressVisual != null)
		{
			this.questProgressVisual.gameObject.SetActive(this._currentQuest.XpRequired > 1);
			this.questProgressVisual.SetUpXP(this._currentQuest, 0);
		}
		if (!string.IsNullOrEmpty(this._currentQuest.LocalizedGroupName) && this.questProgress != null)
		{
			this.questDescription.LiteralText = this._currentQuest.LocalizedGroupName;
			int progress = 0;
			int total = 0;
			foreach (QuestLine line2 in lines)
			{
				if (line2.LocalizedGroupName == this._currentQuest.LocalizedGroupName)
				{
					total++;
					if (StoryLogQuery.HasQuestLineEverBeenCompleted(line2.Id))
					{
						progress++;
					}
				}
			}
			this.questProgress.LiteralText = Localizer.Format("ID_UI_AMT_OF_AMT", new object[]
			{
				progress,
				total
			});
			if (this.goButton != null)
			{
				this.goButton.SetActive(false);
			}
			yield break;
		}
		if (this.questProgress != null)
		{
			this.questProgress.LiteralText = string.Empty;
		}
		this.questDescription.LiteralText = this._currentQuest.DefaultTask;
		if (this.goButton != null)
		{
			this.goButton.SetActive(true);
		}
		this.Attract();
		List<TaskBase> tasks = StoryLogQuery.GetAllTasksCurrentlyInProgress(this._currentQuest, null);
		if (tasks != null)
		{
			this._currentTask = tasks[0];
			if (StoryLogQuery.IsTaskAwaitingTurnIn(this._currentTask))
			{
				this.questDescription.LiteralText = QuestGiver.GetRewardString(this._currentTask.TurnInNpc);
			}
		}
		yield break;
	}

	// Token: 0x060053BC RID: 21436 RVA: 0x001B01EC File Offset: 0x001AE3EC
	public void OnGoPressed()
	{
	}

	// Token: 0x060053BD RID: 21437 RVA: 0x001B01F0 File Offset: 0x001AE3F0
	public void OnQuestLogPressed()
	{
		Coroutines.Run(StoryQuestLogHUDLogic.ShowQuestLogHUD());
	}

	// Token: 0x04005852 RID: 22610
	public GameObject goButton;

	// Token: 0x04005853 RID: 22611
	public GameObject questAlertButton;

	// Token: 0x04005854 RID: 22612
	public UILabel questDescription;

	// Token: 0x04005855 RID: 22613
	public UILabel questProgress;

	// Token: 0x04005856 RID: 22614
	public UITweener attractTween;

	// Token: 0x04005857 RID: 22615
	public StoryQuestProgressHUDLogic questProgressVisual;

	// Token: 0x04005858 RID: 22616
	private QuestLine _currentQuest;

	// Token: 0x04005859 RID: 22617
	private TaskBase _currentTask;

	// Token: 0x0400585A RID: 22618
	private bool _startedUpdateTracker;
}
