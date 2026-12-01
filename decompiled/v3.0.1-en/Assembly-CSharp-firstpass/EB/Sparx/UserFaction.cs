using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000521 RID: 1313
	public class UserFaction
	{
		// Token: 0x06002254 RID: 8788 RVA: 0x0008C61C File Offset: 0x0008A81C
		public UserFaction(Hashtable data = null)
		{
			this.FactionId = string.Empty;
			this.SelectTime = 0;
			this.ExpectedExpiry = 0;
			this.Pending = false;
			if (data != null)
			{
				this.FactionId = Dot.String("id", data, string.Empty);
				this.SelectTime = Dot.Integer("ts", data, this.SelectTime);
				this.ExpectedExpiry = Dot.Integer("ee", data, this.ExpectedExpiry);
				this.Pending = Dot.Bool("p", data, this.Pending);
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x0008C6B0 File Offset: 0x0008A8B0
		// (set) Token: 0x06002256 RID: 8790 RVA: 0x0008C6B8 File Offset: 0x0008A8B8
		public string FactionId { get; private set; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06002257 RID: 8791 RVA: 0x0008C6C4 File Offset: 0x0008A8C4
		// (set) Token: 0x06002258 RID: 8792 RVA: 0x0008C6CC File Offset: 0x0008A8CC
		public int SelectTime { get; private set; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06002259 RID: 8793 RVA: 0x0008C6D8 File Offset: 0x0008A8D8
		// (set) Token: 0x0600225A RID: 8794 RVA: 0x0008C6E0 File Offset: 0x0008A8E0
		public int ExpectedExpiry { get; private set; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600225B RID: 8795 RVA: 0x0008C6EC File Offset: 0x0008A8EC
		// (set) Token: 0x0600225C RID: 8796 RVA: 0x0008C6F4 File Offset: 0x0008A8F4
		public bool Pending { get; private set; }
	}
}
