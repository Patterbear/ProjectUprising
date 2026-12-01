using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000763 RID: 1891
[Tutorial("Inventory", null, null, false, -1, null)]
public class InventoryUIController : FusionDragDropInventory<ItemInstance>
{
	// Token: 0x17000778 RID: 1912
	// (get) Token: 0x06003741 RID: 14145 RVA: 0x00137690 File Offset: 0x00135890
	public override GearInstance SelectedItem
	{
		get
		{
			return this._selectedItem;
		}
	}

	// Token: 0x17000779 RID: 1913
	// (get) Token: 0x06003742 RID: 14146 RVA: 0x00137698 File Offset: 0x00135898
	protected override eGearDisplayMode MainDisplayMode
	{
		get
		{
			return eGearDisplayMode.InventoryListScreen;
		}
	}

	// Token: 0x1700077A RID: 1914
	// (get) Token: 0x06003743 RID: 14147 RVA: 0x0013769C File Offset: 0x0013589C
	protected override bool ShouldShowEmptySlots
	{
		get
		{
			return !base.DoesFilterMatch(InventoryUIController.eFilter.Components) && base.DoesFilterMatch(InventoryUIController.eFilter.Equipment);
		}
	}

	// Token: 0x1700077B RID: 1915
	// (get) Token: 0x06003744 RID: 14148 RVA: 0x001376CC File Offset: 0x001358CC
	public override bool AutoCloseWindow
	{
		get
		{
			return !UIWindowingSystem.Instance.IsBackButtonDown && base.AutoCloseWindow;
		}
	}

