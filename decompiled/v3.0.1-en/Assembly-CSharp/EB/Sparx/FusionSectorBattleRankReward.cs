using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000840 RID: 2112
	public class FusionSectorBattleRankReward : FusionSectorBattleRankRewardBase
	{
		// Token: 0x06003D4C RID: 15692 RVA: 0x0014EDF8 File Offset: 0x0014CFF8
		public FusionSectorBattleRankReward(Hashtable data) : base(data)
		{
			this.RedeemerPackages = new List<FusionSectorBattleRedeemerPackage>();
			ArrayList arrayList = Dot.Array("redeemerPackages", data, new ArrayList());
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.RedeemerPackages.Add(new FusionSectorBattleRedeemerPackage(arrayList[i] as Hashtable));
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06003D4D RID: 15693 RVA: 0x0014EE5C File Offset: 0x0014D05C
		// (set) Token: 0x06003D4E RID: 15694 RVA: 0x0014EE64 File Offset: 0x0014D064
		public List<FusionSectorBattleRedeemerPackage> RedeemerPackages { get; private set; }
	}
}
