using System;
using System.Collections.Generic;

// Token: 0x02000926 RID: 2342
public static class ArmoryUtils
{
	// Token: 0x060046A9 RID: 18089 RVA: 0x0016C344 File Offset: 0x0016A544
	public static int GearListComparer(ICompletableGear m1, ICompletableGear m2)
	{
		ItemModel itemModel = m1.CompletableModel as ItemModel;
		ItemModel itemModel2 = m2.CompletableModel as ItemModel;
		return Array.IndexOf<eItemSlot>(ArmoryUtils.raritySlotOrder, itemModel.slot).CompareTo(Array.IndexOf<eItemSlot>(ArmoryUtils.raritySlotOrder, itemModel2.slot));
	}

	// Token: 0x060046AA RID: 18090 RVA: 0x0016C394 File Offset: 0x0016A594
	public static int GearListEquipComparer(ICompletableGear m1, ICompletableGear m2)
	{
		ItemModel itemModel = m1.CompletableModel as ItemModel;
		ItemModel itemModel2 = m2.CompletableModel as ItemModel;
		return Array.IndexOf<eItemSlot>(ArmoryUtils.raritySlotEquipOrder, itemModel.slot).CompareTo(Array.IndexOf<eItemSlot>(ArmoryUtils.raritySlotEquipOrder, itemModel2.slot));
	}

	// Token: 0x060046AB RID: 18091 RVA: 0x0016C3E4 File Offset: 0x0016A5E4
	public static void PopulateGridWithInstances(IDisplayableArmoryItem armoryItem, UIGrid grid, ref BaseItemIcon[] icons, int numIcons = 5, bool useEquipSort = false)
	{
		List<ICompletableGear> items = armoryItem.Items;
		items.RemoveAll((ICompletableGear m) => m == null);
		bool flag = armoryItem.Type == ArmorySetModel.eArmorySetType.Armor;
		if (flag)
		{
			if (useEquipSort)
			{
				items.Sort(new Comparison<ICompletableGear>(ArmoryUtils.GearListEquipComparer));
			}
			else
			{
				items.Sort(new Comparison<ICompletableGear>(ArmoryUtils.GearListComparer));
			}
		}
		if (icons == null)
		{
			icons = BaseItemIcon.Create(grid.gameObject, numIcons);
		}
		for (int i = 0; i < items.Count; i++)
		{
			NGUITools.SetActive(icons[i].gameObject, true);
			bool flag2 = false;
			if (items[i] is GearInstance)
			{
				flag2 = true;
				icons[i].SetGearInstance(items[i] as GearInstance, !flag, true, true);
			}
			else
			{
				GearModel completableModel = items[i].CompletableModel;
				if (!armoryItem.IsSlotDiscovered((armoryItem.Type != ArmorySetModel.eArmorySetType.Armor) ? i : ((int)(completableModel as ItemModel).slot)))
				{
					icons[i].SetSlot(completableModel, !flag, true);
				}
				else
				{
					icons[i].SetGearInstance(GearUtils.MakeInstance(completableModel, GearUtils.GetUIStartingLevel(completableModel)), !flag, flag2, true);
				}
			}
			icons[i].ChangeMaxLabelToCheckmark(flag2);
			if (!string.IsNullOrEmpty(armoryItem.LocationDescription))
			{
				if (icons[i].Instance == null)
				{
					if (string.IsNullOrEmpty(ArmoryUtils.itemUndiscoveredString))
					{
						ArmoryUtils.itemUndiscoveredString = GlobalStringData.GetLocalizedString("ID_UI_Undiscovered", true);
					}
					icons[i].SetTooltipString(string.Format(ArmoryUtils.itemUndiscoveredString, GlobalStringData.GetLocalizedString(armoryItem.LocationDescription, true)));
				}
				else if (!flag2)
				{
					icons[i].SetTooltipString(GlobalStringData.GetLocalizedString(icons[i].Instance.CompletableModel.DisplayName, true) + "\n\n" + GlobalStringData.GetLocalizedString(armoryItem.LocationDescription, true));
				}
			}
			else if (icons[i].Instance == null)
			{
				icons[i].SetTooltipString(null);
			}
		}
		for (int j = items.Count; j < icons.Length; j++)
		{
			NGUITools.SetActive(icons[j].gameObject, false);
		}
	}

	// Token: 0x04004C1C RID: 19484
	private static eItemSlot[] raritySlotOrder = new eItemSlot[]
	{
		eItemSlot.Helm,
		eItemSlot.Chest,
		eItemSlot.Leg,
		eItemSlot.Glove,
		eItemSlot.Utility
	};

	// Token: 0x04004C1D RID: 19485
	private static eItemSlot[] raritySlotEquipOrder = new eItemSlot[]
	{
		eItemSlot.Helm,
		eItemSlot.Utility,
		eItemSlot.Chest,
		eItemSlot.Glove,
		eItemSlot.Leg
	};

	// Token: 0x04004C1E RID: 19486
	private static string itemUndiscoveredString = string.Empty;
}
