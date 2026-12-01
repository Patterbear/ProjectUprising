using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000596 RID: 1430
public class LootListReader : FusionCatalogReader
{
	// Token: 0x06002E32 RID: 11826 RVA: 0x0010BB68 File Offset: 0x00109D68
	public static void FetchLootLists(EB.Action<string> callback)
	{
		Hub.Instance.GetManager<FusionCatalogManager>().FetchData(LootListReader.Instance, callback);
	}

	// Token: 0x17000697 RID: 1687
	// (get) Token: 0x06002E33 RID: 11827 RVA: 0x0010BB80 File Offset: 0x00109D80
	public override string CatalogName
	{
		get
		{
			return "LootListCatalog-noweights";
		}
	}

	// Token: 0x17000698 RID: 1688
	// (get) Token: 0x06002E34 RID: 11828 RVA: 0x0010BB88 File Offset: 0x00109D88
	public static LootListReader Instance
	{
		get
		{
			if (LootListReader.s_instance == null)
			{
				LootListReader.s_instance = new LootListReader();
			}
			return LootListReader.s_instance;
		}
	}

	// Token: 0x17000699 RID: 1689
	// (get) Token: 0x06002E35 RID: 11829 RVA: 0x0010BBA4 File Offset: 0x00109DA4
	// (set) Token: 0x06002E36 RID: 11830 RVA: 0x0010BBAC File Offset: 0x00109DAC
	protected override object ObjectToSave
	{
		get
		{
			return this._data;
		}
		set
		{
			this._data = (LootListReaderData)value;
		}
	}

	// Token: 0x06002E37 RID: 11831 RVA: 0x0010BBBC File Offset: 0x00109DBC
	public override void ParseJSON(JsonTextReader jsonTextReader)
	{
		this._data.Clear();
		int num = 0;
		while (jsonTextReader.Read())
		{
			if (jsonTextReader.TokenType == JsonToken.PropertyName)
			{
				if (jsonTextReader.Value.ToString() == "data")
				{
					jsonTextReader.Read();
					while (jsonTextReader.Read())
					{
						if (jsonTextReader.TokenType == JsonToken.EndObject || jsonTextReader.TokenType == JsonToken.None)
						{
							break;
						}
						int lootListId = -1;
						if (int.TryParse(jsonTextReader.Value.ToString(), out lootListId))
						{
							jsonTextReader.Read();
							Hashtable serverData = Response.ParseHashtable(jsonTextReader);
							LootListServerData lootListServerData = new LootListServerData();
							lootListServerData.CreateFrom(serverData, lootListId);
							this._data.AddLootList(lootListServerData);
							num++;
						}
					}
				}
				else if (jsonTextReader.Value.ToString() == "hash")
				{
					jsonTextReader.Read();
					this.DataHash = jsonTextReader.Value.ToString();
				}
				else if (jsonTextReader.TokenType == JsonToken.EndObject)
				{
					break;
				}
			}
			else if (jsonTextReader.TokenType == JsonToken.EndObject)
			{
				break;
			}
		}
		UnityEngine.Debug.Log(string.Format("[{0}] Created {1} loot lists from server data", this.CatalogName, num));
	}

