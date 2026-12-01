using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007D9 RID: 2009
public class UIConstants
{
	// Token: 0x06003A19 RID: 14873 RVA: 0x0014688C File Offset: 0x00144A8C
	public static string GetShopTextureByScreen(eShopScreen screenType)
	{
		if (screenType == eShopScreen.Featured)
		{
			return "Bundles/UI/UI_ShopItems/Shop_FeaturedItems.png";
		}
		if (screenType == eShopScreen.Moonstones)
		{
			return "Bundles/UI/UI_ShopItems/Shop_Chest_06a.png";
		}
		if (screenType != eShopScreen.Gacha)
		{
			return "Bundles/UI/UI_ShopItems/Shop_FeaturedItems.png";
		}
		return "Bundles/UI/UI_ShopItems/Shop_GachaMachine.png";
	}

	// Token: 0x06003A1A RID: 14874 RVA: 0x001468D0 File Offset: 0x00144AD0
	public static string GetTextureIconForQuest(QuestLine quest)
	{
		switch (quest.Type)
		{
		case QuestLine.eType.ForceLight:
			return "Bundles/UI/UI_Dungeon_LargeTextures/icon_special_ForceLight.png";
		case QuestLine.eType.ForceDark:
			return "Bundles/UI/UI_Dungeon_LargeTextures/icon_special_ForceDark.png";
		case QuestLine.eType.ForceNeutral:
			return "Bundles/UI/UI_Dungeon_LargeTextures/icon_special_ForceSabre.png";
		default:
			if (quest.DisplayType == QuestLine.eDisplayType.Lando)
			{
				return "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_Lando.png";
			}
			return string.Empty;
		}
	}

	// Token: 0x06003A1B RID: 14875 RVA: 0x00146928 File Offset: 0x00144B28
	public static void SetGenderButtonSprites(UIButton button, string gender, bool isSelected)
	{
		string format = "Button_Square_Blue_{0}";
		if (isSelected)
		{
			string text = string.Format(format, "Down");
			button.normalSprite = text;
			button.hoverSprite = text;
			button.pressedSprite = text;
		}
		else
		{
			string normalSprite = string.Format(format, "Up");
			string text2 = string.Format(format, "Down");
			button.normalSprite = normalSprite;
			button.hoverSprite = text2;
			button.pressedSprite = text2;
		}
	}

	// Token: 0x06003A1C RID: 14876 RVA: 0x00146994 File Offset: 0x00144B94
	public static bool IsPrizeAtlased(PrizeData.PrizeType type)
	{
		switch (type)
		{
		case PrizeData.PrizeType.CharacterEquipment:
		case PrizeData.PrizeType.CharacterSpirit:
			break;
		default:
			if (type != PrizeData.PrizeType.PaymentPrizeEquipment)
			{
				return false;
			}
			break;
		}
		return true;
	}

	// Token: 0x06003A1D RID: 14877 RVA: 0x001469CC File Offset: 0x00144BCC
	public static string GetPrizeIconPath(PrizeData.PrizeType type)
	{
		switch (type)
		{
		case PrizeData.PrizeType.HardCurrency:
			return "Bundles/UI/UI_Rewards/Icon_Reward_Chromium.png";
		case PrizeData.PrizeType.SocialCurrency:
			return "Bundles/UI/UI_Rewards/Icon_Reward_Requisition.png";
		case PrizeData.PrizeType.CharacterGold:
		case PrizeData.PrizeType.PaymentPrizeGold:
			return "Bundles/UI/UI_Rewards/Icon_Reward_Credits.png";
		case PrizeData.PrizeType.CharacterEquipment:
		case PrizeData.PrizeType.PaymentPrizeEquipment:
			return "Icon_AwardedInventoryUnknown";
		case PrizeData.PrizeType.CharacterInventorySlots:
			return "Bundles/UI/UI_Rewards/icon_reward_AddSlots.png";
		case PrizeData.PrizeType.CharacterSpirit:
			return "Icon_AwardedRelic";
		case PrizeData.PrizeType.CharacterTitle:
			return "Bundles/UI/UI_Rewards/Icon_charactertitle.png";
		case PrizeData.PrizeType.CharacterStamina:
			return "Bundles/UI/UI_Rewards/Icon_Reward_Stamina.png";
		case PrizeData.PrizeType.Stamp:
			return "Bundles/UI/UI_Rewards/Icon_Reward_Stamp";
		case PrizeData.PrizeType.LootList:
		case PrizeData.PrizeType.AutoSpinBox:
			return "Bundles/UI/UI_Rewards/Icon_Reward_Mystery.png";
		case PrizeData.PrizeType.CharacterBattlePlans:
			return "Bundles/UI/UI_Rewards/Icon_Reward_BattlePlans.png";
		case PrizeData.PrizeType.SectorBattleReadiness:
			return "Bundles/UI/UI_Rewards/Icon_Reward_BattleReadiness.png";
		case PrizeData.PrizeType.SectorBattleVictoryPoints:
			return "Bundles/UI/UI_Rewards/Icon_Reward_VictoryPoints.png";
		case PrizeData.PrizeType.Subscription:
			return "Bundles/UI/UI_ShopItems/Icon_Package_SmugglingContract_icon.png";
		}
		return "Bundles/UI/UI_Rewards/Icon_Reward_Unknown";
	}

