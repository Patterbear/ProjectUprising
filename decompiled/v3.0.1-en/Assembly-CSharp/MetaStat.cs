using System;
using System.Collections.Generic;

// Token: 0x020008FE RID: 2302
public class MetaStat
{
	// Token: 0x0600451E RID: 17694 RVA: 0x00167718 File Offset: 0x00165918
	public MetaStat(eStatType statType)
	{
		this.StatType = statType;
	}

	// Token: 0x17000B4E RID: 2894
	public float this[object key]
	{
		get
		{
			Stat stat = null;
			this.statMap.TryGetValue(key.GetHashCode(), out stat);
			if (stat != null)
			{
				return stat.Value;
			}
			return 0f;
		}
	}

	// Token: 0x17000B4F RID: 2895
	// (get) Token: 0x06004520 RID: 17696 RVA: 0x0016776C File Offset: 0x0016596C
	public IEnumerable<Stat> CurrentStats
	{
		get
		{
			return this.statMap.Values;
		}
	}

	// Token: 0x17000B50 RID: 2896
	// (get) Token: 0x06004521 RID: 17697 RVA: 0x0016777C File Offset: 0x0016597C
	// (set) Token: 0x06004522 RID: 17698 RVA: 0x00167784 File Offset: 0x00165984
	public eStatType StatType { get; set; }

	// Token: 0x06004523 RID: 17699 RVA: 0x00167790 File Offset: 0x00165990
	public virtual Stat GetOrAddStat(object parameter)
	{
		int hashCode = parameter.GetHashCode();
		if (!this.statMap.ContainsKey(hashCode))
		{
			this.statMap[hashCode] = new Stat(0f, this.StatType, parameter.ToString());
			this.statMap[hashCode].MetaStatParameter = parameter;
		}
		return this.statMap[hashCode];
	}

	// Token: 0x06004524 RID: 17700 RVA: 0x001677F8 File Offset: 0x001659F8
	public virtual Stat GetStat(object parameter)
	{
		if (parameter == null)
		{
			return null;
		}
		int hashCode = parameter.GetHashCode();
		Stat result = null;
		this.statMap.TryGetValue(hashCode, out result);
		return result;
	}

	// Token: 0x06004525 RID: 17701 RVA: 0x00167828 File Offset: 0x00165A28
	public virtual float GetRatingValueByKey(object key, int level)
	{
		Stat stat = null;
		this.statMap.TryGetValue(key.GetHashCode(), out stat);
		if (stat != null)
		{
			return stat.GetRatingValue(level);
		}
		return 0f;
	}

	// Token: 0x04004A96 RID: 19094
	protected Dictionary<int, Stat> statMap = new Dictionary<int, Stat>();
}
