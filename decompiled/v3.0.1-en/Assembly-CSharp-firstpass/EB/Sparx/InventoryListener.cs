using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004EA RID: 1258
	public interface InventoryListener
	{
		// Token: 0x06002037 RID: 8247
		void OnInventoryUpdated(Hashtable items);

		// Token: 0x06002038 RID: 8248
		void OnInventorySynced(int requestId);

		// Token: 0x06002039 RID: 8249
		void OnInventoryItemsAdded(int requestId, Hashtable items);

		// Token: 0x0600203A RID: 8250
		void OnInventoryPurchaseFailed(int requestId);
	}
}
