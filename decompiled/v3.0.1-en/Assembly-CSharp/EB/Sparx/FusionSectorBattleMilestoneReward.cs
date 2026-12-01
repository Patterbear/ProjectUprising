using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000842 RID: 2114
	public class FusionSectorBattleMilestoneReward
	{
		// Token: 0x06003D5F RID: 15711 RVA: 0x0014EFC4 File Offset: 0x0014D1C4
		public FusionSectorBattleMilestoneReward(Hashtable data)
		{
			this.RedeemerPackage = new FusionSectorBattleRedeemerPackage(Dot.Object("redeemerPackage", data, new Hashtable()));
			this.milestone = Dot.Integer("victoryPoints", data, 0);
		}

		// Token: 0x04004655 RID: 18005
		public FusionSectorBattleRedeemerPackage RedeemerPackage;

		// Token: 0x04004656 RID: 18006
		public int milestone;
	}
}
