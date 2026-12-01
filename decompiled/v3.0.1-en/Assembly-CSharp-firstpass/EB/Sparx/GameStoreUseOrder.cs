using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200049A RID: 1178
	public class GameStoreUseOrder
	{
		// Token: 0x06001D85 RID: 7557 RVA: 0x0007CC18 File Offset: 0x0007AE18
		public GameStoreUseOrder(GameStoreItem item)
		{
			this.Item = item;
			this.Context = null;
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0007CC30 File Offset: 0x0007AE30
		public GameStoreUseOrder(GameStoreItem item, Hashtable context)
		{
			this.Item = item;
			this.Context = context;
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0007CC48 File Offset: 0x0007AE48
		public Hashtable toHashTable()
		{
			Hashtable hashtable = this.Item.toHashTable();
			if (this.Context != null)
			{
				hashtable.Add("context", this.Context);
			}
			return hashtable;
		}

		// Token: 0x04001392 RID: 5010
		public GameStoreItem Item;

		// Token: 0x04001393 RID: 5011
		public Hashtable Context;
	}
}
