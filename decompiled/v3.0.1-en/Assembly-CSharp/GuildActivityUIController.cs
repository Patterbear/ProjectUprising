using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200099D RID: 2461
public class GuildActivityUIController : MonoBehaviour
{
	// Token: 0x06004A81 RID: 19073 RVA: 0x0017FF68 File Offset: 0x0017E168
	protected void Awake()
	{
		if (Application.isPlaying)
		{
			this._guildManager = Hub.Instance.GetManager<GuildManager>();
			GuildManager guildManager = this._guildManager;
			guildManager.OnActivity = (EB.Action<GuildActivityData>)Delegate.Combine(guildManager.OnActivity, new EB.Action<GuildActivityData>(this.OnActivity));
		}
	}

	// Token: 0x06004A82 RID: 19074 RVA: 0x0017FFB8 File Offset: 0x0017E1B8
	private void OnDestroy()
	{
		if (this._guildManager != null)
		{
			GuildManager guildManager = this._guildManager;
			guildManager.OnActivity = (EB.Action<GuildActivityData>)Delegate.Remove(guildManager.OnActivity, new EB.Action<GuildActivityData>(this.OnActivity));
		}
	}

	// Token: 0x06004A83 RID: 19075 RVA: 0x0017FFF8 File Offset: 0x0017E1F8
	public void Start()
	{
		if (this._guildManager.CurrentGuild != null)
		{
			this.SetActivityData(this._guildManager.CurrentGuild.ActivityLogs);
		}
	}

	// Token: 0x06004A84 RID: 19076 RVA: 0x0018002C File Offset: 0x0017E22C
	public void SetActivityData(List<GuildActivityData> data)
	{
		data.Sort((GuildActivityData a, GuildActivityData b) => b.Timestamp.CompareTo(a.Timestamp));
		List<GuildActivityData> list = new List<GuildActivityData>();
		foreach (GuildActivityData guildActivityData in data)
		{
			if (this.ShouldShowActivity(guildActivityData))
			{
				list.Add(guildActivityData);
			}
		}
		this._dataSource = new SimpleGuildPaginatedDataSource<GuildActivityData>(this.activityPrefab.PathWithoutExtension, list);
		this.paginator.SetDataSource(this._dataSource);
	}

	// Token: 0x06004A85 RID: 19077 RVA: 0x001800EC File Offset: 0x0017E2EC
	public void OnActivity(GuildActivityData activity)
	{
		if (this._dataSource != null && this.ShouldShowActivity(activity))
		{
			this._dataSource.InsertData(activity, 0);
		}
	}

	// Token: 0x06004A86 RID: 19078 RVA: 0x00180120 File Offset: 0x0017E320
	private bool ShouldShowActivity(GuildActivityData activity)
	{
		switch (activity.Action)
		{
		case GuildActivityData.eActivityType.Joined:
		case GuildActivityData.eActivityType.Promoted:
		case GuildActivityData.eActivityType.Kicked:
		case GuildActivityData.eActivityType.Left:
		case GuildActivityData.eActivityType.RankUp:
			return true;
		default:
			return false;
		}
	}

	// Token: 0x04004F86 RID: 20358
	public GuildPaginatedUI paginator;

	// Token: 0x04004F87 RID: 20359
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference activityPrefab;

	// Token: 0x04004F88 RID: 20360
	protected GuildManager _guildManager;

	// Token: 0x04004F89 RID: 20361
	protected SimpleGuildPaginatedDataSource<GuildActivityData> _dataSource;
}
