using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A96 RID: 2710
public static class GameStoreItemExtensions
{
	// Token: 0x06005363 RID: 21347 RVA: 0x001AE668 File Offset: 0x001AC868
	public static RedeemerItem GetRecurringRedeemer(this GameStoreItem item)
	{
		if (item != null)
		{
			List<RedeemerItem> list = null;
			if (item.Pricings != null && item.Pricings.Count > 0)
			{
				if (item.Pricings[0].Sale != null && item.Pricings[0].Sale.Count > 0)
				{
					list = item.Pricings[0].Sale;
				}
				else if (item.Pricings[0].Buy != null && item.Pricings[0].Buy.Count > 0)
				{
					list = item.Pricings[0].Buy;
				}
			}
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].IsRecurring())
					{
						return list[i];
					}
				}
			}
		}
		return null;
	}
}
