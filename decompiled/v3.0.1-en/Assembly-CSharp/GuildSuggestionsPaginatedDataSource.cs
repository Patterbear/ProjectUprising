using System;
using System.Collections.Generic;
using System.Linq;
using EB.Sparx;

// Token: 0x0200099A RID: 2458
public class GuildSuggestionsPaginatedDataSource : IGuildPaginatedDataSource
{
	// Token: 0x06004A6C RID: 19052 RVA: 0x0017FD54 File Offset: 0x0017DF54
	public GuildSuggestionsPaginatedDataSource()
	{
		this._guildManager = Hub.Instance.GetManager<GuildManager>();
	}

	// Token: 0x140000C6 RID: 198
	// (add) Token: 0x06004A6D RID: 19053 RVA: 0x0017FD74 File Offset: 0x0017DF74
	// (remove) Token: 0x06004A6E RID: 19054 RVA: 0x0017FD90 File Offset: 0x0017DF90
	public event Action onDataSourceChanged;

	// Token: 0x17000C43 RID: 3139
	// (get) Token: 0x06004A6F RID: 19055 RVA: 0x0017FDAC File Offset: 0x0017DFAC
	public int Count
	{
		get
		{
			return this._count;
		}
	}

	// Token: 0x17000C44 RID: 3140
	// (get) Token: 0x06004A70 RID: 19056 RVA: 0x0017FDB4 File Offset: 0x0017DFB4
	public string PrefabName
	{
		get
		{
			return "UIPrefabs/Guild/UI_ListedGuildResult_Container";
		}
	}

	// Token: 0x06004A71 RID: 19057 RVA: 0x0017FDBC File Offset: 0x0017DFBC
	public void GetEntries(int start, int count, Action<List<object>> callback)
	{
		this._guildManager.FindJoinable(start, count + 1, delegate(eResponseCode error, List<GuildData> data)
		{
			if (error == eResponseCode.Success)
			{
				this._count = start + data.Count;
				if (data.Count > count)
				{
					data.RemoveAt(data.Count - 1);
				}
				callback(new List<object>(data.Cast<object>()));
			}
			else
			{
				callback(new List<object>());
			}
		});
	}

	// Token: 0x04004F80 RID: 20352
	private int _count = -1;

	// Token: 0x04004F81 RID: 20353
	private GuildManager _guildManager;
}
