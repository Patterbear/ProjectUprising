using System;

// Token: 0x02000587 RID: 1415
public static class EquipmentSlotExtensions
{
	// Token: 0x06002DDC RID: 11740 RVA: 0x00109B90 File Offset: 0x00107D90
	public static string GetDefaultSpriteName(this Equipment.eSlot slot)
	{
		switch (slot)
		{
		case Equipment.eSlot.Chest:
			return "Icon_EmptyChest";
		case Equipment.eSlot.Leg:
			return "Icon_EmptyLowerbody";
		case Equipment.eSlot.Glove:
			return "Icon_EmptyGloves";
		case Equipment.eSlot.Helm:
		case Equipment.eSlot.Head:
			return "Icon_EmptyHelm";
		case Equipment.eSlot.Weapon:
			return "Icon_EmptyWeapon";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06002DDD RID: 11741 RVA: 0x00109BE8 File Offset: 0x00107DE8
	public static string GetNameString(this eItemSlot slot)
	{
		return "ID_UI_ITEM_SLOT_" + slot.ToString().ToUpper();
	}
}
