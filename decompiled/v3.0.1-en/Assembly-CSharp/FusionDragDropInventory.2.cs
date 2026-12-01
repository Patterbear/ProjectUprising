using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009C8 RID: 2504
public abstract class FusionDragDropInventory<T> : FusionDragDropInventory where T : GearInstance
{
	// Token: 0x17000C71 RID: 3185
	// (get) Token: 0x06004C01 RID: 19457 RVA: 0x00187A5C File Offset: 0x00185C5C
	// (set) Token: 0x06004C02 RID: 19458 RVA: 0x00187A64 File Offset: 0x00185C64
	public int CurrentPage { get; private set; }

	// Token: 0x17000C72 RID: 3186
	// (get) Token: 0x06004C03 RID: 19459 RVA: 0x00187A70 File Offset: 0x00185C70
	public int MaxPage
	{
		get
		{
			return (this.numItemsPerPage != 0) ? UIUtils.CeilOfDivision((!this.ShouldShowEmptySlots) ? this.StackedItemsList().Count : Mathf.Max(this.GetSortedGearInventory(false).Count, this.GetMaxGearAmount()), this.numItemsPerPage) : 1;
		}
	}

	// Token: 0x17000C73 RID: 3187
	// (get) Token: 0x06004C04 RID: 19460 RVA: 0x00187ACC File Offset: 0x00185CCC
	protected virtual bool ShouldShowEmptySlots
	{
		get
		{
			return !base.HasFilterSelected;
		}
	}

	// Token: 0x06004C05 RID: 19461 RVA: 0x00187AD8 File Offset: 0x00185CD8
	public static bool Dummy()
	{
		List<FusionDragDropInventory<SpiritInstance>.GearInfo> list = new List<FusionDragDropInventory<SpiritInstance>.GearInfo>();
		List<FusionDragDropInventory<ItemInstance>.GearInfo> list2 = new List<FusionDragDropInventory<ItemInstance>.GearInfo>();
		List<FusionDragDropInventory<AbilityInstance>.GearInfo> list3 = new List<FusionDragDropInventory<AbilityInstance>.GearInfo>();
		return list.GetType() != null && list2.GetType() != null && list3.GetType() != null;
	}

	// Token: 0x06004C06 RID: 19462 RVA: 0x00187B1C File Offset: 0x00185D1C
	public SlotGroupController<T> GetSlotGroup()
	{
		return (SlotGroupController<T>)this.slotGroup;
	}

	// Token: 0x06004C07 RID: 19463 RVA: 0x00187B2C File Offset: 0x00185D2C
	public void Remove(T gearInstance, bool refreshGrid = true)
	{
		int num = this._infoList.FindIndex(delegate(FusionDragDropInventory<T>.GearInfo g)
		{
			T gearInstance2 = g.gearController.GearInstance;
			return gearInstance2.IsEqual(gearInstance);
		});
		if (num >= 0)
		{
			this.RemoveAt(num, refreshGrid);
		}
	}

	// Token: 0x06004C08 RID: 19464 RVA: 0x00187B70 File Offset: 0x00185D70
	public void GoToPreviousPage()
	{
		this.GoToPage(this.CurrentPage - 1);
	}

	// Token: 0x06004C09 RID: 19465 RVA: 0x00187B80 File Offset: 0x00185D80
	public void GoToNextPage()
	{
		this.GoToPage(this.CurrentPage + 1);
	}

	// Token: 0x06004C0A RID: 19466 RVA: 0x00187B90 File Offset: 0x00185D90
	public void GoToPage(int page)
	{
		int num = (page + this.MaxPage) % this.MaxPage;
		if (num != this.CurrentPage)
		{
			this.CurrentPage = num;
			this.pageIndicator.SetCurrentPage(num);
			this.UpdateInventory();
		}
	}

	// Token: 0x06004C0B RID: 19467 RVA: 0x00187BD4 File Offset: 0x00185DD4
	public virtual void HandleSelect(GearController<T> gear)
	{
	}

