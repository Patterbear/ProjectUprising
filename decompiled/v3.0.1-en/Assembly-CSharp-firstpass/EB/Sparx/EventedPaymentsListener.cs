using System;
using System.Collections.Generic;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x020004F0 RID: 1264
	public class EventedPaymentsListener : PaymentsListener
	{
		// Token: 0x14000030 RID: 48
		// (add) Token: 0x0600205A RID: 8282 RVA: 0x000840F8 File Offset: 0x000822F8
		// (remove) Token: 0x0600205B RID: 8283 RVA: 0x00084114 File Offset: 0x00082314
		public event Action OffersFetched;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x0600205C RID: 8284 RVA: 0x00084130 File Offset: 0x00082330
		// (remove) Token: 0x0600205D RID: 8285 RVA: 0x0008414C File Offset: 0x0008234C
		public event Action<string> OfferPurchaseFailed;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x0600205E RID: 8286 RVA: 0x00084168 File Offset: 0x00082368
		// (remove) Token: 0x0600205F RID: 8287 RVA: 0x00084184 File Offset: 0x00082384
		public event Action<Item, List<RedeemerItem>> OfferPurchaseSuceeded;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06002060 RID: 8288 RVA: 0x000841A0 File Offset: 0x000823A0
		// (remove) Token: 0x06002061 RID: 8289 RVA: 0x000841BC File Offset: 0x000823BC
		public event Action OfferPurchaseCanceled;

		// Token: 0x06002062 RID: 8290 RVA: 0x000841D8 File Offset: 0x000823D8
		public virtual void OnOffersFetched()
		{
			if (this.OffersFetched != null)
			{
				this.OffersFetched();
			}
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000841F0 File Offset: 0x000823F0
		public virtual void OnOfferPurchaseFailed(string error)
		{
			if (this.OfferPurchaseFailed != null)
			{
				this.OfferPurchaseFailed(error);
			}
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x0008420C File Offset: 0x0008240C
		public virtual void OnOfferPurchaseSuceeded(Item item, List<RedeemerItem> redeems)
		{
			if (this.OfferPurchaseSuceeded != null)
			{
				this.OfferPurchaseSuceeded(item, redeems);
			}
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x00084228 File Offset: 0x00082428
		public virtual void OnOfferPurchaseCanceled()
		{
			if (this.OfferPurchaseCanceled != null)
			{
				this.OfferPurchaseCanceled();
			}
		}
	}
}
