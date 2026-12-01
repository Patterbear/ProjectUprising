using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000844 RID: 2116
	public class FusionSectorBattleParticipant
	{
		// Token: 0x06003D6B RID: 15723 RVA: 0x0014F124 File Offset: 0x0014D324
		public FusionSectorBattleParticipant()
		{
			this.Uid = 0;
			this.CharacterId = 0;
			this.CharacterName = string.Empty;
			this.VictoryPoints = 0;
			this.BattlePlans = 0;
			this.CurrentRank = -1;
			this.ReadinessEarned = 0;
			this.BattlePlansConverted = 0;
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06003D6C RID: 15724 RVA: 0x0014F174 File Offset: 0x0014D374
		// (set) Token: 0x06003D6D RID: 15725 RVA: 0x0014F17C File Offset: 0x0014D37C
		public int Uid { get; set; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06003D6E RID: 15726 RVA: 0x0014F188 File Offset: 0x0014D388
		// (set) Token: 0x06003D6F RID: 15727 RVA: 0x0014F190 File Offset: 0x0014D390
		public int CharacterId { get; set; }

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06003D70 RID: 15728 RVA: 0x0014F19C File Offset: 0x0014D39C
		// (set) Token: 0x06003D71 RID: 15729 RVA: 0x0014F1A4 File Offset: 0x0014D3A4
		public string CharacterName { get; set; }

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06003D72 RID: 15730 RVA: 0x0014F1B0 File Offset: 0x0014D3B0
		// (set) Token: 0x06003D73 RID: 15731 RVA: 0x0014F1B8 File Offset: 0x0014D3B8
		public int VictoryPoints { get; set; }

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06003D74 RID: 15732 RVA: 0x0014F1C4 File Offset: 0x0014D3C4
		// (set) Token: 0x06003D75 RID: 15733 RVA: 0x0014F1CC File Offset: 0x0014D3CC
		public int BattlePlans { get; set; }

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06003D76 RID: 15734 RVA: 0x0014F1D8 File Offset: 0x0014D3D8
		// (set) Token: 0x06003D77 RID: 15735 RVA: 0x0014F1E0 File Offset: 0x0014D3E0
		public int CurrentRank { get; set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06003D78 RID: 15736 RVA: 0x0014F1EC File Offset: 0x0014D3EC
		// (set) Token: 0x06003D79 RID: 15737 RVA: 0x0014F1F4 File Offset: 0x0014D3F4
		public int ReadinessEarned { get; set; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06003D7A RID: 15738 RVA: 0x0014F200 File Offset: 0x0014D400
		// (set) Token: 0x06003D7B RID: 15739 RVA: 0x0014F208 File Offset: 0x0014D408
		public bool ReadinessJustConverted { get; set; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06003D7C RID: 15740 RVA: 0x0014F214 File Offset: 0x0014D414
		// (set) Token: 0x06003D7D RID: 15741 RVA: 0x0014F21C File Offset: 0x0014D41C
		public int BattlePlansConverted { get; set; }

		// Token: 0x06003D7E RID: 15742 RVA: 0x0014F228 File Offset: 0x0014D428
		public void RepopulateData(Hashtable data)
		{
			Hashtable hashtable = Dot.Object("battleParticipant", data, null);
			if (hashtable != null)
			{
				this.Uid = Dot.Integer("uid", hashtable, 0);
				this.CharacterId = Dot.Integer("characterId", hashtable, 0);
				this.CharacterName = Dot.String("characterName", hashtable, string.Empty);
				this.VictoryPoints = Dot.Integer("victoryPoints", hashtable, 0);
				this.BattlePlans = Dot.Integer("battlePlans", hashtable, 0);
				this.CurrentRank = Dot.Integer("currentRank", hashtable, -1);
				this.ReadinessEarned = Dot.Integer("readiness", hashtable, 0);
				this.BattlePlansConverted = Dot.Integer("battlePlansConverted", hashtable, 0);
			}
		}
	}
}
