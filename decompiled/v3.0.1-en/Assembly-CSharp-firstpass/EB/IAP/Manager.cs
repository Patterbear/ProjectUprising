using System;
using System.Collections;
using System.Collections.Generic;
using EB.IAP.Internal;

namespace EB.IAP
{
	// Token: 0x020003F7 RID: 1015
	public class Manager
	{
		// Token: 0x06001897 RID: 6295 RVA: 0x000680AC File Offset: 0x000662AC
		public Manager(Config config)
		{
			this._provider = ProviderFactory.Create(config);
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x000680C0 File Offset: 0x000662C0
		public string ProviderName
		{
			get
			{
				return this._provider.Name;
			}
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x000680D0 File Offset: 0x000662D0
		public void PurchaseItem(Item item)
		{
			this._provider.PurchaseItem(item);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x000680E0 File Offset: 0x000662E0
		public void Enumerate(Hashtable providerData, List<Item> items)
		{
			this._provider.Enumerate(providerData, items);
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x000680F0 File Offset: 0x000662F0
		public void Complete(Transaction t)
		{
			this._provider.Complete(t);
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00068100 File Offset: 0x00066300
		public void ReadyForReceipts()
		{
			this._provider.ReadyForReceipts();
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00068110 File Offset: 0x00066310
		public void CheckPromoEligible(Action<string> callback)
		{
			IAPGoogleProvider iapgoogleProvider = this._provider as IAPGoogleProvider;
			if (iapgoogleProvider != null)
			{
				iapgoogleProvider.CheckPromoEligible(callback);
			}
		}

		// Token: 0x0400106A RID: 4202
		private Provider _provider;
	}
}
