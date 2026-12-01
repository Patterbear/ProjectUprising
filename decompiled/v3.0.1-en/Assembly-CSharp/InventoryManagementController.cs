using System;
using System.Collections.Generic;
using EB.Collections;
using UnityEngine;

// Token: 0x020009D7 RID: 2519
public class InventoryManagementController : FusionDragDropInventoryManagement<ItemInstance>
{
	// Token: 0x17000C93 RID: 3219
	// (get) Token: 0x06004CD4 RID: 19668 RVA: 0x0018B2A8 File Offset: 0x001894A8
	// (set) Token: 0x06004CD5 RID: 19669 RVA: 0x0018B2B0 File Offset: 0x001894B0
	public InventorySellSalvage.eInventoryManagement CurrentMode
	{
		get
		{
			return this._currentMode;
		}
		set
		{
			this._currentMode = value;
			this.salvageContainer.SetActive(this._currentMode == InventorySellSalvage.eInventoryManagement.SalvageItem);
			this.sellContainer.SetActive(this._currentMode == InventorySellSalvage.eInventoryManagement.SellItem);
		}
	}

	// Token: 0x17000C94 RID: 3220
	// (get) Token: 0x06004CD6 RID: 19670 RVA: 0x0018B2E4 File Offset: 0x001894E4
	protected override eGearDisplayMode MainDisplayMode
	{
		get
		{
			InventorySellSalvage.eInventoryManagement currentMode = this._currentMode;
			if (currentMode != InventorySellSalvage.eInventoryManagement.SellItem)
			{
				if (currentMode == InventorySellSalvage.eInventoryManagement.SalvageItem)
				{
					return eGearDisplayMode.SalvageGearScreen;
				}
			}
			return eGearDisplayMode.SellGearScreen;
		}
	}

	// Token: 0x17000C95 RID: 3221
	// (get) Token: 0x06004CD7 RID: 19671 RVA: 0x0018B310 File Offset: 0x00189510
	protected override uint[] ExposedFilters
	{
		get
		{
			return (!base.DoesFilterMatch(InventoryUIController.eFilter.Equipment)) ? this.componentFilters : this.itemFilters;
		}
	}

	// Token: 0x06004CD8 RID: 19672 RVA: 0x0018B340 File Offset: 0x00189540
	public static InventoryManagementController OpenInvManagement(InventorySellSalvage.eInventoryManagement managementMode, InventoryUIController inventoryUIController)
	{
		InventoryManagementController._nextManagementMode = managementMode;
		InventoryManagementController._inventoryUIController = inventoryUIController;
		return UIHierarchyHelper.Instance.LoadAndPlace(GlobalPrefabData.Instance.uiSellItems.PathWithoutExtension, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false).GetComponent<InventoryManagementController>();
	}

	// Token: 0x06004CD9 RID: 19673 RVA: 0x0018B380 File Offset: 0x00189580
	protected override void Awake()
	{
		if (InventoryManagementController._nextManagementMode == InventorySellSalvage.eInventoryManagement.SalvageItem)
		{
			this.numItemsPerPage = this.numItemsPerPageSalvage;
			this.numItemsWideScreen = this.numItemsWideScreenSalvage;
		}
		base.Awake();
		this.CurrentMode = InventoryManagementController._nextManagementMode;
		this._itemInventoryComponent.ItemInventoryChangedEvent += base.ForceUpdateInventory;
	}

