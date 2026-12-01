using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000490 RID: 1168
	public class GachaCategory : Dot.IDotListItem
	{
		// Token: 0x06001D09 RID: 7433 RVA: 0x0007B374 File Offset: 0x00079574
		public GachaCategory(Hashtable data = null)
		{
			if (data != null)
			{
				this.Name = Dot.String("name", data, string.Empty);
				this.Items = Dot.List<RedeemerItem>("items", data, null, false);
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06001D0A RID: 7434 RVA: 0x0007B3B8 File Offset: 0x000795B8
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x0007B3C8 File Offset: 0x000795C8
		// (set) Token: 0x06001D0C RID: 7436 RVA: 0x0007B3D0 File Offset: 0x000795D0
		public string Name { get; private set; }

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x0007B3DC File Offset: 0x000795DC
		// (set) Token: 0x06001D0E RID: 7438 RVA: 0x0007B3E4 File Offset: 0x000795E4
		public List<RedeemerItem> Items { get; private set; }
	}
}
