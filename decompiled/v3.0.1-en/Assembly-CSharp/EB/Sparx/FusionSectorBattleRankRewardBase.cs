using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200083F RID: 2111
	public class FusionSectorBattleRankRewardBase
	{
		// Token: 0x06003D47 RID: 15687 RVA: 0x0014ED98 File Offset: 0x0014CF98
		public FusionSectorBattleRankRewardBase(Hashtable data)
		{
			this.RankMin = Dot.UInteger("rankMin", data, 0U);
			this.RankMax = Dot.UInteger("rankMax", data, 0U);
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06003D48 RID: 15688 RVA: 0x0014EDD0 File Offset: 0x0014CFD0
		// (set) Token: 0x06003D49 RID: 15689 RVA: 0x0014EDD8 File Offset: 0x0014CFD8
		public uint RankMin { get; set; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06003D4A RID: 15690 RVA: 0x0014EDE4 File Offset: 0x0014CFE4
		// (set) Token: 0x06003D4B RID: 15691 RVA: 0x0014EDEC File Offset: 0x0014CFEC
		public uint RankMax { get; set; }
	}
}
