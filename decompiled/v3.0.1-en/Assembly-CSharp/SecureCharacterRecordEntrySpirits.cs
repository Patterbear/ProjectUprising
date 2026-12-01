using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000603 RID: 1539
public class SecureCharacterRecordEntrySpirits : SecureCharacterRecordEntry
{
	// Token: 0x06003138 RID: 12600 RVA: 0x00119FFC File Offset: 0x001181FC
	public SecureCharacterRecordEntrySpirits(CharacterRecord record) : base(record)
	{
	}

	// Token: 0x14000088 RID: 136
	// (add) Token: 0x0600313A RID: 12602 RVA: 0x0011A054 File Offset: 0x00118254
	// (remove) Token: 0x0600313B RID: 12603 RVA: 0x0011A070 File Offset: 0x00118270
	public event System.Action LoadEvent;

	// Token: 0x14000089 RID: 137
	// (add) Token: 0x0600313C RID: 12604 RVA: 0x0011A08C File Offset: 0x0011828C
	// (remove) Token: 0x0600313D RID: 12605 RVA: 0x0011A0A8 File Offset: 0x001182A8
	public event SecureCharacterRecordEntrySpirits.RecordChangeEventHandler onNewSpiritsChange;

	// Token: 0x1400008A RID: 138
	// (add) Token: 0x0600313E RID: 12606 RVA: 0x0011A0C4 File Offset: 0x001182C4
	// (remove) Token: 0x0600313F RID: 12607 RVA: 0x0011A0E0 File Offset: 0x001182E0
	public event SecureCharacterRecordEntrySpirits.RecordChangeEventHandler onMaxSpiritsChange;

	// Token: 0x17000716 RID: 1814
	// (get) Token: 0x06003140 RID: 12608 RVA: 0x0011A0FC File Offset: 0x001182FC
	// (set) Token: 0x06003141 RID: 12609 RVA: 0x0011A104 File Offset: 0x00118304
	public int maxSpirits
	{
		get
		{
			return this._maxSpirits;
		}
		set
		{
			if (this._maxSpirits != value)
			{
				this._maxSpirits = value;
				if (this.onMaxSpiritsChange != null)
				{
					this.onMaxSpiritsChange(this);
				}
			}
		}
	}

	// Token: 0x06003142 RID: 12610 RVA: 0x0011A13C File Offset: 0x0011833C
	public void SetCurrentSpiritSet(int setIndex)
	{
		setIndex = Mathf.Clamp(setIndex, 0, this.spiritSets.Length - 1);
		if (setIndex != this.currentSpiritSet)
		{
			this.currentSpiritSet = setIndex;
			base.IsDirty = true;
		}
	}

	// Token: 0x06003143 RID: 12611 RVA: 0x0011A16C File Offset: 0x0011836C
	public SpiritSet GetSpiritSet(int index)
	{
		return new SpiritSet(this.spiritSets[index]);
	}