	// Token: 0x06004CDA RID: 19674 RVA: 0x0018B3D8 File Offset: 0x001895D8
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this._itemInventoryComponent.ItemInventoryChangedEvent -= base.ForceUpdateInventory;
		EventManager.instance.RemoveListener<SellItemEvent>(new EventManager.EventDelegate<SellItemEvent>(this.OnItemsSold));
		EventManager.instance.RemoveListener<SalvageItemEvent>(new EventManager.EventDelegate<SalvageItemEvent>(this.OnItemsSalvaged));
	}

	// Token: 0x06004CDB RID: 19675 RVA: 0x0018B430 File Offset: 0x00189630
	protected override void Start()
	{
		base.Start();
		this.titleLabel.text = ((this._currentMode != InventorySellSalvage.eInventoryManagement.SellItem) ? "ID_UIPREFAB_SALVAGE_ITEMS" : "ID_UI_SELL_ITEMS");
		this._isInDungeon = GameStateManager.Instance.IsInHostileDungeon;
		this.sellBtnLabel.text = ((!this._isInDungeon) ? ((this._currentMode != InventorySellSalvage.eInventoryManagement.SalvageItem) ? "ID_UI_SELL_ITEMS" : "ID_UI_Salvage") : "ID_UI_DROP_ITEMS");
		this.sellContainer.SetActive(this._currentMode == InventorySellSalvage.eInventoryManagement.SellItem);
		this.salvageContainer.SetActive(this._currentMode == InventorySellSalvage.eInventoryManagement.SalvageItem);
		if (this._currentMode == InventorySellSalvage.eInventoryManagement.SalvageItem)
		{
			this._slotGrid.cellHeight = 270f;
			if (base.DoesFilterMatch(InventoryUIController.eFilter.Equipment))
			{
				this.salvageLabel.text = "ID_UIPREFAB_SALVAGE_DESCRIPTION";
			}
			else
			{
				this.salvageLabel.text = "ID_UIPREFAB_SALVAGE_CRYSTALS_DESCRIPTION";
			}
		}
		EventManager.instance.AddListener<SellItemEvent>(new EventManager.EventDelegate<SellItemEvent>(this.OnItemsSold), 0);
		EventManager.instance.AddListener<SalvageItemEvent>(new EventManager.EventDelegate<SalvageItemEvent>(this.OnItemsSalvaged), 0);
	}

	// Token: 0x06004CDC RID: 19676 RVA: 0x0018B55C File Offset: 0x0018975C
	public override void UpdateInventory()
	{
		base.UpdateInventory();
		if (base.DoesFilterMatch(InventoryUIController.eFilter.Components))
		{
			for (int i = 0; i < this._infoList.Count; i++)
			{
				if (!(this._infoList[i].gearController == null))
				{
					int itemCountInSelectedGear = this.GetItemCountInSelectedGear(this._infoList[i].gearController.GearInstance);
					if (itemCountInSelectedGear > 0)
					{
						int itemCount = base.GetItemCount(this._infoList[i].gearController.GearInstance);
						if (itemCount > 1)
						{
							this._infoList[i].gearController.SetRemainingStackedNumber(itemCount - itemCountInSelectedGear);
						}
					}
				}
			}
		}
	}

	// Token: 0x06004CDD RID: 19677 RVA: 0x0018B620 File Offset: 0x00189820
	private int GetItemCountInSelectedGear(ItemInstance itemInstance)
	{
		int num = 0;
		for (int i = 0; i < base.SelectedGear.Count; i++)
		{
			if (base.SelectedGear[i].GearModel.GetId() == itemInstance.GearModel.GetId())
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06004CDE RID: 19678 RVA: 0x0018B678 File Offset: 0x00189878
	protected override int GetMinRarityForConfirmation()
	{
		return GlobalUIData.Instance.minItemRarityToConfirmSellSalvage;
	}

	// Token: 0x17000C96 RID: 3222
	// (get) Token: 0x06004CDF RID: 19679 RVA: 0x0018B684 File Offset: 0x00189884
	protected override bool IsCurrentlySelling
	{
		get
		{
			return this._itemInventoryComponent.IsSelling;
		}
	}

	// Token: 0x06004CE0 RID: 19680 RVA: 0x0018B694 File Offset: 0x00189894
	protected override InventorySellSalvage.eInventoryManagement GetInventoryManagementType()
	{
		return this._currentMode;
	}

	// Token: 0x06004CE1 RID: 19681 RVA: 0x0018B69C File Offset: 0x0018989C
	protected override Predicate<ItemInstance> GetFilterPredicate()
	{
		return (this._filterPredicate == null) ? base.GetFilterPredicate() : this._filterPredicate;
	}

	// Token: 0x06004CE2 RID: 19682 RVA: 0x0018B6BC File Offset: 0x001898BC
	public void SetFilterPredicate(Predicate<ItemInstance> predicate)
	{
		this._filterPredicate = predicate;
	}

	// Token: 0x06004CE3 RID: 19683 RVA: 0x0018B6C8 File Offset: 0x001898C8
	protected override void SellGear(Action<bool> onComplete)
	{
		InventorySellSalvage.eInventoryManagement currentMode = this._currentMode;
		if (currentMode != InventorySellSalvage.eInventoryManagement.SellItem)
		{
			if (currentMode == InventorySellSalvage.eInventoryManagement.SalvageItem)
			{
				this.SalvageSelectedGear(onComplete);
			}
		}
		else
		{
			this.SellSelectedGear(onComplete);
		}
	}

	// Token: 0x06004CE4 RID: 19684 RVA: 0x0018B708 File Offset: 0x00189908
	protected void SellSelectedGear(Action<bool> onComplete)
	{
		if (this._isInDungeon)
		{
			this._itemInventoryComponent.DropItems(base.SelectedGear);
			if (onComplete != null)
			{
				onComplete(true);
			}
		}
		else
		{
			this.EnableButtons(false);
			this._itemInventoryComponent.ResponseFailureEvent += this.CleanupTransaction;
			this._itemInventoryComponent.SellItems(base.SelectedGear, onComplete);
		}
	}

	// Token: 0x06004CE5 RID: 19685 RVA: 0x0018B774 File Offset: 0x00189974
	protected void SalvageSelectedGear(Action<bool> onComplete)
	{
		if (this._isInDungeon)
		{
			Debug.LogError("Can not salvage gear inside a dungeon!");
			if (onComplete != null)
			{
				onComplete(false);
			}
			return;
		}
		this.EnableButtons(false);
		this._itemInventoryComponent.ResponseFailureEvent += this.CleanupTransaction;
		this._itemInventoryComponent.SalvageItems(base.SelectedGear, onComplete);
	}

	// Token: 0x06004CE6 RID: 19686 RVA: 0x0018B7D4 File Offset: 0x001899D4
	private void CleanupTransaction()
	{
		if (this == null)
		{
			return;
		}
		this._itemInventoryComponent.ResponseFailureEvent -= this.CleanupTransaction;
		this.EnableButtons(true);
	}

	// Token: 0x06004CE7 RID: 19687 RVA: 0x0018B804 File Offset: 0x00189A04
	private void OnItemsSold(SellItemEvent evt)
	{
		this.OnItemEvent();
	}

	// Token: 0x06004CE8 RID: 19688 RVA: 0x0018B80C File Offset: 0x00189A0C
	private void OnItemsSalvaged(SalvageItemEvent evt)
	{
		this.OnItemEvent();
	}

	// Token: 0x06004CE9 RID: 19689 RVA: 0x0018B814 File Offset: 0x00189A14
	private void OnItemEvent()
	{
		if (this == null)
		{
			return;
		}
		this._scrollView.ResetPosition();
		this.CleanupTransaction();
		base.ClearSelectedItems();
	}

	// Token: 0x06004CEA RID: 19690 RVA: 0x0018B848 File Offset: 0x00189A48
	protected override List<ItemInstance> GetGearInventory()
	{
		return this._itemInventoryComponent.GetMutableItemInventory();
	}

	// Token: 0x06004CEB RID: 19691 RVA: 0x0018B858 File Offset: 0x00189A58
	protected override int GetGearInventoryCount(bool filtered = false)
	{
		return this.GetGearInventory().Count;
	}

	// Token: 0x06004CEC RID: 19692 RVA: 0x0018B868 File Offset: 0x00189A68
	protected override IComparer<ItemInstance> GetComparer()
	{
		return new InventoryComparer(this);
	}

	// Token: 0x06004CED RID: 19693 RVA: 0x0018B870 File Offset: 0x00189A70
	protected override int GetMaxGearAmount()
	{
		return this._itemInventoryComponent.MaxItems;
	}

	// Token: 0x06004CEE RID: 19694 RVA: 0x0018B880 File Offset: 0x00189A80
	protected override void EnableButtons(bool enabled)
	{
		UIButton uibutton = (!(this.sellBtn == null)) ? this.sellBtn.GetComponent<UIButton>() : null;
		if (uibutton != null)
		{
			uibutton.isEnabled = enabled;
		}
		if (this.clearButton != null)
		{
			this.clearButton.isEnabled = enabled;
		}
		if (this.closeButton != null)
		{
			this.closeButton.isEnabled = enabled;
		}
		if (enabled)
		{
			base.UpdateButtons();
		}
	}

	// Token: 0x06004CEF RID: 19695 RVA: 0x0018B90C File Offset: 0x00189B0C
	public void SelectItem(ItemInstance itemInstance)
	{
		List<Tuple<ItemInstance, int>> list = base.StackedItemsList();
		int page = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Item1.GearModel.GetId() == itemInstance.GearModel.GetId())
			{
				page = i / this.numItemsPerPage;
			}
		}
		base.GoToPage(page);
		for (int j = 0; j < this._infoList.Count; j++)
		{
			if (!(this._infoList[j].gearController == null))
			{
				if (this._infoList[j].gearController.GearInstance.GearModel.GetId() == itemInstance.GearModel.GetId())
				{
					this.HandleSelect(this._infoList[j].gearController);
					break;
				}
			}
		}
	}

	// Token: 0x06004CF0 RID: 19696 RVA: 0x0018B9F8 File Offset: 0x00189BF8
	public override void HandleSelect(GearController<ItemInstance> gearController)
	{
		if (base.DoesFilterMatch(InventoryUIController.eFilter.Components))
		{
			int itemCount = base.GetItemCount(gearController.GearInstance);
			if (itemCount <= 1)
			{
				base.HandleSelect(gearController);
			}
			else
			{
				int itemCountInSelectedGear = this.GetItemCountInSelectedGear(gearController.GearInstance);
				if (itemCountInSelectedGear > 0)
				{
					this.SelectStackedItem(gearController.GearInstance, 0);
				}
				else
				{
					UIItemSellStackedModelWindow uiitemSellStackedModelWindow = InventoryManagementController._inventoryUIController.OpenSellOrSalvageStackedItemWindow(gearController.GearInstance, this, itemCount, itemCountInSelectedGear);
					if (base.DoesFilterMatch(FusionDragDropInventory.eGlobalFilters.NewItemsFilter))
					{
						int selectedNumber = 1;
						InventoryItemController inventoryItemController = gearController as InventoryItemController;
						if (inventoryItemController.stackedNumberLabel.isActiveAndEnabled && !string.IsNullOrEmpty(inventoryItemController.stackedNumberLabel.text))
						{
							selectedNumber = int.Parse(inventoryItemController.stackedNumberLabel.text);
						}
						uiitemSellStackedModelWindow.SetSelectedNumber(selectedNumber);
					}
				}
				if (InventoryManagementController._inventoryUIController != null)
				{
					InventoryManagementController._inventoryUIController.itemDetails.UpdateComponentTotalOwned(true, base.GetItemCount(gearController.GearInstance));
				}
			}
		}
		else
		{
			base.HandleSelect(gearController);
		}
	}

	// Token: 0x06004CF1 RID: 19697 RVA: 0x0018BB08 File Offset: 0x00189D08
	public override void SelectAllGear()
	{
		base.SelectAllGear();
		for (int i = 0; i < this._infoList.Count; i++)
		{
			if (this._infoList[i].gearController != null && this._infoList[i].gearController.shouldStackItems && base.GetItemCount(this._infoList[i].gearController.GearInstance) > 1)
			{
				this._infoList[i].gearController.SetRemainingStackedNumber(0);
			}
		}
	}

	// Token: 0x06004CF2 RID: 19698 RVA: 0x0018BBA8 File Offset: 0x00189DA8
	public void SelectStackedItem(ItemInstance itemInstance, int selectedNumber)
	{
		int itemCountInSelectedGear = this.GetItemCountInSelectedGear(itemInstance);
		List<ItemInstance> sortedGearInventory = base.GetSortedGearInventory(false);
		if (itemCountInSelectedGear == selectedNumber)
		{
			return;
		}
		if (itemCountInSelectedGear < selectedNumber)
		{
			int num = itemCountInSelectedGear;
			int num2 = selectedNumber - itemCountInSelectedGear;
			for (int i = 0; i < sortedGearInventory.Count; i++)
			{
				if (sortedGearInventory[i].GearModel.GetId() == itemInstance.GearModel.GetId())
				{
					if (num > 0)
					{
						num--;
					}
					else
					{
						base.SelectedGear.Add(sortedGearInventory[i]);
						num2--;
					}
					if (num2 <= 0)
					{
						break;
					}
				}
			}
		}
		else if (itemCountInSelectedGear > selectedNumber)
		{
			int num3 = selectedNumber;
			int num4 = itemCountInSelectedGear - selectedNumber;
			for (int j = 0; j < base.SelectedGear.Count; j++)
			{
				if (base.SelectedGear[j].GearModel.GetId() == itemInstance.GearModel.GetId())
				{
					if (num3 > 0)
					{
						num3--;
					}
					else
					{
						base.SelectedGear.RemoveAt(j);
						j--;
						num4--;
					}
					if (num4 <= 0)
					{
						break;
					}
				}
			}
		}
		for (int k = 0; k < this._infoList.Count; k++)
		{
			if (this._infoList[k].gearController.GearInstance == itemInstance)
			{
				if (selectedNumber > 0)
				{
					this._infoList[k].gearController.SetSelected(true);
					this._infoList[k].gearController.SetRemainingStackedNumber(base.GetItemCount(itemInstance) - selectedNumber);
				}
				else
				{
					this._infoList[k].gearController.SetSelected(false);
					this._infoList[k].gearController.SetStackedNumber(base.GetItemCount(itemInstance));
				}
				break;
			}
		}
		base.UpdateTotalValue();
		base.UpdateButtons();
	}

	// Token: 0x0400516A RID: 20842
	public int numItemsPerPageSalvage = 15;

	// Token: 0x0400516B RID: 20843
	public int numItemsWideScreenSalvage = 15;

	// Token: 0x0400516C RID: 20844
	public UILabel titleLabel;

	// Token: 0x0400516D RID: 20845
	public UILabel sellBtnLabel;

	// Token: 0x0400516E RID: 20846
	public UILabel salvageLabel;

	// Token: 0x0400516F RID: 20847
	public GameObject salvageContainer;

	// Token: 0x04005170 RID: 20848
	public GameObject sellContainer;

	// Token: 0x04005171 RID: 20849
	private InventorySellSalvage.eInventoryManagement _currentMode;

	// Token: 0x04005172 RID: 20850
	private uint[] itemFilters = new uint[]
	{
		536870912U,
		1048576U,
		2097152U,
		402653184U,
		100663296U,
		29360128U
	};

	// Token: 0x04005173 RID: 20851
	private uint[] componentFilters = new uint[]
	{
		4U,
		2U,
		1048576U,
		402653184U,
		100663296U,
		29360128U
	};

	// Token: 0x04005174 RID: 20852
	private bool _isInDungeon;

	// Token: 0x04005175 RID: 20853
	private Predicate<ItemInstance> _filterPredicate;

	// Token: 0x04005176 RID: 20854
	private static InventoryUIController _inventoryUIController;

	// Token: 0x04005177 RID: 20855
	private static InventorySellSalvage.eInventoryManagement _nextManagementMode;
}
