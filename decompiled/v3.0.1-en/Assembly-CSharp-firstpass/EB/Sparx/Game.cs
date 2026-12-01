using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005DC RID: 1500
	public class Game : IDisposable
	{
		// Token: 0x06002991 RID: 10641 RVA: 0x000A94DC File Offset: 0x000A76DC
		public Game(GameParams pars)
		{
			this._pars = pars;
			this._network = NetworkFactory.Create(pars.Url);
			this._network.OnConnect += this.OnNetworkConnect;
			this._network.OnError += this.OnNetworkError;
			this._network.OnReceive += this.OnNetworkReceive;
			this._network.OnDisconnect += this.OnNetworkDisconnect;
			Screen.sleepTimeout = -1;
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002992 RID: 10642 RVA: 0x000A9598 File Offset: 0x000A7798
		public Player LocalPlayer
		{
			get
			{
				return this._local;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002993 RID: 10643 RVA: 0x000A95A0 File Offset: 0x000A77A0
		public Player HostPlayer
		{
			get
			{
				return (this._players.Count <= 0) ? null : this._players[0];
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06002994 RID: 10644 RVA: 0x000A95C8 File Offset: 0x000A77C8
		public List<Player> Players
		{
			get
			{
				return this._players;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002995 RID: 10645 RVA: 0x000A95D0 File Offset: 0x000A77D0
		public Hashtable Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002996 RID: 10646 RVA: 0x000A95D8 File Offset: 0x000A77D8
		public bool Connected
		{
			get
			{
				return this._sentJoin;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002997 RID: 10647 RVA: 0x000A95E0 File Offset: 0x000A77E0
		public long Id
		{
			get
			{
				return this._pars.GameId;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06002998 RID: 10648 RVA: 0x000A95F0 File Offset: 0x000A77F0
		public bool IsHost
		{
			get
			{
				return this._local != null && this._local.IsHost;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002999 RID: 10649 RVA: 0x000A9610 File Offset: 0x000A7810
		public bool Started
		{
			get
			{
				return this._started;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x0600299A RID: 10650 RVA: 0x000A9618 File Offset: 0x000A7818
		public string PrivateKey
		{
			get
			{
				return this._privateKey;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x0600299B RID: 10651 RVA: 0x000A9620 File Offset: 0x000A7820
		public bool IsPrivate
		{
			get
			{
				return !string.IsNullOrEmpty(this._privateKey);
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x0600299C RID: 10652 RVA: 0x000A9630 File Offset: 0x000A7830
		public NetworkStats Stats
		{
			get
			{
				return this._network.Stats;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x0600299D RID: 10653 RVA: 0x000A9640 File Offset: 0x000A7840
		public Network Network
		{
			get
			{
				return this._network;
			}
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000A9648 File Offset: 0x000A7848
		public void Connect()
		{
			this._network.Connect(this._pars.Url, this._pars.ConnId);
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x000A966C File Offset: 0x000A786C
		public void Update()
		{
			this._network.Update();
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000A967C File Offset: 0x000A787C
		public void Disconnect(bool now)
		{
			this._wantDisconnect = true;
			this._network.Disconnect(now);
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x000A9694 File Offset: 0x000A7894
		public void LeaveGame(string message)
		{
			this._disconnectMessage = message;
			this.Disconnect(false);
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x000A96A4 File Offset: 0x000A78A4
		public void Dispose()
		{
			this._network.Dispose();
			Screen.sleepTimeout = -2;
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x000A96B8 File Offset: 0x000A78B8
		public virtual void Start()
		{
			if (this.IsHost && !this._started && !this._sentStart)
			{
				this._sentStart = true;
				this.SendGameCommand(0U, "start", null);
			}
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x000A96F0 File Offset: 0x000A78F0
		public virtual void End()
		{
			if (this.IsHost && this._started && !this._sentEnd)
			{
				this._sentEnd = true;
				this.SendGameCommand(0U, "end", null);
			}
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x000A9728 File Offset: 0x000A7928
		public Player GetPlayer(uint playerId)
		{
			foreach (Player player in this._players)
			{
				if (player.PlayerId == playerId)
				{
					return player;
				}
			}
			return null;
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x000A97A0 File Offset: 0x000A79A0
		public Player GetPlayer(Id userId)
		{
			foreach (Player player in this._players)
			{
				if (player.UserId == userId)
				{
					return player;
				}
			}
			return null;
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x000A981C File Offset: 0x000A7A1C
		public void SetAttributes(Hashtable values)
		{
			if (this.IsHost)
			{
				this.SendGameCommand(0U, "attributes", values);
				foreach (object obj in values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					this._attributes[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
			}
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000A98B0 File Offset: 0x000A7AB0
		public void UpdatePlayerAttributes(Hashtable values)
		{
			if (this.LocalPlayer != null)
			{
				Dot.DeepCopy(values, this.LocalPlayer.Attributes);
			}
			this.SendGameCommand(0U, "playerattributes", values);
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x000A98E8 File Offset: 0x000A7AE8
		public void SendTo(uint playerId, Channel channel, Buffer data)
		{
			Packet packet = new Packet(channel, data);
			this._network.SendTo(playerId, packet);
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x000A990C File Offset: 0x000A7B0C
		public void Broadcast(Channel channel, Buffer data)
		{
			Packet packet = new Packet(channel, data);
			this._network.Broadcast(packet);
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x000A9930 File Offset: 0x000A7B30
		public void SendGameCommand(uint playerId, string command, object data)
		{
			string text = command;
			if (data != null)
			{
				text = text + ":" + JSON.Stringify(data);
			}
			this._network.SendTo(playerId, new Packet(Channel.Manager_Reliable, text));
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x000A996C File Offset: 0x000A7B6C
		public void WaitKickPlayer(Id playerId)
		{
			if (this.IsHost)
			{
				this._toKick.Add(playerId);
			}
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x000A9988 File Offset: 0x000A7B88
		public void KickPlayer(uint playerId)
		{
			if (this.IsHost)
			{
				this.SendGameCommand(0U, "kick", playerId);
			}
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x000A99A8 File Offset: 0x000A7BA8
		private void OnReceiveGameCommand(uint playerId, string command, object data)
		{
			Debug.Log("Got game command {0} {1}", new object[]
			{
				command,
				data
			});
			switch (command)
			{
			case "private":
				this._privateKey = data.ToString();
				break;
			case "attributes":
				if (data is Hashtable)
				{
					Debug.Log("Updating attributes", new object[0]);
					this._attributes = new Hashtable((Hashtable)data);
					if (this._sentJoin)
					{
						this._pars.Listener.OnAttributesUpdated(this);
					}
				}
				break;
			case "roster":
			{
				ArrayList arrayList = (ArrayList)data;
				List<Player> list = new List<Player>();
				List<Player> list2 = new List<Player>();
				List<Player> list3 = new List<Player>();
				foreach (object obj in arrayList)
				{
					Player player = new Player(obj);
					Player player2 = this.GetPlayer(player.PlayerId);
					if (player2 == null)
					{
						list2.Add(player);
					}
					else
					{
						player2.Update(obj);
						player = player2;
					}
					list.Add(player);
				}
				List<Player> players = this._players;
				this._players = list;
				foreach (Player player3 in players)
				{
					if (this.GetPlayer(player3.PlayerId) == null)
					{
						list3.Add(player3);
					}
				}
				for (int i = 0; i < this._players.Count; i++)
				{
					this._players[i].Index = i;
				}
				if (this._sentJoin)
				{
					foreach (Player player4 in list3)
					{
						this._pars.Listener.OnPlayerLeft(this, player4);
					}
					foreach (Player player5 in list2)
					{
						this._pars.Listener.OnPlayerJoined(this, player5);
					}
				}
				else
				{
					this._sentJoin = true;
					this._local = this.GetPlayer(this._pars.ConnId);
					this._pars.Listener.OnJoinedGame(this);
				}
				break;
			}
			case "start":
				this._sentEnd = false;
				this._started = true;
				this._pars.Listener.OnGameStarted(this);
				break;
			case "end":
				this._sentStart = false;
				this._started = false;
				this._pars.Listener.OnGameEnded(this);
				break;
			case "kick":
				this._disconnectMessage = "ID_SPARX_ERROR_GAME_KICKED";
				this.Disconnect(false);
				break;
			}
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x000A9D94 File Offset: 0x000A7F94
		private void OnNetworkConnect()
		{
			Debug.Log("Network connected, sending hello", new object[0]);
			this.SendGameCommand(0U, "hello", null);
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x000A9DB4 File Offset: 0x000A7FB4
		private void OnNetworkReceive(uint playerId, Packet packet)
		{
			switch (packet.Channel)
			{
			case Channel.Manager_Reliable:
			case Channel.Manager_Unreliable:
			{
				string text = packet.Utf8Data;
				object data = null;
				int num = text.IndexOf(':');
				if (num > 0)
				{
					data = JSON.Parse(text.Substring(num + 1));
					text = text.Substring(0, num);
				}
				this.OnReceiveGameCommand(playerId, text, data);
				break;
			}
			case Channel.Game_Reliable:
			case Channel.Game_UnReliable:
			{
				Player player = this.GetPlayer(playerId);
				this._pars.Listener.OnReceive(this, player, packet);
				break;
			}
			}
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x000A9E44 File Offset: 0x000A8044
		private void OnNetworkDisconnect(string message)
		{
			Debug.Log("OnNetworkDisconnect: " + message, new object[0]);
			if (!string.IsNullOrEmpty(this._disconnectMessage))
			{
				message = Localizer.GetString(this._disconnectMessage);
			}
			else if (!this._wantDisconnect)
			{
				message = Localizer.GetString("ID_SPARX_ERROR_GAME_LOST_CONNECTION");
			}
			Hub.Instance.GameManager.DestroyGameSoon(message);
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x000A9EB0 File Offset: 0x000A80B0
		private void OnNetworkError(string error)
		{
			Debug.LogError("OnNetworkError: " + error, new object[0]);
			Hub.Instance.GameManager.DestroyGameSoon(error);
		}

		// Token: 0x04001961 RID: 6497
		private readonly GameParams _pars;

		// Token: 0x04001962 RID: 6498
		private Network _network;

		// Token: 0x04001963 RID: 6499
		private List<Player> _players = new List<Player>();

		// Token: 0x04001964 RID: 6500
		private Player _local;

		// Token: 0x04001965 RID: 6501
		private Hashtable _attributes = new Hashtable();

		// Token: 0x04001966 RID: 6502
		private bool _sentJoin;

		// Token: 0x04001967 RID: 6503
		private bool _sentStart;

		// Token: 0x04001968 RID: 6504
		private bool _sentEnd;

		// Token: 0x04001969 RID: 6505
		private bool _started;

		// Token: 0x0400196A RID: 6506
		private string _disconnectMessage = string.Empty;

		// Token: 0x0400196B RID: 6507
		private bool _wantDisconnect;

		// Token: 0x0400196C RID: 6508
		private string _privateKey;

		// Token: 0x0400196D RID: 6509
		private HashSet<Id> _toKick = new HashSet<Id>();
	}
}
