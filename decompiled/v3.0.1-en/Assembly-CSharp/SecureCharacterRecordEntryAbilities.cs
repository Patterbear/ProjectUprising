using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005F8 RID: 1528
public class SecureCharacterRecordEntryAbilities : SecureCharacterRecordEntry
{
	// Token: 0x0600309B RID: 12443 RVA: 0x00116C60 File Offset: 0x00114E60
	public SecureCharacterRecordEntryAbilities(CharacterRecord record) : base(record)
	{
	}

	// Token: 0x1400007F RID: 127
	// (add) Token: 0x0600309C RID: 12444 RVA: 0x00116C98 File Offset: 0x00114E98
	// (remove) Token: 0x0600309D RID: 12445 RVA: 0x00116CB4 File Offset: 0x00114EB4
	public event SecureCharacterRecordEntryAbilities.RecordChangeEventHandler onNewAbilitiesChange;

	// Token: 0x0600309E RID: 12446 RVA: 0x00116CD0 File Offset: 0x00114ED0
	public void EquipAbility(AbilityInstance ability)
	{
		if (ability == null)
		{
			return;
		}
		this.EquipAbility(ability.Model);
	}

	// Token: 0x0600309F RID: 12447 RVA: 0x00116CE8 File Offset: 0x00114EE8
	public void EquipAbility(AbilityModel ability)
	{
		if (ability == null)
		{
			return;
		}
		this.EquipAbility(ability.slotNumber, ability);
	}

	// Token: 0x060030A0 RID: 12448 RVA: 0x00116D04 File Offset: 0x00114F04
	public void UnequipAbility(AbilityInstance ability)
	{
		if (ability == null)
		{
			return;
		}
		this.EquipAbility(ability.Model.slotNumber, null);
	}

	// Token: 0x060030A1 RID: 12449 RVA: 0x00116D20 File Offset: 0x00114F20
	public void UnequipAbility(eSlotNumber slot)
	{
		this.EquipAbility(slot, null);
	}

	// Token: 0x060030A2 RID: 12450 RVA: 0x00116D2C File Offset: 0x00114F2C
	public void EquipAbility(eSlotNumber slot, AbilityModel model = null)
	{
		if (slot == eSlotNumber.None)
		{
			return;
		}
		int num = (!(model == null)) ? model.id : 0;
		if (num != this.selectedAbilities[(int)slot])
		{
			this.selectedAbilities[(int)slot] = num;
			this.abilitySets[this.currentAbilitySet][(int)slot] = num;
			base.IsDirty = true;
		}
	}

	// Token: 0x060030A3 RID: 12451 RVA: 0x00116D88 File Offset: 0x00114F88
	public void SetCurrentAbilitySet(int curSet)
	{
		if (this.currentAbilitySet == curSet)
		{
			return;
		}
		this.currentAbilitySet = curSet;
		for (int i = 0; i < this.abilitySets[this.currentAbilitySet].Length; i++)
		{
			this.selectedAbilities[i] = this.abilitySets[this.currentAbilitySet][i];
		}
		base.IsDirty = true;
	}

	// Token: 0x060030A4 RID: 12452 RVA: 0x00116DE8 File Offset: 0x00114FE8
	public AbilityInstance GetAbilityForModel(AbilityModel model)
	{
		return this.abilities.Find((AbilityInstance inst) => inst.GearModel == model);
	}

	// Token: 0x060030A5 RID: 12453 RVA: 0x00116E1C File Offset: 0x0011501C
	public bool IsAbilityNew(AbilityInstance ability)
	{
		return this.newAbilities.Contains(ability.AbilityId);
	}

	// Token: 0x060030A6 RID: 12454 RVA: 0x00116E30 File Offset: 0x00115030
	public int GetAbilityIdInSlot(eSlotNumber slot)
	{
		if (slot == eSlotNumber.None)
		{
			return 0;
		}
		return this.selectedAbilities[(int)slot];
	}

	// Token: 0x060030A7 RID: 12455 RVA: 0x00116E44 File Offset: 0x00115044
	public AbilityModel GetAbilityModelInSlot(eSlotNumber slot)
	{
		return AbilityCatalog.Instance.GetModel(this.GetAbilityIdInSlot(slot));
	}

