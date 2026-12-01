using System;
using System.Collections.Generic;

// Token: 0x020009EA RID: 2538
public class SpiritComparer : IComparer<SpiritInstance>
{
	// Token: 0x06004D85 RID: 19845 RVA: 0x0018E3F0 File Offset: 0x0018C5F0
	public SpiritComparer(FusionDragDropInventory inventory)
	{
		this._inventory = inventory;
	}

	// Token: 0x06004D86 RID: 19846 RVA: 0x0018E400 File Offset: 0x0018C600
	public int Compare(SpiritInstance x, SpiritInstance y)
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
			FusionDragDropInventory.eSortType sortType = this._inventory.SortType;
			switch (sortType)
			{
			case FusionDragDropInventory.eSortType.Type:
				num = x.Model.spiritType.CompareTo(y.Model.spiritType);
				break;
			case FusionDragDropInventory.eSortType.Rarity:
				break;
			default:
				switch (sortType)
				{
				case FusionDragDropInventory.eSortType.Element:
					num = x.Model.element.CompareTo(y.Model.element);
					break;
				default:
					if (sortType != FusionDragDropInventory.eSortType.UpgradeRequirements)
					{
						num = x.SpiritId.CompareTo(y.SpiritId);
					}
					else if (x.Model.evolutionResult == null && y.Model.evolutionResult != null)
					{
						num = -1;
					}
					else if (x.Model.evolutionResult != null && y.Model.evolutionResult == null)
					{
						num = 1;
					}
					else
					{
						num = -x.MissingBlueprintRequirements.CompareTo(y.MissingBlueprintRequirements);
						if (num == 0)
						{
							num = -x.MissingUpgradeRequirements.CompareTo(y.MissingUpgradeRequirements);
							if (num == 0)
							{
								num = x.IsMaxLevel.CompareTo(y.IsMaxLevel);
								if (num == 0)
								{
									num = x.Level.CompareTo(y.Level);
								}
							}
						}
					}
					break;
				case FusionDragDropInventory.eSortType.Background:
					num = x.Model.background.CompareTo(y.Model.background);
					break;
				case FusionDragDropInventory.eSortType.Status:
					num = (!x.IsOnMission).CompareTo(!y.IsOnMission);
					break;
				}
				break;
			case FusionDragDropInventory.eSortType.Level:
				num = x.Level.CompareTo(y.Level);
				break;
			}
			if (num == 0)
			{
				if (x.Model.tier != y.Model.tier)
				{
					num = x.Model.tier.CompareTo(y.Model.tier);
				}
				else if (x.Model.rarity != y.Model.rarity)
				{
					num = x.Model.rarity.CompareTo(y.Model.rarity);
				}
				else
				{
					num = x.Level.CompareTo(y.Level);
				}
			}
			return num * ((!this._inventory.SortUp) ? -1 : 1);
		}
	}

	// Token: 0x040051DB RID: 20955
	private FusionDragDropInventory _inventory;
}
