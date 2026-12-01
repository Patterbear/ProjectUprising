using System;
using System.Collections.Generic;
using System.Linq;
using EB.Sparx;

// Token: 0x02000998 RID: 2456
public class GuildInvitationsPaginatedDataSource : IGuildPaginatedDataSource
{
	// Token: 0x06004A5F RID: 19039 RVA: 0x0017FBFC File Offset: 0x0017DDFC
	public GuildInvitationsPaginatedDataSource()
	{
		this._guildManager = Hub.Instance.GetManager<GuildManager>();
	}

	// Token: 0x140000C4 RID: 196
	// (add) Token: 0x06004A60 RID: 19040 RVA: 0x0017FC1C File Offset: 0x0017DE1C
	// (remove) Token: 0x06004A61 RID: 19041 RVA: 0x0017FC38 File Offset: 0x0017DE38
	public event Action onDataSourceChanged;

	// Token: 0x17000C3F RID: 3135
	// (get) Token: 0x06004A62 RID: 19042 RVA: 0x0017FC54 File Offset: 0x0017DE54
	public int Count
	{
		get
		{
			return this._count;
		}
	}

	// Token: 0x17000C40 RID: 3136
	// (get) Token: 0x06004A63 RID: 19043 RVA: 0x0017FC5C File Offset: 0x0017DE5C
	public string PrefabName
	{
		get
		{
			return "UIPrefabs/Guild/UI_ListedGuildResult_Container";
		}
	}

	// Token: 0x06004A64 RID: 19044 RVA: 0x0017FC64 File Offset: 0x0017DE64
	public void GetEntries(int start, int count, Action<List<object>> callback)
	{
		this._guildManager.GetInvitations(start, count, delegate(eResponseCode error, int totalCount, List<GuildInvitationData> data)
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

	// Token: 0x04004F79 RID: 20345
	private int _count = -1;

	// Token: 0x04004F7A RID: 20346
	private GuildManager _guildManager;
}
