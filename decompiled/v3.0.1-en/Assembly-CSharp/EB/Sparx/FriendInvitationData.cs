using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000805 RID: 2053
	public class FriendInvitationData
	{
		// Token: 0x06003B66 RID: 15206 RVA: 0x0014B2B8 File Offset: 0x001494B8
		public FriendInvitationData(Hashtable data)
		{
			this.inviterID = new Id(Dot.Find("uid", data));
			this.inviterName = Dot.String("name", data, string.Empty);
			this.characterName = Dot.String("characterName", data, string.Empty);
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06003B67 RID: 15207 RVA: 0x0014B310 File Offset: 0x00149510
		// (set) Token: 0x06003B68 RID: 15208 RVA: 0x0014B318 File Offset: 0x00149518
		public Id inviterID { get; private set; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06003B69 RID: 15209 RVA: 0x0014B324 File Offset: 0x00149524
		// (set) Token: 0x06003B6A RID: 15210 RVA: 0x0014B32C File Offset: 0x0014952C
		public string inviterName { get; private set; }

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06003B6B RID: 15211 RVA: 0x0014B338 File Offset: 0x00149538
		// (set) Token: 0x06003B6C RID: 15212 RVA: 0x0014B340 File Offset: 0x00149540
		public string characterName { get; private set; }
	}
}
