using System;
using System.Reflection;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AD7 RID: 2775
public class TutorialUtils
{
	// Token: 0x060054D3 RID: 21715 RVA: 0x001B5D9C File Offset: 0x001B3F9C
	public static TutorialUtils.SelectionResult SelectCartButton(object cartButton, int desiredType)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		RelicCartUI relicCartUI = cartButton as RelicCartUI;
		if (relicCartUI != null && relicCartUI.MachineModel.CurrencyType == (ProfileManager.eCurrencyType)desiredType)
		{
			empty.selected = relicCartUI;
		}
		return empty;
	}

	// Token: 0x060054D4 RID: 21716 RVA: 0x001B5DDC File Offset: 0x001B3FDC
	public static TutorialUtils.SelectionResult SelectOpenSystemBanner(object starSystemBanner, int index)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		if (starSystemBanner != null)
		{
			SystemIconUIController systemIconUIController = starSystemBanner as SystemIconUIController;
			FusionStarSystem mapElement = systemIconUIController.MapElement;
			if (mapElement.FreedomRating < mapElement.MaxFreedomRating && mapElement.FreedomRating > 0U)
			{
				SectorMapLocator componentInParent = systemIconUIController.GetComponentInParent<SectorMapLocator>();
				UIScrollView componentInParent2 = componentInParent.GetComponentInParent<UIScrollView>();
				componentInParent2.transform.localPosition = -componentInParent.transform.localPosition;
				systemIconUIController.ForceUpdateSize();
				empty.selected = systemIconUIController;
				empty.extraData = new string[]
				{
					mapElement.DisplayName,
					mapElement.FreedomRating.ToString(),
					mapElement.MaxFreedomRating.ToString()
				};
			}
		}
		return empty;
	}

	// Token: 0x060054D5 RID: 21717 RVA: 0x001B5E94 File Offset: 0x001B4094
	public static TutorialUtils.SelectionResult SelectSocialSpace(object listedSS, int index)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		string b = index + "_";
		if (listedSS != null && (listedSS as ListedSocialSpaceUIComponent).MapElement.Id == b)
		{
			empty.selected = (listedSS as ListedSocialSpaceUIComponent).gameObject;
		}
		return empty;
	}

	// Token: 0x060054D6 RID: 21718 RVA: 0x001B5EEC File Offset: 0x001B40EC
	public static TutorialUtils.SelectionResult SelectQuestLine(object listedQuest, int questType)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		if (listedQuest != null && (listedQuest as ListedQuestLineUI).questLine.Type == (QuestLine.eType)questType)
		{
			empty.selected = (listedQuest as ListedQuestLineUI).gameObject;
		}
		return empty;
	}

	// Token: 0x060054D7 RID: 21719 RVA: 0x001B5F30 File Offset: 0x001B4130
	public static TutorialUtils.SelectionResult SelectWorldBanner(object worldBanner, int worldType)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		WorldBannerUIComponent worldBannerUIComponent = worldBanner as WorldBannerUIComponent;
		if (worldBannerUIComponent != null && worldBannerUIComponent.MapElement != null && worldBannerUIComponent.MapElement.WorldType == (eFusionWorldType)worldType)
		{
			empty.selected = worldBannerUIComponent.gameObject;
		}
		return empty;
	}

	// Token: 0x060054D8 RID: 21720 RVA: 0x001B5F80 File Offset: 0x001B4180
	public static TutorialUtils.SelectionResult SelectBanner(object banner, int index)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		string b = index + "_";
		if (banner != null)
		{
			FieldInfo field = banner.GetType().GetField("_mapElement", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				MapElementBase mapElementBase = field.GetValue(banner) as MapElementBase;
				if (mapElementBase != null && mapElementBase.Id == b)
				{
					empty.selected = (banner as MonoBehaviour).gameObject;
				}
			}
		}
		return empty;
	}

	// Token: 0x060054D9 RID: 21721 RVA: 0x001B5FFC File Offset: 0x001B41FC
	public static TutorialUtils.SelectionResult SelectAbilityFromGearInfo(object gearInfo, int index)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		AbilityGearController abilityGearController = gearInfo.GetType().GetField("gearController").GetValue(gearInfo) as AbilityGearController;
		empty.selected = ((abilityGearController.GearInstance.AbilityId != index) ? null : abilityGearController.gameObject);
		return empty;
	}

	// Token: 0x060054DA RID: 21722 RVA: 0x001B6050 File Offset: 0x001B4250
	public static TutorialUtils.SelectionResult SelectItemFromGearInfo(object gearInfo, int index)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		InventoryItemController inventoryItemController = gearInfo.GetType().GetField("gearController").GetValue(gearInfo) as InventoryItemController;
		empty.selected = ((inventoryItemController.GearInstance.GearModel.GetId() != index) ? null : inventoryItemController.gameObject);
		return empty;
	}

	// Token: 0x060054DB RID: 21723 RVA: 0x001B60AC File Offset: 0x001B42AC
	public static TutorialUtils.SelectionResult SelectAbilityFromGameObject(GameObject abilityGO, int index)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		MerchantAbilityController merchantAbilityController = (!(abilityGO != null)) ? null : abilityGO.GetComponent<MerchantAbilityController>();
		empty.selected = ((!(merchantAbilityController == null) && merchantAbilityController.Item.Item != null) ? (((merchantAbilityController.Item.Item as AbilityModel).GetId() != index) ? null : merchantAbilityController.icon.gameObject) : null);
		return empty;
	}

	// Token: 0x060054DC RID: 21724 RVA: 0x001B6130 File Offset: 0x001B4330
	public static TutorialUtils.SelectionResult SelectDifficultyTab(DungeonDifficultyTab tab, int difficulty)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		empty.selected = ((tab.dungeonDifficulty != (QuestDifficulty.QuestDifficultyType)difficulty) ? null : tab.gameObject);
		return empty;
	}

	// Token: 0x060054DD RID: 21725 RVA: 0x001B6164 File Offset: 0x001B4364
	public static TutorialUtils.SelectionResult SelectCrewMemberFromGearInfo(object gearInfo, int index)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		CrewItemController crewItemController = gearInfo.GetType().GetField("gearController").GetValue(gearInfo) as CrewItemController;
		empty.selected = ((crewItemController.GearInstance.GearModel.GetId() != index) ? null : crewItemController.gameObject);
		return empty;
	}

	// Token: 0x060054DE RID: 21726 RVA: 0x001B61C0 File Offset: 0x001B43C0
	public static TutorialUtils.SelectionResult ValidateAbilityPurchase(object purchaseButton, int abilityId)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		if (!(purchaseButton as MonoBehaviour).gameObject.activeInHierarchy)
		{
			return empty;
		}
		MerchantItemDetails componentInParent = (purchaseButton as MonoBehaviour).GetComponentInParent<MerchantItemDetails>();
		if (componentInParent != null && componentInParent.Item != null && componentInParent.Item.Item != null && componentInParent.Item.Item is AbilityModel && (componentInParent.Item.Item as AbilityModel).GetId() == abilityId)
		{
			empty.selected = (purchaseButton as MonoBehaviour).gameObject;
		}
		return empty;
	}

	// Token: 0x060054DF RID: 21727 RVA: 0x001B6260 File Offset: 0x001B4460
	public static TutorialUtils.SelectionResult SelectCrewRun(object listedMission, int runID)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		SpiritMissionListedUIComponent spiritMissionListedUIComponent = listedMission as SpiritMissionListedUIComponent;
		if (spiritMissionListedUIComponent != null && spiritMissionListedUIComponent.transform.GetSiblingIndex() == runID)
		{
			empty.selected = spiritMissionListedUIComponent;
		}
		return empty;
	}

	// Token: 0x060054E0 RID: 21728 RVA: 0x001B62A0 File Offset: 0x001B44A0
	public static TutorialUtils.SelectionResult SelectRewardIcon(object icon, int rewardType)
	{
		TutorialUtils.SelectionResult empty = TutorialUtils.SelectionResult.Empty;
		if (icon != null && (icon as RewardIcon).prizeType == (PrizeData.PrizeType)rewardType)
		{
			empty.selected = (icon as RewardIcon).gameObject;
		}
		return empty;
	}

	// Token: 0x02000AD8 RID: 2776
	public struct SelectionResult
	{
		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x060054E1 RID: 21729 RVA: 0x001B62E0 File Offset: 0x001B44E0
		public static TutorialUtils.SelectionResult Empty
		{
			get
			{
				return new TutorialUtils.SelectionResult
				{
					selected = null,
					extraData = null
				};
			}
		}

		// Token: 0x04005A03 RID: 23043
		public object selected;

		// Token: 0x04005A04 RID: 23044
		public string[] extraData;
	}
}
