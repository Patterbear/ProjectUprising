using System;

// Token: 0x02000744 RID: 1860
public static class eFilterTypeExtensions
{
	// Token: 0x06003669 RID: 13929 RVA: 0x0013242C File Offset: 0x0013062C
	public static EquipAbilitiesController.eFilterType SlotNumberToFilterType(eSlotNumber slotNumber)
	{
		switch (slotNumber)
		{
		case eSlotNumber.Mobility:
			return EquipAbilitiesController.eFilterType.SlotMobility;
		case eSlotNumber.Charge:
			return EquipAbilitiesController.eFilterType.SlotCharge;
		case eSlotNumber.AOE:
			return EquipAbilitiesController.eFilterType.SlotAOE;
		case eSlotNumber.Ultimate:
			return EquipAbilitiesController.eFilterType.SlotUltimate;
		case eSlotNumber.Passive:
			return EquipAbilitiesController.eFilterType.SlotPassive;
		case eSlotNumber.Passive2:
			return EquipAbilitiesController.eFilterType.SlotPassive2;
		default:
			return EquipAbilitiesController.eFilterType.All;
		}
	}

	// Token: 0x0600366A RID: 13930 RVA: 0x00132470 File Offset: 0x00130670
	public static eSlotNumber FilterTypeToSlotNumber(EquipAbilitiesController.eFilterType filterType)
	{
		switch (filterType)
		{
		case EquipAbilitiesController.eFilterType.SlotMobility:
			return eSlotNumber.Mobility;
		default:
			if (filterType == EquipAbilitiesController.eFilterType.SlotAOE)
			{
				return eSlotNumber.AOE;
			}
			if (filterType == EquipAbilitiesController.eFilterType.SlotUltimate)
			{
				return eSlotNumber.Ultimate;
			}
			if (filterType == EquipAbilitiesController.eFilterType.SlotPassive)
			{
				return eSlotNumber.Passive;
			}
			if (filterType != EquipAbilitiesController.eFilterType.SlotPassive2)
			{
				return eSlotNumber.None;
			}
			return eSlotNumber.Passive2;
		case EquipAbilitiesController.eFilterType.SlotCharge:
			return eSlotNumber.Charge;
		}
	}

	// Token: 0x0600366B RID: 13931 RVA: 0x001324C4 File Offset: 0x001306C4
	public static EquipAbilitiesController.eFilterType ParseFilterType(string iconName)
	{
		switch (iconName)
		{
		case "Icon_GestureTap":
			return EquipAbilitiesController.eFilterType.SlotAutoAttack;
		case "Icon_GestureDoubleTap":
			return EquipAbilitiesController.eFilterType.SlotMobility;
		case "Icon_GestureDirectional":
			return EquipAbilitiesController.eFilterType.SlotCharge;
		case "Icon_GestureUltimate":
			return EquipAbilitiesController.eFilterType.SlotUltimate;
		case "Icon_GestureSelf":
			return EquipAbilitiesController.eFilterType.SlotAOE;
		}
		return EquipAbilitiesController.eFilterType.All;
	}

	// Token: 0x0600366C RID: 13932 RVA: 0x0013257C File Offset: 0x0013077C
	public static EquipAbilitiesController.eFilterType FilterTypeForSpirit(SpiritInstance spirit)
	{
		EquipAbilitiesController.eFilterType result = EquipAbilitiesController.eFilterType.All;
		if (spirit == null)
		{
			return result;
		}
		if (spirit.Model.equippableInAutoAttack)
		{
			result = EquipAbilitiesController.eFilterType.SlotAutoAttack;
		}
		else if (spirit.Model.EquippableInSlot(eSlotNumber.Mobility))
		{
			result = EquipAbilitiesController.eFilterType.SlotMobility;
		}
		else if (spirit.Model.EquippableInSlot(eSlotNumber.Charge))
		{
			result = EquipAbilitiesController.eFilterType.SlotCharge;
		}
		else if (spirit.Model.EquippableInSlot(eSlotNumber.AOE))
		{
			result = EquipAbilitiesController.eFilterType.SlotAOE;
		}
		else if (spirit.Model.EquippableInSlot(eSlotNumber.Ultimate))
		{
			result = EquipAbilitiesController.eFilterType.SlotUltimate;
		}
		return result;
	}

	// Token: 0x0600366D RID: 13933 RVA: 0x00132608 File Offset: 0x00130808
	public static string GetIcon(this EquipAbilitiesController.eFilterType type)
	{
		switch (type)
		{
		case EquipAbilitiesController.eFilterType.SlotAutoAttack:
			return "Icon_GestureTap";
		case EquipAbilitiesController.eFilterType.SlotMobility:
			return "Icon_GestureDoubleTap";
		default:
			if (type != EquipAbilitiesController.eFilterType.SlotUltimate)
			{
				return "Icon_Spirits";
			}
			return "Icon_GestureUltimate";
		case EquipAbilitiesController.eFilterType.SlotCharge:
			return "Icon_GestureDirectional";
		case EquipAbilitiesController.eFilterType.SlotAOE:
			return "Icon_GestureSelf";
		}
	}

	// Token: 0x0600366E RID: 13934 RVA: 0x00132670 File Offset: 0x00130870
	public static string GetName(this EquipAbilitiesController.eFilterType type)
	{
		switch (type)
		{
		case EquipAbilitiesController.eFilterType.SlotAutoAttack:
			return eSlotNumberExtensions.GetAutoAttackLocalizedString();
		case EquipAbilitiesController.eFilterType.SlotMobility:
			return eSlotNumber.Mobility.GetLocalizedLabelForSlot();
		default:
			if (type != EquipAbilitiesController.eFilterType.SlotUltimate)
			{
				return "Icon_Spirits";
			}
			return eSlotNumber.Ultimate.GetLocalizedLabelForSlot();
		case EquipAbilitiesController.eFilterType.SlotCharge:
			return eSlotNumber.Charge.GetLocalizedLabelForSlot();
		case EquipAbilitiesController.eFilterType.SlotAOE:
			return eSlotNumber.AOE.GetLocalizedLabelForSlot();
		}
	}
}
