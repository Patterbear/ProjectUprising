using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200052C RID: 1324
	public class GameManager : SubSystem, Updatable
	{
		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060022F0 RID: 8944 RVA: 0x0008F37C File Offset: 0x0008D57C
		// (set) Token: 0x060022F1 RID: 8945 RVA: 0x0008F384 File Offset: 0x0008D584
		public MasterServer[] MasterServers { get; private set; }

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060022F2 RID: 8946 RVA: 0x0008F390 File Offset: 0x0008D590
		public MasterServer BestMasterServer
		{
			get
			{
				if (this.MasterServers.Length > 0)
				{
					return this.MasterServers[0];
				}
				return null;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060022F3 RID: 8947 RVA: 0x0008F3AC File Offset: 0x0008D5AC
		// (set) Token: 0x060022F4 RID: 8948 RVA: 0x0008F3B4 File Offset: 0x0008D5B4
		public Game Game { get; private set; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x0008F3C0 File Offset: 0x0008D5C0
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x0008F3C4 File Offset: 0x0008D5C4
		public override void Initialize(Config config)
		{
			this._config = config.GameManagerConfig;
			this._api = new GameManagerAPI(base.Hub.ApiEndPoint);
			this.MasterServers = new MasterServer[0];
			NetworkFactory.Register("null", typeof(NetworkNull));
			NetworkFactory.Register("ws", typeof(NetworkWS));
			NetworkFactory.Register("wss", typeof(NetworkWS));
			BugReport.OnBugReport += this.OnCrash;
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x0008F44C File Offset: 0x0008D64C
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			ArrayList arrayList = Dot.Array("master", base.Hub.LoginManager.LoginData, null);
			if (arrayList != null)
			{
				this.OnGetMasterServers(null, this._api.ParseMasterServers(arrayList));
			}
			else
			{
				this.RefreshMasterServerList();
			}
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x0008F4A0 File Offset: 0x0008D6A0
		public void Update()
		{
			if (this.Game != null)
			{
				this.Game.Update();
				if (this._config.Listener != null)
				{
					this._config.Listener.OnUpdate(this.Game);
				}
			}
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x0008F4EC File Offset: 0x0008D6EC
		public override void Disconnect(bool isLogout)
		{
			if (!isLogout && this.Game != null && this.Game.Network.IsLocal)
			{
				return;
			}
			this.DestroyGameInternal(string.Empty);
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x0008F52C File Offset: 0x0008D72C
		private void OnCrash()
		{
			if (this.Game != null)
			{
				this.Game.Disconnect(true);
			}
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x0008F548 File Offset: 0x0008D748
		public override void Dispose()
		{
			this._api.Dispose();
			if (this.Game != null)
			{
				this.Game.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x0008F57C File Offset: 0x0008D77C
		public MasterServer GetMasterServer(string name)
		{
			foreach (MasterServer masterServer in this.MasterServers)
			{
				if (masterServer.Name == name)
				{
					return masterServer;
				}
			}
			return null;
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x0008F5BC File Offset: 0x0008D7BC
		public void ListGames(MasterServer server, Hashtable attributes, Action complete)
		{
			this._api.ListGames(server, attributes, delegate(string err, MasterServerGame[] games)
			{
				if (string.IsNullOrEmpty(err))
				{
					server.Games = games;
				}
				if (complete != null)
				{
					complete();
				}
			});
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x0008F5FC File Offset: 0x0008D7FC
		public void FindGame(GameManager.FindGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.FindGame(walk.Server, pars.SearchAttributes, pars.PlayerAttributes, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x0008F644 File Offset: 0x0008D844
		public void FindOrCreateGame(GameManager.FindOrCreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.FindOrCreateGame(walk.Server, pars.SearchAttributes, pars.MaxPlayers, pars.ResetAttributes, pars.PlayerAttributes, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x0008F68C File Offset: 0x0008D88C
		public void DestroyGameSoon(string err)
		{
			Coroutines.NextFrame(delegate
			{
				if (this == null)
				{
					return;
				}
				this.DestroyGameInternal(err);
			});
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x0008F6C0 File Offset: 0x0008D8C0
		private void DestroyGameInternal(string error)
		{
			if (this.Game != null)
			{
				this._config.Listener.OnLeaveGame(this.Game, error);
				this.Game.Dispose();
				this.Game = null;
			}
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x0008F704 File Offset: 0x0008D904
		public void LeaveGame()
		{
			if (this.Game != null)
			{
				this.Game.Disconnect(false);
			}
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x0008F720 File Offset: 0x0008D920
		public void RefreshMasterServerList()
		{
			this._api.GetMasterServers(new Action<string, MasterServer[]>(this.OnGetMasterServers));
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x0008F73C File Offset: 0x0008D93C
		public Game CreateLocalGame(GameManager.LocalCreateGameParams pars)
		{
			this.OnJoinGameResult(string.Empty, new Hashtable
			{
				{
					"connId",
					1
				},
				{
					"gameId",
					1
				},
				{
					"url",
					"null://locahost"
				}
			});
			this.Game.SetAttributes(pars.Attributes);
			this.Game.SetAttributes(pars.CampaignAttributes);
			this.Game.HostPlayer.Update(new Hashtable
			{
				{
					"attributes",
					pars.PlayerAttributes
				}
			});
			if (pars.AIPlayers != null)
			{
				this.Game.SendGameCommand(0U, "ai", pars.AIPlayers);
			}
			return this.Game;
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x0008F804 File Offset: 0x0008DA04
		public void CreateOrJoinPrivateGame(string key, GameManager.CreateGameParams pars)
		{
			this._api.FindPrivateGame(key, delegate(string error, Hashtable game)
			{
				if (!string.IsNullOrEmpty(error))
				{
					this._config.Listener.OnJoinGameFailed(error);
					return;
				}
				long num = Dot.Long("gameId", game, 0L);
				string name = Dot.String("master", game, string.Empty);
				if (num <= 0L)
				{
					new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
					{
						pars.PlayerAttributes["ping"] = walk.Server.Ping;
						this._api.ResetServer(walk.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, key, new Action<string, object>(walk.OnResult));
					});
					return;
				}
				MasterServer masterServer = this.GetMasterServer(name);
				if (masterServer == null)
				{
					this._config.Listener.OnJoinGameFailed(Localizer.GetString("ID_SPARX_ERROR_MASTER_SERVER_UNKNOWN"));
					return;
				}
				this._api.JoinGame(masterServer, num, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
			});
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x0008F84C File Offset: 0x0008DA4C
		public void CreatePrivateGame(string key, GameManager.CreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.ResetServer(walk.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, key, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x0008F898 File Offset: 0x0008DA98
		public void JoinPrivateGame(string key, GameManager.CreateGameParams pars)
		{
			this._api.FindPrivateGame(key, delegate(string error, Hashtable game)
			{
				if (!string.IsNullOrEmpty(error))
				{
					this._config.Listener.OnJoinGameFailed(error);
					return;
				}
				long num = Dot.Long("gameId", game, 0L);
				string name = Dot.String("master", game, string.Empty);
				if (num > 0L)
				{
					MasterServer masterServer = this.GetMasterServer(name);
					if (masterServer == null)
					{
						this._config.Listener.OnJoinGameFailed(Localizer.GetString("ID_SPARX_ERROR_MASTER_SERVER_UNKNOWN"));
						return;
					}
					this._api.JoinGame(masterServer, num, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
				}
			});
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x0008F8D4 File Offset: 0x0008DAD4
		public void CreateGame(MasterServer server, GameManager.CreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers obj)
			{
				this._api.ResetServer(obj.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, null, new Action<string, object>(obj.OnResult));
			});
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x0008F91C File Offset: 0x0008DB1C
		public void JoinGame(MasterServer server, GameManager.JoinGameParams pars)
		{
			this._api.JoinGame(server, pars.GameId, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x0008F950 File Offset: 0x0008DB50
		private void OnJoinGameResult(string err, object result)
		{
			long num = Dot.Long("gameId", result, 0L);
			if (!string.IsNullOrEmpty(err) || num == 0L)
			{
				Debug.LogError("Join game (" + num.ToString() + ") failed: " + err, new object[0]);
				if (!Localizer.GetString(err, out err))
				{
					err = Localizer.GetString("ID_SPARX_ERROR_JOIN_GAME");
				}
				this._config.Listener.OnJoinGameFailed(err);
				return;
			}
			Debug.Log("Connecting to game", new object[0]);
			this.Game = new Game(new GameParams(result)
			{
				Listener = this._config.Listener
			});
			this.Game.Connect();
			this._api.DisconnectEndPoints();
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x0008FA14 File Offset: 0x0008DC14
		private void OnGetMasterServers(string error, MasterServer[] list)
		{
			if (!string.IsNullOrEmpty(error) || list.Length == 0)
			{
				Debug.LogError("Failed to get master server list!", new object[0]);
				base.FatalError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				return;
			}
			base.State = SubSystemState.Connected;
			if (this._config.PingEnabled)
			{
				this.MasterServers = list;
				this._pingsRemaining = this.MasterServers.Length;
				foreach (MasterServer server in this.MasterServers)
				{
					this._api.PingMasterServer(server, new Action<string, MasterServer>(this.OnPingResult));
				}
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x0008FAC4 File Offset: 0x0008DCC4
		private void OnPingResult(string error, MasterServer server)
		{
			Debug.Log("Ping Result: " + server, new object[0]);
			this._pingsRemaining--;
			if (this._pingsRemaining == 0)
			{
				Debug.Log("Ping complete", new object[0]);
				Array.Sort<MasterServer>(this.MasterServers, (MasterServer m1, MasterServer m2) => m1.CompareTo(m2));
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x0008FB40 File Offset: 0x0008DD40
		private void OnListGames(string error, MasterServerGame[] result)
		{
			Debug.Log("OnListGames {0}, {1}", new object[]
			{
				error,
				result
			});
		}

		// Token: 0x040015F6 RID: 5622
		private GameManagerAPI _api;

		// Token: 0x040015F7 RID: 5623
		private GameManagerConfig _config;

		// Token: 0x040015F8 RID: 5624
		private int _pingsRemaining;

		// Token: 0x0200052D RID: 1325
		public struct CreateGameParams
		{
			// Token: 0x040015FC RID: 5628
			public int MaxPlayers;

			// Token: 0x040015FD RID: 5629
			public Hashtable Attributes;

			// Token: 0x040015FE RID: 5630
			public Hashtable PlayerAttributes;
		}

		// Token: 0x0200052E RID: 1326
		public struct LocalCreateGameParams
		{
			// Token: 0x0600230F RID: 8975 RVA: 0x0008FB68 File Offset: 0x0008DD68
			public void AddAIPlayer(Hashtable attributes)
			{
				if (this.AIPlayers == null)
				{
					this.AIPlayers = new ArrayList();
				}
				Hashtable hashtable = new Hashtable();
				hashtable["uid"] = Hub.Instance.LoginManager.LocalUserId;
				hashtable["id"] = (long)this.AIPlayers.Count + 10L;
				hashtable["attributes"] = attributes;
				this.AIPlayers.Add(hashtable);
			}

			// Token: 0x040015FF RID: 5631
			public Hashtable Attributes;

			// Token: 0x04001600 RID: 5632
			public Hashtable PlayerAttributes;

			// Token: 0x04001601 RID: 5633
			public ArrayList AIPlayers;

			// Token: 0x04001602 RID: 5634
			public Hashtable CampaignAttributes;
		}

		// Token: 0x0200052F RID: 1327
		public struct JoinGameParams
		{
			// Token: 0x04001603 RID: 5635
			public long GameId;

			// Token: 0x04001604 RID: 5636
			public Hashtable PlayerAttributes;
		}

		// Token: 0x02000530 RID: 1328
		public struct FindGameParams
		{
			// Token: 0x04001605 RID: 5637
			public Hashtable SearchAttributes;

			// Token: 0x04001606 RID: 5638
			public Hashtable PlayerAttributes;
		}

		// Token: 0x02000531 RID: 1329
		public struct FindOrCreateGameParams
		{
			// Token: 0x04001607 RID: 5639
			public int MaxPlayers;

			// Token: 0x04001608 RID: 5640
			public Hashtable SearchAttributes;

			// Token: 0x04001609 RID: 5641
			public Hashtable ResetAttributes;

			// Token: 0x0400160A RID: 5642
			public Hashtable PlayerAttributes;
		}

		// Token: 0x02000532 RID: 1330
		private class WalkServers
		{
			// Token: 0x06002310 RID: 8976 RVA: 0x0008FBE4 File Offset: 0x0008DDE4
			public WalkServers(MasterServer[] servers, Action<string, object> onDone, Action<GameManager.WalkServers> onNext)
			{
				this._onDone = onDone;
				this._onNext = onNext;
				this._servers = servers;
				this._index = 0;
				this.Next(string.Empty);
			}

			// Token: 0x1700053B RID: 1339
			// (get) Token: 0x06002311 RID: 8977 RVA: 0x0008FC14 File Offset: 0x0008DE14
			public MasterServer Server
			{
				get
				{
					return this._servers[this._index];
				}
			}

			// Token: 0x06002312 RID: 8978 RVA: 0x0008FC24 File Offset: 0x0008DE24
			public void OnResult(string err, object result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this._index++;
					this.Next(err);
				}
				else
				{
					this._onDone(err, result);
				}
			}

			// Token: 0x06002313 RID: 8979 RVA: 0x0008FC64 File Offset: 0x0008DE64
			private void Next(string err)
			{
				if (this._index < this._servers.Length)
				{
					this._onNext(this);
				}
				else if (this.ShouldRetryFromError(err))
				{
					Debug.LogError("Retrying after error walking servers: " + err, new object[0]);
					this._index = 0;
					this._retries++;
					this._onNext(this);
				}
				else
				{
					if (string.IsNullOrEmpty(err))
					{
						err = "ID_SPARX_ERROR_NOFREEGAMES";
					}
					this._onDone(err, null);
				}
			}

			// Token: 0x06002314 RID: 8980 RVA: 0x0008FCFC File Offset: 0x0008DEFC
			private bool ShouldRetryFromError(string err)
			{
				return false;
			}

			// Token: 0x0400160B RID: 5643
			private Action<string, object> _onDone;

			// Token: 0x0400160C RID: 5644
			private Action<GameManager.WalkServers> _onNext;

			// Token: 0x0400160D RID: 5645
			private MasterServer[] _servers;

			// Token: 0x0400160E RID: 5646
			private int _index;

			// Token: 0x0400160F RID: 5647
			private int _retries;
		}
	}
}
