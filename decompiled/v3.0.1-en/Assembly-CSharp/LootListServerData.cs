using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000598 RID: 1432
[System.Serializable]
public class LootListServerData
{
	// Token: 0x06002E48 RID: 11848 RVA: 0x0010C1E8 File Offset: 0x0010A3E8
	public void CreateFrom(Hashtable serverData, int lootListId)
	{
		this.LootListId = lootListId;
		if (serverData != null)
		{
			this.LootListName = Dot.String("name", serverData, string.Empty);
			ArrayList arrayList = Dot.Array("lootLists", serverData, new ArrayList());
			for (int i = 0; i < arrayList.Count; i++)
			{
				LootSubListServerData lootSubListServerData = new LootSubListServerData();
				lootSubListServerData.CreateFrom(arrayList[i] as Hashtable);
				this.Sublists.Add(lootSubListServerData);
			}
			this.DisplayInfo = new LootListServerData.DisplayInformation();
			this.DisplayInfo.displayName = Dot.String("displayName", serverData, string.Empty);
			this.DisplayInfo.icon = Dot.String("icon", serverData, string.Empty);
			this.DisplayInfo.itemRarity = (eItemRarity)Dot.Integer("itemRarity", serverData, 0);
			this.DisplayInfo.lootListType = (LootListModel.eLootListType)Dot.Integer("lootListType", serverData, 0);
		}
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x0010C2D4 File Offset: 0x0010A4D4
	public LootSubListServerData GetItems()
	{
		for (int i = 0; i < this.Sublists.Count; i++)
		{
			LootSubListServerData lootSubListServerData = this.Sublists[i];
			if (lootSubListServerData.MeetsConditions)
			{
				return lootSubListServerData;
			}
		}
		return null;
	}

	// Token: 0x040036D1 RID: 14033
	[SerializeField]
	public LootListServerData.DisplayInformation DisplayInfo;

	// Token: 0x040036D2 RID: 14034
	[SerializeField]
	public int LootListId;

	// Token: 0x040036D3 RID: 14035
	[SerializeField]
	public string LootListName;

	// Token: 0x040036D4 RID: 14036
	[SerializeField]
	public List<LootSubListServerData> Sublists = new List<LootSubListServerData>();

	// Token: 0x02000599 RID: 1433
	[System.Serializable]
	public class DisplayInformation
	{
		// Token: 0x040036D5 RID: 14037
		public string displayName;

		// Token: 0x040036D6 RID: 14038
		public string icon;

		// Token: 0x040036D7 RID: 14039
		public eItemRarity itemRarity;

		// Token: 0x040036D8 RID: 14040
		public LootListModel.eLootListType lootListType;
	}
}
