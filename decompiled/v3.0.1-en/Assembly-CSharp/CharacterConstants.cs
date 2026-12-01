using System;
using UnityEngine;

// Token: 0x02000724 RID: 1828
public static class CharacterConstants
{
	// Token: 0x060035BC RID: 13756 RVA: 0x0012F028 File Offset: 0x0012D228
	public static float GetWeaponScale(eClass classId, eGender gender)
	{
		if (classId == eClass.Player && gender == eGender.Male)
		{
			return 1f;
		}
		if (classId == eClass.Player && gender == eGender.Female)
		{
			return 0.75f;
		}
		return 1f;
	}

	// Token: 0x060035BD RID: 13757 RVA: 0x0012F064 File Offset: 0x0012D264
	public static FusionAudio.eEvent GetReviveSound(eClass characterClass, eGender gender)
	{
		if (characterClass == eClass.Player)
		{
			return (gender != eGender.Female) ? FusionAudio.eEvent.SFX_Revive : FusionAudio.eEvent.SFX_Revive;
		}
		return FusionAudio.eEvent.None;
	}

	// Token: 0x060035BE RID: 13758 RVA: 0x0012F088 File Offset: 0x0012D288
	public static FusionAudio.eEvent GetDungeonStartOrEndSound(eClass characterClass, eGender gender, bool isStart)
	{
		if (characterClass != eClass.Player)
		{
			return FusionAudio.eEvent.None;
		}
		if (gender == eGender.Female)
		{
			return (!isStart) ? FusionAudio.eEvent.SFX_Dungeon_End : FusionAudio.eEvent.SFX_Dungeon_Start;
		}
		return (!isStart) ? FusionAudio.eEvent.SFX_Dungeon_End : FusionAudio.eEvent.SFX_Dungeon_Start;
	}

	// Token: 0x060035BF RID: 13759 RVA: 0x0012F0C8 File Offset: 0x0012D2C8
	public static void GetItemFlippyDetails(ItemInstance item, out string name, out FusionAudio.eEvent audio)
	{
		name = string.Empty;
		audio = FusionAudio.eEvent.SFX_Loot_Chainmail;
		if (item.Model.itemType == eItemType.Equipment)
		{
			if (item.Model.slot == eItemSlot.Weapon)
			{
				name = "Weapon_";
				audio = FusionAudio.eEvent.SFX_Loot_MetalHelm;
			}
			else
			{
				name = "Armor_";
				audio = FusionAudio.eEvent.SFX_Loot_Chainmail;
			}
		}
		else
		{
			name = "Other_";
			audio = FusionAudio.eEvent.SFX_Loot_MetalHelm;
		}
		name += Mathf.Clamp(item.Model.DisplayRarity, 1, 5).ToString();
	}

	// Token: 0x04003DE5 RID: 15845
	public const eClass DefaultClass = eClass.Player;

	// Token: 0x04003DE6 RID: 15846
	private const float MaleWeaponScale = 1f;

	// Token: 0x04003DE7 RID: 15847
	private const float FemaleWeaponScale = 0.75f;

	// Token: 0x04003DE8 RID: 15848
	public const float numElementBonuses = 2f;

	// Token: 0x04003DE9 RID: 15849
	public static readonly bool CharactersHaveBackpack = true;

	// Token: 0x04003DEA RID: 15850
	public static readonly bool CharactersHaveArmorDye = false;

	// Token: 0x04003DEB RID: 15851
	public static eClass[] AvailableCharacterClasses = new eClass[]
	{
		eClass.Player
	};

	// Token: 0x04003DEC RID: 15852
	public static readonly bool UseAbilitiesFromRecord = true;

	// Token: 0x04003DED RID: 15853
	public static readonly bool UseDefaultGearForFirstTimeCustomize = true;

	// Token: 0x04003DEE RID: 15854
	public static readonly string CharacterDefaultFirstname = "New";

	// Token: 0x04003DEF RID: 15855
	public static readonly string CharacterDefaultLastname = "Character";

	// Token: 0x04003DF0 RID: 15856
	public static string HealthFlippyVFXPrefab = "Bundles/VFX/FX_SWAT_Misc/FX_HealthReceive";

	// Token: 0x04003DF1 RID: 15857
	public static string ManaFlippyVFXPrefab = "Bundles/VFX/FX_ManaReceive";
}