	// Token: 0x06003A1E RID: 14878 RVA: 0x00146AA8 File Offset: 0x00144CA8
	public static string GetValidVisualRarityPath(string path, int rarity)
	{
		return string.Format(path, UIConstants.GetValidVisualRarity(rarity));
	}

	// Token: 0x06003A1F RID: 14879 RVA: 0x00146ABC File Offset: 0x00144CBC
	private static int GetValidVisualRarity(int rarity)
	{
		return Mathf.Clamp(rarity, 1, 5);
	}

	// Token: 0x0400431F RID: 17183
	public const string kSpiritMissionListPrefab = "UIPrefabs/Crew/UI_CrewRunMenu_Container";

	// Token: 0x04004320 RID: 17184
	public const string kSpiritMissionDetailsPrefab = "UIPrefabs/Crew/UI_CrewRunDetail_Container";

	// Token: 0x04004321 RID: 17185
	public const string kSpiritManagerPrefab = "UIPrefabs/Crew/UI_SWATCrew_Container";

	// Token: 0x04004322 RID: 17186
	public const string kSpiritRevealPrefab = "UIPrefabs/GachaMachine/UI_GachaReveal_Container";

	// Token: 0x04004323 RID: 17187
	public const string kSpiritDetailsPrefab = "UIPrefabs/GachaMachine/UI_GachaItemDetails_Container";

	// Token: 0x04004324 RID: 17188
	public const string kSpiritGachaResultsPrefab = "UIPrefabs/GachaMachine/UI_RelicPullResults_Success";

	// Token: 0x04004325 RID: 17189
	public const string kSpiritGachaBonusesPrefab = "UIPrefabs/GachaMachine/UI_GachaBonus_Container";

	// Token: 0x04004326 RID: 17190
	public const string spiritMissionResultsPrefab = "UIPrefabs/Crew/UI_CrewRunResults_Container";

	// Token: 0x04004327 RID: 17191
	public const string spiritMissionSetResultsPrefab = "UIPrefabs/Crew/UI_CrewClaimAll_Container";

	// Token: 0x04004328 RID: 17192
	public const string merchantModalPrefab = "UIPrefabs/Merchant/UI_Merchant_Container";

	// Token: 0x04004329 RID: 17193
	public const string inventoryModalPrefab = "UIPrefabs/General/UI_SWATInventory_Container";

	// Token: 0x0400432A RID: 17194
	public const string characterModalPrefab = "UIPrefabs/General/UI_SWATCharacterMenu_Container";

	// Token: 0x0400432B RID: 17195
	public const string influenceModalPrefab = "UIPrefabs/General/UI_SWATInfluenceMenu_Container";

	// Token: 0x0400432C RID: 17196
	public const string gearListModalPrefab = "UIPrefabs/General/UI_GearListModal";

	// Token: 0x0400432D RID: 17197
	public const string uiUpgradeModal = "UIPrefabs/Recipes/UI_UpgradeModal_Container";

	// Token: 0x0400432E RID: 17198
	public const string titlesModalPrefab = "UIPrefabs/Titles/UI_TitleConfirmation_Container";

	// Token: 0x0400432F RID: 17199
	public const string inspectModal = "UIPrefabs/General/UI_PlayerInspect_Container";

