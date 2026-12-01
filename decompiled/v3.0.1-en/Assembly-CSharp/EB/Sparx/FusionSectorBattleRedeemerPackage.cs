using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000843 RID: 2115
	public class FusionSectorBattleRedeemerPackage
	{
		// Token: 0x06003D60 RID: 15712 RVA: 0x0014EFFC File Offset: 0x0014D1FC
		public FusionSectorBattleRedeemerPackage(Hashtable data)
		{
			this.Redeemers = new List<RedeemerItem>();
			this.PackageIcon = Dot.String("packageIcon", data, string.Empty);
			this.LargeIcon = Dot.String("largeIcon", data, string.Empty);
			this.PackageName = Dot.Loc("packageName", data, string.Empty);
			this.PackageDesc = Dot.Loc("packageDesc", data, string.Empty);
			ArrayList arrayList = Dot.Array("redeemers", data, new ArrayList());
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.Redeemers.Add(Hub.Instance.RedeemerManager.CreateOrFind(arrayList[i] as Hashtable));
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06003D61 RID: 15713 RVA: 0x0014F0C0 File Offset: 0x0014D2C0
		// (set) Token: 0x06003D62 RID: 15714 RVA: 0x0014F0C8 File Offset: 0x0014D2C8
		public string PackageIcon { get; set; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06003D63 RID: 15715 RVA: 0x0014F0D4 File Offset: 0x0014D2D4
		// (set) Token: 0x06003D64 RID: 15716 RVA: 0x0014F0DC File Offset: 0x0014D2DC
		public string LargeIcon { get; set; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06003D65 RID: 15717 RVA: 0x0014F0E8 File Offset: 0x0014D2E8
		// (set) Token: 0x06003D66 RID: 15718 RVA: 0x0014F0F0 File Offset: 0x0014D2F0
		public string PackageName { get; set; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06003D67 RID: 15719 RVA: 0x0014F0FC File Offset: 0x0014D2FC
		// (set) Token: 0x06003D68 RID: 15720 RVA: 0x0014F104 File Offset: 0x0014D304
		public string PackageDesc { get; set; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06003D69 RID: 15721 RVA: 0x0014F110 File Offset: 0x0014D310
		// (set) Token: 0x06003D6A RID: 15722 RVA: 0x0014F118 File Offset: 0x0014D318
		public List<RedeemerItem> Redeemers { get; set; }
	}
}
