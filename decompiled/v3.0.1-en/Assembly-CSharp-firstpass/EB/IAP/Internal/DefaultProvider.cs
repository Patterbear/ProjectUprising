using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.IAP.Internal
{
	// Token: 0x020003F8 RID: 1016
	internal class DefaultProvider : Provider
	{
		// Token: 0x0600189E RID: 6302 RVA: 0x0006813C File Offset: 0x0006633C
		private DefaultProvider(Config config)
		{
			this._config = config;
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x0006814C File Offset: 0x0006634C
		public static DefaultProvider Create(Config config)
		{
			return new DefaultProvider(config);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00068154 File Offset: 0x00066354
		public void PurchaseItem(Item item)
		{
			if (this._config.OnPurchaseFailed != null)
			{
				this._config.OnPurchaseFailed("Not supported");
			}
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x0006817C File Offset: 0x0006637C
		public void Enumerate(Hashtable providerData, List<Item> items)
		{
			foreach (Item item in items)
			{
				item.valid = true;
			}
			if (this._config.OnEnumerate != null)
			{
				this._config.OnEnumerate();
			}
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00068200 File Offset: 0x00066400
		public void ReadyForReceipts()
		{
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x00068204 File Offset: 0x00066404
		public void Complete(Transaction transaction)
		{
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x00068208 File Offset: 0x00066408
		public string Name
		{
			get
			{
				return "default";
			}
		}

		// Token: 0x0400106B RID: 4203
		private Config _config;
	}
}
