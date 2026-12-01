using System;
using System.Collections;
using EB.Sparx;

// Token: 0x02000989 RID: 2441
public struct FriendsListEntryData
{
	// Token: 0x060049A8 RID: 18856 RVA: 0x0017D5F8 File Offset: 0x0017B7F8
	public FriendsListEntryData(FriendInfoData friendInfo)
	{
		this.Id = friendInfo.PlayerId;
		this.Username = friendInfo.Name;
		this.IsFriend = true;
		this.GuildId = friendInfo.GuildId;
		this.GuildEmblem = friendInfo.GuildEmblem;
		this.CharacterName = string.Empty;
		this.Level = 0;
	}

	// Token: 0x060049A9 RID: 18857 RVA: 0x0017D650 File Offset: 0x0017B850
	public FriendsListEntryData(BasicProxyPlayerInfo basicInfo)
	{
		this.Id = basicInfo.PlayerId;
		this.Username = basicInfo.UserName;
		this.IsFriend = basicInfo.IsFriend;
		this.GuildId = basicInfo.GuildID;
		this.GuildEmblem = basicInfo.GuildEmblem;
		this.Level = basicInfo.Level;
		this.CharacterName = string.Empty;
		this.Level = 0;
	}

	// Token: 0x17000C17 RID: 3095
	// (get) Token: 0x060049AA RID: 18858 RVA: 0x0017D6B8 File Offset: 0x0017B8B8
	// (set) Token: 0x060049AB RID: 18859 RVA: 0x0017D6C0 File Offset: 0x0017B8C0
	public Id Id { get; set; }

	// Token: 0x17000C18 RID: 3096
	// (get) Token: 0x060049AC RID: 18860 RVA: 0x0017D6CC File Offset: 0x0017B8CC
	// (set) Token: 0x060049AD RID: 18861 RVA: 0x0017D6D4 File Offset: 0x0017B8D4
	public string Username { get; set; }

	// Token: 0x17000C19 RID: 3097
	// (get) Token: 0x060049AE RID: 18862 RVA: 0x0017D6E0 File Offset: 0x0017B8E0
	// (set) Token: 0x060049AF RID: 18863 RVA: 0x0017D6E8 File Offset: 0x0017B8E8
	public string CharacterName { get; set; }

	// Token: 0x17000C1A RID: 3098
	// (get) Token: 0x060049B0 RID: 18864 RVA: 0x0017D6F4 File Offset: 0x0017B8F4
	// (set) Token: 0x060049B1 RID: 18865 RVA: 0x0017D6FC File Offset: 0x0017B8FC
	public int Level { get; set; }

	// Token: 0x17000C1B RID: 3099
	// (get) Token: 0x060049B2 RID: 18866 RVA: 0x0017D708 File Offset: 0x0017B908
	// (set) Token: 0x060049B3 RID: 18867 RVA: 0x0017D710 File Offset: 0x0017B910
	public bool IsFriend { get; set; }

	// Token: 0x17000C1C RID: 3100
	// (get) Token: 0x060049B4 RID: 18868 RVA: 0x0017D71C File Offset: 0x0017B91C
	public bool InParty
	{
		get
		{
			return PartyHandler.IsInParty && PartyHandler.Instance.FindPlaceInParty(this.Id) >= 0;
		}
	}

	// Token: 0x17000C1D RID: 3101
	// (get) Token: 0x060049B5 RID: 18869 RVA: 0x0017D74C File Offset: 0x0017B94C
	public bool IsGuildMember
	{
		get
		{
			GuildManager manager = Hub.Instance.GetManager<GuildManager>();
			return this.GuildId != null && manager != null && manager.CurrentGuild != null && this.GuildId == manager.CurrentGuild.Id;
		}
	}

	// Token: 0x17000C1E RID: 3102
	// (get) Token: 0x060049B6 RID: 18870 RVA: 0x0017D798 File Offset: 0x0017B998
	public bool IsPendingFriend
	{
		get
		{
			return BasicInfoHandler.Instance.IsPendingFriend(this.Id);
		}
	}

	// Token: 0x17000C1F RID: 3103
	// (get) Token: 0x060049B7 RID: 18871 RVA: 0x0017D7AC File Offset: 0x0017B9AC
	public bool IsReceivedPendingFriend
	{
		get
		{
			return BasicInfoHandler.Instance.IsReceivedPendingFriend(this.Id);
		}
	}

	// Token: 0x17000C20 RID: 3104
	// (get) Token: 0x060049B8 RID: 18872 RVA: 0x0017D7C0 File Offset: 0x0017B9C0
	// (set) Token: 0x060049B9 RID: 18873 RVA: 0x0017D7C8 File Offset: 0x0017B9C8
	public string GuildId { get; set; }

	// Token: 0x17000C21 RID: 3105
	// (get) Token: 0x060049BA RID: 18874 RVA: 0x0017D7D4 File Offset: 0x0017B9D4
	// (set) Token: 0x060049BB RID: 18875 RVA: 0x0017D7DC File Offset: 0x0017B9DC
	public Hashtable GuildEmblem { get; set; }

	// Token: 0x17000C22 RID: 3106
	// (get) Token: 0x060049BC RID: 18876 RVA: 0x0017D7E8 File Offset: 0x0017B9E8
	public int PlaceInParty
	{
		get
		{
			if (!PartyHandler.IsInParty)
			{
				return 0;
			}
			return PartyHandler.Instance.FindPlaceInParty(this.Id);
		}
	}
}
