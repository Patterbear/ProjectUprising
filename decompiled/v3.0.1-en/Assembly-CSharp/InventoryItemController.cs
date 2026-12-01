using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200075E RID: 1886
public class InventoryItemController : GearController<ItemInstance>
{
	// Token: 0x0600371C RID: 14108 RVA: 0x001368D4 File Offset: 0x00134AD4
	public StackedDisplay GetStackedDisplay()
	{
		this.TryCreateStackedDisplay();
		return this._stackedDisplay;
	}

	// Token: 0x17000771 RID: 1905
	// (get) Token: 0x0600371D RID: 14109 RVA: 0x001368E4 File Offset: 0x00134AE4
	public override bool shouldStackItems
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000772 RID: 1906
	// (get) Token: 0x0600371E RID: 14110 RVA: 0x001368E8 File Offset: 0x00134AE8
	public override bool IsDraggable
	{
		get
		{
			return base.DisplayMode == eGearDisplayMode.DragDrop || (base.DisplayMode == eGearDisplayMode.PowerUpSpiritsScreen && (base.ParentInventory as InventoryUIController).SelectedItem != base.GearInstance) || base.DisplayMode == eGearDisplayMode.EquipGearScreen || (base.DisplayMode == eGearDisplayMode.InventoryListScreen && !base.GearInstance.IsEquippedInCurrentSet);
		}
	}

	// Token: 0x17000773 RID: 1907
	// (get) Token: 0x0600371F RID: 14111 RVA: 0x00136954 File Offset: 0x00134B54
	public override bool IsEquipped
	{
		get
		{
			return base.DisplayMode == eGearDisplayMode.InventoryListScreen && base.GearInstance.IsEquippedInAnySet;
		}
	}

	// Token: 0x17000774 RID: 1908
	// (get) Token: 0x06003720 RID: 14112 RVA: 0x00136970 File Offset: 0x00134B70
	public override bool IsGreyedOut
	{
		get
		{
			return base.DisplayMode == eGearDisplayMode.InventoryListScreen && base.GearInstance.IsEquippedInAnySet;
		}
	}

	// Token: 0x17000775 RID: 1909
	// (get) Token: 0x06003721 RID: 14113 RVA: 0x0013698C File Offset: 0x00134B8C
	public override bool IsBlocked
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000776 RID: 1910
	// (get) Token: 0x06003722 RID: 14114 RVA: 0x00136990 File Offset: 0x00134B90
	public override bool IsHighlighted
	{
		get
		{
			return base.IsHighlighted || this._isHighlighted;
		}
	}

	// Token: 0x17000777 RID: 1911
	// (get) Token: 0x06003723 RID: 14115 RVA: 0x001369A8 File Offset: 0x00134BA8
	protected override GearModel Model
	{
		get
		{
			return (base.GearInstance != null) ? base.GearInstance.Model : null;
		}
	}