	// Token: 0x06003745 RID: 14149 RVA: 0x001376E8 File Offset: 0x001358E8
	protected override void Awake()
	{
		base.Awake();
		InventoryUIController.inventoryInstance = this;
		if (this.powerUpSlots != null)
		{
			this.powerUpSlots.onSacrificeChanged += base.ForceUpdateInventory;
		}
		this._itemInventoryComponent.ItemActivatedEvent += this.OnItemActivated;
		this._itemInventoryComponent.ItemDeactivatedEvent += this.OnItemDeactivated;
		this._itemInventoryComponent.ItemInventoryChangedEvent += base.ForceUpdateInventory;
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnUnhandledBackButton), true);
	}

	// Token: 0x06003746 RID: 14150 RVA: 0x00137788 File Offset: 0x00135988
	public override void Show(bool isShowing, float uiFadeTime)
	{
		base.Show(isShowing, uiFadeTime);
		this.ToggleCharacterModel(isShowing);
	}

	// Token: 0x06003747 RID: 14151 RVA: 0x0013779C File Offset: 0x0013599C
	public override IEnumerator OnOpened()
	{
		this._facialAnimationState = global::PerformanceManager.FacialExpressionsEnabled;
		global::PerformanceManager.FacialExpressionsEnabled = true;
		this.didToggleHideHelmet = false;
		this.didToggleHideBackpack = false;
		if (this.statsSlider != null)
		{
			this.statsSlider.SetActive(true);
		}
		yield return base.StartCoroutine(base.OnOpened());
		this.salvageButton.isEnabled = false;
		this.sellButton.isEnabled = false;
		yield return null;
		this.ShowLeftPanel(InventoryUIController.eLeftPanel.Equip);
		yield break;
	}

	// Token: 0x06003748 RID: 14152 RVA: 0x001377B8 File Offset: 0x001359B8
	public override IEnumerator OnClosed()
	{
		global::PerformanceManager.FacialExpressionsEnabled = this._facialAnimationState;
		if (this.statsSlider != null)
		{
			this.statsSlider.SetActive(false);
		}
		yield return base.StartCoroutine(base.OnClosed());
		yield break;
	}

	// Token: 0x06003749 RID: 14153 RVA: 0x001377D4 File Offset: 0x001359D4
	protected override void OnFilterTypeChanged()
	{
		base.OnFilterTypeChanged();
		this._scrollView.ResetPosition();
		this.SetupSortLists();
		this.UpdateEquipmentComponentToggle();
		this._scrollView.ResetPosition();
	}

	// Token: 0x0600374A RID: 14154 RVA: 0x0013780C File Offset: 0x00135A0C
	protected void ClearItemsForCurrentFilter()
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null && currentCharacter.EquipmentRecord.newItemUIDs != null)
		{
			if (base.DoesFilterMatch(InventoryUIController.eFilter.Equipment))
			{
				foreach (ItemInstance item in this._itemInventoryComponent.GetEquippableItems())
				{
					currentCharacter.EquipmentRecord.MarkItemAsNotNew(item);
				}
			}
			if (base.DoesFilterMatch(InventoryUIController.eFilter.Materials))
			{
				foreach (ItemInstance item2 in this._itemInventoryComponent.GetNonEquippableItems())
				{
					currentCharacter.EquipmentRecord.MarkItemAsNotNew(item2);
				}
			}
			currentCharacter.EquipmentRecord.ClearInvalidNewItems();
		}
	}

	// Token: 0x0600374B RID: 14155 RVA: 0x0013792C File Offset: 0x00135B2C
	protected override void OnDestroy()
	{
		if (GameEngine.IsShuttingDown)
		{
			InventoryUIController.inventoryInstance = null;
			return;
		}
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnUnhandledBackButton));
		if (this.powerUpSlots != null)
		{
			this.powerUpSlots.onSacrificeChanged -= base.ForceUpdateInventory;
		}
		if (this._itemInventoryComponent != null)
		{
			this._itemInventoryComponent.ItemActivatedEvent -= this.OnItemActivated;
			this._itemInventoryComponent.ItemDeactivatedEvent -= this.OnItemDeactivated;
			this._itemInventoryComponent.ItemInventoryChangedEvent -= base.ForceUpdateInventory;
		}
		if (InventoryCharacterContainer.HasInstance)
		{
			InventoryCharacterContainer.Instance.Scene.ResetRotation();
			InventoryCharacterContainer.Instance.Show(false, base.gameObject);
		}
		if (CharacterManager.Instance != null)
		{
			CharacterRecord characterRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterRecord != null)
			{
				this.ClearItemsForCurrentFilter();
				Action updateCustomizationRecord = delegate()
				{
					if (characterRecord.CustomizationRecord.IsDirty || characterRecord.ProgressFlagsRecord.IsDirty)
					{
						CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, true, null, true, false);
					}
				};
				bool flag = true;
				if (characterRecord.EquipmentRecord.IsDirty && !GameStateManager.Instance.IsInHostileDungeon)
				{
					if (this._itemInventoryComponent.GetDungeonItems().Count == 0)
					{
						flag = false;
						characterRecord.EquipmentRecord.Update(delegate(eResponseCode reponse)
						{
							updateCustomizationRecord();
						}, false);
					}
					else
					{
						DebugSystem.Log("Did not save inventory because you have new items. This is normal in the tutorial.", LogType.Log);
					}
				}
				if (flag)
				{
					updateCustomizationRecord();
				}
			}
		}
		UnityEngine.Object.Destroy(this.statsSlider);
		this.ToggleCharacterModel(false);
		base.OnDestroy();
		InventoryUIController.inventoryInstance = null;
	}

	// Token: 0x0600374C RID: 14156 RVA: 0x00137AF4 File Offset: 0x00135CF4
	private void SetTutorialPage()
	{
		TutorialComponent component = base.GetComponent<TutorialComponent>();
		if (component != null)
		{
			if (base.DoesFilterMatch(InventoryUIController.eFilter.Components))
			{
				component.SetPage((this._currentLeftPanel != InventoryUIController.eLeftPanel.Equip) ? 4 : 2);
			}
			else
			{
				component.SetPage((this._currentLeftPanel != InventoryUIController.eLeftPanel.Equip) ? 3 : 1);
			}
		}
	}

	// Token: 0x0600374D RID: 14157 RVA: 0x00137B60 File Offset: 0x00135D60
	protected override void Start()
	{
		base.SetFilterType((!(this._launchParameter == InventoryUIController.eFilter.Components.ToString().ToLower())) ? InventoryUIController.eFilter.Equipment : InventoryUIController.eFilter.Components, false);
		this.SetTutorialPage();
		this.UpdateEquipmentComponentToggle();
		this.SetupSortLists();
		base.Start();
		this.SetAvailableUI();
		EventManager.instance.Raise(new InventoryOpenedEvent(InventoryOpenedEvent.eInventoryType.Items));
		this._isInDungeon = GameStateManager.Instance.IsInHostileDungeon;
		this._discardLabel.text = ((!this._isInDungeon) ? "ID_UI_SELL" : "ID_UI_DROP");
		this.itemDetailsPanel.SetActive(false);
		this.equipPanel.SetActive(false);
	}

	// Token: 0x0600374E RID: 14158 RVA: 0x00137C20 File Offset: 0x00135E20
	private void OnDisable()
	{
		if (this.statsSlider != null)
		{
			this.statsSlider.SetActive(false);
		}
	}

	// Token: 0x0600374F RID: 14159 RVA: 0x00137C40 File Offset: 0x00135E40
	private void OnEnable()
	{
		if (this.statsSlider != null)
		{
			this.statsSlider.SetActive(true);
		}
	}

	// Token: 0x06003750 RID: 14160 RVA: 0x00137C60 File Offset: 0x00135E60
	public void SelectItem(ItemInstance item)
	{
		if (this._currentLeftPanel != InventoryUIController.eLeftPanel.Equip && this._currentLeftPanel != InventoryUIController.eLeftPanel.ItemDetails && (this._selectedItem == null || !this._selectedItem.isComponent()))
		{
			return;
		}
		if (this._selectedItem != null)
		{
			InventoryItemController inventoryItemController = base.FindControllerForGear(this._selectedItem) as InventoryItemController;
			if (inventoryItemController != null)
			{
				inventoryItemController.Highlight(false);
			}
			InventoryItemController x = base.FindControllerForGear(item) as InventoryItemController;
			if (x == inventoryItemController)
			{
				item = null;
			}
		}
		this._selectedItem = item;
		base.UpdateLock(false);
		if (this._selectedItem != null)
		{
			base.GoToGearPage(this._selectedItem);
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.ItemSelected));
			base.GetComponent<TooltipHandler>()._tooltipType = TooltipHandler.eTooltipType.String;
			InventoryItemController inventoryItemController2 = base.FindControllerForGear(this._selectedItem) as InventoryItemController;
			if (inventoryItemController2 != null)
			{
				inventoryItemController2.Highlight(true);
			}
		}
		this.selectedBackground.SetActive(this._selectedItem != null);
		if (this._selectedItem != null)
		{
			this.ShowLeftPanel(InventoryUIController.eLeftPanel.ItemDetails);
			this.itemDetails.SetItem(this, this._selectedItem, true);
			this.itemDetails.UpdateComponentTotalOwned(this._selectedItem.GearModel.GearType == eGearType.Component, base.GetItemCount(this._selectedItem));
		}
		else
		{
			this.ShowLeftPanel(InventoryUIController.eLeftPanel.Equip);
			this.itemDetails.UpdateComponentTotalOwned(false, 0);
		}
		this.UpdateSellAndSalvageButtons(this._currentLeftPanel);
	}

	// Token: 0x06003751 RID: 14161 RVA: 0x00137DE0 File Offset: 0x00135FE0
	public override void HandleSelect(GearController<ItemInstance> gear)
	{
		if (this._currentLeftPanel == InventoryUIController.eLeftPanel.Equip || this._currentLeftPanel == InventoryUIController.eLeftPanel.ItemDetails)
		{
			this.SelectItem(gear.GearInstance);
		}
		else if (this.powerUpSlots != null && this._currentLeftPanel == InventoryUIController.eLeftPanel.PowerUp)
		{
			if (this.powerUpSlots.HasGear(gear.GearInstance))
			{
				this.powerUpSlots.RemoveGear(gear.GearInstance);
			}
			else
			{
				this.powerUpSlots.EquipGear(gear.GearInstance, true);
			}
		}
	}

	// Token: 0x06003752 RID: 14162 RVA: 0x00137E74 File Offset: 0x00136074
	public void OnBackButton()
	{
		switch (this._currentLeftPanel)
		{
		case InventoryUIController.eLeftPanel.Equip:
		{
			UISlidingHeroStats component = this.statsSlider.GetComponent<UISlidingHeroStats>();
			if (base.DoesFilterMatch(InventoryUIController.eFilter.Equipment) && component != null && component.AreStatsExpanded)
			{
				component.SlideOutStats();
			}
			else if (this._itemComponentToggleStack > 0)
			{
				this.ToggleComponentsInternal();
				this._itemComponentToggleStack--;
			}
			else
			{
				base.Close();
			}
			break;
		}
		case InventoryUIController.eLeftPanel.ItemDetails:
			this.ShowLeftPanel(InventoryUIController.eLeftPanel.Equip);
			this.SelectItem(null);
			break;
		case InventoryUIController.eLeftPanel.PowerUp:
			if (!this.itemDetails.IsInputBlockerUp)
			{
				base.SetFilterType(InventoryUIController.eFilter.Equipment, false);
				this.ShowLeftPanel(InventoryUIController.eLeftPanel.ItemDetails);
				this.itemDetails.RefreshItemDisplay();
				if (this._selectedItem != null)
				{
					base.GoToGearPage(this._selectedItem);
				}
			}
			break;
		}
	}

	// Token: 0x06003753 RID: 14163 RVA: 0x00137F70 File Offset: 0x00136170
	private void OnUnhandledBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.OnBackButton();
	}

	// Token: 0x06003754 RID: 14164 RVA: 0x00137F80 File Offset: 0x00136180
	public void ShowLeftPanel(InventoryUIController.eLeftPanel panel)
	{
		if (this._currentLeftPanelObject == null)
		{
			this._currentLeftPanelObject = this.equipPanel;
		}
		if (this._currentLeftPanel == panel)
		{
			return;
		}
		switch (this._currentLeftPanel)
		{
		case InventoryUIController.eLeftPanel.Equip:
			this.statsSlider.SetActive(false);
			this.ToggleCharacterModel(false);
			break;
		case InventoryUIController.eLeftPanel.PowerUp:
			this.SetSlotGroup(this.equipSlots);
			break;
		}
		bool flag = panel == InventoryUIController.eLeftPanel.Equip;
		bool state = panel == InventoryUIController.eLeftPanel.Equip || panel == InventoryUIController.eLeftPanel.ItemDetails;
		this.UpdateEmptySlots();
		NGUITools.SetActive(this.backButton, !flag || GameStateManager.Instance.State == eGameState.Dungeon);
		NGUITools.SetActive(this.characterMenuButton, flag && GameStateManager.Instance.State != eGameState.Dungeon);
		NGUITools.SetActive(this.goldDisplay, !flag);
		NGUITools.SetActive(this.buySlotsContainer, flag);
		NGUITools.SetActive(this.inventoryOptions, state);
		this.UpdateSellAndSalvageButtons(panel);
		NGUITools.SetActive(this._currentLeftPanelObject, panel != InventoryUIController.eLeftPanel.Equip && this._currentLeftPanel != InventoryUIController.eLeftPanel.Equip);
		this._currentLeftPanelObject = ((panel != InventoryUIController.eLeftPanel.Equip) ? this.itemDetailsPanel : this.equipPanel);
		this._currentLeftPanel = panel;
		switch (panel)
		{
		case InventoryUIController.eLeftPanel.Equip:
			base.ForceUpdateInventory();
			this.UpdateEquipPanel();
			break;
		case InventoryUIController.eLeftPanel.ItemDetails:
			this.rotator.enabled = false;
			break;
		case InventoryUIController.eLeftPanel.PowerUp:
			this.SetSlotGroup(this.powerUpSlots);
			base.SetFilterType(InventoryUIController.eFilter.Materials, false);
			break;
		}
		this.itemDetails.SetLeftPanel(panel);
		this._currentLeftPanelObject.SetActive(true);
		base.UpdateDisplayMode();
		this.SetTutorialPage();
	}

	// Token: 0x06003755 RID: 14165 RVA: 0x00138154 File Offset: 0x00136354
	private void UpdateSellAndSalvageButtons(InventoryUIController.eLeftPanel panel)
	{
		bool flag = panel == InventoryUIController.eLeftPanel.Equip || panel == InventoryUIController.eLeftPanel.ItemDetails;
		bool flag2 = !GlobalUIData.Instance.allowSellCondition.EvaluateCondition();
		bool flag3 = flag && !flag2 && (this._selectedItem == null || this._selectedItem.Sellable);
		bool flag4 = flag3 && (this._selectedItem == null || this._selectedItem.Salvageable);
		bool active = base.DoesFilterMatch(InventoryUIController.eFilter.Equipment | InventoryUIController.eFilter.Gems | InventoryUIController.eFilter.Fragments);
		this.salvageButton.gameObject.SetActive(active);
		this.salvageButton.isEnabled = flag4;
		this.salvageLockedContainer.SetActive(flag2);
		this.sellButton.isEnabled = flag3;
		this.sellLockedContainer.SetActive(flag2);
		TutorialComponent component = base.GetComponent<TutorialComponent>();
		if (component != null)
		{
			bool flag5 = panel == InventoryUIController.eLeftPanel.Equip;
			TutorialButton tutorialButtonFor = component.GetTutorialButtonFor(this.addSlotBtn.gameObject);
			if (tutorialButtonFor != null)
			{
				tutorialButtonFor.QuestionMarkVisible = flag5;
				tutorialButtonFor.CollidersEnabled = flag5;
				tutorialButtonFor.OverlayVisible = flag5;
			}
			TutorialButton tutorialButtonFor2 = component.GetTutorialButtonFor(this.goldDisplay);
			if (tutorialButtonFor2 != null)
			{
				tutorialButtonFor2.QuestionMarkVisible = !flag5;
				tutorialButtonFor2.CollidersEnabled = !flag5;
				tutorialButtonFor2.OverlayVisible = !flag5;
			}
			TutorialButton tutorialButtonFor3 = component.GetTutorialButtonFor(this.salvageButton.gameObject);
			if (tutorialButtonFor3 != null)
			{
				tutorialButtonFor3.QuestionMarkVisible = flag4;
			}
			TutorialButton tutorialButtonFor4 = component.GetTutorialButtonFor(this.sellButton.gameObject);
			if (tutorialButtonFor4 != null)
			{
				tutorialButtonFor4.QuestionMarkVisible = flag3;
			}
		}
		this.SetAvailableUI();
	}

	// Token: 0x06003756 RID: 14166 RVA: 0x00138310 File Offset: 0x00136510
	private void SetAvailableUI()
	{
		this._isInDungeon = GameStateManager.Instance.IsInHostileDungeon;
		this.unusableInDungeon.ForEach(delegate(GameObject obj)
		{
			if (this._isInDungeon)
			{
				obj.SetActive(false);
			}
		});
	}

	// Token: 0x06003757 RID: 14167 RVA: 0x0013833C File Offset: 0x0013653C
	public override void HandleAutoEquip(GearController<ItemInstance> gear)
	{
		base.HandleAutoEquip(gear);
		this.EquipItem(gear.GearInstance);
	}

	// Token: 0x06003758 RID: 14168 RVA: 0x00138354 File Offset: 0x00136554
	public void EquipItem(ItemInstance item)
	{
		if (item.IsValidForCharacter(CharacterManager.Instance.CurrentCharacter))
		{
			if (this._itemInventoryComponent.GetItem(item.Model.slot) == item)
			{
				return;
			}
			this.ShowLeftPanel(InventoryUIController.eLeftPanel.Equip);
			if (CharacterManager.Instance.CurrentCharacter.EquipmentRecord.SetItemInSlot(item.Model.slot, item))
			{
				CharacterRecord currentCharacterRecord = this._itemInventoryComponent.CurrentCharacterRecord;
				this.PlayItemEquipSound(currentCharacterRecord.GeneralRecord.gender, currentCharacterRecord.GeneralRecord.Class, item);
				EventManager.instance.Raise(new ItemEquippedEvent(item));
				EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.ItemEquipped));
			}
			this.UpdateSellAndSalvageButtons(InventoryUIController.eLeftPanel.Equip);
		}
	}

	// Token: 0x06003759 RID: 14169 RVA: 0x00138410 File Offset: 0x00136610
	public void UnequipItem(ItemInstance item)
	{
		this.ShowLeftPanel(InventoryUIController.eLeftPanel.Equip);
		CharacterManager.Instance.CurrentCharacter.EquipmentRecord.SetItemInSlot(item.Model.slot, null);
	}

	// Token: 0x0600375A RID: 14170 RVA: 0x00138448 File Offset: 0x00136648
	public void SalvageItems()
	{
		if (this._selectedItem != null)
		{
			if (this._selectedItem.ItemType == eItemType.Gem)
			{
				InventoryManagementController invManagementController = this.OpenInvManagement(InventorySellSalvage.eInventoryManagement.SalvageItem, 1073741828U);
				invManagementController.onStartFinish = delegate()
				{
					invManagementController.onStartFinish = null;
					invManagementController.SelectItem(this._selectedItem);
					this.SelectItem(null);
				};
			}
			else
			{
				this.SellOrSalvageWithConfirm(InventorySellSalvage.eInventoryManagement.SalvageItem);
			}
		}
		else if (base.DoesFilterMatch(1U))
		{
			this.OpenInvManagement(InventorySellSalvage.eInventoryManagement.SalvageItem, 1073741825U);
		}
		else if (base.DoesFilterMatch(4U))
		{
			this.OpenInvManagement(InventorySellSalvage.eInventoryManagement.SalvageItem, 1073741828U);
		}
	}

	// Token: 0x0600375B RID: 14171 RVA: 0x001384F0 File Offset: 0x001366F0
	public void SellItems()
	{
		if (this._selectedItem != null)
		{
			if (this._selectedItem.Model.IsComponent)
			{
				InventoryManagementController invManagementController = this.OpenInvManagement(InventorySellSalvage.eInventoryManagement.SellItem, this.FilterType | 2147483648U);
				invManagementController.onStartFinish = delegate()
				{
					invManagementController.onStartFinish = null;
					invManagementController.SelectItem(this._selectedItem);
					this.SelectItem(null);
				};
			}
			else
			{
				this.SellOrSalvageWithConfirm(InventorySellSalvage.eInventoryManagement.SellItem);
			}
		}
		else
		{
			this.OpenInvManagement(InventorySellSalvage.eInventoryManagement.SellItem, this.FilterType | 2147483648U);
		}
	}

	// Token: 0x0600375C RID: 14172 RVA: 0x00138580 File Offset: 0x00136780
	public UIItemSellStackedModelWindow OpenSellOrSalvageStackedItemWindow(ItemInstance item, InventoryManagementController inventoryManagementController, int count, int selectedNumber = 0)
	{
		this.salvageButton.isEnabled = false;
		this.sellButton.isEnabled = false;
		UIItemSellStackedModalModel uiitemSellStackedModalModel = new UIItemSellStackedModalModel();
		uiitemSellStackedModalModel.itemInstance = item;
		uiitemSellStackedModalModel.visualStyle = eModalVisualStyle.SellStackedItems;
		uiitemSellStackedModalModel.textBody = item.Model.displayName;
		uiitemSellStackedModalModel.itemCount = count;
		uiitemSellStackedModalModel.selectedItemNumber = selectedNumber;
		InventorySellSalvage.eInventoryManagement currentMode = inventoryManagementController.CurrentMode;
		if (currentMode != InventorySellSalvage.eInventoryManagement.SellItem)
		{
			if (currentMode == InventorySellSalvage.eInventoryManagement.SalvageItem)
			{
				uiitemSellStackedModalModel.textTitle = GlobalStringData.GetLocalizedString("ID_UIPREFAB_SALVAGE_ITEMS", true);
			}
		}
		else
		{
			uiitemSellStackedModalModel.textTitle = GlobalStringData.GetLocalizedString("ID_UI_SELL_ITEMS", true);
		}
		UIModalWindow uimodalWindow = uiitemSellStackedModalModel.CreateAndShow();
		UIItemSellStackedModelWindow uiitemSellStackedModelWindow = uimodalWindow as UIItemSellStackedModelWindow;
		uiitemSellStackedModelWindow.inventoryUIController = this;
		uiitemSellStackedModelWindow.inventoryManagementController = inventoryManagementController;
		uiitemSellStackedModelWindow.UpdateUI();
		uiitemSellStackedModelWindow.onClosed += delegate()
		{
			if (this == null)
			{
				return;
			}
			this.UpdateSellAndSalvageButtons(this._currentLeftPanel);
		};
		return uiitemSellStackedModelWindow;
	}

	// Token: 0x0600375D RID: 14173 RVA: 0x0013865C File Offset: 0x0013685C
	private InventoryManagementController OpenInvManagement(InventorySellSalvage.eInventoryManagement type, uint filterType)
	{
		this.salvageButton.isEnabled = false;
		this.sellButton.isEnabled = false;
		InventoryManagementController inventoryManagementController = InventoryManagementController.OpenInvManagement(type, this);
		inventoryManagementController.SetFilterType(filterType, false);
		inventoryManagementController.onClosed += delegate()
		{
			if (this == null)
			{
				return;
			}
			this.UpdateSellAndSalvageButtons(this._currentLeftPanel);
		};
		return inventoryManagementController;
	}

	// Token: 0x0600375E RID: 14174 RVA: 0x001386A4 File Offset: 0x001368A4
	public void SellOrSalvageWithConfirm(InventorySellSalvage.eInventoryManagement type)
	{
		this.salvageButton.isEnabled = false;
		this.sellButton.isEnabled = false;
		if (this._selectedItem.RarityValue >= GlobalUIData.Instance.minItemRarityToConfirmSellSalvage)
		{
			InventorySellSalvage.CreateConfirmationModel(type, delegate
			{
				if (this == null || this._selectedItem == null)
				{
					return;
				}
				this.SellOrSalvage(type);
			}, delegate
			{
				if (this == null)
				{
					return;
				}
				this.UpdateSellAndSalvageButtons(this._currentLeftPanel);
			});
		}
		else
		{
			this.SellOrSalvage(type);
		}
	}

	// Token: 0x0600375F RID: 14175 RVA: 0x0013872C File Offset: 0x0013692C
	private void SellOrSalvage(InventorySellSalvage.eInventoryManagement type)
	{
		List<ItemInstance> list = new List<ItemInstance>(1);
		list.Add(this._selectedItem);
		if (type != InventorySellSalvage.eInventoryManagement.SellItem)
		{
			if (type == InventorySellSalvage.eInventoryManagement.SalvageItem)
			{
				this._itemInventoryComponent.SalvageItems(list, null);
			}
		}
		else
		{
			this._itemInventoryComponent.SellItems(list, null);
		}
		this.SelectItem(null);
		this.UpdateSellAndSalvageButtons(this._currentLeftPanel);
	}

	// Token: 0x06003760 RID: 14176 RVA: 0x00138798 File Offset: 0x00136998
	public void RefreshItemDisplay()
	{
		this.itemDetailsPanel.GetComponent<UIItemDetails>().RefreshItemDisplay();
	}

	// Token: 0x06003761 RID: 14177 RVA: 0x001387AC File Offset: 0x001369AC
	private void SetPlayerStats()
	{
		this.statsSlider.GetComponent<HeroStatsUIController>().UpdateStats();
	}

	// Token: 0x06003762 RID: 14178 RVA: 0x001387C0 File Offset: 0x001369C0
	public override void UpdateInventory()
	{
		base.UpdateInventory();
		for (int i = 0; i < this._infoList.Count; i++)
		{
			FusionDragDropInventory<ItemInstance>.GearInfo gearInfo = this._infoList[i];
			if (this._selectedItem != null)
			{
				if (gearInfo.gearController.GearInstance.UID == this._selectedItem.UID && !gearInfo.gearController.IsHighlighted)
				{
					(gearInfo.gearController as InventoryItemController).Highlight(true);
				}
				else if (gearInfo.gearController.GearInstance.UID != this._selectedItem.UID && gearInfo.gearController.IsHighlighted)
				{
					(gearInfo.gearController as InventoryItemController).Highlight(false);
				}
				if (gearInfo.gearController != null)
				{
					List<eElement> elementList = new List<eElement>
					{
						this._selectedItem.ElementType
					};
					bool showHiLight = this._selectedItem.ItemType != gearInfo.gearController.GearInstance.ItemType && this._selectedItem != gearInfo.gearController.GearInstance && InventoryItemController.SameElementType(elementList, gearInfo.gearController.GearInstance);
					gearInfo.gearController.UpdateElementHighLight(showHiLight);
				}
			}
			else
			{
				gearInfo.gearController.UpdateElementHighLight(false);
			}
		}
	}

	// Token: 0x06003763 RID: 14179 RVA: 0x00138924 File Offset: 0x00136B24
	protected override Predicate<ItemInstance> GetFilterPredicate()
	{
		List<ItemInstance> sacrificeItems = this.powerUpSlots.GetItemsForSacrifice();
		return (ItemInstance item) => sacrificeItems.Find((ItemInstance match) => match.IsEqual(item)) == null;
	}

	// Token: 0x06003764 RID: 14180 RVA: 0x00138954 File Offset: 0x00136B54
	protected override List<ItemInstance> GetGearInventory()
	{
		return this._itemInventoryComponent.GetItemInventory();
	}

	// Token: 0x06003765 RID: 14181 RVA: 0x00138964 File Offset: 0x00136B64
	protected override int GetGearInventoryCount(bool filtered = false)
	{
		return (!base.DoesFilterMatch(InventoryUIController.eFilter.Equipment)) ? ((!base.DoesFilterMatch(InventoryUIController.eFilter.Components)) ? this._itemInventoryComponent.CountItemsOfType(eItemType.Material) : this._itemInventoryComponent.GetStackedComponentCount().Count) : this._itemInventoryComponent.GetItemInventoryCount();
	}

	// Token: 0x06003766 RID: 14182 RVA: 0x001389C8 File Offset: 0x00136BC8
	protected override int GetMaxGearAmount()
	{
		return this._itemInventoryComponent.MaxItems;
	}

	// Token: 0x06003767 RID: 14183 RVA: 0x001389D8 File Offset: 0x00136BD8
	protected override IComparer<ItemInstance> GetComparer()
	{
		return new InventoryComparer(this);
	}

	// Token: 0x06003768 RID: 14184 RVA: 0x001389E0 File Offset: 0x00136BE0
	public override void ReturnToList(GearController controller)
	{
		base.ReturnToList(controller);
		ItemInstance gearInstance = (controller as InventoryItemController).GearInstance;
		if (gearInstance.IsEquippedInCurrentSet)
		{
			CharacterManager.Instance.CurrentCharacter.EquipmentRecord.SetItemInSlot(gearInstance.Model.slot, null);
			this.PlayItemDropSound(gearInstance.Model.slot);
		}
		InventoryItemController inventoryItemController = controller as InventoryItemController;
		if (this.powerUpSlots.GetItemsForSacrifice().Contains(inventoryItemController.GearInstance))
		{
			this.powerUpSlots.RemoveItem(inventoryItemController.GearInstance);
		}
	}

	// Token: 0x06003769 RID: 14185 RVA: 0x00138A70 File Offset: 0x00136C70
	public void PlayItemDropSound(eItemSlot slot)
	{
		FusionAudio.eEvent evt = FusionAudio.eEvent.None;
		switch (slot)
		{
		case eItemSlot.Chest:
			evt = FusionAudio.eEvent.SFX_UI_Inventory_Chainmail;
			break;
		case eItemSlot.Leg:
			evt = FusionAudio.eEvent.SFX_UI_Inventory_Leather;
			break;
		case eItemSlot.Glove:
			evt = FusionAudio.eEvent.SFX_UI_Inventory_Cloth;
			break;
		case eItemSlot.Helm:
			evt = FusionAudio.eEvent.SFX_UI_Inventory_MetalHelm;
			break;
		case eItemSlot.Weapon:
			evt = FusionAudio.eEvent.SFX_UI_Inventory_WeaponMetalDull;
			break;
		}
		FusionAudio.PostEvent(evt, true);
	}

	// Token: 0x0600376A RID: 14186 RVA: 0x00138AE4 File Offset: 0x00136CE4
	public void PlayItemEquipSound(eGender characterGender, eClass characterClass, ItemInstance item)
	{
		FusionAudio.eEvent eEvent = item.Model.equipSfx;
		if (eEvent == FusionAudio.eEvent.None)
		{
			eEvent = GlobalAudioData.Instance.GetItemEquipSound(item.Model.slot, characterClass, characterGender, (item.Model.slot != eItemSlot.Weapon) ? eWeaponVariety.None : item.Model.itemArt.weaponVariety);
		}
		if (eEvent != FusionAudio.eEvent.None)
		{
			if (this.PreviousEquipAudioEvent != FusionAudio.eEvent.None)
			{
				FusionAudio.PostEvent(this.PreviousEquipAudioEvent, false);
			}
			FusionAudio.PostEvent(eEvent, true);
			this.PreviousEquipAudioEvent = eEvent;
		}
	}

	// Token: 0x0600376B RID: 14187 RVA: 0x00138B70 File Offset: 0x00136D70
	private void OnItemActivated(ItemInstance item, eItemSlot slot)
	{
		this.SetPlayerStats();
	}

	// Token: 0x0600376C RID: 14188 RVA: 0x00138B78 File Offset: 0x00136D78
	private void OnItemDeactivated(ItemInstance item, eItemSlot slot)
	{
		this.SetPlayerStats();
	}

	// Token: 0x0600376D RID: 14189 RVA: 0x00138B80 File Offset: 0x00136D80
	public void ToggleCharacterModel(bool isShow)
	{
		isShow = (isShow && base.DoesFilterMatch(InventoryUIController.eFilter.Equipment) && this._currentLeftPanel != InventoryUIController.eLeftPanel.ItemDetails);
		if (isShow || InventoryCharacterContainer.HasInstance)
		{
			InventoryCharacterContainer.Instance.Show(isShow, base.gameObject);
		}
		this.platform.SetActive(isShow);
		if (isShow)
		{
			InventoryCharacterContainer.Instance.SetLocator(this.modelLocator);
			this.rotator.scene = InventoryCharacterContainer.Instance.Scene;
		}
	}

	// Token: 0x0600376E RID: 14190 RVA: 0x00138C10 File Offset: 0x00136E10
	protected override void BuyEmptySlots()
	{
		this._itemInventoryComponent.BuyItemSlots(new Action<eResponseCode, int, int>(base.BuyMoreSlotsCallback));
	}

	// Token: 0x0600376F RID: 14191 RVA: 0x00138C2C File Offset: 0x00136E2C
	public void ToggleComponents()
	{
		this.ToggleComponentsInternal();
		this._itemComponentToggleStack++;
	}

	// Token: 0x06003770 RID: 14192 RVA: 0x00138C44 File Offset: 0x00136E44
	private void ToggleComponentsInternal()
	{
		this.ClearItemsForCurrentFilter();
		base.SetFilterType((!base.DoesFilterMatch(InventoryUIController.eFilter.Components)) ? InventoryUIController.eFilter.Components : InventoryUIController.eFilter.Equipment, false);
		if (this._currentLeftPanel == InventoryUIController.eLeftPanel.PowerUp)
		{
			this.ShowLeftPanel(InventoryUIController.eLeftPanel.ItemDetails);
			this.itemDetails.RefreshItemDisplay();
		}
		else
		{
			this.SelectItem(null);
			if (this._currentLeftPanel != InventoryUIController.eLeftPanel.Equip)
			{
				this.itemDetails.SetItem(this, null, false);
				this.ShowLeftPanel(InventoryUIController.eLeftPanel.Equip);
			}
			else
			{
				this.UpdateEquipPanel();
			}
		}
		this.UpdateEquipmentComponentToggle();
		this.SetTutorialPage();
	}

	// Token: 0x06003771 RID: 14193 RVA: 0x00138CE0 File Offset: 0x00136EE0
	private void UpdateEquipmentComponentToggle()
	{
		this.itemComponentToggleSprite.spriteName = ((!base.DoesFilterMatch(InventoryUIController.eFilter.Components)) ? "SWK_Icon_Components" : "SWK_Icon_Inventory");
		if (this.inventoryCapacity != null)
		{
			this.inventoryCapacity.inventoryType = ((!base.DoesFilterMatch(InventoryUIController.eFilter.Components)) ? InventoryCapacityUI.eInventoryType.Equipment : InventoryCapacityUI.eInventoryType.Components);
		}
	}

	// Token: 0x06003772 RID: 14194 RVA: 0x00138D50 File Offset: 0x00136F50
	private void UpdateEquipPanel()
	{
		bool flag = base.DoesFilterMatch(InventoryUIController.eFilter.Equipment);
		this.ToggleCharacterModel(flag);
		if (flag)
		{
			this.statsSlider.SetActive(true);
			InventoryCharacterContainer.Instance.Scene.ResetRotation();
			this.rotator.enabled = true;
			InventoryCharacterContainer.Instance.SetLocator(this.modelLocator);
			InventoryCharacterContainer.Instance.Scene.PlaceBehindNewUI();
		}
		NGUITools.SetActive(this.itemLandingPanel, base.DoesFilterMatch(InventoryUIController.eFilter.Equipment));
		NGUITools.SetActive(this.componentLandingPanel, base.DoesFilterMatch(InventoryUIController.eFilter.Components));
		this.UpdateSellAndSalvageButtons(InventoryUIController.eLeftPanel.Equip);
		this.selectedBackground.SetActive(base.DoesFilterMatch(InventoryUIController.eFilter.Components));
		this.inventoryTitleLabel.text = ((!base.DoesFilterMatch(InventoryUIController.eFilter.Equipment)) ? "ID_UI_COMPONENTS" : "ID_UI_INVENTORY");
	}

	// Token: 0x06003773 RID: 14195 RVA: 0x00138E38 File Offset: 0x00137038
	private void SetupSortLists()
	{
		if (base.DoesFilterMatch(InventoryUIController.eFilter.Equipment))
		{
			this.sortPopup.items = new List<string>
			{
				"ID_UIPREFAB_Rarity",
				"ID_UIPREFAB_Level",
				"ID_UIPREFAB_Type",
				"ID_UIPREFAB_Name",
				"ID_UI_ITEM_SLOT_CHEST",
				"ID_UI_ITEM_SLOT_LEG",
				"ID_UI_ITEM_SLOT_GLOVE",
				"ID_UI_ITEM_SLOT_HELM",
				"ID_UI_ITEM_SLOT_WEAPON",
				"ID_UI_Back",
				"ID_UIPREFAB_UPGRADEREQS"
			};
		}
		else
		{
			this.sortPopup.items = new List<string>
			{
				"ID_UIPREFAB_Rarity",
				"ID_UIPREFAB_MATERIAL",
				"ID_UIPREFAB_CRYSTAL",
				"ID_UIPREFAB_FRAGMENT",
				"ID_UIPREFAB_Type",
				"ID_UIPREFAB_UPGRADEREQS"
			};
		}
		FusionDragDropInventory.eSortType type = (this._previousSortType == null) ? this.GetDefaultSortType() : this._previousSortType.Value;
		this._previousSortType = new FusionDragDropInventory.eSortType?(base.SortType);
		bool sortUp = (this._previousSortUp == null) ? this.ShouldSortUpByDefault() : this._previousSortUp.Value;
		this._previousSortUp = new bool?(base.SortUp);
		base.SetSortType(type, sortUp, true, true);
	}

	// Token: 0x06003774 RID: 14196 RVA: 0x00138FB4 File Offset: 0x001371B4
	public void ToggleShowHelmet()
	{
		this.equipSlots.ToggleShowHelmet();
		this.didToggleHideHelmet = !this.didToggleHideHelmet;
	}

	// Token: 0x06003775 RID: 14197 RVA: 0x00138FD0 File Offset: 0x001371D0
	public void ToggleShowBackpack()
	{
		this.equipSlots.ToggleShowBackpack();
		this.didToggleHideBackpack = !this.didToggleHideBackpack;
	}

	// Token: 0x06003776 RID: 14198 RVA: 0x00138FEC File Offset: 0x001371EC
	public override void ToggleLock()
	{
		base.ToggleLock();
		if (this.SelectedItem != null)
		{
			this.UpdateSellAndSalvageButtons(this._currentLeftPanel);
		}
	}

	// Token: 0x04004015 RID: 16405
	public GameObject _defaultWeaponIcon;

	// Token: 0x04004016 RID: 16406
	public UILabel _discardLabel;

	// Token: 0x04004017 RID: 16407
	public GameObject selectedBackground;

	// Token: 0x04004018 RID: 16408
	public GameObject statsSlider;

	// Token: 0x04004019 RID: 16409
	public RotateCharacter rotator;

	// Token: 0x0400401A RID: 16410
	public GameObject filterTitleBar;

	// Token: 0x0400401B RID: 16411
	public GameObject platform;

	// Token: 0x0400401C RID: 16412
	public GameObject inventoryOptions;

	// Token: 0x0400401D RID: 16413
	public GameObject buySlotsContainer;

	// Token: 0x0400401E RID: 16414
	public GameObject goldDisplay;

	// Token: 0x0400401F RID: 16415
	public GameObject equipPanel;

	// Token: 0x04004020 RID: 16416
	public GameObject itemLandingPanel;

	// Token: 0x04004021 RID: 16417
	public GameObject componentLandingPanel;

	// Token: 0x04004022 RID: 16418
	public GameObject itemDetailsPanel;

	// Token: 0x04004023 RID: 16419
	public UIItemDetails itemDetails;

	// Token: 0x04004024 RID: 16420
	public UISprite itemComponentToggleSprite;

	// Token: 0x04004025 RID: 16421
	public UILabel inventoryTitleLabel;

	// Token: 0x04004026 RID: 16422
	public InventoryEquipSlotsController equipSlots;

	// Token: 0x04004027 RID: 16423
	public ItemPowerUpSlotGroupController powerUpSlots;

	// Token: 0x04004028 RID: 16424
	public List<GameObject> unusableInDungeon;

	// Token: 0x04004029 RID: 16425
	public GameObject equipSpiritsButton;

	// Token: 0x0400402A RID: 16426
	[Tutorial("Back Button", null, null, true, -1, null)]
	public GameObject backButton;

	// Token: 0x0400402B RID: 16427
	public GameObject characterMenuButton;

	// Token: 0x0400402C RID: 16428
	public UIButton evolveButton;

	// Token: 0x0400402D RID: 16429
	public UIButton sellButton;

	// Token: 0x0400402E RID: 16430
	public GameObject sellLockedContainer;

	// Token: 0x0400402F RID: 16431
	[Tutorial("Salvage Button", null, null, true, -1, null)]
	public UIButton salvageButton;

	// Token: 0x04004030 RID: 16432
	public GameObject salvageLockedContainer;

	// Token: 0x04004031 RID: 16433
	public UIWidget modelLocator;

	// Token: 0x04004032 RID: 16434
	private bool didToggleHideHelmet;

	// Token: 0x04004033 RID: 16435
	private bool didToggleHideBackpack;

	// Token: 0x04004034 RID: 16436
	public static InventoryUIController inventoryInstance;

	// Token: 0x04004035 RID: 16437
	private MiscInventoryComponent _xpComponent;

	// Token: 0x04004036 RID: 16438
	private FusionDragDropInventory.eSortType? _previousSortType;

	// Token: 0x04004037 RID: 16439
	private bool? _previousSortUp;

	// Token: 0x04004038 RID: 16440
	private InventoryUIController.eLeftPanel _currentLeftPanel;

	// Token: 0x04004039 RID: 16441
	private GameObject _currentLeftPanelObject;

	// Token: 0x0400403A RID: 16442
	private ItemInstance _selectedItem;

	// Token: 0x0400403B RID: 16443
	private bool _isInDungeon;

	// Token: 0x0400403C RID: 16444
	private bool _facialAnimationState;

	// Token: 0x0400403D RID: 16445
	private ItemInstance _upgradItem;

	// Token: 0x0400403E RID: 16446
	private FusionAudio.eEvent PreviousEquipAudioEvent;

	// Token: 0x0400403F RID: 16447
	private int _itemComponentToggleStack;

	// Token: 0x02000764 RID: 1892
	[Flags]
	public enum eFilter : uint
	{
		// Token: 0x04004041 RID: 16449
		Equipment = 1U,
		// Token: 0x04004042 RID: 16450
		Materials = 2U,
		// Token: 0x04004043 RID: 16451
		Gems = 4U,
		// Token: 0x04004044 RID: 16452
		Fragments = 8U,
		// Token: 0x04004045 RID: 16453
		Components = 14U
	}

	// Token: 0x02000765 RID: 1893
	public enum eLeftPanel
	{
		// Token: 0x04004047 RID: 16455
		None,
		// Token: 0x04004048 RID: 16456
		Equip,
		// Token: 0x04004049 RID: 16457
		ItemDetails,
		// Token: 0x0400404A RID: 16458
		PowerUp,
		// Token: 0x0400404B RID: 16459
		Socket
	}
}
