using System;
using EB;
using EB.Sparx;

// Token: 0x02000984 RID: 2436
public class ListedFactionLeaderboardItem : PaginatedItem<FactionLeaderboardData>
{
	// Token: 0x06004999 RID: 18841 RVA: 0x0017CD60 File Offset: 0x0017AF60
	public override void SetData(FactionLeaderboardData data)
	{
		this.leaderboardRankLabel.LiteralText = data.entryData.Rank.ToString();
		FusionGlobalSettingsFactionReputationData.eRankType rank = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.FactionReputation.GetRank(data.entryData.Score, data.entryData.Rank);
		this.tooltipHandler.SetRank(data.faction, rank, data.entryData.Uid == Hub.Instance.LoginManager.LocalUser.Id, data.time != eFactionDataTime.Current);
		this.factionReputationLabel.LiteralText = data.entryData.Score.ToString();
		this.characterNameLabel.LiteralText = Dot.String("characterName", data.entryData.Data, GlobalStringData.GetLocalizedString("ID_?", true));
		string text = Dot.String("userName", data.entryData.Data, GlobalStringData.GetLocalizedString("ID_?", true));
		this.playerNameLabel.LiteralText = text;
		base.GetComponent<ContextMenuHandler>().SetPlayerInfo(ContextMenuController.eContextMenuMode.GlobalChatMenu, new ContextMenuController.PlayerInfo(data.entryData.Uid, text, string.Empty));
		if (data.entryData.Rank <= 3)
		{
			this.topBanner.enabled = true;
			if (data.entryData.Rank == 1)
			{
				this.topBanner.color = GlobalUIData.Instance.yellowButtonColor;
			}
			else
			{
				this.topBanner.color = GlobalUIData.Instance.blueButtonColor;
			}
		}
		else
		{
			this.topBanner.enabled = false;
		}
		this.factionReputationLabel.LiteralText = data.entryData.Score.ToString();
		this.playerNameLabel.LiteralText = Dot.String("userName", data.entryData.Data, GlobalStringData.GetLocalizedString("ID_?", true));
		this.characterNameLabel.LiteralText = Dot.String("characterName", data.entryData.Data, GlobalStringData.GetLocalizedString("ID_?", true));
		base.GetComponent<ContextMenuHandler>().SetPlayerInfo(ContextMenuController.eContextMenuMode.GlobalChatMenu, new ContextMenuController.PlayerInfo(data.entryData.Uid, string.Empty));
	}

	// Token: 0x04004EF0 RID: 20208
	public UILabel leaderboardRankLabel;

	// Token: 0x04004EF1 RID: 20209
	public FactionRankRewardTooltipHandler tooltipHandler;

	// Token: 0x04004EF2 RID: 20210
	public UILabel playerNameLabel;

	// Token: 0x04004EF3 RID: 20211
	public UILabel characterNameLabel;

	// Token: 0x04004EF4 RID: 20212
	public UILabel factionReputationLabel;

	// Token: 0x04004EF5 RID: 20213
	public UISprite topBanner;
}
