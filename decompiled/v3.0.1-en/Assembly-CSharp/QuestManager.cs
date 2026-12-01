using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000484 RID: 1156
public class QuestManager
{
	// Token: 0x0600252A RID: 9514 RVA: 0x000E045C File Offset: 0x000DE65C
	public static global::QuestManager Instance()
	{
		if (global::QuestManager._instance == null)
		{
			global::QuestManager._instance = new global::QuestManager();
		}
		return global::QuestManager._instance;
	}

	// Token: 0x0600252B RID: 9515 RVA: 0x000E0478 File Offset: 0x000DE678
	public void AddQuestObjectiveChangeCallback(global::QuestManager.ObjectiveChangeDelegate callback)
	{
		this.RemoveQuestObjectiveChangeCallback(callback);
		this.onObjectiveChange = (global::QuestManager.ObjectiveChangeDelegate)Delegate.Combine(this.onObjectiveChange, callback);
	}

	// Token: 0x0600252C RID: 9516 RVA: 0x000E0498 File Offset: 0x000DE698
	public void RemoveQuestObjectiveChangeCallback(global::QuestManager.ObjectiveChangeDelegate callback)
	{
		this.onObjectiveChange = (global::QuestManager.ObjectiveChangeDelegate)Delegate.Remove(this.onObjectiveChange, callback);
	}

	// Token: 0x0600252D RID: 9517 RVA: 0x000E04B4 File Offset: 0x000DE6B4
	public bool GetCurrentObjectiveLocation(ref GameObject location)
	{
		QuestMonitor activeQuestThread = this.GetActiveQuestThread();
		return activeQuestThread != null && activeQuestThread.GetCurrentObjectiveLocation(ref location);
	}

	// Token: 0x0600252E RID: 9518 RVA: 0x000E04D8 File Offset: 0x000DE6D8
	public bool IsCurrentObjectiveDialogueWithCharacter(CharacterModel character)
	{
		if (null == character)
		{
			return false;
		}
		QuestMonitor activeQuestThread = this.GetActiveQuestThread();
		return activeQuestThread != null && activeQuestThread.IsCurrentObjectiveDialogueWithCharacter(character);
	}

	// Token: 0x0600252F RID: 9519 RVA: 0x000E050C File Offset: 0x000DE70C
	public string GetCurrentObjectiveText()
	{
		QuestMonitor activeQuestThread = this.GetActiveQuestThread();
		if (activeQuestThread == null)
		{
			return string.Empty;
		}
		return activeQuestThread.GetCurrentObjectiveText();
	}

	// Token: 0x06002530 RID: 9520 RVA: 0x000E0534 File Offset: 0x000DE734
	public void GetCurrentObjectiveDungeon(ref DungeonModel dungeon, ref bool doAutoLoad)
	{
		QuestMonitor activeQuestThread = this.GetActiveQuestThread();
		if (activeQuestThread == null)
		{
			return;
		}
		activeQuestThread.GetCurrentObjectiveDungeon(ref dungeon, ref doAutoLoad);
	}

	// Token: 0x06002531 RID: 9521 RVA: 0x000E0558 File Offset: 0x000DE758
	public QuestObjectiveModel GetCurrentObjective()
	{
		QuestMonitor activeQuestThread = this.GetActiveQuestThread();
		if (activeQuestThread == null)
		{
			return null;
		}
		return activeQuestThread.GetCurrentObjective();
	}

	// Token: 0x06002532 RID: 9522 RVA: 0x000E057C File Offset: 0x000DE77C
	public QuestModel GetCurrentQuest()
	{
		QuestMonitor activeQuestThread = this.GetActiveQuestThread();
		if (activeQuestThread == null)
		{
			return null;
		}
		return activeQuestThread.GetCurrentQuest();
	}

