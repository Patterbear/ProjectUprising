using System;

// Token: 0x020009DA RID: 2522
public static class eInventoryEquipSlotTypeExtensions
{
	// Token: 0x06004CF7 RID: 19703 RVA: 0x0018BE34 File Offset: 0x0018A034
	public static eItemSlot GetEquipmentSlotEquivalent(this eInventoryEquipSlotType type)
	{
		switch (type)
		{
		case eInventoryEquipSlotType.Chest:
			return eItemSlot.Chest;
		case eInventoryEquipSlotType.Leg:
			return eItemSlot.Leg;
		case eInventoryEquipSlotType.Glove:
			return eItemSlot.Glove;
		case eInventoryEquipSlotType.Helm:
			return eItemSlot.Helm;
		case eInventoryEquipSlotType.Weapon:
			return eItemSlot.Weapon;
		case eInventoryEquipSlotType.Utility:
			return eItemSlot.Utility;
		default:
			return eItemSlot.Invalid;
		}
	}
}
