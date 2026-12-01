using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200058F RID: 1423
[Serializable]
public class LootListFilter : ScriptableObject
{
	// Token: 0x17000688 RID: 1672
	// (get) Token: 0x06002E04 RID: 11780 RVA: 0x0010AB20 File Offset: 0x00108D20
	public string DebugName
	{
		get
		{
			string name = this.editorDisplayName;
			if (this.nodeType == LootListFilter.eNodeType.ItemNode)
			{
				ItemModel model = ItemCatalog.Instance.GetModel(this.intValue);
				if (model != null)
				{
					name = model.GetName();
				}
			}
			return name;
		}
	}

	// Token: 0x17000689 RID: 1673
	// (get) Token: 0x06002E05 RID: 11781 RVA: 0x0010AB68 File Offset: 0x00108D68
	// (set) Token: 0x06002E06 RID: 11782 RVA: 0x0010AB70 File Offset: 0x00108D70
	public float TempComputedWeight { get; private set; }

	// Token: 0x1700068A RID: 1674
	// (get) Token: 0x06002E07 RID: 11783 RVA: 0x0010AB7C File Offset: 0x00108D7C
	// (set) Token: 0x06002E08 RID: 11784 RVA: 0x0010AB84 File Offset: 0x00108D84
	public LootListFilter TempParent { get; private set; }

	// Token: 0x1700068B RID: 1675
	// (get) Token: 0x06002E09 RID: 11785 RVA: 0x0010AB90 File Offset: 0x00108D90
	public bool HasConditions
	{
		get
		{
			return this.IsConditionCaseNode;
		}
	}

	// Token: 0x1700068C RID: 1676
	// (get) Token: 0x06002E0A RID: 11786 RVA: 0x0010AB98 File Offset: 0x00108D98
	public bool IsEndNode
	{
		get
		{
			return this.nodeType == LootListFilter.eNodeType.ItemNode || this.nodeType == LootListFilter.eNodeType.SpiritNode || this.nodeType == LootListFilter.eNodeType.EmptyNode || this.nodeType == LootListFilter.eNodeType.GoldNode || this.nodeType == LootListFilter.eNodeType.ShardNode;
		}
	}

	// Token: 0x1700068D RID: 1677
	// (get) Token: 0x06002E0B RID: 11787 RVA: 0x0010ABE4 File Offset: 0x00108DE4
	public bool IsGroupNode
	{
		get
		{
			return this.nodeType == LootListFilter.eNodeType.GroupNode;
		}
	}

	// Token: 0x1700068E RID: 1678
	// (get) Token: 0x06002E0C RID: 11788 RVA: 0x0010ABF0 File Offset: 0x00108DF0
	public bool IsConditionNode
	{
		get
		{
			return this.nodeType == LootListFilter.eNodeType.ConditionNode;
		}
	}

	// Token: 0x1700068F RID: 1679
	// (get) Token: 0x06002E0D RID: 11789 RVA: 0x0010ABFC File Offset: 0x00108DFC
	public bool IsConditionCaseNode
	{
		get
		{
			return this.nodeType == LootListFilter.eNodeType.ConditionCaseNode;
		}
	}

	// Token: 0x06002E0E RID: 11790 RVA: 0x0010AC08 File Offset: 0x00108E08
	public void BecomeConditionCaseNode(LootListFilter conditionNode)
	{
		this.nodeType = LootListFilter.eNodeType.ConditionCaseNode;
		this.percentChance = 100f;
		if (this.condition == null)
		{
			this.condition = new Condition();
		}
		this.condition.conditionType = conditionNode.conditionType;
		this.intValue = 0;
		this.filterType = LootListFilter.eLootFilterType.None;
	}

	// Token: 0x06002E0F RID: 11791 RVA: 0x0010AC5C File Offset: 0x00108E5C
	public string GetLabel()
	{
		return "Loot Filter";
	}

