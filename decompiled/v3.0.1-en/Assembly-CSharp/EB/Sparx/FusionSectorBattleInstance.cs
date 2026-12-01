using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200083E RID: 2110
	public class FusionSectorBattleInstance
	{
		// Token: 0x06003D0B RID: 15627 RVA: 0x0014EACC File Offset: 0x0014CCCC
		public FusionSectorBattleInstance()
		{
			this.DefeatRankRewards = new Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward>();
			this.VictoryRankRewards = new Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward>();
			this.StrongVictoryRankRewards = new Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward>();
			this.OverwhelmingVictoryRankRewards = new Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward>();
			this.DefeatCartelRankRewards = new Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward>();
			this.VictoryCartelRankRewards = new Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward>();
			this.StrongVictoryCartelRankRewards = new Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward>();
			this.OverwhelmingVictoryCartelRankRewards = new Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward>();
			this.MileStoneRewardRedemptions = new List<FusionSectorBattleMilestoneReward>();
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06003D0C RID: 15628 RVA: 0x0014EB44 File Offset: 0x0014CD44
		// (set) Token: 0x06003D0D RID: 15629 RVA: 0x0014EB4C File Offset: 0x0014CD4C
		public string SectorBattleInstanceId { get; set; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06003D0E RID: 15630 RVA: 0x0014EB58 File Offset: 0x0014CD58
		// (set) Token: 0x06003D0F RID: 15631 RVA: 0x0014EB60 File Offset: 0x0014CD60
		public string SectorBattleId { get; set; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06003D10 RID: 15632 RVA: 0x0014EB6C File Offset: 0x0014CD6C
		// (set) Token: 0x06003D11 RID: 15633 RVA: 0x0014EB74 File Offset: 0x0014CD74
		public eFusionSectorBattleInstanceStatus Status { get; set; }

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06003D12 RID: 15634 RVA: 0x0014EB80 File Offset: 0x0014CD80
		// (set) Token: 0x06003D13 RID: 15635 RVA: 0x0014EB88 File Offset: 0x0014CD88
		public string StarSystemId { get; set; }

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06003D14 RID: 15636 RVA: 0x0014EB94 File Offset: 0x0014CD94
		// (set) Token: 0x06003D15 RID: 15637 RVA: 0x0014EB9C File Offset: 0x0014CD9C
		public eFusionSectorBattleInstanceType Type { get; set; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06003D16 RID: 15638 RVA: 0x0014EBA8 File Offset: 0x0014CDA8
		// (set) Token: 0x06003D17 RID: 15639 RVA: 0x0014EBB0 File Offset: 0x0014CDB0
		public string Displayname { get; set; }

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06003D18 RID: 15640 RVA: 0x0014EBBC File Offset: 0x0014CDBC
		// (set) Token: 0x06003D19 RID: 15641 RVA: 0x0014EBC4 File Offset: 0x0014CDC4
		public string Description { get; set; }

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06003D1A RID: 15642 RVA: 0x0014EBD0 File Offset: 0x0014CDD0
		// (set) Token: 0x06003D1B RID: 15643 RVA: 0x0014EBD8 File Offset: 0x0014CDD8
		public long BattleReadinessRequired { get; set; }

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06003D1C RID: 15644 RVA: 0x0014EBE4 File Offset: 0x0014CDE4
		// (set) Token: 0x06003D1D RID: 15645 RVA: 0x0014EBEC File Offset: 0x0014CDEC
		public int Duration { get; set; }

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06003D1E RID: 15646 RVA: 0x0014EBF8 File Offset: 0x0014CDF8
		// (set) Token: 0x06003D1F RID: 15647 RVA: 0x0014EC00 File Offset: 0x0014CE00
		public Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> DefeatRankRewards { get; set; }

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06003D20 RID: 15648 RVA: 0x0014EC0C File Offset: 0x0014CE0C
		// (set) Token: 0x06003D21 RID: 15649 RVA: 0x0014EC14 File Offset: 0x0014CE14
		public Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward> DefeatCartelRankRewards { get; set; }

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06003D22 RID: 15650 RVA: 0x0014EC20 File Offset: 0x0014CE20
		// (set) Token: 0x06003D23 RID: 15651 RVA: 0x0014EC28 File Offset: 0x0014CE28
		public int DefeatFreedomRatingChange { get; set; }

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06003D24 RID: 15652 RVA: 0x0014EC34 File Offset: 0x0014CE34
		// (set) Token: 0x06003D25 RID: 15653 RVA: 0x0014EC3C File Offset: 0x0014CE3C
		public long VictoryPointsRequired { get; set; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06003D26 RID: 15654 RVA: 0x0014EC48 File Offset: 0x0014CE48
		// (set) Token: 0x06003D27 RID: 15655 RVA: 0x0014EC50 File Offset: 0x0014CE50
		public Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> VictoryRankRewards { get; set; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06003D28 RID: 15656 RVA: 0x0014EC5C File Offset: 0x0014CE5C
		// (set) Token: 0x06003D29 RID: 15657 RVA: 0x0014EC64 File Offset: 0x0014CE64
		public Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward> VictoryCartelRankRewards { get; set; }

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06003D2A RID: 15658 RVA: 0x0014EC70 File Offset: 0x0014CE70
		// (set) Token: 0x06003D2B RID: 15659 RVA: 0x0014EC78 File Offset: 0x0014CE78
		public int VictoryFreedomRatingChange { get; set; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06003D2C RID: 15660 RVA: 0x0014EC84 File Offset: 0x0014CE84
		// (set) Token: 0x06003D2D RID: 15661 RVA: 0x0014EC8C File Offset: 0x0014CE8C
		public long StrongVictoryPointsRequired { get; set; }

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06003D2E RID: 15662 RVA: 0x0014EC98 File Offset: 0x0014CE98
		// (set) Token: 0x06003D2F RID: 15663 RVA: 0x0014ECA0 File Offset: 0x0014CEA0
		public Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> StrongVictoryRankRewards { get; set; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06003D30 RID: 15664 RVA: 0x0014ECAC File Offset: 0x0014CEAC
		// (set) Token: 0x06003D31 RID: 15665 RVA: 0x0014ECB4 File Offset: 0x0014CEB4
		public Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward> StrongVictoryCartelRankRewards { get; set; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06003D32 RID: 15666 RVA: 0x0014ECC0 File Offset: 0x0014CEC0
		// (set) Token: 0x06003D33 RID: 15667 RVA: 0x0014ECC8 File Offset: 0x0014CEC8
		public int StrongVictoryFreedomRatingChange { get; set; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06003D34 RID: 15668 RVA: 0x0014ECD4 File Offset: 0x0014CED4
		// (set) Token: 0x06003D35 RID: 15669 RVA: 0x0014ECDC File Offset: 0x0014CEDC
		public long OverwhelmingVictoryPointsRequired { get; set; }

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06003D36 RID: 15670 RVA: 0x0014ECE8 File Offset: 0x0014CEE8
		// (set) Token: 0x06003D37 RID: 15671 RVA: 0x0014ECF0 File Offset: 0x0014CEF0
		public Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> OverwhelmingVictoryRankRewards { get; set; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06003D38 RID: 15672 RVA: 0x0014ECFC File Offset: 0x0014CEFC
		// (set) Token: 0x06003D39 RID: 15673 RVA: 0x0014ED04 File Offset: 0x0014CF04
		public Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward> OverwhelmingVictoryCartelRankRewards { get; set; }

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06003D3A RID: 15674 RVA: 0x0014ED10 File Offset: 0x0014CF10
		// (set) Token: 0x06003D3B RID: 15675 RVA: 0x0014ED18 File Offset: 0x0014CF18
		public int OverwhelmingVictoryFreedomRatingChange { get; set; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06003D3C RID: 15676 RVA: 0x0014ED24 File Offset: 0x0014CF24
		// (set) Token: 0x06003D3D RID: 15677 RVA: 0x0014ED2C File Offset: 0x0014CF2C
		public long Readiness { get; set; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06003D3E RID: 15678 RVA: 0x0014ED38 File Offset: 0x0014CF38
		// (set) Token: 0x06003D3F RID: 15679 RVA: 0x0014ED40 File Offset: 0x0014CF40
		public long VictoryPoints { get; set; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06003D40 RID: 15680 RVA: 0x0014ED4C File Offset: 0x0014CF4C
		// (set) Token: 0x06003D41 RID: 15681 RVA: 0x0014ED54 File Offset: 0x0014CF54
		public double ImperialBattleReadinessPointsPerMinute { get; set; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06003D42 RID: 15682 RVA: 0x0014ED60 File Offset: 0x0014CF60
		// (set) Token: 0x06003D43 RID: 15683 RVA: 0x0014ED68 File Offset: 0x0014CF68
		public int LivedAt { get; set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06003D44 RID: 15684 RVA: 0x0014ED74 File Offset: 0x0014CF74
		// (set) Token: 0x06003D45 RID: 15685 RVA: 0x0014ED7C File Offset: 0x0014CF7C
		public List<FusionSectorBattleMilestoneReward> MileStoneRewardRedemptions { get; set; }

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06003D46 RID: 15686 RVA: 0x0014ED88 File Offset: 0x0014CF88
		public int EndsAt
		{
			get
			{
				return this.LivedAt + this.Duration;
			}
		}
	}
}
