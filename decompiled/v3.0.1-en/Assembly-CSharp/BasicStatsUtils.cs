using System;
using System.Collections.Generic;
using System.Reflection;

// Token: 0x020008E8 RID: 2280
public static class BasicStatsUtils
{
	// Token: 0x0600448A RID: 17546 RVA: 0x001642AC File Offset: 0x001624AC
	public static void InitStats(IBasicPlayerStats stats, Dictionary<int, Stat> allStats, Dictionary<int, MetaStat> metaStats)
	{
		foreach (PropertyInfo propertyInfo in stats.GetType().GetProperties())
		{
			foreach (Attribute attribute in propertyInfo.GetCustomAttributes(true))
			{
				if (attribute is StatAttribute)
				{
					StatAttribute statAttribute = (StatAttribute)attribute;
					if (propertyInfo.PropertyType == typeof(Stat))
					{
						Stat stat = new Stat(GlobalBalanceData.Instance.GetStatDefaultValue(statAttribute.StatType), statAttribute.StatType, string.Empty);
						propertyInfo.GetSetMethod().Invoke(stats, new object[]
						{
							stat
						});
						allStats.Add((int)statAttribute.StatType, stat);
					}
					else if (propertyInfo.PropertyType == typeof(MetaStat) && metaStats != null)
					{
						MetaStat metaStat = new MetaStat(statAttribute.StatType);
						propertyInfo.GetSetMethod().Invoke(stats, new object[]
						{
							metaStat
						});
						metaStats.Add((int)statAttribute.StatType, metaStat);
					}
					else if (propertyInfo.PropertyType == typeof(StatModifier))
					{
						StatModifier statModifier = new StatModifier(GlobalBalanceData.Instance.GetStatDefaultValue(statAttribute.StatType), statAttribute.StatType, statAttribute.StatType.ToString());
						propertyInfo.GetSetMethod().Invoke(stats, new object[]
						{
							statModifier
						});
						allStats.Add((int)statAttribute.StatType, statModifier);
					}
					else if (propertyInfo.PropertyType == typeof(StatModifierMetaStat) && metaStats != null)
					{
						StatModifierMetaStat statModifierMetaStat = new StatModifierMetaStat(statAttribute.StatType);
						propertyInfo.GetSetMethod().Invoke(stats, new object[]
						{
							statModifierMetaStat
						});
						metaStats.Add((int)statAttribute.StatType, statModifierMetaStat);
					}
				}
			}
		}
	}

