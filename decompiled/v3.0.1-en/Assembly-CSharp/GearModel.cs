using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200057A RID: 1402
public abstract class GearModel : BaseDataModel, ICompletableGear
{
	// Token: 0x1700064D RID: 1613
	// (get) Token: 0x06002D49 RID: 11593
	public abstract string TexturePath { get; }

	// Token: 0x1700064E RID: 1614
	// (get) Token: 0x06002D4A RID: 11594
	public abstract string DefaultSpriteName { get; }

	// Token: 0x1700064F RID: 1615
	// (get) Token: 0x06002D4B RID: 11595
	public abstract string DisplayName { get; }

	// Token: 0x17000650 RID: 1616
	// (get) Token: 0x06002D4C RID: 11596
	public abstract eGearType GearType { get; }

	// Token: 0x17000651 RID: 1617
	// (get) Token: 0x06002D4D RID: 11597 RVA: 0x00106E98 File Offset: 0x00105098
	public GearModel CompletableModel
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000652 RID: 1618
	// (get) Token: 0x06002D4E RID: 11598 RVA: 0x00106E9C File Offset: 0x0010509C
	public virtual bool Sellable
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000653 RID: 1619
	// (get) Token: 0x06002D4F RID: 11599 RVA: 0x00106EA0 File Offset: 0x001050A0
	public virtual bool Salvageable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000654 RID: 1620
	// (get) Token: 0x06002D50 RID: 11600 RVA: 0x00106EA4 File Offset: 0x001050A4
	public virtual bool HasEvolution
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002D51 RID: 11601 RVA: 0x00106EA8 File Offset: 0x001050A8
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		ArrayList arrayList = new ArrayList();
		if (this.sets != null)
		{
			for (int i = 0; i < this.sets.Count; i++)
			{
				if (this.sets[i] != null)
				{
					arrayList.Add(this.sets[i].GetId());
				}
			}
		}
		serverData["sets"] = arrayList;
		return serverData;
	}

	// Token: 0x17000655 RID: 1621
	// (get) Token: 0x06002D52 RID: 11602 RVA: 0x00106F2C File Offset: 0x0010512C
	public ArmorySetModel MainSet
	{
		get
		{
			ArmorySetModel result = null;
			if (this.sets != null && this.sets.Count > 0)
			{
				result = this.sets[0];
				if (this is AbilityModel)
				{
					return result;
				}
				for (int i = 0; i < this.sets.Count; i++)
				{
					if (this.sets[i] != null && this.sets[i].GetMainItemForSlot((!(this is ItemModel)) ? eItemSlot.Invalid : ((ItemModel)this).slot) == this)
					{
						result = this.sets[i];
						break;
					}
				}
			}
			return result;
		}
	}

	// Token: 0x17000656 RID: 1622
	// (get) Token: 0x06002D53 RID: 11603 RVA: 0x00106FF0 File Offset: 0x001051F0
	public bool Completed
	{
		get
		{
			int slot = (int)((!(this is ItemModel)) ? eItemSlot.Chest : ((ItemModel)this).slot);
			for (int i = 0; i < this.sets.Count; i++)
			{
				if (this.sets[i] != null && this.sets[i].IsSlotCompleted(slot))
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x17000657 RID: 1623
	// (get) Token: 0x06002D54 RID: 11604 RVA: 0x00107068 File Offset: 0x00105268
	public bool ThisEvoAndHigherCompleted
	{
		get
		{
			GearModel gearModel = this;
			while (gearModel != null)
			{
				if (!gearModel.Completed)
				{
					return false;
				}
				gearModel = GearUtils.GetNextEvo(gearModel);
			}
			return true;
		}
	}

	// Token: 0x06002D55 RID: 11605 RVA: 0x001070A0 File Offset: 0x001052A0
	public virtual bool MatchesFilter(uint filter)
	{
		return ((filter & 2147483648U) == 0U || this.Sellable) && ((filter & 536870912U) == 0U || this.Completed) && ((filter & 532676608U) == 0U || ((filter & 268435456U) != 0U && GearUtils.GetUniformRarity(this) == 0) || ((filter & 134217728U) != 0U && GearUtils.GetUniformRarity(this) == 1) || ((filter & 67108864U) != 0U && GearUtils.GetUniformRarity(this) == 2) || ((filter & 33554432U) != 0U && GearUtils.GetUniformRarity(this) == 3) || ((filter & 16777216U) != 0U && GearUtils.GetUniformRarity(this) == 4) || ((filter & 8388608U) != 0U && GearUtils.GetUniformRarity(this) == 5) || ((filter & 4194304U) != 0U && GearUtils.GetUniformRarity(this) == 6));
	}

	// Token: 0x04003607 RID: 13831
	public List<ArmorySetModel> sets = new List<ArmorySetModel>();
}
