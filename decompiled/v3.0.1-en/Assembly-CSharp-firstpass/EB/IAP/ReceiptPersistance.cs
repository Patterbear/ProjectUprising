using System;
using System.Collections;

namespace EB.IAP
{
	// Token: 0x020003F0 RID: 1008
	public interface ReceiptPersistance
	{
		// Token: 0x06001872 RID: 6258
		void AddPendingPurchaseReceipt(string token, string sku);

		// Token: 0x06001873 RID: 6259
		bool RemovePendingPurchaseReceipt(string token);

		// Token: 0x06001874 RID: 6260
		Hashtable GetPendingPurchaseReceipts();
	}
}