	// Token: 0x06003724 RID: 14116 RVA: 0x001369C8 File Offset: 0x00134BC8
	public static InventoryItemController Create(GameObject parent)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_InventoryItem_Container");
		GameObject gameObject2 = NGUITools.AddChild(parent, gameObject);
		NGUITools.SetLayer(gameObject2, parent.layer);
		Assets.Unload(gameObject);
		return gameObject2.GetComponent<InventoryItemController>();
	}

	// Token: 0x06003725 RID: 14117 RVA: 0x00136A04 File Offset: 0x00134C04
	public void Highlight(bool isHighlighted)
	{
		this._isHighlighted = isHighlighted;
		base.UpdateIconStatus();
	}

	// Token: 0x06003726 RID: 14118 RVA: 0x00136A14 File Offset: 0x00134C14
	protected override void SetEquippedStatus(bool equipped)
	{
		base.SetEquippedStatus(equipped);
		if (base.GearInstance != null && equipped && this._equippedIcon != null)
		{
			UISprite componentInChildren = this._equippedIcon.GetComponentInChildren<UISprite>();
			if (componentInChildren != null)
			{
				componentInChildren.color = ((!base.GearInstance.IsEquippedInCurrentSet) ? GlobalUIData.Instance.blueButtonColor : Color.white);
			}
		}
	}

	// Token: 0x06003727 RID: 14119 RVA: 0x00136A8C File Offset: 0x00134C8C
	protected override void Awake()
	{
		base.Awake();
		if (base.Character != null)
		{
			base.Character.EquipmentRecord.ItemSetChangedEvent += this.OnItemSetChanged;
		}
		this._itemInventoryComponent.ItemActivatedEvent += this.OnItemChange;
		this._itemInventoryComponent.ItemDeactivatedEvent += this.OnItemChange;
	}

	// Token: 0x06003728 RID: 14120 RVA: 0x00136AF4 File Offset: 0x00134CF4
	protected override void SetGearIcon()
	{
		this.gearIcon.SetInstance(base.GearInstance, base.Character.GeneralRecord.gender, 1);
	}

	// Token: 0x06003729 RID: 14121 RVA: 0x00136B24 File Offset: 0x00134D24
	protected void OnDestroy()
	{
		if (this._newBannerPrefab != null)
		{
			Assets.Unload(this._newBannerPrefab);
		}
		if (base.Character != null)
		{
			base.Character.EquipmentRecord.ItemSetChangedEvent -= this.OnItemSetChanged;
		}
		this._itemInventoryComponent.ItemActivatedEvent -= this.OnItemChange;
		this._itemInventoryComponent.ItemDeactivatedEvent -= this.OnItemChange;
		if (null != this.elementHiLight)
		{
			this.elementHiLight.RemoveChildren();
		}
	}

	// Token: 0x0600372A RID: 14122 RVA: 0x00136BC0 File Offset: 0x00134DC0
	private void OnItemSetChanged()
	{
		this.UpdateItemIfSlot(eItemSlot.Invalid);
	}

	// Token: 0x0600372B RID: 14123 RVA: 0x00136BCC File Offset: 0x00134DCC
	private void OnItemChange(ItemInstance item, eItemSlot slot)
	{
		this.UpdateItemIfSlot(slot);
	}

	// Token: 0x0600372C RID: 14124 RVA: 0x00136BD8 File Offset: 0x00134DD8
	private void UpdateItemIfSlot(eItemSlot slot = eItemSlot.Invalid)
	{
		if (base.GearInstance != null)
		{
			this.SetCompareIcon();
			if (slot == eItemSlot.Invalid || slot == base.GearInstance.Model.slot)
			{
				base.UpdateIconStatus();
			}
		}
	}

	// Token: 0x0600372D RID: 14125 RVA: 0x00136C1C File Offset: 0x00134E1C
	protected override void UpdateGearInstance()
	{
		this.SetItemIcons();
	}

	// Token: 0x0600372E RID: 14126 RVA: 0x00136C24 File Offset: 0x00134E24
	private void SetItemIcons()
	{
		if (base.GearInstance != null)
		{
			TooltipHandler component = base.GetComponent<TooltipHandler>();
			if (base.GearInstance.Model.itemType == eItemType.Equipment)
			{
				this.backgroundFrame.spriteName = "SWK_Frame_GearEmpty";
				this.selectedFrame.spriteName = "SWK_Frame_GearHighlight";
				if (this.frameCorners != null)
				{
					this.frameCorners.gameObject.SetActive(false);
				}
				if (component != null)
				{
					component._tooltipType = TooltipHandler.eTooltipType.Equipment;
				}
			}
			else
			{
				this.backgroundFrame.spriteName = "SWK_Frame_GearEmpty";
				this.selectedFrame.spriteName = "SWK_Frame_GearHighlight";
				if (this.frameCorners != null)
				{
					this.frameCorners.gameObject.SetActive(true);
				}
				if (component != null)
				{
					component._tooltipType = TooltipHandler.eTooltipType.Component;
				}
			}
			if (this.levelLabel != null)
			{
				NGUITools.SetActive(this.levelLabel.gameObject, base.DisplayMode != eGearDisplayMode.CalendarReward && base.GearInstance.Model.itemType == eItemType.Equipment && base.GearInstance.PowerUpLevel < base.GearInstance.Model.maxPowerUpLevel);
				this.levelLabel.LiteralText = base.GearInstance.PowerUpLevel.ToString();
			}
			if (this.maxBanner != null)
			{
				NGUITools.SetActive(this.maxBanner, base.GearInstance.Model.itemType == eItemType.Equipment && base.GearInstance.PowerUpLevel >= base.GearInstance.Model.maxPowerUpLevel);
				if (this.maxBanner.activeInHierarchy && this.maxBannerSprite != null)
				{
					this.maxBannerSprite.color = GlobalUIData.Instance.GetMaxLabelColor(base.GearInstance);
				}
			}
			this.backgroundSlot.spriteName = ((!base.GearInstance.isComponent()) ? "SWK_BG_GearSlot" : "SWK_BG_SocketSlot");
			base.GearInstance.Model.SetupRarityFrame(this._rarityFrame);
			base.GearInstance.Model.SetupStarSprite(this.rarityStar);
			this.rarityLabel.LiteralText = base.GearInstance.Model.DisplayRarity.ToString();
			this.rarityStar.UpdateAnchors();
			this.backgroundFrame.color = base.GearInstance.Model.TierColor;
			this.selectedFrame.enabled = false;
			if (this._selectedIcon != null)
			{
				this._selectedIcon.SetActive(false);
				if (base.DisplayMode == eGearDisplayMode.SalvageGearScreen)
				{
					this._selectedIcon.GetComponent<UISprite>().spriteName = "SWK_Icon_Components";
				}
				else
				{
					this._selectedIcon.GetComponent<UISprite>().spriteName = ((!GameStateManager.Instance.IsInHostileDungeon) ? "SWK_Icon_Currency_Gold" : "SWK_Icon_Declined");
				}
			}
			if (this.itemTags != null)
			{
				if (base.DisplayMode == eGearDisplayMode.SalvageGearScreen)
				{
					this.itemTags.gameObject.SetActive(true);
					this.itemTags.SetItem(base.GearInstance);
				}
				else
				{
					this.itemTags.gameObject.SetActive(false);
				}
			}
			InventoryItemController.SetElementUI(this.elementTypeContainer, base.GearInstance.ElementType, this.elementTypeImage);
			if (base.DisplayMode != eGearDisplayMode.GachaReveal)
			{
				this.CheckNewIcon();
			}
			this.SetCompareIcon();
			base.UpdateIconStatus();
			SmartScroll component2 = base.GetComponent<SmartScroll>();
			if (component2 != null)
			{
				component2.OnSetVisible -= base.OnSetVisible;
				component2.OnSetVisible += base.OnSetVisible;
			}
		}
		else
		{
			DebugSystem.Log("Item instance is invalid!", "InventoryItemController", LogType.Warning);
		}
	}

	// Token: 0x0600372F RID: 14127 RVA: 0x00137014 File Offset: 0x00135214
	public static void SetElementUI(GameObject eTypeContainter, eElement type, UISprite image)
	{
		if (eTypeContainter != null)
		{
			if (type == eElement.None)
			{
				eTypeContainter.SetActive(false);
			}
			else
			{
				eTypeContainter.SetActive(true);
				if (image != null)
				{
					image.spriteName = type.GetSpriteName();
					image.color = type.GetColor();
				}
			}
		}
	}

	// Token: 0x06003730 RID: 14128 RVA: 0x0013706C File Offset: 0x0013526C
	public override void UpdateElementHighLight(bool showHiLight)
	{
		if (this.elementHiLight != null && base.GearInstance != null)
		{
			this.elementHiLight.RemoveChildren();
			if (showHiLight)
			{
				this.elementHiLight.LoadFromPrefab(base.GearInstance.ElementType.GetVFXPath());
				this.elementHiLight.RefreshDepth();
			}
		}
	}

	// Token: 0x06003731 RID: 14129 RVA: 0x001370D0 File Offset: 0x001352D0
	public static bool SameElementType(List<eElement> elementList, ItemInstance testElement)
	{
		for (int i = 0; i < elementList.Count; i++)
		{
			if (elementList[i] != eElement.None && testElement.ElementType != eElement.None && (elementList[i] == testElement.ElementType || (testElement.ElementType == eElement.Omni && elementList[i] != eElement.Omni)))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003732 RID: 14130 RVA: 0x0013713C File Offset: 0x0013533C
	public override void OnTooltipped(ITooltipController tooltip)
	{
		base.OnTooltipped(tooltip);
		if (!base.GearInstance.IsNewInDungeon && this.newBanner != null)
		{
			this.newBanner.SetActive(false);
		}
		if (base.Character != null)
		{
			base.Character.EquipmentRecord.MarkItemAsNotNew(base.GearInstance);
		}
	}

	// Token: 0x06003733 RID: 14131 RVA: 0x001371A0 File Offset: 0x001353A0
	public void ShowNewBanner()
	{
		if (this._newBannerPrefab == null)
		{
			this._newBannerPrefab = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_NewBanner_Container");
		}
		if (this.newBanner == null)
		{
			this.newBanner = NGUITools.AddChild(base.gameObject, this._newBannerPrefab);
		}
	}

	// Token: 0x06003734 RID: 14132 RVA: 0x001371F8 File Offset: 0x001353F8
	public void ShowGreenBanner()
	{
		this.ShowNewBanner();
		if (this.newBanner != null && this.newBanner.activeInHierarchy)
		{
			this.newBanner.GetComponentInChildren<UISprite>().color = GlobalUIData.Instance.newBannerGreen;
		}
	}

	// Token: 0x06003735 RID: 14133 RVA: 0x00137248 File Offset: 0x00135448
	public void HideNewBanner()
	{
		if (this.newBanner != null)
		{
			UnityEngine.Object.Destroy(this.newBanner);
		}
	}

	// Token: 0x06003736 RID: 14134 RVA: 0x00137268 File Offset: 0x00135468
	public void CheckNewIcon()
	{
		if (base.Character != null && base.Character.EquipmentRecord.IsItemNew(base.GearInstance))
		{
			this.ShowGreenBanner();
		}
		else
		{
			this.HideNewBanner();
		}
	}

	// Token: 0x06003737 RID: 14135 RVA: 0x001372AC File Offset: 0x001354AC
	public bool CheckIfValid()
	{
		return base.Character != null && base.GearInstance.IsValidForCharacter(base.Character);
	}

	// Token: 0x06003738 RID: 14136 RVA: 0x001372DC File Offset: 0x001354DC
	protected override void OnPress(bool isPress)
	{
		base.OnPress(isPress);
		FusionAudio.PostEvent((!isPress) ? FusionAudio.eEvent.SFX_Sorcerer_Female_Inventory_Weapon : FusionAudio.eEvent.SFX_UI_Inventory_Press, true);
	}

	// Token: 0x06003739 RID: 14137 RVA: 0x00137304 File Offset: 0x00135504
	private void SetCompareIcon()
	{
		if (this._betterIcon == null || this._worseIcon == null)
		{
			return;
		}
		if (!base.GearInstance.IsEquippedInCurrentSet && base.GearInstance.Model.itemType == eItemType.Equipment)
		{
			int num = this._itemInventoryComponent.CompareItemWithCurrentlyEquipped(base.GearInstance);
			this._betterIcon.enabled = (num > 0);
			this._worseIcon.enabled = (num < 0);
		}
		else
		{
			this._betterIcon.enabled = false;
			this._worseIcon.enabled = false;
		}
	}

	// Token: 0x0600373A RID: 14138 RVA: 0x001373A8 File Offset: 0x001355A8
	private void TryCreateStackedDisplay()
	{
		if (this._stackedDisplay == null)
		{
			this._stackedDisplay = StackedDisplay.CreateStackedDisplay(base.gameObject, this.stackedNumberContainer, this.stackedNumberLabel, this.stackedNumberFrame);
		}
	}

	// Token: 0x0600373B RID: 14139 RVA: 0x001373EC File Offset: 0x001355EC
	public override void SetStackedNumber(int number)
	{
		this.TryCreateStackedDisplay();
		this._stackedDisplay.SetStackedNumber(base.GearInstance.Model.rarity, number);
	}

	// Token: 0x0600373C RID: 14140 RVA: 0x0013741C File Offset: 0x0013561C
	public override void SetRemainingStackedNumber(int number)
	{
		this.TryCreateStackedDisplay();
		this._stackedDisplay.SetRemainingStackedNumber(base.GearInstance.Model.rarity, number);
	}

	// Token: 0x04003FF4 RID: 16372
	public UISprite _rarityFrame;

	// Token: 0x04003FF5 RID: 16373
	public UISprite _betterIcon;

	// Token: 0x04003FF6 RID: 16374
	public UISprite _worseIcon;

	// Token: 0x04003FF7 RID: 16375
	public UISprite _lockedIcon;

	// Token: 0x04003FF8 RID: 16376
	public UISprite _wrongClassIcon;

	// Token: 0x04003FF9 RID: 16377
	public UISprite frameCorners;

	// Token: 0x04003FFA RID: 16378
	public UILabel levelLabel;

	// Token: 0x04003FFB RID: 16379
	public UILabel rarityLabel;

	// Token: 0x04003FFC RID: 16380
	public UISprite rarityStar;

	// Token: 0x04003FFD RID: 16381
	public UISprite backgroundFrame;

	// Token: 0x04003FFE RID: 16382
	public UISprite backgroundSlot;

	// Token: 0x04003FFF RID: 16383
	public GameObject stackedNumberContainer;

	// Token: 0x04004000 RID: 16384
	public UILabel stackedNumberLabel;

	// Token: 0x04004001 RID: 16385
	public UISprite stackedNumberFrame;

	// Token: 0x04004002 RID: 16386
	public UIItemTags itemTags;

	// Token: 0x04004003 RID: 16387
	public GameObject maxBanner;

	// Token: 0x04004004 RID: 16388
	public UISprite maxBannerSprite;

	// Token: 0x04004005 RID: 16389
	[HideInInspector]
	public GameObject newBanner;

	// Token: 0x04004006 RID: 16390
	private StackedDisplay _stackedDisplay;

	// Token: 0x04004007 RID: 16391
	private bool _isHighlighted;

	// Token: 0x04004008 RID: 16392
	private GameObject _newBannerPrefab;
}
