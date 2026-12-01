using System;
using System.Collections.Generic;

// Token: 0x020005A3 RID: 1443
[Serializable]
public class SpiritAffixModel : BaseDataModel
{
	// Token: 0x06002E88 RID: 11912 RVA: 0x0010D204 File Offset: 0x0010B404
	public override string GetName()
	{
		return this.affixName;
	}

	// Token: 0x06002E89 RID: 11913 RVA: 0x0010D20C File Offset: 0x0010B40C
	public override void SetName(string newName)
	{
		if (this.affixName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.affixName = newName;
	}

	// Token: 0x06002E8A RID: 11914 RVA: 0x0010D22C File Offset: 0x0010B42C
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002E8B RID: 11915 RVA: 0x0010D234 File Offset: 0x0010B434
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x040036FA RID: 14074
	[ServerData]
	public string affixName = "New Affix";

	// Token: 0x040036FB RID: 14075
	[Localized(false)]
	public string affixDescription = string.Empty;

	// Token: 0x040036FC RID: 14076
	public bool shouldShowInTooltip = true;

	// Token: 0x040036FD RID: 14077
	public int id;

	// Token: 0x040036FE RID: 14078
	[ServerData]
	public int affixBudgetCost;

	// Token: 0x040036FF RID: 14079
	[ServerData]
	public float affixWeight;

	// Token: 0x04003700 RID: 14080
	[ServerData]
	public bool isUnique;

	// Token: 0x04003701 RID: 14081
	public List<LootListFilter> requirements;

	// Token: 0x04003702 RID: 14082
	public List<StatModifierModel> statModifiers;
}
