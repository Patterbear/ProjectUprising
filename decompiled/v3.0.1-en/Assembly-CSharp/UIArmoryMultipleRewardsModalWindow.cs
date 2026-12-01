using System;
using System.Text;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000929 RID: 2345
public class UIArmoryMultipleRewardsModalWindow : UIModalWindow
{
	// Token: 0x060046C2 RID: 18114 RVA: 0x0016CFA0 File Offset: 0x0016B1A0
	public override void SetModel(UIModalModel model)
	{
		UIArmoryRewardsModalModel uiarmoryRewardsModalModel = model as UIArmoryRewardsModalModel;
		model.textBody = string.Format((uiarmoryRewardsModalModel.redeemers != null) ? "ID_UI_ArmoryRewards_Multiple_{0}_Body" : "ID_UI_ArmoryRewards_Multiple_AlreadyRedeemed_{0}_Body", (!uiarmoryRewardsModalModel.isCompleted) ? "Discovered" : "Completed");
		BaseItemIcon[] array = BaseItemIcon.Create(this.rewardedItems.gameObject, uiarmoryRewardsModalModel.models.Count);
		for (int i = 0; i < array.Length; i++)
		{
			BaseItemIcon baseItemIcon = array[i];
			GearInstance gear = null;
			if (uiarmoryRewardsModalModel.models[i] is ItemModel)
			{
				ItemModel itemModel = uiarmoryRewardsModalModel.models[i] as ItemModel;
				ItemInstance itemInstance;
				if ((itemInstance = global::PlayerManager.LocalPlayerController().ItemInventory.GetMaxLevelItemOfModel(itemModel)) == null)
				{
					itemInstance = new ItemInstance(itemModel, (!uiarmoryRewardsModalModel.isCompleted) ? itemModel.noInstanceUILevel : itemModel.maxPowerUpLevel);
				}
				gear = itemInstance;
			}
			else if (uiarmoryRewardsModalModel.models[i] is SpiritModel)
			{
				SpiritModel spiritModel = uiarmoryRewardsModalModel.models[i] as SpiritModel;
				SpiritInstance spiritInstance;
				if ((spiritInstance = global::PlayerManager.LocalPlayerController().SpiritInventory.GetMaxLevelSpiritOfModel(spiritModel)) == null)
				{
					spiritInstance = new SpiritInstance(spiritModel.GetId(), (!uiarmoryRewardsModalModel.isCompleted) ? spiritModel.noInstanceUILevel : spiritModel.maxLevel);
				}
				gear = spiritInstance;
			}
			baseItemIcon.SetGearInstance(gear, true, true, true);
		}
		if (uiarmoryRewardsModalModel.redeemers != null)
		{
			foreach (RedeemerItem redeemerItem in uiarmoryRewardsModalModel.redeemers)
			{
				RewardIcon.Create(this.rewardsGrid.gameObject, new RedeemerItem(redeemerItem.Type, redeemerItem.Data, redeemerItem.Quantity * uiarmoryRewardsModalModel.models.Count, null), true, false);
			}
			this.rewardsGrid.Reposition();
		}
		else
		{
			NGUITools.SetActive(this.rewardsContainer, false);
		}
		string literalText = string.Empty;
		if (uiarmoryRewardsModalModel.redeemers != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < uiarmoryRewardsModalModel.redeemers.Count; j++)
			{
				stringBuilder.Append(uiarmoryRewardsModalModel.redeemers[j].GetLocalizedPrizeName());
				if (j < uiarmoryRewardsModalModel.redeemers.Count - 1)
				{
					stringBuilder.Append(" + ");
				}
			}
			literalText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_ArmoryRewards_Multiple_RewardListing", true), stringBuilder.ToString());
		}
		this.rewardLabel.LiteralText = literalText;
		base.SetModel(model);
	}

	// Token: 0x060046C3 RID: 18115 RVA: 0x0016D268 File Offset: 0x0016B468
	public override bool TakeBackButtonAction()
	{
		this.OnConfirm();
		return true;
	}

	// Token: 0x04004C40 RID: 19520
	public const string modalTextFormatString = "ID_UI_ArmoryRewards_Multiple_{0}_Body";

	// Token: 0x04004C41 RID: 19521
	public const string modalTextFormatStringAlreadyRedeemed = "ID_UI_ArmoryRewards_Multiple_AlreadyRedeemed_{0}_Body";

	// Token: 0x04004C42 RID: 19522
	public UIGrid rewardedItems;

	// Token: 0x04004C43 RID: 19523
	public UIGrid rewardsGrid;

	// Token: 0x04004C44 RID: 19524
	public UILabel rewardLabel;

	// Token: 0x04004C45 RID: 19525
	public GameObject rewardsContainer;
}
