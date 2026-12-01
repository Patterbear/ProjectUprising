using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x02000486 RID: 1158
public class QuestObjectiveMonitor
{
	// Token: 0x06002563 RID: 9571 RVA: 0x000E11B8 File Offset: 0x000DF3B8
	public QuestObjectiveMonitor(QuestObjectiveModel model)
	{
		this.objective = model;
		if (QuestObjectiveMonitor.TryParse(this.objective.completionType, ref this.completionTypeEnum))
		{
			this.completionQuestEvent = null;
			if (this.completionTypeEnum == QuestObjectiveModel.eCompletionType.subObjectives && null != this.objective.subObjectives && this.objective.subObjectives.objectives != null)
			{
				for (int i = 0; i < this.objective.subObjectives.objectives.Count; i++)
				{
					this.subObjectiveMonitors.Add(new QuestObjectiveMonitor(this.objective.subObjectives.objectives[i]));
				}
			}
		}
		else
		{
			this.completionQuestEvent = this.objective.completionType;
		}
	}

	// Token: 0x17000529 RID: 1321
	// (get) Token: 0x06002565 RID: 9573 RVA: 0x000E12A4 File Offset: 0x000DF4A4
	public QuestObjectiveModel Objective
	{
		get
		{
			return this.objective;
		}
	}

	// Token: 0x06002566 RID: 9574 RVA: 0x000E12AC File Offset: 0x000DF4AC
	public string GetDisplayText()
	{
		return GlobalStringData.GetKeyFromCommentedKey(this.objective.displayText);
	}

	// Token: 0x06002567 RID: 9575 RVA: 0x000E12C0 File Offset: 0x000DF4C0
	public bool SaveOnCompletion()
	{
		return this.objective.saveOnCompletion;
	}

	// Token: 0x06002568 RID: 9576 RVA: 0x000E12D0 File Offset: 0x000DF4D0
	public bool HasLocation()
	{
		return null != this.location;
	}

	// Token: 0x06002569 RID: 9577 RVA: 0x000E12E0 File Offset: 0x000DF4E0
	public void GetDungeon(ref DungeonModel outDungeon, ref bool outDoAutoLoad)
	{
		outDungeon = this.objective.dungeon;
		outDoAutoLoad = this.objective.autoLoadDungeon;
	}

	// Token: 0x0600256A RID: 9578 RVA: 0x000E12FC File Offset: 0x000DF4FC
	public bool IsDialogueWithCharacter(CharacterModel character)
	{
		ConversationModel conversation = this.objective.Conversation;
		return string.IsNullOrEmpty(this.completionQuestEvent) && this.completionTypeEnum == QuestObjectiveModel.eCompletionType.interactWith && null != conversation && character == conversation.dialogueData.trigger;
	}

	// Token: 0x0600256B RID: 9579 RVA: 0x000E1354 File Offset: 0x000DF554
	public void HandleEvents(GameObject interactedWith, GameObject killed, bool isObjectiveComplete, QuestEvent evt)
	{
		if (!this.CanObjectiveBeCompletedInCurrentDungeon())
		{
			return;
		}
		if (!string.IsNullOrEmpty(this.completionQuestEvent))
		{
			if (evt != null && evt.GetType().ToString().Equals(this.completionQuestEvent))
			{
				foreach (FieldInfo fieldInfo2 in evt.GetFieldInfo())
				{
					QuestObjectiveModel.CompletionParam completionParam = null;
					if (this.objective.GetCompletionParam(fieldInfo2.Name, out completionParam) && completionParam.careAbout)
					{
						bool flag = false;
						if (QuestObjectiveModel.IsString(fieldInfo2))
						{
							flag = (completionParam.stringParamValue == (string)fieldInfo2.GetValue(evt));
						}
						else if (QuestObjectiveModel.IsInt(fieldInfo2))
						{
							flag = (completionParam.intParamValue == (int)fieldInfo2.GetValue(evt));
						}
						else if (QuestObjectiveModel.IsFloat(fieldInfo2))
						{
							flag = (completionParam.floatParamValue == (float)fieldInfo2.GetValue(evt));
						}
						else if (QuestObjectiveModel.IsBool(fieldInfo2))
						{
							flag = (completionParam.boolParamValue == (bool)fieldInfo2.GetValue(evt));
						}
						else if (QuestObjectiveModel.IsEnum(fieldInfo2))
						{
							flag = (completionParam.enumParamValue == (int)fieldInfo2.GetValue(evt));
						}
						if (!flag)
						{
							return;
						}
					}
				}
				this.numTimesObjectiveHasBeenFulfilled++;
			}
		}
		else
		{
			switch (this.completionTypeEnum)
			{
			case QuestObjectiveModel.eCompletionType.killType:
				if (killed)
				{
					CharacterComponent component = killed.GetComponent<CharacterComponent>();
					if (component && component.Model == this.objective.NPCToKillModel)
					{
						this.numTimesObjectiveHasBeenFulfilled++;
					}
				}
				break;
			case QuestObjectiveModel.eCompletionType.interactWith:
			{
				QuestObjectiveMonitor.eState eState = this.state;
				if (eState != QuestObjectiveMonitor.eState.waitingToTrigger)
				{
					if (eState == QuestObjectiveMonitor.eState.waitingForInput)
					{
						if (isObjectiveComplete)
						{
							this.numTimesObjectiveHasBeenFulfilled++;
						}
					}
				}
				else if (interactedWith)
				{
					CharacterComponent component2 = interactedWith.GetComponent<CharacterComponent>();
					if (component2)
					{
						ConversationModel conversation = this.objective.Conversation;
						if (null != conversation && component2.Model == conversation.dialogueData.trigger)
						{
							this.state = QuestObjectiveMonitor.eState.waitingForInput;
							this.location = null;
							QuestManager.Instance().StartDialogue(conversation, component2);
							if (Dialogue.GetActiveInteraction() == null)
							{
								this.numTimesObjectiveHasBeenFulfilled++;
							}
						}
					}
				}
				break;
			}
			case QuestObjectiveModel.eCompletionType.subObjectives:
			{
				int num = 0;
				for (int j = 0; j < this.subObjectiveMonitors.Count; j++)
				{
					if (this.subObjectiveMonitors[j].IsComplete())
					{
						num++;
					}
					else
					{
						this.subObjectiveMonitors[j].HandleEvents(interactedWith, killed, isObjectiveComplete, evt);
						if (this.subObjectiveMonitors[j].IsComplete())
						{
							num++;
							this.subObjectiveMonitors[j].ObjectiveHasBeenCompleted();
						}
					}
				}
				if (num >= this.subObjectiveMonitors.Count)
				{
					this.numTimesObjectiveHasBeenFulfilled++;
				}
				break;
			}
			}
		}
	}