	// Token: 0x04004330 RID: 17200
	public const string inlineBuyPrefab = "UIPrefabs/GlobalUI_Elements/UI_InlineBuy_Popup";

	// Token: 0x04004331 RID: 17201
	public const string spiritMissionSummaryPrefab = "UIPrefabs/Crew/UI_CrewRunSummary_Widget";

	// Token: 0x04004332 RID: 17202
	public const string spiritXPSummaryPrefab = "UIPrefabs/Crew/UI_CrewClaimAll_CrewXP";

	// Token: 0x04004333 RID: 17203
	public const string simpleReputationPrefab = "UIPrefabs/Crew/UI_ReputationWidget";

	// Token: 0x04004334 RID: 17204
	public const string armoryDetailsPrefab = "UIPrefabs/Armory/UI_ArmoryDetail_Container";

	// Token: 0x04004335 RID: 17205
	public const string vendorQuestDetailsPrefab = "UIPrefabs/Merchant/UI_ForceQuestDetails_Container";

	// Token: 0x04004336 RID: 17206
	public const string factionRankRewardsPrefab = "UIPrefabs/Factions/UI_FactionLeaderboard_Rewards_Container";

	// Token: 0x04004337 RID: 17207
	public const string kSpiritPortraitPrefab = "UI_CrewPortrait_Container";

	// Token: 0x04004338 RID: 17208
	public const string merchantAbilityItemPrefab = "UIPrefabs/Merchant/UI_MerchantAbilityItem_Container";

	// Token: 0x04004339 RID: 17209
	public const string merchantBoxItemPrefab = "UIPrefabs/Merchant/UI_MerchantBoxItem_Container";

	// Token: 0x0400433A RID: 17210
	public const string merchantQuestItemPrefab = "UIPrefabs/Merchant/UI_MerchantQuestItem_Container";

	// Token: 0x0400433B RID: 17211
	public const string merchantListTabItemPrefab = "UIPrefabs/Merchant/UI_MerchantListTabItem";

	// Token: 0x0400433C RID: 17212
	public const string purchaseItemPrefab = "UIPrefabs/Merchant/UI_PurchaseMerchantItem_Popup";

	// Token: 0x0400433D RID: 17213
	public const string currencyInfoPrefab = "UIPrefabs/Merchant/UI_CurrencyInfo_Popup";

	// Token: 0x0400433E RID: 17214
	public const string requirementsPrefab = "UIPrefabs/Merchant/UI_MerchantItemRequirements_Popup";

	// Token: 0x0400433F RID: 17215
	public const string uiScenePrefab = "UIPrefabs/General/UIScene";

	// Token: 0x04004340 RID: 17216
	public const string gachaMachinePrefab = "UIPrefabs/GachaMachine/UI_RelicShop_Container";

	// Token: 0x04004341 RID: 17217
	public const string rewardIconPrefab = "UIPrefabs/General/UI_GenericReward_Icon";

	// Token: 0x04004342 RID: 17218
	public const string inventoryIconPrefab = "UIPrefabs/GlobalUI_Elements/UI_InventoryItem_Container";

	// Token: 0x04004343 RID: 17219
	public const string inventorySlotPrefab = "UIPrefabs/GlobalUI_Elements/UI_InventorySlot_Container";

	// Token: 0x04004344 RID: 17220
	public const string uiDoorsPrefab = "UIPrefabs/3DPrefabs/UI_Prop_Door_01";

	// Token: 0x04004345 RID: 17221
	public const string spiritItemPrefab = "UIPrefabs/Crew/UI_CrewItem_Container";

	// Token: 0x04004346 RID: 17222
	public const string skillRowPrefab = "UIPrefabs/Crew/UI_SkillDisplay_Container";

	// Token: 0x04004347 RID: 17223
	public const string itemIconPrefab = "UIPrefabs/GlobalUI_Elements/UI_ResultsScreenIcon_Container";

	// Token: 0x04004348 RID: 17224
	public const string spiritIconPrefab = "UIPrefabs/GlobalUI_Elements/UI_ResultsScreenSpiritIcon_Container";

	// Token: 0x04004349 RID: 17225
	public const string upgradeRecipeWidget = "UIPrefabs/Recipes/UpgradeRecipe_Widget";

	// Token: 0x0400434A RID: 17226
	public const string blueprintRecipeWidget = "UIPrefabs/Recipes/BlueprintsRecipe_Widget";

