using System;

// Token: 0x02000723 RID: 1827
public static class ClassEnumExtensions
{
	// Token: 0x060035AF RID: 13743 RVA: 0x0012EE5C File Offset: 0x0012D05C
	public static string ToString(this eClass characterClass)
	{
		if (characterClass == eClass.Enemy)
		{
			return "Enemy";
		}
		if (characterClass != eClass.Player)
		{
			int num = (int)characterClass;
			return num.ToString();
		}
		return "Player";
	}

	// Token: 0x060035B0 RID: 13744 RVA: 0x0012EE94 File Offset: 0x0012D094
	public static string GetLabel(this eClass characterClass)
	{
		return string.Empty;
	}

	// Token: 0x060035B1 RID: 13745 RVA: 0x0012EE9C File Offset: 0x0012D09C
	public static string GetDescription(this eClass characterClass)
	{
		return string.Empty;
	}

	// Token: 0x060035B2 RID: 13746 RVA: 0x0012EEA4 File Offset: 0x0012D0A4
	public static ePlayerClass ToPlayerClass(this eClass characterClass)
	{
		if (characterClass != eClass.Player)
		{
			return ePlayerClass.Invalid;
		}
		return ePlayerClass.Player;
	}

	// Token: 0x060035B3 RID: 13747 RVA: 0x0012EEC8 File Offset: 0x0012D0C8
	public static EquipmentModel GetActivityEquipment(this eClass characterClass, ActivityModel activity)
	{
		if (characterClass != eClass.Player)
		{
			return null;
		}
		return null;
	}

	// Token: 0x060035B4 RID: 13748 RVA: 0x0012EEE8 File Offset: 0x0012D0E8
	public static EquipmentModel GetTreasureEquipment(this eClass characterClass, ActivityModel activity)
	{
		if (characterClass != eClass.Player)
		{
			return null;
		}
		return activity.barbarianTreasureEquipment;
	}

	// Token: 0x060035B5 RID: 13749 RVA: 0x0012EF0C File Offset: 0x0012D10C
	public static ItemModel GetDefaultWeapon(this eClass characterClass)
	{
		if (characterClass != eClass.Player)
		{
			return GlobalItemData.Instance.defaultBarbarianWeapon;
		}
		return GlobalItemData.Instance.defaultSorcererWeapon;
	}

	// Token: 0x060035B6 RID: 13750 RVA: 0x0012EF3C File Offset: 0x0012D13C
	public static string GetChargeSlotDescription(this eClass characterClass)
	{
		return "ID_UI_ABILITY_TAP_DRAG_INSTRUCTION";
	}

	// Token: 0x060035B7 RID: 13751 RVA: 0x0012EF44 File Offset: 0x0012D144
	public static string GetChargeSlotUnlockDescription(this eClass characterClass)
	{
		return "ID_UI_ABILITY_CHANNEL_SLOT_UNLOCK";
	}

	// Token: 0x060035B8 RID: 13752 RVA: 0x0012EF4C File Offset: 0x0012D14C
	public static string GetDefaultEquipmentName(this eClass characterClass, eItemSlot slot)
	{
		if (characterClass == eClass.Player)
		{
			switch (slot)
			{
			case eItemSlot.Chest:
				return "Equipment/Starter/Torso/00010";
			case eItemSlot.Leg:
				return "Equipment/Starter/Lowerbody/00010";
			case eItemSlot.Glove:
				return "Barbarian_Gloves_001";
			case eItemSlot.Helm:
				return "Barbarian_Hair_001";
			case eItemSlot.Weapon:
				return "Barbarian_Hammer_002";
			case eItemSlot.Utility:
				return "Barbarian/Utility";
			}
		}
		return string.Empty;
	}

	// Token: 0x060035B9 RID: 13753 RVA: 0x0012EFC0 File Offset: 0x0012D1C0
	public static int GetDialogueOffset(this eClass characterClass)
	{
		return 0;
	}

	// Token: 0x060035BA RID: 13754 RVA: 0x0012EFC4 File Offset: 0x0012D1C4
	public static string GetDefaultWeaponSprite(this eClass characterClass)
	{
		return "Icon_Item_Barbarian_Hammer_000";
	}
}
