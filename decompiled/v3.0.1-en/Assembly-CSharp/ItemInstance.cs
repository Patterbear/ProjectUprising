using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000580 RID: 1408
public class ItemInstance : GearInstance<ItemModel>, EB.Replication.ISerializable
{
	// Token: 0x06002D74 RID: 11636 RVA: 0x00107798 File Offset: 0x00105998
	public ItemInstance()
	{
		this._itemId = 0;
		this._affixIds = new List<int>();
	}

	// Token: 0x06002D75 RID: 11637 RVA: 0x001077D0 File Offset: 0x001059D0
	public ItemInstance(ItemModel model)
	{
		if (model != null)
		{
			this._itemId = model.GetId();
			this._rarity = model.rarity;
		}
		this._affixIds = new List<int>();
	}

	// Token: 0x06002D76 RID: 11638 RVA: 0x00107824 File Offset: 0x00105A24
	public ItemInstance(ItemModel model, int powerUpLevel)
	{
		if (model != null)
		{
			this._powerUpLevel = powerUpLevel;
			this._itemId = model.GetId();
			this._rarity = model.rarity;
		}
		this._affixIds = new List<int>();
	}

	// Token: 0x06002D77 RID: 11639 RVA: 0x00107880 File Offset: 0x00105A80
	public ItemInstance(int itemId, eItemRarity rarity, List<int> affixIds)
	{
		this._itemId = itemId;
		this._rarity = rarity;
		this._affixIds = new List<int>(affixIds);
	}

	// Token: 0x06002D78 RID: 11640 RVA: 0x001078C0 File Offset: 0x00105AC0
	public ItemInstance(int itemId, eItemRarity rarity, params int[] affixIds)
	{
		this._itemId = itemId;
		this._rarity = rarity;
		this._affixIds = new List<int>();
		foreach (int item in affixIds)
		{
			this._affixIds.Add(item);
		}
	}

	// Token: 0x06002D79 RID: 11641 RVA: 0x00107924 File Offset: 0x00105B24
	public ItemInstance(int itemId, eItemRarity rarity, ArrayList affixIds)
	{
		this._itemId = itemId;
		this._rarity = rarity;
		this._affixIds = new List<int>();
		for (int i = 0; i < affixIds.Count; i++)
		{
			int item = 0;
			if (int.TryParse(affixIds[i].ToString(), out item))
			{
				this._affixIds.Add(item);
			}
		}
	}

	// Token: 0x06002D7A RID: 11642 RVA: 0x001079A0 File Offset: 0x00105BA0
	public ItemInstance(ItemInstance item)
	{
		this._itemId = item.ItemId;
		this._rarity = item.Rarity;
		this._affixIds = new List<int>(item.AffixIds);
		this._xp = item.XP;
		this._powerUpLevel = item.PowerUpLevel;
	}

	// Token: 0x1700065B RID: 1627
	// (get) Token: 0x06002D7B RID: 11643 RVA: 0x00107A08 File Offset: 0x00105C08
	// (set) Token: 0x06002D7C RID: 11644 RVA: 0x00107A10 File Offset: 0x00105C10
	public override int UID
	{
		get
		{
			return this._uid;
		}
		set
		{
			this._uid = value;
		}
	}

	// Token: 0x1700065C RID: 1628
	// (get) Token: 0x06002D7D RID: 11645 RVA: 0x00107A1C File Offset: 0x00105C1C
	public int ItemId
	{
		get
		{
			return this._itemId;
		}
	}

	// Token: 0x1700065D RID: 1629
	// (get) Token: 0x06002D7E RID: 11646 RVA: 0x00107A24 File Offset: 0x00105C24
	// (set) Token: 0x06002D7F RID: 11647 RVA: 0x00107A2C File Offset: 0x00105C2C
	public long XP
	{
		get
		{
			return this._xp;
		}
		set
		{
			this._xp = value;
		}
	}

	// Token: 0x1700065E RID: 1630
	// (get) Token: 0x06002D80 RID: 11648 RVA: 0x00107A38 File Offset: 0x00105C38
	// (set) Token: 0x06002D81 RID: 11649 RVA: 0x00107A40 File Offset: 0x00105C40
	public int PowerUpLevel
	{
		get
		{
			return this._powerUpLevel;
		}
		set
		{
			this._powerUpLevel = value;
		}
	}

