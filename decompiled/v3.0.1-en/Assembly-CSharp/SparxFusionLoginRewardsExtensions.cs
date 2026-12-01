using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A04 RID: 2564
public static class SparxFusionLoginRewardsExtensions
{
	// Token: 0x06004E48 RID: 20040 RVA: 0x0019247C File Offset: 0x0019067C
	public static RedeemerItem FindMostImportantRedeemer(this List<RedeemerItem> redeemers)
	{
		RedeemerItem result = null;
		if (redeemers != null)
		{
			for (int i = 0; i < redeemers.Count; i++)
			{
				PrizeData.PrizeType prizeType = redeemers[i].GetPrizeType();
				if (prizeType != PrizeData.PrizeType.Unknown)
				{
					if (prizeType == PrizeData.PrizeType.Cooldown || prizeType == PrizeData.PrizeType.Subscription || prizeType == PrizeData.PrizeType.Stamp)
					{
						return redeemers[i];
					}
					result = redeemers[i];
				}
			}
		}
		return result;
	}

	// Token: 0x06004E49 RID: 20041 RVA: 0x001924E4 File Offset: 0x001906E4
	public static List<RedeemerItem> ProcessForUIDisplay(this List<RedeemerItem> redeemers, bool keepNonSpirits = true)
	{
		List<string> list = new List<string>
		{
			"T1/Pow/Arcane/E0",
			"T1/Pow/Fire/E0",
			"T1/Pow/Ice/E0",
			"T1/Pow/Nature/E0",
			"T1/Pow/Void/E0",
			"T1/Pow/Neutral/E0"
		};
		List<RedeemerItem> list2 = new List<RedeemerItem>();
		List<RedeemerItem> list3 = new List<RedeemerItem>();
		for (int i = 0; i < redeemers.Count; i++)
		{
			PrizeData.PrizeType prizeType = redeemers[i].GetPrizeType();
			if (prizeType != PrizeData.PrizeType.Unknown && (keepNonSpirits || prizeType == PrizeData.PrizeType.CharacterSpirit))
			{
				if (prizeType == PrizeData.PrizeType.CharacterSpirit && list.Remove(redeemers[i].Data))
				{
					list3.Add(redeemers[i]);
				}
				else
				{
					list2.Add(redeemers[i]);
				}
			}
		}
		if (list.Count == 0)
		{
			RedeemerItem item = new RedeemerItem("grubbinsfamily", string.Empty, 1, null);
			list2.Add(item);
		}
		else
		{
			for (int j = 0; j < list3.Count; j++)
			{
				list2.Add(list3[j]);
			}
		}
		return list2;
	}

	// Token: 0x06004E4A RID: 20042 RVA: 0x0019261C File Offset: 0x0019081C
	public static bool ContainsInvalidItemsForCurrentCharacterClass(this List<RedeemerItem> items)
	{
		if (items != null)
		{
			for (int i = 0; i < items.Count; i++)
			{
				if (items[i] != null)
				{
					GearModel prizeGear = items[i].GetPrizeGear();
					if (prizeGear != null && prizeGear is ItemModel && (((ItemModel)prizeGear).classRequirement & CharacterManager.Instance.CurrentCharacter.GeneralRecord.Class) == (eClass)0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004E4B RID: 20043 RVA: 0x001926A4 File Offset: 0x001908A4
	public static RedeemerItem GetMainCostRedeemer(this List<RedeemerItem> items)
	{
		for (int i = 0; i < items.Count; i++)
		{
			if (items[i].GetCostType() != ProfileManager.eCurrencyType.None)
			{
				return items[i];
			}
		}
		return null;
	}

	// Token: 0x06004E4C RID: 20044 RVA: 0x001926E4 File Offset: 0x001908E4
	public static ProfileManager.eCurrencyType GetCostType(this RedeemerItem item)
	{
		PrizeData.PrizeType prizeType = item.GetPrizeType();
		switch (prizeType)
		{
		case PrizeData.PrizeType.HardCurrency:
			return ProfileManager.eCurrencyType.Hard;
		case PrizeData.PrizeType.SocialCurrency:
			return ProfileManager.eCurrencyType.Social;
		case PrizeData.PrizeType.CharacterGold:
			break;
		default:
			if (prizeType != PrizeData.PrizeType.PaymentPrizeGold)
			{
				return ProfileManager.eCurrencyType.None;
			}
			break;
		}
		return ProfileManager.eCurrencyType.Gold;
	}

	// Token: 0x06004E4D RID: 20045 RVA: 0x00192720 File Offset: 0x00190920
	public static string GetLocalizedCostAmount(this RedeemerItem item)
	{
		return item.GetCostType().GetLocalizedCurrencyAmount(item.Quantity);
	}
}
