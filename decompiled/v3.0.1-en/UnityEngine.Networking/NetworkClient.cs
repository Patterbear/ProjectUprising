using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using UnityEngine.Networking.Match;
using UnityEngine.Networking.NetworkSystem;

namespace UnityEngine.Networking
{
	// Token: 0x02000016 RID: 22
	public class NetworkClient
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00005E8C File Offset: 0x0000408C
		public NetworkClient()
		{
			if (LogFilter.logDev)
			{
				Debug.Log("Client created version " + Version.Current);
			}
			this.m_MsgBuffer = new byte[65535];
			this.m_MsgReader = new NetworkReader(this.m_MsgBuffer);
			NetworkClient.AddClient(this);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005F3C File Offset: 0x0000413C
		public static List<NetworkClient> allClients
		{
			get
			{
				return NetworkClient.s_Clients;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005F44 File Offset: 0x00004144
		public static bool active
		{
			get
			{
				return NetworkClient.s_IsActive;
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005F4C File Offset: 0x0000414C
		internal void SetHandlers(NetworkConnection conn)
		{
			conn.SetHandlers(this.m_MessageHandlers);
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00005F5C File Offset: 0x0000415C
		public NetworkConnection connection
		{
			get
			{
				return this.m_Connection;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00005F64 File Offset: 0x00004164
		internal int hostId
		{
			get
			{
				return this.m_ClientId;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005F6C File Offset: 0x0000416C
		public int numChannels
		{
			get
			{
				return this.m_HostTopology.DefaultConfig.ChannelCount;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00005F80 File Offset: 0x00004180
		public bool isConnected
		{
			get
			{
				return this.m_AsyncConnect == NetworkClient.ConnectState.Connected;
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005F8C File Offset: 0x0000418C
		public bool Configure(ConnectionConfig config, int maxConnections)
		{
			HostTopology topology = new HostTopology(config, maxConnections);
			return this.Configure(topology);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005FA8 File Offset: 0x000041A8
		public bool Configure(HostTopology topology)
		{
			this.m_HostTopology = topology;
			return true;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005FB4 File Offset: 0x000041B4
		public void Connect(MatchInfo matchInfo)
		{
			this.PrepareForConnect();
			this.ConnectWithRelay(matchInfo);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005FC4 File Offset: 0x000041C4
		public bool ReconnectToNewHost(string serverIp, int serverPort)
		{
			if (!NetworkClient.active)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("Reconnect - NetworkClient must be active");
				}
				return false;
			}
			if (this.m_Connection == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("Reconnect - no old connection exists");
				}
				return false;
			}
			if (LogFilter.logInfo)
			{
				Debug.Log(string.Concat(new object[]
				{
					"NetworkClient Reconnect ",
					serverIp,
					":",
					serverPort
				}));
			}
			ClientScene.HandleClientDisconnect(this.m_Connection);
			ClientScene.ClearLocalPlayers();
			this.m_Connection.Disconnect();
			this.m_Connection = null;
			this.m_ClientId = NetworkTransport.AddHost(this.m_HostTopology, 0);
			this.m_ServerPort = serverPort;
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				this.m_ServerIp = serverIp;
				this.m_AsyncConnect = NetworkClient.ConnectState.Resolved;
			}
			else if (serverIp.Equals("127.0.0.1") || serverIp.Equals("localhost"))
			{
				this.m_ServerIp = "127.0.0.1";
				this.m_AsyncConnect = NetworkClient.ConnectState.Resolved;
			}
			else
			{
				if (LogFilter.logDebug)
				{
					Debug.Log("Async DNS START:" + serverIp);
				}
				this.m_AsyncConnect = NetworkClient.ConnectState.Resolving;
				Dns.BeginGetHostAddresses(serverIp, new AsyncCallback(NetworkClient.GetHostAddressesCallback), this);
			}
			return true;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006114 File Offset: 0x00004314
		public void ConnectWithSimulator(string serverIp, int serverPort, int latency, float packetLoss)
		{
			this.m_UseSimulator = true;
			this.m_SimulatedLatency = latency;
			this.m_PacketLoss = packetLoss;
			this.Connect(serverIp, serverPort);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00006134 File Offset: 0x00004334
		private static bool IsValidIpV6(string address)
		{
			foreach (char c in address)
			{
				if (c != ':' && (c < '0' || c > '9') && (c < 'a' || c > 'f') && (c < 'A' || c > 'F'))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000061A4 File Offset: 0x000043A4
		public void Connect(string serverIp, int serverPort)
		{
			this.PrepareForConnect();
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Client Connect: ",
					serverIp,
					":",
					serverPort
				}));
			}
			this.m_ServerPort = serverPort;
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				this.m_ServerIp = serverIp;
				this.m_AsyncConnect = NetworkClient.ConnectState.Resolved;
			}
			else if (serverIp.Equals("127.0.0.1") || serverIp.Equals("localhost"))
			{
				this.m_ServerIp = "127.0.0.1";
				this.m_AsyncConnect = NetworkClient.ConnectState.Resolved;
			}
			else if (serverIp.IndexOf(":") != -1 && NetworkClient.IsValidIpV6(serverIp))
			{
				this.m_ServerIp = serverIp;
				this.m_AsyncConnect = NetworkClient.ConnectState.Resolved;
			}
			else
			{
				if (LogFilter.logDebug)
				{
					Debug.Log("Async DNS START:" + serverIp);
				}
				this.m_RequestedServerHost = serverIp;
				this.m_AsyncConnect = NetworkClient.ConnectState.Resolving;
				Dns.BeginGetHostAddresses(serverIp, new AsyncCallback(NetworkClient.GetHostAddressesCallback), this);
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000062B8 File Offset: 0x000044B8
		public void Connect(EndPoint secureTunnelEndPoint)
		{
			bool usePlatformSpecificProtocols = NetworkTransport.DoesEndPointUsePlatformProtocols(secureTunnelEndPoint);
			this.PrepareForConnect(usePlatformSpecificProtocols);
			if (LogFilter.logDebug)
			{
				Debug.Log("Client Connect to remoteSockAddr");
			}
			if (secureTunnelEndPoint == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("Connect failed: null endpoint passed in");
				}
				this.m_AsyncConnect = NetworkClient.ConnectState.Failed;
				return;
			}
			if (secureTunnelEndPoint.AddressFamily != AddressFamily.InterNetwork && secureTunnelEndPoint.AddressFamily != AddressFamily.InterNetworkV6)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("Connect failed: Endpoint AddressFamily must be either InterNetwork or InterNetworkV6");
				}
				this.m_AsyncConnect = NetworkClient.ConnectState.Failed;
				return;
			}
			string fullName = secureTunnelEndPoint.GetType().FullName;
			if (fullName == "System.Net.IPEndPoint")
			{
				IPEndPoint ipendPoint = (IPEndPoint)secureTunnelEndPoint;
				this.Connect(ipendPoint.Address.ToString(), ipendPoint.Port);
				return;
			}
			if (fullName != "UnityEngine.XboxOne.XboxOneEndPoint" && fullName != "UnityEngine.PS4.SceEndPoint")
			{
				if (LogFilter.logError)
				{
					Debug.LogError("Connect failed: invalid Endpoint (not IPEndPoint or XboxOneEndPoint or SceEndPoint)");
				}
				this.m_AsyncConnect = NetworkClient.ConnectState.Failed;
				return;
			}
			byte b = 0;
			this.m_RemoteEndPoint = secureTunnelEndPoint;
			this.m_AsyncConnect = NetworkClient.ConnectState.Connecting;
			try
			{
				this.m_ClientConnectionId = NetworkTransport.ConnectEndPoint(this.m_ClientId, this.m_RemoteEndPoint, 0, out b);
			}
			catch (Exception arg)
			{
				Debug.LogError("Connect failed: Exception when trying to connect to EndPoint: " + arg);
			}
			if (this.m_ClientConnectionId == 0 && LogFilter.logError)
			{
				Debug.LogError("Connect failed: Unable to connect to EndPoint (" + b + ")");
			}
			this.m_Connection = (NetworkConnection)Activator.CreateInstance(this.m_NetworkConnectionClass);
			this.m_Connection.SetHandlers(this.m_MessageHandlers);
			this.m_Connection.Initialize(this.m_ServerIp, this.m_ClientId, this.m_ClientConnectionId, this.m_HostTopology);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006488 File Offset: 0x00004688
		private void PrepareForConnect()
		{
			this.PrepareForConnect(false);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006494 File Offset: 0x00004694
		private void PrepareForConnect(bool usePlatformSpecificProtocols)
		{
			NetworkClient.SetActive(true);
			this.RegisterSystemHandlers(false);
			if (this.m_HostTopology == null)
			{
				ConnectionConfig connectionConfig = new ConnectionConfig();
				connectionConfig.AddChannel(QosType.Reliable);
				connectionConfig.AddChannel(QosType.Unreliable);
				connectionConfig.UsePlatformSpecificProtocols = usePlatformSpecificProtocols;
				this.m_HostTopology = new HostTopology(connectionConfig, 8);
			}
			if (this.m_UseSimulator)
			{
				int num = this.m_SimulatedLatency / 3 - 1;
				if (num < 1)
				{
					num = 1;
				}
				int num2 = this.m_SimulatedLatency * 3;
				if (LogFilter.logDebug)
				{
					Debug.Log(string.Concat(new object[]
					{
						"AddHost Using Simulator ",
						num,
						"/",
						num2
					}));
				}
				this.m_ClientId = NetworkTransport.AddHostWithSimulator(this.m_HostTopology, num, num2, 0);
			}
			else
			{
				this.m_ClientId = NetworkTransport.AddHost(this.m_HostTopology, 0);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006574 File Offset: 0x00004774
		internal static void GetHostAddressesCallback(IAsyncResult ar)
		{
			try
			{
				IPAddress[] array = Dns.EndGetHostAddresses(ar);
				NetworkClient networkClient = (NetworkClient)ar.AsyncState;
				if (array.Length == 0)
				{
					if (LogFilter.logError)
					{
						Debug.LogError("DNS lookup failed for:" + networkClient.m_RequestedServerHost);
					}
					networkClient.m_AsyncConnect = NetworkClient.ConnectState.Failed;
				}
				else
				{
					networkClient.m_ServerIp = array[0].ToString();
					networkClient.m_AsyncConnect = NetworkClient.ConnectState.Resolved;
					if (LogFilter.logDebug)
					{
						Debug.Log(string.Concat(new string[]
						{
							"Async DNS Result:",
							networkClient.m_ServerIp,
							" for ",
							networkClient.m_RequestedServerHost,
							": ",
							networkClient.m_ServerIp
						}));
					}
				}
			}
			catch (SocketException ex)
			{
				NetworkClient networkClient2 = (NetworkClient)ar.AsyncState;
				if (LogFilter.logError)
				{
					Debug.LogError("DNS resolution failed: " + ex.ErrorCode);
				}
				if (LogFilter.logDebug)
				{
					Debug.Log("Exception:" + ex);
				}
				networkClient2.m_AsyncConnect = NetworkClient.ConnectState.Failed;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00006698 File Offset: 0x00004898
		internal void ContinueConnect()
		{
			if (this.m_UseSimulator)
			{
				int num = this.m_SimulatedLatency / 3;
				if (num < 1)
				{
					num = 1;
				}
				if (LogFilter.logDebug)
				{
					Debug.Log(string.Concat(new object[]
					{
						"Connect Using Simulator ",
						this.m_SimulatedLatency / 3,
						"/",
						this.m_SimulatedLatency
					}));
				}
				ConnectionSimulatorConfig conf = new ConnectionSimulatorConfig(num, this.m_SimulatedLatency, num, this.m_SimulatedLatency, this.m_PacketLoss);
				byte b;
				this.m_ClientConnectionId = NetworkTransport.ConnectWithSimulator(this.m_ClientId, this.m_ServerIp, this.m_ServerPort, 0, out b, conf);
			}
			else
			{
				byte b;
				this.m_ClientConnectionId = NetworkTransport.Connect(this.m_ClientId, this.m_ServerIp, this.m_ServerPort, 0, out b);
			}
			this.m_Connection = (NetworkConnection)Activator.CreateInstance(this.m_NetworkConnectionClass);
			this.m_Connection.SetHandlers(this.m_MessageHandlers);
			this.m_Connection.Initialize(this.m_ServerIp, this.m_ClientId, this.m_ClientConnectionId, this.m_HostTopology);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000067B4 File Offset: 0x000049B4
		private void ConnectWithRelay(MatchInfo info)
		{
			this.m_AsyncConnect = NetworkClient.ConnectState.Connecting;
			this.Update();
			byte b;
			this.m_ClientConnectionId = NetworkTransport.ConnectToNetworkPeer(this.m_ClientId, info.address, info.port, 0, 0, info.networkId, Utility.GetSourceID(), info.nodeId, out b);
			this.m_Connection = (NetworkConnection)Activator.CreateInstance(this.m_NetworkConnectionClass);
			this.m_Connection.SetHandlers(this.m_MessageHandlers);
			this.m_Connection.Initialize(info.address, this.m_ClientId, this.m_ClientConnectionId, this.m_HostTopology);
			if (b != 0)
			{
				Debug.LogError("ConnectToNetworkPeer Error: " + b);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006868 File Offset: 0x00004A68
		public virtual void Disconnect()
		{
			this.m_AsyncConnect = NetworkClient.ConnectState.Disconnected;
			ClientScene.HandleClientDisconnect(this.m_Connection);
			if (this.m_Connection != null)
			{
				this.m_Connection.Disconnect();
				this.m_Connection.Dispose();
				this.m_Connection = null;
				NetworkTransport.RemoveHost(this.m_ClientId);
				this.m_ClientId = -1;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000068C4 File Offset: 0x00004AC4
		public bool Send(short msgType, MessageBase msg)
		{
			if (this.m_Connection == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkClient Send with no connection");
				}
				return false;
			}
			if (this.m_AsyncConnect != NetworkClient.ConnectState.Connected)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkClient Send when not connected to a server");
				}
				return false;
			}
			return this.m_Connection.Send(msgType, msg);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006924 File Offset: 0x00004B24
		public void Shutdown()
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("Shutting down client " + this.m_ClientId);
			}
			if (this.m_ClientId != -1)
			{
				NetworkTransport.RemoveHost(this.m_ClientId);
				this.m_ClientId = -1;
			}
			NetworkClient.RemoveClient(this);
			if (NetworkClient.s_Clients.Count == 0)
			{
				NetworkClient.SetActive(false);
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00006990 File Offset: 0x00004B90
		internal virtual void Update()
		{
			if (this.m_ClientId == -1)
			{
				return;
			}
			switch (this.m_AsyncConnect)
			{
			case NetworkClient.ConnectState.None:
			case NetworkClient.ConnectState.Resolving:
			case NetworkClient.ConnectState.Disconnected:
				return;
			case NetworkClient.ConnectState.Resolved:
				this.m_AsyncConnect = NetworkClient.ConnectState.Connecting;
				this.ContinueConnect();
				return;
			case NetworkClient.ConnectState.Failed:
				this.GenerateConnectError(11);
				this.m_AsyncConnect = NetworkClient.ConnectState.Disconnected;
				return;
			}
			if (this.m_Connection != null && (int)Time.time != this.m_StatResetTime)
			{
				this.m_Connection.ResetStats();
				this.m_StatResetTime = (int)Time.time;
			}
			byte b;
			for (;;)
			{
				int num = 0;
				int num2;
				int channelId;
				int numBytes;
				NetworkEventType networkEventType = NetworkTransport.ReceiveFromHost(this.m_ClientId, out num2, out channelId, this.m_MsgBuffer, (int)((ushort)this.m_MsgBuffer.Length), out numBytes, out b);
				if (networkEventType != NetworkEventType.Nothing && LogFilter.logDev)
				{
					Debug.Log(string.Concat(new object[]
					{
						"Client event: host=",
						this.m_ClientId,
						" event=",
						networkEventType,
						" error=",
						b
					}));
				}
				switch (networkEventType)
				{
				case NetworkEventType.DataEvent:
					if (b != 0)
					{
						goto Block_10;
					}
					this.m_MsgReader.SeekZero();
					this.m_Connection.TransportRecieve(this.m_MsgBuffer, numBytes, channelId);
					break;
				case NetworkEventType.ConnectEvent:
					if (LogFilter.logDebug)
					{
						Debug.Log("Client connected");
					}
					if (b != 0)
					{
						goto Block_9;
					}
					this.m_AsyncConnect = NetworkClient.ConnectState.Connected;
					this.m_Connection.InvokeHandlerNoData(32);
					break;
				case NetworkEventType.DisconnectEvent:
					if (LogFilter.logDebug)
					{
						Debug.Log("Client disconnected");
					}
					this.m_AsyncConnect = NetworkClient.ConnectState.Disconnected;
					if (b != 0 && b != 6)
					{
						this.GenerateDisconnectError((int)b);
					}
					ClientScene.HandleClientDisconnect(this.m_Connection);
					if (this.m_Connection != null)
					{
						this.m_Connection.InvokeHandlerNoData(33);
					}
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
				if (num + 1 >= 500)
				{
					goto Block_16;
				}
				if (this.m_ClientId == -1)
				{
					goto Block_18;
				}
				if (networkEventType == NetworkEventType.Nothing)
				{
					goto IL_27E;
				}
			}
			Block_9:
			this.GenerateConnectError((int)b);
			return;
			Block_10:
			this.GenerateDataError((int)b);
			return;
			Block_16:
			if (LogFilter.logDebug)
			{
				Debug.Log("MaxEventsPerFrame hit (" + 500 + ")");
			}
			Block_18:
			IL_27E:
			if (this.m_Connection != null && this.m_AsyncConnect == NetworkClient.ConnectState.Connected)
			{
				this.m_Connection.FlushChannels();
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006C40 File Offset: 0x00004E40
		private void GenerateConnectError(int error)
		{
			if (LogFilter.logError)
			{
				Debug.LogError("UNet Client Error Connect Error: " + error);
			}
			this.GenerateError(error);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00006C68 File Offset: 0x00004E68
		private void GenerateDataError(int error)
		{
			if (LogFilter.logError)
			{
				Debug.LogError("UNet Client Data Error: " + (NetworkError)error);
			}
			this.GenerateError(error);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006CA0 File Offset: 0x00004EA0
		private void GenerateDisconnectError(int error)
		{
			if (LogFilter.logError)
			{
				Debug.LogError("UNet Client Disconnect Error: " + (NetworkError)error);
			}
			this.GenerateError(error);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00006CD8 File Offset: 0x00004ED8
		private void GenerateError(int error)
		{
			NetworkMessageDelegate handler = this.m_MessageHandlers.GetHandler(34);
			if (handler == null)
			{
				handler = this.m_MessageHandlers.GetHandler(34);
			}
			if (handler != null)
			{
				ErrorMessage errorMessage = new ErrorMessage();
				errorMessage.errorCode = error;
				byte[] buffer = new byte[200];
				NetworkWriter writer = new NetworkWriter(buffer);
				errorMessage.Serialize(writer);
				NetworkReader reader = new NetworkReader(buffer);
				handler(new NetworkMessage
				{
					msgType = 34,
					reader = reader,
					conn = this.m_Connection,
					channelId = 0
				});
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006D74 File Offset: 0x00004F74
		internal void RegisterSystemHandlers(bool localClient)
		{
			ClientScene.RegisterSystemHandlers(this, localClient);
			this.RegisterHandlerSafe(14, new NetworkMessageDelegate(this.OnCRC));
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006D94 File Offset: 0x00004F94
		private void OnCRC(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<CRCMessage>(NetworkClient.s_CRCMessage);
			NetworkCRC.Validate(NetworkClient.s_CRCMessage.scripts, this.numChannels);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006DB8 File Offset: 0x00004FB8
		public void RegisterHandler(short msgType, NetworkMessageDelegate handler)
		{
			this.m_MessageHandlers.RegisterHandler(msgType, handler);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006DC8 File Offset: 0x00004FC8
		public void RegisterHandlerSafe(short msgType, NetworkMessageDelegate handler)
		{
			this.m_MessageHandlers.RegisterHandlerSafe(msgType, handler);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006DD8 File Offset: 0x00004FD8
		internal static void AddClient(NetworkClient client)
		{
			NetworkClient.s_Clients.Add(client);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006DE8 File Offset: 0x00004FE8
		internal static bool RemoveClient(NetworkClient client)
		{
			return NetworkClient.s_Clients.Remove(client);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006DF8 File Offset: 0x00004FF8
		internal static void UpdateClients()
		{
			for (int i = 0; i < NetworkClient.s_Clients.Count; i++)
			{
				if (NetworkClient.s_Clients[i] != null)
				{
					NetworkClient.s_Clients[i].Update();
				}
				else
				{
					NetworkClient.s_Clients.RemoveAt(i);
				}
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006E50 File Offset: 0x00005050
		internal static void SetActive(bool state)
		{
			if (!NetworkClient.s_IsActive && state)
			{
				NetworkTransport.Init();
			}
			NetworkClient.s_IsActive = state;
		}

		// Token: 0x04000095 RID: 149
		private const int k_MaxEventsPerFrame = 500;

		// Token: 0x04000096 RID: 150
		private Type m_NetworkConnectionClass = typeof(NetworkConnection);

		// Token: 0x04000097 RID: 151
		private static List<NetworkClient> s_Clients = new List<NetworkClient>();

		// Token: 0x04000098 RID: 152
		private static bool s_IsActive;

		// Token: 0x04000099 RID: 153
		private HostTopology m_HostTopology;

		// Token: 0x0400009A RID: 154
		private bool m_UseSimulator;

		// Token: 0x0400009B RID: 155
		private int m_SimulatedLatency;

		// Token: 0x0400009C RID: 156
		private float m_PacketLoss;

		// Token: 0x0400009D RID: 157
		private string m_ServerIp = string.Empty;

		// Token: 0x0400009E RID: 158
		private int m_ServerPort;

		// Token: 0x0400009F RID: 159
		private int m_ClientId = -1;

		// Token: 0x040000A0 RID: 160
		private int m_ClientConnectionId = -1;

		// Token: 0x040000A1 RID: 161
		private int m_StatResetTime;

		// Token: 0x040000A2 RID: 162
		private EndPoint m_RemoteEndPoint;

		// Token: 0x040000A3 RID: 163
		private static CRCMessage s_CRCMessage = new CRCMessage();

		// Token: 0x040000A4 RID: 164
		private NetworkMessageHandlers m_MessageHandlers = new NetworkMessageHandlers();

		// Token: 0x040000A5 RID: 165
		protected NetworkConnection m_Connection;

		// Token: 0x040000A6 RID: 166
		private byte[] m_MsgBuffer;

		// Token: 0x040000A7 RID: 167
		private NetworkReader m_MsgReader;

		// Token: 0x040000A8 RID: 168
		protected NetworkClient.ConnectState m_AsyncConnect;

		// Token: 0x040000A9 RID: 169
		private string m_RequestedServerHost = string.Empty;

		// Token: 0x02000017 RID: 23
		protected enum ConnectState
		{
			// Token: 0x040000AB RID: 171
			None,
			// Token: 0x040000AC RID: 172
			Resolving,
			// Token: 0x040000AD RID: 173
			Resolved,
			// Token: 0x040000AE RID: 174
			Connecting,
			// Token: 0x040000AF RID: 175
			Connected,
			// Token: 0x040000B0 RID: 176
			Disconnected,
			// Token: 0x040000B1 RID: 177
			Failed
		}
	}
}
