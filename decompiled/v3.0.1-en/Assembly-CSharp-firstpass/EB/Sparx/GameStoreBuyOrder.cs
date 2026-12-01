using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200049C RID: 1180
	public class GameStoreBuyOrder : GameStoreOrder
	{
		// Token: 0x06001D8A RID: 7562 RVA: 0x0007CD34 File Offset: 0x0007AF34
		public GameStoreBuyOrder(GameStorePricing pricing, int quantity = 1, Hashtable context = null) : base(pricing, quantity, context)
		{
		}
	}
}
