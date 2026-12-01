using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200020C RID: 524
public class ArmorySetModel : BaseDataModel, IDisplayableArmoryItem
{
	// Token: 0x0600121C RID: 4636 RVA: 0x0008B574 File Offset: 0x00089774
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x0008B57C File Offset: 0x0008977C
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x0008B59C File Offset: 0x0008979C
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x0008B5A4 File Offset: 0x000897A4
	public override void SetId(int id)
	{
		this.id = id;
	}

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x06001220 RID: 4640 RVA: 0x0008B5B0 File Offset: 0x000897B0
	public string DisplayName
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06001221 RID: 4641 RVA: 0x0008B5B8 File Offset: 0x000897B8
	public string LocationDescription
	{
		get
		{
			return this.locationDescription;
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06001222 RID: 4642 RVA: 0x0008B5C0 File Offset: 0x000897C0
	public int Rarity
	{
		get
		{
			return (this.models != null && this.models.Count != 0) ? GearUtils.GetUniformRarity(this.models[0]) : -1;
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x06001223 RID: 4643 RVA: 0x0008B600 File Offset: 0x00089800
	public List<int> Rarities
	{
		get
		{
			List<int> list = new List<int>();
			for (int i = 0; i < this.models.Count; i++)
			{
				int uniformRarity = GearUtils.GetUniformRarity(this.models[i]);
				if (!list.Contains(uniformRarity))
				{
					list.Add(uniformRarity);
				}
			}
			return list;
		}
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x06001224 RID: 4644 RVA: 0x0008B658 File Offset: 0x00089858
	public int Tier
	{
		get
		{
			return (this.models != null && this.models.Count != 0) ? GearUtils.GetTier(this.models[0]) : 1;
		}
	}

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x06001225 RID: 4645 RVA: 0x0008B698 File Offset: 0x00089898
	public bool IsVanitySet
	{
		get
		{
			return this.isLegendary;
		}
	}

	// Token: 0x1700029B RID: 667
	// (get) Token: 0x06001226 RID: 4646 RVA: 0x0008B6A0 File Offset: 0x000898A0
	public bool Completed
	{
		get
		{
			return CharacterManager.Instance.CurrentCharacter.ArmoryRecord.IsSetCompleted(this);
		}
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x06001227 RID: 4647 RVA: 0x0008B6B8 File Offset: 0x000898B8
	public bool Seen
	{
		get
		{
			switch (this.type)
			{
			case ArmorySetModel.eArmorySetType.Armor:
				return this.IsSlotDiscovered(eItemSlot.Chest) || this.IsSlotDiscovered(eItemSlot.Glove) || this.IsSlotDiscovered(eItemSlot.Leg) || this.IsSlotDiscovered(eItemSlot.Helm) || this.IsSlotDiscovered(eItemSlot.Utility);
			case ArmorySetModel.eArmorySetType.Weapon:
				return this.IsSlotDiscovered(eItemSlot.Weapon);
			case ArmorySetModel.eArmorySetType.Crew:
				return this.IsSlotDiscovered(eItemSlot.Invalid);
			case ArmorySetModel.eArmorySetType.Ability:
				for (int i = 0; i < this.models.Count; i++)
				{
					if (this.IsSlotDiscovered(i))
					{
						return true;
					}
				}
				return false;
			default:
				return false;
			}
		}
	}

	// Token: 0x1700029D RID: 669
	// (get) Token: 0x06001228 RID: 4648 RVA: 0x0008B760 File Offset: 0x00089960
	public ArmorySetModel.eArmorySetType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06001229 RID: 4649 RVA: 0x0008B768 File Offset: 0x00089968
	public List<ICompletableGear> Items
	{
		get
		{
			List<ICompletableGear> list = new List<ICompletableGear>();
			if (this.Type == ArmorySetModel.eArmorySetType.Armor)
			{
				list.Add(this.GetCompletableItemForSlot(eItemSlot.Chest));
				list.Add(this.GetCompletableItemForSlot(eItemSlot.Leg));
				list.Add(this.GetCompletableItemForSlot(eItemSlot.Glove));
				list.Add(this.GetCompletableItemForSlot(eItemSlot.Helm));
				list.Add(this.GetCompletableItemForSlot(eItemSlot.Utility));
			}
			else if (this.Type == ArmorySetModel.eArmorySetType.Weapon)
			{
				list.Add(this.GetCompletableItemForSlot(eItemSlot.Weapon));
			}
			else if (this.Type == ArmorySetModel.eArmorySetType.Crew)
			{
				list.Add(this.GetCompletableItemForSlot(eItemSlot.Invalid));
			}
			else if (this.Type == ArmorySetModel.eArmorySetType.Ability)
			{
				for (int i = 0; i < this.models.Count; i++)
				{
					list.Add(this.GetCompletableItemForSlot(i));
				}
			}
			return list;
		}
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x0008B840 File Offset: 0x00089A40
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		Hashtable hashtable = new Hashtable();
		if (this.type == ArmorySetModel.eArmorySetType.Armor)
		{
			this.AddModelsForSlot(eItemSlot.Chest, hashtable);
			this.AddModelsForSlot(eItemSlot.Leg, hashtable);
			this.AddModelsForSlot(eItemSlot.Glove, hashtable);
			this.AddModelsForSlot(eItemSlot.Helm, hashtable);
			this.AddModelsForSlot(eItemSlot.Utility, hashtable);
		}
		else if (this.type == ArmorySetModel.eArmorySetType.Weapon)
		{
			this.AddModelsForSlot(eItemSlot.Weapon, hashtable);
		}
		else if (this.type == ArmorySetModel.eArmorySetType.Crew)
		{
			ArrayList toAdd = new ArrayList();
			this.models.ForEach(delegate(GearModel m)
			{
				toAdd.Add(m.GetId());
			});
			hashtable.Add("0", toAdd);
		}
		else if (this.type == ArmorySetModel.eArmorySetType.Ability)
		{
			for (int i = 0; i < this.models.Count; i++)
			{
				hashtable.Add(i.ToString(), new ArrayList
				{
					this.models[i].GetId()
				});
			}
		}
		serverData["models"] = hashtable;
		ArrayList arrayList = new ArrayList();
		if (this.appearance != null)
		{
			for (int j = 0; j < this.appearance.Count; j++)
			{
				if (this.appearance[j] != null)
				{
					arrayList.Add(this.appearance[j].GetId());
				}
			}
		}
		serverData["appearance"] = arrayList;
		ArrayList arrayList2 = new ArrayList();
		if (this.sets != null)
		{
			for (int k = 0; k < this.sets.Count; k++)
			{
				if (this.sets[k] != null)
				{
					arrayList2.Add(this.sets[k].GetId());
				}
			}
		}
		serverData["sisterSets"] = arrayList2;
		return serverData;
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x0008BA4C File Offset: 0x00089C4C
	public GearModel GetMainItem()
	{
		for (int i = 0; i < this.models.Count; i++)
		{
			if (!(this.models[i] == null))
			{
				return this.models[i];
			}
		}
		return null;
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x0008BAA0 File Offset: 0x00089CA0
	public GearModel GetMainItemForRarity(int rarity)
	{
		for (int i = 0; i < this.models.Count; i++)
		{
			if (!(this.models[i] == null))
			{
				if (rarity == GearUtils.GetUniformRarity(this.models[i]))
				{
					return this.models[i];
				}
			}
		}
		return null;
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x0008BB0C File Offset: 0x00089D0C
	public GearModel GetMainItemForSlot(eItemSlot slot)
	{
		return this.GetMainItemForSlot((int)slot);
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x0008BB18 File Offset: 0x00089D18
	public GearModel GetMainItemForSlot(int slot)
	{
		if (this.Type == ArmorySetModel.eArmorySetType.Ability && slot < this.models.Count)
		{
			return this.models[slot];
		}
		for (int i = 0; i < this.models.Count; i++)
		{
			if (!(this.models[i] == null))
			{
				if (this.Type != ArmorySetModel.eArmorySetType.Armor || ((ItemModel)this.models[i]).slot == (eItemSlot)slot)
				{
					return this.models[i];
				}
			}
		}
		return null;
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x0008BBC4 File Offset: 0x00089DC4
	public void AddModelsForSlot(eItemSlot slot, Hashtable data)
	{
		this.AddModelsForSlot((int)slot, data);
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x0008BBD0 File Offset: 0x00089DD0
	public void AddModelsForSlot(int slot, Hashtable data)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < this.models.Count; i++)
		{
			if (this.models[i] != null && GearUtils.GetSlot(this.models[i]) == slot)
			{
				arrayList.Add(this.models[i].GetId());
			}
		}
		if (arrayList.Count > 0)
		{
			data.Add(slot, arrayList);
		}
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x0008BC64 File Offset: 0x00089E64
	public bool IsSlotValid(int slot)
	{
		switch (this.Type)
		{
		case ArmorySetModel.eArmorySetType.Armor:
			return slot == 0 || slot == 2 || slot == 3 || slot == 1 || slot == 6;
		case ArmorySetModel.eArmorySetType.Weapon:
			return slot == 5;
		case ArmorySetModel.eArmorySetType.Ability:
			return slot < this.models.Count;
		}
		return true;
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x0008BCCC File Offset: 0x00089ECC
	public bool IsSlotDiscovered(int slot = 0)
	{
		return CharacterManager.Instance.CurrentCharacter.ArmoryRecord.IsSlotDiscovered(this, slot);
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x0008BCF0 File Offset: 0x00089EF0
	public bool IsSlotCompleted(int slot = 0)
	{
		return CharacterManager.Instance.CurrentCharacter.ArmoryRecord.IsSlotCompleted(this, slot);
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x0008BD14 File Offset: 0x00089F14
	private bool IsSlotDiscovered(eItemSlot slot)
	{
		return this.IsSlotDiscovered((int)slot);
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x0008BD20 File Offset: 0x00089F20
	private bool IsSlotCompleted(eItemSlot slot)
	{
		return this.IsSlotCompleted((int)slot);
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x0008BD2C File Offset: 0x00089F2C
	private ICompletableGear GetCompletableItemForSlot(eItemSlot slot)
	{
		return this.GetCompletableItemForSlot((int)slot);
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x0008BD38 File Offset: 0x00089F38
	private ICompletableGear GetCompletableItemForSlot(int slot)
	{
		GearModel mainItemForSlot = this.GetMainItemForSlot(slot);
		if (this.IsSlotCompleted(slot))
		{
			return GearUtils.MakeMaxLevelInstance(mainItemForSlot);
		}
		GearInstance gearInstance = null;
		if (this.Type == ArmorySetModel.eArmorySetType.Ability)
		{
			gearInstance = GearUtils.GetMaxLevelOwnedGear(this.models[slot]);
		}
		else
		{
			int num = 0;
			int num2 = -1;
			for (int i = 0; i < this.models.Count; i++)
			{
				if (this.models[i] != null && (slot == -1 || (this.models[i] as ItemModel).slot == (eItemSlot)slot))
				{
					GearInstance maxLevelOwnedGear = GearUtils.GetMaxLevelOwnedGear(this.models[i]);
					if (maxLevelOwnedGear != null)
					{
						int level = GearUtils.GetLevel(maxLevelOwnedGear);
						int rarity = GearUtils.GetRarity(this.models[i]);
						if (level > num || (level == num && rarity > num2))
						{
							num2 = rarity;
							num = level;
							gearInstance = maxLevelOwnedGear;
						}
					}
				}
			}
		}
		return gearInstance ?? mainItemForSlot;
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06001238 RID: 4664 RVA: 0x0008BE48 File Offset: 0x0008A048
	public ArmoryMetaSetModel MetaSet
	{
		get
		{
			ArmoryMetaSetModel result;
			if (this.metaSets != null)
			{
				result = this.metaSets.Find((ArmoryMetaSetModel m) => m != null);
			}
			else
			{
				result = null;
			}
			return result;
		}
	}

	// Token: 0x04000E16 RID: 3606
	[ServerData]
	public int id;

	// Token: 0x04000E17 RID: 3607
	[Parameter("Internal Name", "Basic")]
	[ServerData]
	public string internalName = "New Armory Set";

	// Token: 0x04000E18 RID: 3608
	[Localized(true)]
	[Parameter("Display Name", "Basic")]
	public string displayName;

	// Token: 0x04000E19 RID: 3609
	[Parameter("Type", "Basic")]
	[ServerData]
	public ArmorySetModel.eArmorySetType type;

	// Token: 0x04000E1A RID: 3610
	[Parameter("Location Description", "Basic")]
	[Localized(true)]
	public string locationDescription;

	// Token: 0x04000E1B RID: 3611
	[Parameter("Location Short", "Basic")]
	[Localized(true)]
	public string location;

	// Token: 0x04000E1C RID: 3612
	public List<GearModel> models = new List<GearModel>();

	// Token: 0x04000E1D RID: 3613
	[Parameter("Is Vanity Set", "Vanity")]
	[ServerData]
	public bool isLegendary;

	// Token: 0x04000E1E RID: 3614
	[Parameter("Appearance Items", "Vanity")]
	public List<ItemModel> appearance;

	// Token: 0x04000E1F RID: 3615
	[Parameter("Completion Contingency", "Misc")]
	public List<ArmorySetModel> sets;

	// Token: 0x04000E20 RID: 3616
	public List<ArmoryMetaSetModel> metaSets = new List<ArmoryMetaSetModel>();

	// Token: 0x0200020D RID: 525
	public enum eArmorySetType
	{
		// Token: 0x04000E23 RID: 3619
		Invalid = -1,
		// Token: 0x04000E24 RID: 3620
		Armor,
		// Token: 0x04000E25 RID: 3621
		Weapon,
		// Token: 0x04000E26 RID: 3622
		Crew,
		// Token: 0x04000E27 RID: 3623
		Ability,
		// Token: 0x04000E28 RID: 3624
		Count
	}
}
