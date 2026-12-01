using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200049B RID: 1179
	public class GameStoreOrder
	{
		// Token: 0x06001D88 RID: 7560 RVA: 0x0007CC80 File Offset: 0x0007AE80
		protected GameStoreOrder(GameStorePricing pricing, int quantity, Hashtable context)
		{
			this.Pricing = pricing;
			this.Quantity = quantity;
			this.Context = context;
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0007CCA0 File Offset: 0x0007AEA0
		public Hashtable toHashTable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("version_id", this.Pricing.VersionID);
			hashtable.Add("set_id", this.Pricing.SetID);
			hashtable.Add("pricing_id", this.Pricing.PricingID);
			if (this.Quantity > 1)
			{
				hashtable.Add("quantity", this.Quantity);
			}
			if (this.Context != null)
			{
				hashtable.Add("context", this.Context);
			}
			return hashtable;
		}

		// Token: 0x04001394 RID: 5012
		public GameStorePricing Pricing;

		// Token: 0x04001395 RID: 5013
		public int Quantity;

		// Token: 0x04001396 RID: 5014
		public Hashtable Context;
	}
}
