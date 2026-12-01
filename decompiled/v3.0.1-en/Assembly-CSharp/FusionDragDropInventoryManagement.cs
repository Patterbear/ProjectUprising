using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009C7 RID: 2503
public abstract class FusionDragDropInventoryManagement<T> : FusionDragDropInventory<T> where T : GearInstance
{
	// Token: 0x17000C6B RID: 3179
	// (get) Token: 0x06004BE3 RID: 19427 RVA: 0x001870C4 File Offset: 0x001852C4
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000C6C RID: 3180
	// (get) Token: 0x06004BE4 RID: 19428 RVA: 0x001870C8 File Offset: 0x001852C8
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C6D RID: 3181
	// (get) Token: 0x06004BE5 RID: 19429 RVA: 0x001870CC File Offset: 0x001852CC
	protected override eGearDisplayMode MainDisplayMode
	{
		get
		{
			return eGearDisplayMode.SellGearScreen;
		}
	}

	// Token: 0x17000C6E RID: 3182
	// (get) Token: 0x06004BE6 RID: 19430
	protected abstract bool IsCurrentlySelling { get; }

	// Token: 0x17000C6F RID: 3183
	// (get) Token: 0x06004BE7 RID: 19431 RVA: 0x001870D0 File Offset: 0x001852D0
	protected List<T> SelectedGear
	{
		get
		{
			return this._selectedGear;
		}
	}

	// Token: 0x17000C70 RID: 3184
	// (get) Token: 0x06004BE8 RID: 19432
	protected abstract uint[] ExposedFilters { get; }

	// Token: 0x06004BE9 RID: 19433 RVA: 0x001870D8 File Offset: 0x001852D8
	public void FilterButtonPressed(GameObject button)
	{
		uint siblingIndex = (uint)button.transform.GetSiblingIndex();
		uint filter = this.ExposedFilters[(int)((UIntPtr)siblingIndex)];
		if (base.DoesFilterMatch(filter))
		{
			base.RemoveFilter(filter, false);
		}
		else
		{
			base.AddFilter(filter, false);
		}
		this.UpdateToggles();
	}

	// Token: 0x06004BEA RID: 19434 RVA: 0x00187124 File Offset: 0x00185324
	public void ClearFilters()
	{
		uint[] exposedFilters = this.ExposedFilters;
		for (int i = 0; i < exposedFilters.Length; i++)
		{
			base.RemoveFilter(exposedFilters[i], false);
		}
		this.UpdateToggles();
	}

	// Token: 0x06004BEB RID: 19435 RVA: 0x0018715C File Offset: 0x0018535C
	private void UpdateToggles()
	{
		uint[] exposedFilters = this.ExposedFilters;
		for (int i = 0; i < exposedFilters.Length; i++)
		{
			this.filterToggles[i].spriteName = ((!base.DoesFilterMatch(exposedFilters[i])) ? "SWK_BG_SmallCheckBox" : "SWK_BG_SmallCheckBoxSelected");
		}
	}

	// Token: 0x06004BEC RID: 19436 RVA: 0x001871B0 File Offset: 0x001853B0
	public virtual void SelectAllGear()
	{
		if (this.IsCurrentlySelling)
		{
			return;
		}
		this._selectedGear.Clear();
		List<T> sortedGearInventory = base.GetSortedGearInventory(false);
		for (int i = 0; i < sortedGearInventory.Count; i++)
		{
			this._selectedGear.Add(sortedGearInventory[i]);
		}
		for (int j = 0; j < this._infoList.Count; j++)
		{
			this._infoList[j].gearController.SetSelected(true);
		}
		this.UpdateTotalValue();
		this.UpdateClearButton();
	}

	// Token: 0x06004BED RID: 19437 RVA: 0x00187244 File Offset: 0x00185444
	public override void HandleSelect(GearController<T> item)
	{
		if (this.IsCurrentlySelling)
		{
			return;
		}
		if (this._selectedGear.Contains(item.GearInstance))
		{
			this._selectedGear.Remove(item.GearInstance);
			item.SetSelected(false);
			if (item.shouldStackItems)
			{
				ItemInstance itemInstance = item.GearInstance as ItemInstance;
				item.SetStackedNumber(base.GetItemCount(itemInstance));
			}
		}
		else
		{
			this._selectedGear.Add(item.GearInstance);
			item.SetSelected(true);
			if (item.shouldStackItems)
			{
				ItemInstance itemInstance2 = item.GearInstance as ItemInstance;
				if (base.GetItemCount(itemInstance2) > 1)
				{
					item.SetRemainingStackedNumber(0);
				}
			}
		}
		this.UpdateTotalValue();
		this.UpdateClearButton();
	}