	// Token: 0x06002533 RID: 9523 RVA: 0x000E05A0 File Offset: 0x000DE7A0
	public void OnInteractEvent(OnInteractEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(evt.player))
		{
			this.MonitorActiveQuestsObjectives(evt.interactable, null, false, null);
		}
	}

	// Token: 0x06002534 RID: 9524 RVA: 0x000E05C4 File Offset: 0x000DE7C4
	public void OnCharacterRecordReload(CharacterRecordReloadEvent evt)
	{
		this.StartNewCharacter();
	}

	// Token: 0x06002535 RID: 9525 RVA: 0x000E05CC File Offset: 0x000DE7CC
	public static bool IsCurrentlyForceCompletingObjectives()
	{
		return global::QuestManager._isCurrentlyForceCompletingObjectives;
	}

	// Token: 0x06002536 RID: 9526 RVA: 0x000E05D4 File Offset: 0x000DE7D4
	public void ForceCompleteQuest(QuestModel questToComplete, bool createAndTearDownCharacter)
	{
		if (!questToComplete)
		{
			return;
		}
		List<QuestObjectiveModel> allObjectives = questToComplete.GetAllObjectives(false);
		if (allObjectives.Count > 0)
		{
			this.ForceCompleteQuestObjective(questToComplete, allObjectives[allObjectives.Count - 1], createAndTearDownCharacter);
		}
		else
		{
			this.ForceCompleteQuest(QuestCatalog.Instance.CalculatePreReqQuest(questToComplete), createAndTearDownCharacter);
		}
	}

	// Token: 0x06002537 RID: 9527 RVA: 0x000E0630 File Offset: 0x000DE830
	public void ForceCompleteQuestObjective(QuestModel questToComplete, QuestObjectiveModel objectiveToComplete, bool createAndTearDownCharacter)
	{
		if (!questToComplete || !objectiveToComplete || QuestLog.GetCurrentCharacterRecord() == null)
		{
			return;
		}
		int questObjectiveIndex = questToComplete.GetQuestObjectiveIndex(objectiveToComplete);
		if (QuestObjectiveSetModel.QuestObjectiveInvalidIndex == questObjectiveIndex)
		{
			return;
		}
		global::QuestManager._isCurrentlyForceCompletingObjectives = true;
		if (createAndTearDownCharacter)
		{
			this.StartNewCharacter();
		}
		if (this._quests.Count > 0)
		{
			while (!QuestLog.IsQuestObjectiveComplete(questToComplete.questGuid, questObjectiveIndex))
			{
				QuestMonitor activeQuestThread = this.GetActiveQuestThread();
				if (activeQuestThread != null)
				{
					activeQuestThread.ForceCompleteCurrentObjective();
				}
			}
		}
		if (createAndTearDownCharacter)
		{
			this._quests.Clear();
		}
		global::QuestManager._isCurrentlyForceCompletingObjectives = false;
	}

	// Token: 0x06002538 RID: 9528 RVA: 0x000E06D8 File Offset: 0x000DE8D8
	public void OnDeath(GameObject obj)
	{
		this.MonitorActiveQuestsObjectives(null, obj, false, null);
	}

	// Token: 0x06002539 RID: 9529 RVA: 0x000E06E4 File Offset: 0x000DE8E4
	public void OnQuestVolumeEnteredEvent(QuestVolumeEnteredEvent evt)
	{
		this.MonitorActiveQuestsObjectives(null, null, false, evt);
	}

	// Token: 0x0600253A RID: 9530 RVA: 0x000E06F0 File Offset: 0x000DE8F0
	public void OnQuestPlayerAbilityCastEvent(QuestPlayerAbilityCastEvent evt)
	{
		this.MonitorActiveQuestsObjectives(null, null, false, evt);
	}

	// Token: 0x0600253B RID: 9531 RVA: 0x000E06FC File Offset: 0x000DE8FC
	public void OnItemActivated(ItemInstance item, eItemSlot slot)
	{
		this.MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType.equip);
	}

	// Token: 0x0600253C RID: 9532 RVA: 0x000E0708 File Offset: 0x000DE908
	public void OnSpiritActivated(SpiritInstance instance, eSlotNumber slotNumber)
	{
		if (slotNumber == eSlotNumber.Ultimate)
		{
			this.MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType.ultimateSpiritEquip);
		}
		else
		{
			this.MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType.spiritEquip);
		}
	}

	// Token: 0x0600253D RID: 9533 RVA: 0x000E0724 File Offset: 0x000DE924
	public void OnLootItem(ItemInstance item)
	{
		this.MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType.lootItem);
	}

	// Token: 0x0600253E RID: 9534 RVA: 0x000E0730 File Offset: 0x000DE930
	public void OnSpiritFuse(SpiritInstance instance, SpiritInstance oldSpirit)
	{
		this.MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType.spiritFuse);
	}

	// Token: 0x0600253F RID: 9535 RVA: 0x000E073C File Offset: 0x000DE93C
	public void OnSpiritEvo(SpiritInstance instance)
	{
		this.MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType.spiritFuse);
	}

	// Token: 0x06002540 RID: 9536 RVA: 0x000E0748 File Offset: 0x000DE948
	public void OnLootSpirit(SpiritInstance instance)
	{
		this.MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType.lootSpirit);
	}

	// Token: 0x06002541 RID: 9537 RVA: 0x000E0754 File Offset: 0x000DE954
	public void OnSpiritChanged(SpiritsChangedData data)
	{
		this.MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType.spiritChange);
	}

	// Token: 0x06002542 RID: 9538 RVA: 0x000E0760 File Offset: 0x000DE960
	public void OnLevelStart(LevelStartEvent e)
	{
		this.displayMarkerMonitor.OnLevelStart(e);
		this.RegisterForPlayerCharacterCallbacks();
		foreach (QuestMonitor questMonitor in this._quests)
		{
			questMonitor.OnLevelStart();
		}
	}

	// Token: 0x06002543 RID: 9539 RVA: 0x000E07D8 File Offset: 0x000DE9D8
	public void OnCharacterOpened()
	{
		this.RegisterForGameCallbacks();
		this.StartNewCharacter();
		this.CheckForceCompleteTutorial();
	}

	// Token: 0x06002544 RID: 9540 RVA: 0x000E07EC File Offset: 0x000DE9EC
	public void Destroy()
	{
		this.UnRegisterGameCallbacks();
	}

	// Token: 0x06002545 RID: 9541 RVA: 0x000E07F4 File Offset: 0x000DE9F4
	public void StartDialogue(ConversationModel interactionContainer, CharacterComponent character)
	{
		this.interactionMonitor.Start(interactionContainer);
	}

	// Token: 0x06002546 RID: 9542 RVA: 0x000E0804 File Offset: 0x000DEA04
	public void EndInteraction()
	{
		this.MonitorActiveQuestsObjectives(null, null, true, null);
	}

	// Token: 0x06002547 RID: 9543 RVA: 0x000E0810 File Offset: 0x000DEA10
	public void Update()
	{
		for (int i = 0; i < this._quests.Count; i++)
		{
			this._quests[i].Update();
		}
	}

	// Token: 0x06002548 RID: 9544 RVA: 0x000E084C File Offset: 0x000DEA4C
	private void RegisterForGameCallbacks()
	{
		this.UnRegisterGameCallbacks();
		EventManager.instance.AddListener<CharacterRecordReloadEvent>(new EventManager.EventDelegate<CharacterRecordReloadEvent>(this.OnCharacterRecordReload), 0);
		EventManager.instance.AddListener<QuestVolumeEnteredEvent>(new EventManager.EventDelegate<QuestVolumeEnteredEvent>(this.OnQuestVolumeEnteredEvent), 0);
		EventManager.instance.AddListener<QuestPlayerAbilityCastEvent>(new EventManager.EventDelegate<QuestPlayerAbilityCastEvent>(this.OnQuestPlayerAbilityCastEvent), 0);
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		EventManager.instance.AddListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent), 3);
		CharacterNotificationManager characterNotificationManager = (!(null != Hub.Instance)) ? null : Hub.Instance.GetManager<CharacterNotificationManager>();
		if (characterNotificationManager != null)
		{
			CharacterNotificationManager characterNotificationManager2 = characterNotificationManager;
			characterNotificationManager2.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Combine(characterNotificationManager2.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritChanged));
		}
	}

	// Token: 0x06002549 RID: 9545 RVA: 0x000E091C File Offset: 0x000DEB1C
	private void UnRegisterGameCallbacks()
	{
		EventManager.instance.RemoveListener<CharacterRecordReloadEvent>(new EventManager.EventDelegate<CharacterRecordReloadEvent>(this.OnCharacterRecordReload));
		EventManager.instance.RemoveListener<QuestVolumeEnteredEvent>(new EventManager.EventDelegate<QuestVolumeEnteredEvent>(this.OnQuestVolumeEnteredEvent));
		EventManager.instance.RemoveListener<QuestPlayerAbilityCastEvent>(new EventManager.EventDelegate<QuestPlayerAbilityCastEvent>(this.OnQuestPlayerAbilityCastEvent));
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		EventManager.instance.RemoveListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent));
		CharacterNotificationManager characterNotificationManager = (!(null != Hub.Instance)) ? null : Hub.Instance.GetManager<CharacterNotificationManager>();
		if (characterNotificationManager != null)
		{
			CharacterNotificationManager characterNotificationManager2 = characterNotificationManager;
			characterNotificationManager2.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Remove(characterNotificationManager2.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritChanged));
		}
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x000E09E0 File Offset: 0x000DEBE0
	private void RegisterForPlayerCharacterCallbacks()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (null != playerController)
		{
			SpiritInventoryComponent component = playerController.gameObject.GetComponent<SpiritInventoryComponent>();
			ItemInventoryComponent component2 = playerController.gameObject.GetComponent<ItemInventoryComponent>();
			if (null != component2)
			{
				component2.ItemActivatedEvent -= this.OnItemActivated;
				component2.ItemActivatedEvent += this.OnItemActivated;
				component2.LootedItemEvent -= this.OnLootItem;
				component2.LootedItemEvent += this.OnLootItem;
			}
			if (null != component)
			{
				component.SpiritActivatedEvent -= this.OnSpiritActivated;
				component.SpiritActivatedEvent += this.OnSpiritActivated;
				component.SpiritPowerUpEvent -= this.OnSpiritFuse;
				component.SpiritPowerUpEvent += this.OnSpiritFuse;
				component.SpiritEvolveEvent -= this.OnSpiritEvo;
				component.SpiritEvolveEvent += this.OnSpiritEvo;
				component.SpiritLootedEvent -= this.OnLootSpirit;
				component.SpiritLootedEvent += this.OnLootSpirit;
			}
		}
	}

	// Token: 0x0600254B RID: 9547 RVA: 0x000E0B08 File Offset: 0x000DED08
	private void StartNewCharacter()
	{
		this._quests.Clear();
		this.StartNewQuestThread(string.Empty);
	}

	// Token: 0x0600254C RID: 9548 RVA: 0x000E0B20 File Offset: 0x000DED20
	private void StartNewQuestThread(string questGuid)
	{
		this._quests.Insert(0, new QuestMonitor());
		this.GetActiveQuestThread().Start(questGuid);
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x000E0B40 File Offset: 0x000DED40
	private void CheckForceCompleteTutorial()
	{
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		if (currentCharacterRecord == null)
		{
			return;
		}
		bool flag = Dot.Bool(global::QuestManager.ForceCompleteFTE, currentCharacterRecord.ProgressFlagsRecord.adminFlags, false) || currentCharacterRecord.QuestsRecord.questDesignVersion < GlobalQuestData.Instance.forceCompleteFTEVersion;
		if (flag)
		{
			QuestModel model = QuestCatalog.Instance.GetModel(GlobalQuestData.Instance.tutorialCompleteStep.prerequisiteQuestID);
			if (null != model)
			{
				QuestObjectiveModel questObjectiveByUniqueIdentifier = model.GetQuestObjectiveByUniqueIdentifier(GlobalQuestData.Instance.tutorialCompleteStep.prerequisiteQuestObjectiveID);
				if (null != model && null != questObjectiveByUniqueIdentifier && !QuestLog.IsQuestObjectiveComplete(model.GetId(), questObjectiveByUniqueIdentifier.GetUniqueIdentifier()))
				{
					this.ForceCompleteQuestObjective(model, questObjectiveByUniqueIdentifier, false);
					CharacterManager.Instance.SaveProperties(QuestLog.GetCurrentCharacterRecord(), false);
				}
			}
		}
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x000E0C1C File Offset: 0x000DEE1C
	private void MonitorActiveQuestsObjectives(GameObject interactedWith, GameObject killed, bool isObjectiveComplete, QuestEvent evt)
	{
		QuestMonitor activeQuestThread = this.GetActiveQuestThread();
		if (activeQuestThread != null)
		{
			activeQuestThread.MonitorQuestObjectives(interactedWith, killed, isObjectiveComplete, evt);
		}
	}

	// Token: 0x0600254F RID: 9551 RVA: 0x000E0C44 File Offset: 0x000DEE44
	private void MonitorSimpleActiveQuestsObjectives(QuestObjectiveModel.eCompletionType simpleEvent)
	{
		QuestMonitor activeQuestThread = this.GetActiveQuestThread();
		if (activeQuestThread != null)
		{
			activeQuestThread.MonitorSimpleQuestObjectives(simpleEvent);
		}
	}

	// Token: 0x06002550 RID: 9552 RVA: 0x000E0C68 File Offset: 0x000DEE68
	private QuestMonitor GetActiveQuestThread()
	{
		if (this._quests.Count > 0)
		{
			return this._quests[0];
		}
		return null;
	}

	// Token: 0x04003083 RID: 12419
	public static readonly string ForceCompleteFTE = "forceCompleteFTE";

	// Token: 0x04003084 RID: 12420
	public global::QuestManager.QuestCompleteDelegate onQuestComplete;

	// Token: 0x04003085 RID: 12421
	public global::QuestManager.QuestChangeDelegate onQuestChange;

	// Token: 0x04003086 RID: 12422
	public global::QuestManager.ObjectiveChangeDelegate onObjectiveChange;

	// Token: 0x04003087 RID: 12423
	public QuestInteractionMonitor interactionMonitor = new QuestInteractionMonitor();

	// Token: 0x04003088 RID: 12424
	public QuestDisplayMarkerMonitor displayMarkerMonitor = new QuestDisplayMarkerMonitor();

	// Token: 0x04003089 RID: 12425
	public static bool isQuestDebugging;

	// Token: 0x0400308A RID: 12426
	private static global::QuestManager _instance;

	// Token: 0x0400308B RID: 12427
	private List<QuestMonitor> _quests = new List<QuestMonitor>();

	// Token: 0x0400308C RID: 12428
	private static bool _isCurrentlyForceCompletingObjectives;

	// Token: 0x02000B7F RID: 2943
	// (Invoke) Token: 0x06005938 RID: 22840
	public delegate void QuestCompleteDelegate();

	// Token: 0x02000B80 RID: 2944
	// (Invoke) Token: 0x0600593C RID: 22844
	public delegate void QuestChangeDelegate();

	// Token: 0x02000B81 RID: 2945
	// (Invoke) Token: 0x06005940 RID: 22848
	public delegate void ObjectiveChangeDelegate();
}
