using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x0200097D RID: 2429
public class FactionLeaderboard : PaginatedLeaderboard<FactionLeaderboardData>
{
	// Token: 0x17000C12 RID: 3090
	// (get) Token: 0x0600496C RID: 18796 RVA: 0x0017BE58 File Offset: 0x0017A058
	protected override string ItemPrefabName
	{
		get
		{
			return "UIPrefabs/Factions/UI_ListedFactionRanking_Container";
		}
	}

	// Token: 0x17000C13 RID: 3091
	// (get) Token: 0x0600496D RID: 18797 RVA: 0x0017BE60 File Offset: 0x0017A060
	// (set) Token: 0x0600496E RID: 18798 RVA: 0x0017BE68 File Offset: 0x0017A068
	public eFaction Faction
	{
		get
		{
			return this._currentFaction;
		}
		set
		{
			this._currentFaction = value;
			this.UpdateLeaderboardType();
		}
	}

	// Token: 0x17000C14 RID: 3092
	// (get) Token: 0x0600496F RID: 18799 RVA: 0x0017BE78 File Offset: 0x0017A078
	// (set) Token: 0x06004970 RID: 18800 RVA: 0x0017BE80 File Offset: 0x0017A080
	public eFactionDataTime Time
	{
		get
		{
			return this._time;
		}
		set
		{
			this._time = value;
			this.UpdateLeaderboardType();
		}
	}

	// Token: 0x06004971 RID: 18801 RVA: 0x0017BE90 File Offset: 0x0017A090
	protected override int GetLocalPlayerRank()
	{
		return this._currentFaction.GetLeaderboardRank(this._time);
	}

	// Token: 0x06004972 RID: 18802 RVA: 0x0017BEA4 File Offset: 0x0017A0A4
	protected override void RequestPage(int page, Action<List<FactionLeaderboardData>> onResponse)
	{
		Hub.Instance.GetManager<FusionLeaderboardManager>().GetLeaderboard(this._leaderboardName, page, delegate(eResponseCode code, int total, int skip, int limit, List<FusionLeaderboardEntryData> entries)
		{
			this.SetItemsPerPage(limit);
			this.SetTotalNumItems(total);
			List<FactionLeaderboardData> list = new List<FactionLeaderboardData>(entries.Count);
			for (int i = 0; i < entries.Count; i++)
			{
				list.Add(new FactionLeaderboardData(this._currentFaction, entries[i], this.Time));
			}
			if (onResponse != null)
			{
				onResponse(list);
			}
		});
	}

	// Token: 0x06004973 RID: 18803 RVA: 0x0017BEE8 File Offset: 0x0017A0E8
	protected override string GetLocalizedErrorString()
	{
		if (!this.Time.IsLeaderboardProcessed())
		{
			return GlobalStringData.GetLocalizedString("ID_UIPREFAB_LeaderboardNotReady", true);
		}
		return base.GetLocalizedErrorString();
	}

	// Token: 0x06004974 RID: 18804 RVA: 0x0017BF18 File Offset: 0x0017A118
	private void UpdateLeaderboardType()
	{
		this._leaderboardName = this._currentFaction.GetLeaderboardName(this._time);
		base.SetCurrentPage(0, true);
	}

	// Token: 0x04004EBC RID: 20156
	private eFaction _currentFaction = eFaction.Neutral;

	// Token: 0x04004EBD RID: 20157
	private eFactionDataTime _time;

	// Token: 0x04004EBE RID: 20158
	private string _leaderboardName;
}
