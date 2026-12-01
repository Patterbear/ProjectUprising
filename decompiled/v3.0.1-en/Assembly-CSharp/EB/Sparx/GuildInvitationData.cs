using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000859 RID: 2137
	public class GuildInvitationData
	{
		// Token: 0x06003E58 RID: 15960 RVA: 0x00151754 File Offset: 0x0014F954
		public GuildInvitationData(Hashtable data)
		{
			this.GuildId = Dot.String("guildId", data, string.Empty);
			this.Name = Dot.String("name", data, string.Empty);
			this.Emblem = Dot.Object("emblem", data, null);
			if (this.Emblem == null)
			{
				this.Emblem = new Hashtable();
			}
			this.MemberCount = Dot.Integer("memberCount", data, 0);
			this.Rank = Dot.Integer("rank", data, 1);
			this.Xp = Dot.Integer("xp", data, 0);
			this.Timpstamp = Dot.Integer("_ts", data, 0);
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06003E59 RID: 15961 RVA: 0x00151804 File Offset: 0x0014FA04
		// (set) Token: 0x06003E5A RID: 15962 RVA: 0x0015180C File Offset: 0x0014FA0C
		public string GuildId { get; set; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06003E5B RID: 15963 RVA: 0x00151818 File Offset: 0x0014FA18
		// (set) Token: 0x06003E5C RID: 15964 RVA: 0x00151820 File Offset: 0x0014FA20
		public string Name { get; set; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06003E5D RID: 15965 RVA: 0x0015182C File Offset: 0x0014FA2C
		// (set) Token: 0x06003E5E RID: 15966 RVA: 0x00151834 File Offset: 0x0014FA34
		public Hashtable Emblem { get; set; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06003E5F RID: 15967 RVA: 0x00151840 File Offset: 0x0014FA40
		// (set) Token: 0x06003E60 RID: 15968 RVA: 0x00151848 File Offset: 0x0014FA48
		public int MemberCount { get; set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06003E61 RID: 15969 RVA: 0x00151854 File Offset: 0x0014FA54
		// (set) Token: 0x06003E62 RID: 15970 RVA: 0x0015185C File Offset: 0x0014FA5C
		public int Rank { get; set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06003E63 RID: 15971 RVA: 0x00151868 File Offset: 0x0014FA68
		// (set) Token: 0x06003E64 RID: 15972 RVA: 0x00151870 File Offset: 0x0014FA70
		public int Xp { get; set; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06003E65 RID: 15973 RVA: 0x0015187C File Offset: 0x0014FA7C
		// (set) Token: 0x06003E66 RID: 15974 RVA: 0x00151884 File Offset: 0x0014FA84
		public int Timpstamp { get; set; }
	}
}
