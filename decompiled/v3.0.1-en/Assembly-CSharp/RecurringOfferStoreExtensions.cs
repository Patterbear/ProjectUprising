using System;
using EB.Sparx;

// Token: 0x02000A97 RID: 2711
public static class RecurringOfferStoreExtensions
{
	// Token: 0x06005364 RID: 21348 RVA: 0x001AE760 File Offset: 0x001AC960
	public static bool IsRecurring(this RedeemerItem redeemer)
	{
		return redeemer.Type == "cooldowndays" || redeemer.Type == "longtermsmugglingcontract";
	}

	// Token: 0x06005365 RID: 21349 RVA: 0x001AE798 File Offset: 0x001AC998
	public static int GetCurrentEndTime(this PrizeData.PrizeType type)
	{
		if (type == PrizeData.PrizeType.Cooldown)
		{
			return ProfileManager.Instance.CreditExchangeCooldownEnd;
		}
		if (type != PrizeData.PrizeType.Subscription)
		{
			return -1;
		}
		return ProfileManager.Instance.SubscriptionCooldownEnd;
	}
}
