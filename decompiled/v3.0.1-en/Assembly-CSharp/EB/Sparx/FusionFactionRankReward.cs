using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200080C RID: 2060
	public class FusionFactionRankReward
	{
		// Token: 0x06003B85 RID: 15237 RVA: 0x0014B760 File Offset: 0x00149960
		public FusionFactionRankReward(eFaction faction, FusionGlobalSettingsFactionReputationData.eRankType rank, Hashtable data)
		{
			this.Faction = faction;
			this.Rank = rank;
			this.LootPackName = Dot.String("package", data, string.Empty);
			ArrayList arrayList = Dot.Array("range", data, null);
			if (arrayList != null)
			{
				this.RangeMin = Convert.ToInt32(arrayList[0]);
				this.RangeMax = Convert.ToInt32(arrayList[1]);
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06003B86 RID: 15238 RVA: 0x0014B7D0 File Offset: 0x001499D0
		// (set) Token: 0x06003B87 RID: 15239 RVA: 0x0014B7D8 File Offset: 0x001499D8
		public eFaction Faction { get; private set; }

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06003B88 RID: 15240 RVA: 0x0014B7E4 File Offset: 0x001499E4
		// (set) Token: 0x06003B89 RID: 15241 RVA: 0x0014B7EC File Offset: 0x001499EC
		public FusionGlobalSettingsFactionReputationData.eRankType Rank { get; private set; }

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x0014B7F8 File Offset: 0x001499F8
		// (set) Token: 0x06003B8B RID: 15243 RVA: 0x0014B800 File Offset: 0x00149A00
		public string LootPackName { get; private set; }

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06003B8C RID: 15244 RVA: 0x0014B80C File Offset: 0x00149A0C
		// (set) Token: 0x06003B8D RID: 15245 RVA: 0x0014B814 File Offset: 0x00149A14
		public int RangeMin { get; private set; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06003B8E RID: 15246 RVA: 0x0014B820 File Offset: 0x00149A20
		// (set) Token: 0x06003B8F RID: 15247 RVA: 0x0014B828 File Offset: 0x00149A28
		public int RangeMax { get; private set; }

		// Token: 0x06003B90 RID: 15248 RVA: 0x0014B834 File Offset: 0x00149A34
		public List<RedeemerItem> GetRedeemers()
		{
			FusionLootPackData lootPack = Hub.Instance.GetManager<FusionLootPacksManager>().Catalog.GetLootPack(this.LootPackName);
			return (lootPack == null) ? null : lootPack.Redeemers;
		}
	}
}
