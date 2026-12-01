using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200057C RID: 1404
[System.Serializable]
public class GlobalItemData : ScriptableObject
{
	// Token: 0x17000658 RID: 1624
	// (get) Token: 0x06002D65 RID: 11621 RVA: 0x00107534 File Offset: 0x00105734
	public static GlobalItemData Instance
	{
		get
		{
			if (GlobalItemData._instance == null)
			{
				GlobalItemData._instance = Assets.Load<GlobalItemData>("Bundles/DataModels/GlobalItemData");
				GlobalItemData._instance.LoadStatNamesMap();
			}
			return GlobalItemData._instance;
		}
	}

	// Token: 0x06002D66 RID: 11622 RVA: 0x00107570 File Offset: 0x00105770
	public void LoadStatNamesMap()
	{
		for (int i = 0; i < this.statNameMapKeys.Count; i++)
		{
			this.statNames[this.statNameMapKeys[i]] = this.statNameMapValues[i];
		}
	}

	// Token: 0x06002D67 RID: 11623 RVA: 0x001075BC File Offset: 0x001057BC
	public void SaveStatNamesMap()
	{
		this.statNameMapKeys.Clear();
		this.statNameMapValues.Clear();
		foreach (eStatType eStatType in this.statNames.Keys)
		{
			this.statNameMapKeys.Add(eStatType);
			this.statNameMapValues.Add(this.statNames[eStatType]);
		}
	}

	// Token: 0x06002D68 RID: 11624 RVA: 0x0010765C File Offset: 0x0010585C
	public string GetStatName(eStatType stat)
	{
		if (this.statNames.ContainsKey(stat) && !string.IsNullOrEmpty(this.statNames[stat]))
		{
			return this.statNames[stat];
		}
		return "ID_ITEM_" + stat.ToString();
	}

	// Token: 0x04003608 RID: 13832
	public List<int> rarityAffixBudgets = new List<int>();

	// Token: 0x04003609 RID: 13833
	public List<eStatType> statNameMapKeys = new List<eStatType>();

	// Token: 0x0400360A RID: 13834
	public List<string> statNameMapValues = new List<string>();

	// Token: 0x0400360B RID: 13835
	public Dictionary<eStatType, string> statNames = new Dictionary<eStatType, string>();

	// Token: 0x0400360C RID: 13836
	public ItemModel defaultSorcererWeapon;

	// Token: 0x0400360D RID: 13837
	public ItemModel defaultBarbarianWeapon;

	// Token: 0x0400360E RID: 13838
	public LootListModel startingSpiritLootList;

	// Token: 0x0400360F RID: 13839
	public int mediumGoldThreshold = 50;

	// Token: 0x04003610 RID: 13840
	public int largeGoldThreshold = 500;

	// Token: 0x04003611 RID: 13841
	public static GlobalItemData _instance;
}
