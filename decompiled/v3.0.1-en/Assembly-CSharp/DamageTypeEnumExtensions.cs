using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008EE RID: 2286
public static class DamageTypeEnumExtensions
{
	// Token: 0x060044AB RID: 17579 RVA: 0x00165694 File Offset: 0x00163894
	public static float GetAttackMultiplier(this eDamageType attacker, eDamageType defender)
	{
		float elementalStrongMultiplier = GlobalBalanceData.Instance.elementalStrongMultiplier;
		float elementalWeakMultiplier = GlobalBalanceData.Instance.elementalWeakMultiplier;
		if (attacker == eDamageType.Explosive && defender == eDamageType.Toxic)
		{
			return elementalStrongMultiplier;
		}
		if (attacker == eDamageType.Toxic && defender == eDamageType.Chemical)
		{
			return elementalStrongMultiplier;
		}
		if (attacker == eDamageType.Chemical && defender == eDamageType.Explosive)
		{
			return elementalStrongMultiplier;
		}
		if (attacker == eDamageType.Toxic && defender == eDamageType.Explosive)
		{
			return elementalWeakMultiplier;
		}
		if (attacker == eDamageType.Explosive && defender == eDamageType.Chemical)
		{
			return elementalWeakMultiplier;
		}
		if (attacker == eDamageType.Chemical && defender == eDamageType.Toxic)
		{
			return elementalWeakMultiplier;
		}
		return 1f;
	}

	// Token: 0x060044AC RID: 17580 RVA: 0x0016571C File Offset: 0x0016391C
	public static Color GetColor(this eDamageType type)
	{
		switch (type)
		{
		case eDamageType.Explosive:
			return GlobalUIData.Instance.explosiveElementColor;
		default:
			if (type == eDamageType.Toxic)
			{
				return GlobalUIData.Instance.toxicElementColor;
			}
			if (type == eDamageType.Disruption)
			{
				return GlobalUIData.Instance.disruptionElementColor;
			}
			if (type == eDamageType.Energy)
			{
				return GlobalUIData.Instance.energyElementColor;
			}
			if (type != eDamageType.Kinetic)
			{
				return GlobalUIData.Instance.playerDamageColor;
			}
			return GlobalUIData.Instance.kineticElementColor;
		case eDamageType.Chemical:
			return GlobalUIData.Instance.chemicalElementColor;
		}
	}

	// Token: 0x060044AD RID: 17581 RVA: 0x001657B0 File Offset: 0x001639B0
	public static string GetColorTag(this eDamageType type)
	{
		switch (type)
		{
		case eDamageType.Explosive:
			return "[" + GameUtils.ColorToHex(GlobalUIData.Instance.explosiveElementColor) + "]";
		default:
			if (type == eDamageType.Toxic)
			{
				return "[" + GameUtils.ColorToHex(GlobalUIData.Instance.toxicElementColor) + "]";
			}
			if (type == eDamageType.Disruption)
			{
				return "[" + GameUtils.ColorToHex(GlobalUIData.Instance.disruptionElementColor) + "]";
			}
			if (type == eDamageType.Energy)
			{
				return "[" + GameUtils.ColorToHex(GlobalUIData.Instance.energyElementColor) + "]";
			}
			if (type != eDamageType.Kinetic)
			{
				return "[" + GameUtils.ColorToHex(GlobalUIData.Instance.playerDamageColor) + "]";
			}
			return "[" + GameUtils.ColorToHex(GlobalUIData.Instance.kineticElementColor) + "]";
		case eDamageType.Chemical:
			return "[" + GameUtils.ColorToHex(GlobalUIData.Instance.chemicalElementColor) + "]";
		}
	}

	// Token: 0x060044AE RID: 17582 RVA: 0x001658F4 File Offset: 0x00163AF4
	public static Dictionary<string, Color> GetUIData(this eDamageType type)
	{
		Dictionary<string, Color> dictionary = new Dictionary<string, Color>();
		if (type.HasFlag(eDamageType.Chemical))
		{
			dictionary[eElement.Chemical.GetSpriteName()] = eElement.Chemical.GetColor();
		}
		if (type.HasFlag(eDamageType.Toxic))
		{
			dictionary[eElement.Toxic.GetSpriteName()] = eElement.Toxic.GetColor();
		}
		if (type.HasFlag(eDamageType.Disruption))
		{
			dictionary[eElement.Disruption.GetSpriteName()] = eElement.Disruption.GetColor();
		}
		if (type.HasFlag(eDamageType.Explosive))
		{
			dictionary[eElement.Explosive.GetSpriteName()] = eElement.Explosive.GetColor();
		}
		return dictionary;
	}

