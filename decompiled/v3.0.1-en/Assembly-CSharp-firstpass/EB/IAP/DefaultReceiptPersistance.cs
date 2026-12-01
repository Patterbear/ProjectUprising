using System;
using System.Collections;

namespace EB.IAP
{
	// Token: 0x020003F1 RID: 1009
	public class DefaultReceiptPersistance : ReceiptPersistance
	{
		// Token: 0x06001876 RID: 6262 RVA: 0x00067700 File Offset: 0x00065900
		private void _Save(Hashtable ht)
		{
			SecurePrefs.SetJSON("payment-queue", ht);
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x00067710 File Offset: 0x00065910
		private Hashtable _Get()
		{
			Hashtable hashtable = SecurePrefs.GetJSON("payment-queue") as Hashtable;
			if (hashtable == null)
			{
				hashtable = new Hashtable();
			}
			return hashtable;
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0006773C File Offset: 0x0006593C
		public void AddPendingPurchaseReceipt(string token, string sku)
		{
			Hashtable pendingPurchaseReceipts = this.GetPendingPurchaseReceipts();
			pendingPurchaseReceipts[token] = sku;
			this._Save(pendingPurchaseReceipts);
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x00067760 File Offset: 0x00065960
		public bool RemovePendingPurchaseReceipt(string token)
		{
			Hashtable pendingPurchaseReceipts = this.GetPendingPurchaseReceipts();
			bool result = false;
			if (pendingPurchaseReceipts.ContainsKey(token))
			{
				result = true;
				pendingPurchaseReceipts.Remove(token);
			}
			this._Save(pendingPurchaseReceipts);
			return result;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x00067794 File Offset: 0x00065994
		public Hashtable GetPendingPurchaseReceipts()
		{
			return this._Get();
		}

		// Token: 0x04001029 RID: 4137
		private const string kKey = "payment-queue";
	}
}
