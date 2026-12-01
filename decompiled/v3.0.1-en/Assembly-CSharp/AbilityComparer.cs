using System;
using System.Collections.Generic;

// Token: 0x02000743 RID: 1859
public class AbilityComparer : IComparer<AbilityInstance>
{
	// Token: 0x06003667 RID: 13927 RVA: 0x001322C8 File Offset: 0x001304C8
	public AbilityComparer(FusionDragDropInventory inventory)
	{
		this._inventory = inventory;
	}

	// Token: 0x06003668 RID: 13928 RVA: 0x001322D8 File Offset: 0x001304D8
	public int Compare(AbilityInstance x, AbilityInstance y)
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
			FusionDragDropInventory.eSortType sortType = this._inventory.SortType;
			int num;
			if (sortType != FusionDragDropInventory.eSortType.Slot)
			{
				if (sortType != FusionDragDropInventory.eSortType.WeaponRequirement)
				{
					if (sortType != FusionDragDropInventory.eSortType.Name)
					{
						if (sortType != FusionDragDropInventory.eSortType.Rank)
						{
							num = x.AbilityId.CompareTo(y.AbilityId);
						}
						else
						{
							num = x.Model.rank.CompareTo(y.Model.rank);
						}
					}
					else
					{
						num = GlobalStringData.GetLocalizedString(x.Model.displayName, true).CompareTo(GlobalStringData.GetLocalizedString(y.Model.displayName, true));
					}
				}
				else
				{
					num = x.Model.weaponRequirements.Count.CompareTo(y.Model.weaponRequirements.Count);
				}
			}
			else
			{
				num = x.Model.slotNumber.CompareTo(y.Model.slotNumber);
			}
			num *= ((!this._inventory.SortUp) ? -1 : 1);
			if (num == 0)
			{
				num = x.Model.abilityName.CompareTo(y.Model.abilityName);
			}
			return num;
		}
	}

	// Token: 0x04003EFC RID: 16124
	private FusionDragDropInventory _inventory;
}
