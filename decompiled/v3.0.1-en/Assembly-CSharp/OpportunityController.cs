using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200047D RID: 1149
public class OpportunityController
{
	// Token: 0x060024D1 RID: 9425 RVA: 0x000DF324 File Offset: 0x000DD524
	private OpportunityController()
	{
		this.RegisterForGameCallbacks();
		Coroutines.Run(this.CheckForNewOpportunities());
	}

	// Token: 0x17000517 RID: 1303
	// (get) Token: 0x060024D3 RID: 9427 RVA: 0x000DF344 File Offset: 0x000DD544
	public static OpportunityController Instance
	{
		get
		{
			return OpportunityController.Create();
		}
	}

	// Token: 0x060024D4 RID: 9428 RVA: 0x000DF34C File Offset: 0x000DD54C
	public static OpportunityController Create()
	{
		if (OpportunityController._instance == null)
		{
			OpportunityController._instance = new OpportunityController();
		}
		return OpportunityController._instance;
	}

	// Token: 0x060024D5 RID: 9429 RVA: 0x000DF368 File Offset: 0x000DD568
	public static FusionOpportunityManager GetSparxOpportunityManager()
	{
		if (OpportunityController._sparxManager == null)
		{
			OpportunityController._sparxManager = Hub.Instance.GetManager<FusionOpportunityManager>();
		}
		return OpportunityController._sparxManager;
	}

	// Token: 0x17000518 RID: 1304
	// (get) Token: 0x060024D6 RID: 9430 RVA: 0x000DF388 File Offset: 0x000DD588
	private FusionOpportunity CurrentOpportunity
	{
		get
		{
			if (this._currentActiveOpportunity == null)
			{
				return null;
			}
			return this._currentActiveOpportunity.Opportunity;
		}
	}

	// Token: 0x17000519 RID: 1305
	// (get) Token: 0x060024D7 RID: 9431 RVA: 0x000DF3A4 File Offset: 0x000DD5A4
	public bool IsActiveOpportunityExpired
	{
		get
		{
			return this._currentActiveOpportunity != null && EB.Time.Now > this._currentActiveOpportunity.ExpiresAt;
		}
	}

	// Token: 0x1700051A RID: 1306
	// (get) Token: 0x060024D8 RID: 9432 RVA: 0x000DF3D4 File Offset: 0x000DD5D4
	public bool IsPerformingOpportunity
	{
		get
		{
			return this.CurrentOpportunity != null;
		}
	}

	// Token: 0x1700051B RID: 1307
	// (get) Token: 0x060024D9 RID: 9433 RVA: 0x000DF3E4 File Offset: 0x000DD5E4
	// (set) Token: 0x060024DA RID: 9434 RVA: 0x000DF3EC File Offset: 0x000DD5EC
	public bool HasNewImperialOpportunity { get; set; }

	// Token: 0x1700051C RID: 1308
	// (get) Token: 0x060024DB RID: 9435 RVA: 0x000DF3F8 File Offset: 0x000DD5F8
	// (set) Token: 0x060024DC RID: 9436 RVA: 0x000DF400 File Offset: 0x000DD600
	public bool HasNewLandoMission { get; set; }

	// Token: 0x060024DD RID: 9437 RVA: 0x000DF40C File Offset: 0x000DD60C
	public static ConversationModel GetDialogue(string IdString)
	{
		return string.IsNullOrEmpty(IdString) ? null : ConversationCatalog.Instance.GetModel(IdString);
	}

	// Token: 0x060024DE RID: 9438 RVA: 0x000DF42C File Offset: 0x000DD62C
	public static ActiveFusionOpportunity FindOpportunityForInteractable(GameObject obj)
	{
		Dictionary<int, ActiveFusionOpportunity> activeOpportunitiesByNPC = OpportunityController.GetSparxOpportunityManager().ActiveOpportunitiesByNPC;
		if (activeOpportunitiesByNPC == null || null == obj)
		{
			return null;
		}
		ActiveFusionOpportunity result = null;
		CharacterComponent component = obj.GetComponent<CharacterComponent>();
		if (null != component)
		{
			activeOpportunitiesByNPC.TryGetValue(component.Model.GetId(), out result);
		}
		return result;
	}

	// Token: 0x060024DF RID: 9439 RVA: 0x000DF484 File Offset: 0x000DD684
	public ActiveFusionOpportunity FindOpportunityByGuid(string guid)
	{
		foreach (ActiveFusionOpportunity activeFusionOpportunity in OpportunityController.GetSparxOpportunityManager().ActiveOpportunities)
		{
			if (activeFusionOpportunity.OpportunityGuid == guid)
			{
				return activeFusionOpportunity;
			}
		}
		return null;
	}

