using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x020005A1 RID: 1441
[Serializable]
public class SalvageResult
{
	// Token: 0x06002E83 RID: 11907 RVA: 0x0010D074 File Offset: 0x0010B274
	public OrderedHashtable GetServerData()
	{
		OrderedHashtable orderedHashtable = new OrderedHashtable();
		orderedHashtable["minLevel"] = this.minLevel;
		orderedHashtable["maxLevel"] = this.maxLevel;
		ArrayList arrayList = new ArrayList();
		foreach (ItemModel itemModel in this.items)
		{
			arrayList.Add(itemModel.GetId());
		}
		orderedHashtable["items"] = arrayList;
		ArrayList arrayList2 = new ArrayList();
		foreach (LootListModel lootListModel in this.lootLists)
		{
			arrayList2.Add(lootListModel.GetId());
		}
		orderedHashtable["lootLists"] = arrayList2;
		return orderedHashtable;
	}

	// Token: 0x040036F5 RID: 14069
	[Parameter("Min Level", "Config")]
	[ServerData]
	public int minLevel;

	// Token: 0x040036F6 RID: 14070
	[ServerData]
	[Parameter("Max Level", "Config")]
	public int maxLevel;

	// Token: 0x040036F7 RID: 14071
	[ServerData]
	[Parameter("Fixed Items", "Config")]
	public List<ItemModel> items;

	// Token: 0x040036F8 RID: 14072
	[ServerData]
	[Parameter("Loot Lists", "Config")]
	public List<LootListModel> lootLists;
}
