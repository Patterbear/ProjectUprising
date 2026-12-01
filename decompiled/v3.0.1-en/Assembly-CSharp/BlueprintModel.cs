using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000210 RID: 528
public class BlueprintModel : BaseDataModel
{
	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06001244 RID: 4676 RVA: 0x0008BFDC File Offset: 0x0008A1DC
	public bool Completed
	{
		get
		{
			for (int i = 0; i < this.sets.Count; i++)
			{
				if (this.sets[i] != null && this.sets[i].Completed)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06001245 RID: 4677 RVA: 0x0008C038 File Offset: 0x0008A238
	public int Rarity
	{
		get
		{
			ArmorySetModel firstNonNullArmorySet = this.GetFirstNonNullArmorySet();
			return (this.rarity < 0) ? ((!(firstNonNullArmorySet == null)) ? firstNonNullArmorySet.Rarity : 0) : (this.rarity - 1);
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06001246 RID: 4678 RVA: 0x0008C080 File Offset: 0x0008A280
	public int Tier
	{
		get
		{
			ArmorySetModel firstNonNullArmorySet = this.GetFirstNonNullArmorySet();
			return (this.tier < 0) ? ((!(firstNonNullArmorySet == null)) ? firstNonNullArmorySet.Tier : 0) : this.tier;
		}
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x0008C0C4 File Offset: 0x0008A2C4
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x0008C0CC File Offset: 0x0008A2CC
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x0008C0EC File Offset: 0x0008A2EC
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x0008C0F4 File Offset: 0x0008A2F4
	public override void SetId(int id)
	{
		this.id = id;
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x0008C100 File Offset: 0x0008A300
	public ArrayList ToArray()
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < this.sets.Count; i++)
		{
			if (this.sets[i] != null)
			{
				arrayList.Add(this.sets[i].GetId());
			}
		}
		return arrayList;
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x0008C164 File Offset: 0x0008A364
	public ArmorySetModel GetFirstNonNullArmorySet()
	{
		for (int i = 0; i < this.sets.Count; i++)
		{
			if (this.sets[i] != null)
			{
				return this.sets[i];
			}
		}
		return null;
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x0008C1B4 File Offset: 0x0008A3B4
	public bool IsCompleteWithoutSets(List<int> incompleteSets)
	{
		if (this.sets != null)
		{
			for (int i = 0; i < this.sets.Count; i++)
			{
				if (!(this.sets[i] == null) && !incompleteSets.Contains(this.sets[i].GetId()))
				{
					if (this.sets[i].Completed)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x04000E2A RID: 3626
	public int id;

	// Token: 0x04000E2B RID: 3627
	[Parameter("Internal Name", "")]
	public string internalName = "New Blueprint";

	// Token: 0x04000E2C RID: 3628
	[Localized(true)]
	[Parameter("Display Name", "")]
	public string displayName;

	// Token: 0x04000E2D RID: 3629
	[Localized(true)]
	[Parameter("Description", "")]
	public string description;

	// Token: 0x04000E2E RID: 3630
	[Parameter("Override Rarity", "")]
	public int rarity = -1;

	// Token: 0x04000E2F RID: 3631
	[Parameter("Override Tier", "")]
	public int tier = -1;

	// Token: 0x04000E30 RID: 3632
	[Parameter("Sets", "")]
	public List<ArmorySetModel> sets = new List<ArmorySetModel>();
}
