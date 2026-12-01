using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200093C RID: 2364
public class ChatChannel
{
	// Token: 0x06004744 RID: 18244 RVA: 0x0016F7EC File Offset: 0x0016D9EC
	public ChatChannel(eChatChannelType type, ChatChannelIconUI channelIcon, ChatTargetPanelUI contentsPanel, GameObject listedMessagePrefab)
	{
		this.ChannelType = type;
		this._manager = Hub.Instance.GetManager<FusionChatManager>();
		this._contentsPanel = contentsPanel;
		this._listedMessagePrefab = listedMessagePrefab;
		this._channelIcon = channelIcon;
		this._channelIcon.onSelected = new Action(this.OnSelected);
		this._channelIcon.SetUnreadCount(this.UnreadMessageCount);
		ProfileManager.Instance.onPlayerMuted += this.OnPlayerMuted;
	}

	// Token: 0x17000BDA RID: 3034
	// (get) Token: 0x06004746 RID: 18246 RVA: 0x0016F88C File Offset: 0x0016DA8C
	// (set) Token: 0x06004747 RID: 18247 RVA: 0x0016F894 File Offset: 0x0016DA94
	public Id ChannelID { get; private set; }

	// Token: 0x17000BDB RID: 3035
	// (get) Token: 0x06004748 RID: 18248 RVA: 0x0016F8A0 File Offset: 0x0016DAA0
	// (set) Token: 0x06004749 RID: 18249 RVA: 0x0016F8A8 File Offset: 0x0016DAA8
	public eChatChannelType ChannelType { get; private set; }

	// Token: 0x17000BDC RID: 3036
	// (get) Token: 0x0600474A RID: 18250 RVA: 0x0016F8B4 File Offset: 0x0016DAB4
	private int UnreadMessageCount
	{
		get
		{
			if (this.ChannelType == eChatChannelType.Private)
			{
				return this._manager.TotalNotifications(this.ChannelID);
			}
			return this._manager.TotalNotifications(this.ChannelType);
		}
	}

	// Token: 0x0600474B RID: 18251 RVA: 0x0016F8F0 File Offset: 0x0016DAF0
	public void SetID(Id id)
	{
		if (this.ChannelType == eChatChannelType.Private)
		{
			this.ChannelID = id;
			this._channelIcon.SetIcon(id);
			if (this._isActive)
			{
				foreach (object obj in this._contentsPanel.contentsTable.transform)
				{
					Transform transform = (Transform)obj;
					UnityEngine.Object.Destroy(transform.gameObject);
				}
				this._contentsPanel.SetChatChannel(this);
				this.previousChats.Clear();
			}
		}
	}

	// Token: 0x0600474C RID: 18252 RVA: 0x0016F9B0 File Offset: 0x0016DBB0
	public void SetActive(bool isActive)
	{
		bool flag = isActive != this._isActive;
		this._isActive = isActive;
		this._channelIcon.SetActive(this._isActive);
		this._channelIcon.SetUnreadCount(this.UnreadMessageCount);
		if (flag)
		{
			this._contentsPanel.SetActive(this._isActive);
		}
		if (this._isActive)
		{
			if (flag)
			{
				this._contentsPanel.SetChatChannel(this);
				if (this._contentsPanel.shouldReusePanel)
				{
					foreach (ChatData data in this.previousChats)
					{
						this.AddMessageToPanel(this.CreateChatMessageUI(data));
					}
				}
			}
		}
		else if (flag && this._contentsPanel.shouldReusePanel)
		{
			foreach (object obj in this._contentsPanel.contentsTable.transform)
			{
				Transform transform = (Transform)obj;
				UnityEngine.Object.Destroy(transform.gameObject);
			}
		}
	}

	// Token: 0x0600474D RID: 18253 RVA: 0x0016FB24 File Offset: 0x0016DD24
	public int GetDepth()
	{
		return this._contentsPanel.scrollViewPanel.depth;
	}

	// Token: 0x0600474E RID: 18254 RVA: 0x0016FB38 File Offset: 0x0016DD38
	public void SetDepth(int depth)
	{
		this._contentsPanel.scrollViewPanel.depth = depth;
	}

