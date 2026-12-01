using System;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200002F RID: 47
	public interface IAmazonIapV2
	{
		// Token: 0x06000198 RID: 408
		RequestOutput GetUserData();

		// Token: 0x06000199 RID: 409
		RequestOutput Purchase(SkuInput skuInput);

		// Token: 0x0600019A RID: 410
		RequestOutput GetProductData(SkusInput skusInput);

		// Token: 0x0600019B RID: 411
		RequestOutput GetPurchaseUpdates(ResetInput resetInput);

		// Token: 0x0600019C RID: 412
		void NotifyFulfillment(NotifyFulfillmentInput notifyFulfillmentInput);

		// Token: 0x0600019D RID: 413
		void UnityFireEvent(string jsonMessage);

		// Token: 0x0600019E RID: 414
		void AddGetUserDataResponseListener(GetUserDataResponseDelegate responseDelegate);

		// Token: 0x0600019F RID: 415
		void RemoveGetUserDataResponseListener(GetUserDataResponseDelegate responseDelegate);

		// Token: 0x060001A0 RID: 416
		void AddPurchaseResponseListener(PurchaseResponseDelegate responseDelegate);

		// Token: 0x060001A1 RID: 417
		void RemovePurchaseResponseListener(PurchaseResponseDelegate responseDelegate);

		// Token: 0x060001A2 RID: 418
		void AddGetProductDataResponseListener(GetProductDataResponseDelegate responseDelegate);

		// Token: 0x060001A3 RID: 419
		void RemoveGetProductDataResponseListener(GetProductDataResponseDelegate responseDelegate);

		// Token: 0x060001A4 RID: 420
		void AddGetPurchaseUpdatesResponseListener(GetPurchaseUpdatesResponseDelegate responseDelegate);

		// Token: 0x060001A5 RID: 421
		void RemoveGetPurchaseUpdatesResponseListener(GetPurchaseUpdatesResponseDelegate responseDelegate);
	}
}
