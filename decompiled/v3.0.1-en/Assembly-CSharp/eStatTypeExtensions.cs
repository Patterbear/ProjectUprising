using System;

// Token: 0x0200090D RID: 2317
public static class eStatTypeExtensions
{
	// Token: 0x06004612 RID: 17938 RVA: 0x00168D80 File Offset: 0x00166F80
	public static bool IsMeta(this eStatType stat)
	{
		StatAttribute statAttribute = StatsComponent.GetStatAttribute(stat);
		return statAttribute != null && statAttribute.ParameterType != null;
	}

	// Token: 0x06004613 RID: 17939 RVA: 0x00168DAC File Offset: 0x00166FAC
	public static string GetName(this eStatType stat)
	{
		return GlobalItemData.Instance.GetStatName(stat);
	}

	// Token: 0x06004614 RID: 17940 RVA: 0x00168DBC File Offset: 0x00166FBC
	public static bool AlwaysDisplayAsPercent(this eStatType stat)
	{
		switch (stat)
		{
		case eStatType.BonusMovementSpeed:
		case eStatType.Control:
		case eStatType.Resistance:
		case eStatType.AttackSpeed:
		case eStatType.ElementDamage:
		case eStatType.ElementProtection:
		case eStatType.AbilityDamage:
		case eStatType.SpiritAbilityPowerTypeBonus:
		case eStatType.SpiritVitalityTypeBonus:
		case eStatType.SpiritRecoveryTypeBonus:
		case eStatType.SpiritAbilityPowerElementBonus:
		case eStatType.SpiritVitalityElementBonus:
		case eStatType.SpiritRecoveryElementBonus:
		case eStatType.HPFromHealthOrbs:
		case eStatType.ElementVsFireDamage:
		case eStatType.ElementVsIceDamage:
		case eStatType.ElementVsNatureDamage:
		case eStatType.ElementVsArcaneDamage:
		case eStatType.ElementVsVoidDamage:
		case eStatType.DeflectionMagnitude:
			break;
		default:
			switch (stat)
			{
			case eStatType.Dodge:
			case eStatType.DodgeRating:
			case eStatType.Accuracy:
			case eStatType.AccuracyRating:
			case eStatType.ControlRating:
			case eStatType.Crit:
			case eStatType.Deflection:
			case eStatType.ElementDamageRating:
			case eStatType.ElementProtectionRating:
				break;
			default:
				switch (stat)
				{
				case eStatType.CritMagnitude:
				case eStatType.ArmorPenetration:
				case eStatType.MovementSpeed:
					break;
				default:
					if (stat != eStatType.ResistanceRating && stat != eStatType.DeflectionRating)
					{
						return false;
					}
					break;
				}
				break;
			}
			break;
		}
		return true;
	}

	// Token: 0x06004615 RID: 17941 RVA: 0x00168EC4 File Offset: 0x001670C4
	public static bool IsBaseRatingOne(this eStatType stat)
	{
		return stat == eStatType.AttackSpeed;
	}
}
