using System;

// Token: 0x02000908 RID: 2312
public class StatModifier : Stat
{
	// Token: 0x060045F5 RID: 17909 RVA: 0x00168A24 File Offset: 0x00166C24
	public StatModifier(string label = "") : base(label)
	{
	}

	// Token: 0x060045F6 RID: 17910 RVA: 0x00168A30 File Offset: 0x00166C30
	public StatModifier(float baseValue, eStatType statType, string label) : base(baseValue, statType, label)
	{
	}

	// Token: 0x060045F7 RID: 17911 RVA: 0x00168A3C File Offset: 0x00166C3C
	public StatModifier(string label, eStatType affectedStat) : base(0f, label)
	{
		this.CombinationType = StatModifier.eCombinationType.Add;
		this.AffectedStat = affectedStat;
	}

	// Token: 0x060045F8 RID: 17912 RVA: 0x00168A58 File Offset: 0x00166C58
	public StatModifier(string label, eStatType affectedStat, float value) : base(value, label)
	{
		this.CombinationType = StatModifier.eCombinationType.Add;
		this.AffectedStat = affectedStat;
	}

	// Token: 0x060045F9 RID: 17913 RVA: 0x00168A70 File Offset: 0x00166C70
	public StatModifier(string label, eStatType affectedStat, float value, StatModifier.eCombinationType combinationType) : base(value, label)
	{
		this.CombinationType = combinationType;
		this.AffectedStat = affectedStat;
	}

	// Token: 0x060045FA RID: 17914 RVA: 0x00168A8C File Offset: 0x00166C8C
	public StatModifier(string label, eStatType affectedStat, StatModifier.eCombinationType combinationType) : base(0f, label)
	{
		this.CombinationType = combinationType;
		this.AffectedStat = affectedStat;
	}

	// Token: 0x17000BA9 RID: 2985
	// (get) Token: 0x060045FB RID: 17915 RVA: 0x00168AA8 File Offset: 0x00166CA8
	// (set) Token: 0x060045FC RID: 17916 RVA: 0x00168AB0 File Offset: 0x00166CB0
	public StatModifier.eCombinationType CombinationType { get; set; }

	// Token: 0x17000BAA RID: 2986
	// (get) Token: 0x060045FD RID: 17917 RVA: 0x00168ABC File Offset: 0x00166CBC
	// (set) Token: 0x060045FE RID: 17918 RVA: 0x00168AC4 File Offset: 0x00166CC4
	public eStatType AffectedStat { get; set; }

	// Token: 0x17000BAB RID: 2987
	// (get) Token: 0x060045FF RID: 17919 RVA: 0x00168AD0 File Offset: 0x00166CD0
	// (set) Token: 0x06004600 RID: 17920 RVA: 0x00168AD8 File Offset: 0x00166CD8
	public bool HideInUI { get; set; }

	// Token: 0x06004601 RID: 17921 RVA: 0x00168AE4 File Offset: 0x00166CE4
	public override string ParameterToString()
	{
		return base.ParameterToString(this.AffectedStat);
	}

	// Token: 0x06004602 RID: 17922 RVA: 0x00168AF4 File Offset: 0x00166CF4
	private string ParameterAffix()
	{
		string text = string.Empty;
		StatAttribute statAttribute = StatsComponent.GetStatAttribute(this.AffectedStat);
		if (base.MetaStatParameter != null)
		{
			if (statAttribute.ParameterType == typeof(SpiritModel.eType))
			{
				text = ((SpiritModel.eType)((int)base.MetaStatParameter)).ToString();
			}
			else if (statAttribute.ParameterType == typeof(SpiritModel.eBackground))
			{
				text = ((SpiritModel.eBackground)((int)base.MetaStatParameter)).ToString();
			}
			else if (statAttribute.ParameterType == typeof(eFaction))
			{
				text = ((eFaction)((int)base.MetaStatParameter)).ToServerString();
			}
		}
		return this.AffectedStat.ToString() + ((!string.IsNullOrEmpty(text)) ? ("_" + text) : string.Empty);
	}

	// Token: 0x06004603 RID: 17923 RVA: 0x00168BDC File Offset: 0x00166DDC
	public string GetIcon()
	{
		return "Icon_Stat_" + this.ParameterAffix();
	}

	// Token: 0x06004604 RID: 17924 RVA: 0x00168BF0 File Offset: 0x00166DF0
	public string GetDescription()
	{
		return "ID_UI_Stat_Description_" + this.ParameterAffix();
	}

	// Token: 0x06004605 RID: 17925 RVA: 0x00168C04 File Offset: 0x00166E04
	public string GetName()
	{
		return "ID_UI_Stat_Name_" + this.ParameterAffix();
	}

	// Token: 0x02000909 RID: 2313
	public enum eCombinationType
	{
		// Token: 0x04004B1C RID: 19228
		Add,
		// Token: 0x04004B1D RID: 19229
		PlusPercent,
		// Token: 0x04004B1E RID: 19230
		ForceSet,
		// Token: 0x04004B1F RID: 19231
		Rating
	}
}
