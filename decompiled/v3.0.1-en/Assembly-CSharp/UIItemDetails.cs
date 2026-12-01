using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200076E RID: 1902
[Tutorial("Item Details", null, null, false, -1, null)]
public class UIItemDetails : UIInventoryLeftPanel
{
	// Token: 0x1700077D RID: 1917
	// (get) Token: 0x060037B5 RID: 14261 RVA: 0x00139E88 File Offset: 0x00138088
	public bool IsInputBlockerUp
	{
		get
		{
			return this.powerUpPanel.inputBlocker.activeInHierarchy;
		}
	}

	// Token: 0x060037B6 RID: 14262 RVA: 0x00139E9C File Offset: 0x0013809C
	protected override void Awake()
	{
		base.Awake();
	}

	// Token: 0x060037B7 RID: 14263 RVA: 0x00139EA4 File Offset: 0x001380A4
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Assets.Unload(this._highlightVfxResource);
		if (this._scene != null)
		{
			this._scene.Destroy();
		}
		if (this._nextUpgrade != null)
		{
			UINextUpgrade nextUpgrade = this._nextUpgrade;
			nextUpgrade.onUpgrading = (System.Action<GearInstance>)Delegate.Remove(nextUpgrade.onUpgrading, new System.Action<GearInstance>(this.OnEvoingItem));
			UINextUpgrade nextUpgrade2 = this._nextUpgrade;
			nextUpgrade2.onUpgraded = (System.Action<bool, GearInstance>)Delegate.Remove(nextUpgrade2.onUpgraded, new System.Action<bool, GearInstance>(this.OnItemEvo));
		}
	}

	// Token: 0x060037B8 RID: 14264 RVA: 0x00139F40 File Offset: 0x00138140
	protected override void OnDisable()
	{
		base.OnDisable();
		if (this._scene != null)
		{
			this._scene.Hide();
		}
	}

	// Token: 0x060037B9 RID: 14265 RVA: 0x00139F70 File Offset: 0x00138170
	public override void RefreshItemDisplay()
	{
		base.RefreshItemDisplay();
		this.xpBar.SetItem(this._selectedItem);
		if (this._selectedItem.Model.IsEquipment)
		{
			NGUITools.SetActive(this.maxedLevelDisplay, this._selectedItem.PowerUpLevel >= this._selectedItem.Model.maxPowerUpLevel);
			NGUITools.SetActive(this.nonMaxedLevelDisplay, this._selectedItem.PowerUpLevel < this._selectedItem.Model.maxPowerUpLevel);
		}
		else
		{
			NGUITools.SetActive(this.maxedLevelDisplay, false);
			NGUITools.SetActive(this.nonMaxedLevelDisplay, false);
		}
		ItemInventoryComponent component = PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
		this._currentEquipped = component.GetItem(this._selectedItem.Model.slot);
		string text = (this._selectedItem.PowerUpLevel >= this._selectedItem.Model.maxPowerUpLevel) ? "ID_UI_EVOLVE" : "ID_UI_LEVELUP";
		this.powerUpOrEvolveScreenButtonLabel.text = text;
		this.UpdateEquipButton();
		bool flag = false;
		if (NGUITools.GetActive(this.powerUpPanel.gameObject))
		{
			this.powerUpPanel.RefreshItemDisplay();
			flag = true;
		}
		if (this._nextUpgrade != null)
		{
			UINextUpgrade nextUpgrade = this._nextUpgrade;
			nextUpgrade.onUpgrading = (System.Action<GearInstance>)Delegate.Remove(nextUpgrade.onUpgrading, new System.Action<GearInstance>(this.OnEvoingItem));
			UINextUpgrade nextUpgrade2 = this._nextUpgrade;
			nextUpgrade2.onUpgraded = (System.Action<bool, GearInstance>)Delegate.Remove(nextUpgrade2.onUpgraded, new System.Action<bool, GearInstance>(this.OnItemEvo));
		}
		if (this._selectedItem.Model.IsComponent)
		{
			if (this._scene == null)
			{
				this._scene = UIScene.LoadScene(false);
			}
			else
			{
				this._scene.gameObject.SetActive(true);
				this._scene.Show();
			}
			this._scene.PlaceBehindNewUI();
			this._scene.InitializeItemDisplay(new List<ItemModel>
			{
				this._selectedItem.Model
			});
			if (!this._selectedItem.Model.IsFragment)
			{
				this._scene.Setup(GlobalUIData.Instance.inventoryCrystalSettings);
			}
			this._scene.SetLocator(this.locatorWidget);
			this.rotater.enabled = true;
			this.rotater.scene = this._scene;
			NGUITools.SetActive(this.rotater.gameObject, true);
			this.componentStats.SetItem(this._selectedItem, true, this._currentEquipped);
			this.itemStats.gameObject.SetActive(false);
			this.componentStats.gameObject.SetActive(true);
			this._nextUpgrade = this.componentStats.nextUpgrade;
			if (this.componentPowerUpOrEvolveButton != null)
			{
				this.componentPowerUpOrEvolveButton.isEnabled = (this._selectedItem.Model.maxPowerUpLevel > this._selectedItem.PowerUpLevel || this._selectedItem.Model.evolutionResult != null);
			}
		}
		else
		{
			this.itemStats.SetItem(this._selectedItem, true, this._currentEquipped);
			this.itemStats.gameObject.SetActive(!flag);
			if (this.componentStats != null)
			{
				this.componentStats.gameObject.SetActive(false);
			}
			this._nextUpgrade = this.itemStats.nextUpgrade;
			this.powerUpOrEvolveButton.isEnabled = (!GameStateManager.Instance.IsInHostileDungeon && (this._selectedItem.Model.maxPowerUpLevel > this._selectedItem.PowerUpLevel || this._selectedItem.Model.evolutionResult != null));
		}
		UINextUpgrade nextUpgrade3 = this._nextUpgrade;
		nextUpgrade3.onUpgraded = (System.Action<bool, GearInstance>)Delegate.Combine(nextUpgrade3.onUpgraded, new System.Action<bool, GearInstance>(this.OnItemEvo));
		UINextUpgrade nextUpgrade4 = this._nextUpgrade;
		nextUpgrade4.onUpgrading = (System.Action<GearInstance>)Delegate.Combine(nextUpgrade4.onUpgrading, new System.Action<GearInstance>(this.OnEvoingItem));
		if (this._nextUpgrade.MeetsRequirements)
		{
			this.AddHighlight();
		}
		else if (!this._nextUpgrade.MeetsRequirements)
		{
			this.RemoveHighlight();
		}
	}

	// Token: 0x060037BA RID: 14266 RVA: 0x0013A3C8 File Offset: 0x001385C8
	public void EquipButtonClicked()
	{
		if (this._selectedItem.IsEqual(this._currentEquipped))
		{
			this._invUIController.UnequipItem(this._selectedItem);
		}
		else
		{
			this._invUIController.EquipItem(this._selectedItem);
		}
		this.UpdateEquipButton();
	}

	// Token: 0x060037BB RID: 14267 RVA: 0x0013A418 File Offset: 0x00138618
	public void PowerUpOrEvoButtonClicked()
	{
		string text = this._selectedItem.IsMaxLevel ? "ID_UI_EVOLVE" : "ID_UI_LEVELUP";
		this.powerUpOrEvolveActionButtonLabel.text = text;
		if (!this._selectedItem.IsMaxLevel)
		{
			this._invUIController.ShowLeftPanel(InventoryUIController.eLeftPanel.PowerUp);
			this.powerUpPanel.SetItem(this._invUIController, this._selectedItem, true);
		}
		else
		{
			this._nextUpgrade.ShowUpgrade();
		}
	}

	// Token: 0x060037BC RID: 14268 RVA: 0x0013A498 File Offset: 0x00138698
	protected void OnEvoingItem(GearInstance gear)
	{
		if (this._scene != null)
		{
			this._scene.Hide();
		}
	}

	// Token: 0x060037BD RID: 14269 RVA: 0x0013A4B8 File Offset: 0x001386B8
	protected void OnItemEvo(bool success, GearInstance gear)
	{
		if (this._scene != null)
		{
			this._scene.Show();
		}
		this._invUIController.ForceUpdateInventory();
		ItemInstance itemInstance = gear as ItemInstance;
		if (itemInstance.IsEquippedInCurrentSet)
		{
			this._invUIController.ShowLeftPanel(InventoryUIController.eLeftPanel.Equip);
			InventoryCharacterContainer.Instance.InventoryPlayerController.PlayEquipAnimation(itemInstance.Model.itemArt.slot);
		}
		else if (this._selectedItem != null && this._selectedItem.isFragment())
		{
			this._invUIController.SelectItem(null);
		}
		else
		{
			this._invUIController.SelectItem(itemInstance);
		}
	}

	// Token: 0x060037BE RID: 14270 RVA: 0x0013A568 File Offset: 0x00138768
	public void SetLeftPanel(InventoryUIController.eLeftPanel panel)
	{
		NGUITools.SetActive(this.itemStats.gameObject, panel == InventoryUIController.eLeftPanel.ItemDetails);
		NGUITools.SetActive(this.powerUpPanel.gameObject, panel == InventoryUIController.eLeftPanel.PowerUp);
		NGUITools.SetActive(this.costButton.gameObject, panel != InventoryUIController.eLeftPanel.ItemDetails);
		if (panel != InventoryUIController.eLeftPanel.ItemDetails && this._scene != null)
		{
			this._scene.gameObject.SetActive(false);
		}
	}

	// Token: 0x060037BF RID: 14271 RVA: 0x0013A5E0 File Offset: 0x001387E0
	private void UpdateEquipButton()
	{
		if (this._selectedItem == null || this._selectedItem.isComponent())
		{
			return;
		}
		ItemInventoryComponent component = PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
		this._currentEquipped = component.GetItem(this._selectedItem.Model.slot);
		if (this._selectedItem.IsEqual(this._currentEquipped))
		{
			this.equipButton.isEnabled = true;
			this.equipButton.defaultColor = GlobalUIData.Instance.redButtonColor;
			this.equipButton.pressed = GlobalUIData.Instance.redButtonTextColor;
			this.equipButton.hover = GlobalUIData.Instance.redButtonTextColor;
			this.equipButtonLabel.color = GlobalUIData.Instance.redButtonTextColor;
			this.equipButtonLabel.text = "ID_UI_UNEQUIP";
		}
		else
		{
			this.equipButton.isEnabled = this._selectedItem.Equippable;
			this.equipButton.defaultColor = GlobalUIData.Instance.blueButtonColor;
			this.equipButton.pressed = GlobalUIData.Instance.blueButtonTextColor;
			this.equipButton.hover = GlobalUIData.Instance.blueButtonTextColor;
			this.equipButtonLabel.color = GlobalUIData.Instance.blueButtonTextColor;
			this.equipButtonLabel.text = "ID_UIPREFAB_Equip";
		}
	}

	// Token: 0x060037C0 RID: 14272 RVA: 0x0013A738 File Offset: 0x00138938
	private void AddHighlight()
	{
		if (this.highlightVfx != null)
		{
			return;
		}
		if (this._highlightVfxResource == null)
		{
			this._highlightVfxResource = Assets.Load<GameObject>("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_ButtonSquare_blue");
		}
		UIButton uibutton = (!this._selectedItem.isComponent()) ? this.powerUpOrEvolveButton : this.componentPowerUpOrEvolveButton;
		this.highlightVfx = (UnityEngine.Object.Instantiate(this._highlightVfxResource, uibutton.transform.position, uibutton.transform.rotation) as GameObject);
		this.highlightVfx.transform.parent = uibutton.transform;
	}

	// Token: 0x060037C1 RID: 14273 RVA: 0x0013A7DC File Offset: 0x001389DC
	private void RemoveHighlight()
	{
		if (this.highlightVfx == null)
		{
			return;
		}
		UnityEngine.Object.Destroy(this.highlightVfx);
	}

	// Token: 0x060037C2 RID: 14274 RVA: 0x0013A7FC File Offset: 0x001389FC
	public void UpdateComponentTotalOwned(bool showUI, int count = 0)
	{
		if (this.totalOwnedLabel != null && this.totalOwnedSprite != null)
		{
			NGUITools.SetActive(this.totalOwnedLabel.gameObject, showUI);
			NGUITools.SetActive(this.totalOwnedSprite.gameObject, showUI);
			if (showUI)
			{
				this.totalOwnedLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_TOTAL_OWNED", true), count);
			}
		}
	}

	// Token: 0x04004075 RID: 16501
	public GameObject maxedLevelDisplay;

	// Token: 0x04004076 RID: 16502
	public GameObject nonMaxedLevelDisplay;

	// Token: 0x04004077 RID: 16503
	public UIItemXPBar xpBar;

	// Token: 0x04004078 RID: 16504
	public UIItemStats itemStats;

	// Token: 0x04004079 RID: 16505
	public UIItemStats componentStats;

	// Token: 0x0400407A RID: 16506
	public UIItemLevelUp powerUpPanel;

	// Token: 0x0400407B RID: 16507
	public RotateCharacter rotater;

	// Token: 0x0400407C RID: 16508
	public UIWidget locatorWidget;

	// Token: 0x0400407D RID: 16509
	[Tutorial("Equip Button", null, null, true, -1, null)]
	public UIButton equipButton;

	// Token: 0x0400407E RID: 16510
	public UISprite equipButtonSprite;

	// Token: 0x0400407F RID: 16511
	public UILabel equipButtonLabel;

	// Token: 0x04004080 RID: 16512
	[Tutorial("Power Up Or Evolve", null, null, true, -1, null)]
	public UIButton powerUpOrEvolveButton;

	// Token: 0x04004081 RID: 16513
	public UIButton componentPowerUpOrEvolveButton;

	// Token: 0x04004082 RID: 16514
	public UILabel powerUpOrEvolveScreenButtonLabel;

	// Token: 0x04004083 RID: 16515
	public UILabel powerUpOrEvolveActionButtonLabel;

	// Token: 0x04004084 RID: 16516
	public UIButton costButton;

	// Token: 0x04004085 RID: 16517
	public UISprite totalOwnedSprite;

	// Token: 0x04004086 RID: 16518
	public UILabel totalOwnedLabel;

	// Token: 0x04004087 RID: 16519
	private ItemInstance _currentEquipped;

	// Token: 0x04004088 RID: 16520
	private UIScene _scene;

	// Token: 0x04004089 RID: 16521
	private GameObject _highlightVfxResource;

	// Token: 0x0400408A RID: 16522
	private GameObject highlightVfx;

	// Token: 0x0400408B RID: 16523
	private UINextUpgrade _nextUpgrade;
}
