using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008AA RID: 2218
	public class FusionFactionRankRewardsManager : AutoRefreshingManager
	{
		// Token: 0x060041C4 RID: 16836 RVA: 0x0015A948 File Offset: 0x00158B48
		public FusionFactionRankRewardsManager() : base("fusionRankRewards", 1)
		{
			this.Catalog = new FusionFactionRankRewardCatalog();
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060041C5 RID: 16837 RVA: 0x0015A964 File Offset: 0x00158B64
		// (set) Token: 0x060041C6 RID: 16838 RVA: 0x0015A96C File Offset: 0x00158B6C
		public FusionFactionRankRewardCatalog Catalog { get; private set; }

		// Token: 0x060041C7 RID: 16839 RVA: 0x0015A978 File Offset: 0x00158B78
		public override void OnData(Hashtable data, Action<bool> callback)
		{
			this.Catalog.OnData(data);
			callback(true);
		}
	}
}
