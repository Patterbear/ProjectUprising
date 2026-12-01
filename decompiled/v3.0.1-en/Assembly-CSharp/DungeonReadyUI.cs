using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000979 RID: 2425
[Tutorial("Dungeon Ready", null, null, false, -1, null)]
public class DungeonReadyUI : FusionScreenUI
{
	// Token: 0x140000C0 RID: 192
	// (add) Token: 0x0600491B RID: 18715 RVA: 0x0017955C File Offset: 0x0017775C
	// (remove) Token: 0x0600491C RID: 18716 RVA: 0x00179578 File Offset: 0x00177778
	[HideInInspector]
	public event System.Action actionButtonPressedCallback;

	// Token: 0x17000C0F RID: 3087
	// (get) Token: 0x0600491D RID: 18717 RVA: 0x00179594 File Offset: 0x00177794
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C10 RID: 3088
	// (get) Token: 0x0600491E RID: 18718 RVA: 0x00179598 File Offset: 0x00177798
	// (set) Token: 0x0600491F RID: 18719 RVA: 0x001795A0 File Offset: 0x001777A0
	public DungeonReadyUI.eMode Mode
	{
		get
		{
			return this._mode;
		}
		set
		{
			if (value != this._mode)
			{
				this._mode = value;
				this.ConfigureForMode(this._mode);
			}
		}
	}

	// Token: 0x17000C11 RID: 3089
	// (get) Token: 0x06004920 RID: 18720 RVA: 0x001795C4 File Offset: 0x001777C4
	// (set) Token: 0x06004921 RID: 18721 RVA: 0x001795CC File Offset: 0x001777CC
	public static DungeonReadyUI Instance { get; protected set; }

	// Token: 0x06004922 RID: 18722 RVA: 0x001795D4 File Offset: 0x001777D4
	public void Awake()
	{
		DungeonReadyUI.Instance = this;
		if (this.spiritSetsController != null)
		{
			this.spiritSetsController.MainDisplayMode = eGearDisplayMode.DungeonReadySpiritSetScreen;
		}
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		this._spiritInventory = playerController.GetComponent<SpiritInventoryComponent>();
		this._itemInventory = playerController.GetComponent<ItemInventoryComponent>();
		this._ability = playerController.GetComponent<AbilityComponent>();
		this._stats = playerController.Stats;
		CloseButtonController component = this.closeButton.GetComponent<CloseButtonController>();
		component.ExitButtonClicked += this.OnExitButtonClicked;
		component.exitStackOnClick = false;
		this.rewardsView = base.GetComponent<StoryTaskRewardsGridLogic>();
		if (this.partyMembersContainer == null && this._partyMembersContainerPrefab != null && null != this._partyMembersContainerPrefab.Value)
		{
			this.partyMembersContainer = UnityEngine.Object.Instantiate<GameObject>(this._partyMembersContainerPrefab.Value as GameObject);
			this.partyMembersContainer.transform.parent = base.transform.FindChild("Anchor_SideLeft");
			this.partyMembersContainer.transform.localPosition = Vector3.zero;
			this.partyMembersContainer.transform.localScale = Vector3.one;
		}
		if (this.inventoryButtonPlaceholder != null)
		{
			this._itemInventoryButton = this.inventoryButtonPlaceholder.GetGameObject().GetComponentsInChildren<UIButton>(true)[0];
		}
		if (this.spiritsButtonPlaceholder != null)
		{
			this._spiritsButton = this.spiritsButtonPlaceholder.GetGameObject().GetComponentsInChildren<UIButton>(true)[0];
		}
		this._spiritIconPrefab = (GameObject)this.spiritPrefabToLoad.Value;
		UIWindowingSystem.Instance.onWindowOpens += this.OnWindowOpened;
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x06004923 RID: 18723 RVA: 0x0017979C File Offset: 0x0017799C
	public void OnActionButtonPressed()
	{
		if (this.actionButtonPressedCallback != null)
		{
			this.actionButtonPressedCallback();
		}
	}

	// Token: 0x06004924 RID: 18724 RVA: 0x001797B4 File Offset: 0x001779B4
	public void OnLootPressed()
	{
		new UIModalPossibleLootModel
		{
			guaranteedRewards = this._difficulty.Rewards,
			possibleRewards = this._possibleItems
		}.CreateAndShow();
	}

	// Token: 0x06004925 RID: 18725 RVA: 0x001797EC File Offset: 0x001779EC
	public void OnMetapowerPressed()
	{
		UIModalMetapowerModel uimodalMetapowerModel = new UIModalMetapowerModel();
		int num;
		global::PlayerManager.LocalPlayerController().Stats.GetCurrentMetaPowerAll(this._dungeon.element, this.playerCount, out uimodalMetapowerModel.basePlayerRating, out uimodalMetapowerModel.gearRating, out num, out uimodalMetapowerModel.damageTypeBonus, out uimodalMetapowerModel.multiplayerBonus);
		uimodalMetapowerModel.totalPlayerRating = uimodalMetapowerModel.basePlayerRating + uimodalMetapowerModel.gearRating + uimodalMetapowerModel.damageTypeBonus + uimodalMetapowerModel.multiplayerBonus;
		uimodalMetapowerModel.damageType = this._dungeon.element;
		uimodalMetapowerModel.CreateAndShow();
	}

	// Token: 0x06004926 RID: 18726 RVA: 0x00179874 File Offset: 0x00177A74
	private void OnWindowOpened(Window window)
	{
		if (window.windowable != null && UIUtils.IsStackableASpiritScene(window.windowable) && this.spiritSetsController != null)
		{
			this.spiritSetsController.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004927 RID: 18727 RVA: 0x001798B4 File Offset: 0x00177AB4
	public override IEnumerator OnOpened()
	{
		yield return base.StartCoroutine(base.OnOpened());
		base.GetComponent<UIPanel>().alpha = 1f;
		if (ChatTabUI.instance != null)
		{
			ChatTabUI.instance.Window.MoveAfterWindow(this.Window);
		}
		yield break;
	}

	// Token: 0x06004928 RID: 18728 RVA: 0x001798D0 File Offset: 0x00177AD0
	private void OnEnable()
	{
		PartyHandler.Instance.PartyInfoUpdatedEvent += this.OnPartyInfoUpdated;
		PartyHandler.Instance.JoinedPartyEvent += this.JoinedParty;
		MultiplayerSession.OnReadyStateChanged += this.OnReadyStateChanged;
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			SpiritInventoryComponent component = gameObject.GetComponent<SpiritInventoryComponent>();
			ItemInventoryComponent component2 = gameObject.GetComponent<ItemInventoryComponent>();
			if (null != component && null != component2)
			{
				component.SpiritSetSwitchedEvent += this.UpdateSuccessChance;
				component2.ItemSetSwitchedEvent += this.UpdateSuccessChance;
			}
		}
	}

	// Token: 0x06004929 RID: 18729 RVA: 0x00179978 File Offset: 0x00177B78
	private void OnDisable()
	{
		if (PartyHandler.Instance != null)
		{
			PartyHandler.Instance.PartyInfoUpdatedEvent -= this.OnPartyInfoUpdated;
			PartyHandler.Instance.JoinedPartyEvent -= this.JoinedParty;
		}
		MultiplayerSession.OnReadyStateChanged -= this.OnReadyStateChanged;
		if (this._dungeonPower != null)
		{
			this._dungeonPower.gearSetSelector.DataChanged -= this.OnGearSetChanged;
		}
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			SpiritInventoryComponent component = gameObject.GetComponent<SpiritInventoryComponent>();
			ItemInventoryComponent component2 = gameObject.GetComponent<ItemInventoryComponent>();
			if (null != component && null != component2)
			{
				component.SpiritSetSwitchedEvent -= this.UpdateSuccessChance;
				component2.ItemSetSwitchedEvent -= this.UpdateSuccessChance;
			}
		}
	}

	// Token: 0x0600492A RID: 18730 RVA: 0x00179A58 File Offset: 0x00177C58
	public override void Show(bool isShowing, float uiFadeTime)
	{
		base.Show(isShowing, uiFadeTime);
		this.RefreshElementUI();
		if (isShowing)
		{
			if (this.spiritSetsController != null)
			{
				this.spiritSetsController.UpdateInventory();
				this.spiritSetsController.gameObject.SetActive(true);
			}
			this.UpdateSuccessChance();
		}
	}

	// Token: 0x0600492B RID: 18731 RVA: 0x00179AAC File Offset: 0x00177CAC
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (ChatTabUI.instance != null && ChatTabUI.instance.Window != null)
		{
			ChatTabUI.instance.Window.MoveToBack();
		}
		Assets.Unload(this._spiritIconPrefab);
		if (UIWindowingSystem.Instance != null)
		{
			UIWindowingSystem.Instance.onWindowOpens -= this.OnWindowOpened;
		}
		if (EventManager.HasBeenCreated)
		{
			EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		}
		DungeonReadyUI.Instance = null;
	}

