using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008FD RID: 2301
public static class MetaPowerCalculator
{
	// Token: 0x06004516 RID: 17686 RVA: 0x001672C0 File Offset: 0x001654C0
	public static int GetLocalPlayerMetaPower()
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			StatsComponent component = gameObject.GetComponent<StatsComponent>();
			if (component != null)
			{
				return component.GetCurrentMetaPower(eDamageType.None, 1);
			}
		}
		return -1;
	}

	// Token: 0x06004517 RID: 17687 RVA: 0x001672FC File Offset: 0x001654FC
	public static int GetOffense(IBasicPlayerStats stats, eElement? againstElement = null, eElement? attackElement = null, AbilityModel[] abilities = null)
	{
		float num = stats.Damage.Value;
		num *= 1f + stats.PowerRating.GetRatingValue(stats.Level);
		num *= 1f + (stats.Crit.Value + stats.CritRating.GetRatingValue(stats.Level)) * stats.CritMagnitude.Value;
		num *= stats.AttackSpeedRating.GetRatingValue(stats.Level) + stats.AttackSpeed.Value;
		num *= (0.8f + (stats.ArmorPenetrationRating.GetRatingValue(stats.Level) + stats.ArmorPenetration.Value)) / 0.8f;
		num *= 1f + stats.AbilityPowerRating.GetRatingValue(stats.Level);
		num *= 1f + stats.AccuracyRating.GetRatingValue(stats.Level) + stats.Accuracy.Value;
		num *= 1f + GameUtils.Average(new float[]
		{
			stats.ElementDamage[eElement.Kinetic] + stats.ElementDamageRating.GetRatingValueByKey(eElement.Kinetic, stats.Level),
			stats.ElementDamage[eElement.Energy] + stats.ElementDamageRating.GetRatingValueByKey(eElement.Energy, stats.Level)
		});
		return (int)num;
	}

	// Token: 0x06004518 RID: 17688 RVA: 0x00167460 File Offset: 0x00165660
	public static int GetDefense(IBasicPlayerStats stats, eDamageType againstElement = eDamageType.None, bool skipElementProtection = false)
	{
		float num = stats.MaxHitPoints.Value;
		num /= 10f;
		float value = stats.ArmorRating.Value * (1f + stats.ProtectionRating.GetRatingValue(stats.Level));
		num /= 1f - Stat.CalculateRatingValue(value, stats.ArmorRating.RatingConstant, stats.ArmorRating.RatingMultiplier, stats.Level);
		num /= 1f - GameUtils.Average(new float[]
		{
			stats.Dodge.Value + stats.DodgeRating.GetRatingValue(stats.Level),
			stats.DeflectionMagnitude.Value * (stats.DeflectionRating.GetRatingValue(stats.Level) + stats.Deflection.Value)
		});
		float num2 = 0f;
		if (!skipElementProtection)
		{
			List<eElement> elements = againstElement.GetElements();
			if (elements.Count > 0 && elements[0] == eElement.None)
			{
				DebugSystem.LogError("[MetaPowerCaclulation] You can not have a dungeon with multiple Elements types and have one be None.  Fix this. ");
			}
			else if (elements.Count > 0 && elements[0] != eElement.None)
			{
				for (int i = 0; i < elements.Count; i++)
				{
					num2 += MetaPowerCalculator.GetElementProtection(stats, elements[i]);
				}
			}
		}
		num /= 1f - GameUtils.Average(new float[]
		{
			num2,
			GameUtils.Average(new float[]
			{
				MetaPowerCalculator.GetElementProtection(stats, eElement.Kinetic),
				MetaPowerCalculator.GetElementProtection(stats, eElement.Energy)
			})
		});
		return (int)num;
	}

	// Token: 0x06004519 RID: 17689 RVA: 0x001675EC File Offset: 0x001657EC
	public static int GetMetaPower(IBasicPlayerStats stats)
	{
		return MetaPowerCalculator.GetOffense(stats, null, null, null) + MetaPowerCalculator.GetDefense(stats, eDamageType.None, false);
	}

	// Token: 0x0600451A RID: 17690 RVA: 0x0016761C File Offset: 0x0016581C
	public static float GetSlotWeight(int slot)
	{
		switch (slot)
		{
		case 0:
			return 0.4f;
		case 1:
			return 0.05f;
		case 2:
			return 0.4f;
		case 3:
			return 0.05f;
		case 4:
			return 0.1f;
		default:
			return 0f;
		}
	}

	// Token: 0x0600451B RID: 17691 RVA: 0x00167670 File Offset: 0x00165870
	private static float GetAutoAttackSlotWeight()
	{
		return 0.4f;
	}

	// Token: 0x0600451C RID: 17692 RVA: 0x00167678 File Offset: 0x00165878
	private static float GetTotalRPSBonusWith(IBasicPlayerStats stats, eElement offensiveElement)
	{
		return stats.ElementVsFireDamage[offensiveElement] + stats.ElementVsIceDamage[offensiveElement] + stats.ElementVsNatureDamage[offensiveElement] + stats.ElementVsArcaneDamage[offensiveElement] + stats.ElementVsVoidDamage[offensiveElement];
	}

	// Token: 0x0600451D RID: 17693 RVA: 0x001676E0 File Offset: 0x001658E0
	private static float GetElementProtection(IBasicPlayerStats stats, eElement element)
	{
		return stats.ElementProtection[element] + stats.ElementProtectionRating.GetRatingValueByKey(element, stats.Level);
	}
}