	// Token: 0x06004BEE RID: 19438 RVA: 0x00187310 File Offset: 0x00185510
	public void ClearSelectedItems()
	{
		if (this.IsCurrentlySelling)
		{
			return;
		}
		if (this._selectedGear.Count > 0)
		{
			int i;
			for (i = 0; i < this._infoList.Count; i++)
			{
				if (this._infoList[i].gearController != null && this._selectedGear.Find((T match) => match.IsEqual(this._infoList[i].gearController.GearInstance)) != null)
				{
					this._infoList[i].gearController.SetSelected(false);
					T gearInstance = this._infoList[i].gearController.GearInstance;
					if (gearInstance.GearModel.GearType == eGearType.Component)
					{
						ItemInstance itemInstance = this._infoList[i].gearController.GearInstance as ItemInstance;
						this._infoList[i].gearController.SetStackedNumber(base.GetItemCount(itemInstance));
					}
				}
			}
			this._selectedGear.Clear();
			this.UpdateTotalValue();
		}
		else
		{
			this.SelectAllGear();
		}
		this.UpdateClearButton();
	}

	// Token: 0x06004BEF RID: 19439 RVA: 0x00187474 File Offset: 0x00185674
	public void OnSellBtnClick()
	{
		this.EnableButtons(false);
		int minRarityForConfirmation = this.GetMinRarityForConfirmation();
		foreach (T t in this.SelectedGear)
		{
			if (t.RarityValue >= minRarityForConfirmation)
			{
				this._confirmationWindow = InventorySellSalvage.CreateConfirmationModel(this.GetInventoryManagementType(), delegate
				{
					if (this == null)
					{
						return;
					}
					this.SellGear(new Action<bool>(this.OnSellComplete));
				}, delegate
				{
					if (this == null)
					{
						return;
					}
					this.EnableButtons(true);
					this.ClearSelectedItems();
				});
				return;
			}
		}
		this.SellGear(new Action<bool>(this.OnSellComplete));
	}

	// Token: 0x06004BF0 RID: 19440 RVA: 0x00187534 File Offset: 0x00185734
	protected void OnSellComplete(bool success)
	{
		this.EnableButtons(true);
	}

	// Token: 0x06004BF1 RID: 19441 RVA: 0x00187540 File Offset: 0x00185740
	public void OnCancelClick()
	{
		this.ClearSelectedItems();
	}

	// Token: 0x06004BF2 RID: 19442 RVA: 0x00187548 File Offset: 0x00185748
	public override void UpdateInventory()
	{
		base.UpdateInventory();
		int i;
		for (i = 0; i < this._infoList.Count; i++)
		{
			if (this._infoList[i].gearController != null && this._selectedGear.Find((T match) => match.IsEqual(this._infoList[i].gearController.GearInstance)) != null)
			{
				this._infoList[i].gearController.SetSelected(true);
			}
		}
	}

	// Token: 0x06004BF3 RID: 19443
	protected abstract InventorySellSalvage.eInventoryManagement GetInventoryManagementType();

	// Token: 0x06004BF4 RID: 19444
	protected abstract int GetMinRarityForConfirmation();

	// Token: 0x06004BF5 RID: 19445
	protected abstract void SellGear(Action<bool> onComplete);

	// Token: 0x06004BF6 RID: 19446 RVA: 0x001875F8 File Offset: 0x001857F8
	protected override void Start()
	{
		base.Start();
		if (this.filterGrid != null)
		{
			GameObject gameObject = this.filterGrid.transform.GetChild(0).gameObject;
			GameObject gameObject2 = gameObject;
			uint[] exposedFilters = this.ExposedFilters;
			this.filterToggles = new UISprite[exposedFilters.Length];
			for (int i = 0; i < exposedFilters.Length; i++)
			{
				if (i > 0)
				{
					gameObject2 = NGUITools.AddChild(this.filterGrid.gameObject, gameObject);
				}
				gameObject2.GetComponentInChildren<UILabel>().LiteralText = this.FilterToLocalizedString(exposedFilters[i]);
				this.filterToggles[i] = gameObject2.transform.FindChild("Icon_TypeToggle").GetComponent<UISprite>();
				gameObject2.GetComponentInChildren<UIEventTrigger>().onClick[0].parameters[0].obj = gameObject2;
				gameObject2.transform.SetSiblingIndex(i);
			}
		}
		this.UpdateTotalValue();
		this.UpdateClearButton();
		this.UpdateToggles();
	}