	// Token: 0x0600492C RID: 18732 RVA: 0x00179B48 File Offset: 0x00177D48
	public void SetDifficulty(TaskBase task, QuestDifficulty difficulty)
	{
		this._difficulty = difficulty;
		if (difficulty != null)
		{
			this.SetDungeonModel(DungeonCatalog.Instance.GetModel(difficulty.DungeonId), -1, difficulty);
			ShardModel shardType = difficulty.ShardType;
			if (shardType != null)
			{
				ShardInstance shardInstance = CharacterManager.Instance.CurrentCharacter.CurrencyRecord.GetShardInstance(shardType);
				this.costContainer.SetActive(true);
				this.costLabel.SetFormattedText("ID_UI_COST_FORMATTED", new object[]
				{
					difficulty.ShardCost.ToString()
				});
				this.ownedCostLabel.SetFormattedText("ID_UI_OWNED", new object[]
				{
					shardInstance.Quantity.ToString()
				});
				this.costCurrency.SetRedeemer(shardInstance.GetRedeemer(), false);
			}
			if (SpiritRealmStateData.CurrentData != null && difficulty.ProcChances.Count > 0)
			{
				float num = difficulty.ProcChances[0];
				if (this.bonusNodeChanceContainer != null && this.bonusNodeChanceLabel != null)
				{
					this.bonusNodeChanceContainer.SetActive(true);
					this.bonusNodeChanceLabel.gameObject.SetActive(true);
					this.bonusNodeChanceLabel.color = ((num > 0.15f) ? this._dungeonPower.textGreen : this._dungeonPower.textYellow);
					this.bonusNodeChanceLabel.SetFormattedText("ID_TOKEN_PERCENT", new object[]
					{
						Mathf.Ceil(num * 100f).ToString()
					});
				}
			}
			if (this.Mode == DungeonReadyUI.eMode.Host)
			{
				DungeonSetupManager.Instance.SelectTaskDifficulty(task, difficulty.DifficultyType, this._dungeon);
			}
			this.UpdatePossibleItems();
		}
	}

	// Token: 0x0600492D RID: 18733 RVA: 0x00179D00 File Offset: 0x00177F00
	public void SetDungeonModel(DungeonModel model, int endTime)
	{
		DungeonDifficultyHUDLogic component = base.gameObject.GetComponent<DungeonDifficultyHUDLogic>();
		QuestDifficulty.QuestDifficultyType value = (!(component != null)) ? QuestDifficulty.QuestDifficultyType.Unknown : component.Difficulty;
		QuestDifficulty diff = (!(component != null) || component.Task == null) ? null : component.Task.GetDifficulty(new QuestDifficulty.QuestDifficultyType?(value));
		this.SetDungeonModel(model, endTime, diff);
	}