	// Token: 0x06002E10 RID: 11792 RVA: 0x0010AC64 File Offset: 0x00108E64
	public bool TestItem(ItemModel item)
	{
		switch (this.filterType)
		{
		case LootListFilter.eLootFilterType.ItemName:
			return item.GetId() == this.intValue;
		case LootListFilter.eLootFilterType.Slot:
			return item.slot == (eItemSlot)this.enumValue;
		case LootListFilter.eLootFilterType.Class:
			return (item.classRequirement & (eClass)this.enumValue) > (eClass)0;
		case LootListFilter.eLootFilterType.Rarity:
			return item.rarity == (eItemRarity)this.enumValue;
		}
		return true;
	}

	// Token: 0x06002E11 RID: 11793 RVA: 0x0010ACD8 File Offset: 0x00108ED8
	public List<SpiritModel> GetFeaturedSpirits()
	{
		List<SpiritModel> list = new List<SpiritModel>();
		List<LootListFilter> list2 = this.AttachFinalWeights(null, null);
		foreach (LootListFilter lootListFilter in list2)
		{
			if (lootListFilter.nodeType == LootListFilter.eNodeType.SpiritNode)
			{
				foreach (SpiritWeightPair spiritWeightPair in lootListFilter.spiritWeightPairs)
				{
					if (spiritWeightPair.isFeatured)
					{
						list.Add(spiritWeightPair.spirit);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06002E12 RID: 11794 RVA: 0x0010ADB8 File Offset: 0x00108FB8
	public List<ItemModel> GetFeaturedItems()
	{
		List<ItemModel> list = new List<ItemModel>();
		List<LootListFilter> list2 = this.AttachFinalWeights(null, null);
		foreach (LootListFilter lootListFilter in list2)
		{
			if (lootListFilter.nodeType == LootListFilter.eNodeType.ItemNode && lootListFilter.filterType == LootListFilter.eLootFilterType.ItemName && lootListFilter.isFeatured)
			{
				ItemModel model = ItemCatalog.Instance.GetModel(lootListFilter.intValue);
				if (model == null)
				{
					Debug.LogError("DATA ERROR -- Can't find item " + lootListFilter.intValue);
				}
				else if (!model.noDropInDungeon && LootListFilter.TestItemRecursive(lootListFilter, model))
				{
					list.Add(model);
				}
			}
		}
		return list;
	}

	// Token: 0x06002E13 RID: 11795 RVA: 0x0010AEA4 File Offset: 0x001090A4
	public bool IsPossibleItem(ItemModel item, List<LootListFilter> endNodes)
	{
		if (item.noDropInDungeon)
		{
			return false;
		}
		foreach (LootListFilter lootListFilter in endNodes)
		{
			if (lootListFilter.nodeType == LootListFilter.eNodeType.ItemNode)
			{
				bool flag = true;
				LootListFilter lootListFilter2 = lootListFilter;
				while (lootListFilter2 != null)
				{
					flag = lootListFilter2.TestItem(item);
					if (!flag)
					{
						break;
					}
					lootListFilter2 = lootListFilter2.TempParent;
				}
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002E14 RID: 11796 RVA: 0x0010AF58 File Offset: 0x00109158
	public List<LootListFilter.LootDistribution> GetLootDistribution(List<LootListFilter> endNodes)
	{
		List<LootListFilter.LootDistribution> list = new List<LootListFilter.LootDistribution>();
		List<ItemModel> list2 = ItemCatalog.Instance.LoadAndGetAllModels();
		foreach (LootListFilter lootListFilter in endNodes)
		{
			if (lootListFilter.TempComputedWeight != 0f)
			{
				if (lootListFilter.nodeType == LootListFilter.eNodeType.EmptyNode)
				{
					list.Add(new LootListFilter.LootDistribution(eItemRarity.Invalid, lootListFilter.TempComputedWeight));
				}
				else if (lootListFilter.nodeType == LootListFilter.eNodeType.ItemNode)
				{
					LootListFilter.LootDistribution lootDistribution = new LootListFilter.LootDistribution(eItemRarity.Invalid, lootListFilter.TempComputedWeight);
					if (lootListFilter.filterType == LootListFilter.eLootFilterType.ItemName)
					{
						ItemModel model = ItemCatalog.Instance.GetModel(lootListFilter.intValue);
						bool flag = model != null && LootListFilter.TestItemRecursive(lootListFilter, model);
						if (model != null && flag)
						{
							lootDistribution.items.Add(model);
							lootDistribution.rarity = model.rarity;
						}
						lootDistribution.isFeatured = lootListFilter.isFeatured;
					}
					else
					{
						foreach (ItemModel itemModel in list2)
						{
							if (LootListFilter.TestItemRecursive(lootListFilter, itemModel))
							{
								lootDistribution.items.Add(itemModel);
								lootDistribution.rarity = itemModel.rarity;
							}
						}
					}
					eClass eClass = eClass.Invalid;
					LootListFilter lootListFilter2 = lootListFilter;
					while (lootListFilter2 != null)
					{
						if (lootListFilter2.filterType == LootListFilter.eLootFilterType.Class)
						{
							eClass = (eClass)lootListFilter2.enumValue;
							break;
						}
						lootListFilter2 = lootListFilter2.TempParent;
					}
					if (lootDistribution.items.Count > 0)
					{
						lootDistribution.SetClassTag(eClass);
						list.Add(lootDistribution);
					}
				}
				else if (lootListFilter.nodeType == LootListFilter.eNodeType.SpiritNode)
				{
					foreach (SpiritWeightPair spiritWeightPair in lootListFilter.spiritWeightPairs)
					{
						if (!(spiritWeightPair != null))
						{
							throw new Exception("Bad spirit data in loot list.");
						}
						list.Add(new LootListFilter.LootDistribution(spiritWeightPair.spirit, lootListFilter.TempComputedWeight * spiritWeightPair.weight / 100f, this.spiritLevel));
					}
				}
				else if (lootListFilter.nodeType == LootListFilter.eNodeType.GoldNode)
				{
					list.Add(new LootListFilter.LootDistribution(lootListFilter.minAmount, lootListFilter.maxAmount, lootListFilter.TempComputedWeight));
				}
				else if (lootListFilter.nodeType == LootListFilter.eNodeType.ShardNode)
				{
					list.Add(new LootListFilter.LootDistribution(this.shardModel, lootListFilter.minAmount, lootListFilter.maxAmount, lootListFilter.TempComputedWeight));
				}
			}
		}
		return list;
	}

	// Token: 0x06002E15 RID: 11797 RVA: 0x0010B278 File Offset: 0x00109478
	private static bool TestItemRecursive(LootListFilter endNode, ItemModel item)
	{
		LootListFilter lootListFilter = endNode;
		while (lootListFilter != null)
		{
			if (!lootListFilter.TestItem(item))
			{
				return false;
			}
			lootListFilter = lootListFilter.TempParent;
		}
		return true;
	}

	// Token: 0x06002E16 RID: 11798 RVA: 0x0010B2B0 File Offset: 0x001094B0
	public bool IsValid(ref string errors)
	{
		List<LootListFilter> list = this.AttachFinalWeights(null, null);
		foreach (LootListFilter lootListFilter in list)
		{
			if (lootListFilter.nodeType == LootListFilter.eNodeType.ItemNode)
			{
				bool flag = false;
				LootListFilter lootListFilter2 = lootListFilter;
				while (lootListFilter2 != null)
				{
					if (lootListFilter2.filterType == LootListFilter.eLootFilterType.Rarity)
					{
						flag = true;
					}
					lootListFilter2 = lootListFilter2.TempParent;
				}
				if (!flag)
				{
					errors += "Item Node does not have a rarity filter.";
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06002E17 RID: 11799 RVA: 0x0010B370 File Offset: 0x00109570
	public List<LootListFilter> AttachFinalWeights(LootListFilter parent = null, List<LootListFilter> endNodes = null)
	{
		if (endNodes == null)
		{
			endNodes = new List<LootListFilter>();
		}
		this.SetTempParent(parent);
		if (this.IsEndNode)
		{
			if (this.TempComputedWeight > 0f)
			{
				endNodes.Add(this);
			}
			return endNodes;
		}
		if (this.nodeType == LootListFilter.eNodeType.LinkNode)
		{
			this.listLink.filter.DeepCopy().AttachFinalWeights(this, endNodes);
		}
		else if (this.IsGroupNode || this.IsConditionNode)
		{
			foreach (LootListFilter lootListFilter in this.children)
			{
				lootListFilter.AttachFinalWeights(this, endNodes);
			}
		}
		return endNodes;
	}

	// Token: 0x06002E18 RID: 11800 RVA: 0x0010B450 File Offset: 0x00109650
	public void SetTempParent(LootListFilter parent)
	{
		this.TempParent = parent;
		if (this.TempParent == null)
		{
			this.TempComputedWeight = this.percentChance / 100f;
		}
		else
		{
			this.TempComputedWeight = this.TempParent.TempComputedWeight * this.percentChance / 100f;
		}
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x0010B4AC File Offset: 0x001096AC
	public LootListFilter DeepCopy()
	{
		LootListFilter lootListFilter = (LootListFilter)base.MemberwiseClone();
		lootListFilter.children = new List<LootListFilter>();
		for (int i = 0; i < this.children.Count; i++)
		{
			lootListFilter.children.Add(this.children[i].DeepCopy());
		}
		return lootListFilter;
	}

	// Token: 0x04003688 RID: 13960
	public string editorDisplayName = "Filters";

	// Token: 0x04003689 RID: 13961
	public bool isExpanded = true;

	// Token: 0x0400368A RID: 13962
	public LootListFilter.eLootFilterType filterType;

	// Token: 0x0400368B RID: 13963
	public int intValue;

	// Token: 0x0400368C RID: 13964
	public int enumValue;

	// Token: 0x0400368D RID: 13965
	public List<SpiritWeightPair> spiritWeightPairs = new List<SpiritWeightPair>();

	// Token: 0x0400368E RID: 13966
	public GenericFormulaValueModel minAmount;

	// Token: 0x0400368F RID: 13967
	public GenericFormulaValueModel maxAmount;

	// Token: 0x04003690 RID: 13968
	public ShardModel shardModel;

	// Token: 0x04003691 RID: 13969
	public float percentChance = 100f;

	// Token: 0x04003692 RID: 13970
	public LootListFilter.eNodeType nodeType;

	// Token: 0x04003693 RID: 13971
	public List<LootListFilter> children = new List<LootListFilter>();

	// Token: 0x04003694 RID: 13972
	public LootListModel listLink;

	// Token: 0x04003695 RID: 13973
	public eClass classTag = eClass.Player;

	// Token: 0x04003696 RID: 13974
	public int spiritLevel = 1;

	// Token: 0x04003697 RID: 13975
	public bool isFeatured;

	// Token: 0x04003698 RID: 13976
	public Condition condition = new Condition();

	// Token: 0x04003699 RID: 13977
	public eLoadingCondition conditionType;

	// Token: 0x02000590 RID: 1424
	public class LootDistribution
	{
		// Token: 0x06002E1A RID: 11802 RVA: 0x0010B50C File Offset: 0x0010970C
		public LootDistribution()
		{
			this.weight = 0f;
			this.items = null;
			this.spirit = null;
			this.rarity = eItemRarity.Common;
			this.minAmount = null;
			this.maxAmount = null;
			this.classTag = eClass.Invalid;
			this.spiritLevel = 1;
			this.type = LootListFilter.eNodeType.GroupNode;
			this.isFeatured = false;
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x0010B570 File Offset: 0x00109770
		public LootDistribution(eItemRarity rarity, float weight)
		{
			this.weight = weight;
			this.rarity = rarity;
			this.items = new List<ItemModel>();
			this.type = LootListFilter.eNodeType.ItemNode;
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x0010B5A4 File Offset: 0x001097A4
		public LootDistribution(SpiritModel spirit, float weight, int spiritLevel)
		{
			this.weight = weight;
			this.spirit = spirit;
			this.spiritLevel = spiritLevel;
			this.type = LootListFilter.eNodeType.SpiritNode;
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x0010B5D4 File Offset: 0x001097D4
		public LootDistribution(GenericFormulaValueModel minGold, GenericFormulaValueModel maxGold, float weight)
		{
			this.weight = weight;
			this.minAmount = minGold;
			this.maxAmount = maxGold;
			this.type = LootListFilter.eNodeType.GoldNode;
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x0010B604 File Offset: 0x00109804
		public LootDistribution(ShardModel shard, GenericFormulaValueModel minCount, GenericFormulaValueModel maxCount, float weight)
		{
			this.weight = weight;
			this.minAmount = minCount;
			this.maxAmount = maxCount;
			this.shard = shard;
			this.type = LootListFilter.eNodeType.ShardNode;
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x0010B63C File Offset: 0x0010983C
		public void SetClassTag(eClass classTag)
		{
			this.classTag = classTag;
		}

		// Token: 0x0400369C RID: 13980
		public float weight;

		// Token: 0x0400369D RID: 13981
		public LootListFilter.eNodeType type;

		// Token: 0x0400369E RID: 13982
		public eClass classTag;

		// Token: 0x0400369F RID: 13983
		public List<ItemModel> items;

		// Token: 0x040036A0 RID: 13984
		public eItemRarity rarity;

		// Token: 0x040036A1 RID: 13985
		public SpiritModel spirit;

		// Token: 0x040036A2 RID: 13986
		public int spiritLevel;

		// Token: 0x040036A3 RID: 13987
		public GenericFormulaValueModel minAmount;

		// Token: 0x040036A4 RID: 13988
		public GenericFormulaValueModel maxAmount;

		// Token: 0x040036A5 RID: 13989
		public ShardModel shard;

		// Token: 0x040036A6 RID: 13990
		public bool isFeatured;
	}

	// Token: 0x02000591 RID: 1425
	public enum eLootFilterType
	{
		// Token: 0x040036A8 RID: 13992
		None,
		// Token: 0x040036A9 RID: 13993
		ItemName,
		// Token: 0x040036AA RID: 13994
		Slot = 3,
		// Token: 0x040036AB RID: 13995
		Class,
		// Token: 0x040036AC RID: 13996
		Rarity
	}

	// Token: 0x02000592 RID: 1426
	public enum eLegacyItemType
	{
		// Token: 0x040036AE RID: 13998
		BarbarianWeapon = 101,
		// Token: 0x040036AF RID: 13999
		SorcererWeapon = 103,
		// Token: 0x040036B0 RID: 14000
		SorcererArmor = 201,
		// Token: 0x040036B1 RID: 14001
		BarbarianArmor = 203
	}

	// Token: 0x02000593 RID: 1427
	public enum eNodeType
	{
		// Token: 0x040036B3 RID: 14003
		GroupNode,
		// Token: 0x040036B4 RID: 14004
		ItemNode,
		// Token: 0x040036B5 RID: 14005
		LinkNode,
		// Token: 0x040036B6 RID: 14006
		EmptyNode,
		// Token: 0x040036B7 RID: 14007
		SpiritNode,
		// Token: 0x040036B8 RID: 14008
		GoldNode,
		// Token: 0x040036B9 RID: 14009
		ShardNode,
		// Token: 0x040036BA RID: 14010
		ConditionNode,
		// Token: 0x040036BB RID: 14011
		ConditionCaseNode
	}
}
