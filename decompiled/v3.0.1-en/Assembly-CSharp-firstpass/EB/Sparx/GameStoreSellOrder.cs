using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200049D RID: 1181
	public class GameStoreSellOrder : GameStoreOrder
	{
		// Token: 0x06001D8B RID: 7563 RVA: 0x0007CD40 File Offset: 0x0007AF40
		public GameStoreSellOrder(GameStorePricing pricing, int quantity = 1, Hashtable context = null) : base(pricing, quantity, context)
		{
		}
	}
}
