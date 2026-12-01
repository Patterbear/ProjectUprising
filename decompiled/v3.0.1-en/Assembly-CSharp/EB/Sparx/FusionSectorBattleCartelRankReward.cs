using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000841 RID: 2113
	public class FusionSectorBattleCartelRankReward : FusionSectorBattleRankRewardBase
	{
		// Token: 0x06003D4F RID: 15695 RVA: 0x0014EE70 File Offset: 0x0014D070
		public FusionSectorBattleCartelRankReward(Hashtable data) : base(data)
		{
			this.InfluenceLevel = Dot.Enum<eFusionSectorBattleCartelInfluenceLevel>("influenceLevel", data, eFusionSectorBattleCartelInfluenceLevel.NoInfluence);
			this.GoldBoost = Dot.Single("goldBoost", data, 0f);
			this.MagicFindBoost = Dot.Single("magicFindBoost", data, 0f);
			this.CartelXpBoost = Dot.Single("cartelXpBoost", data, 0f);
			this.CharacterXpBoost = Dot.Single("characterXpBoost", data, 0f);
			this.UltimateEnergyBoost = Dot.Single("ultimateChargerBoost", data, 0f);
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06003D51 RID: 15697 RVA: 0x0014EF18 File Offset: 0x0014D118
		// (set) Token: 0x06003D52 RID: 15698 RVA: 0x0014EF20 File Offset: 0x0014D120
		public float GoldBoost { get; private set; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06003D53 RID: 15699 RVA: 0x0014EF2C File Offset: 0x0014D12C
		// (set) Token: 0x06003D54 RID: 15700 RVA: 0x0014EF34 File Offset: 0x0014D134
		public float MagicFindBoost { get; private set; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06003D55 RID: 15701 RVA: 0x0014EF40 File Offset: 0x0014D140
		// (set) Token: 0x06003D56 RID: 15702 RVA: 0x0014EF48 File Offset: 0x0014D148
		public float CartelXpBoost { get; private set; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06003D57 RID: 15703 RVA: 0x0014EF54 File Offset: 0x0014D154
		// (set) Token: 0x06003D58 RID: 15704 RVA: 0x0014EF5C File Offset: 0x0014D15C
		public float CharacterXpBoost { get; private set; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06003D59 RID: 15705 RVA: 0x0014EF68 File Offset: 0x0014D168
		// (set) Token: 0x06003D5A RID: 15706 RVA: 0x0014EF70 File Offset: 0x0014D170
		public float UltimateEnergyBoost { get; private set; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06003D5B RID: 15707 RVA: 0x0014EF7C File Offset: 0x0014D17C
		// (set) Token: 0x06003D5C RID: 15708 RVA: 0x0014EF84 File Offset: 0x0014D184
		public eFusionSectorBattleCartelInfluenceLevel InfluenceLevel { get; set; }

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06003D5D RID: 15709 RVA: 0x0014EF90 File Offset: 0x0014D190
		public bool IsControl
		{
			get
			{
				return base.RankMax == 1U && base.RankMin == 1U;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06003D5E RID: 15710 RVA: 0x0014EFAC File Offset: 0x0014D1AC
		public string InfluenceRatingName
		{
			get
			{
				return "ID_UI_INFLUENCERATING_" + this.InfluenceLevel;
			}
		}

		// Token: 0x0400464E RID: 17998
		public static FusionSectorBattleCartelRankReward NoInfluence = new FusionSectorBattleCartelRankReward(new Hashtable());
	}
}