	// Token: 0x060030A8 RID: 12456 RVA: 0x00116E58 File Offset: 0x00115058
	public bool IsAbilityEquipped(AbilityInstance ability)
	{
		return ability != null && this.IsAbilityEquipped(ability.Model);
	}

	// Token: 0x060030A9 RID: 12457 RVA: 0x00116E70 File Offset: 0x00115070
	public bool IsAbilityEquipped(AbilityModel ability)
	{
		return !(ability == null) && this.GetAbilityIdInSlot(ability.slotNumber) == ability.id;
	}

	// Token: 0x060030AA RID: 12458 RVA: 0x00116EA0 File Offset: 0x001150A0
	public int NumEquippedAbilities()
	{
		int num = 0;
		foreach (object obj in Enum.GetValues(typeof(eSlotNumber)))
		{
			eSlotNumber slot = (eSlotNumber)((int)obj);
			if (this.GetAbilityIdInSlot(slot) != 0)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060030AB RID: 12459 RVA: 0x00116F24 File Offset: 0x00115124
	public override void Initialize()
	{
		this.abilities = new List<AbilityInstance>();
		this.selectedAbilities = new int[this.NumAbilitySlots];
		this.newAbilities = new HashSet<int>();
		this.abilitySets = new int[this.NumAbilitySets][];
		for (int i = 0; i < this.NumAbilitySets; i++)
		{
			this.abilitySets[i] = new int[this.NumAbilitySlots];
		}
	}

	// Token: 0x060030AC RID: 12460 RVA: 0x00116F94 File Offset: 0x00115194
	public override void PrepareData()
	{
	}

	// Token: 0x060030AD RID: 12461 RVA: 0x00116F98 File Offset: 0x00115198
	public override void SaveUniqueData(Hashtable record)
	{
		Hashtable hashtable = new Hashtable();
		foreach (AbilityInstance abilityInstance in this.abilities)
		{
			if (abilityInstance != null && abilityInstance.Model != null)
			{
				hashtable.Add(abilityInstance.Model.id, 1);
			}
			else
			{
				UnityEngine.Debug.LogWarning("SaveUniquedata -- null ability found in character record!");
			}
		}
		record["unlockedAbilities"] = hashtable;
		ArrayList arrayList = new ArrayList();
		foreach (int num in this.selectedAbilities)
		{
			arrayList.Add(num);
		}
		record["selectedAbilities"] = arrayList;
		record["currentAbilitySet"] = this.currentAbilitySet;
		ArrayList arrayList2 = new ArrayList();
		for (int j = 0; j < this.abilitySets.Length; j++)
		{
			ArrayList arrayList3 = new ArrayList();
			for (int k = 0; k < this.abilitySets[j].Length; k++)
			{
				arrayList3.Add(this.abilitySets[j][k]);
			}
			arrayList2.Add(arrayList3);
		}
		record["abilitySets"] = arrayList2;
		ArrayList arrayList4 = new ArrayList();
		foreach (int num2 in this.newAbilities)
		{
			arrayList4.Add(num2);
		}
		record["newAbilities"] = arrayList4;
	}

	// Token: 0x060030AE RID: 12462 RVA: 0x00117198 File Offset: 0x00115398
	public override void LoadUniqueData(Hashtable record)
	{
		this.abilities = new List<AbilityInstance>();
		Hashtable hashtable = Dot.Object("unlockedAbilities", record, new Hashtable());
		foreach (object obj in hashtable)
		{
			int abilityId = Convert.ToInt32(((DictionaryEntry)obj).Key);
			this.abilities.Add(new AbilityInstance(abilityId));
		}
		ArrayList arrayList = Dot.Array("selectedAbilities", record, new ArrayList());
		for (int i = 0; i < arrayList.Count; i++)
		{
			this.selectedAbilities[i] = Convert.ToInt32(arrayList[i]);
		}
		this.currentAbilitySet = Dot.Integer("currentAbilitySet", record, 0);
		ArrayList arrayList2 = Dot.Array("abilitySets", record, null);
		if (arrayList2 != null)
		{
			for (int j = 0; j < arrayList2.Count; j++)
			{
				ArrayList arrayList3 = (ArrayList)arrayList2[j];
				for (int k = 0; k < arrayList3.Count; k++)
				{
					this.abilitySets[j][k] = Convert.ToInt32(arrayList3[k]);
				}
			}
		}
		else
		{
			for (int l = 0; l < this.selectedAbilities.Length; l++)
			{
				this.abilitySets[this.currentAbilitySet][l] = this.selectedAbilities[l];
			}
		}
		if (this.newAbilities != null)
		{
			this.newAbilities = new HashSet<int>();
		}
		int count = this.newAbilities.Count;
		ArrayList arrayList4 = Dot.Array("newAbilities", record, new ArrayList());
		foreach (object value in arrayList4)
		{
			int item = Convert.ToInt32(value);
			this.newAbilities.Add(item);
		}
		if (count != this.newAbilities.Count && this.onNewAbilitiesChange != null)
		{
			this.onNewAbilitiesChange(this);
		}
	}

	// Token: 0x060030AF RID: 12463 RVA: 0x0011740C File Offset: 0x0011560C
	public override void Update(System.Action<eResponseCode> callback = null, bool alwaysUpdate = false)
	{
		base.Update(callback, false);
		if (alwaysUpdate || base.IsDirty)
		{
			Hashtable recordHashtable = CharacterRecord.GetRecordHashtable(this);
			this._api.UpdateAbilities(this._characterRecord.Id, recordHashtable, delegate(eResponseCode response, Hashtable data)
			{
				if (callback != null)
				{
					callback(response);
				}
			});
		}
		else if (callback != null)
		{
			callback(eResponseCode.Success);
		}
	}

	// Token: 0x060030B0 RID: 12464 RVA: 0x0011748C File Offset: 0x0011568C
	public override void Load(Hashtable record)
	{
		base.Load(record);
		CharacterRecord.ReadFromHashtable(this, record);
		base.IsDirty = false;
		Leaderboards.ReportAbilityStats();
	}

	// Token: 0x060030B1 RID: 12465 RVA: 0x001174A8 File Offset: 0x001156A8
	public void MarkAbilityAsNew(AbilityInstance ability)
	{
		if (this.newAbilities.Add(ability.AbilityId) && this.onNewAbilitiesChange != null)
		{
			base.IsDirty = true;
			this.onNewAbilitiesChange(this);
		}
	}

	// Token: 0x060030B2 RID: 12466 RVA: 0x001174EC File Offset: 0x001156EC
	public void MarkAbilityAsNotNew(AbilityInstance ability)
	{
		if (this.newAbilities.Remove(ability.AbilityId) && this.onNewAbilitiesChange != null)
		{
			base.IsDirty = true;
			this.onNewAbilitiesChange(this);
		}
	}

	// Token: 0x060030B3 RID: 12467 RVA: 0x00117530 File Offset: 0x00115730
	public void ClearNewAbilities()
	{
		if (this.newAbilities.Count > 0)
		{
			base.IsDirty = true;
			this.newAbilities.Clear();
			if (this.onNewAbilitiesChange != null)
			{
				this.onNewAbilitiesChange(this);
			}
		}
	}

	// Token: 0x04003939 RID: 14649
	public int NumAbilitySlots = 7;

	// Token: 0x0400393A RID: 14650
	public int NumAbilitySets = 5;

	// Token: 0x0400393B RID: 14651
	public HashSet<int> newAbilities = new HashSet<int>();

	// Token: 0x0400393C RID: 14652
	public int[] selectedAbilities;

	// Token: 0x0400393D RID: 14653
	public List<AbilityInstance> abilities;

	// Token: 0x0400393E RID: 14654
	protected CharacterAPI _api = new CharacterAPI(Hub.Instance.ApiEndPoint);

	// Token: 0x0400393F RID: 14655
	public int currentAbilitySet;

	// Token: 0x04003940 RID: 14656
	public int[][] abilitySets;

	// Token: 0x02000B8C RID: 2956
	// (Invoke) Token: 0x0600596C RID: 22892
	public delegate void RecordChangeEventHandler(SecureCharacterRecordEntryAbilities record);
}