	// Token: 0x06003144 RID: 12612 RVA: 0x0011A17C File Offset: 0x0011837C
	public SpiritInstance[] GetActiveSpirits(int setIndex = -1)
	{
		SpiritInstance[] array = new SpiritInstance[SecureCharacterRecordEntrySpirits.NumSpiritSlots];
		SpiritSet spiritSet = this.GetSpiritSet((setIndex < 0) ? this.currentSpiritSet : setIndex);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = spiritSet.GetSpirit(i);
		}
		return array;
	}

	// Token: 0x06003145 RID: 12613 RVA: 0x0011A1D0 File Offset: 0x001183D0
	public void UpdateSpiritSet(int index, SpiritSet set)
	{
		this.spiritSets[index] = new SpiritSet(set);
		base.IsDirty = true;
	}

	// Token: 0x06003146 RID: 12614 RVA: 0x0011A1E8 File Offset: 0x001183E8
	public override void Initialize()
	{
		this.spirits = new List<SpiritInstance>();
		this.spiritIdsSeen = new HashSet<int>();
		this.spiritSets = new SpiritSet[this.NumSpiritSets];
		for (int i = 0; i < this.NumSpiritSets; i++)
		{
			this.spiritSets[i] = new SpiritSet(SecureCharacterRecordEntrySpirits.NumSpiritSlots);
		}
		this.newSpiritUIDs = new HashSet<int>();
	}

	// Token: 0x06003147 RID: 12615 RVA: 0x0011A250 File Offset: 0x00118450
	public override void PrepareData()
	{
	}

	// Token: 0x06003148 RID: 12616 RVA: 0x0011A254 File Offset: 0x00118454
	public override void SaveUniqueData(Hashtable record)
	{
		ArrayList arrayList = new ArrayList();
		foreach (SpiritInstance spiritInstance in this.spirits)
		{
			arrayList.Add(spiritInstance.ToHashtable());
		}
		record["spirits"] = arrayList;
		ArrayList arrayList2 = new ArrayList();
		for (int i = 0; i < this.NumSpiritSets; i++)
		{
			ArrayList arrayList3 = new ArrayList();
			foreach (SpiritInstance spiritInstance2 in this.spiritSets[i])
			{
				if (spiritInstance2 == null)
				{
					arrayList3.Add(0);
				}
				else
				{
					arrayList3.Add(spiritInstance2.UID);
				}
			}
			arrayList2.Add(arrayList3);
		}
		record["sets"] = arrayList2;
		ArrayList arrayList4 = new ArrayList();
		foreach (int num in this.spiritIdsSeen)
		{
			arrayList4.Add(num);
		}
		record["spiritsSeen"] = arrayList4;
		ArrayList arrayList5 = new ArrayList();
		foreach (int num2 in this.newSpiritUIDs)
		{
			arrayList5.Add(num2);
		}
		record["newSpirits"] = arrayList5;
	}

	// Token: 0x06003149 RID: 12617 RVA: 0x0011A47C File Offset: 0x0011867C
	public override void LoadUniqueData(Hashtable record)
	{
		this.spirits = new List<SpiritInstance>();
		ArrayList arrayList = Dot.Array("spirits", record, new ArrayList());
		for (int i = 0; i < arrayList.Count; i++)
		{
			Hashtable obj = arrayList[i] as Hashtable;
			int uid = Dot.Integer("uid", obj, 0);
			SpiritInstance spiritInstance = SpiritInstance.FromHashtable(arrayList[i] as Hashtable, this.GetInstanceFromCache(uid));
			if (spiritInstance != null)
			{
				this.spirits.Add(spiritInstance);
				this.CacheInstance(spiritInstance);
			}
		}
		this.maxSpirits = Dot.Integer("maxSpirits", record, this._maxSpirits);
		this.spiritSets = new SpiritSet[this.NumSpiritSets];
		for (int j = 0; j < this.NumSpiritSets; j++)
		{
			this.spiritSets[j] = new SpiritSet(SecureCharacterRecordEntrySpirits.NumSpiritSlots);
		}
		ArrayList arrayList2 = Dot.Array("sets", record, new ArrayList());
		int num = 0;
		while (num < this.NumSpiritSets && num < arrayList2.Count)
		{
			ArrayList arrayList3 = (ArrayList)arrayList2[num];
			int num2 = 0;
			foreach (object value in arrayList3)
			{
				int uid2 = Convert.ToInt32(value);
				SpiritInstance spiritByUID = this.GetSpiritByUID(uid2);
				this.spiritSets[num].SetSpirit(num2, spiritByUID);
				num2++;
			}
			num++;
		}
		if (this.spiritIdsSeen == null)
		{
			this.spiritIdsSeen = new HashSet<int>();
		}
		ArrayList arrayList4 = Dot.Array("spiritsSeen", record, new ArrayList());
		foreach (object value2 in arrayList4)
		{
			int item = Convert.ToInt32(value2);
			if (!this.spiritIdsSeen.Contains(item))
			{
				this.spiritIdsSeen.Add(item);
			}
		}
		ArrayList arrayList5 = Dot.Array("newSpirits", record, new ArrayList());
		foreach (object value3 in arrayList5)
		{
			int item2 = Convert.ToInt32(value3);
			this.newSpiritUIDs.Add(item2);
		}
		if (this.LoadEvent != null)
		{
			this.LoadEvent();
		}
	}

	// Token: 0x0600314A RID: 12618 RVA: 0x0011A774 File Offset: 0x00118974
	public override void Update(System.Action<eResponseCode> callback = null, bool alwaysUpdate = false)
	{
		base.Update(callback, false);
		if (alwaysUpdate || base.IsDirty)
		{
			Hashtable recordHashtable = CharacterRecord.GetRecordHashtable(this);
			this._api.Update(this._characterRecord.Id, recordHashtable, delegate(eResponseCode response, Hashtable data)
			{
				if (callback != null)
				{
					callback(response);
				}
			}, false);
		}
	}

	// Token: 0x0600314B RID: 12619 RVA: 0x0011A7D8 File Offset: 0x001189D8
	public void ForceUpdate(System.Action<eResponseCode> onAnswer = null)
	{
		if (onAnswer == null)
		{
			this._api.Update(this._characterRecord.Id, CharacterRecord.GetRecordHashtable(this), null, true);
		}
		else
		{
			this._api.Update(this._characterRecord.Id, CharacterRecord.GetRecordHashtable(this), delegate(eResponseCode response, Hashtable data)
			{
				onAnswer(response);
			}, true);
		}
	}

	// Token: 0x0600314C RID: 12620 RVA: 0x0011A84C File Offset: 0x00118A4C
	public override void Load(Hashtable record)
	{
		base.Load(record);
		CharacterRecord.ReadFromHashtable(this, record);
		base.IsDirty = false;
		Leaderboards.ReportSpiritScore();
		Leaderboards.ReportOffenseDefensePowerAndItemScores();
	}

	// Token: 0x0600314D RID: 12621 RVA: 0x0011A870 File Offset: 0x00118A70
	public bool HasSeenSpirit(SpiritModel spiritModel)
	{
		return !(spiritModel == null) && this.spiritIdsSeen.Contains(spiritModel.GetId());
	}

	// Token: 0x0600314E RID: 12622 RVA: 0x0011A894 File Offset: 0x00118A94
	public bool MarkSpiritAsSeen(SpiritModel spiritModel)
	{
		if (spiritModel == null)
		{
			return false;
		}
		if (this.spiritIdsSeen.Add(spiritModel.GetId()))
		{
			base.IsDirty = true;
			return true;
		}
		return false;
	}

	// Token: 0x0600314F RID: 12623 RVA: 0x0011A8D0 File Offset: 0x00118AD0
	public bool IsSlotUnlocked(int slotIndex)
	{
		return this._characterRecord.GeneralRecord.level >= GlobalBalanceData.Instance.spiritSlotLevelUnlocks[slotIndex];
	}

	// Token: 0x06003150 RID: 12624 RVA: 0x0011A908 File Offset: 0x00118B08
	public SpiritInstance GetSpiritByUID(int uid)
	{
		foreach (SpiritInstance spiritInstance in this.spirits)
		{
			if (spiritInstance.UID == uid)
			{
				return spiritInstance;
			}
		}
		return null;
	}

	// Token: 0x06003151 RID: 12625 RVA: 0x0011A980 File Offset: 0x00118B80
	public List<SpiritInstance> GetSpirits(List<SpiritModel> requested, List<SpiritInstance> exclusion = null)
	{
		List<SpiritInstance> result = new List<SpiritInstance>();
		requested.ForEach(delegate(SpiritModel model)
		{
			SpiritInstance spiritInstance = this.spirits.Find((SpiritInstance instance) => instance.Model.id == model.id && (exclusion == null || !exclusion.Contains(instance)) && !result.Contains(instance));
			if (spiritInstance != null)
			{
				result.Add(spiritInstance);
			}
		});
		return result;
	}

	// Token: 0x06003152 RID: 12626 RVA: 0x0011A9C4 File Offset: 0x00118BC4
	public SpiritInstance GetSpiritMaxLevel(SpiritModel spirit)
	{
		SpiritInstance result = null;
		int num = 0;
		foreach (SpiritInstance spiritInstance in this.spirits)
		{
			if (spiritInstance.Model.GetId() == spirit.GetId() && spiritInstance.Level > num)
			{
				num = spiritInstance.Level;
				result = spiritInstance;
			}
		}
		return result;
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x0011AA54 File Offset: 0x00118C54
	public bool IsSpiritNew(SpiritInstance spirit)
	{
		return this.newSpiritUIDs.Contains(spirit.UID);
	}

	// Token: 0x06003154 RID: 12628 RVA: 0x0011AA68 File Offset: 0x00118C68
	public void MarkSpiritAsNew(int uid)
	{
		if (this.newSpiritUIDs.Add(uid) && this.onNewSpiritsChange != null)
		{
			base.IsDirty = true;
			this.onNewSpiritsChange(this);
		}
	}

	// Token: 0x06003155 RID: 12629 RVA: 0x0011AA9C File Offset: 0x00118C9C
	public void MarkSpiritAsNew(SpiritInstance spirit)
	{
		this.MarkSpiritAsNew(spirit.UID);
	}

	// Token: 0x06003156 RID: 12630 RVA: 0x0011AAAC File Offset: 0x00118CAC
	public void MarkSpiritAsNotNew(SpiritInstance spirit)
	{
		if (this.newSpiritUIDs.Remove(spirit.UID) && this.onNewSpiritsChange != null)
		{
			base.IsDirty = true;
			this.onNewSpiritsChange(this);
		}
	}

	// Token: 0x06003157 RID: 12631 RVA: 0x0011AAF0 File Offset: 0x00118CF0
	public void ClearNewSpirits()
	{
		if (this.newSpiritUIDs.Count > 0)
		{
			base.IsDirty = true;
			this.newSpiritUIDs.Clear();
			if (this.onNewSpiritsChange != null)
			{
				this.onNewSpiritsChange(this);
			}
		}
	}

	// Token: 0x06003158 RID: 12632 RVA: 0x0011AB38 File Offset: 0x00118D38
	public void Sanitize(SpiritInventoryComponent inventory)
	{
		foreach (SpiritSet spiritSet in this.spiritSets)
		{
			while (spiritSet.Cost > inventory.MaxSpiritCost)
			{
				spiritSet.RemoveFirstSpirit();
				base.IsDirty = true;
			}
		}
	}

	// Token: 0x06003159 RID: 12633 RVA: 0x0011AB88 File Offset: 0x00118D88
	private SpiritInstance GetInstanceFromCache(int uid)
	{
		if (this._instanceCache.ContainsKey(uid))
		{
			return this._instanceCache[uid];
		}
		return null;
	}

	// Token: 0x0600315A RID: 12634 RVA: 0x0011ABAC File Offset: 0x00118DAC
	private void CacheInstance(SpiritInstance spirit)
	{
		this._instanceCache[spirit.UID] = spirit;
	}

	// Token: 0x0400398A RID: 14730
	public static int NumSpiritSlots = 5;

	// Token: 0x0400398B RID: 14731
	public int NumSpiritSets = 5;

	// Token: 0x0400398C RID: 14732
	public List<SpiritInstance> spirits;

	// Token: 0x0400398D RID: 14733
	public HashSet<int> spiritIdsSeen;

	// Token: 0x0400398E RID: 14734
	public int currentSpiritSet;

	// Token: 0x0400398F RID: 14735
	private SpiritSet[] spiritSets;

	// Token: 0x04003990 RID: 14736
	private int _maxSpirits = 20;

	// Token: 0x04003991 RID: 14737
	public HashSet<int> newSpiritUIDs = new HashSet<int>();

	// Token: 0x04003992 RID: 14738
	private Dictionary<int, SpiritInstance> _instanceCache = new Dictionary<int, SpiritInstance>();

	// Token: 0x04003993 RID: 14739
	protected SpiritsAPI _api = new SpiritsAPI(Hub.Instance.ApiEndPoint);

	// Token: 0x02000B8F RID: 2959
	// (Invoke) Token: 0x06005978 RID: 22904
	public delegate void RecordChangeEventHandler(SecureCharacterRecordEntrySpirits record);
}
