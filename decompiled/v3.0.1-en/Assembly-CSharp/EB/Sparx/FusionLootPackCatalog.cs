using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200081A RID: 2074
	public class FusionLootPackCatalog
	{
		// Token: 0x06003C0A RID: 15370 RVA: 0x0014CB58 File Offset: 0x0014AD58
		public FusionLootPackCatalog()
		{
			this.LootPacks = new Dictionary<string, FusionLootPackData>();
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06003C0B RID: 15371 RVA: 0x0014CB6C File Offset: 0x0014AD6C
		// (set) Token: 0x06003C0C RID: 15372 RVA: 0x0014CB74 File Offset: 0x0014AD74
		public Dictionary<string, FusionLootPackData> LootPacks { get; private set; }

		// Token: 0x06003C0D RID: 15373 RVA: 0x0014CB80 File Offset: 0x0014AD80
		public void OnData(Hashtable data)
		{
			this.LootPacks.Clear();
			ArrayList arrayList = Dot.Array("allPacks", data, null);
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = Dot.Object("packs", obj, null);
					if (hashtable != null)
					{
						foreach (object obj2 in hashtable.Keys)
						{
							Hashtable data2 = Dot.Object(obj2.ToString(), hashtable, null);
							this.LootPacks.Add(obj2.ToString(), new FusionLootPackData(data2));
						}
					}
				}
			}
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x0014CC98 File Offset: 0x0014AE98
		public FusionLootPackData GetLootPack(string name)
		{
			FusionLootPackData result = null;
			this.LootPacks.TryGetValue(name, out result);
			return result;
		}
	}
}
