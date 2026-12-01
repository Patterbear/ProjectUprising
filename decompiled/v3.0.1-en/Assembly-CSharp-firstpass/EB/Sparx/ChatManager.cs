using System;
using System.Collections;
using System.Collections.Generic;
using EB.Net;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000518 RID: 1304
	public class ChatManager : SubSystem, Updatable
	{
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x00089F48 File Offset: 0x00088148
		public bool UpdateOffline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x00089F4C File Offset: 0x0008814C
		public string[] RoomNames
		{
			get
			{
				Dictionary<string, ChatRoom>.KeyCollection keys = this._rooms.Keys;
				string[] array = new string[keys.Count];
				keys.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x00089F7C File Offset: 0x0008817C
		public string DefaultRoomName
		{
			get
			{
				if (this._defaultRoom != null)
				{
					return this._defaultRoom.name;
				}
				return string.Empty;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060021E5 RID: 8677 RVA: 0x00089F9C File Offset: 0x0008819C
		public ChatRoom DefaultRoom
		{
			get
			{
				return this._defaultRoom;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060021E6 RID: 8678 RVA: 0x00089FA4 File Offset: 0x000881A4
		public Id[] Friends
		{
			get
			{
				return this._friends.ToArray();
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x060021E7 RID: 8679 RVA: 0x00089FB4 File Offset: 0x000881B4
		public int MaxFriends
		{
			get
			{
				return this._maxFriends;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x00089FBC File Offset: 0x000881BC
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x00089FC4 File Offset: 0x000881C4
		public override void Initialize(Config config)
		{
			this._config = config.ChatConfig;
			this._deffered = new Deferred(4);
			this._api = new ChatAPI(base.Hub.ApiEndPoint);
			this._tmp = new ChatList(this._config.ChatListRecent);
			this._socket = new TalkWebSocket();
			this._socket.OnError += this._OnError;
			this._socket.OnConnect += this._OnConnect;
			this._socket.OnRPC += this._OnRPC;
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x0008A068 File Offset: 0x00088268
		public override void Connect()
		{
			this._OnChatUrl(string.Empty, Dot.Object("chat", base.Hub.LoginManager.LoginData, null));
			this._OnFriends(Dot.Array("friends", base.Hub.LoginManager.LoginData, Dot.EmptyArray));
			this._OnBans(Dot.Object("chat_ban", base.Hub.LoginManager.LoginData, Dot.EmptyObject));
			this._maxFriends = Dot.Integer("max_friends", base.Hub.LoginManager.LoginData, 0);
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x0008A110 File Offset: 0x00088310
		public override void Disconnect(bool isLogout)
		{
			this._socket.Reset();
			this._localrooms.Clear();
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x0008A128 File Offset: 0x00088328
		public void Reconnect()
		{
			foreach (ChatRoom chatRoom in this._rooms.Values)
			{
				chatRoom.isReady = false;
			}
			this._api.GetChatToken(new Action<string, Hashtable>(this._OnChatUrl));
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x0008A1AC File Offset: 0x000883AC
		public override void Dispose()
		{
			this._socket.Dispose();
			base.Dispose();
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x0008A1C0 File Offset: 0x000883C0
		public void Report(ChatItem item)
		{
			if (this._socket.State == WebSocketState.Open)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(item.ToJson());
				this._socket.RPC("report", arrayList, delegate(string err, object res)
				{
				});
			}
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x0008A220 File Offset: 0x00088420
		public bool IsBanned(string roomType)
		{
			return this._bans.ContainsKey(roomType) && this._bans[roomType].IsBanActive();
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x0008A254 File Offset: 0x00088454
		public bool IsBanPermanent(string roomType)
		{
			return this._bans.ContainsKey(roomType) && this._bans[roomType].IsBanPermanent();
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x0008A288 File Offset: 0x00088488
		public int GetBanExpiryCountdown(string roomType)
		{
			if (this._bans.ContainsKey(roomType))
			{
				return this._bans[roomType].GetExpiryCountdown();
			}
			return 0;
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x0008A2BC File Offset: 0x000884BC
		public ChatRoom GetRoom(string roomName)
		{
			ChatRoom result = null;
			if (this._rooms.TryGetValue(roomName, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x0008A2E4 File Offset: 0x000884E4
		public string GetRoomFriendlyName(string roomName)
		{
			string[] array = roomName.Split(new string[]
			{
				this._splitToken
			}, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length > 0)
			{
				return array[0];
			}
			return string.Empty;
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x0008A31C File Offset: 0x0008851C
		public ChatRoom GetRoomByFriendlyName(string friendlyRoomName)
		{
			string roomName = this.GetRoomName(friendlyRoomName);
			return this.GetRoom(roomName);
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x0008A338 File Offset: 0x00088538
		public List<ChatRoom> GetRoomsByType(string typeName)
		{
			List<ChatRoom> list = new List<ChatRoom>();
			foreach (KeyValuePair<string, ChatRoom> keyValuePair in this._rooms)
			{
				ChatRoom value = keyValuePair.Value;
				if (value.type == typeName)
				{
					list.Add(value);
				}
			}
			return list;
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x0008A3C0 File Offset: 0x000885C0
		public string GetRoomName(string friendlyRoomName)
		{
			return friendlyRoomName + this._roomPostFix;
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x0008A3D0 File Offset: 0x000885D0
		public string GetPrivateRoomName(Id otherUserId)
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
			return str + this._roomPostFix;
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x0008A458 File Offset: 0x00088658
		public ChatRoom GetPrivateRoom(Id otherUserId)
		{
			string privateRoomName = this.GetPrivateRoomName(otherUserId);
			return this.GetRoom(privateRoomName);
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x0008A474 File Offset: 0x00088674
		public ChatList GetChatList(string roomName)
		{
			ChatRoom room = this.GetRoom(roomName);
			return (room == null) ? null : room.list;
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x0008A49C File Offset: 0x0008869C
		public void GetMore(string roomName)
		{
			ChatList chatList = this.GetChatList(roomName);
			if (chatList != null && chatList.Count < this._config.ChatListPrune)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["limit"] = this._config.ChatListRecent;
				if (chatList.Count > 0)
				{
					hashtable["last"] = chatList[0].id;
				}
				ArrayList arrayList = new ArrayList();
				arrayList.Add(roomName);
				arrayList.Add(hashtable);
				if (this._socket.State == WebSocketState.Open)
				{
					this._socket.RPC("history", arrayList, delegate(string err, object result)
					{
						this._deffered.Defer(new Action(delegate
						{
							this._OnJoin(roomName, err, result);
						}), new object[0]);
					});
				}
			}
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x0008A574 File Offset: 0x00088774
		public override void Async(string message, object payload)
		{
			base.Async(message, payload);
			switch (message)
			{
			case "token":
			{
				string a = Dot.String("url", payload, string.Empty);
				if (a != string.Empty)
				{
					this._OnChatUrl(null, payload);
				}
				else
				{
					this.Reconnect();
				}
				break;
			}
			case "ban-update":
			{
				string text = Dot.String("type", payload as Hashtable, string.Empty);
				int num2 = Dot.Integer("expiry", payload as Hashtable, 0);
				bool flag = this.IsBanned(text);
				this._bans[text] = new ChatRoomBan(text, num2);
				if (!flag && this._bans[text].IsBanActive())
				{
					if (this.OnBanned != null)
					{
						this.OnBanned(this._bans[text]);
					}
				}
				else if (flag && !this._bans[text].IsBanActive() && this.OnUnbanned != null)
				{
					this.OnUnbanned(this._bans[text]);
				}
				Debug.LogError(string.Concat(new object[]
				{
					"ban-update ",
					text,
					" expiry=",
					num2
				}), new object[0]);
				break;
			}
			case "add-friend":
			{
				Id uid = new Id(Dot.Find("uid", payload as Hashtable));
				if (uid.Valid)
				{
					Hub.Instance.UserProfileManager.GetProfile(uid, false, delegate(string err, UserProfile profile)
					{
						this._friends.Add(uid);
						this.Reconnect();
						if (this.OnFriendAdded != null)
						{
							this.OnFriendAdded(uid);
						}
					});
				}
				break;
			}
			case "remove-friend":
			{
				Id id = new Id(Dot.Find("uid", payload as Hashtable));
				if (id.Valid)
				{
					this._friends.Remove(id);
					this.Reconnect();
					if (this.OnFriendRemoved != null)
					{
						this.OnFriendRemoved(id);
					}
				}
				break;
			}
			}
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x0008A800 File Offset: 0x00088A00
		public void Send(string channel, string text, Hashtable attributes = null, Hashtable opts = null, Action<string, ChatItem> cb = null)
		{
			ChatList chatList = this.GetChatList(channel);
			if (chatList != null && !string.IsNullOrEmpty(text))
			{
				if (attributes == null)
				{
					attributes = new Hashtable();
				}
				attributes["uid"] = base.Hub.LoginManager.LocalUserId;
				attributes["name"] = base.Hub.LoginManager.LocalUser.Name;
				ArrayList arrayList = new ArrayList();
				arrayList.Add(channel);
				arrayList.Add(text);
				arrayList.Add(attributes);
				arrayList.Add(opts);
				if (this._socket.State == WebSocketState.Open)
				{
					this._socket.RPC("send", arrayList, delegate(string err, object result)
					{
						this._deffered.Defer(new Action(delegate
						{
							if (cb != null)
							{
								ChatItem obj = new ChatItem(result);
								cb(err, obj);
							}
						}), new object[0]);
					});
				}
			}
			else
			{
				Debug.LogError("Failed to send channel (" + channel + "): room is not joined, rooms:{0}", new object[]
				{
					this._rooms.Keys
				});
			}
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x0008A908 File Offset: 0x00088B08
		public bool IsFriend(Id uid)
		{
			for (int i = 0; i < this._friends.Count; i++)
			{
				if (this._friends[i].Value == uid.Value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x0008A950 File Offset: 0x00088B50
		public void InviteToFriends(Id uid, Action<string> cb = null)
		{
			this._api.InviteToFriends(uid.Value, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err);
				}
				else
				{
					cb(null);
				}
			});
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x0008A988 File Offset: 0x00088B88
		public void InviteToFriends(Id uid, Action<string, string> cb)
		{
			this._api.InviteToFriends(uid.Value, delegate(string err, string localizedError, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, localizedError);
				}
				else
				{
					cb(null, null);
				}
			});
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x0008A9C0 File Offset: 0x00088BC0
		public void RemoveFromFriends(Id uid, Action<string> cb = null)
		{
			this._api.RemoveFromFriends(uid.Value, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err);
				}
				else
				{
					cb(null);
				}
			});
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x0008A9F8 File Offset: 0x00088BF8
		public void JoinRoom(string roomFriendlyName, string type = "private")
		{
			string roomName = this.GetRoomName(roomFriendlyName);
			if (this._rooms.ContainsKey(roomName))
			{
				return;
			}
			ChatRoom chatRoom;
			if (!this._localrooms.ContainsKey(roomName))
			{
				chatRoom = new ChatRoom(roomName, type, this._config.ChatListPrune);
				this._localrooms[roomName] = chatRoom;
			}
			else
			{
				chatRoom = this._localrooms[roomName];
			}
			this._rooms[roomName] = chatRoom;
			this._Join(chatRoom);
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x0008AA78 File Offset: 0x00088C78
		public void Join(ChatRoom room)
		{
			this._rooms[room.name] = room;
			this._Join(room);
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x0008AA94 File Offset: 0x00088C94
		private void _Leave(ChatRoom room)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(room.name);
			this._socket.RPC("leave", arrayList, delegate(string err, object result)
			{
				this._deffered.Defer(new Action(delegate
				{
					this._OnLeave(room.name);
				}), new object[0]);
			});
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x0008AAEC File Offset: 0x00088CEC
		public void Leave(string roomName)
		{
			ChatRoom room = this.GetRoom(roomName);
			if (room == null)
			{
				return;
			}
			this._Leave(room);
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x0008AB10 File Offset: 0x00088D10
		private void _OnLeave(string roomName)
		{
			Debug.Log("_OnLeave {0}", new object[]
			{
				roomName
			});
			this._rooms.Remove(roomName);
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x0008AB34 File Offset: 0x00088D34
		private void _Join(ChatRoom room)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["history"] = true;
			hashtable["limit"] = this._config.ChatListRecent;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(room.name);
			arrayList.Add(hashtable);
			this._socket.RPC("join", arrayList, delegate(string err, object result)
			{
				this._deffered.Defer(new Action(delegate
				{
					room.isReady = true;
					this._OnJoin(room.name, err, result);
				}), new object[0]);
			});
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x0008ABC4 File Offset: 0x00088DC4
		private void _OnJoin(string room, string err, object result)
		{
			Debug.Log("_OnJoin {0}, {1}, {2}", new object[]
			{
				room,
				err,
				result
			});
			if (result is ArrayList)
			{
				ArrayList arrayList = (ArrayList)result;
				this._tmp.Clear();
				foreach (object item in arrayList)
				{
					try
					{
						ChatItem chatItem = new ChatItem(item, true);
						if (!chatItem.clearRoom)
						{
							this._tmp.Add(chatItem);
						}
					}
					catch
					{
					}
				}
				this._Add(room, this._tmp);
			}
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x0008ACB0 File Offset: 0x00088EB0
		private void _OnChatUrl(string error, object result)
		{
			string text = Dot.String("url", result, string.Empty);
			this._socket.Reset();
			Dictionary<string, ChatRoom> rooms = this._rooms;
			this._rooms = new Dictionary<string, ChatRoom>();
			this._defaultRoom = null;
			if (!string.IsNullOrEmpty(text))
			{
				ArrayList arrayList = Dot.Array("rooms", result, Dot.EmptyArray);
				if (arrayList != null && (arrayList.Count > 0 || this._localrooms.Count > 0))
				{
					foreach (object obj in arrayList)
					{
						string text2 = Dot.String("name", obj, string.Empty);
						string type = Dot.String("type", obj, string.Empty);
						if (!string.IsNullOrEmpty(text2))
						{
							ChatRoom chatRoom = null;
							if (!rooms.TryGetValue(text2, out chatRoom))
							{
								chatRoom = new ChatRoom(text2, type, this._config.ChatListPrune);
							}
							chatRoom.Update(obj);
							if (this._defaultRoom == null)
							{
								this._defaultRoom = chatRoom;
							}
							this._rooms[chatRoom.name] = chatRoom;
						}
					}
					foreach (KeyValuePair<string, ChatRoom> keyValuePair in this._localrooms)
					{
						ChatRoom value = keyValuePair.Value;
						this._rooms[value.name] = value;
					}
					this._splitToken = Dot.String("splitToken", result, this._splitToken);
					this._roomPostFix = Dot.String("roomPostfix", result, this._roomPostFix);
					Uri uri = new Uri(text);
					this._socket.ConnectAsync(uri, "io.sparx.chat", null);
					this._SetEnabled(true);
				}
				else
				{
					Debug.LogError("No room list, chat disabled", new object[0]);
					this._SetEnabled(false);
				}
			}
			else
			{
				this._SetEnabled(false);
				Debug.LogError("Chat url not defined, chat service disabled", new object[0]);
			}
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x0008AF08 File Offset: 0x00089108
		private void _SetEnabled(bool enabled)
		{
			if (this._enabled != enabled)
			{
				this._enabled = enabled;
				this._config.Listener.OnChatEnabled(this._enabled);
			}
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x0008AF34 File Offset: 0x00089134
		private void _OnRPC(string channel, ArrayList arg, Action<string, object> cb)
		{
			if (arg.Count >= 1)
			{
				try
				{
					ChatItem item = new ChatItem(arg[0]);
					if (!item.clearRoom)
					{
						this._deffered.Defer(new Action(delegate
						{
							this._tmp.Clear();
							this._tmp.Add(item);
							this._Add(channel, this._tmp);
						}), new object[0]);
					}
					else
					{
						this._deffered.Defer(new Action(delegate
						{
							ChatRoom room = this.GetRoom(channel);
							if (room != null)
							{
								room.ClearRoom();
								this._config.Listener.OnUpdated(channel);
							}
						}), new object[0]);
					}
				}
				catch (Exception arg2)
				{
					Debug.LogError("Failed to add chat item: " + arg2, new object[0]);
				}
			}
			cb(null, null);
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x0008B01C File Offset: 0x0008921C
		private void _Add(string roomName, ChatList items)
		{
			ChatList chatList = this.GetChatList(roomName);
			if (chatList != null)
			{
				foreach (ChatItem chatItem in items)
				{
					if (chatList.Find(chatItem.id) == null)
					{
						chatList.Add(chatItem);
					}
				}
				chatList.Sort();
				if (chatList.Count > this._config.ChatListPrune)
				{
					chatList.RemoveRange(0, chatList.Count - this._config.ChatListPrune);
				}
				this._config.Listener.OnUpdated(roomName);
			}
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x0008B0E4 File Offset: 0x000892E4
		private void _OnConnect()
		{
			Debug.Log("Connected to chat service", new object[0]);
			this._retry = 0;
			foreach (ChatRoom room in this._rooms.Values)
			{
				this._Join(room);
			}
			this._deffered.Defer(new Action(delegate
			{
				this._config.Listener.OnConnected();
			}), new object[0]);
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x0008B184 File Offset: 0x00089384
		private void _OnError(string err)
		{
			this._retry++;
			this._deffered.Defer(new Action(delegate
			{
				this._config.Listener.OnDisconnected(err);
				Coroutines.SetTimeout(delegate
				{
					Debug.Log("Reconnecting to chat server: " + err, new object[0]);
					this.Reconnect();
				}, (int)Mathf.Pow(2f, (float)this._retry) * 1000);
			}), new object[0]);
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x0008B1D0 File Offset: 0x000893D0
		private void _OnFriends(ArrayList friends)
		{
			this._friends.Clear();
			for (int i = 0; i < friends.Count; i++)
			{
				this._friends.Add(new Id(friends[i]));
			}
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x0008B218 File Offset: 0x00089418
		private void _OnBans(Hashtable bans)
		{
			foreach (object obj in bans)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				int expiry = Dot.Integer(dictionaryEntry.Key.ToString(), bans, 0);
				this._bans[dictionaryEntry.Key.ToString()] = new ChatRoomBan(dictionaryEntry.Key.ToString(), expiry);
			}
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x0008B2B8 File Offset: 0x000894B8
		public void Update()
		{
			this._deffered.Dispatch();
		}

		// Token: 0x04001583 RID: 5507
		private TalkWebSocket _socket;

		// Token: 0x04001584 RID: 5508
		private Deferred _deffered;

		// Token: 0x04001585 RID: 5509
		private int _retry;

		// Token: 0x04001586 RID: 5510
		private ChatAPI _api;

		// Token: 0x04001587 RID: 5511
		private ChatConfig _config;

		// Token: 0x04001588 RID: 5512
		private bool _enabled;

		// Token: 0x04001589 RID: 5513
		private Dictionary<string, ChatRoom> _rooms = new Dictionary<string, ChatRoom>();

		// Token: 0x0400158A RID: 5514
		private Dictionary<string, ChatRoom> _localrooms = new Dictionary<string, ChatRoom>();

		// Token: 0x0400158B RID: 5515
		private Dictionary<string, ChatRoomBan> _bans = new Dictionary<string, ChatRoomBan>();

		// Token: 0x0400158C RID: 5516
		private ChatRoom _defaultRoom;

		// Token: 0x0400158D RID: 5517
		private ChatList _tmp;

		// Token: 0x0400158E RID: 5518
		private int _maxFriends;

		// Token: 0x0400158F RID: 5519
		private List<Id> _friends = new List<Id>();

		// Token: 0x04001590 RID: 5520
		private string _splitToken = "--";

		// Token: 0x04001591 RID: 5521
		private string _roomPostFix = string.Empty;

		// Token: 0x04001592 RID: 5522
		public ChatManager.BanEventDel OnBanned;

		// Token: 0x04001593 RID: 5523
		public ChatManager.BanEventDel OnUnbanned;

		// Token: 0x04001594 RID: 5524
		public ChatManager.FriendEventDel OnFriendAdded;

		// Token: 0x04001595 RID: 5525
		public ChatManager.FriendEventDel OnFriendRemoved;

		// Token: 0x02000925 RID: 2341
		// (Invoke) Token: 0x06003C65 RID: 15461
		public delegate void BanEventDel(ChatRoomBan ban);

		// Token: 0x02000926 RID: 2342
		// (Invoke) Token: 0x06003C69 RID: 15465
		public delegate void FriendEventDel(Id uid);
	}
}
