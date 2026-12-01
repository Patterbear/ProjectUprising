using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A51 RID: 2641
public class RedeemConfirmUIController : UIModalWindow
{
	// Token: 0x06005057 RID: 20567 RVA: 0x0019CC40 File Offset: 0x0019AE40
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		UIModalRedeemConfirmModel uimodalRedeemConfirmModel = (UIModalRedeemConfirmModel)model;
		if (uimodalRedeemConfirmModel != null && uimodalRedeemConfirmModel.redeemer != null)
		{
			RewardIcon.Create(this.rewardIconHolder, uimodalRedeemConfirmModel.redeemer, false, false);
			if (uimodalRedeemConfirmModel.redeemer.GetPrizeType() == PrizeData.PrizeType.CharacterTitle)
			{
				string data = uimodalRedeemConfirmModel.redeemer.Data;
				TitleManager manager = Hub.Instance.GetManager<TitleManager>();
				TitleData titleData = manager.FindTitleByInternalName(data);
				if (titleData == null)
				{
					Debug.LogError("Title doesn't exist in database.");
					return;
				}
				string formattedTitle = UIUtils.GetFormattedTitle(titleData, string.Empty, UIUtils.titleColor, Color.white, false);
				this.itemName.LiteralText = string.Format("{0} {1}", StringUtils.GetLocalized("ID_UI_CharacterTitle"), formattedTitle);
			}
			else
			{
				this.itemName.LiteralText = uimodalRedeemConfirmModel.redeemer.GetLocalizedPrizeName();
			}
			GearModel prizeGear = uimodalRedeemConfirmModel.redeemer.GetPrizeGear();
			LootListServerData.DisplayInformation lootList = uimodalRedeemConfirmModel.redeemer.GetLootList();
			if (prizeGear != null && prizeGear is ItemModel)
			{
				this.itemName.color = (prizeGear as ItemModel).rarity.GetColor();
			}
			else if (lootList != null)
			{
				this.itemName.color = lootList.itemRarity.GetColor();
			}
		}
	}

	// Token: 0x040054F5 RID: 21749
	public GameObject rewardIconHolder;

	// Token: 0x040054F6 RID: 21750
	public UILabel itemName;
}
