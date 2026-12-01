using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000495 RID: 1173
	public class GamestoreGiftType
	{
		// Token: 0x06001D2C RID: 7468 RVA: 0x0007BC94 File Offset: 0x00079E94
		public GamestoreGiftType(Hashtable data = null)
		{
			this.Entitlements = new List<string>();
			if (data != null)
			{
				ArrayList arrayList = Dot.Array("e", data, Dot.EmptyArray);
				this.Entitlements = arrayList.ToList<string>();
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001D2D RID: 7469 RVA: 0x0007BCD8 File Offset: 0x00079ED8
		// (set) Token: 0x06001D2E RID: 7470 RVA: 0x0007BCE0 File Offset: 0x00079EE0
		public List<string> Entitlements { get; private set; }
	}
}
