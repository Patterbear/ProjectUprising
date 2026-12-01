using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000597 RID: 1431
[Serializable]
public class LootListReaderData
{
	// Token: 0x06002E44 RID: 11844 RVA: 0x0010C10C File Offset: 0x0010A30C
	public void AddLootList(LootListServerData data)
	{
		if (!this.LootListsById.ContainsKey(data.LootListId))
		{
			this.LootListsById.Add(data.LootListId, data);
			this.Data.Add(data);
			if (!string.IsNullOrEmpty(data.LootListName) && !this.LootListsByName.ContainsKey(data.LootListName))
			{
				this.LootListsByName.Add(data.LootListName, data);
			}
		}
	}

	// Token: 0x06002E45 RID: 11845 RVA: 0x0010C188 File Offset: 0x0010A388
	public void Clear()
	{
		this.LootListsById.Clear();
		this.Data.Clear();
	}

	// Token: 0x06002E46 RID: 11846 RVA: 0x0010C1A0 File Offset: 0x0010A3A0
	public int GetIdFromModelName(string modelName)
	{
		if (!string.IsNullOrEmpty(modelName) && this.LootListsByName.ContainsKey(modelName))
		{
			return this.LootListsByName[modelName].LootListId;
		}
		return 0;
	}

	// Token: 0x040036CE RID: 14030
	public Dictionary<int, LootListServerData> LootListsById = new Dictionary<int, LootListServerData>();

	// Token: 0x040036CF RID: 14031
	public Dictionary<string, LootListServerData> LootListsByName = new Dictionary<string, LootListServerData>();

	// Token: 0x040036D0 RID: 14032
	[SerializeField]
	public List<LootListServerData> Data = new List<LootListServerData>();
}
