using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000830 RID: 2096
	public static class OpportunityExtensions
	{
		// Token: 0x06003CB7 RID: 15543 RVA: 0x0014E604 File Offset: 0x0014C804
		public static Color GetColor(this eOpportunityRarity rarity)
		{
			return ((eItemRarity)rarity).GetColor();
		}
	}
}
