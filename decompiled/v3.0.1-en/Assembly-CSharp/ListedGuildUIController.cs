using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009B9 RID: 2489
public class ListedGuildUIController : ListedGuildPaginatedElement
{
	// Token: 0x06004B7C RID: 19324 RVA: 0x001852F0 File Offset: 0x001834F0
	public override void SetData(object data)
	{
		this._data = (data as GuildLeaderboardEntryData);
		this.nameLabel.LiteralText = this._data.Name;
		this.rankLabel.LiteralText = this._data.Rank.ToString();
		this.membersLabel.LiteralText = this._data.MemberCount.ToString();
		this.guildXPLabel.LiteralText = this._data.Xp.ToString();
		this.emblem.SetEmblem(new GuildEmblem(this._data.Emblem));
		int num = this._data.LastPosition - this._data.Position;
		this.positionSprite.spriteName = ((num <= 0) ? this.NegativePositionChangeSprite : this.PositivePositionChangeSprite);
		this.positionSprite.gameObject.SetActive(this._data.Position != -1 && this._data.LastPosition != -1 && num != 0);
		this.positionLabel.LiteralText = this._data.Position.ToString();
		GuildData currentGuild = Hub.Instance.GetManager<GuildManager>().CurrentGuild;
		bool flag = this._data.Position <= 3;
		this.topGuild.SetActive(flag);
		this.otherGuild.SetActive(!flag);
		if (flag)
		{
			this.background.spriteName = this.backgroundLeader;
		}
		else if (currentGuild != null && this._data.GuildId == currentGuild.Id)
		{
			this.background.spriteName = this.backgroundCurrentGuild;
		}
		else
		{
			this.background.spriteName = this.backgroundNormal;
		}
	}

	// Token: 0x06004B7D RID: 19325 RVA: 0x001854D0 File Offset: 0x001836D0
	public void OpenGuildDetail()
	{
		GuildUIController.ShowGuildDetails(this._data.GuildId, true);
	}

	// Token: 0x04005065 RID: 20581
	public UISprite background;

	// Token: 0x04005066 RID: 20582
	public UILabel nameLabel;

	// Token: 0x04005067 RID: 20583
	public UILabel rankLabel;

	// Token: 0x04005068 RID: 20584
	public UILabel membersLabel;

	// Token: 0x04005069 RID: 20585
	public UILabel guildXPLabel;

	// Token: 0x0400506A RID: 20586
	public UILabel positionLabel;

	// Token: 0x0400506B RID: 20587
	public UISprite positionSprite;

	// Token: 0x0400506C RID: 20588
	public GameObject topGuild;

	// Token: 0x0400506D RID: 20589
	public GameObject otherGuild;

	// Token: 0x0400506E RID: 20590
	public string backgroundCurrentGuild = "BG_Panel_TownHighlighted";

	// Token: 0x0400506F RID: 20591
	public string backgroundLeader = "BG_Panel_Gray";

	// Token: 0x04005070 RID: 20592
	public string backgroundNormal = "BG_Panel_TownHighlighted";

	// Token: 0x04005071 RID: 20593
	public string PositivePositionChangeSprite = "Icon_ArrowCompare_Better";

	// Token: 0x04005072 RID: 20594
	public string NegativePositionChangeSprite = "Icon_ArrowCompare_Worse";

	// Token: 0x04005073 RID: 20595
	public GuildEmblemUIController emblem;

	// Token: 0x04005074 RID: 20596
	private GuildLeaderboardEntryData _data;
}