	// Token: 0x1700065F RID: 1631
	// (get) Token: 0x06002D82 RID: 11650 RVA: 0x00107A4C File Offset: 0x00105C4C
	public override bool IsMaxLevel
	{
		get
		{
			return this.PowerUpLevel >= this.Model.maxPowerUpLevel;
		}
	}

	// Token: 0x17000660 RID: 1632
	// (get) Token: 0x06002D83 RID: 11651 RVA: 0x00107A64 File Offset: 0x00105C64
	public eItemRarity Rarity
	{
		get
		{
			return this._rarity;
		}
	}

	// Token: 0x17000661 RID: 1633
	// (get) Token: 0x06002D84 RID: 11652 RVA: 0x00107A6C File Offset: 0x00105C6C
	public override int RarityValue
	{
		get
		{
			return (int)this._rarity;
		}
	}

	// Token: 0x17000662 RID: 1634
	// (get) Token: 0x06002D85 RID: 11653 RVA: 0x00107A74 File Offset: 0x00105C74
	public List<int> AffixIds
	{
		get
		{
			return this._affixIds;
		}
	}

	// Token: 0x17000663 RID: 1635
	// (get) Token: 0x06002D86 RID: 11654 RVA: 0x00107A7C File Offset: 0x00105C7C
	public eElement ElementType
	{
		get
		{
			return this.Model.elementType;
		}
	}

	// Token: 0x17000664 RID: 1636
	// (get) Token: 0x06002D87 RID: 11655 RVA: 0x00107A8C File Offset: 0x00105C8C
	public eItemType ItemType
	{
		get
		{
			return this.Model.itemType;
		}
	}

	// Token: 0x17000665 RID: 1637
	// (get) Token: 0x06002D88 RID: 11656 RVA: 0x00107A9C File Offset: 0x00105C9C
	public ItemInstance NextEvolution
	{
		get
		{
			if (this.Model.HasEvolution)
			{
				return new ItemInstance(this.Model.evolutionResult, this.Model.evolutionResultLevel);
			}
			return null;
		}
	}

	// Token: 0x17000666 RID: 1638
	// (get) Token: 0x06002D89 RID: 11657 RVA: 0x00107AD8 File Offset: 0x00105CD8
	public override ItemModel Model
	{
		get
		{
			if (this._itemModel == null)
			{
				this._itemModel = ItemCatalog.Instance.GetModel(this._itemId);
			}
			return this._itemModel;
		}
	}

