using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x0200079F RID: 1951
public class BattleLeaderboard : PaginatedLeaderboard<BattleLeaderboardData>
{
	// Token: 0x17000795 RID: 1941
	// (get) Token: 0x060038C1 RID: 14529 RVA: 0x0014064C File Offset: 0x0013E84C
	// (set) Token: 0x060038C2 RID: 14530 RVA: 0x00140654 File Offset: 0x0013E854
	public FusionStarSystem CurrentStarSystem
	{
		get
		{
			return this._currentStarSystem;
		}
		set
		{
			this._currentStarSystem = value;
			this.UpdateLeaderboardType();
		}
	}

	// Token: 0x17000796 RID: 1942
	// (get) Token: 0x060038C3 RID: 14531 RVA: 0x00140664 File Offset: 0x0013E864
	// (set) Token: 0x060038C4 RID: 14532 RVA: 0x0014066C File Offset: 0x0013E86C
	public eBattleLeaderboardTime Time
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

	// Token: 0x17000797 RID: 1943
	// (get) Token: 0x060038C5 RID: 14533 RVA: 0x0014067C File Offset: 0x0013E87C
	// (set) Token: 0x060038C6 RID: 14534 RVA: 0x00140684 File Offset: 0x0013E884
	public eBattleLeaderboardType Type
	{
		get
		{
			return this._type;
		}
		set
		{
			this._type = value;
			this.UpdateLeaderboardType();
		}
	}

	// Token: 0x17000798 RID: 1944
	// (get) Token: 0x060038C7 RID: 14535 RVA: 0x00140694 File Offset: 0x0013E894
	protected override string ItemPrefabName
	{
		get
		{
			return "UIPrefabs/SectorMap/UI_ListedBattleRanking_Container";
		}
	}

	// Token: 0x060038C8 RID: 14536 RVA: 0x0014069C File Offset: 0x0013E89C
	public void SetTimeAndType(eBattleLeaderboardTime time, eBattleLeaderboardType type)
	{
		this._time = time;
		this._type = type;
		this.UpdateLeaderboardType();
	}

	// Token: 0x060038C9 RID: 14537 RVA: 0x001406B4 File Offset: 0x0013E8B4
	protected override int GetLocalPlayerRank()
	{
		FusionSectorBattleManager manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
		if (this.Type == eBattleLeaderboardType.Player)
		{
			return manager.Participant.CurrentRank;
		}
		return manager.Guild.CurrentRank;
	}

	// Token: 0x060038CA RID: 14538 RVA: 0x001406F0 File Offset: 0x0013E8F0
	protected override void RequestPage(int page, Action<List<BattleLeaderboardData>> onResponse)
	{
		Hub.Instance.GetManager<FusionLeaderboardManager>().GetLeaderboard(this._leaderboardName, page, delegate(eResponseCode code, int total, int skip, int limit, List<FusionLeaderboardEntryData> entries)
		{
			if (this == null)
			{
				return;
			}
			this.StartCoroutine(this.WaitAndPopulateLeaderboard(code, total, skip, limit, entries, onResponse));
		});
	}

	// Token: 0x060038CB RID: 14539 RVA: 0x00140734 File Offset: 0x0013E934
	protected override string GetLocalizedErrorString()
	{
		return base.GetLocalizedErrorString();
	}

	// Token: 0x060038CC RID: 14540 RVA: 0x0014073C File Offset: 0x0013E93C
	private IEnumerator WaitAndPopulateLeaderboard(eResponseCode code, int total, int skip, int limit, List<FusionLeaderboardEntryData> entries, Action<List<BattleLeaderboardData>> onResponse)
	{
		FusionSectorBattleInstance battle = null;
		while (this._type == eBattleLeaderboardType.Guild && battle == null)
		{
			this._sectorBattles.TryGetValue(this._time, out battle);
			yield return null;
		}
		base.SetItemsPerPage(limit);
		base.SetTotalNumItems(total);
		if (entries == null)
		{
			entries = new List<FusionLeaderboardEntryData>();
		}
		List<BattleLeaderboardData> data = new List<BattleLeaderboardData>(entries.Count);
		for (int i = 0; i < entries.Count; i++)
		{
			data.Add(new BattleLeaderboardData(this._currentStarSystem, entries[i], battle));
		}
		if (onResponse != null)
		{
			onResponse(data);
		}
		yield break;
	}

	// Token: 0x060038CD RID: 14541 RVA: 0x00140798 File Offset: 0x0013E998
	private void UpdateLeaderboardType()
	{
		this._leaderboardName = this._currentStarSystem.GetLeaderboardName(this._time, this._type);
		base.SetCurrentPage(0, true);
		if (!this._sectorBattles.ContainsKey(this._time))
		{
			FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
			if (this._time == eBattleLeaderboardTime.Current)
			{
				this._sectorBattles[this._time] = ongoingBattle;
			}
			else
			{
				string battleId = (this._time != eBattleLeaderboardTime.First) ? this._currentStarSystem.LastBattleId : this._currentStarSystem.FirstBattleId;
				FusionSectorBattleManager manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
				manager.FetchBattleInstance(battleId, delegate(eResponseCode response, FusionSectorBattleInstance battle)
				{
					this._sectorBattles[this._time] = battle;
				});
			}
		}
	}

	// Token: 0x040041D8 RID: 16856
	private FusionStarSystem _currentStarSystem;

	// Token: 0x040041D9 RID: 16857
	private eBattleLeaderboardTime _time = eBattleLeaderboardTime.Current;

	// Token: 0x040041DA RID: 16858
	private eBattleLeaderboardType _type;

	// Token: 0x040041DB RID: 16859
	private string _leaderboardName;

	// Token: 0x040041DC RID: 16860
	private Dictionary<eBattleLeaderboardTime, FusionSectorBattleInstance> _sectorBattles = new Dictionary<eBattleLeaderboardTime, FusionSectorBattleInstance>();
}
