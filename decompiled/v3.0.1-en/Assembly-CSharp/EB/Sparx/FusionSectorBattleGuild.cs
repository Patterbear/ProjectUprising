using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000845 RID: 2117
	public class FusionSectorBattleGuild
	{
		// Token: 0x06003D7F RID: 15743 RVA: 0x0014F2DC File Offset: 0x0014D4DC
		public FusionSectorBattleGuild()
		{
			this.GuildId = string.Empty;
			this.GuildName = string.Empty;
			this.VictoryPoints = 0;
			this.CurrentRank = -1;
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06003D80 RID: 15744 RVA: 0x0014F314 File Offset: 0x0014D514
		// (set) Token: 0x06003D81 RID: 15745 RVA: 0x0014F31C File Offset: 0x0014D51C
		public string GuildId { get; set; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06003D82 RID: 15746 RVA: 0x0014F328 File Offset: 0x0014D528
		// (set) Token: 0x06003D83 RID: 15747 RVA: 0x0014F330 File Offset: 0x0014D530
		public string GuildName { get; set; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06003D84 RID: 15748 RVA: 0x0014F33C File Offset: 0x0014D53C
		// (set) Token: 0x06003D85 RID: 15749 RVA: 0x0014F344 File Offset: 0x0014D544
		public int VictoryPoints { get; set; }

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06003D86 RID: 15750 RVA: 0x0014F350 File Offset: 0x0014D550
		// (set) Token: 0x06003D87 RID: 15751 RVA: 0x0014F358 File Offset: 0x0014D558
		public int CurrentRank { get; set; }

		// Token: 0x06003D88 RID: 15752 RVA: 0x0014F364 File Offset: 0x0014D564
		public void RepopulateData(Hashtable data)
		{
			Hashtable obj = Dot.Object("battleGuild", data, null);
			this.GuildId = Dot.String("guildId", obj, string.Empty);
			this.GuildName = Dot.String("guildName", obj, string.Empty);
			this.VictoryPoints = Dot.Integer("victoryPoints", obj, 0);
			this.CurrentRank = Dot.Integer("currentRank", obj, -1);
		}
	}
}
