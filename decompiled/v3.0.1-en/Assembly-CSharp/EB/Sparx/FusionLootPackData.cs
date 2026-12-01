using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200081B RID: 2075
	public class FusionLootPackData
	{
		// Token: 0x06003C0F RID: 15375 RVA: 0x0014CCB8 File Offset: 0x0014AEB8
		public FusionLootPackData(Hashtable data)
		{
			this.Redeemers = new List<RedeemerItem>();
			ArrayList arrayList = Dot.Array("redeemers", data, null);
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Hashtable source = (Hashtable)obj;
					this.Redeemers.Add(new RedeemerItem(source));
				}
			}
			this.Name = Dot.String("packId", data, string.Empty);
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06003C10 RID: 15376 RVA: 0x0014CD68 File Offset: 0x0014AF68
		// (set) Token: 0x06003C11 RID: 15377 RVA: 0x0014CD70 File Offset: 0x0014AF70
		public string Name { get; private set; }

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06003C12 RID: 15378 RVA: 0x0014CD7C File Offset: 0x0014AF7C
		// (set) Token: 0x06003C13 RID: 15379 RVA: 0x0014CD84 File Offset: 0x0014AF84
		public List<RedeemerItem> Redeemers { get; set; }
	}
}