	// Token: 0x0600256C RID: 9580 RVA: 0x000E16B8 File Offset: 0x000DF8B8
	public void HandleSimpleEvents(QuestObjectiveModel.eCompletionType simpleEvent)
	{
		if (!this.CanObjectiveBeCompletedInCurrentDungeon())
		{
			return;
		}
		if (string.IsNullOrEmpty(this.completionQuestEvent))
		{
			QuestObjectiveModel.eCompletionType eCompletionType = this.completionTypeEnum;
			if (eCompletionType != QuestObjectiveModel.eCompletionType.subObjectives)
			{
				if (this.completionTypeEnum == simpleEvent)
				{
					this.numTimesObjectiveHasBeenFulfilled++;
				}
			}
			else
			{
				int num = 0;
				for (int i = 0; i < this.subObjectiveMonitors.Count; i++)
				{
					if (this.subObjectiveMonitors[i].IsComplete())
					{
						num++;
					}
					else
					{
						this.subObjectiveMonitors[i].HandleSimpleEvents(simpleEvent);
						if (this.subObjectiveMonitors[i].IsComplete())
						{
							num++;
							this.subObjectiveMonitors[i].ObjectiveHasBeenCompleted();
						}
					}
				}
				if (num >= this.subObjectiveMonitors.Count)
				{
					this.numTimesObjectiveHasBeenFulfilled++;
				}
			}
		}
	}

	// Token: 0x0600256D RID: 9581 RVA: 0x000E17B4 File Offset: 0x000DF9B4
	public void ForceComplete()
	{
		if (string.IsNullOrEmpty(this.completionQuestEvent) && this.completionTypeEnum == QuestObjectiveModel.eCompletionType.subObjectives)
		{
			for (int i = 0; i < this.subObjectiveMonitors.Count; i++)
			{
				if (!this.subObjectiveMonitors[i].IsComplete())
				{
					this.subObjectiveMonitors[i].ForceComplete();
					this.subObjectiveMonitors[i].ObjectiveHasBeenCompleted();
				}
			}
		}
		this.numTimesObjectiveHasBeenFulfilled = this.objective.numHitsRequiredforCompletion;
	}

	// Token: 0x0600256E RID: 9582 RVA: 0x000E1844 File Offset: 0x000DFA44
	public bool IsComplete()
	{
		return this.numTimesObjectiveHasBeenFulfilled >= this.objective.numHitsRequiredforCompletion;
	}

	// Token: 0x0600256F RID: 9583 RVA: 0x000E1860 File Offset: 0x000DFA60
	public void ObjectiveHasBeenCompleted()
	{
		EventManager.instance.Raise(new QuestObjectiveCompleteEvent(this.objective));
	}

	// Token: 0x06002570 RID: 9584 RVA: 0x000E1878 File Offset: 0x000DFA78
	public bool GetLocation(ref GameObject outLocation)
	{
		if (null != this.location)
		{
			outLocation = this.location;
			return true;
		}
		return false;
	}

