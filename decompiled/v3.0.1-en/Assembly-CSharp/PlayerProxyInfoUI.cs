using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A4B RID: 2635
public class PlayerProxyInfoUI : MonoBehaviour
{
	// Token: 0x06005028 RID: 20520 RVA: 0x0019BCE4 File Offset: 0x00199EE4
	public void Initialize(TrackedProxyPlayer trackedProxyPlayer, OverworldPlayerInfo overworldInfo)
	{
		if (trackedProxyPlayer == null)
		{
			return;
		}
		TitleManager manager = Hub.Instance.GetManager<TitleManager>();
		TitleData titleData = manager.FindTitle(overworldInfo.CurrentTitleID);
		this.characterNameLabel.LiteralText = UIUtils.GetFormattedTitle(titleData, overworldInfo.Name, Color.white, Color.white, false);
		this.playerNameLabel.LiteralText = overworldInfo.PlayerName;
		this.heroPortrait.SetPlayerID(overworldInfo.Id);
		this.characterLevelLabel.LiteralText = trackedProxyPlayer.OverworldPlayerInfo.Level.ToString();
		if (!string.IsNullOrEmpty(trackedProxyPlayer.BasicInfo.GuildID))
		{
			this.emblem.SetEmblem(new GuildEmblem(trackedProxyPlayer.BasicInfo.GuildEmblem));
			this.emblem.SetGuildId(trackedProxyPlayer.BasicInfo.GuildID);
		}
		else
		{
			this.emblem.gameObject.SetActive(false);
		}
		ContextMenuHandler component = base.GetComponent<ContextMenuHandler>();
		bool isFriend = trackedProxyPlayer.BasicInfo.IsFriend;
		ContextMenuController.eContextMenuMode mode = (!isFriend) ? ContextMenuController.eContextMenuMode.FriendRequestListMenu : ContextMenuController.eContextMenuMode.FriendsListMenu;
		component.SetPlayerInfo(mode, new ContextMenuController.PlayerInfo(overworldInfo.Id, overworldInfo.PlayerName, trackedProxyPlayer.BasicInfo.GuildID));
	}

	// Token: 0x040054BC RID: 21692
	public PlayerIconLogic heroPortrait;

	// Token: 0x040054BD RID: 21693
	public UILabel characterNameLabel;

	// Token: 0x040054BE RID: 21694
	public UILabel playerNameLabel;

	// Token: 0x040054BF RID: 21695
	public UILabel characterLevelLabel;

	// Token: 0x040054C0 RID: 21696
	public GameObject joinButton;

	// Token: 0x040054C1 RID: 21697
	public UIButton buttonImage;

	// Token: 0x040054C2 RID: 21698
	public GuildEmblemUIController emblem;
}