	// Token: 0x0600448B RID: 17547 RVA: 0x00164498 File Offset: 0x00162698
	public static void PullBasicStatsFromModel(IBasicPlayerStats stats, CharacterModel model, Dictionary<string, float> formulaVariables)
	{
		stats.Damage.BaseValue = ((!(model.statPackageModel != null)) ? model.damageFormula.CreateValue(formulaVariables).Value : model.statPackageModel.damageFormula.CreateValue(formulaVariables).Value);
		stats.CritRating.BaseValue = ((!(model.statPackageModel != null)) ? model.critRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.critRatingFormula.CreateValue(formulaVariables).Value);
		stats.Crit.BaseValue = ((!(model.statPackageModel != null)) ? model.critFormula.CreateValue(formulaVariables).Value : model.statPackageModel.critFormula.CreateValue(formulaVariables).Value);
		stats.CritMagnitude.BaseValue = ((!(model.statPackageModel != null)) ? model.critMagnitudeFormula.CreateValue(formulaVariables).Value : model.statPackageModel.critMagnitudeFormula.CreateValue(formulaVariables).Value);
		stats.AttackSpeedRating.BaseValue = ((!(model.statPackageModel != null)) ? model.attackSpeedRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.attackSpeedRatingFormula.CreateValue(formulaVariables).Value);
		stats.AttackSpeed.BaseValue = ((!(model.statPackageModel != null)) ? model.attackSpeed : model.statPackageModel.attackSpeed);
		stats.ArmorPenetrationRating.BaseValue = ((!(model.statPackageModel != null)) ? model.armorPenetrationRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.armorPenetrationRatingFormula.CreateValue(formulaVariables).Value);
		stats.ArmorPenetration.BaseValue = ((!(model.statPackageModel != null)) ? model.armorPenetrationFormula.CreateValue(formulaVariables).Value : model.statPackageModel.armorPenetrationFormula.CreateValue(formulaVariables).Value);
		stats.DodgeRating.BaseValue = ((!(model.statPackageModel != null)) ? model.dodgeRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.dodgeRatingFormula.CreateValue(formulaVariables).Value);
		stats.Dodge.BaseValue = ((!(model.statPackageModel != null)) ? model.dodgeFormula.CreateValue(formulaVariables).Value : model.statPackageModel.dodgeFormula.CreateValue(formulaVariables).Value);
		stats.PowerRating.BaseValue = ((!(model.statPackageModel != null)) ? model.powerRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.powerRatingFormula.CreateValue(formulaVariables).Value);
		stats.MaxHitPoints.BaseValue = ((!(model.statPackageModel != null)) ? model.maxHitPointsFormula.CreateValue(formulaVariables).Value : model.statPackageModel.maxHitPointsFormula.CreateValue(formulaVariables).Value);
		stats.ArmorRating.BaseValue = ((!(model.statPackageModel != null)) ? model.armorRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.armorRatingFormula.CreateValue(formulaVariables).Value);
		stats.DeflectionRating.BaseValue = ((!(model.statPackageModel != null)) ? model.deflectionRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.deflectionRatingFormula.CreateValue(formulaVariables).Value);
		stats.Deflection.BaseValue = ((!(model.statPackageModel != null)) ? model.deflectionFormula.CreateValue(formulaVariables).Value : model.statPackageModel.deflectionFormula.CreateValue(formulaVariables).Value);
		stats.ProtectionRating.BaseValue = ((!(model.statPackageModel != null)) ? model.protectionRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.protectionRatingFormula.CreateValue(formulaVariables).Value);
		stats.ControlRating.BaseValue = ((!(model.statPackageModel != null)) ? model.controlRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.controlRatingFormula.CreateValue(formulaVariables).Value);
		stats.Control.BaseValue = ((!(model.statPackageModel != null)) ? model.controlFormula.CreateValue(formulaVariables).Value : model.statPackageModel.controlFormula.CreateValue(formulaVariables).Value);
		stats.AccuracyRating.BaseValue = ((!(model.statPackageModel != null)) ? model.accuracyRatingFormula.CreateValue(formulaVariables).Value : model.statPackageModel.accuracyRatingFormula.CreateValue(formulaVariables).Value);
		stats.Accuracy.BaseValue = ((!(model.statPackageModel != null)) ? model.accuracyFormula.CreateValue(formulaVariables).Value : model.statPackageModel.accuracyFormula.CreateValue(formulaVariables).Value);
		stats.VitalityRating.AffectedStat = eStatType.MaxHitPoints;
		stats.VitalityRating.CombinationType = StatModifier.eCombinationType.Rating;
		stats.MaxHitPoints.AddModifier(stats.VitalityRating);
		stats.BonusArmorRating.AffectedStat = eStatType.ArmorRating;
		stats.BonusArmorRating.CombinationType = StatModifier.eCombinationType.Rating;
		stats.ArmorRating.AddModifier(stats.BonusArmorRating);
		stats.MaxEnergy.BaseValue = (float)((!(model.statPackageModel != null)) ? model.maxEnergy : model.statPackageModel.maxEnergy);
		stats.StartingEnergy.BaseValue = (float)((!(model.statPackageModel != null)) ? model.startingEnergy : model.statPackageModel.startingEnergy);
		stats.MaxMana.BaseValue = (float)((!(model.statPackageModel != null)) ? model.maxMana : model.statPackageModel.maxMana);
		stats.StartingMana.BaseValue = (float)((!(model.statPackageModel != null)) ? model.startingMana : model.statPackageModel.startingMana);
		stats.MovementSpeed.BaseValue = ((GameStateManager.Instance.State != eGameState.Overworld) ? ((!(model.statPackageModel != null)) ? model.speed : model.statPackageModel.speed) : model.overworldSpeed);
		stats.BonusMovementSpeed.BaseValue = ((!(model.statPackageModel != null)) ? model.bonusMovementSpeedFormula.CreateValue(formulaVariables).Value : model.statPackageModel.bonusMovementSpeedFormula.CreateValue(formulaVariables).Value);
		stats.Resistance.BaseValue = ((!(model.statPackageModel != null)) ? model.resistanceFormula.CreateValue(formulaVariables).Value : model.statPackageModel.resistanceFormula.CreateValue(formulaVariables).Value);
		stats.RecoveryRating.BaseValue = (float)((!(model.statPackageModel != null)) ? model.recoveryRating : model.statPackageModel.recoveryRating);
		stats.ManaRegeneration.BaseValue = ((!(model.statPackageModel != null)) ? model.manaRegen : model.statPackageModel.manaRegen);
		stats.HealthRegeneration.BaseValue = ((!(model.statPackageModel != null)) ? model.healthRegenFormula.CreateValue(formulaVariables).Value : model.statPackageModel.healthRegenFormula.CreateValue(formulaVariables).Value);
		if (stats.Level >= GlobalBalanceData.Instance.levelAffinityValues.Count)
		{
			stats.Affinity.BaseValue = 0f;
		}
		else
		{
			stats.Affinity.BaseValue = (float)GlobalBalanceData.Instance.levelAffinityValues[stats.Level];
		}
		stats.BonusMovementSpeed.AffectedStat = eStatType.MovementSpeed;
		stats.BonusMovementSpeed.CombinationType = StatModifier.eCombinationType.PlusPercent;
		stats.MovementSpeed.AddModifier(stats.BonusMovementSpeed);
		stats.RecoveryRating.AffectedStat = eStatType.ManaRegeneration;
		stats.RecoveryRating.CombinationType = StatModifier.eCombinationType.Rating;
		stats.ManaRegeneration.AddModifier(stats.RecoveryRating);
		stats.Range.BaseValue = model.autoAttack.range;
		stats.Size.BaseValue = ((!(model.statPackageModel != null)) ? model.sizeScale : model.statPackageModel.sizeScale);
		stats.ExtraAutoAttackTargets.BaseValue = 0f;
		stats.ElementalType = model.elementalType;
	}
}