	// Token: 0x06004BF7 RID: 19447 RVA: 0x001876E4 File Offset: 0x001858E4
	public void UpdateTotalValue()
	{
		long num = 0L;
		foreach (T t in this._selectedGear)
		{
			num += (long)t.SellValue;
		}
		this.sellValueLabel.LiteralText = num.ToString();
		this.UpdateSellButton();
	}

	// Token: 0x06004BF8 RID: 19448 RVA: 0x00187770 File Offset: 0x00185970
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (this._confirmationWindow != null)
		{
			this._confirmationWindow.Close();
			this._confirmationWindow = null;
		}
	}

	// Token: 0x06004BF9 RID: 19449 RVA: 0x0018779C File Offset: 0x0018599C
	protected virtual void EnableButtons(bool enabled)
	{
	}

	// Token: 0x06004BFA RID: 19450 RVA: 0x001877A0 File Offset: 0x001859A0
	private string FilterToLocalizedString(uint filter)
	{
		switch (filter)
		{
		case 2U:
			return GlobalStringData.GetLocalizedString("ID_UI_MATERIALS_FILTER", true);
		default:
			if (filter == 1048576U)
			{
				return GlobalStringData.GetLocalizedString("ID_UI_NEW_FILTER", true);
			}
			if (filter == 2097152U)
			{
				return GlobalStringData.GetLocalizedString("ID_UI_DOUBLES_FILTER", true);
			}
			if (filter == 29360128U)
			{
				return string.Format(GlobalStringData.GetLocalizedString("ID_UI_RARITY_FILTER", true), 5, 7);
			}
			if (filter == 100663296U)
			{
				return string.Format(GlobalStringData.GetLocalizedString("ID_UI_RARITY_FILTER", true), 3, 4);
			}
			if (filter == 402653184U)
			{
				return string.Format(GlobalStringData.GetLocalizedString("ID_UI_RARITY_FILTER", true), 1, 2);
			}
			if (filter != 536870912U)
			{
				return string.Empty;
			}
			return GlobalStringData.GetLocalizedString("ID_UI_ARMORYCOMPLETE_FILTER", true);
		case 4U:
			return GlobalStringData.GetLocalizedString("ID_UI_CRYSTAL_FILTER", true);
		}
	}

	// Token: 0x06004BFB RID: 19451 RVA: 0x001878A4 File Offset: 0x00185AA4
	public void UpdateButtons()
	{
		this.UpdateSellButton();
		this.UpdateClearButton();
	}

	// Token: 0x06004BFC RID: 19452 RVA: 0x001878B4 File Offset: 0x00185AB4
	private void UpdateSellButton()
	{
		UIButton uibutton = (!(this.sellBtn == null)) ? this.sellBtn.GetComponent<UIButton>() : null;
		if (uibutton != null)
		{
			uibutton.isEnabled = (this.SelectedGear.Count > 0);
		}
	}

	// Token: 0x06004BFD RID: 19453 RVA: 0x00187904 File Offset: 0x00185B04
	private void UpdateClearButton()
	{
		bool flag = this._selectedGear.Count > 0;
		this.clearButton.defaultColor = ((!flag) ? GlobalUIData.Instance.blueButtonColor : GlobalUIData.Instance.redButtonColor);
		this.clearButton.pressed = ((!flag) ? GlobalUIData.Instance.blueButtonColor : GlobalUIData.Instance.redButtonColor);
		this.clearButton.hover = ((!flag) ? GlobalUIData.Instance.blueButtonColor : GlobalUIData.Instance.redButtonColor);
		UILabel componentInChildren = this.clearButton.GetComponentInChildren<UILabel>();
		componentInChildren.color = ((!flag) ? GlobalUIData.Instance.blueButtonTextColor : GlobalUIData.Instance.redButtonTextColor);
		componentInChildren.text = ((!flag) ? "ID_UIPREFAB_Select_All" : "ID_UIPREFAB_Clear");
		this.clearButton.UpdateColor(true);
	}

	// Token: 0x040050E3 RID: 20707
	public UILabel sellValueLabel;

	// Token: 0x040050E4 RID: 20708
	public GameObject sellBtn;

	// Token: 0x040050E5 RID: 20709
	public UIButton clearButton;

	// Token: 0x040050E6 RID: 20710
	public UIGrid filterGrid;

	// Token: 0x040050E7 RID: 20711
	private List<T> _selectedGear = new List<T>();

	// Token: 0x040050E8 RID: 20712
	private UISprite[] filterToggles;

	// Token: 0x040050E9 RID: 20713
	protected UIModalWindow _confirmationWindow;
}
