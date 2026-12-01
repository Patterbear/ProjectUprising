using System;
using UnityEngine;

// Token: 0x0200076B RID: 1899
public class UIComponentDetails : UIInventoryLeftPanel
{
	// Token: 0x060037A6 RID: 14246 RVA: 0x0013997C File Offset: 0x00137B7C
	public override void RefreshItemDisplay()
	{
		base.RefreshItemDisplay();
		this.componentNameLabel.text = this._selectedItem.Model.displayName;
		this.componentNameLabel.color = this._selectedItem.Rarity.GetColor();
		this.componentLargeIcon.LoadMainTexture(this._selectedItem.Model.LargeTexturePath);
		this.rarityStars.SetStars(this._selectedItem.RarityValue, this._selectedItem.Model.MaxEvoRarity);
	}

	// Token: 0x060037A7 RID: 14247 RVA: 0x00139A08 File Offset: 0x00137C08
	public void SetLeftPanel(InventoryUIController.eLeftPanel panel)
	{
		if (panel != InventoryUIController.eLeftPanel.Equip)
		{
			if (panel == InventoryUIController.eLeftPanel.ItemDetails)
			{
				this.componentLandingPage.SetActive(false);
				this.componentEvolvePanel.SetActive(true);
			}
		}
		else
		{
			this.componentLandingPage.SetActive(true);
			this.componentEvolvePanel.SetActive(false);
		}
	}

	// Token: 0x04004067 RID: 16487
	public GameObject componentLandingPage;

	// Token: 0x04004068 RID: 16488
	public GameObject componentEvolvePanel;

	// Token: 0x04004069 RID: 16489
	public UITextureAsync componentLargeIcon;

	// Token: 0x0400406A RID: 16490
	public UILabel componentNameLabel;

	// Token: 0x0400406B RID: 16491
	public UILabel componentLevelLabel;

	// Token: 0x0400406C RID: 16492
	public UIRarityStars rarityStars;
}