	// Token: 0x0400434B RID: 17227
	public const string iconEqualPrefab = "UIPrefabs/Recipes/Icon_Equal";

	// Token: 0x0400434C RID: 17228
	public const string iconAddPrefab = "UIPrefabs/Recipes/Icon_Add";

	// Token: 0x0400434D RID: 17229
	public const string sellStackedItemPrefab = "UIPrefabs/Recipes/UI_SellStacked_Container";

	// Token: 0x0400434E RID: 17230
	public const string baseInventoryItemPrefab = "UIPrefabs/GlobalUI_Elements/UI_BaseInventoryItem";

	// Token: 0x0400434F RID: 17231
	public const string baseRequirementItemPrefab = "UIPrefabs/GlobalUI_Elements/UI_BaseRequirementItem";

	// Token: 0x04004350 RID: 17232
	public const string salvageTypeIconSmall = "UIPrefabs/General/Icon_SalvageType";

	// Token: 0x04004351 RID: 17233
	public const string salvageTypeIconLarge = "UIPrefabs/General/Icon_SalvageType_Big";

	// Token: 0x04004352 RID: 17234
	public const string vendorIndicatorPrefab = "Bundles/VFX/FX_VendorMarker";

	// Token: 0x04004353 RID: 17235
	public const string trainerIndicatorPrefab = "Bundles/VFX/FX_TrainerMarker";

	// Token: 0x04004354 RID: 17236
	public const string abilityContentsMobility = "UIPrefabs/General/AbilityModal_Contents_Mobilty_Roll";

	// Token: 0x04004355 RID: 17237
	public const string abilityContentsDirectional = "UIPrefabs/General/AbilityModal_Contents_Directional_Scatter";

	// Token: 0x04004356 RID: 17238
	public const string abilityContentsInstant = "UIPrefabs/General/AbilityModal_Contents_Instant_FistPump";

	// Token: 0x04004357 RID: 17239
	public const string abilityContentsUltimate = "UIPrefabs/General/AbilityModal_Contents_Ultimate";

	// Token: 0x04004358 RID: 17240
	public const string checkmarkHighlightVFX = "Bundles/VFX/FX_SWAT_UI/SW_FX_UI_ButtonCircle_green";

	// Token: 0x04004359 RID: 17241
	public const string buttonHighlightVFX = "Bundles/VFX/FX_SWAT_UI/SW_FX_UI_ButtonSquare_blue";

	// Token: 0x0400435A RID: 17242
	public const string starHighlightVFX = "Bundles/VFX/FX_SWAT_UI/SW_FX_UI_ButtonStar_white";

	// Token: 0x0400435B RID: 17243
	public const string crewAbilityActiveVFX = "Bundles/VFX/FX_SWAT_UI/SW_FX_UI_Crew_Ability_Active";

	// Token: 0x0400435C RID: 17244
	public const string spiritRevealVFX = "Bundles/VFX/FX_SWAT_UI/SW_FX_UI_CrewUpgrade";

	// Token: 0x0400435D RID: 17245
	public const string gachaBackgroundVFX = "Bundles/VFX/FX_SWAT_UI/FX_UI_Gacha_BG_0{0}";

	// Token: 0x0400435E RID: 17246
	public const string relicOpenPrefab = "Bundles/VFX/FX_SWAT_Misc/Gacha_Crate_Crew_0{0}";

	// Token: 0x0400435F RID: 17247
	public const string weaponOpenPrefab = "Bundles/VFX/FX_SWAT_Misc/Gacha_Crate_Weapon_0{0}";

	// Token: 0x04004360 RID: 17248
	public const string gearOpenPrefab = "Bundles/VFX/FX_SWAT_Misc/Gacha_Crate_Armor_0{0}";

	// Token: 0x04004361 RID: 17249
	public const string componentOpenPrefab = "Bundles/VFX/FX_SWAT_Misc/Gacha_Crate_Crystal_0{0}";

	// Token: 0x04004362 RID: 17250
	public const string rarityStarVFXPrefab = "Bundles/VFX/FX_SWAT_UI/SW_FX_UI_Star_{0}";

	// Token: 0x04004363 RID: 17251
	public const string rarityCelebrationVFXPrefab = "Bundles/VFX/FX_SWAT_UI/SW_FX_UI_EvoStarsCelebration_{0}";

