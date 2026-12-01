using System;
using System.Collections.Generic;

// Token: 0x02000208 RID: 520
public class ArmoryMetaSetModel : BaseDataModel, IDisplayableArmoryItem
{
	// Token: 0x060011F7 RID: 4599 RVA: 0x0008B030 File Offset: 0x00089230
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x0008B038 File Offset: 0x00089238
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x060011F9 RID: 4601 RVA: 0x0008B058 File Offset: 0x00089258
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x0008B060 File Offset: 0x00089260
	public override void SetId(int id)
	{
		this.id = id;
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x060011FB RID: 4603 RVA: 0x0008B06C File Offset: 0x0008926C
	public string DisplayName
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x060011FC RID: 4604 RVA: 0x0008B074 File Offset: 0x00089274
	public string LocationDescription
	{
		get
		{
			return (this.sets != null && this.sets.Count != 0 && !(this.sets[0] == null)) ? this.sets[0].LocationDescription : string.Empty;
		}
	}

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x060011FD RID: 4605 RVA: 0x0008B0D0 File Offset: 0x000892D0
	public string Location
	{
		get
		{
			return (this.sets != null && this.sets.Count != 0 && !(this.sets[0] == null)) ? this.sets[0].location : string.Empty;
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x060011FE RID: 4606 RVA: 0x0008B12C File Offset: 0x0008932C
	public int Rarity
	{
		get
		{
			return (this.sets != null && this.sets.Count != 0 && !(this.sets[0] == null)) ? this.sets[0].Rarity : 0;
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x060011FF RID: 4607 RVA: 0x0008B184 File Offset: 0x00089384
	public List<int> Rarities
	{
		get
		{
			return (this.sets != null && this.sets.Count != 0 && !(this.sets[0] == null)) ? this.sets[0].Rarities : new List<int>();
		}
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x06001200 RID: 4608 RVA: 0x0008B1E0 File Offset: 0x000893E0
	public int Tier
	{
		get
		{
			return (this.tierOverride <= 0) ? ((this.sets != null && this.sets.Count != 0 && !(this.sets[0] == null)) ? this.sets[0].Tier : 1) : this.tierOverride;
		}
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06001201 RID: 4609 RVA: 0x0008B250 File Offset: 0x00089450
	public bool IsVanitySet
	{
		get
		{
			return this.isLegendary || (this.sets != null && this.sets.Count != 0 && !(this.sets[0] == null) && this.sets[0].IsVanitySet);
		}
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06001202 RID: 4610 RVA: 0x0008B2B4 File Offset: 0x000894B4
	public bool Completed
	{
		get
		{
			if (this.sets != null)
			{
				for (int i = 0; i < this.sets.Count; i++)
				{
					if (this.sets[i] != null && !this.sets[i].Completed)
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06001203 RID: 4611 RVA: 0x0008B318 File Offset: 0x00089518
	public bool Seen
	{
		get
		{
			if (this.sets != null)
			{
				for (int i = 0; i < this.sets.Count; i++)
				{
					if (this.sets[i] != null && this.sets[i].Seen)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06001204 RID: 4612 RVA: 0x0008B37C File Offset: 0x0008957C
	public ArmorySetModel.eArmorySetType Type
	{
		get
		{
			return (this.sets != null && this.sets.Count != 0 && !(this.sets[0] == null)) ? this.sets[0].Type : ArmorySetModel.eArmorySetType.Invalid;
		}
	}

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06001205 RID: 4613 RVA: 0x0008B3D4 File Offset: 0x000895D4
	public List<ICompletableGear> Items
	{
		get
		{
			List<ICompletableGear> list = new List<ICompletableGear>();
			if (this.sets != null)
			{
				for (int i = 0; i < this.sets.Count; i++)
				{
					if (this.sets[i] != null)
					{
						list.AddRange(this.sets[i].Items);
					}
				}
			}
			return list;
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06001206 RID: 4614 RVA: 0x0008B440 File Offset: 0x00089640
	public ArmoryMetaSetModel MetaSet
	{
		get
		{
			return this;
		}
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x0008B444 File Offset: 0x00089644
	public int GetMaxRarity()
	{
		int maxRarity = 0;
		if (this.sets != null)
		{
			this.sets.ForEach(delegate(ArmorySetModel m)
			{
				if (m != null && m.Rarity > maxRarity)
				{
					maxRarity = m.Rarity;
				}
			});
		}
		return maxRarity;
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x0008B488 File Offset: 0x00089688
	public bool IsSlotDiscovered(int slot)
	{
		if (this.Type != ArmorySetModel.eArmorySetType.Armor && this.Type != ArmorySetModel.eArmorySetType.Ability)
		{
			return this.sets[slot].IsSlotDiscovered(0);
		}
		throw new InvalidOperationException("Cannot call IsSlotDiscovered on Armor-type metasets.");
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x0008B4CC File Offset: 0x000896CC
	public bool IsSlotCompleted(int slot)
	{
		if (this.Type != ArmorySetModel.eArmorySetType.Armor && this.Type != ArmorySetModel.eArmorySetType.Ability)
		{
			return this.sets[slot].IsSlotCompleted(0);
		}
		throw new InvalidOperationException("Cannot call IsSlotDiscovered on Armor-type metasets.");
	}

	// Token: 0x04000E0F RID: 3599
	public int id;

	// Token: 0x04000E10 RID: 3600
	[Parameter("Internal Name", "Basic")]
	public string internalName = "New Armory Meta Set";

	// Token: 0x04000E11 RID: 3601
	[Localized(true)]
	[Parameter("Display Name", "Basic")]
	public string displayName;

	// Token: 0x04000E12 RID: 3602
	[Parameter("Override tier", "Basic")]
	public int tierOverride;

	// Token: 0x04000E13 RID: 3603
	[Parameter("Legendary", "Basic")]
	public bool isLegendary;

	// Token: 0x04000E14 RID: 3604
	public List<ArmorySetModel> sets = new List<ArmorySetModel>();
}
