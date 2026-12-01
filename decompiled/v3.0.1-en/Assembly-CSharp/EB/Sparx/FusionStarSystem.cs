using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200083B RID: 2107
	public class FusionStarSystem : MapElementBase
	{
		// Token: 0x06003CCB RID: 15563 RVA: 0x0014E71C File Offset: 0x0014C91C
		public FusionStarSystem()
		{
			this.Battles = new List<string>();
			this.FirstBattleParticipantLeaderboardName = string.Empty;
			this.FirstBattleGuildLeaderboardName = string.Empty;
			this.LastBattleParticipantLeaderboardName = string.Empty;
			this.LastBattleGuildLeaderboardName = string.Empty;
			this.CurrentBattleParticipantLeaderboardName = "sectorBattleParticipant";
			this.CurrentBattleGuildLeaderboardName = "sectorBattleGuild";
			this.Worlds = new List<FusionWorld>();
			this.SectorBattleInstances = new List<FusionSectorBattleInstance>();
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06003CCC RID: 15564 RVA: 0x0014E794 File Offset: 0x0014C994
		// (set) Token: 0x06003CCD RID: 15565 RVA: 0x0014E79C File Offset: 0x0014C99C
		public bool Enabled { get; set; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06003CCE RID: 15566 RVA: 0x0014E7A8 File Offset: 0x0014C9A8
		// (set) Token: 0x06003CCF RID: 15567 RVA: 0x0014E7B0 File Offset: 0x0014C9B0
		public List<FusionWorld> Worlds { get; set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06003CD0 RID: 15568 RVA: 0x0014E7BC File Offset: 0x0014C9BC
		// (set) Token: 0x06003CD1 RID: 15569 RVA: 0x0014E7C4 File Offset: 0x0014C9C4
		public uint MaxFreedomRating { get; set; }

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06003CD2 RID: 15570 RVA: 0x0014E7D0 File Offset: 0x0014C9D0
		// (set) Token: 0x06003CD3 RID: 15571 RVA: 0x0014E7D8 File Offset: 0x0014C9D8
		public string Prefab { get; set; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06003CD4 RID: 15572 RVA: 0x0014E7E4 File Offset: 0x0014C9E4
		// (set) Token: 0x06003CD5 RID: 15573 RVA: 0x0014E7EC File Offset: 0x0014C9EC
		public string FirstBattleParticipantLeaderboardName { get; set; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06003CD6 RID: 15574 RVA: 0x0014E7F8 File Offset: 0x0014C9F8
		// (set) Token: 0x06003CD7 RID: 15575 RVA: 0x0014E800 File Offset: 0x0014CA00
		public string FirstBattleGuildLeaderboardName { get; set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06003CD8 RID: 15576 RVA: 0x0014E80C File Offset: 0x0014CA0C
		// (set) Token: 0x06003CD9 RID: 15577 RVA: 0x0014E814 File Offset: 0x0014CA14
		public string LastBattleParticipantLeaderboardName { get; set; }

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06003CDA RID: 15578 RVA: 0x0014E820 File Offset: 0x0014CA20
		// (set) Token: 0x06003CDB RID: 15579 RVA: 0x0014E828 File Offset: 0x0014CA28
		public string LastBattleGuildLeaderboardName { get; set; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06003CDC RID: 15580 RVA: 0x0014E834 File Offset: 0x0014CA34
		// (set) Token: 0x06003CDD RID: 15581 RVA: 0x0014E83C File Offset: 0x0014CA3C
		public string CurrentBattleParticipantLeaderboardName { get; private set; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06003CDE RID: 15582 RVA: 0x0014E848 File Offset: 0x0014CA48
		// (set) Token: 0x06003CDF RID: 15583 RVA: 0x0014E850 File Offset: 0x0014CA50
		public string CurrentBattleGuildLeaderboardName { get; private set; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06003CE0 RID: 15584 RVA: 0x0014E85C File Offset: 0x0014CA5C
		// (set) Token: 0x06003CE1 RID: 15585 RVA: 0x0014E864 File Offset: 0x0014CA64
		public uint FreedomRating { get; set; }

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06003CE2 RID: 15586 RVA: 0x0014E870 File Offset: 0x0014CA70
		// (set) Token: 0x06003CE3 RID: 15587 RVA: 0x0014E878 File Offset: 0x0014CA78
		public eFusionStarSystemStatus Status { get; set; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06003CE4 RID: 15588 RVA: 0x0014E884 File Offset: 0x0014CA84
		// (set) Token: 0x06003CE5 RID: 15589 RVA: 0x0014E88C File Offset: 0x0014CA8C
		public List<FusionSectorBattleInstance> SectorBattleInstances { get; set; }

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06003CE6 RID: 15590 RVA: 0x0014E898 File Offset: 0x0014CA98
		// (set) Token: 0x06003CE7 RID: 15591 RVA: 0x0014E8A0 File Offset: 0x0014CAA0
		public bool CounterAttackInProgress { get; set; }

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06003CE8 RID: 15592 RVA: 0x0014E8AC File Offset: 0x0014CAAC
		// (set) Token: 0x06003CE9 RID: 15593 RVA: 0x0014E8B4 File Offset: 0x0014CAB4
		public List<string> Battles { get; set; }

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06003CEA RID: 15594 RVA: 0x0014E8C0 File Offset: 0x0014CAC0
		// (set) Token: 0x06003CEB RID: 15595 RVA: 0x0014E8C8 File Offset: 0x0014CAC8
		public string SystemControlGuildName { get; set; }

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06003CEC RID: 15596 RVA: 0x0014E8D4 File Offset: 0x0014CAD4
		// (set) Token: 0x06003CED RID: 15597 RVA: 0x0014E8DC File Offset: 0x0014CADC
		public Hashtable SystemControlGuildEmblem { get; set; }

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06003CEE RID: 15598 RVA: 0x0014E8E8 File Offset: 0x0014CAE8
		// (set) Token: 0x06003CEF RID: 15599 RVA: 0x0014E918 File Offset: 0x0014CB18
		public string FirstBattleId
		{
			get
			{
				if (this.Battles.Count <= 0)
				{
					return string.Empty;
				}
				return this.Battles[0];
			}
			private set
			{
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x0014E91C File Offset: 0x0014CB1C
		// (set) Token: 0x06003CF1 RID: 15601 RVA: 0x0014E958 File Offset: 0x0014CB58
		public string LastBattleId
		{
			get
			{
				if (this.Battles.Count <= 0)
				{
					return string.Empty;
				}
				return this.Battles[this.Battles.Count - 1];
			}
			private set
			{
			}
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x0014E95C File Offset: 0x0014CB5C
		public string GetLeaderboardName(eBattleLeaderboardTime time, eBattleLeaderboardType type)
		{
			switch (time)
			{
			case eBattleLeaderboardTime.First:
				return (type != eBattleLeaderboardType.Guild) ? this.FirstBattleParticipantLeaderboardName : this.FirstBattleGuildLeaderboardName;
			case eBattleLeaderboardTime.Current:
				return (type != eBattleLeaderboardType.Guild) ? this.CurrentBattleParticipantLeaderboardName : this.CurrentBattleGuildLeaderboardName;
			case eBattleLeaderboardTime.Last:
				return (type != eBattleLeaderboardType.Guild) ? this.LastBattleParticipantLeaderboardName : this.LastBattleGuildLeaderboardName;
			default:
				return string.Empty;
			}
		}
	}
}
