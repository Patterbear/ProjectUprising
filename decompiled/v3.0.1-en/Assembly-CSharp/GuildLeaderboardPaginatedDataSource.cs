using System;
using System.Collections.Generic;
using System.Linq;
using EB.Sparx;

// Token: 0x02000999 RID: 2457
public class GuildLeaderboardPaginatedDataSource : IGuildPaginatedDataSource
{
	// Token: 0x06004A65 RID: 19045 RVA: 0x0017FCA0 File Offset: 0x0017DEA0
	public GuildLeaderboardPaginatedDataSource()
	{
		this._guildManager = Hub.Instance.GetManager<GuildManager>();
	}

	// Token: 0x140000C5 RID: 197
	// (add) Token: 0x06004A66 RID: 19046 RVA: 0x0017FCC0 File Offset: 0x0017DEC0
	// (remove) Token: 0x06004A67 RID: 19047 RVA: 0x0017FCDC File Offset: 0x0017DEDC
	public event Action onDataSourceChanged;

	// Token: 0x17000C41 RID: 3137
	// (get) Token: 0x06004A68 RID: 19048 RVA: 0x0017FCF8 File Offset: 0x0017DEF8
	// (set) Token: 0x06004A69 RID: 19049 RVA: 0x0017FD00 File Offset: 0x0017DF00
	public int Count
	{
		get
		{
			return this._count;
		}
		set
		{
			this._count = value;
		}
	}

	// Token: 0x17000C42 RID: 3138
	// (get) Token: 0x06004A6A RID: 19050 RVA: 0x0017FD0C File Offset: 0x0017DF0C
	public string PrefabName
	{
		get
		{
			return "UIPrefabs/Guild/UI_ListedGuild_Container";
		}
	}

	// Token: 0x06004A6B RID: 19051 RVA: 0x0017FD14 File Offset: 0x0017DF14
	public void GetEntries(int start, int count, Action<List<object>> callback)
	{
		int page = start / count;
		this._guildManager.GetLeaderboard(page, delegate(eResponseCode error, int totalCount, int skip, int length, List<GuildLeaderboardEntryData> data)
		{
			if (error == eResponseCode.Success)
			{
				this._count = totalCount;
				callback(new List<object>(data.Cast<object>()));
			}
			else
			{
				callback(new List<object>());
			}
		});
	}

	// Token: 0x04004F7C RID: 20348
	public const string kPrefabName = "UIPrefabs/Guild/UI_ListedGuild_Container";

	// Token: 0x04004F7D RID: 20349
	private int _count = -1;

	// Token: 0x04004F7E RID: 20350
	private GuildManager _guildManager;
}
