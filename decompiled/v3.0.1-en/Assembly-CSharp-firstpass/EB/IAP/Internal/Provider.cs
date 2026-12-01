using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.IAP.Internal
{
	// Token: 0x020003FC RID: 1020
	public interface Provider
	{
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060018BC RID: 6332
		string Name { get; }

		// Token: 0x060018BD RID: 6333
		void PurchaseItem(Item item);

		// Token: 0x060018BE RID: 6334
		void Enumerate(Hashtable providerData, List<Item> items);

		// Token: 0x060018BF RID: 6335
		void Complete(Transaction transaction);

		// Token: 0x060018C0 RID: 6336
		void ReadyForReceipts();
	}
}
