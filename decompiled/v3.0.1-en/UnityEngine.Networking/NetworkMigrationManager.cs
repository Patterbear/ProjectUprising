using System;
using System.Collections.Generic;
using UnityEngine.Networking.Match;
using UnityEngine.Networking.NetworkSystem;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking
{
	// Token: 0x02000028 RID: 40
	[AddComponentMenu("Network/NetworkMigrationManager")]
	public class NetworkMigrationManager : MonoBehaviour
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0000DC58 File Offset: 0x0000BE58
		private void AddPendingPlayer(GameObject obj, int connectionId, NetworkInstanceId netId, short playerControllerId)
		{
			if (!this.m_PendingPlayers.ContainsKey(connectionId))
			{
				NetworkMigrationManager.ConnectionPendingPlayers value = default(NetworkMigrationManager.ConnectionPendingPlayers);
				value.players = new List<NetworkMigrationManager.PendingPlayerInfo>();
				this.m_PendingPlayers[connectionId] = value;
			}
			NetworkMigrationManager.PendingPlayerInfo item = default(NetworkMigrationManager.PendingPlayerInfo);
			item.netId = netId;
			item.playerControllerId = playerControllerId;
			item.obj = obj;
			this.m_PendingPlayers[connectionId].players.Add(item);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		private GameObject FindPendingPlayer(int connectionId, NetworkInstanceId netId, short playerControllerId)
		{
			if (this.m_PendingPlayers.ContainsKey(connectionId))
			{
				foreach (NetworkMigrationManager.PendingPlayerInfo pendingPlayerInfo in this.m_PendingPlayers[connectionId].players)
				{
					if (pendingPlayerInfo.netId == netId && pendingPlayerInfo.playerControllerId == playerControllerId)
					{
						return pendingPlayerInfo.obj;
					}
				}
			}
			return null;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000DD78 File Offset: 0x0000BF78
		private void RemovePendingPlayer(int connectionId)
		{
			this.m_PendingPlayers.Remove(connectionId);
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000DD88 File Offset: 0x0000BF88
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000DD90 File Offset: 0x0000BF90
		public bool hostMigration
		{
			get
			{
				return this.m_HostMigration;
			}
			set
			{
				this.m_HostMigration = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000DD9C File Offset: 0x0000BF9C
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0000DDA4 File Offset: 0x0000BFA4
		public bool showGUI
		{
			get
			{
				return this.m_ShowGUI;
			}
			set
			{
				this.m_ShowGUI = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000DDB0 File Offset: 0x0000BFB0
		// (set) Token: 0x06000276 RID: 630 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		public int offsetX
		{
			get
			{
				return this.m_OffsetX;
			}
			set
			{
				this.m_OffsetX = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0000DDC4 File Offset: 0x0000BFC4
		// (set) Token: 0x06000278 RID: 632 RVA: 0x0000DDCC File Offset: 0x0000BFCC
		public int offsetY
		{
			get
			{
				return this.m_OffsetY;
			}
			set
			{
				this.m_OffsetY = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000DDD8 File Offset: 0x0000BFD8
		public NetworkClient client
		{
			get
			{
				return this.m_Client;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000DDE0 File Offset: 0x0000BFE0
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000DDE8 File Offset: 0x0000BFE8
		public bool waitingToBecomeNewHost
		{
			get
			{
				return this.m_WaitingToBecomeNewHost;
			}
			set
			{
				this.m_WaitingToBecomeNewHost = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000DDF4 File Offset: 0x0000BFF4
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000DDFC File Offset: 0x0000BFFC
		public bool waitingReconnectToNewHost
		{
			get
			{
				return this.m_WaitingReconnectToNewHost;
			}
			set
			{
				this.m_WaitingReconnectToNewHost = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000DE08 File Offset: 0x0000C008
		public bool disconnectedFromHost
		{
			get
			{
				return this.m_DisconnectedFromHost;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000DE10 File Offset: 0x0000C010
		public bool hostWasShutdown
		{
			get
			{
				return this.m_HostWasShutdown;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000DE18 File Offset: 0x0000C018
		public MatchInfo matchInfo
		{
			get
			{
				return this.m_MatchInfo;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000DE20 File Offset: 0x0000C020
		public int oldServerConnectionId
		{
			get
			{
				return this.m_OldServerConnectionId;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000DE28 File Offset: 0x0000C028
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000DE30 File Offset: 0x0000C030
		public string newHostAddress
		{
			get
			{
				return this.m_NewHostAddress;
			}
			set
			{
				this.m_NewHostAddress = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000DE3C File Offset: 0x0000C03C
		public PeerInfoMessage[] peers
		{
			get
			{
				return this.m_Peers;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000DE44 File Offset: 0x0000C044
		public Dictionary<int, NetworkMigrationManager.ConnectionPendingPlayers> pendingPlayers
		{
			get
			{
				return this.m_PendingPlayers;
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000DE4C File Offset: 0x0000C04C
		private void Start()
		{
			this.Reset(-1);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000DE58 File Offset: 0x0000C058
		public void Reset(int reconnectId)
		{
			this.m_OldServerConnectionId = -1;
			this.m_WaitingToBecomeNewHost = false;
			this.m_WaitingReconnectToNewHost = false;
			this.m_DisconnectedFromHost = false;
			this.m_HostWasShutdown = false;
			ClientScene.SetReconnectId(reconnectId, this.m_Peers);
			if (NetworkManager.singleton != null)
			{
				NetworkManager.singleton.SetupMigrationManager(this);
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		internal void AssignAuthorityCallback(NetworkConnection conn, NetworkIdentity uv, bool authorityState)
		{
			PeerAuthorityMessage peerAuthorityMessage = new PeerAuthorityMessage();
			peerAuthorityMessage.connectionId = conn.connectionId;
			peerAuthorityMessage.netId = uv.netId;
			peerAuthorityMessage.authorityState = authorityState;
			if (LogFilter.logDebug)
			{
				Debug.Log("AssignAuthorityCallback send for netId" + uv.netId);
			}
			for (int i = 0; i < NetworkServer.connections.Count; i++)
			{
				NetworkConnection networkConnection = NetworkServer.connections[i];
				if (networkConnection != null)
				{
					networkConnection.Send(17, peerAuthorityMessage);
				}
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000DF40 File Offset: 0x0000C140
		public void Initialize(NetworkClient newClient, MatchInfo newMatchInfo)
		{
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkMigrationManager initialize");
			}
			this.m_Client = newClient;
			this.m_MatchInfo = newMatchInfo;
			newClient.RegisterHandlerSafe(11, new NetworkMessageDelegate(this.OnPeerInfo));
			newClient.RegisterHandlerSafe(17, new NetworkMessageDelegate(this.OnPeerClientAuthority));
			NetworkIdentity.clientAuthorityCallback = new NetworkIdentity.ClientAuthorityCallback(this.AssignAuthorityCallback);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000DFA8 File Offset: 0x0000C1A8
		public void DisablePlayerObjects()
		{
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkMigrationManager DisablePlayerObjects");
			}
			if (this.m_Peers == null)
			{
				return;
			}
			foreach (PeerInfoMessage peerInfoMessage in this.m_Peers)
			{
				if (peerInfoMessage.playerIds != null)
				{
					foreach (PeerInfoPlayer peerInfoPlayer in peerInfoMessage.playerIds)
					{
						if (LogFilter.logDev)
						{
							Debug.Log(string.Concat(new object[]
							{
								"DisablePlayerObjects disable player for ",
								peerInfoMessage.address,
								" netId:",
								peerInfoPlayer.netId,
								" control:",
								peerInfoPlayer.playerControllerId
							}));
						}
						GameObject gameObject = ClientScene.FindLocalObject(peerInfoPlayer.netId);
						if (gameObject != null)
						{
							gameObject.SetActive(false);
							this.AddPendingPlayer(gameObject, peerInfoMessage.connectionId, peerInfoPlayer.netId, peerInfoPlayer.playerControllerId);
						}
						else if (LogFilter.logWarn)
						{
							Debug.LogWarning(string.Concat(new object[]
							{
								"DisablePlayerObjects didnt find player Conn:",
								peerInfoMessage.connectionId,
								" NetId:",
								peerInfoPlayer.netId
							}));
						}
					}
				}
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000E114 File Offset: 0x0000C314
		public void SendPeerInfo()
		{
			if (!this.m_HostMigration)
			{
				return;
			}
			PeerListMessage peerListMessage = new PeerListMessage();
			List<PeerInfoMessage> list = new List<PeerInfoMessage>();
			for (int i = 0; i < NetworkServer.connections.Count; i++)
			{
				NetworkConnection networkConnection = NetworkServer.connections[i];
				if (networkConnection != null)
				{
					PeerInfoMessage peerInfoMessage = new PeerInfoMessage();
					string address;
					int port;
					NetworkID networkID;
					NodeID nodeID;
					byte b;
					NetworkTransport.GetConnectionInfo(NetworkServer.serverHostId, networkConnection.connectionId, out address, out port, out networkID, out nodeID, out b);
					peerInfoMessage.connectionId = networkConnection.connectionId;
					peerInfoMessage.port = port;
					if (i == 0)
					{
						peerInfoMessage.port = NetworkServer.listenPort;
						peerInfoMessage.isHost = true;
						peerInfoMessage.address = "<host>";
					}
					else
					{
						peerInfoMessage.address = address;
						peerInfoMessage.isHost = false;
					}
					List<PeerInfoPlayer> list2 = new List<PeerInfoPlayer>();
					foreach (PlayerController playerController in networkConnection.playerControllers)
					{
						if (playerController != null && playerController.unetView != null)
						{
							PeerInfoPlayer item;
							item.netId = playerController.unetView.netId;
							item.playerControllerId = playerController.unetView.playerControllerId;
							list2.Add(item);
						}
					}
					if (networkConnection.clientOwnedObjects != null)
					{
						foreach (NetworkInstanceId netId in networkConnection.clientOwnedObjects)
						{
							GameObject gameObject = NetworkServer.FindLocalObject(netId);
							if (!(gameObject == null))
							{
								NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
								if (component.playerControllerId == -1)
								{
									PeerInfoPlayer item2;
									item2.netId = netId;
									item2.playerControllerId = -1;
									list2.Add(item2);
								}
							}
						}
					}
					if (list2.Count > 0)
					{
						peerInfoMessage.playerIds = list2.ToArray();
					}
					list.Add(peerInfoMessage);
				}
			}
			peerListMessage.peers = list.ToArray();
			for (int j = 0; j < NetworkServer.connections.Count; j++)
			{
				NetworkConnection networkConnection2 = NetworkServer.connections[j];
				if (networkConnection2 != null)
				{
					peerListMessage.oldServerConnectionId = networkConnection2.connectionId;
					networkConnection2.Send(11, peerListMessage);
				}
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000E38C File Offset: 0x0000C58C
		private void OnPeerClientAuthority(NetworkMessage netMsg)
		{
			PeerAuthorityMessage peerAuthorityMessage = netMsg.ReadMessage<PeerAuthorityMessage>();
			if (LogFilter.logDebug)
			{
				Debug.Log("OnPeerClientAuthority for netId:" + peerAuthorityMessage.netId);
			}
			if (this.m_Peers == null)
			{
				return;
			}
			foreach (PeerInfoMessage peerInfoMessage in this.m_Peers)
			{
				if (peerInfoMessage.connectionId == peerAuthorityMessage.connectionId)
				{
					if (peerInfoMessage.playerIds == null)
					{
						peerInfoMessage.playerIds = new PeerInfoPlayer[0];
					}
					if (peerAuthorityMessage.authorityState)
					{
						foreach (PeerInfoPlayer peerInfoPlayer in peerInfoMessage.playerIds)
						{
							if (peerInfoPlayer.netId == peerAuthorityMessage.netId)
							{
								return;
							}
						}
						PeerInfoPlayer item = default(PeerInfoPlayer);
						item.netId = peerAuthorityMessage.netId;
						item.playerControllerId = -1;
						peerInfoMessage.playerIds = new List<PeerInfoPlayer>(peerInfoMessage.playerIds)
						{
							item
						}.ToArray();
					}
					else
					{
						for (int k = 0; k < peerInfoMessage.playerIds.Length; k++)
						{
							if (peerInfoMessage.playerIds[k].netId == peerAuthorityMessage.netId)
							{
								List<PeerInfoPlayer> list = new List<PeerInfoPlayer>(peerInfoMessage.playerIds);
								list.RemoveAt(k);
								peerInfoMessage.playerIds = list.ToArray();
								break;
							}
						}
					}
				}
			}
			GameObject go = ClientScene.FindLocalObject(peerAuthorityMessage.netId);
			this.OnAuthorityUpdated(go, peerAuthorityMessage.connectionId, peerAuthorityMessage.authorityState);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000E538 File Offset: 0x0000C738
		private void OnPeerInfo(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("OnPeerInfo");
			}
			netMsg.ReadMessage<PeerListMessage>(this.m_PeerListMessage);
			this.m_Peers = this.m_PeerListMessage.peers;
			this.m_OldServerConnectionId = this.m_PeerListMessage.oldServerConnectionId;
			for (int i = 0; i < this.m_Peers.Length; i++)
			{
				if (LogFilter.logDebug)
				{
					Debug.Log(string.Concat(new object[]
					{
						"peer conn ",
						this.m_Peers[i].connectionId,
						" your conn ",
						this.m_PeerListMessage.oldServerConnectionId
					}));
				}
				if (this.m_Peers[i].connectionId == this.m_PeerListMessage.oldServerConnectionId)
				{
					this.m_Peers[i].isYou = true;
					break;
				}
			}
			this.OnPeersUpdated(this.m_PeerListMessage);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000E630 File Offset: 0x0000C830
		private void OnServerReconnectPlayerMessage(NetworkMessage netMsg)
		{
			ReconnectMessage reconnectMessage = netMsg.ReadMessage<ReconnectMessage>();
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"OnReconnectMessage: connId=",
					reconnectMessage.oldConnectionId,
					" playerControllerId:",
					reconnectMessage.playerControllerId,
					" netId:",
					reconnectMessage.netId
				}));
			}
			GameObject gameObject = this.FindPendingPlayer(reconnectMessage.oldConnectionId, reconnectMessage.netId, reconnectMessage.playerControllerId);
			if (gameObject == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"OnReconnectMessage connId=",
						reconnectMessage.oldConnectionId,
						" player null for netId:",
						reconnectMessage.netId,
						" msg.playerControllerId:",
						reconnectMessage.playerControllerId
					}));
				}
				return;
			}
			if (gameObject.activeSelf)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("OnReconnectMessage connId=" + reconnectMessage.oldConnectionId + " player already active?");
				}
				return;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log("OnReconnectMessage: player=" + gameObject);
			}
			NetworkReader networkReader = null;
			if (reconnectMessage.msgSize != 0)
			{
				networkReader = new NetworkReader(reconnectMessage.msgData);
			}
			if (reconnectMessage.playerControllerId != -1)
			{
				if (networkReader == null)
				{
					this.OnServerReconnectPlayer(netMsg.conn, gameObject, reconnectMessage.oldConnectionId, reconnectMessage.playerControllerId);
				}
				else
				{
					this.OnServerReconnectPlayer(netMsg.conn, gameObject, reconnectMessage.oldConnectionId, reconnectMessage.playerControllerId, networkReader);
				}
			}
			else
			{
				this.OnServerReconnectObject(netMsg.conn, gameObject, reconnectMessage.oldConnectionId);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000E7EC File Offset: 0x0000C9EC
		public bool ReconnectObjectForConnection(NetworkConnection newConnection, GameObject oldObject, int oldConnectionId)
		{
			if (!NetworkServer.active)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ReconnectObjectForConnection must have active server");
				}
				return false;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"ReconnectObjectForConnection: oldConnId=",
					oldConnectionId,
					" obj=",
					oldObject,
					" conn:",
					newConnection
				}));
			}
			if (!this.m_PendingPlayers.ContainsKey(oldConnectionId))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ReconnectObjectForConnection oldConnId=" + oldConnectionId + " not found.");
				}
				return false;
			}
			oldObject.SetActive(true);
			oldObject.GetComponent<NetworkIdentity>().SetNetworkInstanceId(new NetworkInstanceId(0U));
			if (!NetworkServer.SpawnWithClientAuthority(oldObject, newConnection))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ReconnectObjectForConnection oldConnId=" + oldConnectionId + " SpawnWithClientAuthority failed.");
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
		public bool ReconnectPlayerForConnection(NetworkConnection newConnection, GameObject oldPlayer, int oldConnectionId, short playerControllerId)
		{
			if (!NetworkServer.active)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ReconnectPlayerForConnection must have active server");
				}
				return false;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"ReconnectPlayerForConnection: oldConnId=",
					oldConnectionId,
					" player=",
					oldPlayer,
					" conn:",
					newConnection
				}));
			}
			if (!this.m_PendingPlayers.ContainsKey(oldConnectionId))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ReconnectPlayerForConnection oldConnId=" + oldConnectionId + " not found.");
				}
				return false;
			}
			oldPlayer.SetActive(true);
			NetworkServer.Spawn(oldPlayer);
			if (!NetworkServer.AddPlayerForConnection(newConnection, oldPlayer, playerControllerId))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ReconnectPlayerForConnection oldConnId=" + oldConnectionId + " AddPlayerForConnection failed.");
				}
				return false;
			}
			if (NetworkServer.localClientActive)
			{
				this.SendPeerInfo();
			}
			return true;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000E9DC File Offset: 0x0000CBDC
		public bool LostHostOnClient(NetworkConnection conn)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkMigrationManager client OnDisconnectedFromHost");
			}
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("LostHostOnClient: Host migration not supported on WebGL");
				}
				return false;
			}
			if (this.m_Client == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkMigrationManager LostHostOnHost client was never initialized.");
				}
				return false;
			}
			if (!this.m_HostMigration)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkMigrationManager LostHostOnHost migration not enabled.");
				}
				return false;
			}
			this.m_DisconnectedFromHost = true;
			this.DisablePlayerObjects();
			byte b;
			NetworkTransport.Disconnect(this.m_Client.hostId, this.m_Client.connection.connectionId, out b);
			if (this.m_OldServerConnectionId != -1)
			{
				NetworkMigrationManager.SceneChangeOption sceneChangeOption;
				this.OnClientDisconnectedFromHost(conn, out sceneChangeOption);
				return sceneChangeOption == NetworkMigrationManager.SceneChangeOption.StayInOnlineScene;
			}
			return false;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000EAAC File Offset: 0x0000CCAC
		public void LostHostOnHost()
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkMigrationManager LostHostOnHost");
			}
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("LostHostOnHost: Host migration not supported on WebGL");
				}
				return;
			}
			this.OnServerHostShutdown();
			if (this.m_Peers == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkMigrationManager LostHostOnHost no peers");
				}
				return;
			}
			if (this.m_Peers.Length != 1)
			{
				this.m_HostWasShutdown = true;
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000EB2C File Offset: 0x0000CD2C
		public bool BecomeNewHost(int port)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkMigrationManager BecomeNewHost " + this.m_MatchInfo);
			}
			NetworkServer.RegisterHandler(47, new NetworkMessageDelegate(this.OnServerReconnectPlayerMessage));
			NetworkClient networkClient = NetworkServer.BecomeHost(this.m_Client, port, this.m_MatchInfo, this.oldServerConnectionId, this.peers);
			if (networkClient != null)
			{
				if (NetworkManager.singleton != null)
				{
					NetworkManager.singleton.RegisterServerMessages();
					NetworkManager.singleton.UseExternalClient(networkClient);
				}
				else
				{
					Debug.LogWarning("MigrationManager BecomeNewHost - No NetworkManager.");
				}
				networkClient.RegisterHandlerSafe(11, new NetworkMessageDelegate(this.OnPeerInfo));
				this.RemovePendingPlayer(this.m_OldServerConnectionId);
				this.Reset(-1);
				this.SendPeerInfo();
				return true;
			}
			if (LogFilter.logError)
			{
				Debug.LogError("NetworkServer.BecomeHost failed");
			}
			return false;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000EC08 File Offset: 0x0000CE08
		protected virtual void OnClientDisconnectedFromHost(NetworkConnection conn, out NetworkMigrationManager.SceneChangeOption sceneChange)
		{
			sceneChange = NetworkMigrationManager.SceneChangeOption.StayInOnlineScene;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000EC10 File Offset: 0x0000CE10
		protected virtual void OnServerHostShutdown()
		{
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000EC14 File Offset: 0x0000CE14
		protected virtual void OnServerReconnectPlayer(NetworkConnection newConnection, GameObject oldPlayer, int oldConnectionId, short playerControllerId)
		{
			this.ReconnectPlayerForConnection(newConnection, oldPlayer, oldConnectionId, playerControllerId);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000EC24 File Offset: 0x0000CE24
		protected virtual void OnServerReconnectPlayer(NetworkConnection newConnection, GameObject oldPlayer, int oldConnectionId, short playerControllerId, NetworkReader extraMessageReader)
		{
			this.ReconnectPlayerForConnection(newConnection, oldPlayer, oldConnectionId, playerControllerId);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000EC34 File Offset: 0x0000CE34
		protected virtual void OnServerReconnectObject(NetworkConnection newConnection, GameObject oldObject, int oldConnectionId)
		{
			this.ReconnectObjectForConnection(newConnection, oldObject, oldConnectionId);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000EC40 File Offset: 0x0000CE40
		protected virtual void OnPeersUpdated(PeerListMessage peers)
		{
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkMigrationManager NumPeers " + peers.peers.Length);
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000EC68 File Offset: 0x0000CE68
		protected virtual void OnAuthorityUpdated(GameObject go, int connectionId, bool authorityState)
		{
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"NetworkMigrationManager OnAuthorityUpdated for ",
					go,
					" conn:",
					connectionId,
					" state:",
					authorityState
				}));
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000ECC0 File Offset: 0x0000CEC0
		public virtual bool FindNewHost(out PeerInfoMessage newHostInfo, out bool youAreNewHost)
		{
			if (this.m_Peers == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkMigrationManager FindLowestHost no peers");
				}
				newHostInfo = null;
				youAreNewHost = false;
				return false;
			}
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkMigrationManager FindLowestHost");
			}
			newHostInfo = new PeerInfoMessage();
			newHostInfo.connectionId = 50000;
			newHostInfo.address = string.Empty;
			newHostInfo.port = 0;
			int num = -1;
			youAreNewHost = false;
			if (this.m_Peers == null)
			{
				return false;
			}
			foreach (PeerInfoMessage peerInfoMessage in this.m_Peers)
			{
				if (peerInfoMessage.connectionId != 0)
				{
					if (!peerInfoMessage.isHost)
					{
						if (peerInfoMessage.isYou)
						{
							num = peerInfoMessage.connectionId;
						}
						if (peerInfoMessage.connectionId < newHostInfo.connectionId)
						{
							newHostInfo = peerInfoMessage;
						}
					}
				}
			}
			if (newHostInfo.connectionId == 50000)
			{
				return false;
			}
			if (newHostInfo.connectionId == num)
			{
				youAreNewHost = true;
			}
			if (LogFilter.logDev)
			{
				Debug.Log("FindNewHost new host is " + newHostInfo.address);
			}
			return true;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000EDF0 File Offset: 0x0000CFF0
		private void OnGUIHost()
		{
			int num = this.m_OffsetY;
			GUI.Label(new Rect((float)this.m_OffsetX, (float)num, 200f, 40f), "Host Was Shutdown ID(" + this.m_OldServerConnectionId + ")");
			num += 25;
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				GUI.Label(new Rect((float)this.m_OffsetX, (float)num, 200f, 40f), "Host Migration not supported for WebGL");
				return;
			}
			if (this.m_WaitingReconnectToNewHost)
			{
				if (GUI.Button(new Rect((float)this.m_OffsetX, (float)num, 200f, 20f), "Reconnect as Client"))
				{
					this.Reset(0);
					if (NetworkManager.singleton != null)
					{
						NetworkManager.singleton.networkAddress = GUI.TextField(new Rect((float)(this.m_OffsetX + 100), (float)num, 95f, 20f), NetworkManager.singleton.networkAddress);
						NetworkManager.singleton.StartClient();
					}
					else
					{
						Debug.LogWarning("MigrationManager Old Host Reconnect - No NetworkManager.");
					}
				}
				num += 25;
			}
			else
			{
				bool flag;
				if (GUI.Button(new Rect((float)this.m_OffsetX, (float)num, 200f, 20f), "Pick New Host") && this.FindNewHost(out this.m_NewHostInfo, out flag))
				{
					this.m_NewHostAddress = this.m_NewHostInfo.address;
					if (flag)
					{
						Debug.LogWarning("MigrationManager FindNewHost - new host is self?");
					}
					else
					{
						this.m_WaitingReconnectToNewHost = true;
					}
				}
				num += 25;
			}
			if (GUI.Button(new Rect((float)this.m_OffsetX, (float)num, 200f, 20f), "Leave Game"))
			{
				if (NetworkManager.singleton != null)
				{
					NetworkManager.singleton.SetupMigrationManager(null);
					NetworkManager.singleton.StopHost();
				}
				else
				{
					Debug.LogWarning("MigrationManager Old Host LeaveGame - No NetworkManager.");
				}
				this.Reset(-1);
			}
			num += 25;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
		private void OnGUIClient()
		{
			int num = this.m_OffsetY;
			GUI.Label(new Rect((float)this.m_OffsetX, (float)num, 200f, 40f), "Lost Connection To Host ID(" + this.m_OldServerConnectionId + ")");
			num += 25;
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				GUI.Label(new Rect((float)this.m_OffsetX, (float)num, 200f, 40f), "Host Migration not supported for WebGL");
				return;
			}
			if (this.m_WaitingToBecomeNewHost)
			{
				GUI.Label(new Rect((float)this.m_OffsetX, (float)num, 200f, 40f), "You are the new host");
				num += 25;
				if (GUI.Button(new Rect((float)this.m_OffsetX, (float)num, 200f, 20f), "Start As Host"))
				{
					if (NetworkManager.singleton != null)
					{
						this.BecomeNewHost(NetworkManager.singleton.networkPort);
					}
					else
					{
						Debug.LogWarning("MigrationManager Client BecomeNewHost - No NetworkManager.");
					}
				}
				num += 25;
			}
			else if (this.m_WaitingReconnectToNewHost)
			{
				GUI.Label(new Rect((float)this.m_OffsetX, (float)num, 200f, 40f), "New host is " + this.m_NewHostAddress);
				num += 25;
				if (GUI.Button(new Rect((float)this.m_OffsetX, (float)num, 200f, 20f), "Reconnect To New Host"))
				{
					this.Reset(this.m_OldServerConnectionId);
					if (NetworkManager.singleton != null)
					{
						NetworkManager.singleton.networkAddress = this.m_NewHostAddress;
						NetworkManager.singleton.client.ReconnectToNewHost(this.m_NewHostAddress, NetworkManager.singleton.networkPort);
					}
					else
					{
						Debug.LogWarning("MigrationManager Client reconnect - No NetworkManager.");
					}
				}
				num += 25;
			}
			else
			{
				bool flag;
				if (GUI.Button(new Rect((float)this.m_OffsetX, (float)num, 200f, 20f), "Pick New Host") && this.FindNewHost(out this.m_NewHostInfo, out flag))
				{
					this.m_NewHostAddress = this.m_NewHostInfo.address;
					if (flag)
					{
						this.m_WaitingToBecomeNewHost = true;
					}
					else
					{
						this.m_WaitingReconnectToNewHost = true;
					}
				}
				num += 25;
			}
			if (GUI.Button(new Rect((float)this.m_OffsetX, (float)num, 200f, 20f), "Leave Game"))
			{
				if (NetworkManager.singleton != null)
				{
					NetworkManager.singleton.SetupMigrationManager(null);
					NetworkManager.singleton.StopHost();
				}
				else
				{
					Debug.LogWarning("MigrationManager Client LeaveGame - No NetworkManager.");
				}
				this.Reset(-1);
			}
			num += 25;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000F290 File Offset: 0x0000D490
		private void OnGUI()
		{
			if (!this.m_ShowGUI)
			{
				return;
			}
			if (this.m_HostWasShutdown)
			{
				this.OnGUIHost();
				return;
			}
			if (!this.m_DisconnectedFromHost)
			{
				return;
			}
			this.OnGUIClient();
		}

		// Token: 0x0400014E RID: 334
		[SerializeField]
		private bool m_HostMigration = true;

		// Token: 0x0400014F RID: 335
		[SerializeField]
		private bool m_ShowGUI = true;

		// Token: 0x04000150 RID: 336
		[SerializeField]
		private int m_OffsetX = 10;

		// Token: 0x04000151 RID: 337
		[SerializeField]
		private int m_OffsetY = 300;

		// Token: 0x04000152 RID: 338
		private NetworkClient m_Client;

		// Token: 0x04000153 RID: 339
		private bool m_WaitingToBecomeNewHost;

		// Token: 0x04000154 RID: 340
		private bool m_WaitingReconnectToNewHost;

		// Token: 0x04000155 RID: 341
		private bool m_DisconnectedFromHost;

		// Token: 0x04000156 RID: 342
		private bool m_HostWasShutdown;

		// Token: 0x04000157 RID: 343
		private MatchInfo m_MatchInfo;

		// Token: 0x04000158 RID: 344
		private int m_OldServerConnectionId = -1;

		// Token: 0x04000159 RID: 345
		private string m_NewHostAddress;

		// Token: 0x0400015A RID: 346
		private PeerInfoMessage m_NewHostInfo = new PeerInfoMessage();

		// Token: 0x0400015B RID: 347
		private PeerListMessage m_PeerListMessage = new PeerListMessage();

		// Token: 0x0400015C RID: 348
		private PeerInfoMessage[] m_Peers;

		// Token: 0x0400015D RID: 349
		private Dictionary<int, NetworkMigrationManager.ConnectionPendingPlayers> m_PendingPlayers = new Dictionary<int, NetworkMigrationManager.ConnectionPendingPlayers>();

		// Token: 0x02000029 RID: 41
		public struct ConnectionPendingPlayers
		{
			// Token: 0x0400015E RID: 350
			public List<NetworkMigrationManager.PendingPlayerInfo> players;
		}

		// Token: 0x0200002A RID: 42
		public struct PendingPlayerInfo
		{
			// Token: 0x0400015F RID: 351
			public NetworkInstanceId netId;

			// Token: 0x04000160 RID: 352
			public short playerControllerId;

			// Token: 0x04000161 RID: 353
			public GameObject obj;
		}

		// Token: 0x0200002B RID: 43
		public enum SceneChangeOption
		{
			// Token: 0x04000163 RID: 355
			StayInOnlineScene,
			// Token: 0x04000164 RID: 356
			SwitchToOfflineScene
		}
	}
}