	// Token: 0x0600492E RID: 18734 RVA: 0x00179D6C File Offset: 0x00177F6C
	public void SetDungeonModel(DungeonModel model, int endTime, QuestDifficulty diff)
	{
		QuestDifficulty.QuestDifficultyType type = (diff == null) ? QuestDifficulty.QuestDifficultyType.Unknown : diff.DifficultyType;
		this.actionButtonPressedCallback = null;
		if (this.spiritScrollView != null)
		{
			foreach (object obj in this.spiritScrollView.transform)
			{
				Transform transform = (Transform)obj;
				UnityEngine.Object.Destroy(transform.gameObject);
			}
		}
		if (this.itemScrollView != null)
		{
			foreach (object obj2 in this.itemScrollView.transform)
			{
				Transform transform2 = (Transform)obj2;
				UnityEngine.Object.Destroy(transform2.gameObject);
			}
		}
		if (this.rewardsView != null)
		{
			this.rewardsView.Cleanup();
		}
		if (model == null)
		{
			this.questLabels.SetActive(false);
			if (null != this.eventLabels)
			{
				this.eventLabels.SetActive(false);
			}
			if (this.descriptionHeader != null)
			{
				this.descriptionHeader.gameObject.SetActive(false);
			}
			this.possibleLootHeader.gameObject.SetActive(false);
			if (this.staminaLabel != null)
			{
				this.staminaLabel.text = "ID_?";
			}
			if (this.levelLabel != null)
			{
				this.levelLabel.text = "ID_?";
			}
			if (this.lengthLabel != null)
			{
				this.lengthLabel.text = "ID_?";
			}
			if (this.descriptionLabel != null)
			{
				this.descriptionLabel.text = string.Empty;
			}
			this._staminaCost = 0;
			this._dungeon = null;
			if (this.dungeonNameLabel != null)
			{
				this.dungeonNameLabel.text = "ID_UIPREFAB_Waiting_for_Party_Leader";
				this.dungeonNameLabel.color = GlobalUIData.Instance.genericRed;
			}
			if (null != this.difficultyLevel)
			{
				for (int i = 0; i < this.difficultyLevel.transform.childCount; i++)
				{
					this.difficultyLevel.transform.GetChild(i).gameObject.SetActive(false);
				}
			}
		}
		else
		{
			this._dungeon = model;
			this._dungeonEntryEndTime = endTime;
			if (null != this.eventLabels)
			{
				this.eventLabels.SetActive(false);
			}
			this.questLabels.SetActive(true);
			this._staminaCost = ((diff == null) ? model.staminaCost : diff.StaminaCost);
			int dungeonLevelForPartyWithTask = this._dungeon.GetDungeonLevelForPartyWithTask(DungeonSetupManager.Instance.Task);
			if (null != this.dungeonNameLabel)
			{
				this.dungeonNameLabel.text = this._dungeon.displayName;
				this.dungeonNameLabel.color = this._dungeon.element.GetColor();
			}
			if (null != this.questLineNameLabel)
			{
				QuestLine line = DungeonSetupManager.Instance.Task.Line;
				if (null != line)
				{
					this.questLineNameLabel.LiteralText = line.DisplayName;
				}
			}
			if (this.staminaLabel != null)
			{
				this.staminaLabel.LiteralText = this._staminaCost.ToString();
			}
			if (this.levelLabel != null)
			{
				this.levelLabel.LiteralText = dungeonLevelForPartyWithTask.ToString();
			}
			if (this.lengthLabel != null)
			{
				this.lengthLabel.text = this._dungeon.GetDungeonLengthKey();
			}
			if (this.descriptionLabel != null)
			{
				this.descriptionLabel.text = this._dungeon.description;
			}
			if (this.weaknessLabel != null && this.weaknessIcon != null)
			{
				eElement? eElement = this._dungeon.element.ToElement().WeakTo();
				if (eElement != null)
				{
					this.weaknessLabel.text = eElement.Value.GetLocalizedLabelForElement();
					this.weaknessLabel.color = eElement.Value.GetColor();
					this.weaknessIcon.cachedGameObject.SetActive(true);
					this.weaknessIcon.spriteName = eElement.Value.GetSpriteName();
				}
				else
				{
					this.weaknessLabel.text = "ID_UI_NONE";
					this.weaknessLabel.color = Color.white;
					this.weaknessIcon.cachedGameObject.SetActive(false);
				}
			}
			if (this.descriptionHeader != null)
			{
				this.descriptionHeader.gameObject.SetActive(!string.IsNullOrEmpty(this._dungeon.description));
			}
			if (null != this.difficultyLevel)
			{
				for (int j = 0; j < this.difficultyLevel.transform.childCount; j++)
				{
					this.difficultyLevel.transform.GetChild(this.difficultyLevel.transform.childCount - j - 1).gameObject.SetActive(j <= (int)this._dungeon.difficulty);
				}
			}
			if (this.dungeonArt != null)
			{
				this.dungeonArt.LoadMainTexture((!this._dungeon.IsCompleted) ? this._dungeon.DungeonAvailableTexturePath : this._dungeon.DungeonCompletedTexturePath);
			}
			if (this.itemScrollView != null)
			{
				List<ItemModel> possibleItems = this._possibleItems;
				foreach (ItemModel model2 in possibleItems)
				{
					InventoryItemController inventoryItemController = InventoryItemController.Create(this.itemScrollView);
					UnityEngine.Object.Destroy(inventoryItemController.gameObject.GetComponent<FusionDragDropItem>());
					inventoryItemController.SetGearInstance(eGearDisplayMode.DungeonReadySpiritSetScreen, new ItemInstance(model2));
				}
				this.itemScrollView.GetComponent<UIGrid>().Reposition();
				UIScrollView componentInParent = this.itemScrollView.GetComponentInParent<UIScrollView>();
				if (componentInParent != null)
				{
					componentInParent.ResetPosition();
				}
			}
			this.equipmentSlots.ElementTypes = this._dungeon.element.GetElements();
			this.equipmentSlots.RefreshElementVFX();
			this.ShowElementTypeUI();
			DungeonDifficultyHUDLogic component = base.gameObject.GetComponent<DungeonDifficultyHUDLogic>();
			if (component != null)
			{
				if (component.dungeonPower != null)
				{
					this._dungeonPower = component.dungeonPower;
					component.dungeonPower.SetUp(this._dungeon, type);
					this._dungeonPower.gearSetSelector.DataChanged += this.OnGearSetChanged;
				}
				this.actionButtonPressedCallback = (System.Action)Delegate.Combine(this.actionButtonPressedCallback, new System.Action(component.AcceptTask));
			}
			this.partyNumPlayersContainer.SetNumPlayers(model.maxCharacters);
		}
		this.UpdateNumPlayers();
		this._battlePlanCost = StoryLogQuery.GetTaskBattlePlanCost(DungeonSetupManager.Instance.Task);
		if (this.costContainer != null && this.costLabel != null && this._battlePlanCost > 0)
		{
			this.costContainer.SetActive(true);
			this.costLabel.SetFormattedText("ID_UI_COST_FORMATTED", new object[]
			{
				this._battlePlanCost.ToString()
			});
			FusionSectorBattleManager manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
			this.ownedCostLabel.SetFormattedText("ID_UI_OWNED", new object[]
			{
				manager.Participant.BattlePlans.ToString()
			});
		}
		if (this.invitePartyButtonLabel != null)
		{
			this.invitePartyButtonLabel.text = ((PartyHandler.PartyMembers == null || PartyHandler.PartyMembers.Count <= 1) ? "ID_UI_BUTTON_INVITEPARTY" : "ID_UI_BUTTON_MANAGEPARTY");
		}
		if (this.invitePartyButton)
		{
			this.invitePartyButton.GetComponent<UIButton>().isEnabled = (model != null && model.maxCharacters > 1 && GameStateManager.Instance.State != eGameState.Town);
		}
		if (null != this.partyMembersContainer)
		{
			Collider[] componentsInChildren = this.partyMembersContainer.GetComponentsInChildren<Collider>();
			foreach (Collider collider in componentsInChildren)
			{
				collider.enabled = true;
			}
		}
		this.SetSpiritSets();
		this.ConfigureForMode(this._mode);
		base.StartCoroutine(this.Wait1ViewSetup());
	}

	// Token: 0x0600492F RID: 18735 RVA: 0x0017A6B8 File Offset: 0x001788B8
	private IEnumerator Wait1ViewSetup()
	{
		yield return null;
		UIFusionWidgetContainer fusionTitleContainer = this.questLabels.GetComponent<UIFusionWidgetContainer>();
		if (fusionTitleContainer != null)
		{
			fusionTitleContainer.Center();
		}
		if (this.spiritScrollView != null)
		{
			if (this.spiritScrollView.transform.childCount > 0)
			{
				this.possibleLootHeader.gameObject.SetActive(true);
				this.spiritScrollView.GetComponent<UIGrid>().Reposition();
				UIScrollView scroll = this.spiritScrollView.GetComponentInParent<UIScrollView>();
				if (scroll != null)
				{
					this.spiritScrollArrows.SetActive(scroll.shouldMoveHorizontally);
					scroll.RestrictWithinBounds(true);
					scroll.ResetPosition();
				}
			}
			else
			{
				this.possibleLootHeader.gameObject.SetActive(false);
			}
		}
		if (this.itemScrollView != null)
		{
			if (this.itemScrollView.transform.childCount > 0)
			{
				this.possibleLootHeader.gameObject.SetActive(true);
				this.itemScrollView.GetComponent<UIGrid>().Reposition();
				UIScrollView scroll2 = this.itemScrollView.GetComponentInParent<UIScrollView>();
				if (scroll2 != null)
				{
					if (this.itemScrollArrows != null)
					{
						this.itemScrollArrows.SetActive(scroll2.shouldMoveHorizontally);
					}
					scroll2.ResetPosition();
				}
			}
			else
			{
				this.possibleLootHeader.gameObject.SetActive(false);
			}
		}
		if (this._difficulty == null)
		{
			DebugSystem.LogError("Trying to start a dungeon with a null difficulty!");
		}
		while (this._difficulty == null || this._dungeon == null)
		{
			yield return null;
		}
		if (this.rewardsView != null)
		{
			List<RedeemerItem> rewards = this._difficulty.Rewards;
			List<ItemModel> items = this._possibleItems;
			if (items == null)
			{
				items = new List<ItemModel>();
			}
			if (rewards == null)
			{
				rewards = new List<RedeemerItem>();
			}
			this.rewardsView.SetUp(rewards, items, 5, true);
		}
		yield break;
	}

	// Token: 0x06004930 RID: 18736 RVA: 0x0017A6D4 File Offset: 0x001788D4
	private void UpdatePossibleItems()
	{
		if (DungeonSetupManager.Instance.Dungeon != null)
		{
			this._possibleItems = LootListReader.Instance.GetLootListPreview(this._dungeon);
			int maxBestPossibleLootItemsShown = GlobalBalanceData.Instance.maxBestPossibleLootItemsShown;
			if (this._possibleItems.Count > maxBestPossibleLootItemsShown)
			{
				this._possibleItems.RemoveRange(maxBestPossibleLootItemsShown, this._possibleItems.Count - maxBestPossibleLootItemsShown);
			}
		}
	}

