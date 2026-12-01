using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000485 RID: 1157
public class QuestMonitor
{
	// Token: 0x06002552 RID: 9554 RVA: 0x000E0C94 File Offset: 0x000DEE94
	private bool IsQuestThreadComplete()
	{
		return null == this._objectiveScratchPad;
	}

	// Token: 0x06002553 RID: 9555 RVA: 0x000E0CA0 File Offset: 0x000DEEA0
	public bool GetCurrentObjectiveLocation(ref GameObject location)
	{
		return this._objectiveScratchPad != null && this._objectiveScratchPad.GetLocation(ref location);
	}

	// Token: 0x06002554 RID: 9556 RVA: 0x000E0CBC File Offset: 0x000DEEBC
	public string GetCurrentObjectiveText()
	{
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		if (currentCharacterRecord == null)
		{
			return string.Empty;
		}
		if (this._objectiveScratchPad != null)
		{
			return this._objectiveScratchPad.GetDisplayText();
		}
		if (currentCharacterRecord.QuestsRecord.allQuestsLog.Count > 0)
		{
			return string.Empty;
		}
		return string.Empty;
	}

	// Token: 0x06002555 RID: 9557 RVA: 0x000E0D14 File Offset: 0x000DEF14
	public bool IsCurrentObjectiveDialogueWithCharacter(CharacterModel character)
	{
		return this._objectiveScratchPad != null && this._objectiveScratchPad.IsDialogueWithCharacter(character);
	}

	// Token: 0x06002556 RID: 9558 RVA: 0x000E0D30 File Offset: 0x000DEF30
	public void GetCurrentObjectiveDungeon(ref DungeonModel dungeon, ref bool doAutoLoad)
	{
		if (this._objectiveScratchPad != null)
		{
			this._objectiveScratchPad.GetDungeon(ref dungeon, ref doAutoLoad);
		}
	}

	// Token: 0x06002557 RID: 9559 RVA: 0x000E0D4C File Offset: 0x000DEF4C
	public QuestObjectiveModel GetCurrentObjective()
	{
		if (this._objectiveScratchPad != null)
		{
			return this._objectiveScratchPad.Objective;
		}
		return null;
	}

	// Token: 0x06002558 RID: 9560 RVA: 0x000E0D68 File Offset: 0x000DEF68
	public QuestModel GetCurrentQuest()
	{
		CharacterRecordEntryQuests.QuestRecord currentQuestRecord = QuestLog.GetCurrentQuestRecord();
		if (currentQuestRecord != null)
		{
			return currentQuestRecord.Quest;
		}
		return null;
	}

	// Token: 0x06002559 RID: 9561 RVA: 0x000E0D8C File Offset: 0x000DEF8C
	public void OnLevelStart()
	{
		if (this._objectiveScratchPad != null)
		{
			this._objectiveScratchPad.CalculateLocation(true);
		}
	}

	// Token: 0x0600255A RID: 9562 RVA: 0x000E0DA8 File Offset: 0x000DEFA8
	public void Update()
	{
		if (this._objectiveScratchPad != null && !this._objectiveScratchPad.HasLocation())
		{
			this._objectiveScratchPad.CalculateLocation(false);
		}
	}

	// Token: 0x0600255B RID: 9563 RVA: 0x000E0DD4 File Offset: 0x000DEFD4
	public void Start(string questGuid)
	{
		if (string.Empty != questGuid)
		{
			return;
		}
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		if (currentCharacterRecord == null)
		{
			return;
		}
		bool isRestart = false;
		if (currentCharacterRecord.QuestsRecord.allQuestsLog.Count > 0)
		{
			isRestart = true;
			CharacterRecordEntryQuests.QuestRecord currentQuestRecord = QuestLog.GetCurrentQuestRecord();
			currentQuestRecord.CurrentObjectiveIndex = Mathf.Max(-1, currentQuestRecord.CurrentObjectiveIndex - 1);
		}
		else
		{
			this.CalculateNextQuest(currentCharacterRecord.QuestsRecord);
		}
		this.CalculateNextObjective(isRestart);
	}

	// Token: 0x0600255C RID: 9564 RVA: 0x000E0E4C File Offset: 0x000DF04C
	public void MonitorQuestObjectives(GameObject interactedWith, GameObject killed, bool isObjectiveComplete, QuestEvent evt)
	{
		if (this._objectiveScratchPad != null)
		{
			this._objectiveScratchPad.HandleEvents(interactedWith, killed, isObjectiveComplete, evt);
			if (this._objectiveScratchPad.IsComplete())
			{
				this.ObjectiveHasBeenCompleted();
			}
		}
	}

	// Token: 0x0600255D RID: 9565 RVA: 0x000E0E80 File Offset: 0x000DF080
	public void MonitorSimpleQuestObjectives(QuestObjectiveModel.eCompletionType simpleEvent)
	{
		if (this._objectiveScratchPad != null)
		{
			this._objectiveScratchPad.HandleSimpleEvents(simpleEvent);
			if (this._objectiveScratchPad.IsComplete())
			{
				this.ObjectiveHasBeenCompleted();
			}
		}
	}

