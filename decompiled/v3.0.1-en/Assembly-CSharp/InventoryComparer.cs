using System;
using System.Collections.Generic;

// Token: 0x020009D4 RID: 2516
public class InventoryComparer : IComparer<ItemInstance>
{
	// Token: 0x06004CB6 RID: 19638 RVA: 0x0018A4FC File Offset: 0x001886FC
	public InventoryComparer(FusionDragDropInventory inventory)
	{
		this._inventory = inventory;
	}

	// Token: 0x06004CB7 RID: 19639 RVA: 0x0018A50C File Offset: 0x0018870C
	public int Compare(ItemInstance x, ItemInstance y)
	{
		if (x == null)
		{
			if (y == null)
			{
				return 0;
			}
			return -1;
		}
		else
		{
			if (y == null)
			{
				return 1;
			}
			int num = 0;
			switch (this._inventory.SortType)
			{
			case FusionDragDropInventory.eSortType.Type:
				if (x.isComponent() && y.isComponent())
				{
					string text = (!x.isFragment()) ? x.Model.itemTags[0].internalName : x.Model.itemName;
					string strB = (!y.isFragment()) ? y.Model.itemTags[0].internalName : y.Model.itemName;
					num = text.CompareTo(strB);
				}
				else if (!x.isComponent() && !y.isComponent())
				{
					num = x.Model.itemArt.slot.CompareTo(y.Model.itemArt.slot);
				}
				if (num == 0)
				{
					num = this.CompareRarity(x, y);
				}
				goto IL_353;
			case FusionDragDropInventory.eSortType.Rarity:
				num = this.CompareRarity(x, y);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Class:
				num = x.Model.classRequirement.CompareTo(y.Model.classRequirement);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Level:
				num = x.PowerUpLevel.CompareTo(y.PowerUpLevel);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Name:
				num = GlobalStringData.GetLocalizedString(x.Model.displayName, true).CompareTo(GlobalStringData.GetLocalizedString(y.Model.displayName, true));
				goto IL_353;
			case FusionDragDropInventory.eSortType.Chest:
				num = this.CompareItemEquipSlot(x, y, eItemSlot.Chest);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Legs:
				num = this.CompareItemEquipSlot(x, y, eItemSlot.Leg);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Gloves:
				num = this.CompareItemEquipSlot(x, y, eItemSlot.Glove);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Head:
				num = this.CompareItemEquipSlot(x, y, eItemSlot.Helm);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Weapon:
				num = this.CompareItemEquipSlot(x, y, eItemSlot.Weapon);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Utility:
				num = this.CompareItemEquipSlot(x, y, eItemSlot.Utility);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Material:
				num = this.CompareComponentType(x, y, eItemType.Material);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Crystal:
				num = this.CompareComponentType(x, y, eItemType.Gem);
				goto IL_353;
			case FusionDragDropInventory.eSortType.Fragment:
				num = this.CompareComponentType(x, y, eItemType.Fragment);
				goto IL_353;
			case FusionDragDropInventory.eSortType.UpgradeRequirements:
				if (x.Model.evolutionResult == null && y.Model.evolutionResult != null)
				{
					num = -1;
				}
				else if (x.Model.evolutionResult != null && y.Model.evolutionResult == null)
				{
					num = 1;
				}
				else
				{
					num = -x.MissingUpgradeRequirements.CompareTo(y.MissingUpgradeRequirements);
					if (num == 0)
					{
						num = x.IsMaxLevel.CompareTo(y.IsMaxLevel);
						if (num == 0)
						{
							num = x.PowerUpLevel.CompareTo(y.PowerUpLevel);
						}
					}
				}
				goto IL_353;
			}
			num = x.ItemId.CompareTo(y.ItemId);
			IL_353:
			if (num == 0)
			{
				num = x.PowerUpLevel.CompareTo(y.PowerUpLevel);
			}
			if (this._inventory.SortType != FusionDragDropInventory.eSortType.Chest && this._inventory.SortType != FusionDragDropInventory.eSortType.Legs && this._inventory.SortType != FusionDragDropInventory.eSortType.Gloves && this._inventory.SortType != FusionDragDropInventory.eSortType.Head && this._inventory.SortType != FusionDragDropInventory.eSortType.Weapon && this._inventory.SortType != FusionDragDropInventory.eSortType.Utility && this._inventory.SortType != FusionDragDropInventory.eSortType.UpgradeRequirements)
			{
				num *= ((!this._inventory.SortUp) ? -1 : 1);
			}
			if (num == 0)
			{
				num = x.Model.itemName.CompareTo(y.Model.itemName);
			}
			return num;
		}
	}

	// Token: 0x06004CB8 RID: 19640 RVA: 0x0018A944 File Offset: 0x00188B44
	private int CompareComponentType(ItemInstance x, ItemInstance y, eItemType itemType)
	{
		int num = 0;
		if (x.Model.itemType != y.Model.itemType)
		{
			num = ((x.Model.itemType != itemType) ? ((y.Model.itemType != itemType) ? x.Model.itemType.CompareTo(y.Model.itemType) : -1) : 1);
		}
		if (num == 0)
		{
			num = -x.Model.tier.CompareTo(y.Model.tier);
			if (num == 0)
			{
				num = -x.Model.rarity.CompareTo(y.Model.rarity);
			}
		}
		return num;
	}

	// Token: 0x06004CB9 RID: 19641 RVA: 0x0018AA14 File Offset: 0x00188C14
	private int CompareItemEquipSlot(ItemInstance x, ItemInstance y, eItemSlot slot)
	{
		int num = 0;
		if (x.Model.slot != y.Model.slot)
		{
			num = ((x.Model.slot != slot) ? ((y.Model.slot != slot) ? x.Model.slot.CompareTo(y.Model.slot) : 1) : -1);
		}
		if (num == 0)
		{
			num = -x.Model.tier.CompareTo(y.Model.tier);
			if (num == 0)
			{
				num = -x.Model.rarity.CompareTo(y.Model.rarity);
			}
		}
		return num;
	}

	// Token: 0x06004CBA RID: 19642 RVA: 0x0018AAE4 File Offset: 0x00188CE4
	private int CompareRarity(ItemInstance x, ItemInstance y)
	{
		int num = x.Model.isSpecialTier.CompareTo(y.Model.isSpecialTier);
		if (num == 0 && (!x.Model.isSpecialTier || !y.Model.isSpecialTier))
		{
			num = x.Model.tier.CompareTo(y.Model.tier);
		}
		if (num == 0)
		{
			num = x.Model.rarity.CompareTo(y.Model.rarity);
		}
		return num;
	}

	// Token: 0x0400515E RID: 20830
	private FusionDragDropInventory _inventory;
}
