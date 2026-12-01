using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200093E RID: 2366
public class ChatTabUI : FusionScreenUI
{
	// Token: 0x17000BDD RID: 3037
	// (get) Token: 0x06004767 RID: 18279 RVA: 0x00170178 File Offset: 0x0016E378
	public override float BackgroundUIFadeTime
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000BDE RID: 3038
	// (get) Token: 0x06004768 RID: 18280 RVA: 0x00170180 File Offset: 0x0016E380
	public bool IsChatTabActive
	{
		get
		{
			return this._isActive;
		}
	}

	// Token: 0x06004769 RID: 18281 RVA: 0x00170188 File Offset: 0x0016E388
	public void OpenChatChannel(Id friendId)
	{
		this.OnChannelSelected(this.AddChannel(friendId));
	}

	// Token: 0x0600476A RID: 18282 RVA: 0x00170198 File Offset: 0x0016E398
	private void Awake()
	{
		ChatTabUI.instance = this;
		this._isActive = true;
		this._manager = Hub.Instance.GetManager<FusionChatManager>();
		this.globalChatChannel = new ChatChannel(eChatChannelType.Global, this.globalIcon, this.globalChannel, this.listedMessagePrefab.Value as GameObject);
		this.targetPanels.Add(this.globalChatChannel);
		this.globalChatChannel.onSelected = new System.Action<ChatChannel>(this.OnChannelSelected);
		this.guildChatChannel = new ChatChannel(eChatChannelType.Guild, this.guildIcon, this.guildChannel, this.listedMessagePrefab.Value as GameObject);
		this.targetPanels.Add(this.guildChatChannel);
		this.guildChatChannel.onSelected = new System.Action<ChatChannel>(this.OnChannelSelected);
		this.guildChatChannel.SetActive(false);
		this.partyChatChannel = new ChatChannel(eChatChannelType.Party, this.partyIcon, this.partyChannel, this.listedMessagePrefab.Value as GameObject);
		this.targetPanels.Add(this.partyChatChannel);
		this.partyChatChannel.onSelected = new System.Action<ChatChannel>(this.OnChannelSelected);
		this.partyChatChannel.SetActive(false);
		for (int i = 0; i < this.defaultPrivateChannels; i++)
		{
			this.AddChannel(Id.Null);
		}
		EventDelegate.Add(this.messageInput.onChange, new EventDelegate.Callback(this.OnChange));
		EventDelegate.Add(this.messageInput.onSubmit, new EventDelegate.Callback(this.OnSubmit));
		ChatChannel.requestNewChannel = delegate(Id id)
		{
			this.AddChannel(id);
			return true;
		};
		this.messageInput.characterLimit = ChatTabUI._maxCharactersInMessage;
		this._startChannel = this._manager.SelectedChannel;
		this._startId = this._manager.privateSelected;
		this.SelectChannel(eChatChannelType.Global, null);
	}

