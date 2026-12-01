using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000522 RID: 1314
	public class Faction
	{
		// Token: 0x0600225D RID: 8797 RVA: 0x0008C700 File Offset: 0x0008A900
		public Faction(Hashtable data = null)
		{
			this.Source = Dot.EmptyObject;
			this.Name = string.Empty;
			this._banner = string.Empty;
			this._bannerS3 = false;
			this.Description = string.Empty;
			this.Priority = 0;
			this.SelectionRedeemers = new List<RedeemerItem>();
			if (data != null)
			{
				this.Source = data;
				this.Name = Dot.Loc("name", data, string.Empty);
				this._banner = Dot.Loc("banner", data, string.Empty);
				this._bannerS3 = Dot.Bool("banners3", data, false);
				this.Description = Dot.Loc("desc", data, string.Empty);
				this.Priority = Dot.Integer("pr", data, 0);
				this.SelectionRedeemers = Dot.List<RedeemerItem>("selectionRedeemers", data, this.SelectionRedeemers, false);
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x0008C7E4 File Offset: 0x0008A9E4
		// (set) Token: 0x0600225F RID: 8799 RVA: 0x0008C7EC File Offset: 0x0008A9EC
		public string Name { get; private set; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x0008C7F8 File Offset: 0x0008A9F8
		// (set) Token: 0x06002261 RID: 8801 RVA: 0x0008C800 File Offset: 0x0008AA00
		public string Description { get; private set; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x0008C80C File Offset: 0x0008AA0C
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x0008C814 File Offset: 0x0008AA14
		public int Priority { get; private set; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x0008C820 File Offset: 0x0008AA20
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x0008C828 File Offset: 0x0008AA28
		public List<RedeemerItem> SelectionRedeemers { get; private set; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x0008C834 File Offset: 0x0008AA34
		// (set) Token: 0x06002267 RID: 8807 RVA: 0x0008C83C File Offset: 0x0008AA3C
		public Hashtable Source { get; private set; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x0008C848 File Offset: 0x0008AA48
		public string Banner
		{
			get
			{
				FactionsManager factionsManager = (!(Hub.Instance != null)) ? null : Hub.Instance.FactionsManager;
				if (factionsManager != null)
				{
					return factionsManager.BuildImagePath(this._banner, this._bannerS3);
				}
				return this._banner;
			}
		}

		// Token: 0x040015C0 RID: 5568
		private string _banner;

		// Token: 0x040015C1 RID: 5569
		private bool _bannerS3;
	}
}
