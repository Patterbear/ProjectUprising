using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020007A1 RID: 1953
public class ListedBattleLeaderboardItem : PaginatedItem<BattleLeaderboardData>
{
	// Token: 0x060038D8 RID: 14552 RVA: 0x00140B30 File Offset: 0x0013ED30
	public override void SetData(BattleLeaderboardData data)
	{
		this.leaderboardRankLabel.LiteralText = data.entryData.Rank.ToString();
		this.victoryPointsLabel.LiteralText = data.entryData.Score.ToString();
		string text = Dot.String("userName", data.entryData.Data, string.Empty);
		GuildEmblemUIController guildEmblemUIController;
		if (!string.IsNullOrEmpty(text))
		{
			this.playerNameLabel.LiteralText = text;
			this.characterNameLabel.LiteralText = Dot.String("characterName", data.entryData.Data, string.Empty);
			this.playerCartelNameLabel.LiteralText = Dot.String("guildName", data.entryData.Data, string.Empty);
			this.guildNameContainer.SetActive(false);
			this.playerNameContainer.SetActive(true);
			guildEmblemUIController = this.playerGuildEmblem;
		}
		else
		{
			this.cartelNameLabel.LiteralText = Dot.String("guildName", data.entryData.Data, string.Empty);
			this.guildNameContainer.SetActive(true);
			this.playerNameContainer.SetActive(false);
			guildEmblemUIController = this.cartelGuildEmblem;
			if (data.battle != null)
			{
				this.influenceTooltip.SetBuffs(data.battle.GetInfluenceRewards(data.entryData.Rank));
			}
		}
		guildEmblemUIController.SetEmblem(new GuildEmblem(Dot.Object("guildEmblem", data.entryData.Data, new Hashtable())));
		base.GetComponent<ContextMenuHandler>().SetPlayerInfo(ContextMenuController.eContextMenuMode.GlobalChatMenu, new ContextMenuController.PlayerInfo(data.entryData.Uid, string.Empty));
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
	}

	// Token: 0x040041EC RID: 16876
	public UILabel leaderboardRankLabel;

	// Token: 0x040041ED RID: 16877
	public UILabel playerNameLabel;

	// Token: 0x040041EE RID: 16878
	public UILabel characterNameLabel;

	// Token: 0x040041EF RID: 16879
	public UILabel playerCartelNameLabel;

	// Token: 0x040041F0 RID: 16880
	public UILabel cartelNameLabel;

	// Token: 0x040041F1 RID: 16881
	public UILabel victoryPointsLabel;

	// Token: 0x040041F2 RID: 16882
	public GameObject playerNameContainer;

	// Token: 0x040041F3 RID: 16883
	public GameObject guildNameContainer;

	// Token: 0x040041F4 RID: 16884
	public GuildEmblemUIController playerGuildEmblem;

	// Token: 0x040041F5 RID: 16885
	public GuildEmblemUIController cartelGuildEmblem;

	// Token: 0x040041F6 RID: 16886
	public CartelInfluenceTooltipHandler influenceTooltip;

	// Token: 0x040041F7 RID: 16887
	public UISprite topBanner;
}