	// Token: 0x06002571 RID: 9585 RVA: 0x000E1898 File Offset: 0x000DFA98
	public void CalculateLocation(bool doCheckForWorldObjects)
	{
		if (GameStateManager.Instance.State == eGameState.Overworld && this.objective.dungeon != null)
		{
			this.location = QuestManager.Instance().displayMarkerMonitor.GetOverworldEnterLevelMarker(this.objective.dungeon);
		}
		else
		{
			bool flag = false;
			if (this.objective.useLocationHint)
			{
				flag = true;
				if (this.objective.locationHintType == QuestObjectiveModel.eLocationHint.gameObject)
				{
					if (doCheckForWorldObjects && string.Empty != this.objective.locationHintGameObject)
					{
						this.location = GameObject.Find(this.objective.locationHintGameObject);
					}
				}
				else if (this.objective.locationHintType == QuestObjectiveModel.eLocationHint.npcType)
				{
					this.location = CharacterComponent.FindCharacter(this.objective.locationHintNPCModel, SpawnerLocationComponent.eConversationTag.None);
				}
			}
			else if (!string.IsNullOrEmpty(this.completionQuestEvent))
			{
				if (QuestVolumeEnteredEvent.GetTypeAsString().Equals(this.completionQuestEvent))
				{
					QuestObjectiveModel.CompletionParam completionParam = null;
					if (doCheckForWorldObjects && this.objective.GetCompletionParam("volumeName", out completionParam) && string.Empty != completionParam.stringParamValue)
					{
						this.location = GameObject.Find(completionParam.stringParamValue);
					}
				}
			}
			else
			{
				QuestObjectiveModel.eCompletionType eCompletionType = this.completionTypeEnum;
				if (eCompletionType != QuestObjectiveModel.eCompletionType.killType)
				{
					if (eCompletionType == QuestObjectiveModel.eCompletionType.interactWith)
					{
						QuestObjectiveMonitor.eState eState = this.state;
						if (eState == QuestObjectiveMonitor.eState.waitingToTrigger)
						{
							ConversationModel conversation = this.objective.Conversation;
							if (null != conversation)
							{
								this.location = CharacterComponent.FindCharacter(conversation.dialogueData.trigger, SpawnerLocationComponent.eConversationTag.None);
							}
							flag = true;
						}
					}
				}
				else
				{
					this.location = CharacterComponent.FindCharacter(this.objective.NPCToKillModel, SpawnerLocationComponent.eConversationTag.None);
				}
			}
			QuestManager.Instance().displayMarkerMonitor.TurnOnQuestInteractionMarker(flag && this.HasLocation());
			if (flag && this.HasLocation())
			{
				QuestManager.Instance().displayMarkerMonitor.SetQuestInteractionMarkerNPC(this.location);
			}
		}
	}

	// Token: 0x06002572 RID: 9586 RVA: 0x000E1AC0 File Offset: 0x000DFCC0
	private bool CanObjectiveBeCompletedInCurrentDungeon()
	{
		if (!this.objective.onlyCompleteObjectiveInDungeon || null == this.objective.dungeon)
		{
			return true;
		}
		DungeonModel rhs = (!GameStateManager.Instance) ? null : GameStateManager.Instance.GetCurrentDungeon();
		return this.objective.dungeon == rhs;
	}

	// Token: 0x06002573 RID: 9587 RVA: 0x000E1B28 File Offset: 0x000DFD28
	private static bool TryParse(string completionTypeToParse, ref QuestObjectiveModel.eCompletionType completionType)
	{
		if (QuestObjectiveMonitor._completionEnumType == null)
		{
			QuestObjectiveMonitor._completionEnumType = typeof(QuestObjectiveModel.eCompletionType);
		}
		try
		{
			completionType = (QuestObjectiveModel.eCompletionType)((int)Enum.Parse(QuestObjectiveMonitor._completionEnumType, completionTypeToParse));
		}
		catch (ArgumentException)
		{
			return false;
		}
		return true;
	}

	// Token: 0x0400308E RID: 12430
	private QuestObjectiveMonitor.eState state;

	// Token: 0x0400308F RID: 12431
	private QuestObjectiveModel objective;

	// Token: 0x04003090 RID: 12432
	private QuestObjectiveModel.eCompletionType completionTypeEnum = QuestObjectiveModel.eCompletionType.interactWith;

	// Token: 0x04003091 RID: 12433
	private int numTimesObjectiveHasBeenFulfilled;

	// Token: 0x04003092 RID: 12434
	private string completionQuestEvent;

	// Token: 0x04003093 RID: 12435
	private List<QuestObjectiveMonitor> subObjectiveMonitors = new List<QuestObjectiveMonitor>();

	// Token: 0x04003094 RID: 12436
	private GameObject location;

	// Token: 0x04003095 RID: 12437
	private static Type _completionEnumType;

	// Token: 0x02000487 RID: 1159
	private enum eState
	{
		// Token: 0x04003097 RID: 12439
		waitingToTrigger,
		// Token: 0x04003098 RID: 12440
		waitingForInput
	}
}
