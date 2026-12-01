using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200059A RID: 1434
[System.Serializable]
public class LootSubListServerData
{
	// Token: 0x1700069A RID: 1690
	// (get) Token: 0x06002E4C RID: 11852 RVA: 0x0010C34C File Offset: 0x0010A54C
	public List<ItemModel> Items
	{
		get
		{
			return this.GetItemModelsFromIds(this._itemIds);
		}
	}

	// Token: 0x1700069B RID: 1691
	// (get) Token: 0x06002E4D RID: 11853 RVA: 0x0010C35C File Offset: 0x0010A55C
	public List<ItemModel> FeaturedItems
	{
		get
		{
			return this.GetItemModelsFromIds(this._featuredItemIds);
		}
	}

	// Token: 0x1700069C RID: 1692
	// (get) Token: 0x06002E4E RID: 11854 RVA: 0x0010C36C File Offset: 0x0010A56C
	public bool MeetsConditions
	{
		get
		{
			for (int i = 0; i < this._conditions.Count; i++)
			{
				if (!this._conditions[i].EvaluateCondition())
				{
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x06002E4F RID: 11855 RVA: 0x0010C3B0 File Offset: 0x0010A5B0
	public void CreateFrom(Hashtable serverData)
	{
		Hashtable conditionServerData = Dot.Object("conditions", serverData, null);
		this.CreateConditionsFrom(conditionServerData, "characterConditions");
		this.CreateConditionsFrom(conditionServerData, "dateConditions");
		this.CreateConditionsFrom(conditionServerData, "guildConditions");
		this.CreateConditionsFrom(conditionServerData, "sectorBattleConditions");
		this.CreateConditionsFrom(conditionServerData, "starSystemConditions");
		this.CreateConditionsFrom(conditionServerData, "userConditions");
		ArrayList items = Dot.Array("items", serverData, null);
		this._itemIds = this.GetItemIdsFromData(items);
		ArrayList items2 = Dot.Array("featuredItems", serverData, null);
		this._featuredItemIds = this.GetItemIdsFromData(items2);
	}

	// Token: 0x06002E50 RID: 11856 RVA: 0x0010C448 File Offset: 0x0010A648
	private void CreateConditionsFrom(Hashtable conditionServerData, string conditionGroupName)
	{
		ArrayList arrayList = Dot.Array(conditionGroupName, conditionServerData, null);
		if (arrayList != null)
		{
			for (int i = 0; i < arrayList.Count; i++)
			{
				object obj = arrayList[i];
				Condition condition = Condition.CreateFrom(obj as Hashtable);
				if (condition != null)
				{
					this._conditions.Add(condition);
				}
			}
		}
	}

	// Token: 0x06002E51 RID: 11857 RVA: 0x0010C4A4 File Offset: 0x0010A6A4
	private List<int> GetItemIdsFromData(ArrayList items)
	{
		List<int> list = new List<int>();
		if (items != null)
		{
			for (int i = 0; i < items.Count; i++)
			{
				int item = 0;
				if (int.TryParse(items[i].ToString(), out item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	// Token: 0x06002E52 RID: 11858 RVA: 0x0010C4F8 File Offset: 0x0010A6F8
	private List<ItemModel> GetItemModelsFromIds(List<int> ids)
	{
		List<ItemModel> list = new List<ItemModel>();
		if (ids != null)
		{
			for (int i = 0; i < ids.Count; i++)
			{
				ItemModel model = ItemCatalog.Instance.GetModel(ids[i]);
				if (model != null)
				{
					list.Add(model);
				}
			}
		}
		return list;
	}

	// Token: 0x040036D9 RID: 14041
	public List<Condition> _conditions = new List<Condition>();

	// Token: 0x040036DA RID: 14042
	[SerializeField]
	private List<int> _itemIds = new List<int>();

	// Token: 0x040036DB RID: 14043
	[SerializeField]
	private List<int> _featuredItemIds = new List<int>();
}
