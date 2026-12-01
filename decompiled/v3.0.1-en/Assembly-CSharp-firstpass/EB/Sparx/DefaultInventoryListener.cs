using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004E2 RID: 1250
	public class DefaultInventoryListener : InventoryListener
	{
		// Token: 0x06001FF4 RID: 8180 RVA: 0x00083A88 File Offset: 0x00081C88
		public void OnInventoryUpdated(Hashtable items)
		{
			Util.BroadcastMessage("OnInventoryUpdated", items);
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x00083A98 File Offset: 0x00081C98
		public void OnInventorySynced(int requestId)
		{
			Util.BroadcastMessage("OnInventorySynced");
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x00083AA4 File Offset: 0x00081CA4
		public void OnInventoryItemsAdded(int requestId, Hashtable items)
		{
			Util.BroadcastMessage("OnInventoryItemsAdded", items);
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x00083AB4 File Offset: 0x00081CB4
		public void OnInventoryPurchaseFailed(int requestId)
		{
			Util.BroadcastMessage("OnInventoryPurchaseFailed");
		}
	}
}
