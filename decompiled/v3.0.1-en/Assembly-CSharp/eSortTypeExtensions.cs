using System;

// Token: 0x020009C6 RID: 2502
public static class eSortTypeExtensions
{
	// Token: 0x06004BE0 RID: 19424 RVA: 0x00186D80 File Offset: 0x00184F80
	public static FusionDragDropInventory.eSortType ParseSortType(string val)
	{
		switch (val)
		{
		case "ID_UIPREFAB_Type":
			return FusionDragDropInventory.eSortType.Type;
		case "ID_UIPREFAB_Element":
			return FusionDragDropInventory.eSortType.Element;
		case "ID_UIPREFAB_Level":
			return FusionDragDropInventory.eSortType.Level;
		case "ID_UIPREFAB_Name":
			return FusionDragDropInventory.eSortType.Name;
		case "ID_UIPREFAB_AbilityPower":
			return FusionDragDropInventory.eSortType.AbilityPower;
		case "ID_UIPREFAB_FeedPower":
			return FusionDragDropInventory.eSortType.FeedPower;
		case "ID_UIPREFAB_Class":
			return FusionDragDropInventory.eSortType.Class;
		case "ID_UIPREFAB_SpiritCost":
			return FusionDragDropInventory.eSortType.SpiritCost;
		case "ID_UIPREFAB_Background":
			return FusionDragDropInventory.eSortType.Background;
		case "ID_UIPREFAB_Status":
			return FusionDragDropInventory.eSortType.Status;
		case "ID_UIPREFAB_Slot":
			return FusionDragDropInventory.eSortType.Slot;
		case "ID_UIPREFAB_WeaponRequirement":
			return FusionDragDropInventory.eSortType.WeaponRequirement;
		case "ID_UI_ITEM_SLOT_CHEST":
			return FusionDragDropInventory.eSortType.Chest;
		case "ID_UI_ITEM_SLOT_LEG":
			return FusionDragDropInventory.eSortType.Legs;
		case "ID_UI_ITEM_SLOT_GLOVE":
			return FusionDragDropInventory.eSortType.Gloves;
		case "ID_UI_ITEM_SLOT_HELM":
			return FusionDragDropInventory.eSortType.Head;
		case "ID_UI_ITEM_SLOT_WEAPON":
			return FusionDragDropInventory.eSortType.Weapon;
		case "ID_UI_Back":
			return FusionDragDropInventory.eSortType.Utility;
		case "ID_UIPREFAB_MATERIAL":
			return FusionDragDropInventory.eSortType.Material;
		case "ID_UIPREFAB_CRYSTAL":
			return FusionDragDropInventory.eSortType.Crystal;
		case "ID_UIPREFAB_FRAGMENT":
			return FusionDragDropInventory.eSortType.Fragment;
		case "ID_UIPREFAB_UPGRADEREQS":
			return FusionDragDropInventory.eSortType.UpgradeRequirements;
		case "ID_UIPREFAB_RANK":
			return FusionDragDropInventory.eSortType.Rank;
		}
		return FusionDragDropInventory.eSortType.Rarity;
	}

	// Token: 0x06004BE1 RID: 19425 RVA: 0x00186F9C File Offset: 0x0018519C
	public static string GetStringID(this FusionDragDropInventory.eSortType type)
	{
		switch (type)
		{
		case FusionDragDropInventory.eSortType.Type:
			return "ID_UIPREFAB_Type";
		default:
			return "ID_UIPREFAB_Rarity";
		case FusionDragDropInventory.eSortType.Class:
			return "ID_UIPREFAB_Class";
		case FusionDragDropInventory.eSortType.Level:
			return "ID_UIPREFAB_Level";
		case FusionDragDropInventory.eSortType.Name:
			return "ID_UIPREFAB_Name";
		case FusionDragDropInventory.eSortType.AbilityPower:
			return "ID_UIPREFAB_AbilityPower";
		case FusionDragDropInventory.eSortType.FeedPower:
			return "ID_UIPREFAB_FeedPower";
		case FusionDragDropInventory.eSortType.Element:
			return "ID_UIPREFAB_Element";
		case FusionDragDropInventory.eSortType.SpiritCost:
			return "ID_UIPREFAB_SpiritCost";
		case FusionDragDropInventory.eSortType.Background:
			return "ID_UIPREFAB_Background";
		case FusionDragDropInventory.eSortType.Status:
			return "ID_UIPREFAB_Status";
		case FusionDragDropInventory.eSortType.Chest:
			return "ID_UI_ITEM_SLOT_CHEST";
		case FusionDragDropInventory.eSortType.Legs:
			return "ID_UI_ITEM_SLOT_LEG";
		case FusionDragDropInventory.eSortType.Gloves:
			return "ID_UI_ITEM_SLOT_GLOVE";
		case FusionDragDropInventory.eSortType.Head:
			return "ID_UI_ITEM_SLOT_HELM";
		case FusionDragDropInventory.eSortType.Weapon:
			return "ID_UI_ITEM_SLOT_WEAPON";
		case FusionDragDropInventory.eSortType.Utility:
			return "ID_UI_Back";
		case FusionDragDropInventory.eSortType.Slot:
			return "ID_UIPREFAB_Slot";
		case FusionDragDropInventory.eSortType.WeaponRequirement:
			return "ID_UIPREFAB_WeaponRequirement";
		case FusionDragDropInventory.eSortType.Material:
			return "ID_UIPREFAB_MATERIAL";
		case FusionDragDropInventory.eSortType.Crystal:
			return "ID_UIPREFAB_CRYSTAL";
		case FusionDragDropInventory.eSortType.Fragment:
			return "ID_UIPREFAB_FRAGMENT";
		case FusionDragDropInventory.eSortType.UpgradeRequirements:
			return "ID_UIPREFAB_UPGRADEREQS";
		case FusionDragDropInventory.eSortType.Rank:
			return "ID_UIPREFAB_RANK";
		}
	}
}
