using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200092B RID: 2347
public class UIArmoryRewardsModelWindow : UIModalWindow
{
	// Token: 0x060046C7 RID: 18119 RVA: 0x0016D2E0 File Offset: 0x0016B4E0
	public override void SetModel(UIModalModel model)
	{
		UIArmoryRewardsModalModel uiarmoryRewardsModalModel = model as UIArmoryRewardsModalModel;
		GearModel gearModel = (uiarmoryRewardsModalModel.models != null) ? uiarmoryRewardsModalModel.models[0] : null;
		string arg = (!uiarmoryRewardsModalModel.isCompleted) ? "Discovered" : "Completed";
		string format = string.Empty;
		if (gearModel != null)
		{
			format = ((gearModel.GearType != eGearType.Spirit) ? "ID_UI_ArmoryRewards_{0}_{1}" : "ID_UI_ArmoryRewards_Crew{0}_{1}");
		}
		else if (uiarmoryRewardsModalModel.setModel != null)
		{
			format = ((uiarmoryRewardsModalModel.setModel.type != ArmorySetModel.eArmorySetType.Armor) ? ((uiarmoryRewardsModalModel.setModel.type != ArmorySetModel.eArmorySetType.Weapon) ? "ID_UI_ArmoryRewards_Ability{0}_{1}" : "ID_UI_ArmoryRewards_Weapon{0}_{1}") : "ID_UI_ArmoryRewards_Set{0}_{1}");
		}
		else if (uiarmoryRewardsModalModel.blueprintModel != null)
		{
			format = "ID_UI_ArmoryRewards_Weapon{0}_{1}";
		}
		if (gearModel != null)
		{
			BaseItemIcon baseItemIcon = BaseItemIcon.Create(this.itemTarget);
			GearInstance gear = null;
			if (gearModel is ItemModel)
			{
				ItemModel itemModel = gearModel as ItemModel;
				ItemInstance itemInstance;
				if ((itemInstance = global::PlayerManager.LocalPlayerController().ItemInventory.GetMaxLevelItemOfModel(itemModel)) == null)
				{
					itemInstance = new ItemInstance(itemModel, (!uiarmoryRewardsModalModel.isCompleted) ? itemModel.noInstanceUILevel : itemModel.maxPowerUpLevel);
				}
				gear = itemInstance;
			}
			else if (gearModel is SpiritModel)
			{
				SpiritModel spiritModel = gearModel as SpiritModel;
				SpiritInstance spiritInstance;
				if ((spiritInstance = global::PlayerManager.LocalPlayerController().SpiritInventory.GetMaxLevelSpiritOfModel(spiritModel)) == null)
				{
					spiritInstance = new SpiritInstance(spiritModel.GetId(), (!uiarmoryRewardsModalModel.isCompleted) ? spiritModel.noInstanceUILevel : spiritModel.maxLevel);
				}
				gear = spiritInstance;
			}
			baseItemIcon.SetGearInstance(gear, true, true, true);
			if (uiarmoryRewardsModalModel.redeemers != null)
			{
				foreach (RedeemerItem redeemer in uiarmoryRewardsModalModel.redeemers)
				{
					RewardIcon.Create(this.rewardsGrid.gameObject, redeemer, true, false);
				}
				this.rewardsGrid.Reposition();
			}
			else
			{
				format = "ID_UI_ArmoryRewards_AlreadyRedeemed_{0}_{1}";
			}
		}
		else if (uiarmoryRewardsModalModel.setModel != null)
		{
			if (uiarmoryRewardsModalModel.setModel.Type == ArmorySetModel.eArmorySetType.Ability)
			{
				BaseItemIcon baseItemIcon2 = BaseItemIcon.Create(this.itemTarget);
				AbilityInstance abilityInstance = GearUtils.MakeInstance(uiarmoryRewardsModalModel.setModel.models[uiarmoryRewardsModalModel.setModel.models.Count - 1], 0) as AbilityInstance;
				baseItemIcon2.SetAbilityInstance(abilityInstance);
				if (uiarmoryRewardsModalModel.redeemers != null)
				{
					foreach (RedeemerItem redeemer2 in uiarmoryRewardsModalModel.redeemers)
					{
						RewardIcon.Create(this.rewardsGrid.gameObject, redeemer2, true, false);
					}
					this.rewardsGrid.Reposition();
				}
				else
				{
					format = "ID_UI_ArmoryRewards_AlreadyRedeemed_{0}_{1}";
				}
			}
			else
			{
				FusionIcon fusionIcon = FusionIcon.Create(this.itemTarget);
				fusionIcon.SetTexture((uiarmoryRewardsModalModel.setModel.Type != ArmorySetModel.eArmorySetType.Armor) ? "Bundles/UI/UI_Crew_Portraits/Icon_BluprintWeapon_On.png" : "Bundles/UI/UI_Crew_Portraits/Icon_BluprintGear_On.png", string.Empty);
			}
		}
		else if (uiarmoryRewardsModalModel.blueprintModel != null)
		{
			FusionIcon fusionIcon2 = FusionIcon.Create(this.itemTarget);
			fusionIcon2.SetTexture("Bundles/UI/UI_Crew_Portraits/Icon_BluprintWeapon_On.png", string.Empty);
		}
		model.textTitle = string.Format(format, arg, "Title");
		model.textBody = string.Format(format, arg, "Body");
		if (gearModel != null && gearModel.GearType == eGearType.Spirit && uiarmoryRewardsModalModel.redeemers == null)
		{
			model.textBody = string.Format("ID_UI_ArmoryRewards_AlreadyRedeemed_Crew{0}_Body", arg);
		}
		if (uiarmoryRewardsModalModel.setModel != null)
		{
			model.PreLocalizedTextBody = string.Format(GlobalStringData.GetLocalizedString(model.textBody, true), GlobalStringData.GetLocalizedString(uiarmoryRewardsModalModel.setModel.displayName, true));
		}
		else if (uiarmoryRewardsModalModel.blueprintModel != null)
		{
			model.PreLocalizedTextBody = string.Format(GlobalStringData.GetLocalizedString(model.textBody, true), GlobalStringData.GetLocalizedString(uiarmoryRewardsModalModel.blueprintModel.displayName, true));
		}
		base.SetModel(model);
	}

	// Token: 0x060046C8 RID: 18120 RVA: 0x0016D764 File Offset: 0x0016B964
	public override bool TakeBackButtonAction()
	{
		this.OnConfirm();
		return true;
	}

	// Token: 0x04004C4B RID: 19531
	public const string modalTextFormatString = "ID_UI_ArmoryRewards_{0}_{1}";

	// Token: 0x04004C4C RID: 19532
	public const string modalTextFormatStringCrew = "ID_UI_ArmoryRewards_Crew{0}_{1}";

	// Token: 0x04004C4D RID: 19533
	public const string modalTextFormatStringSet = "ID_UI_ArmoryRewards_Set{0}_{1}";

	// Token: 0x04004C4E RID: 19534
	public const string modalTextFormatStringWeapon = "ID_UI_ArmoryRewards_Weapon{0}_{1}";

	// Token: 0x04004C4F RID: 19535
	public const string modalTextFormatStringAbility = "ID_UI_ArmoryRewards_Ability{0}_{1}";

	// Token: 0x04004C50 RID: 19536
	public const string modalTextFormatStringAlreadyRedeemed = "ID_UI_ArmoryRewards_AlreadyRedeemed_{0}_{1}";

	// Token: 0x04004C51 RID: 19537
	public GameObject itemTarget;

	// Token: 0x04004C52 RID: 19538
	public UIGrid rewardsGrid;
}
