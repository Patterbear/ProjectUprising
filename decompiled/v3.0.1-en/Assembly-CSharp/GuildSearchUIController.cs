using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x020009B0 RID: 2480
public class GuildSearchUIController : GuildTabContents
{
	// Token: 0x06004B24 RID: 19236 RVA: 0x00183574 File Offset: 0x00181774
	public void OnSubmit()
	{
		if (!string.IsNullOrEmpty(UIInput.current.value) && UIInput.current.value.Length >= 3)
		{
			this.paginator.Clear();
			SparxAPI.ShowLoadingSpinner();
			this._guildManager.Find(UIInput.current.value, new EB.Action<eResponseCode, List<GuildData>>(this.OnFoundSearchResults));
			UIInput.current.value = string.Empty;
			this.headerLabel.text = "ID_UIPREFAB_Search_Results";
		}
		else
		{
			this.paginator.SetDataSource(new SimpleGuildPaginatedDataSource<GuildData>("UIPrefabs/Guild/UI_ListedGuildResult_Container", new List<GuildData>()));
			this.noResultsLabel.gameObject.SetActive(true);
			this.noResultsLabel.text = "ID_UI_Guild_MinCharacters";
		}
	}

	// Token: 0x06004B25 RID: 19237 RVA: 0x0018363C File Offset: 0x0018183C
	protected override void Awake()
	{
		base.Awake();
		if (this._guildManager.CurrentGuild == null)
		{
			if (this._guildManager.InvitationCount > 0)
			{
				this.headerLabel.text = "ID_UI_Guild_Invites";
				this.paginator.SetDataSource(new GuildInvitationsPaginatedDataSource());
				this._isShowingInvites = true;
				this.paginator.onElementsUpdated += this.OnInviteListUpdated;
			}
			else
			{
				this.ShowSuggestedGuilds();
			}
		}
		else
		{
			this.headerLabel.text = "ID_UI_Search_Guilds";
		}
	}

	// Token: 0x06004B26 RID: 19238 RVA: 0x001836D0 File Offset: 0x001818D0
	protected override void OnGuildInfoUpdate(GuildData guild)
	{
		if (this._isShowingInvites && guild != null)
		{
			this.paginator.Clear();
			GuildUIController.Instance.ConfigureButtons();
			this._isShowingInvites = false;
		}
	}

	// Token: 0x06004B27 RID: 19239 RVA: 0x00183700 File Offset: 0x00181900
	private void OnFoundSearchResults(eResponseCode err, List<GuildData> guildData)
	{
		SparxAPI.HideLoadingSpinner();
		if (this == null)
		{
			return;
		}
		if (err == eResponseCode.InvalidGuildSearchToken || err.CheckAndShowModal(null))
		{
			if (guildData == null)
			{
				guildData = new List<GuildData>();
			}
			this.paginator.SetDataSource(new SimpleGuildPaginatedDataSource<GuildData>("UIPrefabs/Guild/UI_ListedGuildResult_Container", guildData));
			if (guildData.Count == 0)
			{
				this.noResultsLabel.gameObject.SetActive(true);
				this.noResultsLabel.text = "ID_UI_NORESULTS";
			}
			else
			{
				this.noResultsLabel.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06004B28 RID: 19240 RVA: 0x00183798 File Offset: 0x00181998
	private void ShowSuggestedGuilds()
	{
		this._isShowingInvites = false;
		this.headerLabel.text = "ID_UI_Suggested_Guilds";
		this.paginator.hideResultCount = true;
		this.paginator.SetDataSource(new GuildSuggestionsPaginatedDataSource());
	}

	// Token: 0x06004B29 RID: 19241 RVA: 0x001837D0 File Offset: 0x001819D0
	private void OnInviteListUpdated()
	{
		if (this._guildManager.InvitationCount == 0)
		{
			this.paginator.onElementsUpdated -= this.OnInviteListUpdated;
			this.ShowSuggestedGuilds();
		}
	}

	// Token: 0x04005017 RID: 20503
	public const int ResultsPerPage = 10;

	// Token: 0x04005018 RID: 20504
	public GuildPaginatedUI paginator;

	// Token: 0x04005019 RID: 20505
	public UILabel headerLabel;

	// Token: 0x0400501A RID: 20506
	public UILabel noResultsLabel;

	// Token: 0x0400501B RID: 20507
	private bool _isShowingInvites;
}
