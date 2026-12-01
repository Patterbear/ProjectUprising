using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000735 RID: 1845
public static class Leaderboards
{
	// Token: 0x060035E7 RID: 13799 RVA: 0x0012FEA8 File Offset: 0x0012E0A8
	private static bool ShouldReport(string leaderboardName, int score)
	{
		if (Leaderboards._lastReportedScore.ContainsKey(leaderboardName) && Leaderboards._lastReportedScore[leaderboardName] >= score)
		{
			return false;
		}
		Leaderboards._lastReportedScore[leaderboardName] = score;
		return true;
	}

	// Token: 0x060035E8 RID: 13800 RVA: 0x0012FEE8 File Offset: 0x0012E0E8
	public static void TryReport(string key, int score)
	{
		if (Leaderboards.ShouldReport(key, score))
		{
			Debug.Log(string.Concat(new object[]
			{
				"Reporting ",
				key,
				": ",
				score
			}));
			Hub.Instance.GetManager<FusionGameStatsManager>().UpdateStat(key, score);
		}
	}

	// Token: 0x060035E9 RID: 13801 RVA: 0x0012FF40 File Offset: 0x0012E140
	public static void ReportOffenseDefensePowerAndItemScores()
	{
		if (CharacterManager.Instance == null || CharacterManager.Instance.CurrentCharacter == null || null == global::PlayerManager.LocalPlayerGameObject())
		{
			return;
		}
		ItemInventoryComponent component = global::PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
		Leaderboards.TryReport("best_character", component.GetEquippedItemScore());
		StatsComponent component2 = global::PlayerManager.LocalPlayerGameObject().GetComponent<StatsComponent>();
		if (component2 != null)
		{
			Leaderboards.TryReport("meta_power", component2.GetCurrentMetaPower(eDamageType.None, 1));
		}
	}

	// Token: 0x060035EA RID: 13802 RVA: 0x0012FFBC File Offset: 0x0012E1BC
	public static void ReportSpiritScore()
	{
		if (CharacterManager.Instance == null || CharacterManager.Instance.CurrentCharacter == null || null == global::PlayerManager.LocalPlayerGameObject())
		{
			return;
		}
		SpiritInventoryComponent component = global::PlayerManager.LocalPlayerGameObject().GetComponent<SpiritInventoryComponent>();
		if (null == component)
		{
			return;
		}
		float num = 0f;
		List<SpiritInstance> mutableSpiritInventory = component.GetMutableSpiritInventory();
		for (int i = 0; i < mutableSpiritInventory.Count; i++)
		{
			num += mutableSpiritInventory[0].Power;
		}
		Leaderboards.TryReport("best_crew", (int)num);
	}

	// Token: 0x060035EB RID: 13803 RVA: 0x0013004C File Offset: 0x0012E24C
	public static void ReportArmoryStats()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord == null)
		{
			return;
		}
		Leaderboards.TryReport("different_crew_found", currentRecord.ArmoryRecord.DiscoveredCrewCount);
		Leaderboards.TryReport("different_weapons_found", currentRecord.ArmoryRecord.DiscoveredWeaponCount);
		int[] array = new int[10];
		bool flag = false;
		foreach (SecureCharacterRecordEntryArmory.ArmorySet armorySet in currentRecord.ArmoryRecord.Sets.Values)
		{
			ArmorySetModel armorySet2 = armorySet.armorySet;
			if (armorySet2.Rarity != -1)
			{
				if (armorySet.Status >= SecureCharacterRecordEntryArmory.eArmorySetStatus.Completed && armorySet2.Type == ArmorySetModel.eArmorySetType.Armor)
				{
					array[armorySet2.Rarity]++;
				}
				if (!flag)
				{
					if (armorySet2.Type == ArmorySetModel.eArmorySetType.Weapon && (armorySet2.GetMainItem() as ItemModel).itemArt.weaponVariety == eWeaponVariety.Lightsaber)
					{
						flag = true;
					}
				}
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (i <= 6)
			{
				Leaderboards.TryReport(string.Format("{0}star_set_completed", i + 1), array[i]);
			}
		}
		if (flag)
		{
			Leaderboards.TryReport("has_lightsaber", 1);
		}
	}

	// Token: 0x060035EC RID: 13804 RVA: 0x001301C0 File Offset: 0x0012E3C0
	public static void ReportAbilityStats()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord == null)
		{
			return;
		}
		Leaderboards.TryReport("full_ability_loadout", (currentRecord.AbilitiesRecord.NumEquippedAbilities() != 6) ? 0 : 1);
		Leaderboards.TryReport("force_trained", (currentRecord.AbilitiesRecord.abilities.Find((AbilityInstance ability) => ability != null && ability.Model != null && ability.Model.MainSet != null && ability.Model.MainSet.MetaSet != null && ability.Model.MainSet.MetaSet.isLegendary) == null) ? 0 : 1);
	}

	// Token: 0x060035ED RID: 13805 RVA: 0x00130240 File Offset: 0x0012E440
	public static void ReportStoryProgress(int act)
	{
		Leaderboards.TryReport("act", act);
	}

	// Token: 0x060035EE RID: 13806 RVA: 0x00130250 File Offset: 0x0012E450
	public static void ReportCrewLost()
	{
		Leaderboards.TryReport("crew_lost", 1);
	}

	// Token: 0x060035EF RID: 13807 RVA: 0x00130260 File Offset: 0x0012E460
	public static void ReportCustomAppearance()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord == null)
		{
			return;
		}
		Leaderboards.TryReport("custom_appearance", (!(currentRecord.CustomizationRecord.vanitySet != null)) ? 0 : 1);
	}

	// Token: 0x04003EAF RID: 16047
	private const string kBestEquippedCharacterKey = "best_character";

	// Token: 0x04003EB0 RID: 16048
	private const string kBestCrewKey = "best_crew";

	// Token: 0x04003EB1 RID: 16049
	private const string kMetapowerKey = "meta_power";

	// Token: 0x04003EB2 RID: 16050
	private const string kCrewLostKey = "crew_lost";

	// Token: 0x04003EB3 RID: 16051
	private const string kCustomAppearanceKey = "custom_appearance";

	// Token: 0x04003EB4 RID: 16052
	private const string kFullAbilityLoadoutKey = "full_ability_loadout";

	// Token: 0x04003EB5 RID: 16053
	private const string kCurrentActKey = "act";

	// Token: 0x04003EB6 RID: 16054
	private const string kSetCompletedKey = "{0}star_set_completed";

	// Token: 0x04003EB7 RID: 16055
	private const string kDifferentCrewFoundKey = "different_crew_found";

	// Token: 0x04003EB8 RID: 16056
	private const string kDifferentWeaponsFoundKey = "different_weapons_found";

	// Token: 0x04003EB9 RID: 16057
	private const string kForceAbilityTrainedKey = "force_trained";

	// Token: 0x04003EBA RID: 16058
	private const string kHasLightsaberKey = "has_lightsaber";

	// Token: 0x04003EBB RID: 16059
	private static Dictionary<string, int> _lastReportedScore = new Dictionary<string, int>();
}
