using System;

// Token: 0x0200090A RID: 2314
public class StatModifierMetaStat : MetaStat
{
	// Token: 0x06004606 RID: 17926 RVA: 0x00168C18 File Offset: 0x00166E18
	public StatModifierMetaStat(eStatType statType) : base(statType)
	{
	}

	// Token: 0x06004607 RID: 17927 RVA: 0x00168C24 File Offset: 0x00166E24
	public override Stat GetOrAddStat(object parameter)
	{
		int hashCode = parameter.GetHashCode();
		if (!this.statMap.ContainsKey(hashCode))
		{
			this.statMap[hashCode] = new StatModifier(0f, base.StatType, parameter.ToString());
			this.statMap[hashCode].MetaStatParameter = parameter;
		}
		return this.statMap[hashCode];
	}
}