	// Token: 0x06002E38 RID: 11832 RVA: 0x0010BD08 File Offset: 0x00109F08
	public List<ItemModel> GetLootListPreview(List<DungeonModel> dungeons)
	{
		HashSet<LootSubListServerData> hashSet = new HashSet<LootSubListServerData>();
		foreach (DungeonModel dungeonModel in dungeons)
		{
			ConditionTests.Dungeon = dungeonModel;
			hashSet.Add(this.GetItemsFor(dungeonModel.bossItemLootList));
			hashSet.Add(this.GetItemsFor(dungeonModel.itemLootList));
			ConditionTests.Dungeon = null;
		}
		return this.GetLootListPreview(hashSet, null);
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x0010BDA4 File Offset: 0x00109FA4
	public List<ItemModel> GetLootListPreview(DungeonModel dungeon)
	{
		LootSubListServerData itemsFor = this.GetItemsFor(dungeon.bossItemLootList);
		LootSubListServerData itemsFor2 = this.GetItemsFor(dungeon.itemLootList);
		return this.GetLootListPreview(new LootSubListServerData[]
		{
			itemsFor,
			itemsFor2
		}, itemsFor);
	}

	// Token: 0x06002E3A RID: 11834 RVA: 0x0010BDE0 File Offset: 0x00109FE0
	private List<ItemModel> GetLootListPreview(IEnumerable<LootSubListServerData> lootLists, LootSubListServerData tiebreaker = null)
	{
		HashSet<ItemModel> hashSet = new HashSet<ItemModel>();
		HashSet<ItemModel> hashSet2 = new HashSet<ItemModel>();
		this._tiebreaker = null;
		foreach (LootSubListServerData lootSubListServerData in lootLists)
		{
			if (lootSubListServerData != null)
			{
				hashSet.UnionWith(lootSubListServerData.Items);
				hashSet2.UnionWith(lootSubListServerData.FeaturedItems);
				if (lootSubListServerData == tiebreaker)
				{
					this._tiebreaker = lootSubListServerData.Items;
				}
			}
		}
		hashSet.ExceptWith(hashSet2);
		List<ItemModel> list = new List<ItemModel>(hashSet2);
		List<ItemModel> list2 = new List<ItemModel>(hashSet);
		list.Sort(new Comparison<ItemModel>(this.ItemSort));
		list2.Sort(new Comparison<ItemModel>(this.ItemSort));
		list2.InsertRange(0, list);
		return list2;
	}

	// Token: 0x06002E3B RID: 11835 RVA: 0x0010BEC4 File Offset: 0x0010A0C4
	private int ItemSort(ItemModel a, ItemModel b)
	{
		if (a.DisplayRarity > b.DisplayRarity)
		{
			return -1;
		}
		if (b.DisplayRarity > a.DisplayRarity)
		{
			return 1;
		}
		if (this._tiebreaker != null)
		{
			if (this._tiebreaker.Contains(a) && !this._tiebreaker.Contains(b))
			{
				return -1;
			}
			if (this._tiebreaker.Contains(b))
			{
				return 1;
			}
		}
		return 0;
	}

	// Token: 0x06002E3C RID: 11836 RVA: 0x0010BF3C File Offset: 0x0010A13C
	private int GetID(string lootListName)
	{
		int idFromModelName = this._data.GetIdFromModelName(lootListName);
		if (idFromModelName == 0)
		{
			ModelLoader.Instance.GetIdFromModelName(lootListName);
		}
		if (idFromModelName == 0)
		{
			DebugSystem.LogError("Unable to find ID from model name " + lootListName);
		}
		return idFromModelName;
	}

	// Token: 0x06002E3D RID: 11837 RVA: 0x0010BF80 File Offset: 0x0010A180
	public LootListServerData.DisplayInformation GetLootListDisplayInfo(string lootListName)
	{
		int id = this.GetID(lootListName);
		return this.GetLootListDisplayInfo(id);
	}

	// Token: 0x06002E3E RID: 11838 RVA: 0x0010BF9C File Offset: 0x0010A19C
	public LootListServerData.DisplayInformation GetLootListDisplayInfo(int lootListId)
	{
		if (this._data.LootListsById.ContainsKey(lootListId))
		{
			return this._data.LootListsById[lootListId].DisplayInfo;
		}
		return null;
	}

	// Token: 0x06002E3F RID: 11839 RVA: 0x0010BFD8 File Offset: 0x0010A1D8
	public LootSubListServerData GetItemsFor(string lootListName)
	{
		int id = this.GetID(lootListName);
		return this.GetItemsFor(id);
	}

	// Token: 0x06002E40 RID: 11840 RVA: 0x0010BFF4 File Offset: 0x0010A1F4
	public LootSubListServerData GetItemsFor(int lootListId)
	{
		if (this._data.LootListsById.ContainsKey(lootListId))
		{
			return this._data.LootListsById[lootListId].GetItems();
		}
		UnityEngine.Debug.LogWarning(string.Format("[{0}] no loot list found for id {1}. returning null", this.CatalogName, lootListId));
		return null;
	}

	// Token: 0x06002E41 RID: 11841 RVA: 0x0010C04C File Offset: 0x0010A24C
	public override void Save()
	{
		base.Save();
		UnityEngine.Debug.Log(string.Format("[{0}] Saved {1} loot lists to disk. location: {2}", this.CatalogName, this._data.Data.Count, base.SavePath));
	}

	// Token: 0x06002E42 RID: 11842 RVA: 0x0010C090 File Offset: 0x0010A290
	public override bool Load()
	{
		this._data.Clear();
		bool flag = base.Load();
		if (flag)
		{
			UnityEngine.Debug.Log(string.Format("[{0}] Loaded {1} loot lists from disk.", this.CatalogName, this._data.Data.Count));
		}
		return flag;
	}

	// Token: 0x040036CB RID: 14027
	private static LootListReader s_instance;

	// Token: 0x040036CC RID: 14028
	private LootListReaderData _data = new LootListReaderData();

	// Token: 0x040036CD RID: 14029
	private List<ItemModel> _tiebreaker;
}
