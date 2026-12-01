using System;

namespace EB.Sparx
{
	// Token: 0x020005D1 RID: 1489
	public class UserTitle
	{
		// Token: 0x0600292F RID: 10543 RVA: 0x000A7AE8 File Offset: 0x000A5CE8
		public UserTitle(string _id, string _localized)
		{
			this.id = _id;
			this.localized = _localized;
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x000A7B0C File Offset: 0x000A5D0C
		public string GetInventoryName()
		{
			return UserTitle.inventoryPrefix + this.id;
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x000A7B20 File Offset: 0x000A5D20
		public bool IsLocked()
		{
			int count = Hub.Instance.InventoryManager.GetCount(this.GetInventoryName());
			return count <= 0;
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002933 RID: 10547 RVA: 0x000A7B4C File Offset: 0x000A5D4C
		// (set) Token: 0x06002934 RID: 10548 RVA: 0x000A7B54 File Offset: 0x000A5D54
		public string id { get; private set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06002935 RID: 10549 RVA: 0x000A7B60 File Offset: 0x000A5D60
		// (set) Token: 0x06002936 RID: 10550 RVA: 0x000A7B68 File Offset: 0x000A5D68
		public string localized { get; private set; }

		// Token: 0x04001931 RID: 6449
		public static string inventoryPrefix = string.Empty;
	}
}