	// Token: 0x04004364 RID: 17252
	public const string starFullSprite = "SWK_Icon_RarityStar_Full";

	// Token: 0x04004365 RID: 17253
	public const string starEmptySprite = "SWK_Icon_RarityStar_Empty";

	// Token: 0x04004366 RID: 17254
	public const string starGoldSprite = "SWK_Icon_RarityStar_Gold";

	// Token: 0x04004367 RID: 17255
	public const string backIconSprite = "SWK_Icon_ArrowBack";

	// Token: 0x04004368 RID: 17256
	public const string infoIconSprite = "SWK_Icon_Info";

	// Token: 0x04004369 RID: 17257
	public const string blockIconSprite = "SWK_Icon_Block";

	// Token: 0x0400436A RID: 17258
	public const string declinedIconSprite = "SWK_Icon_Declined";

	// Token: 0x0400436B RID: 17259
	public const string componentIconSprite = "SWK_Icon_Components";

	// Token: 0x0400436C RID: 17260
	public const string softCurrencySprite = "SWK_Icon_Currency_Gold";

	// Token: 0x0400436D RID: 17261
	public const string hardCurrencySprite = "SWK_Icon_Currency_MoonStone";

	// Token: 0x0400436E RID: 17262
	public const string ticketSprite = "Icon_RequisitionTicket";

	// Token: 0x0400436F RID: 17263
	public const string chatBackgroundUnselected = "SWK_BG_ListItems";

	// Token: 0x04004370 RID: 17264
	public const string chatBackgroundSelected = "SWK_BG_ListItems";

	// Token: 0x04004371 RID: 17265
	public const string spiritMissionInProgressSprite = "Icon_HourglassGray";

	// Token: 0x04004372 RID: 17266
	public const string resistanceOpportunityIcon = "SWK_Icon_Resistance";

	// Token: 0x04004373 RID: 17267
	public const string imperialOpportunityIcon = "SWK_Icon_Imperial";

	// Token: 0x04004374 RID: 17268
	public const string dailyOpportunityIcon = "SWK_Icon_TabOpportunity";

	// Token: 0x04004375 RID: 17269
	public const string spiritStatusAvailable = "SWK_Icon_CrewRun";

	// Token: 0x04004376 RID: 17270
	public const string spiritStatusInProgress = "SWK_Icon_CrewRunActive";

	// Token: 0x04004377 RID: 17271
	public const string genericAbilitySprite = "SWK_Icon_Abilities";

	// Token: 0x04004378 RID: 17272
	public const string autoattackGestureSprite = "SWK_Icon_Gesture_Tap";

	// Token: 0x04004379 RID: 17273
	public const string ultimateGestureSprite = "SWK_Icon_Gesture_Ultimate";

	// Token: 0x0400437A RID: 17274
	public const string mobilityGestureSprite = "SWK_Icon_Gesture_DoubleTap";

	// Token: 0x0400437B RID: 17275
	public const string aoeGestureSprite = "SWK_Icon_Gesture_TapHero";

	// Token: 0x0400437C RID: 17276
	public const string chargeGestureSprite = "SWK_Icon_Gesture_DragHero";

	// Token: 0x0400437D RID: 17277
	public const string passiveGestureSprite = "SWK_Icon_PartyMemberEmpty";

	// Token: 0x0400437E RID: 17278
	public const string spiritContainerIcon = "Bundles/UI/UI_Containers/Icon_Crate_Crew_0{0}.png";

	// Token: 0x0400437F RID: 17279
	public const string buttonRoundPrefix = "SWK_Button_Round_";

	// Token: 0x04004380 RID: 17280
	public const string buttonSquarePrefix = "SWK_Button_Square_";

	// Token: 0x04004381 RID: 17281
	public const string itemSlotBackground = "SWK_BG_GearSlot";

	// Token: 0x04004382 RID: 17282
	public const string itemBackground = "SWK_Frame_GearEmpty";

	// Token: 0x04004383 RID: 17283
	public const string itemRarityFrame = "SWK_Frame_Gear";

	// Token: 0x04004384 RID: 17284
	public const string itemRarityFrameGold = "SWK_Frame_GearGold";

	// Token: 0x04004385 RID: 17285
	public const string itemHighlight = "SWK_Frame_GearHighlight";

