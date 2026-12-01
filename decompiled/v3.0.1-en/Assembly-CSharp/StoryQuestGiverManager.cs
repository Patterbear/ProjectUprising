using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004C4 RID: 1220
public class StoryQuestGiverManager
{
	// Token: 0x1700058E RID: 1422
	// (get) Token: 0x060027F5 RID: 10229 RVA: 0x000ED654 File Offset: 0x000EB854
	public StoryQuestGiverIndicator Indicator
	{
		get
		{
			return this._indicator;
		}
	}

	// Token: 0x1700058F RID: 1423
	// (get) Token: 0x060027F6 RID: 10230 RVA: 0x000ED65C File Offset: 0x000EB85C
	public static StoryQuestGiverManager Instance
	{
		get
		{
			return StoryQuestGiverManager.Create();
		}
	}

	// Token: 0x060027F7 RID: 10231 RVA: 0x000ED664 File Offset: 0x000EB864
	public static StoryQuestGiverManager Create()
	{
		if (StoryQuestGiverManager._instance == null)
		{
			StoryQuestGiverManager._instance = new StoryQuestGiverManager();
			StoryQuestGiverManager._instance._indicator.RegisterForGameCallbacks();
		}
		return StoryQuestGiverManager._instance;
	}

	// Token: 0x060027F8 RID: 10232 RVA: 0x000ED69C File Offset: 0x000EB89C
	public static CharacterModel GetCharacterModel(string name)
	{
		return string.IsNullOrEmpty(name) ? null : CharacterCatalog.Instance.GetModel(name);
	}

	// Token: 0x060027F9 RID: 10233 RVA: 0x000ED6BC File Offset: 0x000EB8BC
	public static CharacterModel GetQuestGiverCharacterModel(QuestGiver questGiver)
	{
		if (questGiver.Type == QuestGiver.eType.Character)
		{
			return StoryQuestGiverManager.GetCharacterModel(questGiver.CharacterName);
		}
		return null;
	}

	// Token: 0x060027FA RID: 10234 RVA: 0x000ED6D8 File Offset: 0x000EB8D8
	public static GameObject GetQuestGiverGameObject(QuestGiver questGiver, bool fallbackToPOI = true)
	{
		if (null == questGiver)
		{
			return null;
		}
		if (questGiver.Type == QuestGiver.eType.Character)
		{
			GameObject gameObject = CharacterComponentManager.FindCharacterOfType(questGiver.CharacterName, SpawnerLocationComponent.eConversationTag.None);
			if (null != gameObject)
			{
				return gameObject;
			}
		}
		return null;
	}

