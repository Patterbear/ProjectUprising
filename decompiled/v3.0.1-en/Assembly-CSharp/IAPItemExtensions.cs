using System;
using EB;
using EB.IAP;
using EB.Sparx;

// Token: 0x02000A95 RID: 2709
public static class IAPItemExtensions
{
	// Token: 0x06005360 RID: 21344 RVA: 0x001AE5CC File Offset: 0x001AC7CC
	public static bool IsFeatured(this Item item)
	{
		return item != null && Dot.Integer("featured", item.metadata, 0) != 0;
	}

	// Token: 0x06005361 RID: 21345 RVA: 0x001AE5F0 File Offset: 0x001AC7F0
	public static bool IsOffer(this Item item)
	{
		return item != null && Dot.Integer("offer", item.metadata, 0) != 0;
	}

	// Token: 0x06005362 RID: 21346 RVA: 0x001AE614 File Offset: 0x001AC814
	public static RedeemerItem GetRecurringRedeemer(this Item item)
	{
		if (item != null)
		{
			for (int i = 0; i < item.redeemers.Count; i++)
			{
				if (item.redeemers[i].IsRecurring())
				{
					return item.redeemers[i];
				}
			}
		}
		return null;
	}
}
