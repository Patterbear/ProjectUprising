using System;

// Token: 0x0200020E RID: 526
public static class ArmorySetTypeExtensions
{
	// Token: 0x0600123A RID: 4666 RVA: 0x0008BE90 File Offset: 0x0008A090
	public static string GetLocalizedName(this ArmorySetModel.eArmorySetType type)
	{
		string key = string.Empty;
		switch (type)
		{
		case ArmorySetModel.eArmorySetType.Armor:
			key = "ID_UI_GEAR";
			break;
		case ArmorySetModel.eArmorySetType.Weapon:
			key = "ID_UI_Weapon";
			break;
		case ArmorySetModel.eArmorySetType.Crew:
			key = "ID_UI_CREW";
			break;
		case ArmorySetModel.eArmorySetType.Ability:
			key = "ID_UI_Abilities";
			break;
		}
		return GlobalStringData.GetLocalizedString(key, true);
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x0008BEF4 File Offset: 0x0008A0F4
	public static string GetSprite(this ArmorySetModel.eArmorySetType type)
	{
		switch (type)
		{
		case ArmorySetModel.eArmorySetType.Armor:
			return "SWK_Icon_Gear";
		case ArmorySetModel.eArmorySetType.Weapon:
			return "SWK_Icon_Offense";
		case ArmorySetModel.eArmorySetType.Crew:
			return "SWK_Icon_Crew";
		case ArmorySetModel.eArmorySetType.Ability:
			return "SWK_Icon_Ability";
		default:
			return string.Empty;
		}
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x0008BF3C File Offset: 0x0008A13C
	public static bool HasSetCompletionReward(this ArmorySetModel.eArmorySetType type)
	{
		return type == ArmorySetModel.eArmorySetType.Ability;
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x0008BF44 File Offset: 0x0008A144
	public static bool HasSlotDiscoveryReward(this ArmorySetModel.eArmorySetType type)
	{
		return type != ArmorySetModel.eArmorySetType.Ability;
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x0008BF50 File Offset: 0x0008A150
	public static bool HasSlotCompletionReward(this ArmorySetModel.eArmorySetType type)
	{
		return type != ArmorySetModel.eArmorySetType.Ability;
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x0008BF5C File Offset: 0x0008A15C
	public static int NumPerPage(this ArmorySetModel.eArmorySetType type)
	{
		return (type != ArmorySetModel.eArmorySetType.Ability) ? 6 : 1;
	}
}