	// Token: 0x060027FB RID: 10235 RVA: 0x000ED71C File Offset: 0x000EB91C
	public void OnPlayerInteractWithQuestGiver(QuestGiver questGiverData)
	{
		this._lastQuestGiverInteractedWith = questGiverData;
		List<TaskBase> inProgressTasksAwaitingTurnInToQuestGiver = StoryLogQuery.GetInProgressTasksAwaitingTurnInToQuestGiver(questGiverData);
		if (inProgressTasksAwaitingTurnInToQuestGiver != null && inProgressTasksAwaitingTurnInToQuestGiver.Count > 0)
		{
			for (int i = 0; i < inProgressTasksAwaitingTurnInToQuestGiver.Count; i++)
			{
				ConversationModel dialogue = StoryManager.GetDialogue(inProgressTasksAwaitingTurnInToQuestGiver[i].TurnInNpcDialogue);
				if (null != dialogue)
				{
					EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnTurnInDialogueStop), 0);
					Dialogue.Play(dialogue);
					return;
				}
			}
			Coroutines.Run(this.TurnInTask());
			return;
		}
		this.TryInteractWithQuestGiverOrLinePointer(questGiverData);
	}

	// Token: 0x060027FC RID: 10236 RVA: 0x000ED7B0 File Offset: 0x000EB9B0
	private void TryInteractWithQuestGiverOrLinePointer(QuestGiver questGiverData)
	{
		List<QuestLine> displayableQuestLinesToBeCompleted = StoryPrereqs.GetDisplayableQuestLinesToBeCompleted(questGiverData);
		if (displayableQuestLinesToBeCompleted != null && displayableQuestLinesToBeCompleted.Count > 0)
		{
			Coroutines.Run(this.OnInteractWithQuestGiver(questGiverData, displayableQuestLinesToBeCompleted));
		}
		else
		{
			List<QuestLine> list = StoryDataInterface.FindQuestLinesPointedTo(questGiverData);
			if (list != null && list.Count > 0)
			{
				Coroutines.Run(this.OnInteractWithLinePointer(list, questGiverData));
			}
			else
			{
				Coroutines.Run(this.OnInteractWithQuestGiver(questGiverData, displayableQuestLinesToBeCompleted));
			}
		}
	}

	// Token: 0x060027FD RID: 10237 RVA: 0x000ED824 File Offset: 0x000EBA24
	private IEnumerator OnInteractWithQuestGiver(QuestGiver questGiverData, List<QuestLine> lines)
	{
		yield return Coroutines.Run(StoryLog.Instance.ResetEventQuestLines());
		if (!LoginListenerFusion.IsLoggedIn || lines == null || lines.Count == 0)
		{
			yield break;
		}
		if (lines.Count > 0)
		{
			Coroutines.Run(StoryManager.Instance.UIManager.FailTasksOrStartQuestLine(lines[0]));
		}
		yield break;
	}

	// Token: 0x060027FE RID: 10238 RVA: 0x000ED848 File Offset: 0x000EBA48
	private IEnumerator OnInteractWithLinePointer(List<QuestLine> linesPointedTo, QuestGiver linePointerQuestGiver)
	{
		yield return Coroutines.Run(StoryLog.Instance.ResetEventQuestLines());
		QuestLine availableQuestLine = StoryPrereqs.FindHighestPriorityQuestLinePassingPrereqs(linesPointedTo);
		if (null != availableQuestLine)
		{
			LinePointer pointerData = StoryDataInterface.FindLinePointer(availableQuestLine, linePointerQuestGiver);
			if (pointerData != null)
			{
				yield return Coroutines.Run(this.StartQuestLineAndPlayPointerDialogue(availableQuestLine, pointerData.DialogueId));
			}
		}
		yield break;
	}

	// Token: 0x060027FF RID: 10239 RVA: 0x000ED880 File Offset: 0x000EBA80
	private IEnumerator StartQuestLineAndPlayPointerDialogue(QuestLine availableQuestLine, string dialogueId)
	{
		yield return Coroutines.Run(StoryLog.Instance.StartQuestLine(availableQuestLine, "false"));
		if (!string.IsNullOrEmpty(dialogueId))
		{
			ConversationModel dialogue = StoryManager.GetDialogue(dialogueId);
			if (null != dialogue)
			{
				Dialogue.Play(dialogue);
			}
		}
		yield break;
	}

	// Token: 0x06002800 RID: 10240 RVA: 0x000ED8B0 File Offset: 0x000EBAB0
	private void OnTurnInDialogueStop(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnTurnInDialogueStop));
			Coroutines.Run(this.TurnInTask());
		}
	}

	// Token: 0x06002801 RID: 10241 RVA: 0x000ED8EC File Offset: 0x000EBAEC
	private IEnumerator TurnInTask()
	{
		List<TaskBase> tasksForTurnIn = StoryLogQuery.GetInProgressTasksAwaitingTurnInToQuestGiver(this._lastQuestGiverInteractedWith);
		if (tasksForTurnIn != null)
		{
			for (int task = 0; task < tasksForTurnIn.Count; task++)
			{
				yield return Coroutines.Run(StoryLog.Instance.TurnInTask(tasksForTurnIn[task]));
			}
		}
		this.TryInteractWithQuestGiverOrLinePointer(this._lastQuestGiverInteractedWith);
		yield break;
	}

	// Token: 0x040031BB RID: 12731
	private QuestGiver _lastQuestGiverInteractedWith;

	// Token: 0x040031BC RID: 12732
	private StoryQuestGiverIndicator _indicator = new StoryQuestGiverIndicator();

	// Token: 0x040031BD RID: 12733
	private static StoryQuestGiverManager _instance;
}
