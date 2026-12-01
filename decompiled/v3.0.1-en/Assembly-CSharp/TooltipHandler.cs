using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AC5 RID: 2757
public class TooltipHandler : TooltipHandlerBase
{
	// Token: 0x06005477 RID: 21623 RVA: 0x001B3A50 File Offset: 0x001B1C50
	private void OnDestroy()
	{
		if (TooltipHandler._tooltipObj != null)
		{
			UnityEngine.Object.Destroy(TooltipHandler._tooltipObj);
			Assets.Unload("UIPrefabs/General/UI_ToolTipAbilityEmpty_Container");
		}
	}

	// Token: 0x06005478 RID: 21624 RVA: 0x001B3A78 File Offset: 0x001B1C78
	protected override bool ShowTooltipInternal()
	{
		if (TooltipHandler._tooltipObj != null)
		{
			return false;
		}
		switch (this._tooltipType)
		{
		case TooltipHandler.eTooltipType.Spirit:
			this.ShowTooltip<SpiritInstance>("UIPrefabs/General/UI_ToolTipSpirit_Container");
			break;
		case TooltipHandler.eTooltipType.Ability:
			this.ShowTooltip<AbilityModel>("UIPrefabs/General/UI_ToolTipAbility_Container");
			break;
		case TooltipHandler.eTooltipType.Equipment:
			this.ShowTooltip<ItemInstance>("UIPrefabs/General/UI_ToolTipEquipment_Container");
			break;
		case TooltipHandler.eTooltipType.Gesture:
			this.ShowTooltip<eSpiritEquipSlotType>("UIPrefabs/General/UI_ToolTipAbilityEmpty_Container");
			break;
		case TooltipHandler.eTooltipType.AutoAttack:
			this.ShowTooltip<AutoAttackSetModel>("UIPrefabs/General/UI_ToolTipAbility_Container");
			break;
		case TooltipHandler.eTooltipType.Spirit_Expanded:
			this.ShowTooltip<SpiritInstance>("UIPrefabs/General/UI_ToolTipSpirit_Container");
			break;
		case TooltipHandler.eTooltipType.Component:
			this.ShowTooltip<ItemInstance>("UIPrefabs/General/UI_ToolTipEquipment_Container");
			break;
		case TooltipHandler.eTooltipType.String:
			this.ShowTooltip<string>("UIPrefabs/General/UI_ToolTipGeneric_Container");
			break;
		case TooltipHandler.eTooltipType.DailyOpportunity:
			this.ShowTooltip<EndedFusionOpportunity>("UIPrefabs/General/UI_ToolTipDailyOpportunity_Container");
			break;
		case TooltipHandler.eTooltipType.SectorBattleReward:
			this.ShowTooltip<FusionSectorBattleRedeemerPackage>("UIPrefabs/SectorMap/UI_ToolTipBattlePrize_Container");
			break;
		case TooltipHandler.eTooltipType.Tutorial:
			this.ShowTooltip<TutorialEntry>("UIPrefabs/General/UI_ToolTipTutorial_Container");
			break;
		case TooltipHandler.eTooltipType.Currency:
			this.ShowTooltip<CurrencyTooltipData>("UIPrefabs/Currency/UI_ToolTipListedCurrency_Container");
			break;
		case TooltipHandler.eTooltipType.Faction:
			this.ShowTooltip<FactionTooltipData>("UIPrefabs/Currency/UI_ToolTipListedFaction_Container");
			break;
		case TooltipHandler.eTooltipType.WeaponSet:
			this.ShowTooltip<ArmorySetModel>("UIPrefabs/General/UI_ToolTipBluePrintWeapon_Container");
			break;
		case TooltipHandler.eTooltipType.ArmorSet:
			this.ShowTooltip<ArmorySetModel>("UIPrefabs/General/UI_ToolTipBluePrintArmor_Container");
			break;
		case TooltipHandler.eTooltipType.ItemTag:
			this.ShowTooltip<ItemInstance>("UIPrefabs/General/UI_ToolTipSalvage_Container");
			break;
		case TooltipHandler.eTooltipType.Dangerous:
			this.ShowTooltip<FusionMission>("UIPrefabs/General/UI_ToolTipDangerous_Container");
			break;
		case TooltipHandler.eTooltipType.CartelInfluenceBuffs:
			this.ShowTooltip<FusionSectorBattleCartelRankReward>("UIPrefabs/SectorMap/UI_ToolTipCartelControl_Container");
			break;
		case TooltipHandler.eTooltipType.Blueprint:
			this.ShowTooltip<BlueprintModel>("UIPrefabs/Armory/UI_ToolTipBluePrint_Container");
			break;
		case TooltipHandler.eTooltipType.Element:
			this.ShowTooltip<ElementTooltipData>("UIPrefabs/Element/UI_ToolTipElementContainer");
			break;
		case TooltipHandler.eTooltipType.QuestTracker:
			this.ShowTooltip<bool>("UIPrefabs/SectorMap/UI_ToolTipQuest_Container");
			break;
		case TooltipHandler.eTooltipType.RecurringOffer:
			this.ShowTooltip<RecurringOfferTooltipData>("UIPrefabs/Currency/UI_ToolTipListedCurrency_Container");
			break;
		case TooltipHandler.eTooltipType.FactionRankReward:
			this.ShowTooltip<FusionFactionRankReward>("UIPrefabs/Factions/UI_ToolTip_FactionRewards_Container");
			break;
		}
		return true;
	}