	// Token: 0x0600255E RID: 9566 RVA: 0x000E0EB0 File Offset: 0x000DF0B0
	public void ForceCompleteCurrentObjective()
	{
		if (this._objectiveScratchPad != null)
		{
			this._objectiveScratchPad.ForceComplete();
			this.ObjectiveHasBeenCompleted();
		}
	}

	// Token: 0x0600255F RID: 9567 RVA: 0x000E0ED0 File Offset: 0x000DF0D0
	private void QuestComplete()
	{
		CharacterRecordEntryQuests.QuestRecord currentQuestRecord = QuestLog.GetCurrentQuestRecord();
		if (currentQuestRecord != null)
		{
			PlayerController playerController = PlayerManager.LocalPlayerController();
			if (null != playerController)
			{
				MiscInventoryComponent component = playerController.gameObject.GetComponent<MiscInventoryComponent>();
				if (null != component)
				{
					component.AddXP(currentQuestRecord.Quest.xPReward, false);
				}
			}
			Hashtable hashtable = new Hashtable();
			hashtable["quest_id"] = currentQuestRecord.Quest.questGuid;
			hashtable["quest_index"] = currentQuestRecord.Quest.QuestIndex;
			hashtable["quest_name"] = currentQuestRecord.Quest.questName;
			FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.QUEST_COMPLETE, 1, hashtable, true);
		}
		if (QuestManager.Instance().onQuestComplete != null)
		{
			QuestManager.Instance().onQuestComplete();
		}
	}

	// Token: 0x06002560 RID: 9568 RVA: 0x000E0F9C File Offset: 0x000DF19C
	private bool CalculateNextQuest(CharacterRecordEntryQuests recordEntryQuests)
	{
		bool flag = recordEntryQuests.ContinueToNextQuest();
		if (flag && QuestManager.Instance().onQuestChange != null)
		{
			QuestManager.Instance().onQuestChange();
		}
		return flag;
	}

	// Token: 0x06002561 RID: 9569 RVA: 0x000E0FD8 File Offset: 0x000DF1D8
	private void ObjectiveHasBeenCompleted()
	{
		QuestObjectiveModel objective = this._objectiveScratchPad.Objective;
		QuestModel quest = QuestLog.GetCurrentQuestRecord().Quest;
		Hashtable hashtable = new Hashtable();
		hashtable["quest_id"] = quest.questGuid;
		hashtable["quest_index"] = quest.QuestIndex;
		hashtable["quest_name"] = quest.questName;
		hashtable["objective_name"] = objective.objectiveName;
		hashtable["objective_index"] = quest.GetQuestObjectiveIndex(objective);
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.QUEST_OBJECTIVE_COMPLETE, 1, hashtable, true);
		if (!QuestManager.IsCurrentlyForceCompletingObjectives())
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.Misc_QuestObjectiveComplete, true);
		}
		bool flag = false;
		if (this._objectiveScratchPad != null)
		{
			flag = this._objectiveScratchPad.SaveOnCompletion();
			this._objectiveScratchPad.ObjectiveHasBeenCompleted();
		}
		this.CalculateNextObjective(false);
		if (flag)
		{
			CharacterManager.Instance.SaveProperties(QuestLog.GetCurrentCharacterRecord(), false);
		}
	}

	// Token: 0x06002562 RID: 9570 RVA: 0x000E10C4 File Offset: 0x000DF2C4
	private void CalculateNextObjective(bool isRestart)
	{
		this._objectiveScratchPad = null;
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		if (currentCharacterRecord == null)
		{
			return;
		}
		QuestObjectiveModel questObjectiveModel = currentCharacterRecord.QuestsRecord.ContinueToNextObjective(false);
		if (null != questObjectiveModel)
		{
			this._objectiveScratchPad = new QuestObjectiveMonitor(questObjectiveModel);
		}
		if (this._objectiveScratchPad != null)
		{
			QuestManager.Instance().displayMarkerMonitor.DisplayObjectiveMarkers();
			if (!isRestart && QuestManager.Instance().onObjectiveChange != null)
			{
				QuestManager.Instance().onObjectiveChange();
			}
			this._objectiveScratchPad.CalculateLocation(true);
		}
		else
		{
			if (!isRestart)
			{
				this.QuestComplete();
			}
			if (this.CalculateNextQuest(currentCharacterRecord.QuestsRecord))
			{
				this.CalculateNextObjective(isRestart);
			}
			else
			{
				QuestManager.Instance().displayMarkerMonitor.DisplayObjectiveMarkers();
				if (!isRestart && QuestManager.Instance().onObjectiveChange != null)
				{
					QuestManager.Instance().onObjectiveChange();
				}
			}
		}
	}

	// Token: 0x0400308D RID: 12429
	private QuestObjectiveMonitor _objectiveScratchPad;
}
