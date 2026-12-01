using System;
using System.Collections.Generic;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x020004EF RID: 1263
	public interface PaymentsListener
	{
		// Token: 0x06002055 RID: 8277
		void OnOffersFetched();

		// Token: 0x06002056 RID: 8278
		void OnOfferPurchaseFailed(string error);

		// Token: 0x06002057 RID: 8279
		void OnOfferPurchaseSuceeded(Item item, List<RedeemerItem> redeems);

		// Token: 0x06002058 RID: 8280
		void OnOfferPurchaseCanceled();
	}
}
