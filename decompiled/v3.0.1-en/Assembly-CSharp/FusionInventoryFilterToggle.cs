using System;
using UnityEngine;

// Token: 0x020009CC RID: 2508
public class FusionInventoryFilterToggle : MonoBehaviour
{
	// Token: 0x06004C5E RID: 19550 RVA: 0x001896E0 File Offset: 0x001878E0
	public void ToggleFilter()
	{
		if (this._isActive)
		{
			this.inventoryScreen.SetFilterType(EquipAbilitiesController.eFilterType.All, false);
		}
		else
		{
			this.inventoryScreen.SetFilterType(this.filterType, false);
		}
	}

	// Token: 0x06004C5F RID: 19551 RVA: 0x0018971C File Offset: 0x0018791C
	public void UpdateDisplay()
	{
		this.activeSprite.color = ((!this._isActive) ? this.unselectedSpriteColor : this.selectedSpriteColor);
		UIUtils.SetButtonColor(this._button, (!this._isActive) ? this.unselectedColor : this.selectedColor);
		if (this.frameSprite != null)
		{
			this.frameSprite.spriteName = ((!this._isActive) ? "BG_Panel_DarkGray" : "BG_Panel_TownHighlighted");
		}
	}

	// Token: 0x06004C60 RID: 19552 RVA: 0x001897B0 File Offset: 0x001879B0
	public void OnFilterChanged()
	{
		this._isActive = (((long)this.filterType & (long)((ulong)this.inventoryScreen.FilterType)) != 0L);
		this.UpdateDisplay();
	}

	// Token: 0x06004C61 RID: 19553 RVA: 0x001897DC File Offset: 0x001879DC
	public void Awake()
	{
		this.inventoryScreen.FilterChangedEvent += this.OnFilterChanged;
		this._button = base.GetComponent<UIButton>();
	}

	// Token: 0x06004C62 RID: 19554 RVA: 0x00189804 File Offset: 0x00187A04
	public void OnDestroy()
	{
		this.inventoryScreen.FilterChangedEvent -= this.OnFilterChanged;
	}

	// Token: 0x06004C63 RID: 19555 RVA: 0x00189820 File Offset: 0x00187A20
	public void Highlight()
	{
		this.frameSprite.spriteName = "BG_Panel_TownHighlighted";
	}

	// Token: 0x06004C64 RID: 19556 RVA: 0x00189834 File Offset: 0x00187A34
	public void ClearHighlight()
	{
		if (this.frameSprite != null)
		{
			this.frameSprite.spriteName = ((!this._isActive) ? "BG_Panel_DarkGray" : "BG_Panel_TownHighlighted");
		}
	}

	// Token: 0x04005110 RID: 20752
	private bool _isActive;

	// Token: 0x04005111 RID: 20753
	public EquipAbilitiesController.eFilterType filterType;

	// Token: 0x04005112 RID: 20754
	public FusionDragDropInventory inventoryScreen;

	// Token: 0x04005113 RID: 20755
	public UISprite activeSprite;

	// Token: 0x04005114 RID: 20756
	public Color selectedSpriteColor = Color.yellow;

	// Token: 0x04005115 RID: 20757
	public Color unselectedSpriteColor = Color.white;

	// Token: 0x04005116 RID: 20758
	public UISprite frameSprite;

	// Token: 0x04005117 RID: 20759
	public eButtonColor selectedColor = eButtonColor.SquareOrange;

	// Token: 0x04005118 RID: 20760
	public eButtonColor unselectedColor = eButtonColor.SquareBlue;

	// Token: 0x04005119 RID: 20761
	private UIButton _button;
}
