using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005A0 RID: 1440
[Serializable]
public class SalvageModel : BaseDataModel
{
	// Token: 0x06002E7A RID: 11898 RVA: 0x0010CC20 File Offset: 0x0010AE20
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002E7B RID: 11899 RVA: 0x0010CC28 File Offset: 0x0010AE28
	public override void SetId(int newId)
	{
		if (this.id != newId)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = newId;
	}

	// Token: 0x06002E7C RID: 11900 RVA: 0x0010CC44 File Offset: 0x0010AE44
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002E7D RID: 11901 RVA: 0x0010CC4C File Offset: 0x0010AE4C
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06002E7E RID: 11902 RVA: 0x0010CC6C File Offset: 0x0010AE6C
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		ArrayList arrayList = new ArrayList();
		foreach (SalvageResult salvageResult in this.rangeList)
		{
			arrayList.Add(salvageResult.GetServerData());
		}
		serverData["rangeList"] = arrayList;
		return serverData;
	}

	// Token: 0x06002E7F RID: 11903 RVA: 0x0010CCF4 File Offset: 0x0010AEF4
	public override string ConvertCustomFieldToString(Type fieldType, object value)
	{
		if (fieldType == typeof(SalvageResult))
		{
			SalvageResult salvageResult = value as SalvageResult;
			string text = string.Concat(new object[]
			{
				salvageResult.minLevel,
				"|",
				salvageResult.maxLevel,
				"|fixed|random"
			});
			string text2 = string.Empty;
			for (int i = 0; i < salvageResult.items.Count; i++)
			{
				if (i > 0)
				{
					text2 += ";";
				}
				text2 += salvageResult.items[i].itemName;
			}
			text = text.Replace("fixed", text2);
			string text3 = string.Empty;
			for (int j = 0; j < salvageResult.lootLists.Count; j++)
			{
				if (j > 0)
				{
					text3 += ";";
				}
				text3 += salvageResult.lootLists[j].listName;
			}
			return text.Replace("random", text3);
		}
		if (fieldType == typeof(ItemTagModel))
		{
			return (value as ItemTagModel).internalName;
		}
		return string.Empty;
	}

	// Token: 0x06002E80 RID: 11904 RVA: 0x0010CE34 File Offset: 0x0010B034
	public override bool ConvertCustomFieldFromString(Type fieldType, string value, out object converted)
	{
		if (string.IsNullOrEmpty(value))
		{
			Debug.LogWarning("Empty " + fieldType.ToString() + " value found, skipping entry!");
		}
		else if (fieldType == typeof(SalvageResult))
		{
			string[] array = value.Split(new char[]
			{
				'|'
			});
			if (array.Length < 2)
			{
				converted = null;
				return false;
			}
			SalvageResult salvageResult = new SalvageResult();
			salvageResult.minLevel = int.Parse(array[0]);
			salvageResult.maxLevel = int.Parse(array[1]);
			salvageResult.items = new List<ItemModel>();
			if (array.Length >= 3)
			{
				string[] array2 = array[2].Split(new char[]
				{
					';'
				});
				foreach (string text in array2)
				{
					if (string.IsNullOrEmpty(text))
					{
						Debug.LogWarning("Empty item name found, skipping entry!");
					}
					else
					{
						ItemModel model = ModelCatalog<ItemModel>.GetCatalog().GetModel(text);
						if (model == null)
						{
							this.DisplayError("Could not find item model: " + text + "!");
							converted = null;
							return false;
						}
						salvageResult.items.Add(model);
					}
				}
			}
			salvageResult.lootLists = new List<LootListModel>();
			if (array.Length >= 4)
			{
				string[] array4 = array[3].Split(new char[]
				{
					';'
				});
				foreach (string text2 in array4)
				{
					if (string.IsNullOrEmpty(text2))
					{
						Debug.LogWarning("Empty loot list name found, skipping entry!");
					}
					else
					{
						LootListModel model2 = ModelCatalog<LootListModel>.GetCatalog().GetModel(text2);
						if (model2 == null)
						{
							this.DisplayError("Could not find loot list model: " + text2 + "!");
							converted = null;
							return false;
						}
						salvageResult.lootLists.Add(model2);
					}
				}
			}
			converted = salvageResult;
			return true;
		}
		else if (fieldType == typeof(ItemTagModel))
		{
			ItemTagModel model3 = ItemTagCatalog.Instance.GetModel(value);
			if (model3 == null)
			{
				this.DisplayError("Could not find ItemTag: " + value + "!");
				converted = null;
				return false;
			}
			converted = model3;
			return true;
		}
		converted = null;
		return false;
	}

	// Token: 0x06002E81 RID: 11905 RVA: 0x0010D064 File Offset: 0x0010B264
	private void DisplayError(string message)
	{
		Debug.LogError(message);
	}

	// Token: 0x040036F1 RID: 14065
	[Parameter("ID", "Basics")]
	[ServerData]
	public int id;

	// Token: 0x040036F2 RID: 14066
	[ServerData]
	[Parameter("Internal Name", "Basics")]
	public string internalName = "New Results";

	// Token: 0x040036F3 RID: 14067
	[CSV(4)]
	[Parameter("Item Tags", "Basics")]
	public List<ItemTagModel> itemTags;

	// Token: 0x040036F4 RID: 14068
	[CSV(50)]
	[Parameter("Range List", "Config")]
	public List<SalvageResult> rangeList;
}
