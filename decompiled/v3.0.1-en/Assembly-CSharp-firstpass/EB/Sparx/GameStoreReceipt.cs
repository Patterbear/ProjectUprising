using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000497 RID: 1175
	public class GameStoreReceipt : Dot.IDotListItem
	{
		// Token: 0x06001D3A RID: 7482 RVA: 0x0007BE10 File Offset: 0x0007A010
		public GameStoreReceipt(Hashtable data = null)
		{
			this.PurchasedCount = Dot.Integer("c", data, 0);
			this.itemResource = new ResourcesType("Item", data);
			this.LastPurchasedTime = Dot.Integer("ts", data, -1);
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x0007BE58 File Offset: 0x0007A058
		public bool IsValid
		{
			get
			{
				return this.PurchasedCount >= 0 && this.LastPurchasedTime >= -1;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x0007BE78 File Offset: 0x0007A078
		public bool IsExhausted
		{
			get
			{
				return !this.IsItemPurchasable() && this.NextGrowthTime == 0;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x0007BE94 File Offset: 0x0007A094
		// (set) Token: 0x06001D3E RID: 7486 RVA: 0x0007BE9C File Offset: 0x0007A09C
		public int PurchasedCount { get; private set; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001D3F RID: 7487 RVA: 0x0007BEA8 File Offset: 0x0007A0A8
		// (set) Token: 0x06001D40 RID: 7488 RVA: 0x0007BEB0 File Offset: 0x0007A0B0
		public int LastPurchasedTime { get; private set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x0007BEBC File Offset: 0x0007A0BC
		public int NextGrowthTime
		{
			get
			{
				return (this.itemResource == null) ? 0 : this.itemResource.NextGrowthTime;
			}
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x0007BEDC File Offset: 0x0007A0DC
		public bool IsItemPurchasable()
		{
			return this.itemResource.EstimateAmount() > 0L;
		}

		// Token: 0x04001372 RID: 4978
		private ResourcesType itemResource;
	}
}
