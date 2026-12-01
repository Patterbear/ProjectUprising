using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009B7 RID: 2487
public class ListedGuildResultUIController : ListedGuildPaginatedElement
{
	// Token: 0x06004B71 RID: 19313 RVA: 0x00184D74 File Offset: 0x00182F74
	public override void SetData(object genericData)
	{
		if (genericData is GuildData)
		{
			GuildData guildData = (GuildData)genericData;
			this.guildId = guildData.Id;
			this.guildEmblem.SetEmblem(new GuildEmblem(guildData.Emblem));
			this.guildName.LiteralText = guildData.Name;
			this.guildMembers.LiteralText = string.Format("{0}/{1}", guildData.MemberCount, GuildUIController.GuildConfig.MemberLimit);
			this.guildRank.LiteralText = guildData.Rank.ToString();
			this.guildXP.LiteralText = guildData.XP.ToString();
			this.acceptButton.gameObject.SetActive(false);
			this.declineButton.gameObject.SetActive(false);
			this.rightSideTable.Reposition();
		}
		else if (genericData is GuildInvitationData)
		{
			GuildInvitationData guildInvitationData = (GuildInvitationData)genericData;
			this.guildId = guildInvitationData.GuildId;
			this.guildEmblem.SetEmblem(new GuildEmblem(guildInvitationData.Emblem));
			this.guildName.LiteralText = guildInvitationData.Name;
			this.guildMembers.LiteralText = string.Format("{0}/{1}", guildInvitationData.MemberCount, GuildUIController.GuildConfig.MemberLimit);
			this.guildRank.LiteralText = guildInvitationData.Rank.ToString();
			this.guildXP.LiteralText = guildInvitationData.Xp.ToString();
			this.acceptButton.gameObject.SetActive(true);
			this.declineButton.gameObject.SetActive(true);
			this.rightSideTable.Reposition();
		}
		else if (genericData is GuildLeaderboardEntryData)
		{
			GuildLeaderboardEntryData guildLeaderboardEntryData = (GuildLeaderboardEntryData)genericData;
			this.guildId = guildLeaderboardEntryData.GuildId;
			this.guildEmblem.SetEmblem(new GuildEmblem(guildLeaderboardEntryData.Emblem));
			this.guildName.LiteralText = guildLeaderboardEntryData.Name;
			this.guildMembers.LiteralText = string.Format("{0}/{1}", guildLeaderboardEntryData.MemberCount, GuildUIController.GuildConfig.MemberLimit);
			this.guildRank.LiteralText = guildLeaderboardEntryData.Rank.ToString();
			this.guildXP.LiteralText = guildLeaderboardEntryData.Xp.ToString();
			this.acceptButton.gameObject.SetActive(false);
			this.declineButton.gameObject.SetActive(false);
			this.rightSideTable.Reposition();
		}
	}

	// Token: 0x06004B72 RID: 19314 RVA: 0x0018500C File Offset: 0x0018320C
	public void OnGuildClick()
	{
		GuildUIController.ShowGuildDetails(this.guildId, true);
	}

	// Token: 0x06004B73 RID: 19315 RVA: 0x0018501C File Offset: 0x0018321C
	public void AcceptInvite()
	{
		this.acceptButton.isEnabled = false;
		GuildUIController.GuildManager.AcceptInvitation(this.guildId, delegate(eResponseCode err, GuildData data)
		{
			if (this == null)
			{
				return;
			}
			if (this.acceptButton != null)
			{
				this.acceptButton.isEnabled = true;
			}
			if (err.CheckAndShowModal(null))
			{
			}
		});
	}

	// Token: 0x06004B74 RID: 19316 RVA: 0x00185054 File Offset: 0x00183254
	public void RejectInvite()
	{
		this.declineButton.isEnabled = false;
		GuildUIController.GuildManager.RejectInvitation(this.guildId, delegate(eResponseCode err)
		{
			if (this == null)
			{
				return;
			}
			if (this.declineButton != null)
			{
				this.declineButton.isEnabled = true;
			}
			if (err.CheckAndShowModal(null))
			{
				base.gameObject.SetActive(false);
				UnityEngine.Object.Destroy(base.gameObject);
				this.paginator.Reposition();
			}
		});
	}

	// Token: 0x04005051 RID: 20561
	public UISprite background;

	// Token: 0x04005052 RID: 20562
	public string guildId;

	// Token: 0x04005053 RID: 20563
	public GuildEmblemUIController guildEmblem;

	// Token: 0x04005054 RID: 20564
	public UILabel guildName;

	// Token: 0x04005055 RID: 20565
	public UILabel guildRank;

	// Token: 0x04005056 RID: 20566
	public UILabel guildMembers;

	// Token: 0x04005057 RID: 20567
	public UILabel guildXP;

	// Token: 0x04005058 RID: 20568
	public UIButton acceptButton;

	// Token: 0x04005059 RID: 20569
	public UIButton declineButton;

	// Token: 0x0400505A RID: 20570
	public UITable rightSideTable;

	// Token: 0x0400505B RID: 20571
	public GameObject guildDetails;
}
