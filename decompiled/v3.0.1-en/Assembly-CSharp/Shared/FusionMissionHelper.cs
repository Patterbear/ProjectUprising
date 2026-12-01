using System;
using System.Collections;

namespace Shared
{
	// Token: 0x0200049D RID: 1181
	public class FusionMissionHelper
	{
		// Token: 0x060026A0 RID: 9888 RVA: 0x000E6F60 File Offset: 0x000E5160
		public static FusionMissionResult calculateChance(FusionMissionData mission, ArrayList spirits)
		{
			FusionMissionResult fusionMissionResult = new FusionMissionResult();
			double num = 0.0;
			double num2 = mission.power;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = FusionMissionHelper.totalSpirits(spirits);
			int i = 0;
			while (i < num9)
			{
				int index = i++;
				SpiritData spiritData = (SpiritData)spirits[index];
				int j = 0;
				int num10 = FusionMissionHelper.totalModifiers(spiritData.statModifiers);
				while (j < num10)
				{
					int index2 = j++;
					StatModifierData statModifierData = (StatModifierData)spiritData.statModifiers[index2];
					if (statModifierData.affectedStat == mission.weakness)
					{
						fusionMissionResult.stats.numberOfBonusesFromSecondaryStat++;
						num4++;
					}
					if (statModifierData.affectedStat == FusionMissionHelper.StrongOnFactionMissions && statModifierData.parameter == mission.faction)
					{
						fusionMissionResult.stats.numberOfBonusesFromSecondaryStat++;
						num4++;
					}
					if (statModifierData.affectedStat == FusionMissionHelper.LeadershipForSpiritType || statModifierData.affectedStat == FusionMissionHelper.LeadershipForBackground)
					{
						int k = 0;
						while (k < num9)
						{
							int index3 = k++;
							SpiritData spiritData2 = (SpiritData)spirits[index3];
							if (spiritData2 != spiritData)
							{
								if (statModifierData.affectedStat == FusionMissionHelper.LeadershipForSpiritType && spiritData2.spiritType == statModifierData.parameter && !spiritData2.leadBySpiritType)
								{
									spiritData2.leadBySpiritType = true;
									num5++;
								}
								else if (statModifierData.affectedStat == FusionMissionHelper.LeadershipForBackground && spiritData2.background == statModifierData.parameter && !spiritData2.leadByBackground)
								{
									spiritData2.leadByBackground = true;
									num5++;
								}
							}
						}
					}
				}
				num += FusionMissionHelper.calculatePower(spiritData.level, spiritData.tier, spiritData.rarity);
				num7 += spiritData.xp;
				num8 += spiritData.level;
			}
			fusionMissionResult.stats.numberOfTeamBonuses = num5;
			fusionMissionResult.stats.number_of_spirits_assigned = num9;
			if (num7 != 0)
			{
				fusionMissionResult.stats.avg_xp = (double)num7 / (double)num9;
			}
			else
			{
				fusionMissionResult.stats.avg_xp = -1.0;
			}
			if (num8 != 0)
			{
				fusionMissionResult.stats.avg_level = (double)num8 / (double)num9;
			}
			else
			{
				fusionMissionResult.stats.avg_level = 0.0;
			}
			int num11 = FusionMissionHelper.counteredWeaknesses(FusionMissionHelper.BackgroundWeakness, mission.backgroundWeaknesses, spirits);
			num6 += num11;
			fusionMissionResult.stats.numberOfBackgroundBonusesAssigned = num11;
			int num12 = FusionMissionHelper.counteredWeaknesses(FusionMissionHelper.GenderWeakness, mission.genderWeaknesses, spirits);
			num6 += num12;
			fusionMissionResult.stats.numberOfGenderBonusesAssigned = num12;
			int num13 = FusionMissionHelper.counteredWeaknesses(FusionMissionHelper.TypeWeakness, mission.typeWeaknesses, spirits);
			num6 += num13;
			fusionMissionResult.stats.numberOfTypeBonusesAssigned = num13;
			int num14 = FusionMissionHelper.counteredWeaknesses(FusionMissionHelper.ElementWeakness, mission.elementWeaknesses, spirits);
			num6 += num14;
			fusionMissionResult.stats.numberOfElementalBonusesAssigned = num14;
			num3 += FusionMissionHelper.totalInt(mission.elementWeaknesses) + FusionMissionHelper.totalInt(mission.genderWeaknesses) + FusionMissionHelper.totalInt(mission.typeWeaknesses) + FusionMissionHelper.totalInt(mission.backgroundWeaknesses);
			int num15 = num4 + num5 + num6;
			num2 *= 1.0 - 0.25 * (double)(num15 - num3);
			if (num2 <= 0.0 || num >= num2)
			{
				fusionMissionResult.chance = 1.0;
			}
			else
			{
				fusionMissionResult.chance = FusionMissionHelper.roundDecimals(num / num2, 2);
			}
			return fusionMissionResult;
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x000E7334 File Offset: 0x000E5534
		public static double calculatePower(int level, int tier, int rarity)
		{
			return Math.Pow(FusionMissionHelper.PowerModifier, (double)(rarity + 2 * (tier - 1))) * (double)level;
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x000E734C File Offset: 0x000E554C
		public static double roundDecimals(double num, int decimals)
		{
			double num2 = Math.Pow(10.0, (double)decimals);
			return Math.Floor(num * num2) / num2;
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x000E7378 File Offset: 0x000E5578
		public static int counteredWeaknesses(int type, ArrayList weaknesses, ArrayList spirits)
		{
			ArrayList arrayList = (ArrayList)spirits.Clone();
			int num = 0;
			int num2 = FusionMissionHelper.totalInt(weaknesses);
			int i = 0;
			while (i < num2)
			{
				int index = i++;
				for (int j = FusionMissionHelper.totalSpirits(arrayList) - 1; j >= 0; j--)
				{
					SpiritData spiritData = (SpiritData)arrayList[j];
					if (FusionMissionHelper.doesWeaknessMatch(type, (int)weaknesses[index], spiritData))
					{
						arrayList.Remove(spiritData);
						num++;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x000E740C File Offset: 0x000E560C
		public static bool doesWeaknessMatch(int type, int weakness, SpiritData spirit)
		{
			int num = -1;
			if (type == FusionMissionHelper.ElementWeakness)
			{
				num = spirit.element;
			}
			else if (type == FusionMissionHelper.GenderWeakness)
			{
				num = spirit.gender;
			}
			else if (type == FusionMissionHelper.BackgroundWeakness)
			{
				num = spirit.background;
			}
			else if (type == FusionMissionHelper.TypeWeakness)
			{
				num = spirit.spiritType;
			}
			return weakness == num;
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x000E7478 File Offset: 0x000E5678
		public static int totalSpirits(ArrayList array)
		{
			return array.Count;
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000E7480 File Offset: 0x000E5680
		public static int totalModifiers(ArrayList array)
		{
			return array.Count;
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000E7488 File Offset: 0x000E5688
		public static int totalInt(ArrayList array)
		{
			return array.Count;
		}

		// Token: 0x0400310D RID: 12557
		public static double PowerModifier = 1.1;

		// Token: 0x0400310E RID: 12558
		public static int StrongOnFactionMissions = 74;

		// Token: 0x0400310F RID: 12559
		public static int LeadershipForSpiritType = 75;

		// Token: 0x04003110 RID: 12560
		public static int LeadershipForBackground = 76;

		// Token: 0x04003111 RID: 12561
		public static int ElementWeakness = 1;

		// Token: 0x04003112 RID: 12562
		public static int GenderWeakness = 2;

		// Token: 0x04003113 RID: 12563
		public static int TypeWeakness = 3;

		// Token: 0x04003114 RID: 12564
		public static int BackgroundWeakness = 4;
	}
}
