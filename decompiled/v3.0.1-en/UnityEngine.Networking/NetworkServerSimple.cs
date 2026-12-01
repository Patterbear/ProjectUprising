using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking
{
	// Token: 0x02000033 RID: 51
	public class NetworkServerSimple
	{
		// Token: 0x06000324 RID: 804 RVA: 0x000120E0 File Offset: 0x000102E0
		public NetworkServerSimple()
		{
			this.m_ConnectionsReadOnly = new ReadOnlyCollection<NetworkConnection>(this.m_Connections);
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00012138 File Offset: 0x00010338
		public int listenPort
		{
			get
			{
				return this.m_ListenPort;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00012140 File Offset: 0x00010340
		public int serverHostId
		{
			get
			{
				return this.m_ServerHostId;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00012148 File Offset: 0x00010348
		public HostTopology hostTopology
		{
			get
			{
				return this.m_HostTopology;
			}
		}

		// Token: 0x1700008E RID: 142
		// (set) Token: 0x06000328 RID: 808 RVA: 0x00012150 File Offset: 0x00010350
		public bool useWebSockets
		{
			set
			{
				this.m_UseWebSockets = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0001215C File Offset: 0x0001035C
		public ReadOnlyCollection<NetworkConnection> connections
		{
			get
			{
				return this.m_ConnectionsReadOnly;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00012164 File Offset: 0x00010364
		public Dictionary<short, NetworkMessageDelegate> handlers
		{
			get
			{
				return this.m_MessageHandlers.GetHandlers();
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00012174 File Offset: 0x00010374
		public byte[] messageBuffer
		{
			get
			{
				return this.m_MsgBuffer;
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0001217C File Offset: 0x0001037C
		public virtual void Initialize()
		{
			if (this.m_Initialized)
			{
				return;
			}
			this.m_Initialized = true;
			NetworkTransport.Init();
			this.m_MsgBuffer = new byte[65535];
			this.m_MsgReader = new NetworkReader(this.m_MsgBuffer);
			if (this.m_HostTopology == null)
			{
				ConnectionConfig connectionConfig = new ConnectionConfig();
				connectionConfig.AddChannel(QosType.Reliable);
				connectionConfig.AddChannel(QosType.Unreliable);
				this.m_HostTopology = new HostTopology(connectionConfig, 8);
			}
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkServerSimple initialize.");
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00012204 File Offset: 0x00010404
		public bool Configure(ConnectionConfig config, int maxConnections)
		{
			HostTopology topology = new HostTopology(config, maxConnections);
			return this.Configure(topology);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00012220 File Offset: 0x00010420
		public bool Configure(HostTopology topology)
		{
			this.m_HostTopology = topology;
			return true;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0001222C File Offset: 0x0001042C
		public bool Listen(string ipAddress, int serverListenPort)
		{
			this.Initialize();
			this.m_ListenPort = serverListenPort;
			if (this.m_UseWebSockets)
			{
				this.m_ServerHostId = NetworkTransport.AddWebsocketHost(this.m_HostTopology, serverListenPort, ipAddress);
			}
			else
			{
				this.m_ServerHostId = NetworkTransport.AddHost(this.m_HostTopology, serverListenPort, ipAddress);
			}
			if (this.m_ServerHostId == -1)
			{
				return false;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"NetworkServerSimple listen: ",
					ipAddress,
					":",
					this.m_ListenPort
				}));
			}
			return true;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x000122C8 File Offset: 0x000104C8
		public void ListenRelay(string relayIp, int relayPort, NetworkID netGuid, SourceID sourceId, NodeID nodeId)
		{
			this.Initialize();
			this.m_ServerHostId = NetworkTransport.AddHost(this.m_HostTopology, this.listenPort);
			if (LogFilter.logDebug)
			{
				Debug.Log("Server Host Slot Id: " + this.m_ServerHostId);
			}
			this.Update();
			byte b;
			NetworkTransport.ConnectAsNetworkHost(this.m_ServerHostId, relayIp, relayPort, netGuid, sourceId, nodeId, out b);
			this.m_RelaySlotId = 0;
			if (LogFilter.logDebug)
			{
				Debug.Log("Relay Slot Id: " + this.m_RelaySlotId);
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0001235C File Offset: 0x0001055C
		public void Stop()
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkServerSimple stop ");
			}
			NetworkTransport.RemoveHost(this.m_ServerHostId);
			this.m_ServerHostId = -1;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00012388 File Offset: 0x00010588
		internal void RegisterHandlerSafe(short msgType, NetworkMessageDelegate handler)
		{
			this.m_MessageHandlers.RegisterHandlerSafe(msgType, handler);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00012398 File Offset: 0x00010598
		public void RegisterHandler(short msgType, NetworkMessageDelegate handler)
		{
			this.m_MessageHandlers.RegisterHandler(msgType, handler);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000123A8 File Offset: 0x000105A8
		public void UpdateConnections()
		{
			for (int i = 0; i < this.m_Connections.Count; i++)
			{
				NetworkConnection networkConnection = this.m_Connections[i];
				if (networkConnection != null)
				{
					networkConnection.FlushChannels();
				}
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000123EC File Offset: 0x000105EC
		public void Update()
		{
			if (this.m_ServerHostId == -1)
			{
				return;
			}
			NetworkEventType networkEventType;
			if (this.m_RelaySlotId != -1)
			{
				byte error;
				networkEventType = NetworkTransport.ReceiveRelayEventFromHost(this.m_ServerHostId, out error);
				if (networkEventType != NetworkEventType.Nothing && LogFilter.logDebug)
				{
					Debug.Log("NetGroup event:" + networkEventType);
				}
				if (networkEventType == NetworkEventType.ConnectEvent && LogFilter.logDebug)
				{
					Debug.Log("NetGroup server connected");
				}
				if (networkEventType == NetworkEventType.DisconnectEvent && LogFilter.logDebug)
				{
					Debug.Log("NetGroup server disconnected");
				}
			}
			do
			{
				byte error;
				int connectionId;
				int channelId;
				int receivedSize;
				networkEventType = NetworkTransport.ReceiveFromHost(this.m_ServerHostId, out connectionId, out channelId, this.m_MsgBuffer, this.m_MsgBuffer.Length, out receivedSize, out error);
				if (networkEventType != NetworkEventType.Nothing)
				{
				}
				switch (networkEventType)
				{
				case NetworkEventType.DataEvent:
					this.HandleData(connectionId, channelId, receivedSize, error);
					break;
				case NetworkEventType.ConnectEvent:
					this.HandleConnect(connectionId, error);
					break;
				case NetworkEventType.DisconnectEvent:
					this.HandleDisconnect(connectionId, error);
					break;
				case NetworkEventType.Nothing:
					break;
				default:
					if (LogFilter.logError)
					{
						Debug.LogError("Unknown network message type received: " + networkEventType);
					}
					break;
				}
			}
			while (networkEventType != NetworkEventType.Nothing);
			this.UpdateConnections();
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00012530 File Offset: 0x00010730
		public NetworkConnection FindConnection(int connectionId)
		{
			if (connectionId < 0 || connectionId >= this.m_Connections.Count)
			{
				return null;
			}
			return this.m_Connections[connectionId];
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00012558 File Offset: 0x00010758
		public bool SetConnectionAtIndex(NetworkConnection conn)
		{
			while (this.m_Connections.Count <= conn.connectionId)
			{
				this.m_Connections.Add(null);
			}
			if (this.m_Connections[conn.connectionId] != null)
			{
				return false;
			}
			this.m_Connections[conn.connectionId] = conn;
			conn.SetHandlers(this.m_MessageHandlers);
			return true;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000125C4 File Offset: 0x000107C4
		public bool RemoveConnectionAtIndex(int connectionId)
		{
			if (connectionId < 0 || connectionId >= this.m_Connections.Count)
			{
				return false;
			}
			this.m_Connections[connectionId] = null;
			return true;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000125F0 File Offset: 0x000107F0
		private void HandleConnect(int connectionId, byte error)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkServerSimple accepted client:" + connectionId);
			}
			if (error != 0)
			{
				this.OnConnectError(connectionId, error);
				return;
			}
			string networkAddress;
			int num;
			NetworkID networkID;
			NodeID nodeID;
			byte b;
			NetworkTransport.GetConnectionInfo(this.m_ServerHostId, connectionId, out networkAddress, out num, out networkID, out nodeID, out b);
			NetworkConnection networkConnection = (NetworkConnection)Activator.CreateInstance(this.m_NetworkConnectionClass);
			networkConnection.SetHandlers(this.m_MessageHandlers);
			networkConnection.Initialize(networkAddress, this.m_ServerHostId, connectionId, this.m_HostTopology);
			while (this.m_Connections.Count <= connectionId)
			{
				this.m_Connections.Add(null);
			}
			this.m_Connections[connectionId] = networkConnection;
			this.OnConnected(networkConnection);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x000126B0 File Offset: 0x000108B0
		private void HandleDisconnect(int connectionId, byte error)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkServerSimple disconnect client:" + connectionId);
			}
			NetworkConnection networkConnection = this.FindConnection(connectionId);
			if (networkConnection == null)
			{
				return;
			}
			if (error != 0 && error != 6)
			{
				this.m_Connections[connectionId] = null;
				if (LogFilter.logError)
				{
					Debug.LogError("Server client disconnect error:" + connectionId);
				}
				this.OnDisconnectError(networkConnection, error);
				return;
			}
			networkConnection.Disconnect();
			this.m_Connections[connectionId] = null;
			if (LogFilter.logDebug)
			{
				Debug.Log("Server lost client:" + connectionId);
			}
			this.OnDisconnected(networkConnection);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00012768 File Offset: 0x00010968
		private void HandleData(int connectionId, int channelId, int receivedSize, byte error)
		{
			NetworkConnection networkConnection = this.FindConnection(connectionId);
			if (networkConnection == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleData Unknown connectionId:" + connectionId);
				}
				return;
			}
			if (error != 0)
			{
				this.OnDataError(networkConnection, error);
				return;
			}
			this.m_MsgReader.SeekZero();
			this.OnData(networkConnection, receivedSize, channelId);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x000127C8 File Offset: 0x000109C8
		public void DisconnectAllConnections()
		{
			for (int i = 0; i < this.m_Connections.Count; i++)
			{
				NetworkConnection networkConnection = this.m_Connections[i];
				if (networkConnection != null)
				{
					networkConnection.Disconnect();
					networkConnection.Dispose();
				}
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00012810 File Offset: 0x00010A10
		public virtual void OnConnectError(int connectionId, byte error)
		{
			Debug.LogError("OnConnectError error:" + error);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00012828 File Offset: 0x00010A28
		public virtual void OnDataError(NetworkConnection conn, byte error)
		{
			Debug.LogError("OnDataError error:" + error);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00012840 File Offset: 0x00010A40
		public virtual void OnDisconnectError(NetworkConnection conn, byte error)
		{
			Debug.LogError("OnDisconnectError error:" + error);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00012858 File Offset: 0x00010A58
		public virtual void OnConnected(NetworkConnection conn)
		{
			conn.InvokeHandlerNoData(32);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00012864 File Offset: 0x00010A64
		public virtual void OnDisconnected(NetworkConnection conn)
		{
			conn.InvokeHandlerNoData(33);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00012870 File Offset: 0x00010A70
		public virtual void OnData(NetworkConnection conn, int receivedSize, int channelId)
		{
			conn.TransportRecieve(this.m_MsgBuffer, receivedSize, channelId);
		}

		// Token: 0x04000188 RID: 392
		private bool m_Initialized;

		// Token: 0x04000189 RID: 393
		private int m_ListenPort;

		// Token: 0x0400018A RID: 394
		private int m_ServerHostId = -1;

		// Token: 0x0400018B RID: 395
		private int m_RelaySlotId = -1;

		// Token: 0x0400018C RID: 396
		private bool m_UseWebSockets;

		// Token: 0x0400018D RID: 397
		private byte[] m_MsgBuffer;

		// Token: 0x0400018E RID: 398
		private NetworkReader m_MsgReader;

		// Token: 0x0400018F RID: 399
		private Type m_NetworkConnectionClass = typeof(NetworkConnection);

		// Token: 0x04000190 RID: 400
		private HostTopology m_HostTopology;

		// Token: 0x04000191 RID: 401
		private List<NetworkConnection> m_Connections = new List<NetworkConnection>();

		// Token: 0x04000192 RID: 402
		private ReadOnlyCollection<NetworkConnection> m_ConnectionsReadOnly;

		// Token: 0x04000193 RID: 403
		private NetworkMessageHandlers m_MessageHandlers = new NetworkMessageHandlers();
	}
}
