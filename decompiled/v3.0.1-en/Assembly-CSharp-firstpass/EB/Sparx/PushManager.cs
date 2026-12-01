using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using EB.Collections;
using EB.Net;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200058F RID: 1423
	public class PushManager : SubSystem, Updatable
	{
		// Token: 0x060026EA RID: 9962 RVA: 0x0009F1FC File Offset: 0x0009D3FC
		public override void Initialize(Config config)
		{
			this._config = config.PushManagerConfig;
			this._api = new PushAPI(base.Hub.ApiEndPoint);
			this._deffered = new Deferred(4);
			this._url = null;
			this._ackSeen = new CircularBuffer(this._config.AckMemory);
			this._managersIdMap = Hub.Instance.Config.PushManagerConfig.ManagersIdMap;
			this._managersCache = new Dictionary<int, Manager>();
			GCMReceiver._onRegistered = new Action<string>(this.OnGCMRegistered);
			GCMReceiver._onMessage = new Action<string>(this.OnGCMMessage);
			GCMReceiver._onMessageOpened = new Action<string>(this.OnGCMMessageOpened);
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060026EB RID: 9963 RVA: 0x0009F2AC File Offset: 0x0009D4AC
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x0009F2B0 File Offset: 0x0009D4B0
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			this._defaultChannel = base.Hub.LoginManager.LocalUserId.ToString();
			Hashtable hashtable = Dot.Object("push", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnGetPushToken(null, hashtable);
			}
			else
			{
				this._api.GetPushToken(new Action<string, Hashtable>(this.OnGetPushToken));
			}
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x0009F328 File Offset: 0x0009D528
		public void Update()
		{
			this._deffered.Dispatch();
			if (!this._gotToken)
			{
				string @string = PlayerPrefs.GetString("Fuse_AndroidToken", string.Empty);
				if (string.IsNullOrEmpty(@string))
				{
					@string = PlayerPrefs.GetString("OL_AndroidToken", string.Empty);
				}
				if (!string.IsNullOrEmpty(@string))
				{
					this._gotToken = true;
					this.OnGCMRegistered(@string);
				}
			}
			if (this._ackSend.Count > 0 && this._socket != null && this._socket.State == WebSocketState.Open && (DateTime.Now - this._ackStart).TotalMilliseconds > (double)this._config.AckFlush)
			{
				Debug.Log("Acking {0} messages", new object[]
				{
					this._ackSend.Count
				});
				this._socket.SendUTF8(JSON.Stringify(this._ackSend));
				this._ackSend.Clear();
			}
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x0009F42C File Offset: 0x0009D62C
		private void OnGCMRegistered(string token)
		{
			Debug.Log("OnGCMRegistered: {0}", new object[]
			{
				token
			});
			try
			{
				Hub.Instance.NotificationsManager.RegisterPushToken(token);
			}
			catch (Exception ex)
			{
				Debug.LogError("PushManager.OnGCMRegistered error: " + ex.ToString(), new object[0]);
			}
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x0009F4A0 File Offset: 0x0009D6A0
		private void OnGCMMessage(string message)
		{
			Debug.Log("OnGCMMessage: {0}", new object[]
			{
				message
			});
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x0009F4B8 File Offset: 0x0009D6B8
		private void OnGCMMessageOpened(string messageData)
		{
			Debug.Log("OnGCMMessageOpened: {0}", new object[]
			{
				messageData
			});
			Hashtable hashtable = JSON.Parse(messageData) as Hashtable;
			if (hashtable == null)
			{
				Debug.LogError("OnGCMMessageOpened Error!  Unable to parse message data", new object[0]);
				return;
			}
			string text = Dot.String("data", hashtable, null);
			if (text != null)
			{
				object obj = JSON.Parse(text);
				if (obj != null)
				{
					Dot.Set("data", hashtable, obj);
				}
			}
			hashtable.Remove("android.intent.extra.ALARM_COUNT");
			hashtable.Remove("collapse_key");
			hashtable.Remove("android.support.content.wakelockid");
			Hub.Instance.NotificationsManager.PushNotificationOpened(hashtable);
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x0009F55C File Offset: 0x0009D75C
		private void OnSentApplePushToken(string error)
		{
			if (!string.IsNullOrEmpty(error))
			{
				Debug.Log("failed to send push token  " + error, new object[0]);
			}
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x0009F580 File Offset: 0x0009D780
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x0009F5B4 File Offset: 0x0009D7B4
		public override void Dispose()
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x0009F5CC File Offset: 0x0009D7CC
		public void UpdateToken()
		{
			this._api.GetPushToken(new Action<string, Hashtable>(this.OnGetPushToken));
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x0009F5E8 File Offset: 0x0009D7E8
		private Manager GetManagerById(int managerId)
		{
			Manager manager;
			if (!this._managersCache.TryGetValue(managerId, out manager))
			{
				string managerName;
				if (this._managersIdMap.TryGetValue(managerId, out managerName))
				{
					manager = this.GetManagerByName(managerName);
				}
				else
				{
					Debug.LogError("Unknown manager id: " + managerId, new object[0]);
					manager = null;
				}
				this._managersCache[managerId] = manager;
			}
			return manager;
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x0009F654 File Offset: 0x0009D854
		private Manager GetManagerByName(string managerName)
		{
			Manager manager = base.Hub.GetManager(managerName);
			if (manager == null)
			{
				Debug.LogError("Failed to find manager: " + managerName, new object[0]);
			}
			return manager;
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x0009F68C File Offset: 0x0009D88C
		private void SetupSocket()
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
			this._socket = new WebSocket();
			this._socket.OnConnect += this.OnConnect;
			this._socket.OnError += this.OnError;
			this._socket.OnMessage += this.OnMessage;
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x0009F700 File Offset: 0x0009D900
		private void OnConnect()
		{
			this._deffered.Defer(new Action(delegate
			{
				if (this.OnConnected != null)
				{
					this.OnConnected();
				}
			}), new object[0]);
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x0009F720 File Offset: 0x0009D920
		public void SimpleRPC(string type, Hashtable args)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(type);
			if (args != null)
			{
				arrayList.Add(args);
			}
			string message = JSON.Stringify(arrayList);
			if (this._socket != null)
			{
				this._socket.SendUTF8(message);
			}
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x0009F768 File Offset: 0x0009D968
		private bool HandleMessageCompact(Hashtable obj)
		{
			int num = Dot.Integer("c", obj, 0);
			bool result = false;
			if (num > 0)
			{
				result = true;
				Manager managerById = this.GetManagerById(num);
				if (managerById == null)
				{
					Debug.LogError("Failed to find manager: " + num, new object[0]);
				}
				else
				{
					string message = Dot.String("m", obj, string.Empty);
					object payload = Dot.Find("p", obj);
					managerById.Async(message, payload);
				}
			}
			return result;
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x0009F7E8 File Offset: 0x0009D9E8
		private void HandleMessage(Hashtable obj)
		{
			if (this.HandleMessageCompact(obj))
			{
				return;
			}
			string text = Dot.String("component", obj, string.Empty);
			string text2 = Dot.String("message", obj, string.Empty);
			object obj2 = Dot.Find("payload", obj);
			string text3 = Dot.String("id", obj, string.Empty);
			string text4 = Dot.String("channel", obj, this._defaultChannel);
			Debug.Log("Async Channel:{0}, Id:{1}, Component:{2}, Message:{3}, Payload:{4}", new object[]
			{
				text4,
				text3,
				text,
				text2,
				obj2
			});
			if (!string.IsNullOrEmpty(text3))
			{
				if (this._ackSeen.Contains(text3))
				{
					Debug.Log("Skipping already handled message {0}", new object[]
					{
						text3
					});
					return;
				}
				this._ackSeen.Push(text3);
				this._ackSend.Add(text3);
				if (this._ackSend.Count == 1)
				{
					this._ackStart = DateTime.Now;
				}
			}
			Manager manager = base.Hub.GetManager(text);
			if (manager != null)
			{
				manager.Async(text4, text2, obj2);
			}
			else
			{
				Debug.LogError("Failed to find manager: " + text, new object[0]);
			}
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x0009F91C File Offset: 0x0009DB1C
		private void OnMessage(string data)
		{
			this._deffered.Defer(new Action(delegate
			{
				try
				{
					Hashtable obj = (Hashtable)JSON.Parse(data);
					this.HandleMessage(obj);
				}
				catch (Exception arg)
				{
					Debug.LogError("Failed to parse async notification " + arg, new object[0]);
				}
			}), new object[0]);
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x0009F95C File Offset: 0x0009DB5C
		public void OnMessage(Hashtable obj)
		{
			this.HandleMessage(obj);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x0009F968 File Offset: 0x0009DB68
		private void OnError(string error)
		{
			this._deffered.Defer(new Action(delegate
			{
				Debug.Log("Lost connect to push server: " + error, new object[0]);
				if (this.OnDisconnected != null)
				{
					this.OnDisconnected();
				}
				Coroutines.SetTimeout(delegate
				{
					this.ConnectWebsocket();
				}, 1000);
			}), new object[0]);
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x0009F9A8 File Offset: 0x0009DBA8
		private void ConnectWebsocket()
		{
			if (base.State != SubSystemState.Connected)
			{
				return;
			}
			if (this._socket == null)
			{
				this.SetupSocket();
			}
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._url, Hub.Instance.Config.PushManagerConfig.Protocol, null);
			}
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x0009FA0C File Offset: 0x0009DC0C
		private void DisconnectWebsocket()
		{
			if (this._socket != null && this._socket.State == WebSocketState.Open)
			{
				this._socket.Reset();
			}
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x0009FA38 File Offset: 0x0009DC38
		private void OnGetPushToken(string error, Hashtable result)
		{
			string text = Dot.String("websocket", result, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				this.DisconnectWebsocket();
				this._url = new Uri(text);
				base.State = SubSystemState.Connected;
				this.ConnectWebsocket();
			}
			else
			{
				base.State = SubSystemState.Error;
			}
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x0009FA8C File Offset: 0x0009DC8C
		public WebSocketState GetSocketState()
		{
			return this._socket.State;
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x0009FA9C File Offset: 0x0009DC9C
		public int TimeSinceLastPing()
		{
			return this._socket.TimeSinceLastPing;
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x0009FAAC File Offset: 0x0009DCAC
		public static Id GetPushChannelId(string channel)
		{
			string value = Regex.Match(channel, "\\d+").Value;
			return new Id(value);
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x0009FAD0 File Offset: 0x0009DCD0
		public override void Async(string channel, string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (PushManager.<>f__switch$map23 == null)
				{
					PushManager.<>f__switch$map23 = new Dictionary<string, int>(1)
					{
						{
							"updatetoken",
							0
						}
					};
				}
				int num;
				if (PushManager.<>f__switch$map23.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Hub.Instance.PushManager.UpdateToken();
					}
				}
			}
		}

		// Token: 0x04001808 RID: 6152
		public Action OnDisconnected;

		// Token: 0x04001809 RID: 6153
		public Action OnConnected;

		// Token: 0x0400180A RID: 6154
		private PushManagerConfig _config;

		// Token: 0x0400180B RID: 6155
		private PushAPI _api;

		// Token: 0x0400180C RID: 6156
		private WebSocket _socket;

		// Token: 0x0400180D RID: 6157
		private Deferred _deffered;

		// Token: 0x0400180E RID: 6158
		private Uri _url;

		// Token: 0x0400180F RID: 6159
		private bool _gotToken;

		// Token: 0x04001810 RID: 6160
		private string _defaultChannel = string.Empty;

		// Token: 0x04001811 RID: 6161
		private CircularBuffer _ackSeen;

		// Token: 0x04001812 RID: 6162
		private ArrayList _ackSend = new ArrayList();

		// Token: 0x04001813 RID: 6163
		private DateTime _ackStart;

		// Token: 0x04001814 RID: 6164
		private Dictionary<int, string> _managersIdMap;

		// Token: 0x04001815 RID: 6165
		private Dictionary<int, Manager> _managersCache;
	}
}
