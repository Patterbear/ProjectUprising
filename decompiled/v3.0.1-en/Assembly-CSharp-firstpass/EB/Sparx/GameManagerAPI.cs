using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000494 RID: 1172
	public class GameManagerAPI : IDisposable
	{
		// Token: 0x06001D1E RID: 7454 RVA: 0x0007B794 File Offset: 0x00079994
		public GameManagerAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x0007B7B0 File Offset: 0x000799B0
		public void DisconnectEndPoints()
		{
			Coroutines.NextFrame(delegate
			{
				if (this == null || this._masterServerEndpoints == null)
				{
					return;
				}
				foreach (KeyValuePair<string, EndPoint> keyValuePair in this._masterServerEndpoints)
				{
					keyValuePair.Value.Dispose();
				}
				this._masterServerEndpoints.Clear();
			});
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x0007B7C4 File Offset: 0x000799C4
		private EndPoint GetEndPoint(MasterServer server)
		{
			EndPoint endPoint;
			if (this._masterServerEndpoints.TryGetValue(server.EndPoint, out endPoint))
			{
				return endPoint;
			}
			endPoint = server.CreateEndPoint();
			this._masterServerEndpoints.Add(server.EndPoint, endPoint);
			return endPoint;
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x0007B808 File Offset: 0x00079A08
		public MasterServer[] ParseMasterServers(ArrayList arrayList)
		{
			List<MasterServer> list = new List<MasterServer>();
			if (arrayList != null)
			{
				foreach (object data in arrayList)
				{
					list.Add(new MasterServer(data));
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x0007B884 File Offset: 0x00079A84
		public void GetMasterServers(Action<string, MasterServer[]> callback)
		{
			Request request = this._api.Get("/master/list");
			this._api.Service(request, delegate(Response r)
			{
				if (r.sucessful)
				{
					callback(null, this.ParseMasterServers(r.arrayList));
				}
				else
				{
					callback(r.localizedError, null);
				}
			});
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x0007B8D0 File Offset: 0x00079AD0
		public void PingMasterServer(MasterServer server, Action<string, MasterServer> callback)
		{
			QosProbe qosProbe = new QosProbe(4, 2000, 128, server.Hostname, server.PingPort);
			qosProbe.OnComplete += delegate()
			{
				Debug.Log("Probes complete " + qosProbe.AvgPing, new object[0]);
				server.Ping = qosProbe.AvgPing;
				if (qosProbe.Data != null && qosProbe.Data.Length > 0)
				{
					try
					{
						string @string = Encoding.GetString(qosProbe.Data);
						object obj = JSON.Parse(@string);
						server.GameCount = Dot.Integer("g", obj, 0);
						server.PlayerCount = Dot.Integer("p", obj, 0);
					}
					catch
					{
					}
				}
				callback(null, server);
				qosProbe.Dispose();
			};
			qosProbe.OnError += delegate(string obj)
			{
				callback(obj, server);
				qosProbe.Dispose();
			};
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x0007B94C File Offset: 0x00079B4C
		public void JoinGame(MasterServer server, long gameId, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("joinGame", new ArrayList
			{
				gameId,
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x0007B9A4 File Offset: 0x00079BA4
		public void FindPrivateGame(string name, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/push/key-get");
			request.AddData("key", name);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x0007B9F4 File Offset: 0x00079BF4
		public void ResetServer(MasterServer server, int maxPlayers, Hashtable attributes, Hashtable playerAttributes, string privateKey, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("resetServer", new ArrayList
			{
				new Hashtable
				{
					{
						"max_players",
						maxPlayers
					},
					{
						"attributes",
						attributes
					},
					{
						"private",
						privateKey
					}
				},
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x0007BA78 File Offset: 0x00079C78
		public void ListGames(MasterServer server, Hashtable attributes, Action<string, MasterServerGame[]> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("listGames", new ArrayList
			{
				attributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("List Games Error:" + err, new object[0]);
					callback(err, null);
					return;
				}
				List<MasterServerGame> list = new List<MasterServerGame>();
				ArrayList arrayList = (ArrayList)obj;
				foreach (object data in arrayList)
				{
					list.Add(new MasterServerGame(data));
				}
				callback(null, list.ToArray());
			});
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x0007BAC0 File Offset: 0x00079CC0
		public void FindGame(MasterServer server, Hashtable queryAttributes, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("find", new ArrayList
			{
				queryAttributes,
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x0007BB14 File Offset: 0x00079D14
		public void FindOrCreateGame(MasterServer server, Hashtable queryAttributes, int maxPlayers, Hashtable resetAttributes, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("findOrCreate", new ArrayList
			{
				queryAttributes,
				new Hashtable
				{
					{
						"max_players",
						maxPlayers
					},
					{
						"attributes",
						resetAttributes
					}
				},
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x0007BB94 File Offset: 0x00079D94
		public void Dispose()
		{
			foreach (EndPoint endPoint in this._masterServerEndpoints.Values)
			{
				endPoint.Dispose();
			}
			this._masterServerEndpoints.Clear();
		}

		// Token: 0x0400136B RID: 4971
		private EndPoint _api;

		// Token: 0x0400136C RID: 4972
		private Dictionary<string, EndPoint> _masterServerEndpoints = new Dictionary<string, EndPoint>();
	}
}
