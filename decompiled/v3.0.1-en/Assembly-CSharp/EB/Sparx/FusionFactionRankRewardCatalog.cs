using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200080A RID: 2058
	public class FusionFactionRankRewardCatalog
	{
		// Token: 0x06003B7B RID: 15227 RVA: 0x0014B550 File Offset: 0x00149750
		public FusionFactionRankRewardCatalog()
		{
			this.MonthlyRewards = new Dictionary<eFaction, FusionFactionRankRewardSet>();
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06003B7C RID: 15228 RVA: 0x0014B564 File Offset: 0x00149764
		// (set) Token: 0x06003B7D RID: 15229 RVA: 0x0014B56C File Offset: 0x0014976C
		public Dictionary<eFaction, FusionFactionRankRewardSet> MonthlyRewards { get; private set; }

		// Token: 0x06003B7E RID: 15230 RVA: 0x0014B578 File Offset: 0x00149778
		public void OnData(Hashtable data)
		{
			this.MonthlyRewards.Clear();
			Hashtable hashtable = Dot.Object("monthly", data, null);
			if (hashtable != null)
			{
				foreach (object obj in hashtable.Keys)
				{
					Hashtable data2 = Dot.Object(obj.ToString(), hashtable, null);
					eFaction eFaction;
					if (SWATSpecificFactionExtensions.TryParseFaction(obj.ToString(), out eFaction))
					{
						this.MonthlyRewards.Add(eFaction, new FusionFactionRankRewardSet(eFaction, data2));
					}
					else
					{
						Debug.LogError("Couldn't parse faction: " + obj.ToString(), new object[0]);
					}
				}
			}
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x0014B654 File Offset: 0x00149854
		public FusionFactionRankReward GetRankRewards(eFaction faction, FusionGlobalSettingsFactionReputationData.eRankType rank)
		{
			FusionFactionRankRewardSet fusionFactionRankRewardSet = null;
			this.MonthlyRewards.TryGetValue(faction, out fusionFactionRankRewardSet);
			if (fusionFactionRankRewardSet != null)
			{
				FusionFactionRankReward result = null;
				fusionFactionRankRewardSet.RankRewards.TryGetValue(rank, out result);
				return result;
			}
			return null;
		}
	}
}
