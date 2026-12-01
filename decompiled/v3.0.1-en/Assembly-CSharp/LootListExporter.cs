using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200058E RID: 1422
public class LootListExporter
{
	// Token: 0x06002DF8 RID: 11768 RVA: 0x00109EE4 File Offset: 0x001080E4
	public LootListExporter(LootListModel model)
	{
		this.m_model = model;
		this.Calculate();
	}

	// Token: 0x06002DF9 RID: 11769 RVA: 0x00109F04 File Offset: 0x00108104
	private void Calculate()
	{
		this.m_conditionCategories.Clear();
		List<Condition> conditions = new List<Condition>();
		this.Visit(this.m_model.filter, 0, conditions, null);
	}

	// Token: 0x06002DFA RID: 11770 RVA: 0x00109F38 File Offset: 0x00108138
	private void Visit(LootListFilter current, int depth, List<Condition> conditions, LootListFilter parent = null)
	{
		if (depth > 99)
		{
			Debug.LogError("recursive loot list detected...we're 99 layers deep.  aborting!");
			return;
		}
		if (current == null)
		{
			return;
		}
		LootListFilter lootListFilter = current.DeepCopy();
		lootListFilter.SetTempParent(parent);
		List<Condition> list = conditions;
		if (lootListFilter.HasConditions)
		{
			list = new List<Condition>();
			list.AddRange(conditions);
			list.Add(lootListFilter.condition);
		}
		if (lootListFilter.IsEndNode)
		{
			if (!this.m_conditionCategories.ContainsKey(list))
			{
				this.m_conditionCategories.Add(list, new List<LootListFilter>());
			}
			this.m_conditionCategories[list].Add(lootListFilter);
		}
		else if (lootListFilter.IsGroupNode || lootListFilter.IsConditionNode)
		{
			foreach (LootListFilter current2 in lootListFilter.children)
			{
				this.Visit(current2, depth + 1, list, lootListFilter);
			}
		}
		else if ((lootListFilter.nodeType == LootListFilter.eNodeType.LinkNode || lootListFilter.IsConditionCaseNode) && lootListFilter.listLink != null)
		{
			this.Visit(lootListFilter.listLink.filter, depth + 1, list, lootListFilter);
		}
		else
		{
			Debug.LogWarning(lootListFilter.nodeType + " isn't supported by the LootListExporter...yet.");
		}
	}

	// Token: 0x06002DFB RID: 11771 RVA: 0x0010A0B4 File Offset: 0x001082B4
	public ArrayList GetServerData()
	{
		this.Calculate();
		ArrayList arrayList = new ArrayList();
		foreach (KeyValuePair<List<Condition>, List<LootListFilter>> keyValuePair in this.m_conditionCategories)
		{
			List<LootListFilter> value = keyValuePair.Value;
			if (value.Count != 0)
			{
				List<LootListFilter.LootDistribution> lootDistribution = value[0].GetLootDistribution(value);
				if (lootDistribution != null)
				{
					ArrayList arrayList2 = new ArrayList();
					ArrayList arrayList3 = new ArrayList();
					foreach (LootListFilter.LootDistribution lootDistribution2 in lootDistribution)
					{
						OrderedHashtable orderedHashtable = new OrderedHashtable();
						orderedHashtable["type"] = lootDistribution2.type;
						orderedHashtable["taggedClass"] = lootDistribution2.classTag;
						if (lootDistribution2.type == LootListFilter.eNodeType.ItemNode)
						{
							ArrayList arrayList4 = new ArrayList();
							if (lootDistribution2.items != null)
							{
								foreach (ItemModel itemModel in lootDistribution2.items)
								{
									arrayList4.Add(itemModel.GetId());
								}
							}
							orderedHashtable["items"] = arrayList4;
							orderedHashtable["rarity"] = lootDistribution2.rarity;
						}
						if (lootDistribution2.type == LootListFilter.eNodeType.SpiritNode)
						{
							orderedHashtable["spirit"] = ((!(lootDistribution2.spirit != null)) ? 0 : lootDistribution2.spirit.GetId());
							orderedHashtable["spiritLevel"] = lootDistribution2.spiritLevel;
						}
						if (lootDistribution2.type == LootListFilter.eNodeType.GoldNode)
						{
							orderedHashtable["minGold"] = ((lootDistribution2.minAmount == null) ? string.Empty : lootDistribution2.minAmount.Formula);
							orderedHashtable["maxGold"] = ((lootDistribution2.maxAmount == null) ? string.Empty : lootDistribution2.maxAmount.Formula);
						}
						if (lootDistribution2.type == LootListFilter.eNodeType.ShardNode)
						{
							orderedHashtable["shard"] = ((!(lootDistribution2.shard != null)) ? 0 : lootDistribution2.shard.GetId());
							orderedHashtable["minCount"] = ((lootDistribution2.minAmount == null) ? string.Empty : lootDistribution2.minAmount.Formula);
							orderedHashtable["maxCount"] = ((lootDistribution2.maxAmount == null) ? string.Empty : lootDistribution2.maxAmount.Formula);
						}
						arrayList2.Add(orderedHashtable);
						arrayList3.Add(lootDistribution2.weight);
					}
					OrderedHashtable orderedHashtable2 = new OrderedHashtable();
					orderedHashtable2["distributions"] = arrayList2;
					orderedHashtable2["distributionWeights"] = arrayList3;
					orderedHashtable2["conditions"] = LootListExporter.GetAsServerDataPrereqs(keyValuePair.Key);
					arrayList.Add(orderedHashtable2);
				}
			}
		}
		return arrayList;
	}