	// Token: 0x0600476B RID: 18283 RVA: 0x00170374 File Offset: 0x0016E574
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this._isActive = false;
		for (int i = 0; i < this.targetPanels.Count; i++)
		{
			this.targetPanels[i].Dispose();
		}
		EventDelegate.Remove(this.messageInput.onChange, new EventDelegate.Callback(this.OnChange));
		EventDelegate.Remove(this.messageInput.onSubmit, new EventDelegate.Callback(this.OnSubmit));
		this._manager.Unpause();
		UIWindowingSystem.Instance.CloseWindow(this.Window, false);
	}

	// Token: 0x0600476C RID: 18284 RVA: 0x00170414 File Offset: 0x0016E614
	private void RenderAllMessages()
	{
		foreach (ChatData chatData in this._manager.GetAllMessagesByTypes(FusionChatManager.VALID_CHAT_TYPES))
		{
			if (chatData is PartyChatData)
			{
				this.OnPartyChat(chatData as PartyChatData);
			}
			else if (chatData is GuildChatData)
			{
				this.OnGuildChat(chatData as GuildChatData);
			}
			else if (chatData is PrivateChatData)
			{
				PrivateChatData privateChatData = chatData as PrivateChatData;
				Id uid = (!(privateChatData.ToUserId != Hub.Instance.LoginManager.LocalUserId)) ? privateChatData.FromUserid : privateChatData.ToUserId;
				this.StartPrivateChat(uid);
				this.OnPrivateChat(privateChatData);
			}
			else if (chatData is GlobalChatData)
			{
				this.OnGlobalChat(chatData as GlobalChatData);
			}
		}
	}

	// Token: 0x0600476D RID: 18285 RVA: 0x00170524 File Offset: 0x0016E724
	public void OnEnable()
	{
		this._manager = Hub.Instance.GetManager<FusionChatManager>();
		FusionChatManager manager = this._manager;
		manager.OnGlobalChat = (EB.Action<GlobalChatData>)Delegate.Combine(manager.OnGlobalChat, new EB.Action<GlobalChatData>(this.OnGlobalChat));
		FusionChatManager manager2 = this._manager;
		manager2.OnPartyChat = (EB.Action<PartyChatData>)Delegate.Combine(manager2.OnPartyChat, new EB.Action<PartyChatData>(this.OnPartyChat));
		FusionChatManager manager3 = this._manager;
		manager3.OnPrivateChat = (EB.Action<PrivateChatData>)Delegate.Combine(manager3.OnPrivateChat, new EB.Action<PrivateChatData>(this.OnPrivateChat));
		FusionChatManager manager4 = this._manager;
		manager4.OnStartPrivateChat = (EB.Action<Id>)Delegate.Combine(manager4.OnStartPrivateChat, new EB.Action<Id>(this.OnStartPrivateChat));
		FusionChatManager manager5 = this._manager;
		manager5.OnChatMessage = (EB.Action<ChatData>)Delegate.Combine(manager5.OnChatMessage, new EB.Action<ChatData>(this.OnChatMessage));
		FusionChatManager manager6 = this._manager;
		manager6.OnGuildChat = (EB.Action<GuildChatData>)Delegate.Combine(manager6.OnGuildChat, new EB.Action<GuildChatData>(this.OnGuildChat));
		GuildManager manager7 = Hub.Instance.GetManager<GuildManager>();
		GuildManager guildManager = manager7;
		guildManager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Combine(guildManager.OnGuildInfoUpdate, new EB.Action<GuildData>(this.OnGuildInfoUpdate));
		this.OnGuildInfoUpdate(manager7.CurrentGuild);
		PartyHandler.Instance.LeftPartyEvent += this.OnLeftParty;
		PartyHandler.Instance.JoinedPartyEvent += this.OnJoinedParty;
		this.RenderAllMessages();
		this.SelectChannel(this._startChannel, this._startId);
	}

	// Token: 0x0600476E RID: 18286 RVA: 0x001706A8 File Offset: 0x0016E8A8
	public void OnDisable()
	{
		FusionChatManager manager = this._manager;
		manager.OnGlobalChat = (EB.Action<GlobalChatData>)Delegate.Remove(manager.OnGlobalChat, new EB.Action<GlobalChatData>(this.OnGlobalChat));
		FusionChatManager manager2 = this._manager;
		manager2.OnPartyChat = (EB.Action<PartyChatData>)Delegate.Remove(manager2.OnPartyChat, new EB.Action<PartyChatData>(this.OnPartyChat));
		FusionChatManager manager3 = this._manager;
		manager3.OnPrivateChat = (EB.Action<PrivateChatData>)Delegate.Remove(manager3.OnPrivateChat, new EB.Action<PrivateChatData>(this.OnPrivateChat));
		FusionChatManager manager4 = this._manager;
		manager4.OnStartPrivateChat = (EB.Action<Id>)Delegate.Remove(manager4.OnStartPrivateChat, new EB.Action<Id>(this.OnStartPrivateChat));
		FusionChatManager manager5 = this._manager;
		manager5.OnGuildChat = (EB.Action<GuildChatData>)Delegate.Remove(manager5.OnGuildChat, new EB.Action<GuildChatData>(this.OnGuildChat));
		FusionChatManager manager6 = this._manager;
		manager6.OnChatMessage = (EB.Action<ChatData>)Delegate.Remove(manager6.OnChatMessage, new EB.Action<ChatData>(this.OnChatMessage));
		GuildManager manager7 = Hub.Instance.GetManager<GuildManager>();
		GuildManager guildManager = manager7;
		guildManager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Remove(guildManager.OnGuildInfoUpdate, new EB.Action<GuildData>(this.OnGuildInfoUpdate));
		PartyHandler.Instance.LeftPartyEvent -= this.OnLeftParty;
		PartyHandler.Instance.JoinedPartyEvent -= this.OnJoinedParty;
	}

	// Token: 0x0600476F RID: 18287 RVA: 0x001707F8 File Offset: 0x0016E9F8
	public override void Show(bool isShowing, float uiFadeTime)
	{
		base.Show(isShowing, uiFadeTime);
	}

	// Token: 0x06004770 RID: 18288 RVA: 0x00170804 File Offset: 0x0016EA04
	public ChatChannel AddChannel(Id targetId)
	{
		GameObject gameObject = NGUITools.AddChild(this.iconsGrid.gameObject, this.privateChatChannelIconPrefab.Value as GameObject);
		ChatChannel chatChannel = new ChatChannel(eChatChannelType.Private, gameObject.GetComponent<ChatChannelIconUI>(), this.privateChannel, this.listedMessagePrefab.Value as GameObject);
		chatChannel.SetActive(false);
		this.targetPanels.Add(chatChannel);
		if (targetId != Id.Null)
		{
			chatChannel.SetID(targetId);
		}
		chatChannel.onSelected = new System.Action<ChatChannel>(this.OnChannelSelected);
		chatChannel.onClosed = new System.Action<ChatChannel>(this.OnChannelClosed);
		this.iconsGrid.Reposition();
		return chatChannel;
	}

	// Token: 0x06004771 RID: 18289 RVA: 0x001708B0 File Offset: 0x0016EAB0
	public eChatChannelType GetCurrentChannel()
	{
		return this._currentChatChannel.ChannelType;
	}

	// Token: 0x06004772 RID: 18290 RVA: 0x001708C0 File Offset: 0x0016EAC0
	private void OnChatMessage(ChatData message)
	{
		this.ClearChannelNotifications(this._currentChatChannel);
	}

	// Token: 0x06004773 RID: 18291 RVA: 0x001708D0 File Offset: 0x0016EAD0
	private void ClearChannelNotifications(ChatChannel channel)
	{
		if (channel.ChannelType == eChatChannelType.Private)
		{
			this._manager.ClearNotifications(channel.ChannelID);
		}
		else
		{
			this._manager.ClearNotifications(channel.ChannelType);
		}
	}

	// Token: 0x06004774 RID: 18292 RVA: 0x00170910 File Offset: 0x0016EB10
	private void OnChannelSelected(ChatChannel channel)
	{
		if (channel == null || channel == this._currentChatChannel)
		{
			return;
		}
		this._manager.Unpause();
		this._manager.privateSelected = ((channel.ChannelType != eChatChannelType.Private) ? null : channel.ChannelID);
		this._manager.SelectedChannel = channel.ChannelType;
		ChatChannel lastChannel = this._currentChatChannel;
		base.PushStackAction(delegate
		{
			this.OnChannelSelected(lastChannel);
		});
		int num = -1;
		if (this._currentChatChannel != null)
		{
			num = this._currentChatChannel.GetDepth();
			this._currentChatChannel.SetActive(false);
		}
		this.ClearChannelNotifications(channel);
		this._currentChatChannel = channel;
		this._currentChatChannel.SetActive(true);
		if (num != -1)
		{
			this._currentChatChannel.SetDepth(num);
		}
		this.RefreshChatButtons();
	}

	// Token: 0x06004775 RID: 18293 RVA: 0x001709F4 File Offset: 0x0016EBF4
	private void OnChannelClosed(ChatChannel channel)
	{
		if (channel == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < this.targetPanels.Count; i++)
		{
			if (this.targetPanels[i] == channel)
			{
				if (i > this.defaultPrivateChannels)
				{
					flag = true;
				}
				break;
			}
		}
		this._manager.RemoveMessagesFromChannel(channel);
		if (flag)
		{
			this.targetPanels.Remove(channel);
			channel.Remove();
			this.iconsGrid.Reposition();
		}
		else
		{
			channel.SetID(Id.Null);
		}
		this.RefreshChatButtons();
	}

	// Token: 0x06004776 RID: 18294 RVA: 0x00170A94 File Offset: 0x0016EC94
	private void RefreshChatButtons()
	{
		if (this == null || this._currentChatChannel == null)
		{
			return;
		}
		bool flag = this.CheckChatCondition();
		this.messageInput.GetComponent<BoxCollider>().enabled = flag;
		this.submitBtn.isEnabled = flag;
		UILabel componentInChildren = this.messageInput.GetComponentInChildren<UILabel>();
		componentInChildren.alpha = ((!flag) ? 0.5f : 1f);
		switch (this._currentChatChannel.ChannelType)
		{
		case eChatChannelType.Global:
			componentInChildren.text = "ID_UIPREFAB_Enter_message";
			break;
		case eChatChannelType.Party:
			componentInChildren.text = "ID_UICHAT_ENTER_PARTY_MESSAGE";
			break;
		case eChatChannelType.Private:
			componentInChildren.text = "ID_UICHAT_ENTER_PRIVATE_MESSAGE";
			break;
		case eChatChannelType.Guild:
			componentInChildren.text = "ID_UICHAT_ENTER_GUILD_MESSAGE";
			break;
		}
		if (this._currentChatChannel.ChannelType == eChatChannelType.Guild)
		{
			this.guildButton.SetActive(!GameStateManager.Instance.IsInDungeon);
		}
	}

	// Token: 0x06004777 RID: 18295 RVA: 0x00170B98 File Offset: 0x0016ED98
	private bool CheckChatCondition()
	{
		bool result = true;
		switch (this._currentChatChannel.ChannelType)
		{
		case eChatChannelType.Global:
			result = true;
			break;
		case eChatChannelType.Party:
			result = PartyHandler.IsInParty;
			break;
		case eChatChannelType.Private:
			result = (this._currentChatChannel.ChannelID != Id.Null);
			break;
		case eChatChannelType.Guild:
			result = this._isInGuild;
			break;
		}
		return result;
	}

	// Token: 0x06004778 RID: 18296 RVA: 0x00170C0C File Offset: 0x0016EE0C
	public void OnChange()
	{
		if (this.messageInput.value == string.Empty)
		{
			return;
		}
		this.messageInput.value = StringUtils.RemoveEmoji(this.messageInput.value);
	}

	// Token: 0x06004779 RID: 18297 RVA: 0x00170C50 File Offset: 0x0016EE50
	public void OnSubmit()
	{
		if (this.messageInput.value == string.Empty)
		{
			return;
		}
		string text = StringUtils.RemoveEmoji(this.messageInput.value);
		UICamera.selectedObject = null;
		this.messageInput.value = string.Empty;
		if (text.Trim() == string.Empty)
		{
			return;
		}
		switch (this._currentChatChannel.ChannelType)
		{
		case eChatChannelType.Global:
			this._manager.SpeakToGlobal(text, null, null);
			break;
		case eChatChannelType.Party:
			this._manager.SpeakToParty(text);
			break;
		case eChatChannelType.Private:
			this._manager.SpeakToPerson(this._currentChatChannel.ChannelID, text);
			break;
		case eChatChannelType.Guild:
			this._manager.SpeakToGuild(text);
			break;
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_ChatEnter, true);
	}

	// Token: 0x0600477A RID: 18298 RVA: 0x00170D3C File Offset: 0x0016EF3C
	public void SelectChannel(eChatChannelType targetType, Id id = null)
	{
		switch (targetType)
		{
		case eChatChannelType.Global:
			this.OnChannelSelected(this.globalChatChannel);
			break;
		case eChatChannelType.Party:
			this.OnChannelSelected(this.partyChatChannel);
			break;
		case eChatChannelType.Private:
			foreach (ChatChannel chatChannel in this.targetPanels)
			{
				if (chatChannel.ChannelType == eChatChannelType.Private && chatChannel.ChannelID == id)
				{
					this.OnChannelSelected(chatChannel);
					break;
				}
			}
			break;
		case eChatChannelType.Guild:
			this.OnChannelSelected(this.guildChatChannel);
			break;
		}
	}

	// Token: 0x0600477B RID: 18299 RVA: 0x00170E1C File Offset: 0x0016F01C
	private void OnGlobalChat(GlobalChatData data)
	{
		if (data == null)
		{
			DebugSystem.LogError("Global Chat data is NULL!");
			return;
		}
		this.globalChatChannel.OnChat(data);
	}

	// Token: 0x0600477C RID: 18300 RVA: 0x00170E3C File Offset: 0x0016F03C
	private void OnGuildChat(GuildChatData data)
	{
		if (data == null)
		{
			DebugSystem.LogError("Guild Chat data is NULL!");
			return;
		}
		if (data.FromUserid != Hub.Instance.LoginManager.LocalUserId && !this._isActive)
		{
			this.SetRecentlyNotifiedChannel(this.guildChatChannel);
		}
		this.guildChatChannel.OnChat(data);
	}

	// Token: 0x0600477D RID: 18301 RVA: 0x00170E9C File Offset: 0x0016F09C
	private void OnPartyChat(PartyChatData data)
	{
		if (data == null)
		{
			DebugSystem.LogError("Party Chat data is NULL!");
			return;
		}
		if (data.FromUserid != Hub.Instance.LoginManager.LocalUserId && !this._isActive)
		{
			this.SetRecentlyNotifiedChannel(this.partyChatChannel);
		}
		this.partyChatChannel.OnChat(data);
	}

	// Token: 0x0600477E RID: 18302 RVA: 0x00170EFC File Offset: 0x0016F0FC
	private void OnLeftParty(PartyInfoData data)
	{
		if (this._isInParty)
		{
			this.partyChatChannel.AddDivider(this.dividerPrefab.Value as GameObject, "ID_UICHAT_PARTYENDED");
		}
		this._isInParty = false;
		if (this._currentChatChannel.ChannelType == eChatChannelType.Party)
		{
			this.RefreshChatButtons();
		}
	}

	// Token: 0x0600477F RID: 18303 RVA: 0x00170F54 File Offset: 0x0016F154
	private void OnJoinedParty(PartyInfoData data)
	{
		this._isInParty = true;
		this.partyChatChannel.AddDivider(this.dividerPrefab.Value as GameObject, "ID_UICHAT_PARTYSTARTED");
		if (this._currentChatChannel.ChannelType == eChatChannelType.Party)
		{
			this.RefreshChatButtons();
		}
	}

	// Token: 0x06004780 RID: 18304 RVA: 0x00170FA0 File Offset: 0x0016F1A0
	private void OnGuildInfoUpdate(GuildData guildData)
	{
		if (this == null || this._currentChatChannel == null)
		{
			return;
		}
		bool flag = true;
		if (this._isInGuild && guildData == null)
		{
			this.guildChatChannel.AddDivider(this.dividerPrefab.Value as GameObject, "ID_UICHAT_GUILDENDED");
			this._isInGuild = false;
		}
		else if (!this._isInGuild && guildData != null)
		{
			this.guildChatChannel.AddDivider(this.dividerPrefab.Value as GameObject, "ID_UICHAT_GUILDSTARTED");
			this._isInGuild = true;
		}
		else
		{
			flag = false;
		}
		if (flag && this._currentChatChannel.ChannelType == eChatChannelType.Guild)
		{
			this.RefreshChatButtons();
		}
	}

	// Token: 0x06004781 RID: 18305 RVA: 0x00171060 File Offset: 0x0016F260
	private void OnPrivateChat(PrivateChatData data)
	{
		if (data == null)
		{
			DebugSystem.LogError("Private Chat data is NULL!");
			return;
		}
		if (data.FromUserid != Hub.Instance.LoginManager.LocalUserId)
		{
			ChatChannel chatChannel = this.GetPrivateChannel(data.FromUserid);
			if (chatChannel == null)
			{
				chatChannel = this.StartPrivateChat(data.FromUserid);
			}
			chatChannel.OnChat(data);
			if (!this._isActive)
			{
				this.SetRecentlyNotifiedChannel(chatChannel);
			}
			this.RefreshChatButtons();
		}
		else
		{
			ChatChannel chatChannel2 = this.GetPrivateChannel(data.ToUserId);
			if (chatChannel2 != null)
			{
				chatChannel2.OnChat(data);
			}
		}
	}

	// Token: 0x06004782 RID: 18306 RVA: 0x001710FC File Offset: 0x0016F2FC
	private void OnStartPrivateChat(Id uid)
	{
		this.StartPrivateChat(uid);
	}

	// Token: 0x06004783 RID: 18307 RVA: 0x00171108 File Offset: 0x0016F308
	private ChatChannel StartPrivateChat(Id uid)
	{
		ChatChannel chatChannel = this.GetPrivateChannel(uid);
		if (chatChannel != null)
		{
			return chatChannel;
		}
		chatChannel = this.GetFreePrivateChannel();
		if (chatChannel != null)
		{
			chatChannel.SetID(uid);
		}
		if (chatChannel == null)
		{
			chatChannel = this.AddChannel(uid);
		}
		return chatChannel;
	}

	// Token: 0x06004784 RID: 18308 RVA: 0x00171148 File Offset: 0x0016F348
	private ChatChannel GetPrivateChannel(Id userId)
	{
		for (int i = 0; i < this.targetPanels.Count; i++)
		{
			if (this.targetPanels[i].ChannelType == eChatChannelType.Private && this.targetPanels[i].ChannelID == userId)
			{
				return this.targetPanels[i];
			}
		}
		return null;
	}

	// Token: 0x06004785 RID: 18309 RVA: 0x001711B4 File Offset: 0x0016F3B4
	private ChatChannel GetFreePrivateChannel()
	{
		for (int i = 0; i < this.targetPanels.Count; i++)
		{
			if (this.targetPanels[i].ChannelType == eChatChannelType.Private && this.targetPanels[i].ChannelID == Id.Null)
			{
				return this.targetPanels[i];
			}
		}
		return null;
	}

	// Token: 0x06004786 RID: 18310 RVA: 0x00171224 File Offset: 0x0016F424
	private void SetRecentlyNotifiedChannel(ChatChannel channel)
	{
		if (this._recentlyNotifiedChannel == channel)
		{
			return;
		}
		if (this._recentlyNotifiedChannel == null)
		{
			this._recentlyNotifiedChannel = channel;
		}
		else if (this._recentlyNotifiedChannel.ChannelType == eChatChannelType.Private)
		{
			this._recentlyNotifiedChannel = channel;
		}
		this.OnChannelSelected(this._recentlyNotifiedChannel);
	}

	// Token: 0x06004787 RID: 18311 RVA: 0x0017127C File Offset: 0x0016F47C
	public void OnMultiplayerClick()
	{
		if (!GameStateManager.Instance.IsInDungeon)
		{
			UnityEngine.Debug.LogWarning("Not implemented.");
		}
	}

	// Token: 0x06004788 RID: 18312 RVA: 0x0017129C File Offset: 0x0016F49C
	public void OnGuildClick()
	{
		UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Guild/UI_Guild_Container", UIHierarchyHelper.eUIType.None, null, false);
	}

	// Token: 0x04004CB8 RID: 19640
	public UIInput messageInput;

	// Token: 0x04004CB9 RID: 19641
	public UIButton submitBtn;

	// Token: 0x04004CBA RID: 19642
	public UIPanel chatPanel;

	// Token: 0x04004CBB RID: 19643
	public UIPanel iconsPanel;

	// Token: 0x04004CBC RID: 19644
	public UIGrid iconsGrid;

	// Token: 0x04004CBD RID: 19645
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference privateChatChannelIconPrefab;

	// Token: 0x04004CBE RID: 19646
	public GameObject guildButton;

	// Token: 0x04004CBF RID: 19647
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference listedMessagePrefab;

	// Token: 0x04004CC0 RID: 19648
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference dividerPrefab;

	// Token: 0x04004CC1 RID: 19649
	public ChatTargetPanelUI globalChannel;

	// Token: 0x04004CC2 RID: 19650
	public ChatChannelIconUI globalIcon;

	// Token: 0x04004CC3 RID: 19651
	private ChatChannel globalChatChannel;

	// Token: 0x04004CC4 RID: 19652
	public ChatTargetPanelUI guildChannel;

	// Token: 0x04004CC5 RID: 19653
	public ChatChannelIconUI guildIcon;

	// Token: 0x04004CC6 RID: 19654
	private ChatChannel guildChatChannel;

	// Token: 0x04004CC7 RID: 19655
	public ChatTargetPanelUI partyChannel;

	// Token: 0x04004CC8 RID: 19656
	public ChatChannelIconUI partyIcon;

	// Token: 0x04004CC9 RID: 19657
	private ChatChannel partyChatChannel;

	// Token: 0x04004CCA RID: 19658
	public ChatTargetPanelUI privateChannel;

	// Token: 0x04004CCB RID: 19659
	public int defaultPrivateChannels;

	// Token: 0x04004CCC RID: 19660
	private List<ChatChannel> targetPanels = new List<ChatChannel>();

	// Token: 0x04004CCD RID: 19661
	private ChatChannel _currentChatChannel;

	// Token: 0x04004CCE RID: 19662
	private FusionChatManager _manager;

	// Token: 0x04004CCF RID: 19663
	private bool _isActive;

	// Token: 0x04004CD0 RID: 19664
	private bool _isInParty;

	// Token: 0x04004CD1 RID: 19665
	private bool _isInGuild;

	// Token: 0x04004CD2 RID: 19666
	private ChatChannel _recentlyNotifiedChannel;

	// Token: 0x04004CD3 RID: 19667
	private static int _maxCharactersInMessage = 80;

	// Token: 0x04004CD4 RID: 19668
	private eChatChannelType _startChannel;

	// Token: 0x04004CD5 RID: 19669
	private Id _startId;

	// Token: 0x04004CD6 RID: 19670
	public static ChatTabUI instance;
}
