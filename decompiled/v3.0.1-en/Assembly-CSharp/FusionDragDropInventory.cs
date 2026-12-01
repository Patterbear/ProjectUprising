using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009C3 RID: 2499
public abstract class FusionDragDropInventory : FusionScreenUI, ITooltippable<string>, ITooltippable
{
	// Token: 0x140000CE RID: 206
	// (add) Token: 0x06004BAC RID: 19372 RVA: 0x00186354 File Offset: 0x00184554
	// (remove) Token: 0x06004BAD RID: 19373 RVA: 0x00186370 File Offset: 0x00184570
	public event System.Action FilterChangedEvent;

	// Token: 0x17000C63 RID: 3171
	// (get) Token: 0x06004BAE RID: 19374 RVA: 0x0018638C File Offset: 0x0018458C
	public FusionDragDropInventory.eSortType SortType
	{
		get
		{
			return this._sortType;
		}
	}

	// Token: 0x17000C64 RID: 3172
	// (get) Token: 0x06004BAF RID: 19375 RVA: 0x00186394 File Offset: 0x00184594
	public bool HasFilterSelected
	{
		get
		{
			return this._filterType != 0U && this._filterType != uint.MaxValue;
		}
	}

	// Token: 0x17000C65 RID: 3173
	// (get) Token: 0x06004BB0 RID: 19376 RVA: 0x001863B0 File Offset: 0x001845B0
	public virtual uint FilterType
	{
		get
		{
			return this._filterType;
		}
	}

	// Token: 0x17000C66 RID: 3174
	// (get) Token: 0x06004BB1 RID: 19377 RVA: 0x001863B8 File Offset: 0x001845B8
	public bool ListContentsFit
	{
		get
		{
			int num = UIUtils.CeilOfDivision(this._slotGrid.GetChildList().Count, this._slotGrid.maxPerLine);
			return this._scrollView.panel.finalClipRegion.w >= (float)num * this._slotGrid.cellHeight;
		}
	}

	// Token: 0x17000C67 RID: 3175
	// (get) Token: 0x06004BB2 RID: 19378 RVA: 0x00186414 File Offset: 0x00184614
	public virtual GearInstance SelectedItem
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000C68 RID: 3176
	// (get) Token: 0x06004BB3 RID: 19379 RVA: 0x00186418 File Offset: 0x00184618
	public string TooltipData
	{
		get
		{
			return GlobalStringData.GetLocalizedString((!this.SelectedItem.GearModel.Completed) ? "ID_UI_ARMORYSTATUS_TOOLTIP_NOTCOMPLETED" : "ID_UI_ARMORYSTATUS_TOOLTIP_COMPLETED", true);
		}
	}

	// Token: 0x17000C69 RID: 3177
	// (get) Token: 0x06004BB4 RID: 19380
	protected abstract eGearDisplayMode MainDisplayMode { get; }

	// Token: 0x17000C6A RID: 3178
	// (get) Token: 0x06004BB5 RID: 19381 RVA: 0x00186450 File Offset: 0x00184650
	// (set) Token: 0x06004BB6 RID: 19382 RVA: 0x00186458 File Offset: 0x00184658
	public bool SortUp { get; protected set; }

