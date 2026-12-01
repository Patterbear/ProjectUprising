using System;
using System.Collections.Generic;
using System.Linq;
using EB.Sparx;

// Token: 0x020009A9 RID: 2473
public class GuildLeaderboardUIController : GuildTabContents
{
	// Token: 0x06004AF0 RID: 19184 RVA: 0x00182528 File Offset: 0x00180728
	protected override void Awake()
	{
		base.Awake();
		this.paginator.SetDataSource(new GuildLeaderboardPaginatedDataSource());
		this.findGuildButton.isEnabled = (this._guildManager.CurrentGuild != null);
	}

	// Token: 0x06004AF1 RID: 19185 RVA: 0x00182568 File Offset: 0x00180768
	public override void OnScreenRestored()
	{
		base.OnScreenRestored();
		this.paginator.StartCoroutine(this.paginator.FixScrollPosition());
	}

	// Token: 0x06004AF2 RID: 19186 RVA: 0x00182588 File Offset: 0x00180788
	public void OnFindGuildClick()
	{
		if (this._guildManager.CurrentGuild != null)
		{
			SparxAPI.ShowLoadingSpinner();
			this._guildManager.GetLeaderboardByGuildId(this._guildManager.CurrentGuild.Id, delegate(eResponseCode responseCode, int totalCount, int start, int length, List<GuildLeaderboardEntryData> data)
			{
				SparxAPI.HideLoadingSpinner();
				if (this == null)
				{
					return;
				}
				if (responseCode == eResponseCode.RecordNotFound)
				{
					eResponseCodeUIExtensions.ShowCustomErrorModal("ID_UI_Guild_Leaderboard_NotFound");
					return;
				}
				this.paginator.Clear();
				if (responseCode.CheckAndShowModal(null))
				{
					GuildLeaderboardPaginatedDataSource guildLeaderboardPaginatedDataSource = new GuildLeaderboardPaginatedDataSource();
					guildLeaderboardPaginatedDataSource.Count = totalCount;
					this.paginator.StartWithData(guildLeaderboardPaginatedDataSource, start, new List<object>(data.Cast<object>()));
					for (int i = 0; i < data.Count; i++)
					{
						if (this._guildManager.CurrentGuild != null && this._guildManager.CurrentGuild.Id == data[i].GuildId)
						{
							this.paginator.CenterOnElement(i);
							break;
						}
					}
				}
			});
		}
	}

	// Token: 0x04004FE3 RID: 20451
	private const string kFindMyGuild = "ID_UI_FindMyGuild";

	// Token: 0x04004FE4 RID: 20452
	public GuildPaginatedUI paginator;

	// Token: 0x04004FE5 RID: 20453
	public UIButton findGuildButton;
}
