using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000536 RID: 1334
	public class InventoryServerConfig
	{
		// Token: 0x0600231A RID: 8986 RVA: 0x0008FD28 File Offset: 0x0008DF28
		public InventoryServerConfig(Hashtable data = null)
		{
			this.UseInventoryMax = false;
			if (data != null)
			{
				this.UseInventoryMax = Dot.Bool("use_gamestore_item_max", data, this.UseInventoryMax);
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x0008FD60 File Offset: 0x0008DF60
		// (set) Token: 0x0600231C RID: 8988 RVA: 0x0008FD68 File Offset: 0x0008DF68
		public bool UseInventoryMax { get; private set; }
	}
}
