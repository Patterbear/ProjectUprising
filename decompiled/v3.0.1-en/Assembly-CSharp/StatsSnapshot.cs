using System;
using System.Collections.Generic;

// Token: 0x02000912 RID: 2322
public class StatsSnapshot
{
	// Token: 0x06004617 RID: 17943 RVA: 0x00168EF4 File Offset: 0x001670F4
	public StatsSnapshot(StatsComponent stats)
	{
		this.PopulateStats(stats);
	}

	// Token: 0x06004618 RID: 17944 RVA: 0x00168F04 File Offset: 0x00167104
	public StatsSnapshot()
	{
	}

	// Token: 0x17000BB0 RID: 2992
	// (get) Token: 0x06004619 RID: 17945 RVA: 0x00168F0C File Offset: 0x0016710C
	// (set) Token: 0x0600461A RID: 17946 RVA: 0x00168F14 File Offset: 0x00167114
	public Dictionary<eStatType, float> StatValue
	{
		get
		{
			return this._statValues;
		}
		set
		{
			this._statValues = value;
		}
	}

	// Token: 0x17000BB1 RID: 2993
	// (get) Token: 0x0600461B RID: 17947 RVA: 0x00168F20 File Offset: 0x00167120
	// (set) Token: 0x0600461C RID: 17948 RVA: 0x00168F40 File Offset: 0x00167140
	public int Level
	{
		get
		{
			if (!this._hasStats)
			{
				return GameStateManager.Instance.GetDungeonLevel();
			}
			return this._level;
		}
		set
		{
			this._level = value;
		}
	}

	// Token: 0x17000BB2 RID: 2994
	// (get) Token: 0x0600461D RID: 17949 RVA: 0x00168F4C File Offset: 0x0016714C
	// (set) Token: 0x0600461E RID: 17950 RVA: 0x00168F64 File Offset: 0x00167164
	public eTeamId Team
	{
		get
		{
			if (!this._hasStats)
			{
				return eTeamId.Enemy;
			}
			return this._team;
		}
		set
		{
			this._team = value;
		}
	}

	// Token: 0x0600461F RID: 17951 RVA: 0x00168F70 File Offset: 0x00167170
	public void PopulateStats(StatsComponent stats)
	{
		this._statValues = new Dictionary<eStatType, float>();
		Array values = Enum.GetValues(typeof(eStatType));
		for (int i = 0; i < values.Length; i++)
		{
			Stat stat = stats.GetStat((eStatType)((int)values.GetValue(i)));
			if (stat != null)
			{
				this._statValues[(eStatType)((int)values.GetValue(i))] = stat.Value;
			}
		}
		this.Level = stats.Level;
		this.Team = stats.Team;
		this._hasStats = true;
	}

	// Token: 0x06004620 RID: 17952 RVA: 0x00169004 File Offset: 0x00167204
	public float GetStatValue(eStatType statType)
	{
		if (this._statValues == null)
		{
			this._statValues = new Dictionary<eStatType, float>();
		}
		if (this._statValues.ContainsKey(statType))
		{
			return this._statValues[statType];
		}
		return GlobalBalanceData.Instance.GetStatDefaultValue(statType);
	}

	// Token: 0x06004621 RID: 17953 RVA: 0x00169050 File Offset: 0x00167250
	public float GetRatingValue(eStatType statType, int level)
	{
		float statValue = this.GetStatValue(statType);
		return Stat.CalculateRatingValue(statValue, GlobalBalanceData.Instance.GetStatRatingConstant(statType), GlobalBalanceData.Instance.GetStatRatingMultiplier(statType), level);
	}

	// Token: 0x04004B90 RID: 19344
	private Dictionary<eStatType, float> _statValues;

	// Token: 0x04004B91 RID: 19345
	private int _level;

	// Token: 0x04004B92 RID: 19346
	private eTeamId _team;

	// Token: 0x04004B93 RID: 19347
	private bool _hasStats;
}
