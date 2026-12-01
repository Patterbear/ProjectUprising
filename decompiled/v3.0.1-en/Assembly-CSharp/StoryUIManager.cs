using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004C6 RID: 1222
public class StoryUIManager
{
	// Token: 0x0600282F RID: 10287 RVA: 0x000EE4AC File Offset: 0x000EC6AC
	public StoryUIManager()
	{
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent), 0);
	}

	// Token: 0x06002830 RID: 10288 RVA: 0x000EE4CC File Offset: 0x000EC6CC
	public IEnumerator FailTasksOrStartQuestLine(QuestLine line)
	{
		if (this._currentQuestLineOnDisplay != null)
		{
			DebugSystem.Log("Quest Already Being Displayed - double tap input?", "GreetingBug", LogType.Log);
			yield break;
		}
		if (!LoginListenerFusion.IsLoggedIn)
		{
			DebugSystem.Log("Not Logged in, but trying to display questline", "GreetingBug", LogType.Log);
			yield break;
		}
		if (line.Type == QuestLine.eType.Daily && StoryLogQuery.HasQuestLineEverBeenCompleted(line.Id))
		{
			SparxFusionLoginRewardsManager loginRewardsManager = Hub.Instance.GetManager<SparxFusionLoginRewardsManager>();
			if (EB.Time.Now > loginRewardsManager.endOfDayTimestamp)
			{
				yield return Coroutines.Run(StoryLog.Instance.RefreshQuests(null, false, null));
				if (StoryLogQuery.HasQuestLineEverBeenCompleted(line.Id))
				{
					yield break;
				}
			}
		}
		if (GameEngine.IsShuttingDown || !CharacterManager.HasBeenCreated || CharacterManager.Instance.CurrentCharacter == null)
		{
			yield break;
		}
		DebugSystem.Log("FailTasksOrStartQuestLine (" + ((!(line != null)) ? null : line.Id) + ")", "GreetingBug", LogType.Log);
		this._currentQuestLineOnDisplay = line;
		GameEngine instance = GameEngine.Instance;
		instance.OnReturnToLogin = (System.Action)Delegate.Remove(instance.OnReturnToLogin, new System.Action(this.ConsumeCurrentQuestLine));
		GameEngine instance2 = GameEngine.Instance;
		instance2.OnReturnToLogin = (System.Action)Delegate.Combine(instance2.OnReturnToLogin, new System.Action(this.ConsumeCurrentQuestLine));
		ConversationModel failureDialoguetoPlay = this.FindFailureDialogue(line);
		yield return Coroutines.Run(StoryLog.Instance.RemoveFailedQuestLineTasksCurrentlyInProgress(line));
		if (GameEngine.IsShuttingDown || !CharacterManager.HasBeenCreated || CharacterManager.Instance.CurrentCharacter == null)
		{
			yield break;
		}
		DebugSystem.Log("Finished removing failed quests (" + ((!(line != null)) ? null : line.Id) + ")", "GreetingBug", LogType.Log);
		if (null != failureDialoguetoPlay)
		{
			EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnFailureDialogueEvent), 0);
			Dialogue.Play(failureDialoguetoPlay);
			yield break;
		}
		Coroutines.Run(this.StartQuestLine());
		yield break;
	}

	// Token: 0x06002831 RID: 10289 RVA: 0x000EE4F8 File Offset: 0x000EC6F8
	private ConversationModel FindFailureDialogue(QuestLine line)
	{
		List<TaskBase> failedTasksCurrentlyInProgress = StoryLogQuery.GetFailedTasksCurrentlyInProgress(line);
		if (failedTasksCurrentlyInProgress != null && failedTasksCurrentlyInProgress.Count > 0)
		{
			for (int i = 0; i < failedTasksCurrentlyInProgress.Count; i++)
			{
				TaskBase taskBase = failedTasksCurrentlyInProgress[i];
				if (taskBase != null && !string.IsNullOrEmpty(taskBase.FailureDialogue))
				{
					return StoryManager.GetDialogue(taskBase.FailureDialogue);
				}
			}
		}
		return null;
	}

	// Token: 0x06002832 RID: 10290 RVA: 0x000EE560 File Offset: 0x000EC760
	private void OnFailureDialogueEvent(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnFailureDialogueEvent));
			Coroutines.Run(this.StartQuestLine());
		}
	}

	// Token: 0x06002833 RID: 10291 RVA: 0x000EE59C File Offset: 0x000EC79C
	private IEnumerator StartQuestLine()
	{
		if (null != this._currentQuestLineOnDisplay)
		{
			yield return Coroutines.Run(StoryLog.Instance.StartQuestLine(this._currentQuestLineOnDisplay, "false"));
			if (GameEngine.IsShuttingDown || !CharacterManager.HasBeenCreated || CharacterManager.Instance.CurrentCharacter == null || this._currentQuestLineOnDisplay == null)
			{
				yield break;
			}
			DebugSystem.Log("Finished startquestline (" + ((!(this._currentQuestLineOnDisplay != null)) ? null : this._currentQuestLineOnDisplay.Id) + ")", "GreetingBug", LogType.Log);
			if (!string.IsNullOrEmpty(this._currentQuestLineOnDisplay.GreetingDialogueId))
			{
				CharacterRecordEntryProgressFlags flags = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
				ConversationModel dialogue = ConversationCatalog.Instance.GetModel(this._currentQuestLineOnDisplay.GreetingDialogueId);
				if (null != dialogue && !flags.seenQuestGreetings.Contains(this._currentQuestLineOnDisplay.Id))
				{
					DebugSystem.Log(string.Concat(new object[]
					{
						"Greeting Add: ",
						this.greetingAdd++,
						", ",
						(!(this._currentQuestLineOnDisplay != null)) ? null : this._currentQuestLineOnDisplay.Id
					}), "GreetingBug", LogType.Log);
					EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnGreetingDialogueEvent), 0);
					Dialogue.Play(dialogue);
					yield break;
				}
			}
		}
		this.FinishedGreeting();
		yield break;
	}

	// Token: 0x06002834 RID: 10292 RVA: 0x000EE5B8 File Offset: 0x000EC7B8
	private void OnGreetingDialogueEvent(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			DebugSystem.Log(string.Concat(new object[]
			{
				"Greeting Remove: ",
				this.greetingRemove++,
				", ",
				(!(this._currentQuestLineOnDisplay != null)) ? null : this._currentQuestLineOnDisplay.Id
			}), "GreetingBug", LogType.Log);
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnGreetingDialogueEvent));
			this.FinishedGreeting();
		}
	}

	// Token: 0x06002835 RID: 10293 RVA: 0x000EE654 File Offset: 0x000EC854
	private void FinishedGreeting()
	{
		if (this._currentQuestLineOnDisplay == null)
		{
			DebugSystem.Log("FinishedGreeting with null questLine", "GreetingBug", LogType.Log);
			return;
		}
		CharacterRecordEntryProgressFlags progressFlagsRecord = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord;
		if (progressFlagsRecord.seenQuestGreetings.Add(this._currentQuestLineOnDisplay.Id))
		{
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, true, false);
		}
		TaskBase nextDisplayableTaskFromQuestLine = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(this._currentQuestLineOnDisplay);
		if (nextDisplayableTaskFromQuestLine != null && !string.IsNullOrEmpty(nextDisplayableTaskFromQuestLine.KickOffDialogue))
		{
			ConversationModel dialogue = StoryManager.GetDialogue(nextDisplayableTaskFromQuestLine.KickOffDialogue);
			if (null != dialogue)
			{
				EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnKickOffDialogueEvent), 0);
				Dialogue.Play(dialogue);
				return;
			}
		}
		Coroutines.Run(this.FinishedKickoff());
	}

	// Token: 0x06002836 RID: 10294 RVA: 0x000EE72C File Offset: 0x000EC92C
	private void OnKickOffDialogueEvent(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnKickOffDialogueEvent));
			Coroutines.Run(this.FinishedKickoff());
		}
	}

	// Token: 0x06002837 RID: 10295 RVA: 0x000EE768 File Offset: 0x000EC968
	private IEnumerator FinishedKickoff()
	{
		if (this._currentQuestLineOnDisplay == null)
		{
			DebugSystem.Log("FinishedKickoff with null questLine", "GreetingBug", LogType.Log);
		}
		TaskBase task = StoryPrereqs.GetNextDisplayableTaskFromQuestLine(this._currentQuestLineOnDisplay);
		if (task != null)
		{
			switch (task.Objective.type)
			{
			case QuestObjective.eType.CompleteDungeon:
			case QuestObjective.eType.EnterDungeon:
				DungeonDetailsHUDLogic.StartDungeonDetails(task);
				goto IL_2B8;
			case QuestObjective.eType.TalkTo:
				if (!StoryLogQuery.IsTaskInProgress(task.Id))
				{
					yield return Coroutines.Run(StoryLog.Instance.AcceptTask(task, new QuestDifficulty.QuestDifficultyType?(QuestDifficulty.QuestDifficultyType.Easy), "false"));
					if (this._currentQuestLineOnDisplay == null || GameEngine.IsShuttingDown || !CharacterManager.HasBeenCreated || CharacterManager.Instance.CurrentCharacter == null)
					{
						yield break;
					}
				}
				if (this._currentQuestLineOnDisplay.QuestGiver == task.Objective.QuestGiver)
				{
					yield return Coroutines.Run(this.CompleteTalkToTask(task));
					if (GameEngine.IsShuttingDown || !CharacterManager.HasBeenCreated || CharacterManager.Instance.CurrentCharacter == null)
					{
						yield break;
					}
				}
				goto IL_2B8;
			case QuestObjective.eType.NodeInteract:
				yield return Coroutines.Run(StoryLog.Instance.AcceptTask(task, new QuestDifficulty.QuestDifficultyType?(QuestDifficulty.QuestDifficultyType.Easy), "false"));
				if (GameEngine.IsShuttingDown || !CharacterManager.HasBeenCreated || CharacterManager.Instance.CurrentCharacter == null)
				{
					yield break;
				}
				yield return Coroutines.Run(StoryLog.Instance.CompleteTaskObjectives(task));
				goto IL_2B8;
			}
			if (!StoryLogQuery.IsTaskInProgress(task.Id))
			{
				yield return Coroutines.Run(StoryLog.Instance.AcceptTask(task, new QuestDifficulty.QuestDifficultyType?(QuestDifficulty.QuestDifficultyType.Easy), "false"));
				if (GameEngine.IsShuttingDown || !CharacterManager.HasBeenCreated || CharacterManager.Instance.CurrentCharacter == null)
				{
					yield break;
				}
			}
		}
		IL_2B8:
		DebugSystem.Log("Clear current questline: " + ((!(this._currentQuestLineOnDisplay != null)) ? null : this._currentQuestLineOnDisplay.Id), "GreetingBug", LogType.Log);
		this.ConsumeCurrentQuestLine();
		yield break;
	}

	// Token: 0x06002838 RID: 10296 RVA: 0x000EE784 File Offset: 0x000EC984
	private IEnumerator CompleteTalkToTask(TaskBase task)
	{
		yield return Coroutines.Run(StoryLog.Instance.CompleteTaskObjectives(task));
		if (!LoginListenerFusion.IsLoggedIn || GameEngine.IsShuttingDown || !CharacterManager.HasBeenCreated || CharacterManager.Instance.CurrentCharacter == null)
		{
			yield break;
		}
		QuestLine lineForTask = StoryDataInterface.FindQuestLineForTask(task);
		if (lineForTask.ChildLines != null)
		{
			for (int child = 0; child < lineForTask.ChildLines.Count; child++)
			{
				QuestLine childLine = StoryDataInterface.FindQuestLine(lineForTask.ChildLines[child]);
				if (null != childLine && !SectorMapHelper.IsQuestLineInSocialSpace(childLine, SectorMapHelper.GetCurrentSocialSpace()))
				{
					GameObject npc = StoryQuestGiverManager.GetQuestGiverGameObject(lineForTask.QuestGiver, true);
					if (npc != null)
					{
						SectorMapButtonUIComponent.FlyVFXToMap(npc, false);
						break;
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x06002839 RID: 10297 RVA: 0x000EE7A8 File Offset: 0x000EC9A8
	private void OnStoryQuestEvent(StoryQuestEvent evt)
	{
		if (evt.GetEventType() == StoryQuestEvent.EventType.completeQuestLine)
		{
		}
	}

	// Token: 0x0600283A RID: 10298 RVA: 0x000EE7B8 File Offset: 0x000EC9B8
	private void ConsumeCurrentQuestLine()
	{
		GameEngine instance = GameEngine.Instance;
		instance.OnReturnToLogin = (System.Action)Delegate.Remove(instance.OnReturnToLogin, new System.Action(this.ConsumeCurrentQuestLine));
		this._currentQuestLineOnDisplay = null;
		EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnKickOffDialogueEvent));
		EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnGreetingDialogueEvent));
	}

	// Token: 0x040031C6 RID: 12742
	private QuestLine _currentQuestLineOnDisplay;

	// Token: 0x040031C7 RID: 12743
	private int greetingAdd;

	// Token: 0x040031C8 RID: 12744
	private int greetingRemove;
}
