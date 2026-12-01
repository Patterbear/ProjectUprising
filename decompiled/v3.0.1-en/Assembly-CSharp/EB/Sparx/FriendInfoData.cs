using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000804 RID: 2052
	public class FriendInfoData
	{
		// Token: 0x06003B5D RID: 15197 RVA: 0x0014B228 File Offset: 0x00149428
		public FriendInfoData(Hashtable data)
		{
			this.PlayerId = new Id(Dot.Find("uid", data));
			this.Name = Dot.String("name", data, string.Empty);
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06003B5E RID: 15198 RVA: 0x0014B268 File Offset: 0x00149468
		// (set) Token: 0x06003B5F RID: 15199 RVA: 0x0014B270 File Offset: 0x00149470
		public Id PlayerId { get; private set; }

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06003B60 RID: 15200 RVA: 0x0014B27C File Offset: 0x0014947C
		// (set) Token: 0x06003B61 RID: 15201 RVA: 0x0014B284 File Offset: 0x00149484
		public string Name { get; private set; }

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06003B62 RID: 15202 RVA: 0x0014B290 File Offset: 0x00149490
		// (set) Token: 0x06003B63 RID: 15203 RVA: 0x0014B298 File Offset: 0x00149498
		public string GuildId { get; private set; }

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06003B64 RID: 15204 RVA: 0x0014B2A4 File Offset: 0x001494A4
		// (set) Token: 0x06003B65 RID: 15205 RVA: 0x0014B2AC File Offset: 0x001494AC
		public Hashtable GuildEmblem { get; private set; }

		// Token: 0x040044F2 RID: 17650
		public float lastUpdateTimestamp;

		// Token: 0x040044F3 RID: 17651
		public bool isOnline;
	}
}