	// Token: 0x04004386 RID: 17286
	public const string componentSlotBackground = "SWK_BG_SocketSlot";

	// Token: 0x04004387 RID: 17287
	public const string componentBackground = "SWK_Frame_GearEmpty";

	// Token: 0x04004388 RID: 17288
	public const string componentRarityFrame = "SWK_Frame_Gear";

	// Token: 0x04004389 RID: 17289
	public const string componentRarityFrameGold = "SWK_Frame_GearGold";

	// Token: 0x0400438A RID: 17290
	public const string stackedRarityFrame = "SWK_Frame_Stacking";

	// Token: 0x0400438B RID: 17291
	public const string componentHighlight = "SWK_Frame_GearHighlight";

	// Token: 0x0400438C RID: 17292
	public const string abilitySlotBackground = "SWK_BG_AbilitySlot";

	// Token: 0x0400438D RID: 17293
	public const string passiveSlotBackground = "SWK_BG_PassiveAbilitySlot";

	// Token: 0x0400438E RID: 17294
	public const string componentMenuButton = "SWK_Icon_Components";

	// Token: 0x0400438F RID: 17295
	public const string itemMenuButton = "SWK_Icon_Inventory";

	// Token: 0x04004390 RID: 17296
	public const string checkboxDeselected = "SWK_BG_SmallCheckBox";

	// Token: 0x04004391 RID: 17297
	public const string checkboxSelected = "SWK_BG_SmallCheckBoxSelected";

	// Token: 0x04004392 RID: 17298
	public const string lootItemTexture = "Bundles/UI/UI_Containers/Icon_Crate_{0}_0{1}.png";

	// Token: 0x04004393 RID: 17299
	public const string spiritDeadTexture = "Bundles/UI/UI_Crew_Portraits/Icon_Status_Dead.png";

	// Token: 0x04004394 RID: 17300
	public const string spiritMissingTexture = "Bundles/UI/UI_Crew_Portraits/Icon_Status_Crew.png";

	// Token: 0x04004395 RID: 17301
	public const string battlePlansTexture = "Bundles/UI/UI_Rewards/Icon_Currency_BattlePlans.png";

	// Token: 0x04004396 RID: 17302
	public const string mysteryTileTexture = "Bundles/UI/UI_Rewards/Icon_Reward_Mystery";

	// Token: 0x04004397 RID: 17303
	public const string dailyOpportunityBadgeTexture = "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_opportunity.png";

	// Token: 0x04004398 RID: 17304
	public const string cartelOpportunityBadgeTexture = "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_cartelOpportunity.png";

	// Token: 0x04004399 RID: 17305
	public const string battleOpportunityBadgeTexture = "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_battleOpportunity.png";

	// Token: 0x0400439A RID: 17306
	public const string imperialOpportunityBadgeTexture = "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_imperialOpportunity.png";

	// Token: 0x0400439B RID: 17307
	public const string gearBlueprintOn = "Bundles/UI/UI_Crew_Portraits/Icon_BluprintGear_On.png";

	// Token: 0x0400439C RID: 17308
	public const string gearBlueprintOff = "Bundles/UI/UI_Crew_Portraits/Icon_BluprintGear_Off.png";

	// Token: 0x0400439D RID: 17309
	public const string weaponBlueprintOn = "Bundles/UI/UI_Crew_Portraits/Icon_BluprintWeapon_On.png";

	// Token: 0x0400439E RID: 17310
	public const string weaponBlueprintOff = "Bundles/UI/UI_Crew_Portraits/Icon_BluprintWeapon_Off.png";

	// Token: 0x0400439F RID: 17311
	public const bool coloredButtonSprites = false;

	// Token: 0x040043A0 RID: 17312
	public const bool ReversedStars = true;

	// Token: 0x040043A1 RID: 17313
	public const string majordomoInfluenceMenuPrefab = "Bundles/NPC/NPC_Droid_Protocol_01";

	// Token: 0x040043A2 RID: 17314
	public static bool DefaultDynamicButtonColoring = false;

	// Token: 0x040043A3 RID: 17315
	public static bool UsePixInTutorial = false;

	// Token: 0x040043A4 RID: 17316
	public static readonly eShopScreen[] ShopStates = new eShopScreen[]
	{
		eShopScreen.Featured,
		eShopScreen.Moonstones,
		eShopScreen.Gacha
	};
}
