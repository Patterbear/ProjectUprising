using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020008A7 RID: 2215
	public class FusionChatManager : SubSystem
	{
		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x0600417E RID: 16766 RVA: 0x001594B8 File Offset: 0x001576B8
		public bool HasGlobalNotifications
		{
			get
			{
				return this.hasGlobalNotifications;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x0600417F RID: 16767 RVA: 0x001594C0 File Offset: 0x001576C0
		// (set) Token: 0x06004180 RID: 16768 RVA: 0x001594C8 File Offset: 0x001576C8
		public eChatChannelType SelectedChannel
		{
			get
			{
				return this.selectedChannel;
			}
			set
			{
				this.selectedChannel = value;
				if (this.OnChannelSelected != null)
				{
					this.OnChannelSelected(value);
				}
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06004181 RID: 16769 RVA: 0x001594E8 File Offset: 0x001576E8
		// (set) Token: 0x06004182 RID: 16770 RVA: 0x001594F0 File Offset: 0x001576F0
		public bool paused { get; protected set; }

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06004183 RID: 16771 RVA: 0x001594FC File Offset: 0x001576FC
		// (set) Token: 0x06004184 RID: 16772 RVA: 0x00159504 File Offset: 0x00157704
		public eChatChannelType pausedChannel { get; protected set; }

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06004185 RID: 16773 RVA: 0x00159510 File Offset: 0x00157710
		public bool HasNotifications
		{
			get
			{
				foreach (object obj in this.publicNotifications)
				{
					if ((int)((DictionaryEntry)obj).Value > 0)
					{
						return true;
					}
				}
				foreach (object obj2 in this.privateNotifications)
				{
					if ((int)((DictionaryEntry)obj2).Value > 0)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06004186 RID: 16774 RVA: 0x00159610 File Offset: 0x00157810
		public override void Initialize(Config config)
		{
			this.SetGlobalNotifications(false);
			this.messages = new List<ChatData>();
			this.queuedMessages = new List<QueuedChatItem>();
			this.publicNotifications = new Hashtable();
			foreach (eChatChannelType eChatChannelType in this.publicCategories)
			{
				this.publicNotifications.Add(eChatChannelType, 0);
			}
			this.privateNotifications = new Hashtable();
			ChatListenerFusion chatListenerFusion = (ChatListenerFusion)base.Hub.Config.ChatConfig.Listener;
			chatListenerFusion.OnNewChatItem += this.OnNewChatItem;
			chatListenerFusion.OnSocketConnected += this.OnSparxChatSocketConnected;
			chatListenerFusion.OnSocketDisconnected += this.OnSparxChatSocketDisconnected;
			this.SelectedChannel = eChatChannelType.Global;
		}

		// Token: 0x06004187 RID: 16775 RVA: 0x001596E0 File Offset: 0x001578E0
		public override void Connect()
		{
			if (this.messages != null)
			{
				this.messages.Clear();
			}
			this._guildManager = base.Hub.GetManager<GuildManager>();
			this._partyManager = base.Hub.GetManager<PartyManager>();
			this._sparxChatManager = base.Hub.GetManager<ChatManager>();
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x00159740 File Offset: 0x00157940
		public override void Disconnect(bool isLogout)
		{
			this._joiningRooms.Clear();
			this._joinedRooms.Clear();
			this._sparxChatManagerConnected = false;
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x00159760 File Offset: 0x00157960
		private string GetGuildRoomName(GuildData guildData)
		{
			return "fus-gud-" + guildData.Id;
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x00159774 File Offset: 0x00157974
		private string GetPartyRoomName(PartyInfoData partyInfo)
		{
			return "fus-pty-" + partyInfo.PartyId;
		}

		// Token: 0x0600418B RID: 16779 RVA: 0x00159788 File Offset: 0x00157988
		private string GetPrivateRoomName(Id otherUserId)
		{
			Id localUserId = Hub.Instance.LoginManager.LocalUserId;
			string str = string.Empty;
			if (localUserId.Value < otherUserId.Value)
			{
				str = localUserId.Value + "_" + otherUserId.Value;
			}
			else
			{
				str = otherUserId.Value + "_" + localUserId.Value;
			}
			return "fus-pvt-" + str;
		}

		// Token: 0x0600418C RID: 16780 RVA: 0x00159810 File Offset: 0x00157A10
		public void Pause(eChatChannelType channel)
		{
			if (this.isDequeueingMessages || this.paused)
			{
				return;
			}
			this.pausedChannel = channel;
			this.paused = true;
		}

		// Token: 0x0600418D RID: 16781 RVA: 0x00159838 File Offset: 0x00157A38
		public void Unpause()
		{
			if (this.isDequeueingMessages || !this.paused)
			{
				return;
			}
			base.StartCoroutine(this.DequeueMessages());
		}

		// Token: 0x0600418E RID: 16782 RVA: 0x0015986C File Offset: 0x00157A6C
		private IEnumerator DequeueMessages()
		{
			this.isDequeueingMessages = true;
			float delay = (this.queuedMessages.Count < 30) ? 0.25f : 0f;
			QueuedChatItem message = null;
			while (this.queuedMessages.Count > 0)
			{
				if (delay > 0f)
				{
					yield return new WaitForSeconds(delay);
				}
				message = this.queuedMessages[0];
				this.ProcessChatItem(message.item, message.channelType, true);
				this.queuedMessages.RemoveAt(0);
			}
			bool paused = false;
			this.paused = paused;
			this.isDequeueingMessages = paused;
			this.pausedChannel = eChatChannelType.Unknown;
			yield break;
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x00159888 File Offset: 0x00157A88
		public void SubscribeGuildRoom(GuildData guildData)
		{
			if (guildData == null)
			{
				return;
			}
			this.SubscribeRoom(this.GetGuildRoomName(guildData), eChatChannelType.Guild.ToString());
		}

		// Token: 0x06004190 RID: 16784 RVA: 0x001598AC File Offset: 0x00157AAC
		public void UnsubscribeGuildRoom(GuildData guildData)
		{
			if (guildData == null)
			{
				return;
			}
			this.UnsubscribeRoom(this.GetGuildRoomName(guildData));
		}

		// Token: 0x06004191 RID: 16785 RVA: 0x001598C4 File Offset: 0x00157AC4
		public void SubscribePartyRoom(PartyInfoData partyInfo)
		{
			if (partyInfo == null)
			{
				return;
			}
			this.SubscribeRoom(this.GetPartyRoomName(partyInfo), eChatChannelType.Party.ToString());
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x001598E8 File Offset: 0x00157AE8
		public void UnsubscribePartyRoom(PartyInfoData partyInfo)
		{
			if (partyInfo == null)
			{
				return;
			}
			this.UnsubscribeRoom(this.GetPartyRoomName(partyInfo));
		}

		// Token: 0x06004193 RID: 16787 RVA: 0x00159900 File Offset: 0x00157B00
		public void SubscribePrivateRoom(Id otherUserId)
		{
			this.SubscribeRoom(this.GetPrivateRoomName(otherUserId), eChatChannelType.Private.ToString());
		}

		// Token: 0x06004194 RID: 16788 RVA: 0x0015991C File Offset: 0x00157B1C
		public void RemoveInvalidMessages()
		{
			if (!this._hasRemovedInvalid && GameEngine.Instance.AreBundlesAvailable)
			{
				this.messages.RemoveAll((ChatData chat) => !chat.Valid);
				this._hasRemovedInvalid = true;
			}
		}

		// Token: 0x06004195 RID: 16789 RVA: 0x00159974 File Offset: 0x00157B74
		private void JoinRooms()
		{
			if (this._joiningRooms.Count < 1)
			{
				return;
			}
			if (!this._sparxChatManagerConnected)
			{
				Coroutines.SetTimeout(delegate
				{
					this.JoinRooms();
				}, 3000);
				return;
			}
			foreach (KeyValuePair<string, FusionChatRoom> keyValuePair in this._joiningRooms)
			{
				if (!this._joinedRooms.ContainsKey(keyValuePair.Key))
				{
					ChatRoom room = new ChatRoom(keyValuePair.Key, keyValuePair.Value.Type, base.Hub.Config.ChatConfig.ChatListPrune);
					this._sparxChatManager.Join(room);
					this._joinedRooms[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			this._joiningRooms.Clear();
		}

		// Token: 0x06004196 RID: 16790 RVA: 0x00159A84 File Offset: 0x00157C84
		private void SubscribeRoom(string roomName, string roomType)
		{
			if (this._joinedRooms.ContainsKey(roomName))
			{
				return;
			}
			if (!this._joiningRooms.ContainsKey(roomName))
			{
				this._joiningRooms[roomName] = new FusionChatRoom(roomName, roomType);
			}
			this.JoinRooms();
		}

		// Token: 0x06004197 RID: 16791 RVA: 0x00159AD0 File Offset: 0x00157CD0
		private void UnsubscribeRoom(string roomName)
		{
			if (this._joiningRooms.ContainsKey(roomName))
			{
				this._joiningRooms.Remove(roomName);
			}
			if (this._joinedRooms.ContainsKey(roomName))
			{
				this._joinedRooms.Remove(roomName);
			}
			if (this._sparxChatManager != null)
			{
				this._sparxChatManager.Leave(roomName);
			}
		}

		// Token: 0x06004198 RID: 16792 RVA: 0x00159B30 File Offset: 0x00157D30
		private void OnSparxChatSocketConnected()
		{
			this._sparxChatManagerConnected = true;
			string[] roomNames = this._sparxChatManager.RoomNames;
			for (int i = roomNames.Length - 1; i >= 0; i--)
			{
				ChatRoom room = this._sparxChatManager.GetRoom(roomNames[i]);
				if (!this._joinedRooms.ContainsKey(room.name))
				{
					FusionChatRoom value = new FusionChatRoom(room.name, room.type);
					this._joinedRooms[room.name] = value;
				}
			}
			foreach (KeyValuePair<string, FusionChatRoom> keyValuePair in this._joinedRooms)
			{
				if (!this._joiningRooms.ContainsKey(keyValuePair.Key))
				{
					this._joiningRooms[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			this._joinedRooms.Clear();
			this.JoinRooms();
		}

		// Token: 0x06004199 RID: 16793 RVA: 0x00159C50 File Offset: 0x00157E50
		private void OnSparxChatSocketDisconnected()
		{
			this._sparxChatManagerConnected = false;
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x00159C5C File Offset: 0x00157E5C
		private void Speak(eChatChannelType channelType, string roomName, string message, Hashtable attributes, Hashtable opts)
		{
			if (!this._sparxChatManagerConnected)
			{
				return;
			}
			if (attributes == null)
			{
				attributes = new Hashtable();
			}
			attributes["t"] = (int)channelType;
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				attributes["cn"] = CharacterManager.Instance.CurrentCharacter.GeneralRecord.name;
				attributes["cl"] = CharacterManager.Instance.CurrentCharacter.GeneralRecord.level;
			}
			if (this._guildManager != null && this._guildManager.CurrentGuild != null)
			{
				attributes["g_id"] = this._guildManager.CurrentGuild.Id;
				attributes["g_emb"] = this._guildManager.CurrentGuild.Emblem;
			}
			ChatRoom room = this._sparxChatManager.GetRoom(roomName);
			if (room != null && room.isReady)
			{
				this._sparxChatManager.Send(roomName, message, attributes, opts, null);
			}
			else
			{
				Coroutines.Run(this.DelayedSpeak(roomName, message, attributes, opts));
			}
		}

		// Token: 0x0600419B RID: 16795 RVA: 0x00159D84 File Offset: 0x00157F84
		private IEnumerator DelayedSpeak(string roomName, string message, Hashtable attributes, Hashtable opts)
		{
			int retry = 5;
			for (;;)
			{
				ChatRoom room = this._sparxChatManager.GetRoom(roomName);
				if (room != null && room.isReady)
				{
					break;
				}
				yield return this.delayedSpeakDelay;
				int num;
				retry = (num = retry) - 1;
				if (num <= 0)
				{
					goto Block_3;
				}
			}
			this._sparxChatManager.Send(roomName, message, attributes, opts, null);
			yield break;
			Block_3:
			yield break;
		}

		// Token: 0x0600419C RID: 16796 RVA: 0x00159DDC File Offset: 0x00157FDC
		public void SpeakToGlobal(string message, Hashtable extraAttributes, Hashtable opts)
		{
			this.Speak(eChatChannelType.Global, this._sparxChatManager.DefaultRoomName, message, extraAttributes, opts);
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x00159E00 File Offset: 0x00158000
		public void SpeakToGuild(string message)
		{
			if (this._guildManager == null)
			{
				return;
			}
			if (this._guildManager.CurrentGuild == null)
			{
				return;
			}
			string guildRoomName = this.GetGuildRoomName(this._guildManager.CurrentGuild);
			this.Speak(eChatChannelType.Guild, guildRoomName, message, null, null);
		}

		// Token: 0x0600419E RID: 16798 RVA: 0x00159E48 File Offset: 0x00158048
		public void SpeakToParty(string message)
		{
			if (this._partyManager == null)
			{
				return;
			}
			if (this._partyManager.CurrentParty == null)
			{
				return;
			}
			string partyRoomName = this.GetPartyRoomName(this._partyManager.CurrentParty);
			this.Speak(eChatChannelType.Party, partyRoomName, message, null, null);
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x00159E90 File Offset: 0x00158090
		public void SpeakToPerson(Id recipientUid, string message)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("u", recipientUid.Value);
			Hub.Instance.PushManager.SimpleRPC("12", hashtable);
			string privateRoomName = this.GetPrivateRoomName(recipientUid);
			this.SubscribeRoom(privateRoomName, eChatChannelType.Private.ToString());
			Hashtable hashtable2 = new Hashtable();
			hashtable2["r_u"] = recipientUid.Value;
			this.Speak(eChatChannelType.Private, privateRoomName, message, hashtable2, null);
		}

		// Token: 0x060041A0 RID: 16800 RVA: 0x00159F10 File Offset: 0x00158110
		public void StartPrivateChat(Id recipientUid)
		{
			DebugSystem.LogWarning("StartPrivateChat");
			string privateRoomName = this.GetPrivateRoomName(recipientUid);
			this.SubscribeRoom(privateRoomName, eChatChannelType.Private.ToString());
			if (this.OnStartPrivateChat != null)
			{
				this.OnStartPrivateChat(recipientUid);
			}
		}

		// Token: 0x060041A1 RID: 16801 RVA: 0x00159F58 File Offset: 0x00158158
		public override void Async(string message, object payload)
		{
			if (message != null)
			{
				if (FusionChatManager.<>f__switch$map21 == null)
				{
					FusionChatManager.<>f__switch$map21 = new Dictionary<string, int>(1)
					{
						{
							"6",
							0
						}
					};
				}
				int num;
				if (FusionChatManager.<>f__switch$map21.TryGetValue(message, out num))
				{
					if (num == 0)
					{
						this.OnReceiveMessagePrivateChatNotification(payload);
					}
				}
			}
		}

		// Token: 0x060041A2 RID: 16802 RVA: 0x00159FBC File Offset: 0x001581BC
		public List<ChatData> GetMessages(int max)
		{
			this.RemoveInvalidMessages();
			int index = Mathf.Max(0, this.messages.Count - max);
			int count = Mathf.Min(max, this.messages.Count);
			return this.messages.GetRange(index, count);
		}

		// Token: 0x060041A3 RID: 16803 RVA: 0x0015A004 File Offset: 0x00158204
		public void SortByTime()
		{
			this.messages.Sort((ChatData a, ChatData b) => a.PosixTime.CompareTo(b.PosixTime));
		}

		// Token: 0x060041A4 RID: 16804 RVA: 0x0015A03C File Offset: 0x0015823C
		public Type GetTypeByChannel(eChatChannelType channel)
		{
			if (channel == eChatChannelType.Global)
			{
				return typeof(GlobalChatData);
			}
			if (channel == eChatChannelType.Party)
			{
				return typeof(PartyChatData);
			}
			if (channel == eChatChannelType.Private)
			{
				return typeof(PrivateChatData);
			}
			if (channel == eChatChannelType.Guild)
			{
				return typeof(GuildChatData);
			}
			return null;
		}

		// Token: 0x060041A5 RID: 16805 RVA: 0x0015A094 File Offset: 0x00158294
		public List<ChatData> GetAllMessagesByChannel(eChatChannelType channel)
		{
			return this.GetAllMessagesByChannel(channel, 30);
		}

		// Token: 0x060041A6 RID: 16806 RVA: 0x0015A0A0 File Offset: 0x001582A0
		public List<ChatData> GetAllMessagesByChannel(eChatChannelType channel, int max)
		{
			return this.GetMessagesByType(this.GetTypeByChannel(channel), max);
		}

		// Token: 0x060041A7 RID: 16807 RVA: 0x0015A0B0 File Offset: 0x001582B0
		public List<ChatData> GetAllMessagesByTypes(Type[] messages)
		{
			return this.GetAllMessagesByTypes(messages, 30);
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x0015A0BC File Offset: 0x001582BC
		public List<ChatData> GetAllMessagesByTypes(Type[] messages, int max)
		{
			List<ChatData> list = new List<ChatData>();
			foreach (Type message in messages)
			{
				list.AddRange(this.GetMessagesByType(message, max));
			}
			return list;
		}

		// Token: 0x060041A9 RID: 16809 RVA: 0x0015A0F8 File Offset: 0x001582F8
		public List<ChatData> GetMessagesByType(Type message, int max)
		{
			this.RemoveInvalidMessages();
			List<ChatData> list = this.messages.FindAll((ChatData chat) => message.IsInstanceOfType(chat));
			list.RemoveRange(0, Mathf.Max(0, list.Count - max));
			return list;
		}

		// Token: 0x060041AA RID: 16810 RVA: 0x0015A148 File Offset: 0x00158348
		public HashSet<long> GetRecentGlobalMessageSenders(int numRequired)
		{
			if (this.messages != null && this.messages.Count > 0)
			{
				HashSet<long> hashSet = new HashSet<long>();
				for (int i = this.messages.Count - 1; i >= 0; i--)
				{
					if (this.messages[i] is GlobalChatData)
					{
						hashSet.Add(this.messages[i].FromUserid.Value);
						if (hashSet.Count >= numRequired)
						{
							break;
						}
					}
				}
				return hashSet;
			}
			return null;
		}

		// Token: 0x060041AB RID: 16811 RVA: 0x0015A1DC File Offset: 0x001583DC
		private void ProcessChatItem(ChatItem item, eChatChannelType channelType, bool overridePaused = false)
		{
			if (this.paused && channelType == this.pausedChannel && !overridePaused)
			{
				this.queuedMessages.Add(new QueuedChatItem(item, channelType));
				return;
			}
			switch (channelType)
			{
			case eChatChannelType.Global:
				this.OnReceiveMessageGlobalChat(item);
				break;
			case eChatChannelType.Party:
				this.OnReceiveMessagePartyChat(item);
				break;
			case eChatChannelType.Private:
				this.OnReceiveMessagePrivateChat(item);
				break;
			case eChatChannelType.Guild:
				this.OnReceiveMessageGuildChat(item);
				break;
			}
		}

		// Token: 0x060041AC RID: 16812 RVA: 0x0015A268 File Offset: 0x00158468
		private void OnNewChatItem(string roomName)
		{
			ChatRoom room = this._sparxChatManager.GetRoom(roomName);
			if (room == null)
			{
				return;
			}
			ChatList list = room.list;
			if (list.Count < 1)
			{
				return;
			}
			if (!this._joinedRooms.ContainsKey(roomName))
			{
				return;
			}
			string text = this._joinedRooms[roomName].LastChatId;
			for (int i = 0; i < list.Count; i++)
			{
				ChatItem chatItem = list[i];
				if (chatItem.id.CompareTo(text) > 0)
				{
					text = chatItem.id;
					eChatChannelType channelType = Dot.Enum<eChatChannelType>("t", chatItem.attributes, eChatChannelType.Unknown);
					this.ProcessChatItem(chatItem, channelType, false);
				}
			}
			this._joinedRooms[roomName].LastChatId = text;
		}

		// Token: 0x060041AD RID: 16813 RVA: 0x0015A334 File Offset: 0x00158534
		private void OnReceiveMessageGlobalChat(ChatItem item)
		{
			ChatData chatData = new GlobalChatData(item);
			chatData.Channel = eChatChannelType.Global;
			bool flag = this.AddMessageToLog(chatData);
			if (flag)
			{
				if (this.OnGlobalChat != null)
				{
					this.OnGlobalChat(chatData as GlobalChatData);
				}
				this.AddNotification(chatData, 1);
			}
		}

		// Token: 0x060041AE RID: 16814 RVA: 0x0015A384 File Offset: 0x00158584
		private void OnReceiveMessageGuildChat(ChatItem item)
		{
			ChatData chatData = new GuildChatData(item);
			chatData.Channel = eChatChannelType.Guild;
			bool flag = this.AddMessageToLog(chatData);
			if (flag)
			{
				if (this.OnGuildChat != null)
				{
					this.OnGuildChat(chatData as GuildChatData);
				}
				this.AddNotification(chatData, 1);
			}
		}

		// Token: 0x060041AF RID: 16815 RVA: 0x0015A3D4 File Offset: 0x001585D4
		private void OnReceiveMessagePartyChat(ChatItem item)
		{
			ChatData chatData = new PartyChatData(item);
			chatData.Channel = eChatChannelType.Party;
			bool flag = this.AddMessageToLog(chatData);
			if (flag)
			{
				if (this.OnPartyChat != null)
				{
					this.OnPartyChat(chatData as PartyChatData);
				}
				this.AddNotification(chatData, 1);
			}
		}

		// Token: 0x060041B0 RID: 16816 RVA: 0x0015A424 File Offset: 0x00158624
		private void OnReceiveMessagePrivateChat(ChatItem item)
		{
			ChatData chatData = new PrivateChatData(item);
			chatData.Channel = eChatChannelType.Private;
			bool flag = this.AddMessageToLog(chatData);
			if (flag)
			{
				if (this.OnPrivateChat != null)
				{
					this.OnPrivateChat(chatData as PrivateChatData);
				}
				this.AddNotification(chatData, 1);
			}
		}

		// Token: 0x060041B1 RID: 16817 RVA: 0x0015A474 File Offset: 0x00158674
		private void OnReceiveMessagePrivateChatNotification(object payload)
		{
			Id otherUserId = new Id(Dot.Find("r", payload));
			string privateRoomName = this.GetPrivateRoomName(otherUserId);
			this.SubscribeRoom(privateRoomName, eChatChannelType.Private.ToString());
		}

		// Token: 0x060041B2 RID: 16818 RVA: 0x0015A4AC File Offset: 0x001586AC
		public int TotalNotifications(Id uid)
		{
			if (uid == null || !this.privateNotifications.Contains(uid))
			{
				return 0;
			}
			return (int)this.privateNotifications[uid];
		}

		// Token: 0x060041B3 RID: 16819 RVA: 0x0015A4EC File Offset: 0x001586EC
		public int TotalNotifications(eChatChannelType channel)
		{
			return (int)this.publicNotifications[channel];
		}

		// Token: 0x060041B4 RID: 16820 RVA: 0x0015A504 File Offset: 0x00158704
		public void ClearNotifications()
		{
			foreach (object obj in Enum.GetValues(typeof(eChatChannelType)))
			{
				eChatChannelType channel = (eChatChannelType)((int)obj);
				this.ClearNotifications(channel);
			}
		}

		// Token: 0x060041B5 RID: 16821 RVA: 0x0015A57C File Offset: 0x0015877C
		public void ClearNotifications(Id uid)
		{
			if (uid == null)
			{
				return;
			}
			this.privateNotifications[uid] = 0;
		}

		// Token: 0x060041B6 RID: 16822 RVA: 0x0015A5A0 File Offset: 0x001587A0
		public void SetGlobalNotifications(bool flag)
		{
			this.hasGlobalNotifications = flag;
			if (this.OnSetGlobalNotification != null)
			{
				this.OnSetGlobalNotification(flag);
			}
		}

		// Token: 0x060041B7 RID: 16823 RVA: 0x0015A5C0 File Offset: 0x001587C0
		public void ClearNotifications(eChatChannelType channel)
		{
			this.publicNotifications[channel] = 0;
		}

		// Token: 0x060041B8 RID: 16824 RVA: 0x0015A5DC File Offset: 0x001587DC
		public void AddNotification(ChatData message, int increment = 1)
		{
			if (!this.ShouldTriggerNotification(message))
			{
				return;
			}
			if (message.Channel == eChatChannelType.Private)
			{
				this.privateNotifications[message.FromUserid] = this.TotalNotifications(message.FromUserid) + increment;
			}
			else
			{
				this.publicNotifications[message.Channel] = this.TotalNotifications(message.Channel) + increment;
			}
		}

		// Token: 0x060041B9 RID: 16825 RVA: 0x0015A654 File Offset: 0x00158854
		public bool ShouldTriggerNotification(ChatData message)
		{
			bool flag = message.FromUserid == Hub.Instance.LoginManager.LocalUserId;
			bool flag2 = GameStateManager.Instance.State == eGameState.None || GameStateManager.Instance.State == eGameState.Start || GameStateManager.Instance.State == eGameState.Login || GameStateManager.Instance.State == eGameState.NameSelector || GameStateManager.Instance.State == eGameState.MainMenu || GameStateManager.Instance.State == eGameState.LoadCharacterPreviews || GameStateManager.Instance.State == eGameState.CharacterSelector;
			bool flag3 = message.Channel == eChatChannelType.Private && message.FromUserid == null;
			bool flag4 = message.Channel == eChatChannelType.Global;
			return !flag && !flag2 && !flag3 && !flag4;
		}

		// Token: 0x060041BA RID: 16826 RVA: 0x0015A730 File Offset: 0x00158930
		public void RemoveMessagesFromChannel(ChatChannel channel)
		{
			foreach (ChatData item in channel.previousChats)
			{
				if (this.messages.Contains(item))
				{
					this.messages.Remove(item);
				}
			}
			if (channel.ChannelType == eChatChannelType.Private)
			{
				string privateRoomName = this.GetPrivateRoomName(channel.ChannelID);
				this.UnsubscribeRoom(privateRoomName);
			}
		}

		// Token: 0x060041BB RID: 16827 RVA: 0x0015A7D0 File Offset: 0x001589D0
		private bool AddMessageToLog(ChatData message)
		{
			if (ProfileManager.Instance.IsPlayerMuted(message.FromUserid) || !message.Valid)
			{
				return false;
			}
			this.messages.Add(message);
			if (this.messages.Count > 300)
			{
				this.messages.RemoveAt(0);
			}
			if (this.OnChatMessage != null)
			{
				this.OnChatMessage(message);
			}
			return true;
		}

		// Token: 0x040048AD RID: 18605
		public const float QUEUED_MESSAGE_DELAY = 0.25f;

		// Token: 0x040048AE RID: 18606
		public const string kNameTypeUser = "user";

		// Token: 0x040048AF RID: 18607
		public const int MAX_MESSAGES_PER_CHANNEL = 30;

		// Token: 0x040048B0 RID: 18608
		public const int MAX_ALL_MESSAGES = 300;

		// Token: 0x040048B1 RID: 18609
		private const string kNotificationMessageGuildChat = "5";

		// Token: 0x040048B2 RID: 18610
		private const string kMessagePrivateChatNotification = "6";

		// Token: 0x040048B3 RID: 18611
		private const string CHATROOM_PREFIX_GUILD = "fus-gud-";

		// Token: 0x040048B4 RID: 18612
		private const string CHATROOM_PREFIX_PARTY = "fus-pty-";

		// Token: 0x040048B5 RID: 18613
		private const string CHATROOM_PREFIX_PRIVATE = "fus-pvt-";

		// Token: 0x040048B6 RID: 18614
		private const int DELAYED_SPEAK_RETRY = 5;

		// Token: 0x040048B7 RID: 18615
		private const int JOIN_ROOMS_RETRY_COOLDOWN_MS = 3000;

		// Token: 0x040048B8 RID: 18616
		public static Type[] VALID_CHAT_TYPES = new Type[]
		{
			typeof(PartyChatData),
			typeof(GuildChatData),
			typeof(PrivateChatData),
			typeof(GlobalChatData)
		};

		// Token: 0x040048B9 RID: 18617
		public Action<GlobalChatData> OnGlobalChat;

		// Token: 0x040048BA RID: 18618
		public Action<GuildChatData> OnGuildChat;

		// Token: 0x040048BB RID: 18619
		public Action<PartyChatData> OnPartyChat;

		// Token: 0x040048BC RID: 18620
		public Action<PrivateChatData> OnPrivateChat;

		// Token: 0x040048BD RID: 18621
		public Action<Id> OnStartPrivateChat;

		// Token: 0x040048BE RID: 18622
		public Action<ChatData> OnChatMessage;

		// Token: 0x040048BF RID: 18623
		public Action<eChatChannelType> OnChannelSelected;

		// Token: 0x040048C0 RID: 18624
		public Action<bool> OnSetGlobalNotification;

		// Token: 0x040048C1 RID: 18625
		public List<ChatData> messages;

		// Token: 0x040048C2 RID: 18626
		private eChatChannelType[] publicCategories = new eChatChannelType[]
		{
			eChatChannelType.Guild,
			eChatChannelType.Party,
			eChatChannelType.Global
		};

		// Token: 0x040048C3 RID: 18627
		private ChatManager _sparxChatManager;

		// Token: 0x040048C4 RID: 18628
		private GuildManager _guildManager;

		// Token: 0x040048C5 RID: 18629
		private PartyManager _partyManager;

		// Token: 0x040048C6 RID: 18630
		private Dictionary<string, FusionChatRoom> _joiningRooms = new Dictionary<string, FusionChatRoom>();

		// Token: 0x040048C7 RID: 18631
		private Dictionary<string, FusionChatRoom> _joinedRooms = new Dictionary<string, FusionChatRoom>();

		// Token: 0x040048C8 RID: 18632
		private bool _sparxChatManagerConnected;

		// Token: 0x040048C9 RID: 18633
		private Hashtable publicNotifications;

		// Token: 0x040048CA RID: 18634
		private Hashtable privateNotifications;

		// Token: 0x040048CB RID: 18635
		private bool hasGlobalNotifications;

		// Token: 0x040048CC RID: 18636
		private WaitForSeconds delayedSpeakDelay = new WaitForSeconds(1f);

		// Token: 0x040048CD RID: 18637
		public Id privateSelected;

		// Token: 0x040048CE RID: 18638
		private eChatChannelType selectedChannel;

		// Token: 0x040048CF RID: 18639
		private bool isDequeueingMessages;

		// Token: 0x040048D0 RID: 18640
		private List<QueuedChatItem> queuedMessages;

		// Token: 0x040048D1 RID: 18641
		private bool _hasRemovedInvalid;
	}
}
