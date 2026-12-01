using System;
using System.Collections.Generic;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x020004E5 RID: 1253
	public class DefaultPaymentsListener : EventedPaymentsListener
	{
		// Token: 0x0600201A RID: 8218 RVA: 0x00083FEC File Offset: 0x000821EC
		public override void OnOffersFetched()
		{
			base.OnOffersFetched();
			Util.BroadcastMessage("OnOffersFetched");
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x00084000 File Offset: 0x00082200
		public override void OnOfferPurchaseFailed(string error)
		{
			base.OnOfferPurchaseFailed(error);
			Util.BroadcastMessage("OnOfferPurchaseFailed", error);
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x00084014 File Offset: 0x00082214
		public override void OnOfferPurchaseSuceeded(Item item, List<RedeemerItem> redeems)
		{
			base.OnOfferPurchaseSuceeded(item, redeems);
			KeyValuePair<Item, List<RedeemerItem>> keyValuePair = new KeyValuePair<Item, List<RedeemerItem>>(item, redeems);
			Util.BroadcastMessage("OnOfferPurchaseSuceeded", keyValuePair);
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x00084044 File Offset: 0x00082244
		public override void OnOfferPurchaseCanceled()
		{
			base.OnOfferPurchaseCanceled();
			Util.BroadcastMessage("OnOfferPurchaseCanceled");
		}
	}
}
