using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;
using EB.Sparx;
using Shared;
using UnityEngine;

// Token: 0x020008D7 RID: 2263
public class SpiritInstance : GearInstance<SpiritModel>, EB.Replication.ISerializable
{
	// Token: 0x06004374 RID: 17268 RVA: 0x001615CC File Offset: 0x0015F7CC
	public SpiritInstance() : this(0)
	{
	}

	// Token: 0x06004375 RID: 17269 RVA: 0x001615D8 File Offset: 0x0015F7D8
	public SpiritInstance(int spiritId) : this(spiritId, 1)
	{
	}

	// Token: 0x06004376 RID: 17270 RVA: 0x001615E4 File Offset: 0x0015F7E4
	public SpiritInstance(SpiritModel model) : this(model.GetId())
	{
	}

	// Token: 0x06004377 RID: 17271 RVA: 0x001615F4 File Offset: 0x0015F7F4
	public SpiritInstance(int spiritId, int level, int xp) : this(spiritId, level)
	{
		this.XP = xp;
	}

	// Token: 0x06004378 RID: 17272 RVA: 0x00161608 File Offset: 0x0015F808
	public SpiritInstance(int spiritId, int level, ArrayList affixIds) : this(spiritId, level)
	{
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

	// Token: 0x06004379 RID: 17273 RVA: 0x00161668 File Offset: 0x0015F868
	public SpiritInstance(int spiritId, int level, List<int> affixIds) : this(spiritId, level)
	{
		this._affixIds = new List<int>(affixIds);
	}

	// Token: 0x0600437A RID: 17274 RVA: 0x00161680 File Offset: 0x0015F880
	public SpiritInstance(int spiritId, int level)
	{
		this._spiritId = spiritId;
		this.Level = level;
		if (this.Model != null)
		{
			this.XP = (int)this.Model.xpCurve.XPForLevel(level);
		}
		if (this._affixIds == null)
		{
			this._affixIds = new List<int>();
		}
	}

	// Token: 0x0600437B RID: 17275 RVA: 0x001616E0 File Offset: 0x0015F8E0
	public SpiritInstance(SpiritInstance other)
	{
		this._spiritId = other._spiritId;
		this.Level = other.Level;
		this.XP = other.XP;
		this._uid = other._uid;
		this._affixIds = other.AffixIds;
	}

	// Token: 0x17000AC0 RID: 2752
	// (get) Token: 0x0600437C RID: 17276 RVA: 0x00161730 File Offset: 0x0015F930
	public override SpiritModel Model
	{
		get
		{
			if (this._model == null)
			{
				this._model = SpiritCatalog.Instance.GetModel(this._spiritId);
			}
			return this._model;
		}
	}

	// Token: 0x17000AC1 RID: 2753
	// (get) Token: 0x0600437D RID: 17277 RVA: 0x00161760 File Offset: 0x0015F960
	public int SpiritId
	{
		get
		{
			return this._spiritId;
		}
	}

	// Token: 0x17000AC2 RID: 2754
	// (get) Token: 0x0600437E RID: 17278 RVA: 0x00161768 File Offset: 0x0015F968
	public List<int> AffixIds
	{
		get
		{
			return this._affixIds;
		}
	}

	// Token: 0x17000AC3 RID: 2755
	// (get) Token: 0x0600437F RID: 17279 RVA: 0x00161770 File Offset: 0x0015F970
	// (set) Token: 0x06004380 RID: 17280 RVA: 0x00161778 File Offset: 0x0015F978
	public int XP
	{
		get
		{
			return this._xp;
		}
		protected set
		{
			this._xp = value;
		}
	}

	// Token: 0x17000AC4 RID: 2756
	// (get) Token: 0x06004381 RID: 17281 RVA: 0x00161784 File Offset: 0x0015F984
	// (set) Token: 0x06004382 RID: 17282 RVA: 0x0016178C File Offset: 0x0015F98C
	public int Level
	{
		get
		{
			return this._level;
		}
		protected set
		{
			this._level = value;
		}
	}

	// Token: 0x17000AC5 RID: 2757
	// (get) Token: 0x06004383 RID: 17283 RVA: 0x00161798 File Offset: 0x0015F998
	public override bool IsMaxLevel
	{
		get
		{
			return this.Level >= this.Model.maxLevel;
		}
	}

	// Token: 0x17000AC6 RID: 2758
	// (get) Token: 0x06004384 RID: 17284 RVA: 0x001617B0 File Offset: 0x0015F9B0
	public override bool IsNew
	{
		get
		{
			CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
			return currentRecord != null && currentRecord.SpiritsRecord.IsSpiritNew(this);
		}
	}

	// Token: 0x17000AC7 RID: 2759
	// (get) Token: 0x06004385 RID: 17285 RVA: 0x001617D8 File Offset: 0x0015F9D8
	public SpiritInstance NextEvolution
	{
		get
		{
			if (this.Model.HasEvolution)
			{
				return new SpiritInstance(this.Model.evolutionResult.GetId(), this.Model.evolutionResultLevel);
			}
			return null;
		}
	}

	// Token: 0x17000AC8 RID: 2760
	// (get) Token: 0x06004386 RID: 17286 RVA: 0x00161818 File Offset: 0x0015FA18
	// (set) Token: 0x06004387 RID: 17287 RVA: 0x00161820 File Offset: 0x0015FA20
	public SpiritInstance.eSpiritStatus Status
	{
		get
		{
			return this._status;
		}
		protected set
		{
			this._status = value;
		}
	}

	// Token: 0x17000AC9 RID: 2761
	// (get) Token: 0x06004388 RID: 17288 RVA: 0x0016182C File Offset: 0x0015FA2C
	// (set) Token: 0x06004389 RID: 17289 RVA: 0x00161834 File Offset: 0x0015FA34
	public bool Missing
	{
		get
		{
			return this._missing;
		}
		protected set
		{
			this._missing = value;
		}
	}

	// Token: 0x17000ACA RID: 2762
	// (get) Token: 0x0600438A RID: 17290 RVA: 0x00161840 File Offset: 0x0015FA40
	public bool IsOnMission
	{
		get
		{
			return this._status == SpiritInstance.eSpiritStatus.InMission;
		}
	}

	// Token: 0x17000ACB RID: 2763
	// (get) Token: 0x0600438B RID: 17291 RVA: 0x0016184C File Offset: 0x0015FA4C
	public override int SellValue
	{
		get
		{
			float num = (float)(this.Model.sellConstant * this.Level);
			num *= 1f + GuildUIController.GetGuildBuff(GuildRewardData.eBuffType.Sell);
			return (int)Mathf.Floor(num);
		}
	}

	// Token: 0x17000ACC RID: 2764
	// (get) Token: 0x0600438C RID: 17292 RVA: 0x00161884 File Offset: 0x0015FA84
	// (set) Token: 0x0600438D RID: 17293 RVA: 0x0016188C File Offset: 0x0015FA8C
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

	// Token: 0x17000ACD RID: 2765
	// (get) Token: 0x0600438E RID: 17294 RVA: 0x00161898 File Offset: 0x0015FA98
	public override int RarityValue
	{
		get
		{
			return this.Model.rarity;
		}
	}

	// Token: 0x17000ACE RID: 2766
	// (get) Token: 0x0600438F RID: 17295 RVA: 0x001618A8 File Offset: 0x0015FAA8
	public override bool Equippable
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000ACF RID: 2767
	// (get) Token: 0x06004390 RID: 17296 RVA: 0x001618AC File Offset: 0x0015FAAC
	public override bool Sellable
	{
		get
		{
			return base.Sellable && this.Model.canDestroy && !this.IsOnMission;
		}
	}

	// Token: 0x06004391 RID: 17297 RVA: 0x001618E0 File Offset: 0x0015FAE0
	public bool AreAffixesEqual(SpiritInstance other)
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

	// Token: 0x17000AD0 RID: 2768
	// (get) Token: 0x06004392 RID: 17298 RVA: 0x00161948 File Offset: 0x0015FB48
	public float Power
	{
		get
		{
			return (float)FusionMissionHelper.calculatePower(this.Level, this.Model.tier, this.Model.rarity);
		}
	}

	// Token: 0x06004393 RID: 17299 RVA: 0x00161978 File Offset: 0x0015FB78
	public int CostToPowerUp(int numFeederSpirits)
	{
		return this.Level * 100 * numFeederSpirits;
	}

	// Token: 0x06004394 RID: 17300 RVA: 0x00161988 File Offset: 0x0015FB88
	public int CostToEvolve()
	{
		return this.Model.CostToEvolve();
	}

	// Token: 0x06004395 RID: 17301 RVA: 0x00161998 File Offset: 0x0015FB98
	public int GetSacrificeXPValue(SpiritInstance poweredUpSpirit = null)
	{
		float num = 1f;
		if (poweredUpSpirit != null && this.Model.element != eElement.None && poweredUpSpirit.Model.element == this.Model.element)
		{
			num = GlobalBalanceData.Instance.sameElementFuseBonus;
		}
		float num2 = 1f;
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		if (manager != null)
		{
			GuildRankCurveData currentRank = manager.CurrentRank;
			if (currentRank != null)
			{
				num2 += (float)currentRank.SpiritXpBoost;
			}
		}
		float f = (float)(this.Model.powerConstant * this.Level) * num * num2;
		return (int)Mathf.Floor(f);
	}

	// Token: 0x17000AD1 RID: 2769
	// (get) Token: 0x06004396 RID: 17302 RVA: 0x00161A38 File Offset: 0x0015FC38
	public int MissingBlueprintRequirements
	{
		get
		{
			return this.Model.Blueprints.Count - this.Model.TotalBlueprintsCompleted;
		}
	}

	// Token: 0x17000AD2 RID: 2770
	// (get) Token: 0x06004397 RID: 17303 RVA: 0x00161A64 File Offset: 0x0015FC64
	public override int MissingUpgradeRequirements
	{
		get
		{
			return this.Model.itemIngredients.Count - GameUtils.GetCurrentRecord().EquipmentRecord.GetItems(this.Model.itemIngredients, new List<int>
			{
				this.UID
			}).Count;
		}
	}

	// Token: 0x06004398 RID: 17304 RVA: 0x00161AB4 File Offset: 0x0015FCB4
	public List<string> GetModifierIcons()
	{
		List<string> list = new List<string>();
		foreach (StatModifier statModifier in this.GetModifiers())
		{
			list.Add(statModifier.GetIcon());
		}
		return list;
	}

	// Token: 0x06004399 RID: 17305 RVA: 0x00161B28 File Offset: 0x0015FD28
	public List<StatModifier> GetModifiers()
	{
		List<int> list = this.AffixIds ?? new List<int>();
		ItemAffixModel[] array = new ItemAffixModel[list.Count];
		int num = 0;
		foreach (int id in list)
		{
			array[num] = ItemAffixCatalog.Instance.GetModel(id);
			num++;
		}
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		dictionary.Add("Level", (float)this.Level);
		dictionary.Add("Rarity", (float)this.Model.rarity);
		List<StatModifier> list2 = new List<StatModifier>();
		foreach (StatModifierModel statModifierModel in this.Model.statModifiers)
		{
			GenericFormulaValue genericFormulaValue = statModifierModel.amountFormula.CreateValue(dictionary);
			float value = genericFormulaValue.Value;
			StatModifier statModifier = new StatModifier(this.Model.internalName, statModifierModel.affectedStat, value, statModifierModel.combinationType);
			if (statModifierModel.affectedStat.IsMeta())
			{
				statModifier.MetaStatParameter = statModifierModel.parameter;
			}
			list2.Add(statModifier);
		}
		return list2;
	}

	// Token: 0x0600439A RID: 17306 RVA: 0x00161CB0 File Offset: 0x0015FEB0
	public List<StatModifier> GetCurrentlyAppliedModifiers()
	{
		return this._mods;
	}

	// Token: 0x0600439B RID: 17307 RVA: 0x00161CB8 File Offset: 0x0015FEB8
	public float GetNormalizedXP()
	{
		float num = (float)this.Model.xpCurve.XPForLevel(this.Level);
		return (this.Level < this.Model.maxLevel) ? (((float)this.XP - num) / ((float)this.Model.xpCurve.XPForLevel(this.Level + 1) - num)) : 1f;
	}

	// Token: 0x0600439C RID: 17308 RVA: 0x00161D24 File Offset: 0x0015FF24
	public int GetNormalizedCurrentXP()
	{
		return this.XP - (int)this.Model.xpCurve.XPForLevel(this.Level);
	}

	// Token: 0x0600439D RID: 17309 RVA: 0x00161D50 File Offset: 0x0015FF50
	public int GetNormalizedNextXP()
	{
		return (int)this.Model.xpCurve.XPForLevel(this.Level + 1) - (int)this.Model.xpCurve.XPForLevel(this.Level);
	}

	// Token: 0x0600439E RID: 17310 RVA: 0x00161D90 File Offset: 0x0015FF90
	public float GetScore()
	{
		float num = 0f;
		List<StatModifier> modifiers = this.GetModifiers();
		foreach (StatModifier statModifier in modifiers)
		{
			num += statModifier.Value;
		}
		return num;
	}

	// Token: 0x0600439F RID: 17311 RVA: 0x00161E04 File Offset: 0x00160004
	public void ApplyBonuses(GameObject go)
	{
		StatsComponent component = go.GetComponent<StatsComponent>();
		if (component == null)
		{
			return;
		}
		if (this._mods != null && this._mods.Count > 0)
		{
			DebugSystem.LogError("Trying to apply spirit bonuses twice from the same spirit! Ignoring.");
			return;
		}
		this._mods = this.GetModifiers();
		foreach (StatModifier statModifier in this._mods)
		{
			StatModifier statModifier2 = null;
			if (statModifier.AffectedStat == eStatType.AbilityPowerRating)
			{
				statModifier2 = (StatModifier)component.GetMetaStat(eStatType.SpiritAbilityPowerTypeBonus).GetOrAddStat(this.Model.spiritType);
			}
			if (statModifier.AffectedStat == eStatType.VitalityRating)
			{
				statModifier2 = (StatModifier)component.GetMetaStat(eStatType.SpiritVitalityTypeBonus).GetOrAddStat(this.Model.spiritType);
			}
			if (statModifier.AffectedStat == eStatType.RecoveryRating)
			{
				statModifier2 = (StatModifier)component.GetMetaStat(eStatType.SpiritRecoveryTypeBonus).GetOrAddStat(this.Model.spiritType);
			}
			if (statModifier2 != null)
			{
				statModifier2.CombinationType = StatModifier.eCombinationType.PlusPercent;
				statModifier2.AffectedStat = statModifier.AffectedStat;
				statModifier.AddModifier(statModifier2);
			}
			StatModifier statModifier3 = null;
			if (statModifier.AffectedStat == eStatType.AbilityPowerRating)
			{
				statModifier3 = (StatModifier)component.GetMetaStat(eStatType.SpiritAbilityPowerElementBonus).GetOrAddStat(this.Model.element);
			}
			if (statModifier.AffectedStat == eStatType.VitalityRating)
			{
				statModifier3 = (StatModifier)component.GetMetaStat(eStatType.SpiritVitalityElementBonus).GetOrAddStat(this.Model.element);
			}
			if (statModifier.AffectedStat == eStatType.RecoveryRating)
			{
				statModifier3 = (StatModifier)component.GetMetaStat(eStatType.SpiritRecoveryElementBonus).GetOrAddStat(this.Model.element);
			}
			if (statModifier3 != null)
			{
				statModifier3.CombinationType = StatModifier.eCombinationType.PlusPercent;
				statModifier3.AffectedStat = statModifier.AffectedStat;
				statModifier.AddModifier(statModifier3);
			}
			component.AddModifier(statModifier);
		}
	}

	// Token: 0x060043A0 RID: 17312 RVA: 0x00162020 File Offset: 0x00160220
	public void RemoveBonuses(GameObject go)
	{
		StatsComponent component = go.GetComponent<StatsComponent>();
		if (component == null)
		{
			return;
		}
		if (this._mods != null)
		{
			foreach (StatModifier modifier in this._mods)
			{
				component.RemoveModifier(modifier);
			}
		}
		this._mods = new List<StatModifier>();
	}

	// Token: 0x060043A1 RID: 17313 RVA: 0x001620B0 File Offset: 0x001602B0
	public void ClearBonuses()
	{
		if (this._mods != null)
		{
			this._mods.Clear();
		}
	}

	// Token: 0x060043A2 RID: 17314 RVA: 0x001620C8 File Offset: 0x001602C8
	public void FakeApplyBonuses()
	{
		this._mods = this.GetModifiers();
	}

	// Token: 0x060043A3 RID: 17315 RVA: 0x001620D8 File Offset: 0x001602D8
	public string GetXPString()
	{
		float num = (float)this.Model.xpCurve.XPForLevel(this.Level);
		if (this.Level >= this.Model.maxLevel)
		{
			return GlobalStringData.GetLocalizedString("ID_UI_MAX", true);
		}
		return Localizer.Format("ID_UI_AMT_OF_AMT", new object[]
		{
			(float)this.XP - num,
			(float)this.Model.xpCurve.XPForLevel(this.Level + 1) - num
		});
	}

	// Token: 0x060043A4 RID: 17316 RVA: 0x00162164 File Offset: 0x00160364
	public bool[] CheckEvoReadiness(SpiritInventoryComponent inventory)
	{
		bool[] array = new bool[this.Model.evolutionIngredients.Count];
		List<SpiritInstance> list = new List<SpiritInstance>();
		for (int i = 0; i < this.Model.evolutionIngredients.Count; i++)
		{
			SpiritModel model = this.Model.evolutionIngredients[i];
			List<SpiritInstance> spiritsOfModel = inventory.GetSpiritsOfModel(model);
			foreach (SpiritInstance item in spiritsOfModel)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
					array[i] = true;
					break;
				}
			}
		}
		return array;
	}

	// Token: 0x17000AD3 RID: 2771
	// (get) Token: 0x060043A5 RID: 17317 RVA: 0x0016223C File Offset: 0x0016043C
	public bool CanEvolve
	{
		get
		{
			if (!this.Model.HasEvolution)
			{
				return false;
			}
			if (this.Level < this.Model.maxLevel)
			{
				return false;
			}
			if ((long)this.Model.CostToEvolve() > CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Gold)
			{
				return false;
			}
			if (!this.Model.BlueprintsCompleted)
			{
				return false;
			}
			if (this.Model.itemIngredients.Count > 0)
			{
				SecureCharacterRecordEntryEquipment equipmentRecord = CharacterManager.Instance.CurrentCharacter.EquipmentRecord;
				List<ItemInstance> items = equipmentRecord.GetItems(this.Model.itemIngredients, null);
				if (items.Count < this.Model.itemIngredients.Count)
				{
					return false;
				}
			}
			if (this.Model.evolutionIngredients.Count > 0)
			{
				SecureCharacterRecordEntrySpirits spiritsRecord = CharacterManager.Instance.CurrentCharacter.SpiritsRecord;
				List<SpiritInstance> spirits = spiritsRecord.GetSpirits(this.Model.evolutionIngredients, new List<SpiritInstance>
				{
					this
				});
				if (spirits.Count < this.Model.evolutionIngredients.Count)
				{
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x060043A6 RID: 17318 RVA: 0x0016236C File Offset: 0x0016056C
	public bool IsInSet(SpiritInventoryComponent inventory)
	{
		return inventory.IsInSet(this);
	}

	// Token: 0x060043A7 RID: 17319 RVA: 0x00162378 File Offset: 0x00160578
	public bool IsInCurrentSet(SpiritInventoryComponent inventory)
	{
		return inventory.IsInCurrentSet(this);
	}

	// Token: 0x060043A8 RID: 17320 RVA: 0x00162384 File Offset: 0x00160584
	public Hashtable ToHashtable()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["spiritId"] = this._spiritId;
		hashtable["xp"] = this.XP;
		hashtable["level"] = this.Level;
		hashtable["uid"] = this.UID;
		hashtable["status"] = this.Status;
		hashtable["missing"] = this.Missing;
		ArrayList arrayList = new ArrayList();
		foreach (int num in this._affixIds)
		{
			arrayList.Add(num);
		}
		hashtable["affixIds"] = arrayList;
		return hashtable;
	}

	// Token: 0x060043A9 RID: 17321 RVA: 0x00162490 File Offset: 0x00160690
	public static SpiritInstance FromHashtable(Hashtable table, SpiritInstance existingInstance = null)
	{
		int num = Dot.Integer("spiritId", table, 0);
		int level = Dot.Integer("level", table, 1);
		int xp = Dot.Integer("xp", table, 0);
		int uid = Dot.Integer("uid", table, 0);
		bool flag = Dot.Bool("missing", table, false);
		ArrayList affixIds = Dot.Array("affixIds", table, new ArrayList());
		SpiritInstance.eSpiritStatus status = Dot.Enum<SpiritInstance.eSpiritStatus>("status", table, SpiritInstance.eSpiritStatus.Active);
		if (num == 0)
		{
			return null;
		}
		SpiritInstance spiritInstance = existingInstance ?? new SpiritInstance(num, level, affixIds);
		if (spiritInstance.Model == null)
		{
			return null;
		}
		if (spiritInstance.Model.GetId() != num)
		{
			spiritInstance = new SpiritInstance(num, level, affixIds);
			UnityEngine.Debug.LogError("SpiritInstance from cache had the wrong SpiritModel");
		}
		spiritInstance.XP = xp;
		spiritInstance.UID = uid;
		spiritInstance.Status = status;
		spiritInstance.Level = level;
		bool flag2 = !flag && spiritInstance.Missing;
		bool flag3 = flag && !spiritInstance.Missing;
		if (flag2 || flag3)
		{
			if (global::PlayerManager.LocalPlayerController())
			{
				SpiritInventoryComponent.eSpiritState state = (!flag3) ? SpiritInventoryComponent.eSpiritState.Found : SpiritInventoryComponent.eSpiritState.Missing;
				global::PlayerManager.LocalPlayerController().SpiritInventory.AddToStateList(state, spiritInstance);
			}
			else
			{
				UnityEngine.Debug.LogWarning("Unable to add state update to SpiritInventory because no LocalPlayerController is available!");
			}
		}
		spiritInstance.Missing = flag;
		return spiritInstance;
	}

	// Token: 0x060043AA RID: 17322 RVA: 0x001625FC File Offset: 0x001607FC
	public void Serialize(EB.BitStream bs)
	{
		bs.Serialize(ref this._spiritId);
		bs.Serialize(ref this._level);
		bs.Serialize(ref this._xp);
		bs.Serialize(ref this._uid);
		bs.Serialize(ref this._missing);
		if (bs.isReading)
		{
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
			int count = this._affixIds.Count;
			bs.Serialize(ref count);
			for (int j = 0; j < count; j++)
			{
				int num2 = this._affixIds[j];
				bs.Serialize(ref num2);
			}
		}
	}

	// Token: 0x060043AB RID: 17323 RVA: 0x001626C8 File Offset: 0x001608C8
	private void CheckUID()
	{
		if (this._uid == 0)
		{
			this._uid = SecureCharacterRecordEntry.GetNextUID();
		}
	}

	// Token: 0x060043AC RID: 17324 RVA: 0x001626E0 File Offset: 0x001608E0
	public override bool IsEqual(GearInstance other)
	{
		if (other == null || !(other is SpiritInstance))
		{
			return false;
		}
		SpiritInstance spiritInstance = other as SpiritInstance;
		return this._uid == spiritInstance._uid;
	}

	// Token: 0x060043AD RID: 17325 RVA: 0x00162718 File Offset: 0x00160918
	public float GetAbilityPowerRating()
	{
		List<StatModifier> modifiers = this.GetModifiers();
		float num = 0f;
		if (modifiers != null)
		{
			for (int i = 0; i < modifiers.Count; i++)
			{
				if (modifiers[i].AffectedStat == eStatType.AbilityPowerRating)
				{
					num += modifiers[i].Value;
				}
			}
		}
		return num;
	}

	// Token: 0x060043AE RID: 17326 RVA: 0x00162774 File Offset: 0x00160974
	public FusionMission GetCurrentMission()
	{
		if (this.Status == SpiritInstance.eSpiritStatus.InMission)
		{
			FusionMissionsManager manager = Hub.Instance.GetManager<FusionMissionsManager>();
			if (manager != null)
			{
				return manager.GetMissionForSpirit(this);
			}
		}
		return null;
	}

	// Token: 0x060043AF RID: 17327 RVA: 0x001627A8 File Offset: 0x001609A8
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
		dictionary4.Add("Level", (float)this.Level);
		dictionary4.Add("Rarity", (float)this.Model.rarity);
		SpiritAffixCatalog instance = SpiritAffixCatalog.Instance;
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

	// Token: 0x040049C9 RID: 18889
	private List<string> _affixDescriptions;

	// Token: 0x040049CA RID: 18890
	private SpiritModel _model;

	// Token: 0x040049CB RID: 18891
	private int _spiritId;

	// Token: 0x040049CC RID: 18892
	private List<int> _affixIds;

	// Token: 0x040049CD RID: 18893
	private int _xp;

	// Token: 0x040049CE RID: 18894
	private int _level;

	// Token: 0x040049CF RID: 18895
	private SpiritInstance.eSpiritStatus _status;

	// Token: 0x040049D0 RID: 18896
	private bool _missing;

	// Token: 0x040049D1 RID: 18897
	private int _uid;

	// Token: 0x040049D2 RID: 18898
	private List<StatModifier> _mods;

	// Token: 0x020008D8 RID: 2264
	public enum eSpiritStatus
	{
		// Token: 0x040049D4 RID: 18900
		Active,
		// Token: 0x040049D5 RID: 18901
		InMission
	}
}