	// Token: 0x17000667 RID: 1639
	// (get) Token: 0x06002D8A RID: 11658 RVA: 0x00107B08 File Offset: 0x00105D08
	public bool IsEquippedInCurrentSet
	{
		get
		{
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				return CharacterManager.Instance.CurrentCharacter.EquipmentRecord.IsItemEquipped(this);
			}
			DebugSystem.LogError("CurrentCharacter is null!");
			return false;
		}
	}

	// Token: 0x17000668 RID: 1640
	// (get) Token: 0x06002D8B RID: 11659 RVA: 0x00107B48 File Offset: 0x00105D48
	public bool IsEquippedInAnySet
	{
		get
		{
			CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
			return currentRecord != null && currentRecord.EquipmentRecord.IsItemInAnyGearSet(this);
		}
	}

	// Token: 0x17000669 RID: 1641
	// (get) Token: 0x06002D8C RID: 11660 RVA: 0x00107B70 File Offset: 0x00105D70
	// (set) Token: 0x06002D8D RID: 11661 RVA: 0x00107B78 File Offset: 0x00105D78
	public bool IsNewInDungeon { get; set; }

	// Token: 0x1700066A RID: 1642
	// (get) Token: 0x06002D8E RID: 11662 RVA: 0x00107B84 File Offset: 0x00105D84
	public override int SellValue
	{
		get
		{
			long num = (long)((this.Model.sellConstant <= 0) ? 1 : this.Model.sellConstant);
			long num2 = num * (long)(20 + this._powerUpLevel) / 20L;
			if (num2 > 2147483647L)
			{
				DebugSystem.LogError("sell value " + num2 + " exceeded int.MaxValue");
				num2 = 2147483647L;
			}
			return (int)num2;
		}
	}

	// Token: 0x1700066B RID: 1643
	// (get) Token: 0x06002D8F RID: 11663 RVA: 0x00107BF8 File Offset: 0x00105DF8
	public override bool Sellable
	{
		get
		{
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				return base.Sellable && !CharacterManager.Instance.CurrentCharacter.EquipmentRecord.IsItemInAnyGearSet(this);
			}
			DebugSystem.LogError("CurrentCharacter is null!");
			return false;
		}
	}

	// Token: 0x1700066C RID: 1644
	// (get) Token: 0x06002D90 RID: 11664 RVA: 0x00107C48 File Offset: 0x00105E48
	public override bool Salvageable
	{
		get
		{
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				return base.Salvageable && !CharacterManager.Instance.CurrentCharacter.EquipmentRecord.IsItemInAnyGearSet(this);
			}
			DebugSystem.LogError("CurrentCharacter is null!");
			return false;
		}
	}

	// Token: 0x1700066D RID: 1645
	// (get) Token: 0x06002D91 RID: 11665 RVA: 0x00107C98 File Offset: 0x00105E98
	public override bool Equippable
	{
		get
		{
			return !this.IsEquippedInCurrentSet && this.IsValidForCharacter(CharacterManager.Instance.CurrentCharacter);
		}
	}

	// Token: 0x1700066E RID: 1646
	// (get) Token: 0x06002D92 RID: 11666 RVA: 0x00107CC4 File Offset: 0x00105EC4
	public float ItemScore
	{
		get
		{
			return 0.25f * (float)this.Rarity + 1f;
		}
	}

	// Token: 0x1700066F RID: 1647
	// (get) Token: 0x06002D93 RID: 11667 RVA: 0x00107CDC File Offset: 0x00105EDC
	public override bool IsNew
	{
		get
		{
			CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
			return currentRecord != null && currentRecord.EquipmentRecord.IsItemNew(this);
		}
	}

	// Token: 0x17000670 RID: 1648
	// (get) Token: 0x06002D94 RID: 11668 RVA: 0x00107D04 File Offset: 0x00105F04
	public override int MissingUpgradeRequirements
	{
		get
		{
			return this.Model.evolutionIngredients.Count - GameUtils.GetCurrentRecord().EquipmentRecord.GetItems(this.Model.evolutionIngredients, new List<int>
			{
				this.UID
			}).Count;
		}
	}

	// Token: 0x06002D95 RID: 11669 RVA: 0x00107D54 File Offset: 0x00105F54
	public override bool IsEqual(GearInstance other)
	{
		if (other == null || !(other is ItemInstance))
		{
			return false;
		}
		ItemInstance itemInstance = other as ItemInstance;
		return this._itemId == itemInstance._itemId && this._rarity == itemInstance._rarity && this._uid == itemInstance._uid && this.AreAffixesEqual(itemInstance);
	}

	// Token: 0x06002D96 RID: 11670 RVA: 0x00107DB8 File Offset: 0x00105FB8
	public bool AreAffixesEqual(ItemInstance other)
	{
		if (this._affixIds.Count != other._affixIds.Count)
		{
			return false;
		}
		for (int i = 0; i < this._affixIds.Count; i++)
		{
			if (this._affixIds[i] != other._affixIds[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002D97 RID: 11671 RVA: 0x00107E20 File Offset: 0x00106020
	public Hashtable ToHashtable()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["itemId"] = this._itemId;
		hashtable["rarity"] = this._rarity;
		hashtable["powerUpLevel"] = this._powerUpLevel;
		hashtable["xp"] = this._xp;
		hashtable["uid"] = this.UID;
		ArrayList arrayList = new ArrayList();
		foreach (int num in this._affixIds)
		{
			arrayList.Add(num);
		}
		hashtable["affixIds"] = arrayList;
		return hashtable;
	}

	// Token: 0x06002D98 RID: 11672 RVA: 0x00107F14 File Offset: 0x00106114
	public static ItemInstance FromHashtable(Hashtable table)
	{
		ItemInstance itemInstance = new ItemInstance();
		itemInstance.SetDataFromHashtable(table);
		return itemInstance;
	}

	// Token: 0x06002D99 RID: 11673 RVA: 0x00107F30 File Offset: 0x00106130
	public void SetDataFromHashtable(Hashtable table)
	{
		this._itemId = Dot.Integer("itemId", table, 0);
		this._rarity = (eItemRarity)Dot.Integer("rarity", table, 0);
		this._affixIds = new List<int>();
		ArrayList arrayList = Dot.Array("affixIds", table, new ArrayList());
		for (int i = 0; i < arrayList.Count; i++)
		{
			int item = 0;
			if (int.TryParse(arrayList[i].ToString(), out item))
			{
				this._affixIds.Add(item);
			}
		}
		this._uid = Dot.Integer("uid", table, 0);
		this._xp = Dot.Long("xp", table, 0L);
		this._powerUpLevel = Dot.Integer("powerUpLevel", table, 1);
	}

	// Token: 0x06002D9A RID: 11674 RVA: 0x00107FF4 File Offset: 0x001061F4
	public void Serialize(EB.BitStream bs)
	{
		if (bs.isReading)
		{
			bs.Serialize(ref this._itemId);
			bs.Serialize(ref this._uid);
			bs.Serialize(ref this._xp);
			bs.Serialize(ref this._powerUpLevel);
			int rarity = 0;
			bs.Serialize(ref rarity);
			this._rarity = (eItemRarity)rarity;
			int num = 0;
			bs.Serialize(ref num);
			for (int i = 0; i < num; i++)
			{
				int item = 0;
				bs.Serialize(ref item);
				this._affixIds.Add(item);
			}
		}
		else
		{
			bs.Serialize(ref this._itemId);
			bs.Serialize(ref this._uid);
			bs.Serialize(ref this._xp);
			bs.Serialize(ref this._powerUpLevel);
			int rarity2 = (int)this._rarity;
			bs.Serialize(ref rarity2);
			int count = this._affixIds.Count;
			bs.Serialize(ref count);
			for (int j = 0; j < count; j++)
			{
				int num2 = this._affixIds[j];
				bs.Serialize(ref num2);
			}
		}
	}

	// Token: 0x06002D9B RID: 11675 RVA: 0x00108108 File Offset: 0x00106308
	public int CostToEvolve()
	{
		return this.Model.CostToEvolve();
	}

	// Token: 0x06002D9C RID: 11676 RVA: 0x00108118 File Offset: 0x00106318
	public List<StatModifier> GetCombinedModifiers(List<StatModifier> combinedList = null)
	{
		List<int> list = this.AffixIds ?? new List<int>();
		if (combinedList == null)
		{
			combinedList = new List<StatModifier>();
		}
		else
		{
			combinedList.Clear();
		}
		ItemAffixModel[] array = new ItemAffixModel[list.Count];
		int num = 0;
		foreach (int id in list)
		{
			array[num] = ItemAffixCatalog.Instance.GetModel(id);
			num++;
		}
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		dictionary.Add("Rarity", (float)this.Rarity);
		dictionary.Add("PowerUpLevel", (float)this.PowerUpLevel);
		dictionary.Add("MajorArmorElementProtection", GlobalBalanceData.Instance.majorArmorElementProtection);
		dictionary.Add("MinorArmorElementProtection", GlobalBalanceData.Instance.minorArmorElementProtection);
		foreach (StatModifierModel statModifierModel in this.Model.statModifiers)
		{
			GenericFormulaValue genericFormulaValue = statModifierModel.amountFormula.CreateValue(dictionary);
			float num2 = genericFormulaValue.Value;
			float num3 = 1f;
			float? num4 = null;
			foreach (ItemAffixModel itemAffixModel in array)
			{
				foreach (StatModifierModel statModifierModel2 in itemAffixModel.statModifiers)
				{
					if (statModifierModel2.itemModifier && statModifierModel2.affectedStat == statModifierModel.affectedStat)
					{
						GenericFormulaValue genericFormulaValue2 = statModifierModel2.amountFormula.CreateValue(dictionary);
						switch (statModifierModel2.combinationType)
						{
						case StatModifier.eCombinationType.Add:
							num2 += genericFormulaValue2.Value;
							break;
						case StatModifier.eCombinationType.PlusPercent:
							num3 += genericFormulaValue2.Value;
							break;
						case StatModifier.eCombinationType.ForceSet:
							num4 = new float?(genericFormulaValue2.Value);
							break;
						}
					}
				}
			}
			if (num4 == null)
			{
				num3 = Mathf.Max(0f, num3);
				num2 *= num3;
			}
			else
			{
				num2 = num4.Value;
			}
			StatModifier statModifier = new StatModifier(this.Model.itemName, statModifierModel.affectedStat, num2, statModifierModel.combinationType);
			statModifier.MetaStatParameter = statModifierModel.parameter;
			statModifier.HideInUI = statModifierModel.hideInUI;
			bool flag = false;
			foreach (StatModifier statModifier2 in combinedList)
			{
				if (statModifier2.AffectedStat == statModifier.AffectedStat && statModifier2.CombinationType == statModifier.CombinationType && statModifier2.MetaStatParameter == statModifier.MetaStatParameter)
				{
					flag = true;
					statModifier2.BaseValue += statModifier.BaseValue;
					break;
				}
			}
			if (!flag)
			{
				combinedList.Add(statModifier);
			}
		}
		foreach (ItemAffixModel itemAffixModel2 in array)
		{
			foreach (StatModifierModel statModifierModel3 in itemAffixModel2.statModifiers)
			{
				if (!statModifierModel3.itemModifier)
				{
					GenericFormulaValue genericFormulaValue3 = statModifierModel3.amountFormula.CreateValue(dictionary);
					StatModifier statModifier3 = new StatModifier(this.Model.itemName + " (" + itemAffixModel2.affixName + ")", statModifierModel3.affectedStat, genericFormulaValue3.Value, statModifierModel3.combinationType);
					statModifier3.MetaStatParameter = statModifierModel3.parameter;
					bool flag2 = false;
					foreach (StatModifier statModifier4 in combinedList)
					{
						if (statModifier4.AffectedStat == statModifier3.AffectedStat && statModifier4.CombinationType == statModifier3.CombinationType)
						{
							flag2 = true;
							statModifier4.BaseValue += statModifier3.BaseValue;
							break;
						}
					}
					if (!flag2)
					{
						combinedList.Add(statModifier3);
					}
				}
			}
		}
		return combinedList;
	}

	// Token: 0x06002D9D RID: 11677 RVA: 0x00108640 File Offset: 0x00106840
	public void ApplyBonuses(IBasicPlayerStats stats)
	{
		this._statModifiers = this.GetCombinedModifiers(null);
		foreach (StatModifier modifier in this._statModifiers)
		{
			stats.AddModifier(modifier);
		}
	}

	// Token: 0x06002D9E RID: 11678 RVA: 0x001086B4 File Offset: 0x001068B4
	public List<string> GetAffixDescriptions()
	{
		if (this._affixDescriptions != null)
		{
			return this._affixDescriptions;
		}
		this._affixDescriptions = new List<string>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (this._affixIds != null)
		{
			foreach (int num in this._affixIds)
			{
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, 1);
				}
				else
				{
					Dictionary<int, int> dictionary3;
					Dictionary<int, int> dictionary2 = dictionary3 = dictionary;
					int num2;
					int key = num2 = num;
					num2 = dictionary3[num2];
					dictionary2[key] = num2 + 1;
				}
			}
		}
		Dictionary<string, float> dictionary4 = new Dictionary<string, float>();
		dictionary4.Add("Rarity", (float)this.Rarity);
		ItemAffixCatalog instance = ItemAffixCatalog.Instance;
		foreach (int num3 in dictionary.Keys)
		{
			ItemAffixModel model = instance.GetModel(num3);
			if (model.shouldShowInTooltip)
			{
				object[] array = new object[model.statModifiers.Count];
				for (int i = 0; i < array.Length; i++)
				{
					StatModifierModel statModifierModel = model.statModifiers[i];
					GenericFormulaValue genericFormulaValue = statModifierModel.amountFormula.CreateValue(dictionary4);
					float num4 = genericFormulaValue.Value;
					if (statModifierModel.combinationType == StatModifier.eCombinationType.PlusPercent)
					{
						num4 *= 100f;
					}
					num4 *= (float)dictionary[num3];
					array[i] = num4;
				}
				this._affixDescriptions.Add(model.affixName + ": " + string.Format(GlobalStringData.GetLocalizedString(model.affixDescription, true), array));
			}
		}
		return this._affixDescriptions;
	}

	// Token: 0x06002D9F RID: 11679 RVA: 0x001088C0 File Offset: 0x00106AC0
	public bool IsValidForCharacter(CharacterRecord characterRecord)
	{
		if (characterRecord == null)
		{
			UnityEngine.Debug.LogError("Could not check item eligibility for null character record.");
			return false;
		}
		return this.Model.itemType == eItemType.Equipment && this.Model.equippable;
	}

	// Token: 0x17000671 RID: 1649
	// (get) Token: 0x06002DA0 RID: 11680 RVA: 0x00108900 File Offset: 0x00106B00
	public bool CanEvolve
	{
		get
		{
			if (!this.Model.HasEvolution)
			{
				return false;
			}
			if (this.PowerUpLevel < this.Model.maxPowerUpLevel)
			{
				return false;
			}
			if ((long)this.Model.CostToEvolve() > CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Gold)
			{
				return false;
			}
			if (this.Model.evolutionIngredients.Count > 0)
			{
				SecureCharacterRecordEntryEquipment equipmentRecord = CharacterManager.Instance.CurrentCharacter.EquipmentRecord;
				List<ItemInstance> items = equipmentRecord.GetItems(this.Model.evolutionIngredients, new List<int>
				{
					this.UID
				});
				if (items.Count < this.Model.evolutionIngredients.Count)
				{
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x06002DA1 RID: 11681 RVA: 0x001089C8 File Offset: 0x00106BC8
	public bool isWeapon()
	{
		return this.Model.slot == eItemSlot.Weapon;
	}

	// Token: 0x06002DA2 RID: 11682 RVA: 0x001089D8 File Offset: 0x00106BD8
	public bool isComponent()
	{
		return this.Model.IsComponent;
	}

	// Token: 0x06002DA3 RID: 11683 RVA: 0x001089E8 File Offset: 0x00106BE8
	public bool isFragment()
	{
		return this.Model.IsFragment;
	}

	// Token: 0x06002DA4 RID: 11684 RVA: 0x001089F8 File Offset: 0x00106BF8
	public int CostToPowerUp(List<ItemInstance> feederItems)
	{
		long num = 0L;
		long num2 = 0L;
		foreach (ItemInstance itemInstance in feederItems)
		{
			num += (long)(itemInstance.Model.feedPriceConstant * itemInstance.PowerUpLevel);
			num2 += itemInstance.GetSacrificeXPValue(null);
		}
		long num3 = this.Model.xpCurve.XPForLevel(this.Model.maxPowerUpLevel) - this.XP;
		num3 = ((num3 >= 0L) ? num3 : 0L);
		if (num2 == 0L)
		{
			return 0;
		}
		if (num3 < num2)
		{
			return (int)Math.Floor((double)num * ((double)num3 / (double)num2));
		}
		return (int)num;
	}

	// Token: 0x06002DA5 RID: 11685 RVA: 0x00108AD4 File Offset: 0x00106CD4
	public long GetSacrificeXPValue(ItemInstance selectedItem = null)
	{
		float num = 1f;
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		if (manager != null)
		{
			GuildRankCurveData currentRank = manager.CurrentRank;
			if (currentRank != null)
			{
				num += (float)currentRank.SpiritXpBoost;
			}
		}
		float num2 = 1f;
		if (this.Model.elementType != eElement.None && selectedItem != null && selectedItem.Model.elementType == this.Model.elementType)
		{
			num2 = GlobalBalanceData.Instance.sameElementFuseBonus;
		}
		double d = (double)((float)(this.Model.powerConstant * this.PowerUpLevel) * num * num2);
		return (long)Math.Floor(d);
	}

	// Token: 0x06002DA6 RID: 11686 RVA: 0x00108B74 File Offset: 0x00106D74
	private void CheckUID()
	{
		if (this._uid == 0)
		{
			this._uid = SecureCharacterRecordEntry.GetNextUID();
		}
	}

	// Token: 0x0400361D RID: 13853
	private int _itemId;

	// Token: 0x0400361E RID: 13854
	private int _uid;

	// Token: 0x0400361F RID: 13855
	private ItemModel _itemModel;

	// Token: 0x04003620 RID: 13856
	private long _xp;

	// Token: 0x04003621 RID: 13857
	private int _powerUpLevel = 1;

	// Token: 0x04003622 RID: 13858
	private eItemRarity _rarity;

	// Token: 0x04003623 RID: 13859
	private List<int> _affixIds;

	// Token: 0x04003624 RID: 13860
	private List<string> _affixDescriptions;

	// Token: 0x04003625 RID: 13861
	private List<StatModifier> _statModifiers = new List<StatModifier>();
}
