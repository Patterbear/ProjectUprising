using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000539 RID: 1337
	public class InventoryConfig
	{
		// Token: 0x04001623 RID: 5667
		public InventoryListener Listener = new DefaultInventoryListener();

		// Token: 0x04001624 RID: 5668
		public bool Enabled = true;

		// Token: 0x04001625 RID: 5669
		public Hashtable StartingInventory = new Hashtable();
	}
}