	// Token: 0x060024E0 RID: 9440 RVA: 0x000DF504 File Offset: 0x000DD704
	public ActiveFusionOpportunity GetActiveOpportunity(string id)
	{
		foreach (ActiveFusionOpportunity activeFusionOpportunity in OpportunityController.GetSparxOpportunityManager().ActiveOpportunities)
		{
			if (activeFusionOpportunity.Opportunity.Id == id)
			{
				return activeFusionOpportunity;
			}
		}
		return null;
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x000DF588 File Offset: 0x000DD788
	public IEnumerator CheckForNewOpportunities()
	{
		FusionOpportunityManager opportunityManager = OpportunityController.GetSparxOpportunityManager();
		WaitForSeconds wait = new WaitForSeconds(1f);
		for (;;)
		{
			if (opportunityManager.ActiveOpportunities != null)
			{
				if (this._currentActiveOpportunity != null && !opportunityManager.ActiveOpportunities.Contains(this._currentActiveOpportunity))
				{
					this._currentActiveOpportunity = null;
				}
				if (!this.IsPerformingOpportunity)
				{
					if (EB.Time.Now > opportunityManager.NextDay)
					{
						yield return Coroutines.Run(opportunityManager.WaitForRefresh());
					}
					else
					{
						foreach (ActiveFusionOpportunity activeOpp in opportunityManager.ActiveOpportunities)
						{
							if (EB.Time.Now > activeOpp.ExpiresAt && CharacterManager.Instance.CurrentCharacter != null)
							{
								yield return Coroutines.Run(opportunityManager.WaitForRefresh());
								break;
							}
						}
					}
				}
			}
			bool wasBattleActive = this._isSectorBattleActive;
			FusionSectorBattleInstance activeBattle = SectorMapHelper.GetOngoingBattle();
			if (activeBattle == null || activeBattle.Status != eFusionSectorBattleInstanceStatus.Live)
			{
				this._isSectorBattleActive = true;
			}
			else
			{
				this._isSectorBattleActive = false;
			}
			if (wasBattleActive != this._isSectorBattleActive)
			{
				yield return Coroutines.Run(opportunityManager.WaitForRefresh());
			}
			yield return wait;
		}
		yield break;
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x000DF5A4 File Offset: 0x000DD7A4
	public void CheckAndShowOpportunityToasts()
	{
		if (this.HasNewImperialOpportunity)
		{
			this.HasNewImperialOpportunity = false;
			UIModalModel.ShowNotification("ID_UI_IMPERIALOPP_TOAST_TITLE", "ID_UI_IMPERIALOPP_TOAST_BODY", 3f, true, true);
		}
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x000DF5DC File Offset: 0x000DD7DC
	public void CheckAndShowLandoToast()
	{
		if (this.HasNewLandoMission)
		{
			this.HasNewLandoMission = false;
			UIModalModel.ShowNotification("ID_UI_LANDO_TOAST_TITLE", "ID_UI_LANDO_TOAST_BODY", 3f, true, true);
		}
	}

	// Token: 0x060024E4 RID: 9444 RVA: 0x000DF614 File Offset: 0x000DD814
	public static GameObject FindGameObjectForOpportunity(ActiveFusionOpportunity opp)
	{
		if (opp == null || opp.Opportunity == null)
		{
			return null;
		}
		return CharacterComponent.FindCharacter(opp.Opportunity.NPC, SpawnerLocationComponent.eConversationTag.None);
	}

	// Token: 0x060024E5 RID: 9445 RVA: 0x000DF648 File Offset: 0x000DD848
	private void OnInteractEvent(OnInteractEvent evt)
	{
		if (!global::PlayerManager.IsLocalPlayer(evt.player))
		{
			return;
		}
		ActiveFusionOpportunity activeFusionOpportunity = OpportunityController.FindOpportunityForInteractable(evt.interactable);
		if (activeFusionOpportunity != null)
		{
			if (activeFusionOpportunity.HasCompleted)
			{
				return;
			}
			evt.Use();
			if (!activeFusionOpportunity.HasAccepted)
			{
				Coroutines.Run(this.InteractWithOpportunity(activeFusionOpportunity));
			}
			else
			{
				this._currentActiveOpportunity = activeFusionOpportunity;
				Coroutines.Run(this.FinishedGreeting());
			}
		}
	}

	// Token: 0x060024E6 RID: 9446 RVA: 0x000DF6BC File Offset: 0x000DD8BC
	private IEnumerator InteractWithOpportunity(ActiveFusionOpportunity opp)
	{
		this._currentActiveOpportunity = opp;
		ConversationModel dialogue = ConversationCatalog.Instance.GetModel(opp.Opportunity.GreetingDialogue);
		if (null != dialogue)
		{
			EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnGreetingDialogueEvent), 0);
			Dialogue.Play(dialogue);
			yield break;
		}
		yield return Coroutines.Run(this.FinishedGreeting());
		yield break;
	}

	// Token: 0x060024E7 RID: 9447 RVA: 0x000DF6E8 File Offset: 0x000DD8E8
	private void OnGreetingDialogueEvent(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnGreetingDialogueEvent));
			Coroutines.Run(this.FinishedGreeting());
		}
	}

	// Token: 0x060024E8 RID: 9448 RVA: 0x000DF724 File Offset: 0x000DD924
	private IEnumerator FinishedGreeting()
	{
		yield return 0;
		if (this.CurrentOpportunity == null)
		{
			DebugSystem.LogError("No Opportunity after greeting flow");
			yield break;
		}
		if (!this._currentActiveOpportunity.HasAccepted && this._currentActiveOpportunity.Opportunity.ShowGreetingFlow)
		{
			OpportunityDetailsUIController.ShowDetailsForOpportunity(this._currentActiveOpportunity, delegate
			{
				Coroutines.Run(this.AcceptCurrentOpportunity());
			}, delegate
			{
				this.DeclineCurrentOpportunity();
			});
		}
		else
		{
			this.ProceedToOpportunity();
		}
		yield break;
	}

	// Token: 0x060024E9 RID: 9449 RVA: 0x000DF740 File Offset: 0x000DD940
	public IEnumerator AcceptCurrentOpportunity()
	{
		if (this.CurrentOpportunity == null)
		{
			DebugSystem.LogError("No Opportunity after ui accept flow");
			yield break;
		}
		eResponseCode? responseCode = null;
		OpportunityController.GetSparxOpportunityManager().Accept(CharacterManager.Instance.CurrentCharacter.Id, this.CurrentOpportunity.Id, delegate(eResponseCode response, Hashtable data)
		{
			responseCode = new eResponseCode?(response);
		});
		while (responseCode == null)
		{
			yield return 0;
		}
		if (responseCode.Value.CheckAndShowModal(null))
		{
			this.ProceedToOpportunity();
		}
		yield break;
	}

	// Token: 0x060024EA RID: 9450 RVA: 0x000DF75C File Offset: 0x000DD95C
	private void ProceedToOpportunity()
	{
		if (this.CurrentOpportunity == null)
		{
			return;
		}
		switch (this.CurrentOpportunity.Type)
		{
		case eOpportunityType.QuestLine:
			OpportunityController.GetSparxOpportunityManager().AddQuestlineOpportunity(this._currentActiveOpportunity);
			if (!this._currentActiveOpportunity.HasAccepted)
			{
				EventManager.instance.Raise(new StoryQuestEvent(StoryQuestEvent.EventType.startQuestLine, this.CurrentOpportunity.Quest));
			}
			break;
		case eOpportunityType.Mission:
			SpiritMissionUIController.GoToMissionDetails(this._currentActiveOpportunity.GetMission());
			break;
		case eOpportunityType.Merchant:
		{
			MerchantManager manager = Hub.Instance.GetManager<MerchantManager>();
			if (manager != null)
			{
				manager.OnOpportunity(this._currentActiveOpportunity);
			}
			else
			{
				UnityEngine.Debug.LogError("Attempted to pass opportunity to MerchantManager but it is null!");
			}
			break;
		}
		}
	}

	// Token: 0x060024EB RID: 9451 RVA: 0x000DF820 File Offset: 0x000DDA20
	public void DeclineCurrentOpportunity()
	{
		this._currentActiveOpportunity = null;
	}

	// Token: 0x060024EC RID: 9452 RVA: 0x000DF82C File Offset: 0x000DDA2C
	private void RegisterForGameCallbacks()
	{
		EventManager.instance.AddListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent), 1);
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent), 0);
	}

	// Token: 0x060024ED RID: 9453 RVA: 0x000DF868 File Offset: 0x000DDA68
	private void OnStoryQuestEvent(StoryQuestEvent evt)
	{
		if (evt.GetEventType() == StoryQuestEvent.EventType.startQuestLine && evt.Line.Id == GlobalUIData.Instance.landoStoryQuestID)
		{
			this.HasNewLandoMission = true;
			if (GameStateManager.Instance.State == eGameState.Overworld)
			{
				this.CheckAndShowLandoToast();
			}
		}
	}

	// Token: 0x0400306E RID: 12398
	private static OpportunityController _instance;

	// Token: 0x0400306F RID: 12399
	private static FusionOpportunityManager _sparxManager;

	// Token: 0x04003070 RID: 12400
	private ActiveFusionOpportunity _currentActiveOpportunity;

	// Token: 0x04003071 RID: 12401
	private bool _isSectorBattleActive;
}