	// Token: 0x06004C0C RID: 19468 RVA: 0x00187BD8 File Offset: 0x00185DD8
	public virtual void HandleAutoEquip(GearController<T> gear)
	{
	}

	// Token: 0x06004C0D RID: 19469 RVA: 0x00187BDC File Offset: 0x00185DDC
	protected sealed override void CreateInventory()
	{
		while (this._infoList.Count > 0)
		{
			this.RemoveAt(0, false);
		}
		List<Tuple<T, int>> currentPageItems = this.GetCurrentPageItems(true);
		GameObject gameObject = Assets.Load<GameObject>(this.inventoryItemPrefabPath);
		for (int i = 0; i < currentPageItems.Count; i++)
		{
			GameObject gameObject2 = NGUITools.AddChild(this._slotGrid.gameObject, gameObject);
			GearController<T> gearController = gameObject2.GetComponent(typeof(GearController<T>)) as GearController<T>;
			gearController.SetGearInstance(this.MainDisplayMode, currentPageItems[i].Item1);
			if (gearController.shouldStackItems)
			{
				gearController.SetStackedNumber(currentPageItems[i].Item2);
			}
			this._infoList.Add(new FusionDragDropInventory<T>.GearInfo
			{
				gearController = gearController,
				transform = gameObject2.transform,
				count = currentPageItems[i].Item2
			});
			this.OnCreatedGearController(gearController);
		}
		Assets.Unload(gameObject);
		this.EndProcessInventory();
		this._inventoryInitialized = true;
	}

