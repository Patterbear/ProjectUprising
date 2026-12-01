using System;
using System.Collections.Generic;

// Token: 0x0200057E RID: 1406
[Serializable]
public class ItemAffixModel : BaseDataModel
{
	// Token: 0x06002D6D RID: 11629 RVA: 0x00107714 File Offset: 0x00105914
	public override string GetName()
	{
		return this.affixName;
	}

	// Token: 0x06002D6E RID: 11630 RVA: 0x0010771C File Offset: 0x0010591C
	public override void SetName(string newName)
	{
		if (this.affixName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.affixName = newName;
	}

	// Token: 0x06002D6F RID: 11631 RVA: 0x0010773C File Offset: 0x0010593C
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002D70 RID: 11632 RVA: 0x00107744 File Offset: 0x00105944
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x04003613 RID: 13843
	[ServerData]
	public string affixName = "New Affix";

	// Token: 0x04003614 RID: 13844
	[Localized(false)]
	public string affixDescription = string.Empty;

	// Token: 0x04003615 RID: 13845
	public bool shouldShowInTooltip = true;

	// Token: 0x04003616 RID: 13846
	public int id;

	// Token: 0x04003617 RID: 13847
	[ServerData]
	public int affixBudgetCost;

	// Token: 0x04003618 RID: 13848
	[ServerData]
	public float affixWeight;

	// Token: 0x04003619 RID: 13849
	[ServerData]
	public bool isUnique;

	// Token: 0x0400361A RID: 13850
	public List<LootListFilter> requirements;

	// Token: 0x0400361B RID: 13851
	public List<StatModifierModel> statModifiers;
}