	// Token: 0x06004BB7 RID: 19383 RVA: 0x00186464 File Offset: 0x00184664
	protected virtual void Awake()
	{
		float num = (float)Screen.width / (float)Screen.height;
		if (num > 1.35f)
		{
			this.dragLimit = 15;
		}
		this._slotBoundsCache = new Dictionary<GameObject, Bounds>();
		this._scrollView.considerInactive = true;
		this._sortType = this.GetDefaultSortType();
		this.SortUp = !this.ShouldSortUpByDefault();
		if (this.sortPopup != null)
		{
			this.sortPopup.isLocalized = true;
			this.UpdateSortTypePopupWithoutTriggeringCallback();
		}
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			this._itemInventoryComponent = playerController.gameObject.GetComponent<ItemInventoryComponent>();
			this._spiritInventoryComponent = playerController.gameObject.GetComponent<SpiritInventoryComponent>();
			this._miscInventoryComponent = playerController.gameObject.GetComponent<MiscInventoryComponent>();
			this._abilityComponent = playerController.gameObject.GetComponent<AbilityComponent>();
		}
		else
		{
			DebugSystem.LogError("Unable to find local player. Cannot open inventory.");
		}
	}

	// Token: 0x06004BB8 RID: 19384 RVA: 0x0018654C File Offset: 0x0018474C
	protected virtual void Start()
	{
		UIGrid slotGrid = this._slotGrid;
		slotGrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(slotGrid.onReposition, new UIGrid.OnReposition(this.OnGridReposition));
		this.CreateInventory();
		this._scrollView.gameObject.SetActive(false);
		this._scrollView.gameObject.SetActive(true);
		UIPanel.OnClippingMoved onFirstClipMove = null;
		onFirstClipMove = delegate(UIPanel panel)
		{
			UIPanel panel3 = this._scrollView.panel;
			panel3.onClipMove = (UIPanel.OnClippingMoved)Delegate.Remove(panel3.onClipMove, onFirstClipMove);
			this.UpdateScrollViewEnabling();
		};
		UIPanel panel2 = this._scrollView.panel;
		panel2.onClipMove = (UIPanel.OnClippingMoved)Delegate.Combine(panel2.onClipMove, onFirstClipMove);
		if (this.onStartFinish != null)
		{
			this.onStartFinish();
		}
	}

	// Token: 0x06004BB9 RID: 19385 RVA: 0x0018660C File Offset: 0x0018480C
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (this._didSpendCurrency)
		{
			this._didSpendCurrency = false;
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, false, false);
		}
	}

	// Token: 0x06004BBA RID: 19386 RVA: 0x0018664C File Offset: 0x0018484C
	public virtual void Update()
	{
		this.UpdateSmartScroll();
	}

	// Token: 0x06004BBB RID: 19387 RVA: 0x00186654 File Offset: 0x00184854
	protected virtual FusionDragDropInventory.eSortType GetDefaultSortType()
	{
		return FusionDragDropInventory.eSortType.Rarity;
	}

	// Token: 0x06004BBC RID: 19388 RVA: 0x00186658 File Offset: 0x00184858
	protected virtual bool ShouldSortUpByDefault()
	{
		return false;
	}

	// Token: 0x06004BBD RID: 19389 RVA: 0x0018665C File Offset: 0x0018485C
	public void OnSortTypeSelected()
	{
		if (this.sortPopup == null)
		{
			return;
		}
		FusionDragDropInventory.eSortType eSortType = eSortTypeExtensions.ParseSortType(this.sortPopup.value);
		this.SetSortType(eSortType, this._sortType == eSortType && !this.SortUp, true, false);
	}

	// Token: 0x06004BBE RID: 19390 RVA: 0x001866B0 File Offset: 0x001848B0
	public void SetSortType(FusionDragDropInventory.eSortType type, bool sortUp, bool refreshInventory = true, bool refreshUIPopup = false)
	{
		this._sortType = type;
		this.SortUp = sortUp;
		this.OnSortTypeChanged();
		if (this.onSortTypeChanged != null)
		{
			this.onSortTypeChanged(type);
		}
		if (refreshInventory)
		{
			this.UpdateInventory();
		}
		if (refreshUIPopup)
		{
			this.UpdateSortTypePopupWithoutTriggeringCallback();
		}
	}

	// Token: 0x06004BBF RID: 19391 RVA: 0x00186704 File Offset: 0x00184904
	public void UpdateSortTypePopupWithoutTriggeringCallback()
	{
		EventDelegate.Remove(this.sortPopup.onChange, new EventDelegate.Callback(this.OnSortTypeSelected));
		this.sortPopup.value = this.SortType.GetStringID();
		EventDelegate.Add(this.sortPopup.onChange, new EventDelegate.Callback(this.OnSortTypeSelected));
	}

	// Token: 0x06004BC0 RID: 19392
	protected abstract void SortInventory();

	// Token: 0x06004BC1 RID: 19393 RVA: 0x00186764 File Offset: 0x00184964
	protected virtual void OnSortTypeChanged()
	{
	}

	// Token: 0x06004BC2 RID: 19394 RVA: 0x00186768 File Offset: 0x00184968
	public bool DoesFilterMatch(Enum filterValue)
	{
		return this.DoesFilterMatch(Convert.ToUInt32(filterValue));
	}

	// Token: 0x06004BC3 RID: 19395 RVA: 0x00186778 File Offset: 0x00184978
	public bool DoesFilterMatch(uint filter)
	{
		return (this.FilterType & filter) != 0U;
	}

	// Token: 0x06004BC4 RID: 19396 RVA: 0x00186788 File Offset: 0x00184988
	public void AddFilter(Enum filter, bool noUpdate = false)
	{
		this.AddFilter(Convert.ToUInt32(filter), noUpdate);
	}

	// Token: 0x06004BC5 RID: 19397 RVA: 0x00186798 File Offset: 0x00184998
	public void AddFilter(uint filter, bool noUpdate = false)
	{
		this.SetFilterType(this._filterType | filter, noUpdate);
	}

	// Token: 0x06004BC6 RID: 19398 RVA: 0x001867AC File Offset: 0x001849AC
	public void RemoveFilter(Enum filter, bool noUpdate = false)
	{
		this.RemoveFilter(Convert.ToUInt32(filter), noUpdate);
	}

	// Token: 0x06004BC7 RID: 19399 RVA: 0x001867BC File Offset: 0x001849BC
	public void RemoveFilter(uint filter, bool noUpdate = false)
	{
		this.SetFilterType(this._filterType & ~filter, noUpdate);
	}

	// Token: 0x06004BC8 RID: 19400 RVA: 0x001867D0 File Offset: 0x001849D0
	public void SetFilterType(Enum filter, bool noUpdate = false)
	{
		this.SetFilterType(Convert.ToUInt32(filter), noUpdate);
	}

	// Token: 0x06004BC9 RID: 19401 RVA: 0x001867E0 File Offset: 0x001849E0
	public void SetFilterType(uint type, bool noUpdate = false)
	{
		if (this._filterType == type)
		{
			return;
		}
		this._filterType = type;
		if (!noUpdate)
		{
			this.OnFilterTypeChanged();
			if (this.FilterChangedEvent != null)
			{
				this.FilterChangedEvent();
			}
			if (this.onFilterTypeChanged != null)
			{
				this.onFilterTypeChanged(type);
			}
			this.UpdateInventory();
		}
	}

	// Token: 0x06004BCA RID: 19402 RVA: 0x00186840 File Offset: 0x00184A40
	public virtual void ToggleLock()
	{
		if (this.SelectedItem != null)
		{
			this.SelectedItem.ToggleLock();
			this.UpdateLock(true);
		}
	}

	// Token: 0x06004BCB RID: 19403 RVA: 0x0018686C File Offset: 0x00184A6C
	public void UpdateLock(bool playAnimation = false)
	{
		if (this.lockedIndicator != null)
		{
			bool flag = this.SelectedItem != null && GlobalUIData.Instance.allowSellCondition.EvaluateCondition();
			NGUITools.SetActive(this.lockedIndicator.gameObject, flag);
			if (flag)
			{
				bool lockedFromSell = this.SelectedItem.LockedFromSell;
				this.lockedIndicator.color = ((!lockedFromSell) ? GlobalUIData.Instance.blueButtonColor : GlobalUIData.Instance.genericRed);
				if (playAnimation)
				{
					UILabel componentInChildren = this.lockedIndicator.GetComponentInChildren<UILabel>();
					componentInChildren.text = string.Format("ID_UI_{0}_{1}", (!(this.SelectedItem is ItemInstance)) ? "Crew" : "Item", (!lockedFromSell) ? "Unlocked" : "Locked");
					componentInChildren.alpha = 1f;
					TweenAlpha tweenAlpha = TweenAlpha.Begin(componentInChildren.gameObject, 0.5f, 0f);
					tweenAlpha.delay = 2f;
				}
			}
		}
	}

	// Token: 0x06004BCC RID: 19404 RVA: 0x00186978 File Offset: 0x00184B78
	protected virtual void OnFilterTypeChanged()
	{
	}

	// Token: 0x06004BCD RID: 19405 RVA: 0x0018697C File Offset: 0x00184B7C
	private void UpdateSmartScroll()
	{
		if (UnityEngine.Time.time < this._lastSmartScrollUpdate + 0.1f)
		{
			return;
		}
		this._lastSmartScrollUpdate = UnityEngine.Time.time;
		UIPanel component = this._scrollView.GetComponent<UIPanel>();
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < this._slotGrid.transform.childCount; i++)
		{
			GameObject gameObject = this._slotGrid.transform.GetChild(i).gameObject;
			SmartScroll[] componentsInChildren = gameObject.GetComponentsInChildren<SmartScroll>(true);
			foreach (SmartScroll smartScroll in componentsInChildren)
			{
				Bounds value;
				if (!this._slotBoundsCache.TryGetValue(gameObject, out value))
				{
					value = NGUIMath.CalculateRelativeWidgetBounds(gameObject.transform);
					this._slotBoundsCache.Add(gameObject, value);
				}
				Vector3 vector = gameObject.transform.TransformPoint(value.min);
				Vector3 vector2 = gameObject.transform.TransformPoint(value.max);
				Vector3 worldPos = new Vector3((vector2.x + vector.x) / 2f, vector.y, vector.z);
				Vector3 worldPos2 = new Vector3(worldPos.x, vector2.y, vector2.z);
				if (component.IsVisible(worldPos2) || component.IsVisible(worldPos))
				{
					smartScroll.SetVisible(true);
				}
				else
				{
					smartScroll.SetVisible(false);
				}
			}
		}
	}

	// Token: 0x06004BCE RID: 19406 RVA: 0x00186AF4 File Offset: 0x00184CF4
	public virtual void OnAddSlotsButton()
	{
		if (ProfileManager.Instance.HardCurrency < this.GetCostToAddSlots())
		{
			StoreUIController.ShowGoToStoreConfirmation(this.GetCostToAddSlots(), "ID_UI_NeedMoreCurrency_AddInventory", null);
		}
		else
		{
			FusionDragDropInventory.ShowAddSlotsConfirmation(this.GetCostToAddSlots(), this.GetNumberOfSlotsAddedPerPurchase(), new System.Action(this.BuyEmptySlots));
		}
	}

	// Token: 0x06004BCF RID: 19407 RVA: 0x00186B4C File Offset: 0x00184D4C
	public virtual void ReturnToList(GearController controller)
	{
	}

	// Token: 0x06004BD0 RID: 19408 RVA: 0x00186B50 File Offset: 0x00184D50
	public virtual void UpdateInventory()
	{
	}

	// Token: 0x06004BD1 RID: 19409 RVA: 0x00186B54 File Offset: 0x00184D54
	protected virtual void BuyEmptySlots()
	{
	}

	// Token: 0x06004BD2 RID: 19410 RVA: 0x00186B58 File Offset: 0x00184D58
	protected virtual void CreateInventory()
	{
	}

	// Token: 0x06004BD3 RID: 19411 RVA: 0x00186B5C File Offset: 0x00184D5C
	protected virtual void UpdateEmptySlots()
	{
	}

	// Token: 0x06004BD4 RID: 19412 RVA: 0x00186B60 File Offset: 0x00184D60
	protected virtual void HandleDropInternal(FusionDragDropItem dropped)
	{
	}

	// Token: 0x06004BD5 RID: 19413 RVA: 0x00186B64 File Offset: 0x00184D64
	protected virtual void UpdateNumLabel()
	{
	}

	// Token: 0x06004BD6 RID: 19414
	protected abstract int GetCostToAddSlots();

	// Token: 0x06004BD7 RID: 19415
	protected abstract int GetNumberOfSlotsAddedPerPurchase();

	// Token: 0x06004BD8 RID: 19416 RVA: 0x00186B68 File Offset: 0x00184D68
	public static void ShowAddSlotsConfirmation(int cost, int numberOfSlots, System.Action buyAction)
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textTitle = "ID_UI_BUY_SLOTS";
		uimodalModel.PreLocalizedTextBody = Localizer.Format("ID_UI_MOONSTONE_PURCHASE", new object[]
		{
			cost,
			ProfileManager.Instance.HardCurrency,
			numberOfSlots
		});
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_YES";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept)
			{
				CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.hardCurrencySpent += cost;
				buyAction();
			}
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06004BD9 RID: 19417 RVA: 0x00186C10 File Offset: 0x00184E10
	protected void BuyMoreSlotsCallback(eResponseCode responseCode, int maxItems, int hardCurrency)
	{
		if (this == null || this._itemInventoryComponent == null || this._spiritInventoryComponent == null)
		{
			DebugSystem.LogError("Buy slots callback returned in the wrong game state. Ignoring.");
			return;
		}
		if (responseCode == eResponseCode.Success)
		{
			this.UpdateNumLabel();
			this.UpdateEmptySlots();
		}
		else if (responseCode == eResponseCode.InsufficientHardCurrency)
		{
			StoreUIController.ShowGoToStoreConfirmation(this.GetCostToAddSlots(), "ID_UI_NeedMoreCurrency_AddInventory", null);
		}
	}

	// Token: 0x06004BDA RID: 19418 RVA: 0x00186C88 File Offset: 0x00184E88
	protected void RepositionGrid()
	{
		this._slotGrid.repositionNow = true;
	}

	// Token: 0x06004BDB RID: 19419 RVA: 0x00186C98 File Offset: 0x00184E98
	protected void UpdateScrollViewEnabling()
	{
		this._scrollView.enabled = !this.ListContentsFit;
	}

	// Token: 0x06004BDC RID: 19420 RVA: 0x00186CB0 File Offset: 0x00184EB0
	private void OnGridReposition()
	{
		this._scrollView.panel.widgetsAreStatic = false;
		this.UpdateScrollViewEnabling();
		this._slotGrid.transform.localPosition = Vector3.zero;
		base.StartCoroutine(this.SetPanelStatic());
	}

	// Token: 0x06004BDD RID: 19421 RVA: 0x00186CF8 File Offset: 0x00184EF8
	private IEnumerator SetPanelStatic()
	{
		this._scrollView.panel.RebuildAllDrawCalls();
		this._scrollView.panel.Refresh();
		this._scrollView.panel.Invalidate(true);
		yield return new WaitForEndOfFrame();
		this._scrollView.panel.widgetsAreStatic = true;
		yield break;
	}

	// Token: 0x06004BDE RID: 19422 RVA: 0x00186D14 File Offset: 0x00184F14
	public void HandleDrop(FusionDragDropItem dropped, GameObject surface)
	{
		if (surface != null && surface.tag == dropped.targetTag && this.slotGroup != null)
		{
			this.slotGroup.HandleDrop(dropped);
		}
		else
		{
			this.ReturnToList(dropped.GetComponent<GearController>());
			UnityEngine.Object.Destroy(dropped.gameObject);
		}
	}

	// Token: 0x06004BDF RID: 19423 RVA: 0x00186D7C File Offset: 0x00184F7C
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x0400509D RID: 20637
	private const float SmartScrollUpdateInterval = 0.1f;

	// Token: 0x0400509E RID: 20638
	private FusionDragDropInventory.eSortType _sortType;

	// Token: 0x0400509F RID: 20639
	private uint _filterType;

	// Token: 0x040050A0 RID: 20640
	public System.Action<FusionDragDropInventory.eSortType> onSortTypeChanged;

	// Token: 0x040050A1 RID: 20641
	public System.Action<uint> onFilterTypeChanged;

	// Token: 0x040050A2 RID: 20642
	public UIScrollView _scrollView;

	// Token: 0x040050A3 RID: 20643
	public UIGrid _slotGrid;

	// Token: 0x040050A4 RID: 20644
	public SlotGroupController slotGroup;

	// Token: 0x040050A5 RID: 20645
	public UIPopupList sortPopup;

	// Token: 0x040050A6 RID: 20646
	public UISprite lockedIndicator;

	// Token: 0x040050A7 RID: 20647
	[Tutorial("Left Side", null, null, true, -1, null)]
	public UIRect leftSideBackground;

	// Token: 0x040050A8 RID: 20648
	protected int _emptySlotNum;

	// Token: 0x040050A9 RID: 20649
	protected int _slotAddNum = 5;

	// Token: 0x040050AA RID: 20650
	protected ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x040050AB RID: 20651
	protected SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x040050AC RID: 20652
	protected MiscInventoryComponent _miscInventoryComponent;

	// Token: 0x040050AD RID: 20653
	protected AbilityComponent _abilityComponent;

	// Token: 0x040050AE RID: 20654
	protected int dragLimit = 20;

	// Token: 0x040050AF RID: 20655
	private bool _didSpendCurrency;

	// Token: 0x040050B0 RID: 20656
	private UIDragDropContainer[] dragDropDetectors;

	// Token: 0x040050B1 RID: 20657
	private float _lastSmartScrollUpdate;

	// Token: 0x040050B2 RID: 20658
	private Dictionary<GameObject, Bounds> _slotBoundsCache;

	// Token: 0x040050B3 RID: 20659
	public System.Action onStartFinish;

	// Token: 0x020009C4 RID: 2500
	public enum eGlobalFilters : uint
	{
		// Token: 0x040050B7 RID: 20663
		SellableItemsFilter = 2147483648U,
		// Token: 0x040050B8 RID: 20664
		SalvageableItemsFilter = 1073741824U,
		// Token: 0x040050B9 RID: 20665
		ArmoryCompleteOnlyFilter = 536870912U,
		// Token: 0x040050BA RID: 20666
		Rarity1Filter = 268435456U,
		// Token: 0x040050BB RID: 20667
		Rarity2Filter = 134217728U,
		// Token: 0x040050BC RID: 20668
		Rarity3Filter = 67108864U,
		// Token: 0x040050BD RID: 20669
		Rarity4Filter = 33554432U,
		// Token: 0x040050BE RID: 20670
		Rarity5Filter = 16777216U,
		// Token: 0x040050BF RID: 20671
		Rarity6Filter = 8388608U,
		// Token: 0x040050C0 RID: 20672
		Rarity7Filter = 4194304U,
		// Token: 0x040050C1 RID: 20673
		DoublesOnlyFilter = 2097152U,
		// Token: 0x040050C2 RID: 20674
		NewItemsFilter = 1048576U,
		// Token: 0x040050C3 RID: 20675
		AllRaritiesFilter = 532676608U,
		// Token: 0x040050C4 RID: 20676
		Rarity1to2Filter = 402653184U,
		// Token: 0x040050C5 RID: 20677
		Rarity3to4Filter = 100663296U,
		// Token: 0x040050C6 RID: 20678
		Rarity5to7Filter = 29360128U,
		// Token: 0x040050C7 RID: 20679
		SellOrSalvageFilter = 3221225472U
	}

	// Token: 0x020009C5 RID: 2501
	public enum eSortType
	{
		// Token: 0x040050C9 RID: 20681
		Type,
		// Token: 0x040050CA RID: 20682
		Rarity,
		// Token: 0x040050CB RID: 20683
		Class,
		// Token: 0x040050CC RID: 20684
		Level,
		// Token: 0x040050CD RID: 20685
		Name,
		// Token: 0x040050CE RID: 20686
		AbilityPower,
		// Token: 0x040050CF RID: 20687
		FeedPower,
		// Token: 0x040050D0 RID: 20688
		AbilitySlot,
		// Token: 0x040050D1 RID: 20689
		Element = 9,
		// Token: 0x040050D2 RID: 20690
		SpiritCost,
		// Token: 0x040050D3 RID: 20691
		Background,
		// Token: 0x040050D4 RID: 20692
		Status,
		// Token: 0x040050D5 RID: 20693
		Chest,
		// Token: 0x040050D6 RID: 20694
		Legs,
		// Token: 0x040050D7 RID: 20695
		Gloves,
		// Token: 0x040050D8 RID: 20696
		Head,
		// Token: 0x040050D9 RID: 20697
		Weapon,
		// Token: 0x040050DA RID: 20698
		Utility,
		// Token: 0x040050DB RID: 20699
		Slot,
		// Token: 0x040050DC RID: 20700
		WeaponRequirement,
		// Token: 0x040050DD RID: 20701
		Material,
		// Token: 0x040050DE RID: 20702
		Crystal,
		// Token: 0x040050DF RID: 20703
		Fragment,
		// Token: 0x040050E0 RID: 20704
		UpgradeRequirements,
		// Token: 0x040050E1 RID: 20705
		Rank
	}
}
