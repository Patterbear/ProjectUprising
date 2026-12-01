using System;
using UnityEngine;

// Token: 0x02000749 RID: 1865
public class CrewItemController : SpiritItemController
{
	// Token: 0x17000764 RID: 1892
	// (get) Token: 0x0600369B RID: 13979 RVA: 0x00133580 File Offset: 0x00131780
	public override bool IsBlocked
	{
		get
		{
			return base.GearInstance.Missing || base.DisplayMode == eGearDisplayMode.SpiritMissionViewScreen;
		}
	}

	// Token: 0x17000765 RID: 1893
	// (get) Token: 0x0600369C RID: 13980 RVA: 0x001335AC File Offset: 0x001317AC
	private bool ShouldShowMissingPopup
	{
		get
		{
			bool flag = base.DisplayMode == eGearDisplayMode.ManageSpiritsListScreen;
			bool flag2 = base.DisplayMode == eGearDisplayMode.SpiritMissionListScreen || base.DisplayMode == eGearDisplayMode.SpiritMissionViewScreen;
			return base.GearInstance.Missing && (flag || flag2);
		}
	}

	// Token: 0x0600369D RID: 13981 RVA: 0x001335FC File Offset: 0x001317FC
	public override void OnItemClick()
	{
		base.MarkAsNotNew();
		if (this.ShouldShowMissingPopup)
		{
			CrewInventory.ShowStatePopup(SpiritInventoryComponent.eSpiritState.Missing, base.GearInstance, null);
		}
		else
		{
			base.OnItemClick();
		}
	}

	// Token: 0x0600369E RID: 13982 RVA: 0x00133634 File Offset: 0x00131834
	protected void Start()
	{
		this.useDoubleClickAutoEquip = false;
	}

	// Token: 0x0600369F RID: 13983 RVA: 0x00133640 File Offset: 0x00131840
	protected override void UpdateGearInstance()
	{
		base.UpdateGearInstance();
		this.useClickAutoEquip = (!base.GearInstance.IsOnMission && !base.GearInstance.Missing);
		this.missingContainer.SetActive(base.GearInstance.Missing);
		eItemRarity rarity = base.GearInstance.Model.Rarity;
		this.basicStar.spriteName = rarity.GetFullStarSpriteName();
		this.basicStar.UpdateAnchors();
		this.basicFrame.spriteName = rarity.GetItemFrameSpriteName();
		this.colorStats.SetSpirit(base.GearInstance.Model);
	}

	// Token: 0x04003F30 RID: 16176
	public GameObject missingContainer;

	// Token: 0x04003F31 RID: 16177
	public UISprite basicFrame;

	// Token: 0x04003F32 RID: 16178
	public UISprite basicStar;

	// Token: 0x04003F33 RID: 16179
	public UIColorizedStats colorStats;
}
