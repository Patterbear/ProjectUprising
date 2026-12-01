using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using Shared;
using UnityEngine;

// Token: 0x020004B1 RID: 1201
public static class SpiritMissionHelper
{
	// Token: 0x0600270B RID: 9995 RVA: 0x000E8C24 File Offset: 0x000E6E24
	public static float CalculateSuccessChance(FusionMission mission, List<SpiritInstance> spirits)
	{
		ArrayList spiritData = new ArrayList();
		spirits.ForEach(delegate(SpiritInstance spirit)
		{
			spiritData.Add(SpiritMissionHelper.GetSpiritData(spirit));
		});
		FusionMissionResult fusionMissionResult = FusionMissionHelper.calculateChance(SpiritMissionHelper.GetSpiritMissionData(mission), spiritData);
		return (float)fusionMissionResult.chance;
	}

	// Token: 0x0600270C RID: 9996 RVA: 0x000E8C70 File Offset: 0x000E6E70
	public static SpiritData GetSpiritData(SpiritInstance spirit)
	{
		SpiritData spiritData = new SpiritData();
		spiritData.element = (int)spirit.Model.element;
		spiritData.gender = (int)spirit.Model.gender;
		spiritData.background = (int)spirit.Model.background;
		spiritData.spiritType = (int)spirit.Model.spiritType;
		spiritData.level = spirit.Level;
		spiritData.tier = spirit.Model.tier;
		spiritData.rarity = spirit.Model.rarity;
		spiritData.xp = spirit.XP;
		spiritData.statModifiers = new ArrayList();
		foreach (StatModifierModel statModifierModel in spirit.Model.statModifiers)
		{
			StatModifierData statModifierData = new StatModifierData();
			statModifierData.affectedStat = (int)statModifierModel.affectedStat;
			statModifierData.parameter = statModifierModel.parameter;
			spiritData.statModifiers.Add(statModifierData);
		}
		return spiritData;
	}

	// Token: 0x0600270D RID: 9997 RVA: 0x000E8D90 File Offset: 0x000E6F90
	public static FusionMissionData GetSpiritMissionData(FusionMission mission)
	{
		FusionMissionData missionData = new FusionMissionData();
		missionData.faction = (int)mission.Faction;
		missionData.power = (double)mission.TargetPower;
		missionData.weakness = (int)((mission.Type.GetStrongAgainstStat() != null) ? mission.Type.GetStrongAgainstStat().Value : ((eStatType)(-1)));
		missionData.backgroundWeaknesses = new ArrayList();
		mission.BackgroundWeaknesses.ForEach(delegate(SpiritModel.eBackground background)
		{
			missionData.backgroundWeaknesses.Add((int)background);
		});
		missionData.elementWeaknesses = new ArrayList();
		mission.ElementWeaknesses.ForEach(delegate(eElement element)
		{
			missionData.elementWeaknesses.Add((int)element);
		});
		missionData.genderWeaknesses = new ArrayList();
		mission.GenderWeaknesses.ForEach(delegate(SpiritModel.eGender gender)
		{
			missionData.genderWeaknesses.Add((int)gender);
		});
		missionData.typeWeaknesses = new ArrayList();
		mission.TypeWeaknesses.ForEach(delegate(SpiritModel.eType type)
		{
			missionData.typeWeaknesses.Add((int)type);
		});
		return missionData;
	}

	// Token: 0x0600270E RID: 9998 RVA: 0x000E8EB4 File Offset: 0x000E70B4
	public static List<SpiritInstance> WeaknessMet(IList weaknesses, List<SpiritInstance> spirits)
	{
		List<SpiritInstance> list = new List<SpiritInstance>();
		for (int i = 0; i < weaknesses.Count; i++)
		{
			foreach (SpiritInstance spiritInstance in spirits)
			{
				if (SpiritMissionHelper.MeetsWeakness(weaknesses[i] as Enum, spiritInstance) && !list.Contains(spiritInstance))
				{
					list.Add(spiritInstance);
					break;
				}
			}
		}
		return list;
	}

	// Token: 0x0600270F RID: 9999 RVA: 0x000E8F5C File Offset: 0x000E715C
	public static bool MeetsWeakness(Enum weakness, SpiritInstance spirit)
	{
		if (weakness is SpiritModel.eType)
		{
			return spirit.Model.spiritType == (SpiritModel.eType)weakness;
		}
		if (weakness is SpiritModel.eGender)
		{
			return spirit.Model.gender == (SpiritModel.eGender)weakness;
		}
		if (weakness is SpiritModel.eBackground)
		{
			return spirit.Model.background == (SpiritModel.eBackground)weakness;
		}
		return weakness is eElement && spirit.Model.element == (eElement)weakness;
	}

	// Token: 0x06002710 RID: 10000 RVA: 0x000E8FE8 File Offset: 0x000E71E8
	public static Color ChanceToColor(float successChance)
	{
		if (successChance == 0f)
		{
			return GlobalUIData.Instance.genericRed;
		}
		if (successChance < 0.33f)
		{
			return GlobalUIData.Instance.genericRed;
		}
		if (successChance < 0.66f)
		{
			return GlobalUIData.Instance.genericYellow;
		}
		return GlobalUIData.Instance.genericGreen;
	}

	// Token: 0x06002711 RID: 10001 RVA: 0x000E9044 File Offset: 0x000E7244
	public static Color ChanceToAlternativeColor(float successChance)
	{
		if (successChance == 0f)
		{
			return GlobalUIData.Instance.genericAlternativeRed;
		}
		if (successChance < 0.33f)
		{
			return GlobalUIData.Instance.genericAlternativeRed;
		}
		if (successChance < 0.66f)
		{
			return GlobalUIData.Instance.genericAlternativeGrey;
		}
		return GlobalUIData.Instance.genericAlternativeGreen;
	}

	// Token: 0x06002712 RID: 10002 RVA: 0x000E90A0 File Offset: 0x000E72A0
	public static string ChanceToTranslation(float successChance)
	{
		if (successChance == 0f)
		{
			return "ID_UI_SPIRITMISSIONS_CHANCE_NONE";
		}
		if (successChance < 0.33f)
		{
			return "ID_UI_SPIRITMISSIONS_CHANCE_LOW";
		}
		if (successChance < 0.66f)
		{
			return "ID_UI_SPIRITMISSIONS_CHANCE_AVERAGE";
		}
		return "ID_UI_SPIRITMISSIONS_CHANCE_GOOD";
	}
}
