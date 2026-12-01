using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Networking.Match;
using UnityEngine.Networking.NetworkSystem;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking
{
	// Token: 0x02000031 RID: 49
	public sealed class NetworkServer
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0000FEB8 File Offset: 0x0000E0B8
		private NetworkServer()
		{
			NetworkTransport.Init();
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkServer Created version " + Version.Current);
			}
			this.m_RemoveList = new HashSet<NetworkInstanceId>();
			this.m_ExternalConnections = new HashSet<int>();
			this.m_NetworkScene = new NetworkScene();
			this.m_SimpleServerSimple = new NetworkServer.ServerSimpleWrapper(this);
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000FF4C File Offset: 0x0000E14C
		public static List<NetworkConnection> localConnections
		{
			get
			{
				return NetworkServer.instance.m_LocalConnectionsFakeList;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000FF58 File Offset: 0x0000E158
		public static int listenPort
		{
			get
			{
				return NetworkServer.instance.m_SimpleServerSimple.listenPort;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000FF6C File Offset: 0x0000E16C
		public static int serverHostId
		{
			get
			{
				return NetworkServer.instance.m_SimpleServerSimple.serverHostId;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000FF80 File Offset: 0x0000E180
		public static ReadOnlyCollection<NetworkConnection> connections
		{
			get
			{
				return NetworkServer.instance.m_SimpleServerSimple.connections;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000FF94 File Offset: 0x0000E194
		public static Dictionary<short, NetworkMessageDelegate> handlers
		{
			get
			{
				return NetworkServer.instance.m_SimpleServerSimple.handlers;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000FFA8 File Offset: 0x0000E1A8
		public static HostTopology hostTopology
		{
			get
			{
				return NetworkServer.instance.m_SimpleServerSimple.hostTopology;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000FFBC File Offset: 0x0000E1BC
		public static Dictionary<NetworkInstanceId, NetworkIdentity> objects
		{
			get
			{
				return NetworkServer.instance.m_NetworkScene.localObjects;
			}
		}

		// Token: 0x17000086 RID: 134
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000FFD0 File Offset: 0x0000E1D0
		public static bool useWebSockets
		{
			set
			{
				NetworkServer.instance.m_SimpleServerSimple.useWebSockets = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000FFE4 File Offset: 0x0000E1E4
		internal static NetworkServer instance
		{
			get
			{
				if (NetworkServer.s_Instance == null)
				{
					object obj = NetworkServer.s_Sync;
					lock (obj)
					{
						if (NetworkServer.s_Instance == null)
						{
							NetworkServer.s_Instance = new NetworkServer();
						}
					}
				}
				return NetworkServer.s_Instance;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00010044 File Offset: 0x0000E244
		public static bool active
		{
			get
			{
				return NetworkServer.s_Active;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0001004C File Offset: 0x0000E24C
		public static bool localClientActive
		{
			get
			{
				return NetworkServer.instance.m_LocalClientActive;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00010058 File Offset: 0x0000E258
		public static int numChannels
		{
			get
			{
				return NetworkServer.instance.m_SimpleServerSimple.hostTopology.DefaultConfig.ChannelCount;
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00010074 File Offset: 0x0000E274
		public static bool Configure(ConnectionConfig config, int maxConnections)
		{
			return NetworkServer.instance.m_SimpleServerSimple.Configure(config, maxConnections);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00010088 File Offset: 0x0000E288
		public static bool Configure(HostTopology topology)
		{
			return NetworkServer.instance.m_SimpleServerSimple.Configure(topology);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0001009C File Offset: 0x0000E29C
		public static void Shutdown()
		{
			if (NetworkServer.s_Instance != null)
			{
				NetworkServer.s_Instance.InternalDisconnectAll();
				if (!NetworkServer.m_DontListen)
				{
					NetworkServer.s_Instance.m_SimpleServerSimple.Stop();
				}
				NetworkServer.s_Instance = null;
			}
			NetworkServer.m_DontListen = false;
			NetworkServer.s_Active = false;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000100F8 File Offset: 0x0000E2F8
		public static bool Listen(MatchInfo matchInfo, int listenPort)
		{
			if (!matchInfo.usingRelay)
			{
				return NetworkServer.instance.InternalListen(null, listenPort);
			}
			NetworkServer.instance.InternalListenRelay(matchInfo.address, matchInfo.port, matchInfo.networkId, Utility.GetSourceID(), matchInfo.nodeId);
			return true;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00010148 File Offset: 0x0000E348
		internal void RegisterMessageHandlers()
		{
			this.m_SimpleServerSimple.RegisterHandlerSafe(35, new NetworkMessageDelegate(NetworkServer.OnClientReadyMessage));
			this.m_SimpleServerSimple.RegisterHandlerSafe(5, new NetworkMessageDelegate(NetworkServer.OnCommandMessage));
			this.m_SimpleServerSimple.RegisterHandlerSafe(6, new NetworkMessageDelegate(NetworkTransform.HandleTransform));
			this.m_SimpleServerSimple.RegisterHandlerSafe(16, new NetworkMessageDelegate(NetworkTransformChild.HandleChildTransform));
			this.m_SimpleServerSimple.RegisterHandlerSafe(38, new NetworkMessageDelegate(NetworkServer.OnRemovePlayerMessage));
			this.m_SimpleServerSimple.RegisterHandlerSafe(40, new NetworkMessageDelegate(NetworkAnimator.OnAnimationServerMessage));
			this.m_SimpleServerSimple.RegisterHandlerSafe(41, new NetworkMessageDelegate(NetworkAnimator.OnAnimationParametersServerMessage));
			this.m_SimpleServerSimple.RegisterHandlerSafe(42, new NetworkMessageDelegate(NetworkAnimator.OnAnimationTriggerServerMessage));
			NetworkServer.maxPacketSize = NetworkServer.hostTopology.DefaultConfig.PacketSize;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00010230 File Offset: 0x0000E430
		public static void ListenRelay(string relayIp, int relayPort, NetworkID netGuid, SourceID sourceId, NodeID nodeId)
		{
			NetworkServer.instance.InternalListenRelay(relayIp, relayPort, netGuid, sourceId, nodeId);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00010244 File Offset: 0x0000E444
		private void InternalListenRelay(string relayIp, int relayPort, NetworkID netGuid, SourceID sourceId, NodeID nodeId)
		{
			this.m_SimpleServerSimple.ListenRelay(relayIp, relayPort, netGuid, sourceId, nodeId);
			NetworkServer.s_Active = true;
			this.RegisterMessageHandlers();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00010264 File Offset: 0x0000E464
		public static bool Listen(int serverPort)
		{
			return NetworkServer.instance.InternalListen(null, serverPort);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00010274 File Offset: 0x0000E474
		public static bool Listen(string ipAddress, int serverPort)
		{
			return NetworkServer.instance.InternalListen(ipAddress, serverPort);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00010284 File Offset: 0x0000E484
		internal bool InternalListen(string ipAddress, int serverPort)
		{
			if (NetworkServer.m_DontListen)
			{
				this.m_SimpleServerSimple.Initialize();
			}
			else if (!this.m_SimpleServerSimple.Listen(ipAddress, serverPort))
			{
				return false;
			}
			NetworkServer.maxPacketSize = NetworkServer.hostTopology.DefaultConfig.PacketSize;
			NetworkServer.s_Active = true;
			this.RegisterMessageHandlers();
			return true;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000102E0 File Offset: 0x0000E4E0
		public static NetworkClient BecomeHost(NetworkClient oldClient, int port, MatchInfo matchInfo, int oldConnectionId, PeerInfoMessage[] peers)
		{
			return NetworkServer.instance.BecomeHostInternal(oldClient, port, matchInfo, oldConnectionId, peers);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000102F4 File Offset: 0x0000E4F4
		internal NetworkClient BecomeHostInternal(NetworkClient oldClient, int port, MatchInfo matchInfo, int oldConnectionId, PeerInfoMessage[] peers)
		{
			if (NetworkServer.s_Active)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("BecomeHost already a server.");
				}
				return null;
			}
			if (!NetworkClient.active)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("BecomeHost NetworkClient not active.");
				}
				return null;
			}
			NetworkServer.Configure(NetworkServer.hostTopology);
			if (matchInfo == null)
			{
				if (LogFilter.logDev)
				{
					Debug.Log("BecomeHost Listen on " + port);
				}
				if (!NetworkServer.Listen(port))
				{
					if (LogFilter.logError)
					{
						Debug.LogError("BecomeHost bind failed.");
					}
					return null;
				}
			}
			else
			{
				if (LogFilter.logDev)
				{
					Debug.Log("BecomeHost match:" + matchInfo.networkId);
				}
				NetworkServer.ListenRelay(matchInfo.address, matchInfo.port, matchInfo.networkId, Utility.GetSourceID(), matchInfo.nodeId);
			}
			foreach (NetworkIdentity networkIdentity in ClientScene.objects.Values)
			{
				if (!(networkIdentity == null) && !(networkIdentity.gameObject == null))
				{
					NetworkIdentity.AddNetworkId(networkIdentity.netId.Value);
					this.m_NetworkScene.SetLocalObject(networkIdentity.netId, networkIdentity.gameObject, false, false);
					networkIdentity.OnStartServer(true);
				}
			}
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkServer BecomeHost done. oldConnectionId:" + oldConnectionId);
			}
			this.RegisterMessageHandlers();
			if (!NetworkClient.RemoveClient(oldClient) && LogFilter.logError)
			{
				Debug.LogError("BecomeHost failed to remove client");
			}
			if (LogFilter.logDev)
			{
				Debug.Log("BecomeHost localClient ready");
			}
			NetworkClient networkClient = ClientScene.ReconnectLocalServer();
			ClientScene.Ready(networkClient.connection);
			ClientScene.SetReconnectId(oldConnectionId, peers);
			ClientScene.AddPlayer(ClientScene.readyConnection, 0);
			return networkClient;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00010500 File Offset: 0x0000E700
		internal int AddLocalClient(LocalClient localClient)
		{
			if (this.m_LocalConnectionsFakeList.Count != 0)
			{
				Debug.LogError("Local Connection already exists");
				return -1;
			}
			this.m_LocalConnection = new ULocalConnectionToClient(localClient);
			this.m_LocalConnection.connectionId = 0;
			this.m_SimpleServerSimple.SetConnectionAtIndex(this.m_LocalConnection);
			this.m_LocalConnectionsFakeList.Add(this.m_LocalConnection);
			this.m_LocalConnection.InvokeHandlerNoData(32);
			return 0;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00010574 File Offset: 0x0000E774
		internal void RemoveLocalClient(NetworkConnection localClientConnection)
		{
			for (int i = 0; i < this.m_LocalConnectionsFakeList.Count; i++)
			{
				if (this.m_LocalConnectionsFakeList[i].connectionId == localClientConnection.connectionId)
				{
					this.m_LocalConnectionsFakeList.RemoveAt(i);
					break;
				}
			}
			if (this.m_LocalConnection != null)
			{
				this.m_LocalConnection.Disconnect();
				this.m_LocalConnection.Dispose();
				this.m_LocalConnection = null;
			}
			this.m_LocalClientActive = false;
			this.m_SimpleServerSimple.RemoveConnectionAtIndex(0);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00010608 File Offset: 0x0000E808
		internal void SetLocalObjectOnServer(NetworkInstanceId netId, GameObject obj)
		{
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"SetLocalObjectOnServer ",
					netId,
					" ",
					obj
				}));
			}
			this.m_NetworkScene.SetLocalObject(netId, obj, false, true);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0001065C File Offset: 0x0000E85C
		internal void ActivateLocalClientScene()
		{
			if (this.m_LocalClientActive)
			{
				return;
			}
			this.m_LocalClientActive = true;
			foreach (NetworkIdentity networkIdentity in NetworkServer.objects.Values)
			{
				if (!networkIdentity.isClient)
				{
					if (LogFilter.logDev)
					{
						Debug.Log(string.Concat(new object[]
						{
							"ActivateClientScene ",
							networkIdentity.netId,
							" ",
							networkIdentity.gameObject
						}));
					}
					ClientScene.SetLocalObject(networkIdentity.netId, networkIdentity.gameObject);
					networkIdentity.OnStartClient();
				}
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0001072C File Offset: 0x0000E92C
		public static bool SendToAll(short msgType, MessageBase msg)
		{
			if (LogFilter.logDev)
			{
				Debug.Log("Server.SendToAll msgType:" + msgType);
			}
			bool flag = true;
			for (int i = 0; i < NetworkServer.connections.Count; i++)
			{
				NetworkConnection networkConnection = NetworkServer.connections[i];
				if (networkConnection != null)
				{
					flag &= networkConnection.Send(msgType, msg);
				}
			}
			return flag;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00010794 File Offset: 0x0000E994
		private static bool SendToObservers(GameObject contextObj, short msgType, MessageBase msg)
		{
			if (LogFilter.logDev)
			{
				Debug.Log("Server.SendToObservers id:" + msgType);
			}
			bool flag = true;
			NetworkIdentity component = contextObj.GetComponent<NetworkIdentity>();
			if (component == null || component.observers == null)
			{
				return false;
			}
			int count = component.observers.Count;
			for (int i = 0; i < count; i++)
			{
				NetworkConnection networkConnection = component.observers[i];
				flag &= networkConnection.Send(msgType, msg);
			}
			return flag;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0001081C File Offset: 0x0000EA1C
		public static bool SendToReady(GameObject contextObj, short msgType, MessageBase msg)
		{
			if (LogFilter.logDev)
			{
				Debug.Log("Server.SendToReady id:" + msgType);
			}
			if (contextObj == null)
			{
				for (int i = 0; i < NetworkServer.connections.Count; i++)
				{
					NetworkConnection networkConnection = NetworkServer.connections[i];
					if (networkConnection != null && networkConnection.isReady)
					{
						networkConnection.Send(msgType, msg);
					}
				}
				return true;
			}
			bool flag = true;
			NetworkIdentity component = contextObj.GetComponent<NetworkIdentity>();
			if (component == null || component.observers == null)
			{
				return false;
			}
			int count = component.observers.Count;
			for (int j = 0; j < count; j++)
			{
				NetworkConnection networkConnection2 = component.observers[j];
				if (networkConnection2.isReady)
				{
					flag &= networkConnection2.Send(msgType, msg);
				}
			}
			return flag;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0001090C File Offset: 0x0000EB0C
		public static void SendWriterToReady(GameObject contextObj, NetworkWriter writer, int channelId)
		{
			if (writer.AsArraySegment().Count > 32767)
			{
				throw new UnityException("NetworkWriter used buffer is too big!");
			}
			NetworkServer.SendBytesToReady(contextObj, writer.AsArraySegment().Array, writer.AsArraySegment().Count, channelId);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00010960 File Offset: 0x0000EB60
		public static void SendBytesToReady(GameObject contextObj, byte[] buffer, int numBytes, int channelId)
		{
			if (contextObj == null)
			{
				bool flag = true;
				for (int i = 0; i < NetworkServer.connections.Count; i++)
				{
					NetworkConnection networkConnection = NetworkServer.connections[i];
					if (networkConnection != null && networkConnection.isReady && !networkConnection.SendBytes(buffer, numBytes, channelId))
					{
						flag = false;
					}
				}
				if (!flag && LogFilter.logWarn)
				{
					Debug.LogWarning("SendBytesToReady failed");
				}
				return;
			}
			NetworkIdentity component = contextObj.GetComponent<NetworkIdentity>();
			try
			{
				bool flag2 = true;
				int count = component.observers.Count;
				for (int j = 0; j < count; j++)
				{
					NetworkConnection networkConnection2 = component.observers[j];
					if (networkConnection2.isReady)
					{
						if (!networkConnection2.SendBytes(buffer, numBytes, channelId))
						{
							flag2 = false;
						}
					}
				}
				if (!flag2 && LogFilter.logWarn)
				{
					Debug.LogWarning("SendBytesToReady failed for " + contextObj);
				}
			}
			catch (NullReferenceException)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("SendBytesToReady object " + contextObj + " has not been spawned");
				}
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00010A9C File Offset: 0x0000EC9C
		internal void InternalDisconnectAll()
		{
			this.m_SimpleServerSimple.DisconnectAllConnections();
			if (this.m_LocalConnection != null)
			{
				this.m_LocalConnection.Disconnect();
				this.m_LocalConnection.Dispose();
				this.m_LocalConnection = null;
			}
			NetworkServer.s_Active = false;
			this.m_LocalClientActive = false;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00010AEC File Offset: 0x0000ECEC
		internal static void Update()
		{
			if (NetworkServer.s_Instance != null)
			{
				NetworkServer.s_Instance.InternalUpdate();
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00010B08 File Offset: 0x0000ED08
		private void UpdateServerObjects()
		{
			foreach (NetworkIdentity networkIdentity in NetworkServer.objects.Values)
			{
				try
				{
					networkIdentity.UNetUpdate();
				}
				catch (NullReferenceException)
				{
				}
				catch (MissingReferenceException)
				{
				}
			}
			if (this.m_RemoveListCount++ % 100 == 0)
			{
				this.CheckForNullObjects();
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00010BB0 File Offset: 0x0000EDB0
		private void CheckForNullObjects()
		{
			foreach (NetworkInstanceId networkInstanceId in NetworkServer.objects.Keys)
			{
				NetworkIdentity networkIdentity = NetworkServer.objects[networkInstanceId];
				if (networkIdentity == null || networkIdentity.gameObject == null)
				{
					this.m_RemoveList.Add(networkInstanceId);
				}
			}
			if (this.m_RemoveList.Count > 0)
			{
				foreach (NetworkInstanceId key in this.m_RemoveList)
				{
					NetworkServer.objects.Remove(key);
				}
				this.m_RemoveList.Clear();
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00010CAC File Offset: 0x0000EEAC
		internal void InternalUpdate()
		{
			this.m_SimpleServerSimple.Update();
			if (NetworkServer.m_DontListen)
			{
				this.m_SimpleServerSimple.UpdateConnections();
			}
			this.UpdateServerObjects();
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00010CD4 File Offset: 0x0000EED4
		private void OnConnected(NetworkConnection conn)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("Server accepted client:" + conn.connectionId);
			}
			conn.SetMaxDelay(this.m_MaxDelay);
			conn.InvokeHandlerNoData(32);
			NetworkServer.SendCrc(conn);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00010D20 File Offset: 0x0000EF20
		private void OnDisconnected(NetworkConnection conn)
		{
			conn.InvokeHandlerNoData(33);
			for (int i = 0; i < conn.playerControllers.Count; i++)
			{
				if (conn.playerControllers[i].gameObject != null && LogFilter.logWarn)
				{
					Debug.LogWarning("Player not destroyed when connection disconnected.");
				}
			}
			if (LogFilter.logDebug)
			{
				Debug.Log("Server lost client:" + conn.connectionId);
			}
			conn.RemoveObservers();
			conn.Dispose();
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00010DB4 File Offset: 0x0000EFB4
		private void OnData(NetworkConnection conn, int receivedSize, int channelId)
		{
			conn.TransportRecieve(this.m_SimpleServerSimple.messageBuffer, receivedSize, channelId);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00010DCC File Offset: 0x0000EFCC
		private void GenerateConnectError(int error)
		{
			if (LogFilter.logError)
			{
				Debug.LogError("UNet Server Connect Error: " + error);
			}
			this.GenerateError(null, error);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		private void GenerateDataError(NetworkConnection conn, int error)
		{
			if (LogFilter.logError)
			{
				Debug.LogError("UNet Server Data Error: " + (NetworkError)error);
			}
			this.GenerateError(conn, error);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00010E30 File Offset: 0x0000F030
		private void GenerateError(NetworkConnection conn, int error)
		{
			if (NetworkServer.handlers.ContainsKey(34))
			{
				ErrorMessage errorMessage = new ErrorMessage();
				errorMessage.errorCode = error;
				NetworkWriter writer = new NetworkWriter();
				errorMessage.Serialize(writer);
				NetworkReader reader = new NetworkReader(writer);
				conn.InvokeHandler(34, reader, 0);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00010E7C File Offset: 0x0000F07C
		public static void RegisterHandler(short msgType, NetworkMessageDelegate handler)
		{
			NetworkServer.instance.m_SimpleServerSimple.RegisterHandler(msgType, handler);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00010E90 File Offset: 0x0000F090
		public static bool ReplacePlayerForConnection(NetworkConnection conn, GameObject player, short playerControllerId)
		{
			return NetworkServer.instance.InternalReplacePlayerForConnection(conn, player, playerControllerId);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00010EA0 File Offset: 0x0000F0A0
		public static bool AddPlayerForConnection(NetworkConnection conn, GameObject player, short playerControllerId)
		{
			return NetworkServer.instance.InternalAddPlayerForConnection(conn, player, playerControllerId);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00010EB0 File Offset: 0x0000F0B0
		internal bool InternalAddPlayerForConnection(NetworkConnection conn, GameObject playerGameObject, short playerControllerId)
		{
			NetworkIdentity networkIdentity;
			if (!NetworkServer.GetNetworkIdentity(playerGameObject, out networkIdentity))
			{
				if (LogFilter.logError)
				{
					Debug.Log("AddPlayer: playerGameObject has no NetworkIdentity. Please add a NetworkIdentity to " + playerGameObject);
				}
				return false;
			}
			if (!NetworkServer.CheckPlayerControllerIdForConnection(conn, playerControllerId))
			{
				return false;
			}
			PlayerController playerController = null;
			GameObject x = null;
			if (conn.GetPlayerController(playerControllerId, out playerController))
			{
				x = playerController.gameObject;
			}
			if (x != null)
			{
				if (LogFilter.logError)
				{
					Debug.Log("AddPlayer: player object already exists for playerControllerId of " + playerControllerId);
				}
				return false;
			}
			PlayerController playerController2 = new PlayerController(playerGameObject, playerControllerId);
			conn.SetPlayerController(playerController2);
			networkIdentity.SetConnectionToClient(conn, playerController2.playerControllerId);
			NetworkServer.SetClientReady(conn);
			if (this.SetupLocalPlayerForConnection(conn, networkIdentity, playerController2))
			{
				return true;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Adding new playerGameObject object netId: ",
					playerGameObject.GetComponent<NetworkIdentity>().netId,
					" asset ID ",
					playerGameObject.GetComponent<NetworkIdentity>().assetId
				}));
			}
			NetworkServer.FinishPlayerForConnection(conn, networkIdentity, playerGameObject);
			if (networkIdentity.localPlayerAuthority)
			{
				networkIdentity.SetClientOwner(conn);
			}
			return true;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00010FD8 File Offset: 0x0000F1D8
		private static bool CheckPlayerControllerIdForConnection(NetworkConnection conn, short playerControllerId)
		{
			if (playerControllerId < 0)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("AddPlayer: playerControllerId of " + playerControllerId + " is negative");
				}
				return false;
			}
			if (playerControllerId > 32)
			{
				if (LogFilter.logError)
				{
					Debug.Log(string.Concat(new object[]
					{
						"AddPlayer: playerControllerId of ",
						playerControllerId,
						" is too high. max is ",
						32
					}));
				}
				return false;
			}
			if (playerControllerId > 16 && LogFilter.logWarn)
			{
				Debug.LogWarning("AddPlayer: playerControllerId of " + playerControllerId + " is unusually high");
			}
			return true;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00011088 File Offset: 0x0000F288
		private bool SetupLocalPlayerForConnection(NetworkConnection conn, NetworkIdentity uv, PlayerController newPlayerController)
		{
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkServer SetupLocalPlayerForConnection netID:" + uv.netId);
			}
			ULocalConnectionToClient ulocalConnectionToClient = conn as ULocalConnectionToClient;
			if (ulocalConnectionToClient != null)
			{
				if (LogFilter.logDev)
				{
					Debug.Log("NetworkServer AddPlayer handling ULocalConnectionToClient");
				}
				if (uv.netId.IsEmpty())
				{
					uv.OnStartServer(true);
				}
				uv.RebuildObservers(true);
				this.SendSpawnMessage(uv, null);
				ulocalConnectionToClient.localClient.AddLocalPlayer(newPlayerController);
				uv.SetClientOwner(conn);
				uv.ForceAuthority(true);
				uv.SetLocalPlayer(newPlayerController.playerControllerId);
				return true;
			}
			return false;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0001112C File Offset: 0x0000F32C
		private static void FinishPlayerForConnection(NetworkConnection conn, NetworkIdentity uv, GameObject playerGameObject)
		{
			if (uv.netId.IsEmpty())
			{
				NetworkServer.Spawn(playerGameObject);
			}
			conn.Send(4, new OwnerMessage
			{
				netId = uv.netId,
				playerControllerId = uv.playerControllerId
			});
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0001117C File Offset: 0x0000F37C
		internal bool InternalReplacePlayerForConnection(NetworkConnection conn, GameObject playerGameObject, short playerControllerId)
		{
			NetworkIdentity networkIdentity;
			if (!NetworkServer.GetNetworkIdentity(playerGameObject, out networkIdentity))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ReplacePlayer: playerGameObject has no NetworkIdentity. Please add a NetworkIdentity to " + playerGameObject);
				}
				return false;
			}
			if (!NetworkServer.CheckPlayerControllerIdForConnection(conn, playerControllerId))
			{
				return false;
			}
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkServer ReplacePlayer");
			}
			PlayerController playerController;
			if (conn.GetPlayerController(playerControllerId, out playerController))
			{
				playerController.unetView.SetNotLocalPlayer();
			}
			PlayerController playerController2 = new PlayerController(playerGameObject, playerControllerId);
			conn.SetPlayerController(playerController2);
			networkIdentity.SetConnectionToClient(conn, playerController2.playerControllerId);
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkServer ReplacePlayer setup local");
			}
			if (this.SetupLocalPlayerForConnection(conn, networkIdentity, playerController2))
			{
				return true;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Replacing playerGameObject object netId: ",
					playerGameObject.GetComponent<NetworkIdentity>().netId,
					" asset ID ",
					playerGameObject.GetComponent<NetworkIdentity>().assetId
				}));
			}
			NetworkServer.FinishPlayerForConnection(conn, networkIdentity, playerGameObject);
			if (networkIdentity.localPlayerAuthority)
			{
				networkIdentity.SetClientOwner(conn);
			}
			return true;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00011298 File Offset: 0x0000F498
		private static bool GetNetworkIdentity(GameObject go, out NetworkIdentity view)
		{
			view = go.GetComponent<NetworkIdentity>();
			if (view == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("UNET failure. GameObject doesn't have NetworkIdentity.");
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000112C8 File Offset: 0x0000F4C8
		public static void SetClientReady(NetworkConnection conn)
		{
			NetworkServer.instance.SetClientReadyInternal(conn);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000112D8 File Offset: 0x0000F4D8
		internal void SetClientReadyInternal(NetworkConnection conn)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("SetClientReadyInternal for conn:" + conn.connectionId);
			}
			if (conn.isReady)
			{
				if (LogFilter.logDebug)
				{
					Debug.Log("SetClientReady conn " + conn.connectionId + " already ready");
				}
				return;
			}
			if (conn.playerControllers.Count == 0 && LogFilter.logDebug)
			{
				Debug.LogWarning("Ready with no player object");
			}
			conn.isReady = true;
			ULocalConnectionToClient ulocalConnectionToClient = conn as ULocalConnectionToClient;
			if (ulocalConnectionToClient != null)
			{
				if (LogFilter.logDev)
				{
					Debug.Log("NetworkServer Ready handling ULocalConnectionToClient");
				}
				foreach (NetworkIdentity networkIdentity in NetworkServer.objects.Values)
				{
					if (networkIdentity != null && networkIdentity.gameObject != null)
					{
						bool flag = networkIdentity.OnCheckObserver(conn);
						if (flag)
						{
							networkIdentity.AddObserver(conn);
						}
						if (!networkIdentity.isClient)
						{
							if (LogFilter.logDev)
							{
								Debug.Log("LocalClient.SetSpawnObject calling OnStartClient");
							}
							networkIdentity.OnStartClient();
						}
					}
				}
				return;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Spawning ",
					NetworkServer.objects.Count,
					" objects for conn ",
					conn.connectionId
				}));
			}
			ObjectSpawnFinishedMessage objectSpawnFinishedMessage = new ObjectSpawnFinishedMessage();
			objectSpawnFinishedMessage.state = 0U;
			conn.Send(12, objectSpawnFinishedMessage);
			foreach (NetworkIdentity networkIdentity2 in NetworkServer.objects.Values)
			{
				if (networkIdentity2 == null)
				{
					if (LogFilter.logWarn)
					{
						Debug.LogWarning("Invalid object found in server local object list (null NetworkIdentity).");
					}
				}
				else if (networkIdentity2.gameObject.activeSelf)
				{
					if (LogFilter.logDebug)
					{
						Debug.Log(string.Concat(new object[]
						{
							"Sending spawn message for current server objects name='",
							networkIdentity2.gameObject.name,
							"' netId=",
							networkIdentity2.netId
						}));
					}
					bool flag2 = networkIdentity2.OnCheckObserver(conn);
					if (flag2)
					{
						networkIdentity2.AddObserver(conn);
					}
				}
			}
			objectSpawnFinishedMessage.state = 1U;
			conn.Send(12, objectSpawnFinishedMessage);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0001158C File Offset: 0x0000F78C
		internal static void ShowForConnection(NetworkIdentity uv, NetworkConnection conn)
		{
			if (conn.isReady)
			{
				NetworkServer.instance.SendSpawnMessage(uv, conn);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000115A8 File Offset: 0x0000F7A8
		internal static void HideForConnection(NetworkIdentity uv, NetworkConnection conn)
		{
			conn.Send(13, new ObjectDestroyMessage
			{
				netId = uv.netId
			});
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000115D4 File Offset: 0x0000F7D4
		public static void SetAllClientsNotReady()
		{
			for (int i = 0; i < NetworkServer.connections.Count; i++)
			{
				NetworkConnection networkConnection = NetworkServer.connections[i];
				if (networkConnection != null)
				{
					NetworkServer.SetClientNotReady(networkConnection);
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00011614 File Offset: 0x0000F814
		public static void SetClientNotReady(NetworkConnection conn)
		{
			NetworkServer.instance.InternalSetClientNotReady(conn);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00011624 File Offset: 0x0000F824
		internal void InternalSetClientNotReady(NetworkConnection conn)
		{
			if (conn.isReady)
			{
				if (LogFilter.logDebug)
				{
					Debug.Log("PlayerNotReady " + conn);
				}
				conn.isReady = false;
				conn.RemoveObservers();
				NotReadyMessage msg = new NotReadyMessage();
				conn.Send(36, msg);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00011674 File Offset: 0x0000F874
		private static void OnClientReadyMessage(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("Default handler for ready message from " + netMsg.conn);
			}
			NetworkServer.SetClientReady(netMsg.conn);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000116A0 File Offset: 0x0000F8A0
		private static void OnRemovePlayerMessage(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<RemovePlayerMessage>(NetworkServer.s_RemovePlayerMessage);
			PlayerController playerController = null;
			netMsg.conn.GetPlayerController(NetworkServer.s_RemovePlayerMessage.playerControllerId, out playerController);
			if (playerController != null)
			{
				netMsg.conn.RemovePlayerController(NetworkServer.s_RemovePlayerMessage.playerControllerId);
				NetworkServer.Destroy(playerController.gameObject);
			}
			else if (LogFilter.logError)
			{
				Debug.LogError("Received remove player message but could not find the player ID: " + NetworkServer.s_RemovePlayerMessage.playerControllerId);
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00011728 File Offset: 0x0000F928
		private static void OnCommandMessage(NetworkMessage netMsg)
		{
			int cmdHash = (int)netMsg.reader.ReadPackedUInt32();
			NetworkInstanceId networkInstanceId = netMsg.reader.ReadNetworkId();
			GameObject gameObject = NetworkServer.FindLocalObject(networkInstanceId);
			if (gameObject == null)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("Instance not found when handling Command message [netId=" + networkInstanceId + "]");
				}
				return;
			}
			NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
			if (component == null)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("NetworkIdentity deleted when handling Command message [netId=" + networkInstanceId + "]");
				}
				return;
			}
			bool flag = false;
			foreach (PlayerController playerController in netMsg.conn.playerControllers)
			{
				if (playerController.gameObject != null && playerController.gameObject.GetComponent<NetworkIdentity>().netId == component.netId)
				{
					flag = true;
					break;
				}
			}
			if (!flag && component.clientAuthorityOwner != netMsg.conn)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("Command for object without authority [netId=" + networkInstanceId + "]");
				}
				return;
			}
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"OnCommandMessage for netId=",
					networkInstanceId,
					" conn=",
					netMsg.conn
				}));
			}
			component.HandleCommand(cmdHash, netMsg.reader);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000118D0 File Offset: 0x0000FAD0
		internal void SpawnObject(GameObject obj)
		{
			if (!NetworkServer.active)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("SpawnObject for " + obj + ", NetworkServer is not active. Cannot spawn objects without an active server.");
				}
				return;
			}
			NetworkIdentity networkIdentity;
			if (!NetworkServer.GetNetworkIdentity(obj, out networkIdentity))
			{
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"SpawnObject ",
						obj,
						" has no NetworkIdentity. Please add a NetworkIdentity to ",
						obj
					}));
				}
				return;
			}
			networkIdentity.OnStartServer(false);
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"SpawnObject instance ID ",
					networkIdentity.netId,
					" asset ID ",
					networkIdentity.assetId
				}));
			}
			networkIdentity.RebuildObservers(true);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0001199C File Offset: 0x0000FB9C
		internal void SendSpawnMessage(NetworkIdentity uv, NetworkConnection conn)
		{
			if (uv.serverOnly)
			{
				return;
			}
			if (uv.sceneId.IsEmpty())
			{
				ObjectSpawnMessage objectSpawnMessage = new ObjectSpawnMessage();
				objectSpawnMessage.netId = uv.netId;
				objectSpawnMessage.assetId = uv.assetId;
				objectSpawnMessage.position = uv.transform.position;
				NetworkWriter networkWriter = new NetworkWriter();
				uv.UNetSerializeAllVars(networkWriter);
				if (networkWriter.Position > 0)
				{
					objectSpawnMessage.payload = networkWriter.ToArray();
				}
				if (conn != null)
				{
					conn.Send(3, objectSpawnMessage);
				}
				else
				{
					NetworkServer.SendToReady(uv.gameObject, 3, objectSpawnMessage);
				}
			}
			else
			{
				ObjectSpawnSceneMessage objectSpawnSceneMessage = new ObjectSpawnSceneMessage();
				objectSpawnSceneMessage.netId = uv.netId;
				objectSpawnSceneMessage.sceneId = uv.sceneId;
				objectSpawnSceneMessage.position = uv.transform.position;
				NetworkWriter networkWriter2 = new NetworkWriter();
				uv.UNetSerializeAllVars(networkWriter2);
				if (networkWriter2.Position > 0)
				{
					objectSpawnSceneMessage.payload = networkWriter2.ToArray();
				}
				if (conn != null)
				{
					conn.Send(10, objectSpawnSceneMessage);
				}
				else
				{
					NetworkServer.SendToReady(uv.gameObject, 3, objectSpawnSceneMessage);
				}
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00011ABC File Offset: 0x0000FCBC
		public static void DestroyPlayersForConnection(NetworkConnection conn)
		{
			if (conn.playerControllers.Count == 0)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("Empty player list given to NetworkServer.Destroy(), nothing to do.");
				}
				return;
			}
			if (conn.clientOwnedObjects != null)
			{
				HashSet<NetworkInstanceId> hashSet = new HashSet<NetworkInstanceId>(conn.clientOwnedObjects);
				foreach (NetworkInstanceId netId in hashSet)
				{
					GameObject gameObject = NetworkServer.FindLocalObject(netId);
					if (gameObject != null)
					{
						NetworkServer.DestroyObject(gameObject);
					}
				}
			}
			foreach (PlayerController playerController in conn.playerControllers)
			{
				if (playerController.IsValid)
				{
					if (!(playerController.unetView == null))
					{
						NetworkServer.DestroyObject(playerController.unetView, true);
					}
					playerController.gameObject = null;
				}
			}
			conn.playerControllers.Clear();
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00011BE8 File Offset: 0x0000FDE8
		private static void DestroyObject(GameObject obj)
		{
			if (obj == null)
			{
				if (LogFilter.logDev)
				{
					Debug.Log("NetworkServer DestroyObject is null");
				}
				return;
			}
			NetworkIdentity uv;
			if (!NetworkServer.GetNetworkIdentity(obj, out uv))
			{
				return;
			}
			NetworkServer.DestroyObject(uv, true);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00011C2C File Offset: 0x0000FE2C
		private static void DestroyObject(NetworkIdentity uv, bool destroyServerObject)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("DestroyObject instance:" + uv.netId);
			}
			if (NetworkServer.objects.ContainsKey(uv.netId))
			{
				NetworkServer.objects.Remove(uv.netId);
			}
			if (uv.clientAuthorityOwner != null)
			{
				uv.clientAuthorityOwner.RemoveOwnedObject(uv);
			}
			ObjectDestroyMessage objectDestroyMessage = new ObjectDestroyMessage();
			objectDestroyMessage.netId = uv.netId;
			NetworkServer.SendToObservers(uv.gameObject, 1, objectDestroyMessage);
			uv.ClearObservers();
			if (NetworkClient.active && NetworkServer.instance.m_LocalClientActive)
			{
				uv.OnNetworkDestroy();
				ClientScene.SetLocalObject(objectDestroyMessage.netId, null);
			}
			if (destroyServerObject)
			{
				Object.Destroy(uv.gameObject);
			}
			uv.SetNoServer();
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00011D04 File Offset: 0x0000FF04
		public static void Spawn(GameObject obj)
		{
			NetworkServer.instance.SpawnObject(obj);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00011D14 File Offset: 0x0000FF14
		public static bool SpawnWithClientAuthority(GameObject obj, NetworkConnection conn)
		{
			NetworkServer.Spawn(obj);
			NetworkIdentity component = obj.GetComponent<NetworkIdentity>();
			return !(component == null) && component.isServer && component.AssignClientAuthority(conn);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00011D50 File Offset: 0x0000FF50
		public static void Destroy(GameObject obj)
		{
			NetworkServer.DestroyObject(obj);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00011D58 File Offset: 0x0000FF58
		internal bool InvokeBytes(ULocalConnectionToServer conn, byte[] buffer, int numBytes, int channelId)
		{
			NetworkReader networkReader = new NetworkReader(buffer);
			networkReader.ReadInt16();
			short num = networkReader.ReadInt16();
			if (NetworkServer.handlers.ContainsKey(num) && this.m_LocalConnection != null)
			{
				this.m_LocalConnection.InvokeHandler(num, networkReader, channelId);
				return true;
			}
			return false;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00011DA8 File Offset: 0x0000FFA8
		internal bool InvokeHandlerOnServer(ULocalConnectionToServer conn, short msgType, MessageBase msg, int channelId)
		{
			if (NetworkServer.handlers.ContainsKey(msgType) && this.m_LocalConnection != null)
			{
				NetworkWriter writer = new NetworkWriter();
				msg.Serialize(writer);
				NetworkReader reader = new NetworkReader(writer);
				this.m_LocalConnection.InvokeHandler(msgType, reader, channelId);
				return true;
			}
			if (LogFilter.logError)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"Local invoke: Failed to find local connection to invoke handler on [connectionId=",
					conn.connectionId,
					"] for MsgId:",
					msgType
				}));
			}
			return false;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00011E38 File Offset: 0x00010038
		public static GameObject FindLocalObject(NetworkInstanceId netId)
		{
			return NetworkServer.instance.m_NetworkScene.FindLocalObject(netId);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00011E4C File Offset: 0x0001004C
		public static bool SpawnObjects()
		{
			if (NetworkServer.active)
			{
				NetworkIdentity[] array = Resources.FindObjectsOfTypeAll<NetworkIdentity>();
				foreach (NetworkIdentity networkIdentity in array)
				{
					if (networkIdentity.gameObject.hideFlags != HideFlags.NotEditable && networkIdentity.gameObject.hideFlags != HideFlags.HideAndDontSave)
					{
						if (!networkIdentity.sceneId.IsEmpty())
						{
							if (LogFilter.logDebug)
							{
								Debug.Log(string.Concat(new object[]
								{
									"SpawnObjects sceneId:",
									networkIdentity.sceneId,
									" name:",
									networkIdentity.gameObject.name
								}));
							}
							networkIdentity.gameObject.SetActive(true);
						}
					}
				}
				foreach (NetworkIdentity networkIdentity2 in array)
				{
					if (networkIdentity2.gameObject.hideFlags != HideFlags.NotEditable && networkIdentity2.gameObject.hideFlags != HideFlags.HideAndDontSave)
					{
						if (!networkIdentity2.sceneId.IsEmpty())
						{
							if (!networkIdentity2.isServer)
							{
								if (!(networkIdentity2.gameObject == null))
								{
									NetworkServer.Spawn(networkIdentity2.gameObject);
									networkIdentity2.ForceAuthority(true);
								}
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00011FBC File Offset: 0x000101BC
		private static void SendCrc(NetworkConnection targetConnection)
		{
			if (NetworkCRC.singleton == null)
			{
				return;
			}
			if (!NetworkCRC.scriptCRCCheck)
			{
				return;
			}
			CRCMessage crcmessage = new CRCMessage();
			List<CRCMessageEntry> list = new List<CRCMessageEntry>();
			foreach (string text in NetworkCRC.singleton.scripts.Keys)
			{
				list.Add(new CRCMessageEntry
				{
					name = text,
					channel = (byte)NetworkCRC.singleton.scripts[text]
				});
			}
			crcmessage.scripts = list.ToArray();
			targetConnection.Send(14, crcmessage);
		}

		// Token: 0x04000177 RID: 375
		private const int k_RemoveListInterval = 100;

		// Token: 0x04000178 RID: 376
		private static bool s_Active;

		// Token: 0x04000179 RID: 377
		private static volatile NetworkServer s_Instance;

		// Token: 0x0400017A RID: 378
		private static object s_Sync = new Object();

		// Token: 0x0400017B RID: 379
		private static bool m_DontListen;

		// Token: 0x0400017C RID: 380
		private bool m_LocalClientActive;

		// Token: 0x0400017D RID: 381
		private List<NetworkConnection> m_LocalConnectionsFakeList = new List<NetworkConnection>();

		// Token: 0x0400017E RID: 382
		private ULocalConnectionToClient m_LocalConnection;

		// Token: 0x0400017F RID: 383
		private NetworkScene m_NetworkScene;

		// Token: 0x04000180 RID: 384
		private HashSet<int> m_ExternalConnections;

		// Token: 0x04000181 RID: 385
		private NetworkServer.ServerSimpleWrapper m_SimpleServerSimple;

		// Token: 0x04000182 RID: 386
		private float m_MaxDelay = 0.1f;

		// Token: 0x04000183 RID: 387
		private HashSet<NetworkInstanceId> m_RemoveList;

		// Token: 0x04000184 RID: 388
		private int m_RemoveListCount;

		// Token: 0x04000185 RID: 389
		internal static ushort maxPacketSize;

		// Token: 0x04000186 RID: 390
		private static RemovePlayerMessage s_RemovePlayerMessage = new RemovePlayerMessage();

		// Token: 0x02000032 RID: 50
		private class ServerSimpleWrapper : NetworkServerSimple
		{
			// Token: 0x0600031E RID: 798 RVA: 0x00012080 File Offset: 0x00010280
			public ServerSimpleWrapper(NetworkServer server)
			{
				this.m_Server = server;
			}

			// Token: 0x0600031F RID: 799 RVA: 0x00012090 File Offset: 0x00010290
			public override void OnConnectError(int connectionId, byte error)
			{
				this.m_Server.GenerateConnectError((int)error);
			}

			// Token: 0x06000320 RID: 800 RVA: 0x000120A0 File Offset: 0x000102A0
			public override void OnDataError(NetworkConnection conn, byte error)
			{
				this.m_Server.GenerateDataError(conn, (int)error);
			}

			// Token: 0x06000321 RID: 801 RVA: 0x000120B0 File Offset: 0x000102B0
			public override void OnConnected(NetworkConnection conn)
			{
				this.m_Server.OnConnected(conn);
			}

			// Token: 0x06000322 RID: 802 RVA: 0x000120C0 File Offset: 0x000102C0
			public override void OnDisconnected(NetworkConnection conn)
			{
				this.m_Server.OnDisconnected(conn);
			}

			// Token: 0x06000323 RID: 803 RVA: 0x000120D0 File Offset: 0x000102D0
			public override void OnData(NetworkConnection conn, int receivedSize, int channelId)
			{
				this.m_Server.OnData(conn, receivedSize, channelId);
			}

			// Token: 0x04000187 RID: 391
			private NetworkServer m_Server;
		}
	}
}