	// Token: 0x06002DFC RID: 11772 RVA: 0x0010A454 File Offset: 0x00108654
	public ArrayList GetServerDataNoWeights()
	{
		ArrayList arrayList = new ArrayList();
		foreach (KeyValuePair<List<Condition>, List<LootListFilter>> keyValuePair in this.m_conditionCategories)
		{
			List<LootListFilter> value = keyValuePair.Value;
			if (value.Count != 0)
			{
				List<LootListFilter.LootDistribution> lootDistribution = value[0].GetLootDistribution(value);
				if (lootDistribution != null)
				{
					ArrayList arrayList2 = new ArrayList();
					ArrayList arrayList3 = new ArrayList();
					foreach (LootListFilter.LootDistribution lootDistribution2 in lootDistribution)
					{
						if (lootDistribution2.type == LootListFilter.eNodeType.ItemNode && lootDistribution2.items != null)
						{
							foreach (ItemModel itemModel in lootDistribution2.items)
							{
								arrayList2.Add(itemModel.GetId());
								if (lootDistribution2.isFeatured)
								{
									arrayList3.Add(itemModel.GetId());
								}
							}
						}
					}
					OrderedHashtable orderedHashtable = new OrderedHashtable();
					orderedHashtable["items"] = arrayList2;
					orderedHashtable["featuredItems"] = arrayList3;
					orderedHashtable["conditions"] = LootListExporter.GetAsServerDataPrereqs(keyValuePair.Key);
					arrayList.Add(orderedHashtable);
				}
			}
		}
		return arrayList;
	}

	// Token: 0x06002DFD RID: 11773 RVA: 0x0010A62C File Offset: 0x0010882C
	public string DebugString()
	{
		this.Calculate();
		return string.Empty;
	}

	// Token: 0x06002DFE RID: 11774 RVA: 0x0010A648 File Offset: 0x00108848
	public static string GetConditionString(List<Condition> conditions)
	{
		return string.Empty;
	}

	// Token: 0x06002DFF RID: 11775 RVA: 0x0010A65C File Offset: 0x0010885C
	public List<LootListFilter> GetFirstQualifyingLootList()
	{
		foreach (KeyValuePair<List<Condition>, List<LootListFilter>> keyValuePair in this.m_conditionCategories)
		{
			if (this.MeetsConditions(keyValuePair.Key))
			{
				return keyValuePair.Value;
			}
		}
		Debug.LogWarning("Didn't meet any conditions for loot list...returning empty list");
		return new List<LootListFilter>();
	}

