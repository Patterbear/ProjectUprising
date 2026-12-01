using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200080B RID: 2059
	public class FusionFactionRankRewardSet
	{
		// Token: 0x06003B80 RID: 15232 RVA: 0x0014B68C File Offset: 0x0014988C
		public FusionFactionRankRewardSet(eFaction faction, Hashtable data)
		{
			this.RankRewards = new Dictionary<FusionGlobalSettingsFactionReputationData.eRankType, FusionFactionRankReward>();
			foreach (object obj in data.Keys)
			{
				Hashtable data2 = Dot.Object(obj.ToString(), data, null);
				FusionGlobalSettingsFactionReputationData.eRankType eRankType;
				if (SWATSpecificFactionExtensions.TryParseFactionReputationRank(obj.ToString(), out eRankType))
				{
					this.RankRewards.Add(eRankType, new FusionFactionRankReward(faction, eRankType, data2));
				}
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06003B81 RID: 15233 RVA: 0x0014B738 File Offset: 0x00149938
		// (set) Token: 0x06003B82 RID: 15234 RVA: 0x0014B740 File Offset: 0x00149940
		public eFaction Faction { get; private set; }

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06003B83 RID: 15235 RVA: 0x0014B74C File Offset: 0x0014994C
		// (set) Token: 0x06003B84 RID: 15236 RVA: 0x0014B754 File Offset: 0x00149954
		public Dictionary<FusionGlobalSettingsFactionReputationData.eRankType, FusionFactionRankReward> RankRewards { get; private set; }
	}
}