	// Token: 0x06004931 RID: 18737 RVA: 0x0017A744 File Offset: 0x00178944
	private void ShowElementTypeUI()
	{
		if (this._dungeon != null && this.elementTypeGrid != null)
		{
			List<eElement> elements = this._dungeon.element.GetElements();
			if (elements.Count > 0)
			{
				for (int i = 0; i < elements.Count; i++)
				{
					bool active = this.ShowDungeonElementHighlight(elements[i]);
					if (!this.elementUIItems.ContainsKey(elements[i]))
					{
						GameObject gameObject = NGUITools.AddChild(this.elementTypeGrid.gameObject, this.elementTypePrefab);
						this.elementUIItems[elements[i]] = gameObject;
						if (null != gameObject)
						{
							UISprite component = gameObject.GetComponent<UISprite>();
							component.spriteName = elements[i].GetSpriteName();
							component.color = elements[i].GetColor();
							ElementInfoController component2 = gameObject.GetComponent<ElementInfoController>();
							component2.TooltipData = new ElementTooltipData
							{
								ElementType = elements[i]
							};
							if (!this.elementHighLights.ContainsKey(elements[i]))
							{
								UIInsert componentInChildren = gameObject.GetComponentInChildren<UIInsert>();
								componentInChildren.LoadFromPrefab(elements[i].GetVFXPath());
								componentInChildren.RefreshDepth();
								this.elementHighLights[elements[i]] = componentInChildren;
								this.elementHighLights[elements[i]].gameObject.SetActive(active);
							}
							gameObject.transform.localScale = Vector3.one;
						}
					}
				}
				this.elementTypeGrid.Reposition();
				this.elementDescriptionText.gameObject.SetActive(true);
			}
			else
			{
				this.elementDescriptionText.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06004932 RID: 18738 RVA: 0x0017A908 File Offset: 0x00178B08
	private bool ShowDungeonElementHighlight(eElement element)
	{
		for (int i = 0; i < this.equipmentSlots.slots.Length; i++)
		{
			GearController gearController = this.equipmentSlots.slots[i].gearController;
			if (gearController != null && !gearController.gameObject.activeSelf)
			{
				return false;
			}
			ItemInstance instanceForSlot = this.equipmentSlots.GetInstanceForSlot(i);
			if (instanceForSlot != null && (instanceForSlot.ElementType == element || instanceForSlot.ElementType == eElement.Omni))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004933 RID: 18739 RVA: 0x0017A994 File Offset: 0x00178B94
	private void OnGearSetChanged(SlotGroupController sender)
	{
		this.RefreshElementUI();
	}

	// Token: 0x06004934 RID: 18740 RVA: 0x0017A99C File Offset: 0x00178B9C
	private void RefreshElementUI()
	{
		if (this._dungeon != null && null != this.elementTypeGrid)
		{
			List<eElement> elements = this._dungeon.element.GetElements();
			for (int i = 0; i < elements.Count; i++)
			{
				bool active = this.ShowDungeonElementHighlight(elements[i]);
				if (this.elementHighLights.ContainsKey(elements[i]))
				{
					this.elementHighLights[elements[i]].gameObject.SetActive(active);
				}
			}
		}
	}

	// Token: 0x06004935 RID: 18741 RVA: 0x0017AA38 File Offset: 0x00178C38
	private void UpdateSuccessChance()
	{
		if (this.readyButton == null || this.enterDungeonButton == null)
		{
			return;
		}
		UIButton component = this.readyButton.GetComponent<UIButton>();
		UIButton component2 = this.enterDungeonButton.GetComponent<UIButton>();
		if (this._dungeonPower != null && this._dungeonPower.UpdateMetaPower())
		{
			if (component != null && component2 != null)
			{
				foreach (UITweener uitweener in component2.GetComponentsInChildren<UITweener>())
				{
					uitweener.enabled = true;
				}
				component.isEnabled = true;
				component2.isEnabled = true;
				component2.UpdateColor(true);
			}
		}
		else
		{
			if (component != null && component2 != null)
			{
				foreach (UITweener uitweener2 in component2.GetComponentsInChildren<UITweener>())
				{
					uitweener2.enabled = false;
				}
				component.isEnabled = false;
				component2.isEnabled = false;
				component2.UpdateColor(true);
			}
			if (this._mode == DungeonReadyUI.eMode.MultiplayerJoin && MultiplayerSession.GetPlayerReadyState() == MultiplayerSession.eReadyState.Ready)
			{
				this.ToggleBetweenReadyAndPreparing();
			}
		}
	}

	// Token: 0x06004936 RID: 18742 RVA: 0x0017AB78 File Offset: 0x00178D78
	private void SetSpiritSets()
	{
		if (this.spiritSetsController != null)
		{
			this.spiritSetsController.DungeonElement = ((!(this._dungeon == null)) ? this._dungeon.element.ToElement() : eElement.None);
		}
	}

	// Token: 0x06004937 RID: 18743 RVA: 0x0017ABC8 File Offset: 0x00178DC8
	private IEnumerator DestroyClone(GameObject clone)
	{
		yield return new WaitForSeconds(3f);
		UnityEngine.Object.Destroy(clone);
		yield break;
	}

	// Token: 0x06004938 RID: 18744 RVA: 0x0017ABEC File Offset: 0x00178DEC
	private bool CheckIfHasSpirit(int currentSetIndex)
	{
		int numSpiritSlots = SecureCharacterRecordEntrySpirits.NumSpiritSlots;
		for (int i = 0; i < numSpiritSlots; i++)
		{
			if (this._spiritInventory.GetSpirit(i, currentSetIndex) != null)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004939 RID: 18745 RVA: 0x0017AC28 File Offset: 0x00178E28
	private void ConfigureForMode(DungeonReadyUI.eMode mode)
	{
		bool flag = mode == DungeonReadyUI.eMode.Host;
		if (this.invitePartyButton != null)
		{
			this.invitePartyButton.SetActive(flag);
		}
		if (this.enterDungeonButton != null)
		{
			this.enterDungeonButton.SetActive(flag);
		}
		if (this.readyButton != null)
		{
			this.readyButton.SetActive(!flag);
		}
		if (this.backButton != null)
		{
			this.backButton.SetActive(flag);
		}
	}

	// Token: 0x0600493A RID: 18746 RVA: 0x0017ACB4 File Offset: 0x00178EB4
	private void TrackDungeonGate()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["stamina"] = CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Stamina;
		hashtable["stamina_max"] = CharacterManager.Instance.CurrentCharacter.SparxCharacterData.MaxStamina;
		hashtable["stamina_required"] = this._staminaCost;
		hashtable["spirit_count"] = this._spiritInventory.SpiritCount;
		hashtable["spirit_max"] = this._spiritInventory.MaxSpirits;
		hashtable["meta_power"] = MetaPowerCalculator.GetLocalPlayerMetaPower();
		if (this._dungeon != null)
		{
			hashtable["dungeon_id"] = this._dungeon.GetId();
			hashtable["dungeon_name"] = this._dungeon.displayName;
			hashtable["dungeon_name"] = this._dungeon.displayName;
			hashtable["dungeon_nickname"] = this._dungeon.biNickname;
		}
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.DUNGEON_GATES, 1, hashtable, false);
	}

	// Token: 0x0600493B RID: 18747 RVA: 0x0017ADE8 File Offset: 0x00178FE8
	private IEnumerator AcceptTaskAndStartDungeon()
	{
		if (this._dungeon != null && this._dungeon.GetDungeonCompletionPossibility(this._dungeon.GetDungeonLevelForPartyWithTask(DungeonSetupManager.Instance.Task), this._stats, this.GetCurrentDifficulty(), this.playerCount) == eDungeonCompletionPossibility.Impossible)
		{
			yield break;
		}
		SparxAPI.ShowLoadingSpinner();
		this._startingDungeon = true;
		this.enterDungeonButton.GetComponent<UIButton>().isEnabled = false;
		this.rightArrowButton.isEnabled = false;
		this.leftArrowButton.isEnabled = false;
		if (this._itemInventoryButton != null)
		{
			this._itemInventoryButton.isEnabled = false;
		}
		if (this._spiritsButton != null)
		{
			this._spiritsButton.isEnabled = false;
		}
		if (null != this.relicsButton)
		{
			this.relicsButton.isEnabled = false;
		}
		if (null != this.invitePartyButton)
		{
			this.invitePartyButton.GetComponent<UIButton>().isEnabled = false;
		}
		if (null != this.partyMembersContainer)
		{
			Collider[] partyColliders = this.partyMembersContainer.GetComponentsInChildren<Collider>();
			foreach (Collider c in partyColliders)
			{
				c.enabled = false;
			}
		}
		DungeonDifficultyHUDLogic diff = base.GetComponent<DungeonDifficultyHUDLogic>();
		if (diff != null)
		{
			diff.difficultySelectionHUDLogic.ToggleTabs(false);
			yield return Coroutines.Run(diff.AcceptTaskAndStartDungeon());
		}
		TransitionModel transition = (!(diff != null)) ? null : DungeonSetupManager.GetTransitionForTask(diff.Task);
		DungeonSetupManager.Instance.ShouldWaitOnTransition = true;
		DungeonSetupManager.Instance.StartDungeon(delegate
		{
			DebugSystem.Log("DungeonReadyUI.OnEnterDungeon completed", LogType.Log);
		}, false);
		UIUtils.ShowLoadingScreen(delegate
		{
			SparxAPI.HideLoadingSpinner();
			DungeonSetupManager.Instance.ShouldWaitOnTransition = false;
			base.Close();
		}, null, transition);
		yield break;
	}

	// Token: 0x0600493C RID: 18748 RVA: 0x0017AE04 File Offset: 0x00179004
	public void OnEnterDungeon()
	{
		if (DynamicEventEntryData.HasEventEnded(this._dungeonEntryEndTime))
		{
			this.ShowEventEndedNotification();
			return;
		}
		if (this._staminaCost > CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Stamina)
		{
			this.ShowStaminaWarning();
			return;
		}
		if (this._spiritInventory.AreSpiritsOverflowing)
		{
			this.ShowSpiritWarning();
			return;
		}
		if (this._itemInventory.IsOverflowingWithItems)
		{
			this.ShowItemWarning();
			return;
		}
		if (this._itemInventory.IsOverflowingWithComponents)
		{
			this.ShowComponentWarning();
			return;
		}
		if (this._ability.HasMismatchWithWeapons())
		{
			this.ShowAbilityMismatchWarning(new System.Action(this.ContinueDifficultyCheck));
			return;
		}
		if (this._mode != DungeonReadyUI.eMode.MultiplayerJoin && this._dungeon != null && this._dungeon.GetDungeonCompletionPossibility(this._dungeon.GetDungeonLevelForPartyWithTask(DungeonSetupManager.Instance.Task), this._stats, this.GetCurrentDifficulty(), this.playerCount) < eDungeonCompletionPossibility.GoodPossibility)
		{
			this.ShowDifficultyDialog(new System.Action(this.ContinueToDungeon));
			return;
		}
		this.ContinueToDungeon();
	}

	// Token: 0x0600493D RID: 18749 RVA: 0x0017AF24 File Offset: 0x00179124
	private void ContinueDifficultyCheck()
	{
		if (this._mode != DungeonReadyUI.eMode.MultiplayerJoin && this._dungeon != null && this._dungeon.GetDungeonCompletionPossibility(this._dungeon.GetDungeonLevelForPartyWithTask(DungeonSetupManager.Instance.Task), this._stats, this.GetCurrentDifficulty(), this.playerCount) < eDungeonCompletionPossibility.GoodPossibility)
		{
			this.ShowDifficultyDialog(new System.Action(this.ContinueToDungeon));
			return;
		}
		this.ContinueToDungeon();
	}

	// Token: 0x0600493E RID: 18750 RVA: 0x0017AFA0 File Offset: 0x001791A0
	private void ContinueToDungeon()
	{
		if (this == null)
		{
			return;
		}
		if (!this.HasBattlePlansToEnter())
		{
			this.ShowBattlePlanWarning(new System.Action(this.ContinueToDungeon));
			return;
		}
		if (!this.HasShardsToEnter())
		{
			this.ShowShardWarning(new System.Action(this.ContinueToDungeon));
			return;
		}
		CharacterManager.Instance.CurrentCharacter.AbilitiesRecord.Update(null, false);
		CharacterManager.Instance.CurrentCharacter.EquipmentRecord.Update(null, false);
		if (this._mode != DungeonReadyUI.eMode.MultiplayerJoin)
		{
			if (MultiplayerSession.AllPlayersReady)
			{
				if (!this._startingDungeon)
				{
					Coroutines.Run(this.AcceptTaskAndStartDungeon());
				}
			}
			else
			{
				int numberOfPlayersInParty = MultiplayerSession.NumberOfPlayersInParty;
				int numberOfReadyPlayersInGame = MultiplayerSession.NumberOfReadyPlayersInGame;
				int num = numberOfPlayersInParty - numberOfReadyPlayersInGame;
				UIModalModel uimodalModel = new UIModalModel();
				uimodalModel.visualStyle = eModalVisualStyle.GeneralDialogue;
				if (num == 1)
				{
					uimodalModel.textTitle = "ID_UI_PLAYER_NOT_READY";
					uimodalModel.textBody = "ID_UI_START_WITHOUT_ONE";
				}
				else
				{
					uimodalModel.textTitle = "ID_UI_PLAYER_NOT_READY";
					uimodalModel.PreLocalizedTextBody = Localizer.Format("ID_START_WITHOUT_PLAYERS", new object[]
					{
						num.ToString()
					});
				}
				uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_START";
				uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_WAIT";
				uimodalModel.action = delegate(eModalButtons result)
				{
					if (result == eModalButtons.Accept && !this._startingDungeon)
					{
						Coroutines.Run(this.AcceptTaskAndStartDungeon());
					}
				};
				UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
				uimodalWindow.SetLayerRecursively(LayerMask.NameToLayer("Front"));
			}
		}
	}

	// Token: 0x0600493F RID: 18751 RVA: 0x0017B118 File Offset: 0x00179318
	public void OnReady()
	{
		this.ToggleBetweenReadyAndPreparing();
	}

	// Token: 0x06004940 RID: 18752 RVA: 0x0017B120 File Offset: 0x00179320
	private void ToggleBetweenReadyAndPreparing()
	{
		if (this._staminaCost > CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Stamina)
		{
			MultiplayerSession.DetermineReadyState(this._dungeon);
			this.ShowStaminaWarning();
			return;
		}
		if (!this.HasShardsToEnter())
		{
			this.ShowShardWarning(new System.Action(this.OnActionButtonPressed));
			return;
		}
		if (!this.HasBattlePlansToEnter())
		{
			this.ShowBattlePlanWarning(new System.Action(this.OnActionButtonPressed));
			return;
		}
		if (this._spiritInventory.AreSpiritsOverflowing)
		{
			MultiplayerSession.DetermineReadyState(this._dungeon);
			this.ShowSpiritWarning();
			return;
		}
		if (this._itemInventory.IsOverflowingWithItems)
		{
			MultiplayerSession.DetermineReadyState(this._dungeon);
			this.ShowItemWarning();
			return;
		}
		if (this._itemInventory.IsOverflowingWithComponents)
		{
			MultiplayerSession.DetermineReadyState(this._dungeon);
			this.ShowComponentWarning();
			return;
		}
		CharacterManager.Instance.CurrentCharacter.AbilitiesRecord.Update(null, false);
		CharacterManager.Instance.CurrentCharacter.EquipmentRecord.Update(null, false);
		if (this._mode == DungeonReadyUI.eMode.MultiplayerJoin)
		{
			if (MultiplayerSession.GetPlayerReadyState() == MultiplayerSession.eReadyState.Ready)
			{
				MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.Preparing);
			}
			else
			{
				MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.Ready);
			}
		}
		this.UpdateSuccessChance();
	}

	// Token: 0x06004941 RID: 18753 RVA: 0x0017B25C File Offset: 0x0017945C
	private void OnReadyStateChanged()
	{
		if (this._mode == DungeonReadyUI.eMode.MultiplayerJoin)
		{
			if (MultiplayerSession.GetPlayerReadyState() == MultiplayerSession.eReadyState.Ready)
			{
				this.readyButtonLabel.text = "ID_UI_DUNGEONREADY_WAITING";
				if (null != this.waitingMessage)
				{
					this.waitingMessage.SetActive(true);
				}
				this.rightArrowButton.isEnabled = false;
				this.leftArrowButton.isEnabled = false;
				if (this._itemInventoryButton != null)
				{
					this._itemInventoryButton.isEnabled = false;
				}
				if (this._spiritsButton != null)
				{
					this._spiritsButton.isEnabled = false;
				}
				if (null != this.relicsButton)
				{
					this.relicsButton.isEnabled = false;
				}
				this.checkmarkSprite.gameObject.SetActive(true);
			}
			else
			{
				this.readyButtonLabel.text = "ID_UI_DUNGEONREADY_READY";
				if (null != this.waitingMessage)
				{
					this.waitingMessage.SetActive(false);
				}
				this.rightArrowButton.isEnabled = true;
				this.leftArrowButton.isEnabled = true;
				if (this._itemInventoryButton != null)
				{
					this._itemInventoryButton.isEnabled = true;
				}
				if (this._spiritsButton != null)
				{
					this._spiritsButton.isEnabled = true;
				}
				if (null != this.relicsButton)
				{
					this.relicsButton.isEnabled = true;
				}
				this.checkmarkSprite.gameObject.SetActive(false);
			}
		}
		this.UpdateSuccessChance();
	}

	// Token: 0x06004942 RID: 18754 RVA: 0x0017B3E8 File Offset: 0x001795E8
	private bool HasShardsToEnter()
	{
		if (this._difficulty != null)
		{
			ShardModel shardType = this._difficulty.ShardType;
			if (shardType != null)
			{
				SecureCharacterRecordEntryCurrency currencyRecord = CharacterManager.Instance.CurrentCharacter.CurrencyRecord;
				ShardInstance shardInstance = currencyRecord.GetShardInstance(shardType);
				if (shardInstance.Quantity < this._difficulty.ShardCost)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06004943 RID: 18755 RVA: 0x0017B44C File Offset: 0x0017964C
	private bool HasBattlePlansToEnter()
	{
		TaskBase task = DungeonSetupManager.Instance.Task;
		if (task != null && this._battlePlanCost > 0)
		{
			FusionSectorBattleManager manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
			if (manager != null && manager.Participant.BattlePlans < this._battlePlanCost)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004944 RID: 18756 RVA: 0x0017B4A0 File Offset: 0x001796A0
	private void ShowShardWarning(System.Action onSuccess)
	{
		if (this._difficulty != null)
		{
			ShardModel shardType = this._difficulty.ShardType;
			if (shardType != null)
			{
				RedeemerItem itemToBuy = new RedeemerItem("charactershards", shardType.GetName(), this._difficulty.ShardCost, null);
				InlineBuyModalModel inlineBuyModalModel = new InlineBuyModalModel(itemToBuy, onSuccess, "ID_UI_NeedMoreCurrency");
				inlineBuyModalModel.CreateAndShow();
			}
		}
	}

	// Token: 0x06004945 RID: 18757 RVA: 0x0017B504 File Offset: 0x00179704
	private void ShowBattlePlanWarning(System.Action onSuccess)
	{
		TaskBase task = DungeonSetupManager.Instance.Task;
		if (task != null)
		{
			RedeemerItem itemToBuy = new RedeemerItem("characterbattleplans", string.Empty, this._battlePlanCost, null);
			InlineBuyModalModel inlineBuyModalModel = new InlineBuyModalModel(itemToBuy, onSuccess, "ID_UI_NeedMoreCurrency");
			inlineBuyModalModel.CreateAndShow();
		}
	}

	// Token: 0x06004946 RID: 18758 RVA: 0x0017B550 File Offset: 0x00179750
	private void ShowStaminaWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_TOOLITTLESTAMINATOTAL_DUNGEON";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
		uimodalWindow.SetLayerRecursively(LayerMask.NameToLayer("Front"));
		this.TrackDungeonGate();
	}

	// Token: 0x06004947 RID: 18759 RVA: 0x0017B5A8 File Offset: 0x001797A8
	private void ShowEventEndedNotification()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_DUNGEON_EVENT_HAS_ENDED";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		uimodalModel.action = delegate(eModalButtons button)
		{
			this.ExitScreen();
		};
		UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
		uimodalWindow.SetLayerRecursively(LayerMask.NameToLayer("Front"));
	}

	// Token: 0x06004948 RID: 18760 RVA: 0x0017B60C File Offset: 0x0017980C
	private void ShowAbilityMismatchWarning(System.Action onContinue)
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralDialogue_2Buttons;
		uimodalModel.textBody = "ID_UI_MODAL_ABILITYMISMATCH_DUNGEON";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_MODAL_ABILITYMISMATCH_ACCEPTBUTTON";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept)
			{
				UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_SWATCharacterMenu_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
			}
			else if (button == eModalButtons.Decline && onContinue != null)
			{
				onContinue();
			}
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06004949 RID: 18761 RVA: 0x0017B670 File Offset: 0x00179870
	private void ShowSpiritWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_SPIRITSFULL_DUNGEON";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_MODAL_SPIRITSFULL_ACCEPTBUTTON";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if ((button & eModalButtons.Accept) > (eModalButtons)0)
			{
				UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Crew/UI_SWATCrew_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
			}
		};
		uimodalModel.CreateAndShow();
		this.TrackDungeonGate();
	}

	// Token: 0x0600494A RID: 18762 RVA: 0x0017B6DC File Offset: 0x001798DC
	private void ShowItemWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_ITEMSFULL_DUNGEON";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_MODAL_ITEMSFULL_ACCEPTBUTTON";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if ((button & eModalButtons.Accept) > (eModalButtons)0)
			{
				UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_SWATInventory_Container", UIHierarchyHelper.eUIType.None, null, false);
			}
		};
		UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
		uimodalWindow.SetLayerRecursively(LayerMask.NameToLayer("Front"));
		this.TrackDungeonGate();
	}

	// Token: 0x0600494B RID: 18763 RVA: 0x0017B758 File Offset: 0x00179958
	private void ShowComponentWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_COMPONENTSFULL_DUNGEON";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_MODAL_COMPONENTSFULL_ACCEPTBUTTON";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if ((button & eModalButtons.Accept) > (eModalButtons)0)
			{
				GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_SWATInventory_Container", UIHierarchyHelper.eUIType.None, null, false);
				if (gameObject != null)
				{
					gameObject.GetComponent<InventoryUIController>().SetLaunchParameter("components");
				}
			}
		};
		UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
		uimodalWindow.SetLayerRecursively(LayerMask.NameToLayer("Front"));
		this.TrackDungeonGate();
	}