	// Token: 0x060044AF RID: 17583 RVA: 0x00165984 File Offset: 0x00163B84
	public static List<string> GetIconNames(this eDamageType type)
	{
		List<string> list = new List<string>();
		if (type.HasFlag(eDamageType.Chemical))
		{
			list.Add(eElement.Chemical.GetSpriteName());
		}
		if (type.HasFlag(eDamageType.Toxic))
		{
			list.Add(eElement.Toxic.GetSpriteName());
		}
		if (type.HasFlag(eDamageType.Disruption))
		{
			list.Add(eElement.Disruption.GetSpriteName());
		}
		if (type.HasFlag(eDamageType.Explosive))
		{
			list.Add(eElement.Explosive.GetSpriteName());
		}
		return list;
	}

	// Token: 0x060044B0 RID: 17584 RVA: 0x001659FC File Offset: 0x00163BFC
	public static string GetIconName(this eDamageType type)
	{
		if (type.HasFlag(eDamageType.Chemical))
		{
			return eElement.Chemical.GetSpriteName();
		}
		if (type.HasFlag(eDamageType.Toxic))
		{
			return eElement.Toxic.GetSpriteName();
		}
		if (type.HasFlag(eDamageType.Disruption))
		{
			return eElement.Disruption.GetSpriteName();
		}
		if (type.HasFlag(eDamageType.Explosive))
		{
			return eElement.Explosive.GetSpriteName();
		}
		return string.Empty;
	}

	// Token: 0x060044B1 RID: 17585 RVA: 0x00165A5C File Offset: 0x00163C5C
	public static List<eElement> GetElements(this eDamageType type)
	{
		List<eElement> list = new List<eElement>();
		if (type.HasFlag(eDamageType.Chemical))
		{
			list.Add(eElement.Chemical);
		}
		if (type.HasFlag(eDamageType.Toxic))
		{
			list.Add(eElement.Toxic);
		}
		if (type.HasFlag(eDamageType.Disruption))
		{
			list.Add(eElement.Disruption);
		}
		if (type.HasFlag(eDamageType.Explosive))
		{
			list.Add(eElement.Explosive);
		}
		return list;
	}

	// Token: 0x060044B2 RID: 17586 RVA: 0x00165AC0 File Offset: 0x00163CC0
	public static List<eDamageType> GetDamageElements(this eDamageType type)
	{
		List<eDamageType> list = new List<eDamageType>();
		if (type.HasFlag(eDamageType.Chemical))
		{
			list.Add(eDamageType.Chemical);
		}
		if (type.HasFlag(eDamageType.Toxic))
		{
			list.Add(eDamageType.Toxic);
		}
		if (type.HasFlag(eDamageType.Disruption))
		{
			list.Add(eDamageType.Disruption);
		}
		if (type.HasFlag(eDamageType.Explosive))
		{
			list.Add(eDamageType.Explosive);
		}
		return list;
	}

	// Token: 0x060044B3 RID: 17587 RVA: 0x00165B24 File Offset: 0x00163D24
	public static eElement ToElement(this eDamageType type)
	{
		switch (type)
		{
		case eDamageType.None:
			return eElement.None;
		default:
			if (type == eDamageType.Toxic)
			{
				return eElement.Toxic;
			}
			if (type == eDamageType.Disruption)
			{
				return eElement.Disruption;
			}
			if (type == eDamageType.Energy)
			{
				return eElement.Energy;
			}
			if (type != eDamageType.Kinetic)
			{
				return eElement.None;
			}
			return eElement.Kinetic;
		case eDamageType.Explosive:
			return eElement.Explosive;
		case eDamageType.Chemical:
			return eElement.Chemical;
		}
	}

	// Token: 0x060044B4 RID: 17588 RVA: 0x00165B84 File Offset: 0x00163D84
	public static bool HasFlag(this eDamageType type, eDamageType testType)
	{
		return (type & testType) == testType;
	}
}
