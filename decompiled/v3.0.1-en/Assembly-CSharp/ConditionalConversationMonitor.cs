using System;
using System.Collections.Generic;

// Token: 0x0200038F RID: 911
public class ConditionalConversationMonitor
{
	// Token: 0x06002022 RID: 8226 RVA: 0x000CE60C File Offset: 0x000CC80C
	private ConditionalConversationMonitor()
	{
		EventManager.instance.AddListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent), 4);
	}

	// Token: 0x17000489 RID: 1161
	// (get) Token: 0x06002024 RID: 8228 RVA: 0x000CE630 File Offset: 0x000CC830
	public static ConditionalConversationMonitor Instance
	{
		get
		{
			if (ConditionalConversationMonitor._instance == null)
			{
				ConditionalConversationMonitor._instance = new ConditionalConversationMonitor();
			}
			return ConditionalConversationMonitor._instance;
		}
	}

	// Token: 0x06002025 RID: 8229 RVA: 0x000CE64C File Offset: 0x000CC84C
	public void OnEnter()
	{
		this.CacheLocalPlayerCombatController();
		ConditionalConversationMonitor.RegisterOrUnregisterConditionsForCallbacks(true);
	}

	// Token: 0x06002026 RID: 8230 RVA: 0x000CE65C File Offset: 0x000CC85C
	public static void OnExit()
	{
		ConditionalConversationMonitor.RegisterOrUnregisterConditionsForCallbacks(false);
		ConditionalConversationMonitor._instance = null;
		ConditionalConversationMonitor._localPlayerCombatController = null;
	}

	// Token: 0x06002027 RID: 8231 RVA: 0x000CE670 File Offset: 0x000CC870
	public void TryPlayConversations()
	{
		this.TryPlayConversations(null);
	}

	// Token: 0x06002028 RID: 8232 RVA: 0x000CE67C File Offset: 0x000CC87C
	public void TryStopConversations()
	{
		if (!this.CacheLocalPlayerCombatController())
		{
			return;
		}
		if (ConditionalConversationMonitor._localPlayerCombatController.IsInCombat && Dialogue.IsGameplayConversationActive())
		{
			Dialogue.Stop(true);
		}
	}

	// Token: 0x06002029 RID: 8233 RVA: 0x000CE6AC File Offset: 0x000CC8AC
	public void TryDisplayAvailableConversations()
	{
		List<Controller> teamMembers = TeamManager.Instance.GetTeamMembers(eTeamId.Enemy);
		for (int i = 0; i < teamMembers.Count; i++)
		{
			Controller controller = teamMembers[i];
			if (!(null == controller) && controller.Stats.IsAlive)
			{
				bool hasValidConversations = false;
				ConditionalConversationMonitor.ForEachCurrentConversation(controller.CharacterComponent.Model, true, delegate(ConditionalConversationModel model)
				{
					if (!hasValidConversations && null != model)
					{
						hasValidConversations = true;
					}
				});
			}
		}
	}

	// Token: 0x0600202A RID: 8234 RVA: 0x000CE730 File Offset: 0x000CC930
	private bool CacheLocalPlayerCombatController()
	{
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (null != playerController)
		{
			ConditionalConversationMonitor._localPlayerCombatController = playerController.CombatController;
		}
		else
		{
			ConditionalConversationMonitor._localPlayerCombatController = null;
		}
		return null != ConditionalConversationMonitor._localPlayerCombatController;
	}

	// Token: 0x0600202B RID: 8235 RVA: 0x000CE770 File Offset: 0x000CC970
	private void OnInteractEvent(OnInteractEvent evt)
	{
		if (PlayerManager.IsLocalPlayer(evt.player))
		{
			CharacterComponent component = evt.interactable.GetComponent<CharacterComponent>();
			if (null == component)
			{
				return;
			}
			this.TryPlayConversations(component.Model);
		}
	}

	// Token: 0x0600202C RID: 8236 RVA: 0x000CE7B4 File Offset: 0x000CC9B4
	private void TryPlayConversations(CharacterModel character)
	{
		bool hasPlayed = false;
		ConditionalConversationMonitor.ForEachCurrentConversation(character, true, delegate(ConditionalConversationModel model)
		{
			if (!hasPlayed)
			{
				Dialogue.Play(model.Conversation);
				hasPlayed = true;
			}
		});
	}

	// Token: 0x0600202D RID: 8237 RVA: 0x000CE7E4 File Offset: 0x000CC9E4
	private static void ForEachCurrentConversation(CharacterModel character, bool withConditionsSatisfied, Action<ConditionalConversationModel> Func)
	{
		if (withConditionsSatisfied && Dialogue.IsNoneGameplayConversationActive())
		{
			return;
		}
		for (int i = 0; i < GlobalConditionalConversationData.Instance.globalConditions.Count; i++)
		{
			ConditionalConversationModel model = ConditionalConversationCatalog.Instance.GetModel(GlobalConditionalConversationData.Instance.globalConditions[i]);
			if (!withConditionsSatisfied || ConditionalConversationMonitor.CheckConditions(model, character))
			{
				Func(model);
			}
		}
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (null != currentDungeon)
		{
			for (int j = 0; j < currentDungeon.conversationTriggers.Count; j++)
			{
				ConditionalConversationModel model2 = ConditionalConversationCatalog.Instance.GetModel(currentDungeon.conversationTriggers[j]);
				if (!withConditionsSatisfied || ConditionalConversationMonitor.CheckConditions(model2, character))
				{
					Func(model2);
				}
			}
		}
	}

	// Token: 0x0600202E RID: 8238 RVA: 0x000CE8BC File Offset: 0x000CCABC
	private static bool CheckConditions(ConditionalConversationModel conditionModel, CharacterModel character)
	{
		if (conditionModel.Conversation.dialogueData.trigger != character)
		{
			return false;
		}
		if (conditionModel.ContainsEventBasedConditions())
		{
			return false;
		}
		if (!conditionModel.conditions.EvaluateConditions())
		{
			return false;
		}
		if (conditionModel.Conversation.dialogueData.isDuringGameplay)
		{
			return null == ConditionalConversationMonitor._localPlayerCombatController || !ConditionalConversationMonitor._localPlayerCombatController.IsInCombat;
		}
		return !QuestManager.Instance().IsCurrentObjectiveDialogueWithCharacter(character);
	}

	// Token: 0x0600202F RID: 8239 RVA: 0x000CE94C File Offset: 0x000CCB4C
	private static void RegisterOrUnregisterConditionsForCallbacks(bool register)
	{
		ConditionalConversationMonitor.ForEachCurrentConversation(null, false, delegate(ConditionalConversationModel model)
		{
			if (register)
			{
				model.RegisterForConditionsSatisfiedCallback(new Action<ConversationModel>(ConditionalConversationMonitor.OnConditionsSatisfied));
			}
			else
			{
				model.UnregisterForConditionsSatisfiedCallback(new Action<ConversationModel>(ConditionalConversationMonitor.OnConditionsSatisfied));
			}
		});
	}

	// Token: 0x06002030 RID: 8240 RVA: 0x000CE97C File Offset: 0x000CCB7C
	private static void OnConditionsSatisfied(ConversationModel conversationToPlay)
	{
		Dialogue.Play(conversationToPlay);
	}

	// Token: 0x04001886 RID: 6278
	private static ConditionalConversationMonitor _instance;

	// Token: 0x04001887 RID: 6279
	private static CombatController _localPlayerCombatController;
}