	// Token: 0x0600494C RID: 18764 RVA: 0x0017B7D4 File Offset: 0x001799D4
	public void OnInviteFriends()
	{
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(this._friendListPrefab.PathWithoutExtension, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		if (gameObject == null)
		{
			return;
		}
		FriendsListUIController component = gameObject.GetComponent<FriendsListUIController>();
		component.CurrentStatus = FriendsListUIController.eFriendListStatus.PartyInvite;
		if (this.popupShowPartyMembersContainer)
		{
			UIPanel componentInChildren = this.partyMembersContainer.GetComponentInChildren<UIPanel>();
			UIPanel componentInChildren2 = gameObject.GetComponentInChildren<UIPanel>();
			componentInChildren.depth = componentInChildren2.depth + componentInChildren.depth;
		}
	}

	// Token: 0x0600494D RID: 18765 RVA: 0x0017B84C File Offset: 0x00179A4C
	private void OnExitButtonClicked()
	{
		this.ExitScreen();
	}

	// Token: 0x0600494E RID: 18766 RVA: 0x0017B854 File Offset: 0x00179A54
	public void OnBackButtonClicked()
	{
		this.OnBackButton();
	}

	// Token: 0x0600494F RID: 18767 RVA: 0x0017B85C File Offset: 0x00179A5C
	public void OnBackButton()
	{
		if (PartyHandler.IsInParty)
		{
			if (PartyHandler.NumberInParty <= 1 && PartyHandler.NumberInvitee <= 0 && this._mode == DungeonReadyUI.eMode.Host)
			{
				DungeonSetupManager.Instance.CleanUp(delegate
				{
					if (this == null)
					{
						return;
					}
					this.Cleanup();
					base.Close();
				});
			}
			else
			{
				UIModalModel uimodalModel = new UIModalModel();
				uimodalModel.visualStyle = eModalVisualStyle.GeneralDialogue;
				uimodalModel.textBody = "ID_UI_LEAVEPARTY_BODY";
				uimodalModel.textTitle = "ID_UI_LEAVEPARTY_TITLE";
				uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_LEAVEPARTY_BUTTON";
				uimodalModel.buttons[eModalButtons.Accept].color = eButtonColor.Red;
				uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_CANCEL";
				uimodalModel.action = delegate(eModalButtons button)
				{
					if (button == eModalButtons.Accept)
					{
						DungeonSetupManager.Instance.CleanUp(delegate
						{
							this.Cleanup();
							base.Close();
						});
					}
				};
				UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
				uimodalWindow.SetLayerRecursively(LayerMask.NameToLayer("Front"));
			}
		}
		else
		{
			base.Close();
		}
	}

	// Token: 0x06004950 RID: 18768 RVA: 0x0017B944 File Offset: 0x00179B44
	public void OnCloseButton()
	{
		this.ExitScreen();
	}

	// Token: 0x06004951 RID: 18769 RVA: 0x0017B94C File Offset: 0x00179B4C
	private void Cleanup()
	{
		if (this._dungeonPower != null)
		{
			this._dungeonPower.Cleanup();
		}
	}

	// Token: 0x06004952 RID: 18770 RVA: 0x0017B96C File Offset: 0x00179B6C
	private void CloseAllWindows()
	{
		base.Close();
		UIWindowingSystem.Instance.CloseAllWindows(false);
	}

	// Token: 0x06004953 RID: 18771 RVA: 0x0017B980 File Offset: 0x00179B80
	private void ExitScreen()
	{
		if (this._startingDungeon)
		{
			return;
		}
		if (PartyHandler.IsInParty)
		{
			if (PartyHandler.NumberInParty <= 1 && PartyHandler.NumberInvitee <= 0 && this._mode == DungeonReadyUI.eMode.Host)
			{
				DungeonSetupManager.Instance.CleanUp(delegate
				{
					this.Cleanup();
					this.CloseAllWindows();
				});
			}
			else
			{
				UIModalModel uimodalModel = new UIModalModel();
				uimodalModel.visualStyle = eModalVisualStyle.GeneralDialogue;
				uimodalModel.textBody = "ID_UI_LEAVEPARTY_BODY";
				uimodalModel.textTitle = "ID_UI_LEAVEPARTY_TITLE";
				uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_LEAVEPARTY_BUTTON";
				uimodalModel.buttons[eModalButtons.Accept].color = eButtonColor.Red;
				uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_CANCEL";
				uimodalModel.action = delegate(eModalButtons button)
				{
					if (button == eModalButtons.Accept)
					{
						DungeonSetupManager.Instance.CleanUp(delegate
						{
							this.Cleanup();
							this.CloseAllWindows();
						});
					}
				};
				UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
				uimodalWindow.SetLayerRecursively(LayerMask.NameToLayer("Front"));
			}
		}
		else
		{
			if (!this._startingDungeon)
			{
				DungeonSetupManager.Instance.SelectTaskDifficulty(null, QuestDifficulty.QuestDifficultyType.Unknown, null);
				if (OpportunityController.Instance.IsActiveOpportunityExpired)
				{
					OpportunityController.Instance.DeclineCurrentOpportunity();
				}
			}
			this.Cleanup();
			this.CloseAllWindows();
		}
	}

	// Token: 0x06004954 RID: 18772 RVA: 0x0017BAAC File Offset: 0x00179CAC
	private void OnPartyInfoUpdated(Id leader, List<PartyMemberData> members, List<PartyInviteeData> invitees)
	{
		this.UpdateNumPlayers();
	}

	// Token: 0x06004955 RID: 18773 RVA: 0x0017BAB4 File Offset: 0x00179CB4
	private void JoinedParty(PartyInfoData data)
	{
		this.UpdateNumPlayers();
	}

	// Token: 0x06004956 RID: 18774 RVA: 0x0017BABC File Offset: 0x00179CBC
	private void UpdateNumPlayers()
	{
		if (this.invitePartyButtonLabel != null)
		{
			this.invitePartyButtonLabel.text = ((PartyHandler.PartyMembers == null || PartyHandler.PartyMembers.Count <= 1) ? "ID_UI_BUTTON_INVITEPARTY" : "ID_UI_BUTTON_MANAGEPARTY");
		}
		this.playerCount = ((PartyHandler.PartyMembers != null) ? PartyHandler.PartyMembers.Count : 1);
		if (this._dungeonPower != null)
		{
			this._dungeonPower.SetNumPlayers(this.playerCount);
		}
		this.UpdateSuccessChance();
		this.UpdatePossibleItems();
	}

	// Token: 0x06004957 RID: 18775 RVA: 0x0017BB5C File Offset: 0x00179D5C
	private void ShowDifficultyDialog(System.Action onAccept)
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralDialogue;
		uimodalModel.textBody = "ID_UI_DifficultyDialogBody";
		uimodalModel.textTitle = "ID_UI_DifficultyDialogTitle";
		uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_CANCEL";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept && onAccept != null)
			{
				onAccept();
			}
		};
		UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
		uimodalWindow.SetLayerRecursively(LayerMask.NameToLayer("Front"));
	}

	// Token: 0x06004958 RID: 18776 RVA: 0x0017BBD8 File Offset: 0x00179DD8
	public int GetCurrentDifficulty()
	{
		DungeonDifficultyHUDLogic component = base.gameObject.GetComponent<DungeonDifficultyHUDLogic>();
		QuestDifficulty.QuestDifficultyType questDifficultyType = (!(component != null)) ? QuestDifficulty.QuestDifficultyType.Unknown : component.Difficulty;
		if (questDifficultyType != QuestDifficulty.QuestDifficultyType.Unknown)
		{
			return (int)questDifficultyType;
		}
		if (this._dungeon != null)
		{
			return (int)this._dungeon.difficulty;
		}
		return -1;
	}

	// Token: 0x06004959 RID: 18777 RVA: 0x0017BC34 File Offset: 0x00179E34
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.ExitScreen();
	}

	// Token: 0x04004E62 RID: 20066
	public UILabel questLineNameLabel;

	// Token: 0x04004E63 RID: 20067
	public GameObject invitePartyButton;

	// Token: 0x04004E64 RID: 20068
	public UILabel invitePartyButtonLabel;

	// Token: 0x04004E65 RID: 20069
	[Tutorial("Start Button", null, null, true, -1, null)]
	public GameObject enterDungeonButton;

	// Token: 0x04004E66 RID: 20070
	public GameObject readyButton;

	// Token: 0x04004E67 RID: 20071
	public UILabel readyButtonLabel;

	// Token: 0x04004E68 RID: 20072
	public GameObject backButton;

	// Token: 0x04004E69 RID: 20073
	public GameObject questLabels;

	// Token: 0x04004E6A RID: 20074
	public GameObject eventLabels;

	// Token: 0x04004E6B RID: 20075
	public UISprite checkmarkSprite;

	// Token: 0x04004E6C RID: 20076
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference _friendListPrefab;

	// Token: 0x04004E6D RID: 20077
	public GameObject waitingMessage;

	// Token: 0x04004E6E RID: 20078
	public UIPrefabPlaceholder inventoryButtonPlaceholder;

	// Token: 0x04004E6F RID: 20079
	public UIPrefabPlaceholder spiritsButtonPlaceholder;

	// Token: 0x04004E70 RID: 20080
	public UIButton relicsButton;

	// Token: 0x04004E71 RID: 20081
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference _partyMembersContainerPrefab;

	// Token: 0x04004E72 RID: 20082
	public GameObject partyMembersContainer;

	// Token: 0x04004E73 RID: 20083
	public StoryQuestNumPlayers partyNumPlayersContainer;

	// Token: 0x04004E74 RID: 20084
	public bool popupShowPartyMembersContainer = true;

	// Token: 0x04004E75 RID: 20085
	public UIButton rightArrowButton;

	// Token: 0x04004E76 RID: 20086
	public UIButton leftArrowButton;

	// Token: 0x04004E77 RID: 20087
	public SpiritSetsUIController spiritSetsController;

	// Token: 0x04004E78 RID: 20088
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference spiritPrefabToLoad;

	// Token: 0x04004E79 RID: 20089
	public GameObject spiritScrollView;

	// Token: 0x04004E7A RID: 20090
	public GameObject spiritScrollArrows;

	// Token: 0x04004E7B RID: 20091
	public GameObject itemScrollView;

	// Token: 0x04004E7C RID: 20092
	public GameObject itemScrollArrows;

	// Token: 0x04004E7D RID: 20093
	public GameObject guaranteedLootGrid;

	// Token: 0x04004E7E RID: 20094
	public UILabel dungeonNameLabel;

	// Token: 0x04004E7F RID: 20095
	public UILabel staminaLabel;

	// Token: 0x04004E80 RID: 20096
	public UILabel levelLabel;

	// Token: 0x04004E81 RID: 20097
	public UILabel lengthLabel;

	// Token: 0x04004E82 RID: 20098
	public UILabel descriptionLabel;

	// Token: 0x04004E83 RID: 20099
	public UILabel weaknessLabel;

	// Token: 0x04004E84 RID: 20100
	public UISprite weaknessIcon;

	// Token: 0x04004E85 RID: 20101
	public GameObject bonusNodeChanceContainer;

	// Token: 0x04004E86 RID: 20102
	public UILabel bonusNodeChanceLabel;

	// Token: 0x04004E87 RID: 20103
	public UITextureAsync dungeonArt;

	// Token: 0x04004E88 RID: 20104
	public UIFusionWidgetContainer difficultyLevel;

	// Token: 0x04004E89 RID: 20105
	public UIGrid elementTypeGrid;

	// Token: 0x04004E8A RID: 20106
	[Tooltip("The game prefab for the element icon image")]
	public GameObject elementTypePrefab;

	// Token: 0x04004E8B RID: 20107
	public UILabel elementDescriptionText;

	// Token: 0x04004E8C RID: 20108
	public InventoryEquipSlotsController equipmentSlots;

	// Token: 0x04004E8D RID: 20109
	public GameObject costContainer;

	// Token: 0x04004E8E RID: 20110
	public UILabel costLabel;

	// Token: 0x04004E8F RID: 20111
	public UILabel ownedCostLabel;

	// Token: 0x04004E90 RID: 20112
	public UICurrency costCurrency;

	// Token: 0x04004E91 RID: 20113
	public UISprite[] elementStrengthSprites;

	// Token: 0x04004E92 RID: 20114
	public UISprite[] elementStrengthArrows;

	// Token: 0x04004E93 RID: 20115
	public UILabel possibleLootHeader;

	// Token: 0x04004E94 RID: 20116
	public UILabel descriptionHeader;

	// Token: 0x04004E95 RID: 20117
	public UICountdown countdown;

	// Token: 0x04004E96 RID: 20118
	private UIButton _itemInventoryButton;

	// Token: 0x04004E97 RID: 20119
	private UIButton _spiritsButton;

	// Token: 0x04004E98 RID: 20120
	public GameObject chatAnchor;

	// Token: 0x04004E99 RID: 20121
	[Tutorial("Loot", null, null, true, -1, null)]
	public GameObject lootContainer;

	// Token: 0x04004E9A RID: 20122
	[Tutorial("Success Chance", null, null, true, -1, null)]
	public GameObject successChanceContainer;

	// Token: 0x04004E9B RID: 20123
	private int _staminaCost;

	// Token: 0x04004E9C RID: 20124
	private int _battlePlanCost;

	// Token: 0x04004E9D RID: 20125
	private DungeonModel _dungeon;

	// Token: 0x04004E9E RID: 20126
	private QuestDifficulty _difficulty;

	// Token: 0x04004E9F RID: 20127
	private Dictionary<eElement, UIInsert> elementHighLights = new Dictionary<eElement, UIInsert>();

	// Token: 0x04004EA0 RID: 20128
	private Dictionary<eElement, GameObject> elementUIItems = new Dictionary<eElement, GameObject>();

	// Token: 0x04004EA1 RID: 20129
	private List<ItemModel> _possibleItems;

	// Token: 0x04004EA2 RID: 20130
	private int _dungeonEntryEndTime = -1;

	// Token: 0x04004EA3 RID: 20131
	private int playerCount = 1;

	// Token: 0x04004EA4 RID: 20132
	private DungeonReadyUI.eMode _mode;

	// Token: 0x04004EA5 RID: 20133
	private SpiritInventoryComponent _spiritInventory;

	// Token: 0x04004EA6 RID: 20134
	private ItemInventoryComponent _itemInventory;

	// Token: 0x04004EA7 RID: 20135
	private AbilityComponent _ability;

	// Token: 0x04004EA8 RID: 20136
	private CombatController _combat;

	// Token: 0x04004EA9 RID: 20137
	private StatsComponent _stats;

	// Token: 0x04004EAA RID: 20138
	private GameObject _spiritIconPrefab;

	// Token: 0x04004EAB RID: 20139
	private DungeonPowerDisplayHUDLogic _dungeonPower;

	// Token: 0x04004EAC RID: 20140
	private StoryTaskRewardsGridLogic rewardsView;

	// Token: 0x04004EAD RID: 20141
	private bool _startingDungeon;

	// Token: 0x0200097A RID: 2426
	public enum eMode
	{
		// Token: 0x04004EB4 RID: 20148
		Host,
		// Token: 0x04004EB5 RID: 20149
		MultiplayerJoin
	}
}
