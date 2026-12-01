using System;
using UnityEngine;

// Token: 0x020009E0 RID: 2528
public class UIItemSellStackedModelWindow : UIModalWindow
{
	// Token: 0x06004D00 RID: 19712 RVA: 0x0018C0C4 File Offset: 0x0018A2C4
	public override void SetModel(UIModalModel model)
	{
		this._sellStackedmodel = (model as UIItemSellStackedModalModel);
		base.SetModel(model);
		this._itemController = InventoryItemController.Create(this.iconTarget);
		this._itemController.SetGearInstance(eGearDisplayMode.SellGearScreen, this._sellStackedmodel.itemInstance);
		this._itemController.HideNewBanner();
		this._maxNumber = this._sellStackedmodel.itemCount;
		this._selectedNumber = this._sellStackedmodel.selectedItemNumber;
		this._itemController.SetStackedNumber(this._maxNumber);
		this.UpdateNumbers();
		this.selectedNumberSlider.value = this.SetSliderValue(this._selectedNumber);
		this.selectedNumberSlider.numberOfSteps = this._maxNumber + 1;
	}

	// Token: 0x06004D01 RID: 19713 RVA: 0x0018C17C File Offset: 0x0018A37C
	public void UpdateUI()
	{
		InventorySellSalvage.eInventoryManagement currentMode = this.inventoryManagementController.CurrentMode;
		if (currentMode != InventorySellSalvage.eInventoryManagement.SellItem)
		{
			if (currentMode == InventorySellSalvage.eInventoryManagement.SalvageItem)
			{
				this.creditsSprite.gameObject.SetActive(false);
				this.creditsLabel.gameObject.SetActive(false);
			}
		}
		else
		{
			this.creditsSprite.gameObject.SetActive(true);
			this.creditsLabel.gameObject.SetActive(true);
		}
	}

	// Token: 0x06004D02 RID: 19714 RVA: 0x0018C1FC File Offset: 0x0018A3FC
	public void OnAddBtnClick()
	{
		this._selectedNumber++;
		this._selectedNumber = Mathf.Min(this._selectedNumber, this._maxNumber);
		this.UpdateNumbers();
	}

	// Token: 0x06004D03 RID: 19715 RVA: 0x0018C22C File Offset: 0x0018A42C
	public void OnSubstractBtnClick()
	{
		this._selectedNumber--;
		this._selectedNumber = Mathf.Max(this._selectedNumber, 0);
		this.UpdateNumbers();
	}

	// Token: 0x06004D04 RID: 19716 RVA: 0x0018C260 File Offset: 0x0018A460
	private void UpdateNumbers()
	{
		this.subtractNumBtn.isEnabled = (this._selectedNumber > 0);
		this.addNumBtn.isEnabled = (this._selectedNumber < this._maxNumber);
		this.amountSelectedLabel.LiteralText = string.Format("{0}/{1}", this._selectedNumber.ToString(), this._maxNumber.ToString());
		this.creditsLabel.LiteralText = (this._sellStackedmodel.itemInstance.SellValue * this._selectedNumber).ToString();
		this.selectedNumberSlider.value = this.SetSliderValue(this._selectedNumber);
	}

	// Token: 0x06004D05 RID: 19717 RVA: 0x0018C308 File Offset: 0x0018A508
	public void CloseStackedItemWindow()
	{
		base.Close();
	}

	// Token: 0x06004D06 RID: 19718 RVA: 0x0018C310 File Offset: 0x0018A510
	public void OnClickSelectAmount()
	{
		this.inventoryManagementController.SelectStackedItem(this._sellStackedmodel.itemInstance, this._selectedNumber);
		this.CloseStackedItemWindow();
	}

	// Token: 0x06004D07 RID: 19719 RVA: 0x0018C340 File Offset: 0x0018A540
	public void OnClickSelectAll()
	{
		this._selectedNumber = this._maxNumber;
		this.OnClickSelectAmount();
	}

	// Token: 0x06004D08 RID: 19720 RVA: 0x0018C354 File Offset: 0x0018A554
	public void SetSelectedNumber(int value)
	{
		if (value > this._maxNumber)
		{
			return;
		}
		this._selectedNumber = value;
		this.UpdateNumbers();
	}

	// Token: 0x06004D09 RID: 19721 RVA: 0x0018C370 File Offset: 0x0018A570
	public void OnSliderValueChange()
	{
		this._selectedNumber = Mathf.RoundToInt((float)this._maxNumber * this.selectedNumberSlider.value);
		this.UpdateNumbers();
	}

	// Token: 0x06004D0A RID: 19722 RVA: 0x0018C3A4 File Offset: 0x0018A5A4
	private float SetSliderValue(int selectedNumber)
	{
		return (float)selectedNumber / (float)this._maxNumber;
	}

	// Token: 0x04005192 RID: 20882
	public UILabel amountSelectedLabel;

	// Token: 0x04005193 RID: 20883
	public UIButton addNumBtn;

	// Token: 0x04005194 RID: 20884
	public UIButton subtractNumBtn;

	// Token: 0x04005195 RID: 20885
	public UIButton sliderBtn;

	// Token: 0x04005196 RID: 20886
	public GameObject iconTarget;

	// Token: 0x04005197 RID: 20887
	public UILabel creditsLabel;

	// Token: 0x04005198 RID: 20888
	public UISprite creditsSprite;

	// Token: 0x04005199 RID: 20889
	public UISlider selectedNumberSlider;

	// Token: 0x0400519A RID: 20890
	public UILabel sellOrSalvageAllLabel;

	// Token: 0x0400519B RID: 20891
	public UILabel sellOrSalvageLabel;

	// Token: 0x0400519C RID: 20892
	public InventoryUIController inventoryUIController;

	// Token: 0x0400519D RID: 20893
	public InventoryManagementController inventoryManagementController;

	// Token: 0x0400519E RID: 20894
	private UIItemSellStackedModalModel _sellStackedmodel;

	// Token: 0x0400519F RID: 20895
	private InventoryItemController _itemController;

	// Token: 0x040051A0 RID: 20896
	private int _selectedNumber;

	// Token: 0x040051A1 RID: 20897
	private int _maxNumber = 1;
}
