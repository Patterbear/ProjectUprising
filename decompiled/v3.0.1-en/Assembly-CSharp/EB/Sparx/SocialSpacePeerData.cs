using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200088E RID: 2190
	public class SocialSpacePeerData
	{
		// Token: 0x0600408D RID: 16525 RVA: 0x00156C80 File Offset: 0x00154E80
		public SocialSpacePeerData()
		{
			this.UID = Id.Null;
			this.Inventory = null;
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x00156C9C File Offset: 0x00154E9C
		public SocialSpacePeerData(Hashtable data)
		{
			this.UID = new Id(Dot.String("uid", data, string.Empty));
			this.Inventory = Dot.Object("inventory", data, null);
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x0600408F RID: 16527 RVA: 0x00156CDC File Offset: 0x00154EDC
		// (set) Token: 0x06004090 RID: 16528 RVA: 0x00156CE4 File Offset: 0x00154EE4
		public Id UID { get; private set; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06004091 RID: 16529 RVA: 0x00156CF0 File Offset: 0x00154EF0
		// (set) Token: 0x06004092 RID: 16530 RVA: 0x00156CF8 File Offset: 0x00154EF8
		public Hashtable Inventory { get; private set; }

		// Token: 0x0400482C RID: 18476
		public const string ATTRIBUTE_KEY_UID = "uid";

		// Token: 0x0400482D RID: 18477
		public const string ATTRIBUTE_KEY_INVENTORY = "inventory";
	}
}
