using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200053D RID: 1341
	public class InvitesDB
	{
		// Token: 0x06002374 RID: 9076 RVA: 0x00091E80 File Offset: 0x00090080
		public InvitesDB(Hashtable data = null)
		{
			this.configs = new Dictionary<string, InvitesConfig>();
			if (data != null)
			{
				Hashtable hashtable = Dot.Object("inv", data, null);
				if (hashtable != null)
				{
					this.configs["inv"] = new InvitesConfig(hashtable);
				}
				Hashtable hashtable2 = Dot.Object("req", data, null);
				if (hashtable2 != null)
				{
					this.configs["req"] = new InvitesConfig(hashtable2);
				}
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x00091EF8 File Offset: 0x000900F8
		// (set) Token: 0x06002376 RID: 9078 RVA: 0x00091F00 File Offset: 0x00090100
		public Dictionary<string, InvitesConfig> configs { get; private set; }
	}
}