	// Token: 0x06002E00 RID: 11776 RVA: 0x0010A6EC File Offset: 0x001088EC
	private bool MeetsConditions(List<Condition> conditions)
	{
		for (int i = 0; i < conditions.Count; i++)
		{
			if (!conditions[i].EvaluateCondition())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002E01 RID: 11777 RVA: 0x0010A724 File Offset: 0x00108924
	public List<LootListFilter.LootDistribution> GetFirstQualifyingLootDistribution()
	{
		List<LootListFilter.LootDistribution> result = null;
		List<LootListFilter> firstQualifyingLootList = this.GetFirstQualifyingLootList();
		if (firstQualifyingLootList.Count > 0)
		{
			result = firstQualifyingLootList[0].GetLootDistribution(firstQualifyingLootList);
		}
		return result;
	}

	// Token: 0x06002E02 RID: 11778 RVA: 0x0010A758 File Offset: 0x00108958
	public static OrderedHashtable GetAsServerDataPrereqs(List<Condition> conditions)
	{
		OrderedHashtable orderedHashtable = new OrderedHashtable();
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		ArrayList arrayList3 = new ArrayList();
		ArrayList arrayList4 = new ArrayList();
		ArrayList arrayList5 = new ArrayList();
		ArrayList arrayList6 = new ArrayList();
		for (int i = 0; i < conditions.Count; i++)
		{
			Condition condition = conditions[i];
			ArrayList arrayList7 = null;
			string value = string.Empty;
			string value2 = condition.comparison.value.ToString();
			string value3 = condition.comparison.value2.ToString();
			if (condition.conditionType == eLoadingCondition.CharacterLevel)
			{
				arrayList7 = arrayList;
				switch (condition.comparison.comparisonType)
				{
				case ValueComparison.eComparisonType.EqualTo:
					value = "character_at_level";
					break;
				case ValueComparison.eComparisonType.LesserThan:
					value = "character_below_level";
					break;
				case ValueComparison.eComparisonType.LesserThanOrEqualTo:
					value = "character_at_or_below_level";
					break;
				case ValueComparison.eComparisonType.HigherThan:
					value = "character_above_level";
					break;
				case ValueComparison.eComparisonType.HigherThanOrEqualTo:
					value = "character_at_or_above_level";
					break;
				case ValueComparison.eComparisonType.Between:
					value = "character_level_between";
					break;
				}
			}
			else if (condition.conditionType == eLoadingCondition.StoryActNumber)
			{
				arrayList7 = arrayList;
				switch (condition.comparison.comparisonType)
				{
				case ValueComparison.eComparisonType.EqualTo:
					value = "act_at";
					break;
				case ValueComparison.eComparisonType.LesserThan:
					value = "act_below";
					break;
				case ValueComparison.eComparisonType.LesserThanOrEqualTo:
					value = "act_at_or_below";
					break;
				case ValueComparison.eComparisonType.HigherThan:
					value = "act_above";
					break;
				case ValueComparison.eComparisonType.HigherThanOrEqualTo:
					value = "act_at_or_above";
					break;
				case ValueComparison.eComparisonType.Between:
					value = "act_between";
					break;
				}
			}
			else if (condition.conditionType == eLoadingCondition.PrimaryFaction)
			{
				arrayList7 = arrayList;
				value = "primary_faction_is";
				value2 = condition.faction.ToServerString();
			}
			else if (condition.conditionType == eLoadingCondition.DungeonLevel)
			{
				arrayList7 = arrayList;
				switch (condition.comparison.comparisonType)
				{
				case ValueComparison.eComparisonType.EqualTo:
					value = "dungeon_level_at";
					break;
				case ValueComparison.eComparisonType.LesserThan:
					value = "dungeon_level_below";
					break;
				case ValueComparison.eComparisonType.LesserThanOrEqualTo:
					value = "dungeon_level_at_or_below";
					break;
				case ValueComparison.eComparisonType.HigherThan:
					value = "dungeon_level_above";
					break;
				case ValueComparison.eComparisonType.HigherThanOrEqualTo:
					value = "dungeon_level_at_or_above";
					break;
				case ValueComparison.eComparisonType.Between:
					value = "dungeon_level_between";
					break;
				}
			}
			if (arrayList7 != null)
			{
				OrderedHashtable orderedHashtable2 = new OrderedHashtable();
				orderedHashtable2["name"] = value;
				orderedHashtable2["value"] = value2;
				orderedHashtable2["value2"] = value3;
				orderedHashtable2["or"] = false;
				orderedHashtable2["guid"] = 999999;
				arrayList7.Add(orderedHashtable2);
			}
		}
		if (arrayList.Count > 0)
		{
			orderedHashtable["characterConditions"] = arrayList;
		}
		if (arrayList2.Count > 0)
		{
			orderedHashtable["dateConditions"] = arrayList2;
		}
		if (arrayList3.Count > 0)
		{
			orderedHashtable["guildConditions"] = arrayList3;
		}
		if (arrayList4.Count > 0)
		{
			orderedHashtable["sectorBattleConditions"] = arrayList4;
		}
		if (arrayList5.Count > 0)
		{
			orderedHashtable["starSystemConditions"] = arrayList5;
		}
		if (arrayList6.Count > 0)
		{
			orderedHashtable["userConditions"] = arrayList6;
		}
		return orderedHashtable;
	}

	// Token: 0x04003686 RID: 13958
	private LootListModel m_model;

	// Token: 0x04003687 RID: 13959
	private Dictionary<List<Condition>, List<LootListFilter>> m_conditionCategories = new Dictionary<List<Condition>, List<LootListFilter>>();
}