	// Token: 0x0600474F RID: 18255 RVA: 0x0016FB4C File Offset: 0x0016DD4C
	public void OnChat(ChatData data)
	{
		if (this._isActive || !this._contentsPanel.shouldReusePanel)
		{
			this.AddMessageToPanel(this.CreateChatMessageUI(data));
		}
		this._channelIcon.SetUnreadCount(this.UnreadMessageCount);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_ChatReceived, true);
		this.previousChats.Add(data);
		if (this.previousChats.Count > 30)
		{
			this.previousChats.RemoveAt(0);
		}
	}

	// Token: 0x06004750 RID: 18256 RVA: 0x0016FBC8 File Offset: 0x0016DDC8
	public void AddDivider(GameObject prefab, string message)
	{
		if (this._contentsPanel != null)
		{
			GameObject gameObject = NGUITools.AddChild(this._contentsPanel.gameObject, prefab);
			ListedChatTitleBarUI component = gameObject.GetComponent<ListedChatTitleBarUI>();
			component.SetInfo(message);
			this.AddMessageToPanel(gameObject);
		}
	}

	// Token: 0x06004751 RID: 18257 RVA: 0x0016FC10 File Offset: 0x0016DE10
	public void OnTweenEnded()
	{
		this._contentsPanel.OnTweenEnded();
	}

	// Token: 0x06004752 RID: 18258 RVA: 0x0016FC20 File Offset: 0x0016DE20
	private void AddMessage(ListedChatMessageModel model)
	{
		this.AddMessageToPanel(this.CreateChatMessageUI(model));
	}

	// Token: 0x06004753 RID: 18259 RVA: 0x0016FC30 File Offset: 0x0016DE30
	private void AddMessageToPanel(GameObject go)
	{
		this._contentsPanel.AddMessage(go);
	}

	// Token: 0x06004754 RID: 18260 RVA: 0x0016FC40 File Offset: 0x0016DE40
	public void Dispose()
	{
		if (this._channelIcon != null)
		{
			UnityEngine.Object.Destroy(this._channelIcon.gameObject);
		}
		if (this._contentsPanel != null)
		{
			UnityEngine.Object.Destroy(this._contentsPanel.gameObject);
		}
		ProfileManager.Instance.onPlayerMuted -= this.OnPlayerMuted;
	}

	// Token: 0x06004755 RID: 18261 RVA: 0x0016FCA8 File Offset: 0x0016DEA8
	public bool ShouldShowInfoPanel()
	{
		if (this.ChannelType == eChatChannelType.Private)
		{
			return this.ChannelID == Id.Null;
		}
		if (this.ChannelType == eChatChannelType.Party)
		{
			return this._contentsPanel.contentsTable.transform.childCount == 0 && !PartyHandler.IsInParty;
		}
		return this.ChannelType != eChatChannelType.Guild || (this._contentsPanel.contentsTable.transform.childCount == 0 && Hub.Instance.GetManager<GuildManager>().CurrentGuild == null && GlobalUIData.Instance.uiHudElementModels[20].EvaluateConditions());
	}

	// Token: 0x06004756 RID: 18262 RVA: 0x0016FD5C File Offset: 0x0016DF5C
	public void OnActionButton()
	{
		if (this.onClosed != null)
		{
			this.onClosed(this);
		}
	}

	// Token: 0x06004757 RID: 18263 RVA: 0x0016FD78 File Offset: 0x0016DF78
	public bool IsActionButtonEnabled()
	{
		return this.ChannelType == eChatChannelType.Private && this.ChannelID != Id.Null;
	}

	// Token: 0x06004758 RID: 18264 RVA: 0x0016FD98 File Offset: 0x0016DF98
	public void Remove()
	{
		UnityEngine.Object.Destroy(this._channelIcon);
	}

	// Token: 0x06004759 RID: 18265 RVA: 0x0016FDA8 File Offset: 0x0016DFA8
	private static void OnPrivateChat(PrivateChatData data)
	{
		if (ChatChannel._idToChannel.ContainsKey(data.FromUserid) || (ChatChannel.requestNewChannel != null && ChatChannel.requestNewChannel(data.FromUserid)))
		{
			ChatChannel._idToChannel[data.FromUserid].OnChat(data);
		}
	}

	// Token: 0x0600475A RID: 18266 RVA: 0x0016FE00 File Offset: 0x0016E000
	private void OnSelected()
	{
		if (this.onSelected != null)
		{
			this.onSelected(this);
		}
	}

	// Token: 0x0600475B RID: 18267 RVA: 0x0016FE1C File Offset: 0x0016E01C
	private void OnPlayerMuted(Id id)
	{
		if (!this._isActive)
		{
			this.previousChats.RemoveAll((ChatData data) => data.FromUserid == id);
		}
		else
		{
			this._contentsPanel.RemoveMessagesFrom(id);
		}
	}

	// Token: 0x0600475C RID: 18268 RVA: 0x0016FE70 File Offset: 0x0016E070
	private string GetTimestamp()
	{
		return DateTime.Now.ToString("h:mm tt");
	}

	// Token: 0x0600475D RID: 18269 RVA: 0x0016FE90 File Offset: 0x0016E090
	private GameObject CreateChatMessageUI(ChatData data)
	{
		ListedChatMessageModel listedChatMessageModel = new ListedChatMessageModel();
		if (data.IsChatSpiritAnnouncement)
		{
			string formattedChatSpiritAnnouncementString = ChatAnnouncementUI.GetFormattedChatSpiritAnnouncementString(data);
			if (!string.IsNullOrEmpty(formattedChatSpiritAnnouncementString))
			{
				this.SetChatSpiritAnnouncementUI(listedChatMessageModel, formattedChatSpiritAnnouncementString);
			}
		}
		else
		{
			listedChatMessageModel.message = data.Message;
			listedChatMessageModel.userName = data.FromName;
			listedChatMessageModel.heroName = data.CharacterName;
			listedChatMessageModel.guildId = data.GuildId;
			listedChatMessageModel.guildEmblem = new GuildEmblem(data.GuildEmblem);
		}
		listedChatMessageModel.timestamp = data.TimeStamp;
		listedChatMessageModel.heroLevel = data.CharacterLevel;
		listedChatMessageModel.playerId = data.FromUserid;
		return this.CreateChatMessageUI(listedChatMessageModel);
	}

	// Token: 0x0600475E RID: 18270 RVA: 0x0016FF3C File Offset: 0x0016E13C
	private void SetChatSpiritAnnouncementUI(ListedChatMessageModel messageModel, string message)
	{
		messageModel.announcement = true;
		messageModel.message = message;
		messageModel.userName = GlobalStringData.GetLocalizedString("ID_UI_ADMIN_MESSAGE", true);
		messageModel.heroName = GlobalStringData.GetLocalizedString("ID_AUTOGEN_DISPLAYNAME_Brask", true);
		messageModel.heroColor = new Color?(GlobalUIData.Instance.relicMerchantTextColor);
		messageModel.guildId = string.Empty;
	}

	// Token: 0x0600475F RID: 18271 RVA: 0x0016FF9C File Offset: 0x0016E19C
	private GameObject CreateChatMessageUI(ListedChatMessageModel model)
	{
		if (!model.CanDisplay)
		{
			return null;
		}
		GameObject gameObject = NGUITools.AddChild(this._contentsPanel.gameObject, this._listedMessagePrefab);
		ListedChatMessageUI component = gameObject.GetComponent<ListedChatMessageUI>();
		component.SetMessageInfo(model);
		return gameObject;
	}

	// Token: 0x04004CA2 RID: 19618
	public static ChatChannel.RequestNewChannel requestNewChannel = null;

	// Token: 0x04004CA3 RID: 19619
	public Action<ChatChannel> onSelected;

	// Token: 0x04004CA4 RID: 19620
	public Action<ChatChannel> onClosed;

	// Token: 0x04004CA5 RID: 19621
	private ChatChannelIconUI _channelIcon;

	// Token: 0x04004CA6 RID: 19622
	private ChatTargetPanelUI _contentsPanel;

	// Token: 0x04004CA7 RID: 19623
	private GameObject _listedMessagePrefab;

	// Token: 0x04004CA8 RID: 19624
	private bool _isActive;

	// Token: 0x04004CA9 RID: 19625
	private FusionChatManager _manager;

	// Token: 0x04004CAA RID: 19626
	public List<ChatData> previousChats = new List<ChatData>();

	// Token: 0x04004CAB RID: 19627
	private static Dictionary<Id, ChatChannel> _idToChannel = new Dictionary<Id, ChatChannel>();

	// Token: 0x02000BA6 RID: 2982
	// (Invoke) Token: 0x060059D4 RID: 22996
	public delegate bool RequestNewChannel(Id id);
}
