using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200085A RID: 2138
	public class GuildLeaderboardEntryData
	{
		// Token: 0x06003E67 RID: 15975 RVA: 0x00151890 File Offset: 0x0014FA90
		public GuildLeaderboardEntryData(Hashtable data)
		{
			this.GuildId = Dot.String("guildId", data, string.Empty);
			this.Name = Dot.String("name", data, string.Empty);
			this.Emblem = Dot.Object("emblem", data, null);
			if (this.Emblem == null)
			{
				this.Emblem = new Hashtable();
			}
			this.Rank = Dot.Integer("rank", data, 1);
			this.Xp = Dot.Integer("xp", data, 0);
			this.MemberCount = Dot.Integer("memberCount", data, 0);
			this.Position = Dot.Integer("position", data, -1);
			this.LastPosition = Dot.Integer("lastPosition", data, this.Position);
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06003E68 RID: 15976 RVA: 0x00151958 File Offset: 0x0014FB58
		// (set) Token: 0x06003E69 RID: 15977 RVA: 0x00151960 File Offset: 0x0014FB60
		public string GuildId { get; set; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06003E6A RID: 15978 RVA: 0x0015196C File Offset: 0x0014FB6C
		// (set) Token: 0x06003E6B RID: 15979 RVA: 0x00151974 File Offset: 0x0014FB74
		public string Name { get; set; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06003E6C RID: 15980 RVA: 0x00151980 File Offset: 0x0014FB80
		// (set) Token: 0x06003E6D RID: 15981 RVA: 0x00151988 File Offset: 0x0014FB88
		public Hashtable Emblem { get; set; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06003E6E RID: 15982 RVA: 0x00151994 File Offset: 0x0014FB94
		// (set) Token: 0x06003E6F RID: 15983 RVA: 0x0015199C File Offset: 0x0014FB9C
		public int Rank { get; set; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06003E70 RID: 15984 RVA: 0x001519A8 File Offset: 0x0014FBA8
		// (set) Token: 0x06003E71 RID: 15985 RVA: 0x001519B0 File Offset: 0x0014FBB0
		public int Xp { get; set; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06003E72 RID: 15986 RVA: 0x001519BC File Offset: 0x0014FBBC
		// (set) Token: 0x06003E73 RID: 15987 RVA: 0x001519C4 File Offset: 0x0014FBC4
		public int MemberCount { get; set; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06003E74 RID: 15988 RVA: 0x001519D0 File Offset: 0x0014FBD0
		// (set) Token: 0x06003E75 RID: 15989 RVA: 0x001519D8 File Offset: 0x0014FBD8
		public int Position { get; set; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06003E76 RID: 15990 RVA: 0x001519E4 File Offset: 0x0014FBE4
		// (set) Token: 0x06003E77 RID: 15991 RVA: 0x001519EC File Offset: 0x0014FBEC
		public int LastPosition { get; set; }
	}
}