	// Token: 0x06004C0E RID: 19470 RVA: 0x00187CEC File Offset: 0x00185EEC
	protected sealed override void UpdateNumLabel()
	{
		int gearInventoryCount = this.GetGearInventoryCount(false);
		int maxGearAmount = this.GetMaxGearAmount();
		if (this._inventoryNumLabel != null)
		{
			this._inventoryNumLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				gearInventoryCount,
				maxGearAmount
			});
			this._inventoryNumLabel.color = ((gearInventoryCount <= maxGearAmount) ? Color.white : Color.red);
		}
		if (this.inventoryCapacity != null)
		{
			this.inventoryCapacity.CheckMaxNumber();
		}
		if (this.pageIndicator != null)
		{
			this.pageIndicator.SetNumPages(this.MaxPage);
		}
	}

	// Token: 0x06004C0F RID: 19471 RVA: 0x00187DA0 File Offset: 0x00185FA0
	protected virtual System.Predicate<T> GetFilterPredicate()
	{
		return (T t) => true;
	}

	// Token: 0x06004C10 RID: 19472
	protected abstract IComparer<T> GetComparer();

	// Token: 0x06004C11 RID: 19473
	protected abstract List<T> GetGearInventory();

	// Token: 0x06004C12 RID: 19474
	protected abstract int GetGearInventoryCount(bool filtered = false);

	// Token: 0x06004C13 RID: 19475
	protected abstract int GetMaxGearAmount();

	// Token: 0x06004C14 RID: 19476 RVA: 0x00187DC0 File Offset: 0x00185FC0
	public void CacheInventory()
	{
		this.GetSortedGearInventory(true);
	}

	// Token: 0x06004C15 RID: 19477 RVA: 0x00187DCC File Offset: 0x00185FCC
	public void UpdateDisplayMode()
	{
		foreach (FusionDragDropInventory<T>.GearInfo gearInfo in this._infoList)
		{
			if (gearInfo.gearController != null)
			{
				gearInfo.gearController.SetGearInstance(this.MainDisplayMode, gearInfo.gearController.GearInstance);
			}
		}
	}

	// Token: 0x06004C16 RID: 19478 RVA: 0x00187E58 File Offset: 0x00186058
	public void ForceUpdateInventory()
	{
		this.CacheInventory();
		this.UpdateInventory();
	}

	// Token: 0x06004C17 RID: 19479 RVA: 0x00187E68 File Offset: 0x00186068
	public override void UpdateInventory()
	{
		FusionDragDropInventory<T>.<UpdateInventory>c__AnonStorey251 <UpdateInventory>c__AnonStorey = new FusionDragDropInventory<T>.<UpdateInventory>c__AnonStorey251();
		if (!this._inventoryInitialized)
		{
			return;
		}
		if (this.CurrentPage >= this.MaxPage)
		{
			this.CurrentPage = Mathf.Max(this.MaxPage - 1, 0);
		}
		<UpdateInventory>c__AnonStorey.gearInventory = this.GetCurrentPageItems(true);
		GameObject gameObject = null;
		List<FusionDragDropInventory<T>.GearInfo> list = new List<FusionDragDropInventory<T>.GearInfo>();
		int i;
		for (i = 0; i < <UpdateInventory>c__AnonStorey.gearInventory.Count; i++)
		{
			int num = this._infoList.FindIndex(delegate(FusionDragDropInventory<T>.GearInfo info)
			{
				T gearInstance = info.gearController.GearInstance;
				return gearInstance.IsEqual(<UpdateInventory>c__AnonStorey.gearInventory[i].Item1);
			});
			FusionDragDropInventory<T>.GearInfo gearInfo = null;
			if (num >= 0)
			{
				gearInfo = this._infoList[num];
				gearInfo.count = <UpdateInventory>c__AnonStorey.gearInventory[i].Item2;
				this._infoList.RemoveAt(num);
			}
			list.Add(gearInfo);
		}
		for (int j = 0; j < <UpdateInventory>c__AnonStorey.gearInventory.Count; j++)
		{
			if (list[j] == null)
			{
				FusionDragDropInventory<T>.GearInfo gearInfo2;
				if (this._infoList.Count > 0)
				{
					gearInfo2 = this._infoList[0];
					gearInfo2.gearController.SetGearInstance(this.MainDisplayMode, <UpdateInventory>c__AnonStorey.gearInventory[j].Item1);
					gearInfo2.count = <UpdateInventory>c__AnonStorey.gearInventory[j].Item2;
					if (gearInfo2.gearController.shouldStackItems)
					{
						gearInfo2.gearController.SetStackedNumber(<UpdateInventory>c__AnonStorey.gearInventory[j].Item2);
					}
					this._infoList.RemoveAt(0);
				}
				else
				{
					if (gameObject == null)
					{
						gameObject = Assets.Load<GameObject>(this.inventoryItemPrefabPath);
					}
					GameObject gameObject2 = NGUITools.AddChild(this._slotGrid.gameObject, gameObject);
					GearController<T> gearController = gameObject2.GetComponent(typeof(GearController<T>)) as GearController<T>;
					gearController.SetGearInstance(this.MainDisplayMode, <UpdateInventory>c__AnonStorey.gearInventory[j].Item1);
					if (gearController.shouldStackItems)
					{
						gearController.SetStackedNumber(<UpdateInventory>c__AnonStorey.gearInventory[j].Item2);
					}
					this.OnCreatedGearController(gearController);
					gearInfo2 = new FusionDragDropInventory<T>.GearInfo
					{
						gearController = gearController,
						transform = gameObject2.transform,
						count = <UpdateInventory>c__AnonStorey.gearInventory[j].Item2
					};
				}
				list[j] = gearInfo2;
			}
			else if (list[j].gearController.shouldStackItems)
			{
				list[j].gearController.SetStackedNumber(list[j].count);
			}
		}
		while (this._infoList.Count > 0)
		{
			this.RemoveAt(0, false);
		}
		this._infoList = list;
		if (gameObject != null)
		{
			Assets.Unload(gameObject);
		}
		this.EndProcessInventory();
	}

	// Token: 0x06004C18 RID: 19480 RVA: 0x00188188 File Offset: 0x00186388
	private void EndProcessInventory()
	{
		this.SortInventory();
		this.UpdateEmptySlots();
		this.UpdateNumLabel();
		if (this.pageIndicator != null)
		{
			this.pageIndicator.SetNumPages(this.MaxPage);
			this.pageIndicator.SetCurrentPage(this.CurrentPage);
		}
		SpringPanel component = this._scrollView.GetComponent<SpringPanel>();
		if (component != null && component.enabled)
		{
			component.target = Vector3.zero;
		}
		else
		{
			this._scrollView.transform.localPosition = Vector3.zero;
		}
	}

	// Token: 0x06004C19 RID: 19481 RVA: 0x00188224 File Offset: 0x00186424
	protected override void OnFilterTypeChanged()
	{
		this.CacheInventory();
		this.CurrentPage = 0;
		base.OnFilterTypeChanged();
	}

	// Token: 0x06004C1A RID: 19482 RVA: 0x0018823C File Offset: 0x0018643C
	protected override void OnSortTypeChanged()
	{
		this.CacheInventory();
		this.CurrentPage = 0;
		if (this.pageIndicator != null)
		{
			this.pageIndicator.SetCurrentPage(this.CurrentPage);
		}
		base.OnSortTypeChanged();
	}

	// Token: 0x06004C1B RID: 19483 RVA: 0x00188280 File Offset: 0x00186480
	public void SelectGear(List<T> gearToSelect)
	{
		foreach (FusionDragDropInventory<T>.GearInfo gearInfo in this._infoList)
		{
			gearInfo.gearController.SetSelected(gearToSelect.Contains(gearInfo.gearController.GearInstance));
		}
	}

	// Token: 0x06004C1C RID: 19484 RVA: 0x001882FC File Offset: 0x001864FC
	public virtual void OnDragDropStart(T gear)
	{
		this.GetSlotGroup().OnDragDropStart(gear);
	}

	// Token: 0x06004C1D RID: 19485 RVA: 0x0018830C File Offset: 0x0018650C
	public virtual void OnDragDropEnd()
	{
		this.GetSlotGroup().OnDragDropEnd();
	}

	// Token: 0x06004C1E RID: 19486 RVA: 0x0018831C File Offset: 0x0018651C
	public void ScrollToGear(GearController<T> gear)
	{
		if (!this._scrollView.enabled)
		{
			return;
		}
		gear.gameObject.SetActive(true);
		UICenterOnChild uicenterOnChild = gear.gameObject.AddComponent<UICenterOnChild>();
		uicenterOnChild.springStrength = 9999f;
		uicenterOnChild.Recenter();
		base.StartCoroutine(this.FixScrollPosition(uicenterOnChild));
	}

	// Token: 0x06004C1F RID: 19487 RVA: 0x00188374 File Offset: 0x00186574
	public IEnumerator FixScrollPosition(UICenterOnChild centerer)
	{
		yield return null;
		this._scrollView.RestrictWithinBounds(true);
		yield return null;
		UnityEngine.Object.Destroy(centerer);
		yield break;
	}

	// Token: 0x06004C20 RID: 19488 RVA: 0x001883A0 File Offset: 0x001865A0
	protected override void SortInventory()
	{
		IComparer<T> comparer = this.GetComparer();
		if (comparer == null || this._infoList == null || this._infoList.Count == 0)
		{
			return;
		}
		this._infoList.Sort((FusionDragDropInventory<T>.GearInfo g1, FusionDragDropInventory<T>.GearInfo g2) => comparer.Compare(g1.gearController.GearInstance, g2.gearController.GearInstance));
		for (int i = 0; i < this._infoList.Count; i++)
		{
			if (this._infoList[i].transform != null)
			{
				this._infoList[i].transform.SetSiblingIndex(i);
			}
		}
		base.RepositionGrid();
	}

	// Token: 0x06004C21 RID: 19489 RVA: 0x00188454 File Offset: 0x00186654
	protected sealed override void UpdateEmptySlots()
	{
		if (this.emptySlotPrefabPath != string.Empty && this.emptySlotPrefabPath != null)
		{
			int currentPageItemsCount = this.GetCurrentPageItemsCount();
			int num = Mathf.Min(this.GetMaxGearAmount() - this.CurrentPage * this.numItemsPerPage, this.numItemsPerPage) - currentPageItemsCount;
			if (!this.ShouldShowEmptySlots)
			{
				num = 0;
			}
			int previousEmptySlotsAmount = this._previousEmptySlotsAmount;
			this._previousEmptySlotsAmount = num;
			int num2 = Mathf.Max(num, previousEmptySlotsAmount);
			int num3 = currentPageItemsCount;
			if (num != previousEmptySlotsAmount)
			{
				GameObject gameObject = Assets.Load<GameObject>(this.emptySlotPrefabPath);
				List<Transform> list = null;
				for (int i = 0; i < num2; i++)
				{
					if (i >= num)
					{
						if (list == null)
						{
							list = this._slotGrid.GetChildList();
						}
						if (num3 + i < list.Count)
						{
							UnityEngine.Object.Destroy(list[num3 + i].gameObject);
						}
					}
					else if (i >= previousEmptySlotsAmount && i < num)
					{
						NGUITools.AddChild(this._slotGrid.gameObject, gameObject);
					}
				}
				Assets.Unload(gameObject);
			}
			base.RepositionGrid();
		}
	}

	// Token: 0x06004C22 RID: 19490 RVA: 0x00188578 File Offset: 0x00186778
	protected override void Awake()
	{
		this.numItemsPerPage = ((!GlobalUIData.Instance.IsWideScreen()) ? this.numItemsPerPage : this.numItemsWideScreen);
		base.Awake();
		FusionDragDropInventory<T>.Dummy();
	}

	// Token: 0x06004C23 RID: 19491 RVA: 0x001885B8 File Offset: 0x001867B8
	protected virtual void SetSlotGroup(SlotGroupController<T> slotGroup)
	{
		this.slotGroup = slotGroup;
	}

	// Token: 0x06004C24 RID: 19492 RVA: 0x001885C4 File Offset: 0x001867C4
	protected GearController<T> FindControllerForGear(T gear)
	{
		if (gear != null)
		{
			for (int i = 0; i < this._infoList.Count; i++)
			{
				T gearInstance = this._infoList[i].gearController.GearInstance;
				if (gearInstance.IsEqual(gear) || (gearInstance.GearModel.GearType == eGearType.Component && gearInstance.GearModel.GetId() == gear.GearModel.GetId()))
				{
					return this._infoList[i].gearController;
				}
			}
		}
		return null;
	}

	// Token: 0x06004C25 RID: 19493 RVA: 0x0018867C File Offset: 0x0018687C
	protected void GoToGearPage(T gear)
	{
		List<Tuple<T, int>> list = this.StackedItemsList();
		int num = list.FindIndex((Tuple<T, int> tup) => tup.Item1.IsEqual(gear) || (tup.Item2 > 1 && tup.Item1.GearModel == gear.GearModel));
		if (num >= 0)
		{
			this.GoToPage(num / this.numItemsPerPage);
		}
	}

	// Token: 0x06004C26 RID: 19494 RVA: 0x001886C8 File Offset: 0x001868C8
	protected virtual void OnCreatedGearController(GearController<T> controller)
	{
	}

	// Token: 0x06004C27 RID: 19495 RVA: 0x001886CC File Offset: 0x001868CC
	private void InsertAt(int index, FusionDragDropInventory<T>.GearInfo info, bool refreshGrid)
	{
		if (info.transform != null)
		{
			if (index > this._infoList.Count)
			{
				DebugSystem.LogError("Error: Trying to add a spirit to an inventory list that is too short.");
				index = this._infoList.Count;
			}
			this._infoList.Insert(index, info);
			info.transform.SetSiblingIndex(index);
		}
		if (refreshGrid)
		{
			base.RepositionGrid();
		}
	}

	// Token: 0x06004C28 RID: 19496 RVA: 0x00188738 File Offset: 0x00186938
	private void RemoveAt(int index, bool refreshGrid)
	{
		FusionDragDropInventory<T>.GearInfo gearInfo = this._infoList[index];
		this._infoList.RemoveAt(index);
		if (gearInfo.transform != null)
		{
			UnityEngine.Object.Destroy(gearInfo.transform.gameObject);
		}
		if (refreshGrid)
		{
			base.RepositionGrid();
		}
	}

	// Token: 0x06004C29 RID: 19497 RVA: 0x0018878C File Offset: 0x0018698C
	protected override int GetCostToAddSlots()
	{
		if (typeof(T) == typeof(SpiritInstance))
		{
			return GlobalBalanceData.Instance.spiritSlotCost;
		}
		if (typeof(T) == typeof(ItemInstance))
		{
			return Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.addInventorySlotsCost;
		}
		return 0;
	}

	// Token: 0x06004C2A RID: 19498 RVA: 0x001887EC File Offset: 0x001869EC
	protected override int GetNumberOfSlotsAddedPerPurchase()
	{
		if (typeof(T) == typeof(SpiritInstance))
		{
			return GlobalBalanceData.Instance.spiritSlotsPerPurchase;
		}
		if (typeof(T) == typeof(ItemInstance))
		{
			return Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.numberOfSlotsPerPurchase;
		}
		return 0;
	}

	// Token: 0x06004C2B RID: 19499 RVA: 0x0018884C File Offset: 0x00186A4C
	protected List<T> GetSortedGearInventory(bool forceRecalculate = false)
	{
		List<T> filteredGearInventory = this.GetFilteredGearInventory(forceRecalculate);
		if (forceRecalculate)
		{
			filteredGearInventory.Sort(this.GetComparer());
		}
		return filteredGearInventory;
	}

	// Token: 0x06004C2C RID: 19500 RVA: 0x00188874 File Offset: 0x00186A74
	protected List<T> GetFilteredGearInventory(bool forceRecalculate = false)
	{
		if (this._cachedInventory == null || forceRecalculate)
		{
			uint filter = this.FilterType;
			System.Predicate<T> filterPredicate = this.GetFilterPredicate();
			if (base.DoesFilterMatch(FusionDragDropInventory.eGlobalFilters.DoublesOnlyFilter))
			{
				Dictionary<int, T> singles = new Dictionary<int, T>();
				List<T> doubles = new List<T>();
				this.GetGearInventory().ForEach(delegate(T t)
				{
					if (!t.GearModel.MatchesFilter(filter) || !filterPredicate(t))
					{
						return;
					}
					int id = t.GearModel.GetId();
					if (singles.ContainsKey(id))
					{
						if (GearUtils.GetLevel(singles[id]) >= GearUtils.GetLevel(t))
						{
							if (t.MatchesFilter(filter, false))
							{
								doubles.Add(t);
							}
						}
						else
						{
							T t2 = singles[id];
							if (t2.MatchesFilter(filter, false))
							{
								doubles.Add(singles[id]);
							}
							singles[id] = t;
						}
					}
					else
					{
						singles.Add(id, t);
					}
				});
				this._cachedInventory = doubles;
			}
			else
			{
				this._cachedInventory = this.GetGearInventory().FindAll((T t) => t.MatchesFilter(filter, true) && filterPredicate(t));
			}
		}
		return this._cachedInventory;
	}

	// Token: 0x06004C2D RID: 19501 RVA: 0x00188934 File Offset: 0x00186B34
	private List<Tuple<T, int>> GetCurrentPageItems(bool filtered)
	{
		List<T> list;
		if (filtered)
		{
			list = this.GetSortedGearInventory(false);
		}
		else
		{
			list = this.GetGearInventory();
			list.Sort(this.GetComparer());
		}
		List<Tuple<T, int>> list2 = this.GroupSortedItems(list);
		if (this.numItemsPerPage == 0)
		{
			return list2;
		}
		int count = list2.Count;
		if (this.numItemsPerPage * this.CurrentPage < count)
		{
			return list2.GetRange(this.numItemsPerPage * this.CurrentPage, Mathf.Min(this.numItemsPerPage, count - this.numItemsPerPage * this.CurrentPage));
		}
		return new List<Tuple<T, int>>();
	}

	// Token: 0x06004C2E RID: 19502 RVA: 0x001889CC File Offset: 0x00186BCC
	private int GetCurrentPageItemsCount()
	{
		return this.GetCurrentPageItems(true).Count;
	}

	// Token: 0x06004C2F RID: 19503 RVA: 0x001889DC File Offset: 0x00186BDC
	protected List<Tuple<T, int>> StackedItemsList()
	{
		List<T> sortedGearInventory = this.GetSortedGearInventory(true);
		return this.GroupSortedItems(sortedGearInventory);
	}

	// Token: 0x06004C30 RID: 19504 RVA: 0x001889F8 File Offset: 0x00186BF8
	private List<Tuple<T, int>> GroupSortedItems(List<T> sortedItems)
	{
		List<Tuple<T, int>> list = new List<Tuple<T, int>>();
		if (sortedItems.Count <= 0)
		{
			return list;
		}
		list.Add(new Tuple<T, int>(sortedItems[0], 1));
		int i = 1;
		while (i < sortedItems.Count)
		{
			T t = sortedItems[i];
			if (t.GearModel.GearType != eGearType.Component)
			{
				goto IL_E5;
			}
			T t2 = sortedItems[i];
			if (t2.GearModel.GetId() != list[list.Count - 1].Item1.GearModel.GetId())
			{
				goto IL_E5;
			}
			list[list.Count - 1].Item2++;
			T t3 = sortedItems[i];
			if (t3.IsNew)
			{
				list[list.Count - 1].Item1 = sortedItems[i];
			}
			IL_F8:
			i++;
			continue;
			IL_E5:
			list.Add(new Tuple<T, int>(sortedItems[i], 1));
			goto IL_F8;
		}
		return list;
	}

	// Token: 0x06004C31 RID: 19505 RVA: 0x00188B10 File Offset: 0x00186D10
	public int GetItemCount(ItemInstance itemInstance)
	{
		if (itemInstance != null)
		{
			for (int i = 0; i < this._infoList.Count; i++)
			{
				T gearInstance = this._infoList[i].gearController.GearInstance;
				if (gearInstance.GearModel.GetId() == itemInstance.GearModel.GetId())
				{
					return this._infoList[i].count;
				}
			}
		}
		return -1;
	}

	// Token: 0x040050EA RID: 20714
	public UIButton addSlotBtn;

	// Token: 0x040050EB RID: 20715
	public InventoryCapacityUI inventoryCapacity;

	// Token: 0x040050EC RID: 20716
	public UILabel _inventoryNumLabel;

	// Token: 0x040050ED RID: 20717
	public string emptySlotPrefabPath;

	// Token: 0x040050EE RID: 20718
	public string inventoryItemPrefabPath;

	// Token: 0x040050EF RID: 20719
	public int numItemsPerPage = 25;

	// Token: 0x040050F0 RID: 20720
	public int numItemsWideScreen = 20;

	// Token: 0x040050F1 RID: 20721
	public PaginationIndicator pageIndicator;

	// Token: 0x040050F2 RID: 20722
	[Tutorial("CrewMembers", "SelectCrewMemberFromGearInfo", "EditCrewMember", true, -1, null)]
	[Tutorial("Items", "SelectItemFromGearInfo", "EditItem", true, -1, null)]
	[Tutorial("Abilities", "SelectAbilityFromGearInfo", "EditAbility", true, -1, "IconSlot/Icon_AbilityAsync")]
	protected List<FusionDragDropInventory<T>.GearInfo> _infoList = new List<FusionDragDropInventory<T>.GearInfo>();

	// Token: 0x040050F3 RID: 20723
	private int _previousEmptySlotsAmount;

	// Token: 0x040050F4 RID: 20724
	private bool _inventoryInitialized;

	// Token: 0x040050F5 RID: 20725
	private List<T> _cachedInventory;

	// Token: 0x020009C9 RID: 2505
	public class GearInfo
	{
		// Token: 0x040050F8 RID: 20728
		public GearController<T> gearController;

		// Token: 0x040050F9 RID: 20729
		public Transform transform;

		// Token: 0x040050FA RID: 20730
		public int count;
	}
}