	// Token: 0x06005479 RID: 21625 RVA: 0x001B3C78 File Offset: 0x001B1E78
	protected override void HideTooltipInternal()
	{
		TooltipHandler.HideTooltip();
	}

	// Token: 0x0600547A RID: 21626 RVA: 0x001B3C80 File Offset: 0x001B1E80
	private void ShowTooltip<T>(string prefabPath)
	{
		ITooltippable<T> tooltippable = base.GetComponentInParent(typeof(ITooltippable<T>)) as ITooltippable<T>;
		if (tooltippable != null && tooltippable.TooltipData != null)
		{
			GameObject gameObject = Assets.Load<GameObject>(prefabPath);
			TooltipHandler._tooltipObj = NGUITools.AddChild(UIDragDropRoot.root.gameObject, gameObject);
			Assets.Unload(gameObject);
			GameUtils.ChangeChildrenLayers(TooltipHandler._tooltipObj, "Front");
			ITooltipController<T> tooltipController = TooltipHandler._tooltipObj.GetComponent(typeof(ITooltipController<T>)) as ITooltipController<T>;
			tooltipController.SetTooltipData(tooltippable.TooltipData);
			tooltipController.SetTooltipPosition((!(this.tooltipLocation != null)) ? base.gameObject : this.tooltipLocation);
			tooltippable.OnTooltipped(tooltipController);
		}
	}

	// Token: 0x0600547B RID: 21627 RVA: 0x001B3D40 File Offset: 0x001B1F40
	private static void HideTooltip()
	{
		if (TooltipHandler._tooltipObj != null)
		{
			UnityEngine.Object.Destroy(TooltipHandler._tooltipObj);
			Assets.Unload("UIPrefabs/General/UI_ToolTipAbilityEmpty_Container");
			TooltipHandler._tooltipObj = null;
		}
	}

	// Token: 0x04005909 RID: 22793
	public TooltipHandler.eTooltipType _tooltipType;

	// Token: 0x0400590A RID: 22794
	public GameObject tooltipLocation;

	// Token: 0x0400590B RID: 22795
	private static GameObject _tooltipObj;

	// Token: 0x02000AC6 RID: 2758
	public enum eTooltipType
	{
		// Token: 0x0400590D RID: 22797
		Spirit,
		// Token: 0x0400590E RID: 22798
		Ability,
		// Token: 0x0400590F RID: 22799
		Equipment,
		// Token: 0x04005910 RID: 22800
		Gesture,
		// Token: 0x04005911 RID: 22801
		AutoAttack,
		// Token: 0x04005912 RID: 22802
		Spirit_Expanded,
		// Token: 0x04005913 RID: 22803
		Component,
		// Token: 0x04005914 RID: 22804
		String,
		// Token: 0x04005915 RID: 22805
		DailyOpportunity,
		// Token: 0x04005916 RID: 22806
		SectorBattleReward,
		// Token: 0x04005917 RID: 22807
		Tutorial,
		// Token: 0x04005918 RID: 22808
		Currency,
		// Token: 0x04005919 RID: 22809
		Faction,
		// Token: 0x0400591A RID: 22810
		WeaponSet,
		// Token: 0x0400591B RID: 22811
		ArmorSet,
		// Token: 0x0400591C RID: 22812
		ItemTag,
		// Token: 0x0400591D RID: 22813
		Dangerous,
		// Token: 0x0400591E RID: 22814
		CartelInfluenceBuffs,
		// Token: 0x0400591F RID: 22815
		Blueprint,
		// Token: 0x04005920 RID: 22816
		Element,
		// Token: 0x04005921 RID: 22817
		QuestTracker,
		// Token: 0x04005922 RID: 22818
		RecurringOffer,
		// Token: 0x04005923 RID: 22819
		FactionRankReward
	}
}
