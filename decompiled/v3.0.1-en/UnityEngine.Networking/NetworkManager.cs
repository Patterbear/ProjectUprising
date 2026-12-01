using System;
using System.Collections.Generic;
using System.Net;
using UnityEngine.Networking.Match;
using UnityEngine.Networking.NetworkSystem;
using UnityEngine.Networking.Types;
using UnityEngine.SceneManagement;

namespace UnityEngine.Networking
{
	// Token: 0x02000023 RID: 35
	[AddComponentMenu("Network/NetworkManager")]
	public class NetworkManager : MonoBehaviour
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000B554 File Offset: 0x00009754
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000B55C File Offset: 0x0000975C
		public int networkPort
		{
			get
			{
				return this.m_NetworkPort;
			}
			set
			{
				this.m_NetworkPort = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000B568 File Offset: 0x00009768
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000B570 File Offset: 0x00009770
		public bool serverBindToIP
		{
			get
			{
				return this.m_ServerBindToIP;
			}
			set
			{
				this.m_ServerBindToIP = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000B57C File Offset: 0x0000977C
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000B584 File Offset: 0x00009784
		public string serverBindAddress
		{
			get
			{
				return this.m_ServerBindAddress;
			}
			set
			{
				this.m_ServerBindAddress = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000B590 File Offset: 0x00009790
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000B598 File Offset: 0x00009798
		public string networkAddress
		{
			get
			{
				return this.m_NetworkAddress;
			}
			set
			{
				this.m_NetworkAddress = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000B5A4 File Offset: 0x000097A4
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000B5AC File Offset: 0x000097AC
		public bool dontDestroyOnLoad
		{
			get
			{
				return this.m_DontDestroyOnLoad;
			}
			set
			{
				this.m_DontDestroyOnLoad = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B5B8 File Offset: 0x000097B8
		// (set) Token: 0x060001EB RID: 491 RVA: 0x0000B5C0 File Offset: 0x000097C0
		public bool runInBackground
		{
			get
			{
				return this.m_RunInBackground;
			}
			set
			{
				this.m_RunInBackground = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000B5CC File Offset: 0x000097CC
		// (set) Token: 0x060001ED RID: 493 RVA: 0x0000B5D4 File Offset: 0x000097D4
		public bool scriptCRCCheck
		{
			get
			{
				return this.m_ScriptCRCCheck;
			}
			set
			{
				this.m_ScriptCRCCheck = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001EE RID: 494 RVA: 0x0000B5E0 File Offset: 0x000097E0
		// (set) Token: 0x060001EF RID: 495 RVA: 0x0000B5E4 File Offset: 0x000097E4
		[Obsolete("moved to NetworkMigrationManager")]
		public bool sendPeerInfo
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000B5E8 File Offset: 0x000097E8
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000B5F0 File Offset: 0x000097F0
		public float maxDelay
		{
			get
			{
				return this.m_MaxDelay;
			}
			set
			{
				this.m_MaxDelay = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000B5FC File Offset: 0x000097FC
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000B604 File Offset: 0x00009804
		public LogFilter.FilterLevel logLevel
		{
			get
			{
				return this.m_LogLevel;
			}
			set
			{
				this.m_LogLevel = value;
				LogFilter.currentLogLevel = (int)value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000B614 File Offset: 0x00009814
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000B61C File Offset: 0x0000981C
		public GameObject playerPrefab
		{
			get
			{
				return this.m_PlayerPrefab;
			}
			set
			{
				this.m_PlayerPrefab = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000B628 File Offset: 0x00009828
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000B630 File Offset: 0x00009830
		public bool autoCreatePlayer
		{
			get
			{
				return this.m_AutoCreatePlayer;
			}
			set
			{
				this.m_AutoCreatePlayer = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000B63C File Offset: 0x0000983C
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000B644 File Offset: 0x00009844
		public PlayerSpawnMethod playerSpawnMethod
		{
			get
			{
				return this.m_PlayerSpawnMethod;
			}
			set
			{
				this.m_PlayerSpawnMethod = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000B650 File Offset: 0x00009850
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000B658 File Offset: 0x00009858
		public string offlineScene
		{
			get
			{
				return this.m_OfflineScene;
			}
			set
			{
				this.m_OfflineScene = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000B664 File Offset: 0x00009864
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000B66C File Offset: 0x0000986C
		public string onlineScene
		{
			get
			{
				return this.m_OnlineScene;
			}
			set
			{
				this.m_OnlineScene = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000B678 File Offset: 0x00009878
		public List<GameObject> spawnPrefabs
		{
			get
			{
				return this.m_SpawnPrefabs;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000B680 File Offset: 0x00009880
		public List<Transform> startPositions
		{
			get
			{
				return NetworkManager.s_StartPositions;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000B688 File Offset: 0x00009888
		// (set) Token: 0x06000201 RID: 513 RVA: 0x0000B690 File Offset: 0x00009890
		public bool customConfig
		{
			get
			{
				return this.m_CustomConfig;
			}
			set
			{
				this.m_CustomConfig = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000B69C File Offset: 0x0000989C
		public ConnectionConfig connectionConfig
		{
			get
			{
				if (this.m_ConnectionConfig == null)
				{
					this.m_ConnectionConfig = new ConnectionConfig();
				}
				return this.m_ConnectionConfig;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000B6BC File Offset: 0x000098BC
		public GlobalConfig globalConfig
		{
			get
			{
				if (this.m_GlobalConfig == null)
				{
					this.m_GlobalConfig = new GlobalConfig();
				}
				return this.m_GlobalConfig;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000B6DC File Offset: 0x000098DC
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000B6E4 File Offset: 0x000098E4
		public int maxConnections
		{
			get
			{
				return this.m_MaxConnections;
			}
			set
			{
				this.m_MaxConnections = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000B6F0 File Offset: 0x000098F0
		public List<QosType> channels
		{
			get
			{
				return this.m_Channels;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000B6F8 File Offset: 0x000098F8
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000B700 File Offset: 0x00009900
		public EndPoint secureTunnelEndpoint
		{
			get
			{
				return this.m_EndPoint;
			}
			set
			{
				this.m_EndPoint = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000B70C File Offset: 0x0000990C
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000B714 File Offset: 0x00009914
		public bool useWebSockets
		{
			get
			{
				return this.m_UseWebSockets;
			}
			set
			{
				this.m_UseWebSockets = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000B720 File Offset: 0x00009920
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000B728 File Offset: 0x00009928
		public bool useSimulator
		{
			get
			{
				return this.m_UseSimulator;
			}
			set
			{
				this.m_UseSimulator = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000B734 File Offset: 0x00009934
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000B73C File Offset: 0x0000993C
		public int simulatedLatency
		{
			get
			{
				return this.m_SimulatedLatency;
			}
			set
			{
				this.m_SimulatedLatency = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000B748 File Offset: 0x00009948
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000B750 File Offset: 0x00009950
		public float packetLossPercentage
		{
			get
			{
				return this.m_PacketLossPercentage;
			}
			set
			{
				this.m_PacketLossPercentage = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000B75C File Offset: 0x0000995C
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000B764 File Offset: 0x00009964
		public string matchHost
		{
			get
			{
				return this.m_MatchHost;
			}
			set
			{
				this.m_MatchHost = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000B770 File Offset: 0x00009970
		// (set) Token: 0x06000214 RID: 532 RVA: 0x0000B778 File Offset: 0x00009978
		public int matchPort
		{
			get
			{
				return this.m_MatchPort;
			}
			set
			{
				this.m_MatchPort = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000B784 File Offset: 0x00009984
		// (set) Token: 0x06000216 RID: 534 RVA: 0x0000B78C File Offset: 0x0000998C
		public bool clientLoadedScene
		{
			get
			{
				return this.m_ClientLoadedScene;
			}
			set
			{
				this.m_ClientLoadedScene = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000B798 File Offset: 0x00009998
		public NetworkMigrationManager migrationManager
		{
			get
			{
				return this.m_MigrationManager;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000B7A0 File Offset: 0x000099A0
		public int numPlayers
		{
			get
			{
				int num = 0;
				foreach (NetworkConnection networkConnection in NetworkServer.connections)
				{
					if (networkConnection != null)
					{
						foreach (PlayerController playerController in networkConnection.playerControllers)
						{
							if (playerController.IsValid)
							{
								num++;
							}
						}
					}
				}
				return num;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000B850 File Offset: 0x00009A50
		private void Awake()
		{
			this.InitializeSingleton();
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000B858 File Offset: 0x00009A58
		private void InitializeSingleton()
		{
			if (NetworkManager.singleton != null && NetworkManager.singleton == this)
			{
				return;
			}
			LogFilter.currentLogLevel = (int)this.m_LogLevel;
			if (this.m_DontDestroyOnLoad)
			{
				if (NetworkManager.singleton != null)
				{
					if (LogFilter.logDev)
					{
						Debug.Log("Multiple NetworkManagers detected in the scene. Only one NetworkManager can exist at a time. The duplicate NetworkManager will not be used.");
					}
					Object.Destroy(base.gameObject);
					return;
				}
				if (LogFilter.logDev)
				{
					Debug.Log("NetworkManager created singleton (DontDestroyOnLoad)");
				}
				NetworkManager.singleton = this;
				Object.DontDestroyOnLoad(base.gameObject);
			}
			else
			{
				if (LogFilter.logDev)
				{
					Debug.Log("NetworkManager created singleton (ForScene)");
				}
				NetworkManager.singleton = this;
			}
			if (this.m_NetworkAddress != string.Empty)
			{
				NetworkManager.s_Address = this.m_NetworkAddress;
			}
			else if (NetworkManager.s_Address != string.Empty)
			{
				this.m_NetworkAddress = NetworkManager.s_Address;
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000B954 File Offset: 0x00009B54
		private void OnValidate()
		{
			if (this.m_SimulatedLatency < 1)
			{
				this.m_SimulatedLatency = 1;
			}
			if (this.m_SimulatedLatency > 500)
			{
				this.m_SimulatedLatency = 500;
			}
			if (this.m_PacketLossPercentage < 0f)
			{
				this.m_PacketLossPercentage = 0f;
			}
			if (this.m_PacketLossPercentage > 99f)
			{
				this.m_PacketLossPercentage = 99f;
			}
			if (this.m_MaxConnections <= 0)
			{
				this.m_MaxConnections = 1;
			}
			if (this.m_MaxConnections > 32000)
			{
				this.m_MaxConnections = 32000;
			}
			if (this.m_PlayerPrefab != null && this.m_PlayerPrefab.GetComponent<NetworkIdentity>() == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkManager - playerPrefab must have a NetworkIdentity.");
				}
				this.m_PlayerPrefab = null;
			}
			if (this.m_ConnectionConfig.MinUpdateTimeout <= 0U)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkManager MinUpdateTimeout cannot be zero or less. The value will be reset to 1 millisecond");
				}
				this.m_ConnectionConfig.MinUpdateTimeout = 1U;
			}
			if (this.m_GlobalConfig != null && this.m_GlobalConfig.ThreadAwakeTimeout <= 0U)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkManager ThreadAwakeTimeout cannot be zero or less. The value will be reset to 1 millisecond");
				}
				this.m_GlobalConfig.ThreadAwakeTimeout = 1U;
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000BAA4 File Offset: 0x00009CA4
		internal void RegisterServerMessages()
		{
			NetworkServer.RegisterHandler(32, new NetworkMessageDelegate(this.OnServerConnectInternal));
			NetworkServer.RegisterHandler(33, new NetworkMessageDelegate(this.OnServerDisconnectInternal));
			NetworkServer.RegisterHandler(35, new NetworkMessageDelegate(this.OnServerReadyMessageInternal));
			NetworkServer.RegisterHandler(37, new NetworkMessageDelegate(this.OnServerAddPlayerMessageInternal));
			NetworkServer.RegisterHandler(38, new NetworkMessageDelegate(this.OnServerRemovePlayerMessageInternal));
			NetworkServer.RegisterHandler(34, new NetworkMessageDelegate(this.OnServerErrorInternal));
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000BB24 File Offset: 0x00009D24
		public void SetupMigrationManager(NetworkMigrationManager man)
		{
			this.m_MigrationManager = man;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000BB30 File Offset: 0x00009D30
		public bool StartServer(ConnectionConfig config, int maxConnections)
		{
			return this.StartServer(null, config, maxConnections);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000BB3C File Offset: 0x00009D3C
		public bool StartServer()
		{
			return this.StartServer(null);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000BB48 File Offset: 0x00009D48
		public bool StartServer(MatchInfo info)
		{
			return this.StartServer(info, null, -1);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000BB54 File Offset: 0x00009D54
		private bool StartServer(MatchInfo info, ConnectionConfig config, int maxConnections)
		{
			this.InitializeSingleton();
			this.OnStartServer();
			if (this.m_RunInBackground)
			{
				Application.runInBackground = true;
			}
			NetworkCRC.scriptCRCCheck = this.scriptCRCCheck;
			NetworkServer.useWebSockets = this.m_UseWebSockets;
			if (this.m_GlobalConfig != null)
			{
				NetworkTransport.Init(this.m_GlobalConfig);
			}
			if (this.m_CustomConfig && this.m_ConnectionConfig != null && config == null)
			{
				this.m_ConnectionConfig.Channels.Clear();
				foreach (QosType value in this.m_Channels)
				{
					this.m_ConnectionConfig.AddChannel(value);
				}
				NetworkServer.Configure(this.m_ConnectionConfig, this.m_MaxConnections);
			}
			if (config != null)
			{
				NetworkServer.Configure(config, maxConnections);
			}
			if (info != null)
			{
				if (!NetworkServer.Listen(info, this.m_NetworkPort))
				{
					if (LogFilter.logError)
					{
						Debug.LogError("StartServer listen failed.");
					}
					return false;
				}
			}
			else if (this.m_ServerBindToIP && !string.IsNullOrEmpty(this.m_ServerBindAddress))
			{
				if (!NetworkServer.Listen(this.m_ServerBindAddress, this.m_NetworkPort))
				{
					if (LogFilter.logError)
					{
						Debug.LogError("StartServer listen on " + this.m_ServerBindAddress + " failed.");
					}
					return false;
				}
			}
			else if (!NetworkServer.Listen(this.m_NetworkPort))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("StartServer listen failed.");
				}
				return false;
			}
			this.RegisterServerMessages();
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager StartServer port:" + this.m_NetworkPort);
			}
			this.isNetworkActive = true;
			string name = SceneManager.GetSceneAt(0).name;
			if (this.m_OnlineScene != string.Empty && this.m_OnlineScene != name && this.m_OnlineScene != this.m_OfflineScene)
			{
				this.ServerChangeScene(this.m_OnlineScene);
			}
			else
			{
				NetworkServer.SpawnObjects();
			}
			return true;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000BD94 File Offset: 0x00009F94
		internal void RegisterClientMessages(NetworkClient client)
		{
			client.RegisterHandler(32, new NetworkMessageDelegate(this.OnClientConnectInternal));
			client.RegisterHandler(33, new NetworkMessageDelegate(this.OnClientDisconnectInternal));
			client.RegisterHandler(36, new NetworkMessageDelegate(this.OnClientNotReadyMessageInternal));
			client.RegisterHandler(34, new NetworkMessageDelegate(this.OnClientErrorInternal));
			client.RegisterHandler(39, new NetworkMessageDelegate(this.OnClientSceneInternal));
			if (this.m_PlayerPrefab != null)
			{
				ClientScene.RegisterPrefab(this.m_PlayerPrefab);
			}
			foreach (GameObject gameObject in this.m_SpawnPrefabs)
			{
				if (gameObject != null)
				{
					ClientScene.RegisterPrefab(gameObject);
				}
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000BE7C File Offset: 0x0000A07C
		public void UseExternalClient(NetworkClient externalClient)
		{
			if (this.m_RunInBackground)
			{
				Application.runInBackground = true;
			}
			if (externalClient != null)
			{
				this.client = externalClient;
				this.isNetworkActive = true;
				this.RegisterClientMessages(this.client);
				this.OnStartClient(this.client);
			}
			else
			{
				this.OnStopClient();
				ClientScene.DestroyAllClientObjects();
				ClientScene.HandleClientDisconnect(this.client.connection);
				this.client = null;
				if (this.m_OfflineScene != string.Empty)
				{
					this.ClientChangeScene(this.m_OfflineScene, false);
				}
			}
			NetworkManager.s_Address = this.m_NetworkAddress;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000BF1C File Offset: 0x0000A11C
		public NetworkClient StartClient(MatchInfo info, ConnectionConfig config)
		{
			this.InitializeSingleton();
			this.matchInfo = info;
			if (this.m_RunInBackground)
			{
				Application.runInBackground = true;
			}
			this.isNetworkActive = true;
			if (this.m_GlobalConfig != null)
			{
				NetworkTransport.Init(this.m_GlobalConfig);
			}
			this.client = new NetworkClient();
			if (config != null)
			{
				if (config.UsePlatformSpecificProtocols && Application.platform != RuntimePlatform.PS4)
				{
					throw new ArgumentOutOfRangeException("Platform specific protocols are not supported on this platform");
				}
				this.client.Configure(config, 1);
			}
			else if (this.m_CustomConfig && this.m_ConnectionConfig != null)
			{
				this.m_ConnectionConfig.Channels.Clear();
				foreach (QosType value in this.m_Channels)
				{
					this.m_ConnectionConfig.AddChannel(value);
				}
				if (this.m_ConnectionConfig.UsePlatformSpecificProtocols && Application.platform != RuntimePlatform.PS4)
				{
					throw new ArgumentOutOfRangeException("Platform specific protocols are not supported on this platform");
				}
				this.client.Configure(this.m_ConnectionConfig, this.m_MaxConnections);
			}
			this.RegisterClientMessages(this.client);
			if (this.matchInfo != null)
			{
				if (LogFilter.logDebug)
				{
					Debug.Log("NetworkManager StartClient match: " + this.matchInfo);
				}
				this.client.Connect(this.matchInfo);
			}
			else if (this.m_EndPoint != null)
			{
				if (LogFilter.logDebug)
				{
					Debug.Log("NetworkManager StartClient using provided SecureTunnel");
				}
				this.client.Connect(this.m_EndPoint);
			}
			else
			{
				if (string.IsNullOrEmpty(this.m_NetworkAddress))
				{
					if (LogFilter.logError)
					{
						Debug.LogError("Must set the Network Address field in the manager");
					}
					return null;
				}
				if (LogFilter.logDebug)
				{
					Debug.Log(string.Concat(new object[]
					{
						"NetworkManager StartClient address:",
						this.m_NetworkAddress,
						" port:",
						this.m_NetworkPort
					}));
				}
				if (this.m_UseSimulator)
				{
					this.client.ConnectWithSimulator(this.m_NetworkAddress, this.m_NetworkPort, this.m_SimulatedLatency, this.m_PacketLossPercentage);
				}
				else
				{
					this.client.Connect(this.m_NetworkAddress, this.m_NetworkPort);
				}
			}
			if (this.m_MigrationManager != null)
			{
				this.m_MigrationManager.Initialize(this.client, this.matchInfo);
			}
			this.OnStartClient(this.client);
			NetworkManager.s_Address = this.m_NetworkAddress;
			return this.client;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		public NetworkClient StartClient(MatchInfo matchInfo)
		{
			return this.StartClient(matchInfo, null);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		public NetworkClient StartClient()
		{
			return this.StartClient(null, null);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		public virtual NetworkClient StartHost(ConnectionConfig config, int maxConnections)
		{
			this.OnStartHost();
			if (this.StartServer(config, maxConnections))
			{
				NetworkClient networkClient = this.ConnectLocalClient();
				this.OnServerConnect(networkClient.connection);
				this.OnStartClient(networkClient);
				return networkClient;
			}
			return null;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000C234 File Offset: 0x0000A434
		public virtual NetworkClient StartHost(MatchInfo info)
		{
			this.OnStartHost();
			this.matchInfo = info;
			if (this.StartServer(info))
			{
				NetworkClient networkClient = this.ConnectLocalClient();
				this.OnServerConnect(networkClient.connection);
				this.OnStartClient(networkClient);
				return networkClient;
			}
			return null;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000C278 File Offset: 0x0000A478
		public virtual NetworkClient StartHost()
		{
			this.OnStartHost();
			if (this.StartServer())
			{
				NetworkClient networkClient = this.ConnectLocalClient();
				this.OnServerConnect(networkClient.connection);
				this.OnStartClient(networkClient);
				return networkClient;
			}
			return null;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000C2B4 File Offset: 0x0000A4B4
		private NetworkClient ConnectLocalClient()
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager StartHost port:" + this.m_NetworkPort);
			}
			this.m_NetworkAddress = "localhost";
			this.client = ClientScene.ConnectLocalServer();
			this.RegisterClientMessages(this.client);
			if (this.m_MigrationManager != null)
			{
				this.m_MigrationManager.Initialize(this.client, this.matchInfo);
			}
			return this.client;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000C338 File Offset: 0x0000A538
		public void StopHost()
		{
			bool active = NetworkServer.active;
			this.OnStopHost();
			this.StopServer();
			this.StopClient();
			if (this.m_MigrationManager != null && active)
			{
				this.m_MigrationManager.LostHostOnHost();
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000C380 File Offset: 0x0000A580
		public void StopServer()
		{
			if (!NetworkServer.active)
			{
				return;
			}
			this.OnStopServer();
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager StopServer");
			}
			this.isNetworkActive = false;
			NetworkServer.Shutdown();
			this.StopMatchMaker();
			if (this.m_OfflineScene != string.Empty)
			{
				this.ServerChangeScene(this.m_OfflineScene);
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000C3E8 File Offset: 0x0000A5E8
		public void StopClient()
		{
			this.OnStopClient();
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager StopClient");
			}
			this.isNetworkActive = false;
			if (this.client != null)
			{
				this.client.Disconnect();
				this.client.Shutdown();
				this.client = null;
			}
			this.StopMatchMaker();
			ClientScene.DestroyAllClientObjects();
			if (this.m_OfflineScene != string.Empty)
			{
				this.ClientChangeScene(this.m_OfflineScene, false);
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000C46C File Offset: 0x0000A66C
		public virtual void ServerChangeScene(string newSceneName)
		{
			if (string.IsNullOrEmpty(newSceneName))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ServerChangeScene empty scene name");
				}
				return;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log("ServerChangeScene " + newSceneName);
			}
			NetworkServer.SetAllClientsNotReady();
			NetworkManager.networkSceneName = newSceneName;
			NetworkManager.s_LoadingSceneAsync = SceneManager.LoadSceneAsync(newSceneName);
			StringMessage msg = new StringMessage(NetworkManager.networkSceneName);
			NetworkServer.SendToAll(39, msg);
			NetworkManager.s_StartPositionIndex = 0;
			NetworkManager.s_StartPositions.Clear();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000C4F0 File Offset: 0x0000A6F0
		internal void ClientChangeScene(string newSceneName, bool forceReload)
		{
			if (string.IsNullOrEmpty(newSceneName))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("ClientChangeScene empty scene name");
				}
				return;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log("ClientChangeScene newSceneName:" + newSceneName + " networkSceneName:" + NetworkManager.networkSceneName);
			}
			if (newSceneName == NetworkManager.networkSceneName)
			{
				if (this.m_MigrationManager != null)
				{
					this.FinishLoadScene();
					return;
				}
				if (!forceReload)
				{
					this.FinishLoadScene();
					return;
				}
			}
			NetworkManager.s_LoadingSceneAsync = SceneManager.LoadSceneAsync(newSceneName);
			NetworkManager.networkSceneName = newSceneName;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000C588 File Offset: 0x0000A788
		private void FinishLoadScene()
		{
			if (this.client != null)
			{
				if (NetworkManager.s_ClientReadyConnection != null)
				{
					this.m_ClientLoadedScene = true;
					this.OnClientConnect(NetworkManager.s_ClientReadyConnection);
					NetworkManager.s_ClientReadyConnection = null;
				}
			}
			else if (LogFilter.logDev)
			{
				Debug.Log("FinishLoadScene client is null");
			}
			if (NetworkServer.active)
			{
				NetworkServer.SpawnObjects();
				this.OnServerSceneChanged(NetworkManager.networkSceneName);
			}
			if (this.IsClientConnected() && this.client != null)
			{
				this.RegisterClientMessages(this.client);
				this.OnClientSceneChanged(this.client.connection);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000C62C File Offset: 0x0000A82C
		internal static void UpdateScene()
		{
			if (NetworkManager.singleton == null)
			{
				return;
			}
			if (NetworkManager.s_LoadingSceneAsync == null)
			{
				return;
			}
			if (!NetworkManager.s_LoadingSceneAsync.isDone)
			{
				return;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log("ClientChangeScene done readyCon:" + NetworkManager.s_ClientReadyConnection);
			}
			NetworkManager.singleton.FinishLoadScene();
			NetworkManager.s_LoadingSceneAsync.allowSceneActivation = true;
			NetworkManager.s_LoadingSceneAsync = null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000C6A0 File Offset: 0x0000A8A0
		private void OnDestroy()
		{
			if (LogFilter.logDev)
			{
				Debug.Log("NetworkManager destroyed");
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000C6B8 File Offset: 0x0000A8B8
		public static void RegisterStartPosition(Transform start)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("RegisterStartPosition:" + start);
			}
			NetworkManager.s_StartPositions.Add(start);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000C6E0 File Offset: 0x0000A8E0
		public static void UnRegisterStartPosition(Transform start)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("UnRegisterStartPosition:" + start);
			}
			NetworkManager.s_StartPositions.Remove(start);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000C708 File Offset: 0x0000A908
		public bool IsClientConnected()
		{
			return this.client != null && this.client.isConnected;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000C724 File Offset: 0x0000A924
		public static void Shutdown()
		{
			if (NetworkManager.singleton == null)
			{
				return;
			}
			NetworkManager.s_StartPositions.Clear();
			NetworkManager.s_StartPositionIndex = 0;
			NetworkManager.s_ClientReadyConnection = null;
			NetworkManager.singleton.StopHost();
			NetworkManager.singleton = null;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000C760 File Offset: 0x0000A960
		internal void OnServerConnectInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnServerConnectInternal");
			}
			netMsg.conn.SetMaxDelay(this.m_MaxDelay);
			if (NetworkManager.networkSceneName != string.Empty && NetworkManager.networkSceneName != this.m_OfflineScene)
			{
				StringMessage msg = new StringMessage(NetworkManager.networkSceneName);
				netMsg.conn.Send(39, msg);
			}
			if (this.m_MigrationManager != null)
			{
				this.m_MigrationManager.SendPeerInfo();
			}
			this.OnServerConnect(netMsg.conn);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000C800 File Offset: 0x0000AA00
		internal void OnServerDisconnectInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnServerDisconnectInternal");
			}
			if (this.m_MigrationManager != null)
			{
				this.m_MigrationManager.SendPeerInfo();
			}
			this.OnServerDisconnect(netMsg.conn);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000C840 File Offset: 0x0000AA40
		internal void OnServerReadyMessageInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnServerReadyMessageInternal");
			}
			this.OnServerReady(netMsg.conn);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000C864 File Offset: 0x0000AA64
		internal void OnServerAddPlayerMessageInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnServerAddPlayerMessageInternal");
			}
			netMsg.ReadMessage<AddPlayerMessage>(NetworkManager.s_AddPlayerMessage);
			if (NetworkManager.s_AddPlayerMessage.msgSize != 0)
			{
				NetworkReader extraMessageReader = new NetworkReader(NetworkManager.s_AddPlayerMessage.msgData);
				this.OnServerAddPlayer(netMsg.conn, NetworkManager.s_AddPlayerMessage.playerControllerId, extraMessageReader);
			}
			else
			{
				this.OnServerAddPlayer(netMsg.conn, NetworkManager.s_AddPlayerMessage.playerControllerId);
			}
			if (this.m_MigrationManager != null)
			{
				this.m_MigrationManager.SendPeerInfo();
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000C900 File Offset: 0x0000AB00
		internal void OnServerRemovePlayerMessageInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnServerRemovePlayerMessageInternal");
			}
			netMsg.ReadMessage<RemovePlayerMessage>(NetworkManager.s_RemovePlayerMessage);
			PlayerController player;
			netMsg.conn.GetPlayerController(NetworkManager.s_RemovePlayerMessage.playerControllerId, out player);
			this.OnServerRemovePlayer(netMsg.conn, player);
			netMsg.conn.RemovePlayerController(NetworkManager.s_RemovePlayerMessage.playerControllerId);
			if (this.m_MigrationManager != null)
			{
				this.m_MigrationManager.SendPeerInfo();
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000C984 File Offset: 0x0000AB84
		internal void OnServerErrorInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnServerErrorInternal");
			}
			netMsg.ReadMessage<ErrorMessage>(NetworkManager.s_ErrorMessage);
			this.OnServerError(netMsg.conn, NetworkManager.s_ErrorMessage.errorCode);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000C9BC File Offset: 0x0000ABBC
		internal void OnClientConnectInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnClientConnectInternal");
			}
			netMsg.conn.SetMaxDelay(this.m_MaxDelay);
			string name = SceneManager.GetSceneAt(0).name;
			if (string.IsNullOrEmpty(this.m_OnlineScene) || this.m_OnlineScene == this.m_OfflineScene || name == this.m_OnlineScene)
			{
				this.m_ClientLoadedScene = false;
				this.OnClientConnect(netMsg.conn);
			}
			else
			{
				NetworkManager.s_ClientReadyConnection = netMsg.conn;
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000CA58 File Offset: 0x0000AC58
		internal void OnClientDisconnectInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnClientDisconnectInternal");
			}
			if (this.m_MigrationManager != null && this.m_MigrationManager.LostHostOnClient(netMsg.conn))
			{
				return;
			}
			if (this.m_OfflineScene != string.Empty)
			{
				this.ClientChangeScene(this.m_OfflineScene, false);
			}
			this.OnClientDisconnect(netMsg.conn);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
		internal void OnClientNotReadyMessageInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnClientNotReadyMessageInternal");
			}
			ClientScene.SetNotReady();
			this.OnClientNotReady(netMsg.conn);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
		internal void OnClientErrorInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnClientErrorInternal");
			}
			netMsg.ReadMessage<ErrorMessage>(NetworkManager.s_ErrorMessage);
			this.OnClientError(netMsg.conn, NetworkManager.s_ErrorMessage.errorCode);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000CB30 File Offset: 0x0000AD30
		internal void OnClientSceneInternal(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager:OnClientSceneInternal");
			}
			string newSceneName = netMsg.reader.ReadString();
			if (this.IsClientConnected() && !NetworkServer.active)
			{
				this.ClientChangeScene(newSceneName, true);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000CB7C File Offset: 0x0000AD7C
		public virtual void OnServerConnect(NetworkConnection conn)
		{
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000CB80 File Offset: 0x0000AD80
		public virtual void OnServerDisconnect(NetworkConnection conn)
		{
			NetworkServer.DestroyPlayersForConnection(conn);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000CB88 File Offset: 0x0000AD88
		public virtual void OnServerReady(NetworkConnection conn)
		{
			if (conn.playerControllers.Count == 0 && LogFilter.logDebug)
			{
				Debug.Log("Ready with no player object");
			}
			NetworkServer.SetClientReady(conn);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
		public virtual void OnServerAddPlayer(NetworkConnection conn, short playerControllerId, NetworkReader extraMessageReader)
		{
			this.OnServerAddPlayerInternal(conn, playerControllerId);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000CBC0 File Offset: 0x0000ADC0
		public virtual void OnServerAddPlayer(NetworkConnection conn, short playerControllerId)
		{
			this.OnServerAddPlayerInternal(conn, playerControllerId);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		private void OnServerAddPlayerInternal(NetworkConnection conn, short playerControllerId)
		{
			if (this.m_PlayerPrefab == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("The PlayerPrefab is empty on the NetworkManager. Please setup a PlayerPrefab object.");
				}
				return;
			}
			if (this.m_PlayerPrefab.GetComponent<NetworkIdentity>() == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("The PlayerPrefab does not have a NetworkIdentity. Please add a NetworkIdentity to the player prefab.");
				}
				return;
			}
			if ((int)playerControllerId < conn.playerControllers.Count && conn.playerControllers[(int)playerControllerId].IsValid && conn.playerControllers[(int)playerControllerId].gameObject != null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("There is already a player at that playerControllerId for this connections.");
				}
				return;
			}
			Transform startPosition = this.GetStartPosition();
			GameObject player;
			if (startPosition != null)
			{
				player = (GameObject)Object.Instantiate(this.m_PlayerPrefab, startPosition.position, startPosition.rotation);
			}
			else
			{
				player = (GameObject)Object.Instantiate(this.m_PlayerPrefab, Vector3.zero, Quaternion.identity);
			}
			NetworkServer.AddPlayerForConnection(conn, player, playerControllerId);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000CCDC File Offset: 0x0000AEDC
		public Transform GetStartPosition()
		{
			if (NetworkManager.s_StartPositions.Count > 0)
			{
				for (int i = NetworkManager.s_StartPositions.Count - 1; i >= 0; i--)
				{
					if (NetworkManager.s_StartPositions[i] == null)
					{
						NetworkManager.s_StartPositions.RemoveAt(i);
					}
				}
			}
			if (this.m_PlayerSpawnMethod == PlayerSpawnMethod.Random && NetworkManager.s_StartPositions.Count > 0)
			{
				int index = Random.Range(0, NetworkManager.s_StartPositions.Count);
				return NetworkManager.s_StartPositions[index];
			}
			if (this.m_PlayerSpawnMethod == PlayerSpawnMethod.RoundRobin && NetworkManager.s_StartPositions.Count > 0)
			{
				if (NetworkManager.s_StartPositionIndex >= NetworkManager.s_StartPositions.Count)
				{
					NetworkManager.s_StartPositionIndex = 0;
				}
				Transform result = NetworkManager.s_StartPositions[NetworkManager.s_StartPositionIndex];
				NetworkManager.s_StartPositionIndex++;
				return result;
			}
			return null;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		public virtual void OnServerRemovePlayer(NetworkConnection conn, PlayerController player)
		{
			if (player.gameObject != null)
			{
				NetworkServer.Destroy(player.gameObject);
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000CDE4 File Offset: 0x0000AFE4
		public virtual void OnServerError(NetworkConnection conn, int errorCode)
		{
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		public virtual void OnServerSceneChanged(string sceneName)
		{
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000CDEC File Offset: 0x0000AFEC
		public virtual void OnClientConnect(NetworkConnection conn)
		{
			if (!this.clientLoadedScene)
			{
				ClientScene.Ready(conn);
				if (this.m_AutoCreatePlayer)
				{
					ClientScene.AddPlayer(0);
				}
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000CE14 File Offset: 0x0000B014
		public virtual void OnClientDisconnect(NetworkConnection conn)
		{
			this.StopClient();
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000CE1C File Offset: 0x0000B01C
		public virtual void OnClientError(NetworkConnection conn, int errorCode)
		{
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000CE20 File Offset: 0x0000B020
		public virtual void OnClientNotReady(NetworkConnection conn)
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000CE24 File Offset: 0x0000B024
		public virtual void OnClientSceneChanged(NetworkConnection conn)
		{
			ClientScene.Ready(conn);
			if (!this.m_AutoCreatePlayer)
			{
				return;
			}
			bool flag = ClientScene.localPlayers.Count == 0;
			bool flag2 = false;
			foreach (PlayerController playerController in ClientScene.localPlayers)
			{
				if (playerController.gameObject != null)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				flag = true;
			}
			if (flag)
			{
				ClientScene.AddPlayer(0);
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000CEC8 File Offset: 0x0000B0C8
		public void StartMatchMaker()
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager StartMatchMaker");
			}
			this.SetMatchHost(this.m_MatchHost, this.m_MatchPort, true);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000CEF4 File Offset: 0x0000B0F4
		public void StopMatchMaker()
		{
			if (this.matchMaker != null)
			{
				Object.Destroy(this.matchMaker);
				this.matchMaker = null;
			}
			this.matchInfo = null;
			this.matches = null;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000CF28 File Offset: 0x0000B128
		public void SetMatchHost(string newHost, int port, bool https)
		{
			if (this.matchMaker == null)
			{
				this.matchMaker = base.gameObject.AddComponent<NetworkMatch>();
			}
			if (newHost == "localhost" || newHost == "127.0.0.1")
			{
				newHost = Environment.MachineName;
			}
			string text = "http://";
			if (https)
			{
				text = "https://";
			}
			if (LogFilter.logDebug)
			{
				Debug.Log("SetMatchHost:" + newHost);
			}
			this.m_MatchHost = newHost;
			this.m_MatchPort = port;
			this.matchMaker.baseUri = new Uri(string.Concat(new object[]
			{
				text,
				this.m_MatchHost,
				":",
				this.m_MatchPort
			}));
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
		public virtual void OnStartHost()
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000CFFC File Offset: 0x0000B1FC
		public virtual void OnStartServer()
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000D000 File Offset: 0x0000B200
		public virtual void OnStartClient(NetworkClient client)
		{
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000D004 File Offset: 0x0000B204
		public virtual void OnStopServer()
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000D008 File Offset: 0x0000B208
		public virtual void OnStopClient()
		{
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000D00C File Offset: 0x0000B20C
		public virtual void OnStopHost()
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000D010 File Offset: 0x0000B210
		public virtual void OnMatchCreate(CreateMatchResponse matchInfo)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager OnMatchCreate " + matchInfo);
			}
			if (matchInfo.success)
			{
				Utility.SetAccessTokenForNetwork(matchInfo.networkId, new NetworkAccessToken(matchInfo.accessTokenString));
				this.StartHost(new MatchInfo(matchInfo));
			}
			else if (LogFilter.logError)
			{
				Debug.LogError("Create Failed:" + matchInfo);
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000D084 File Offset: 0x0000B284
		public virtual void OnMatchList(ListMatchResponse matchList)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager OnMatchList ");
			}
			this.matches = matchList.matches;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
		public void OnMatchJoined(JoinMatchResponse matchInfo)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkManager OnMatchJoined ");
			}
			if (matchInfo.success)
			{
				Utility.SetAccessTokenForNetwork(matchInfo.networkId, new NetworkAccessToken(matchInfo.accessTokenString));
				this.StartClient(new MatchInfo(matchInfo));
			}
			else if (LogFilter.logError)
			{
				Debug.LogError("Join Failed:" + matchInfo);
			}
		}

		// Token: 0x04000115 RID: 277
		[SerializeField]
		private int m_NetworkPort = 7777;

		// Token: 0x04000116 RID: 278
		[SerializeField]
		private bool m_ServerBindToIP;

		// Token: 0x04000117 RID: 279
		[SerializeField]
		private string m_ServerBindAddress = string.Empty;

		// Token: 0x04000118 RID: 280
		[SerializeField]
		private string m_NetworkAddress = "localhost";

		// Token: 0x04000119 RID: 281
		[SerializeField]
		private bool m_DontDestroyOnLoad = true;

		// Token: 0x0400011A RID: 282
		[SerializeField]
		private bool m_RunInBackground = true;

		// Token: 0x0400011B RID: 283
		[SerializeField]
		private bool m_ScriptCRCCheck = true;

		// Token: 0x0400011C RID: 284
		[SerializeField]
		private float m_MaxDelay = 0.01f;

		// Token: 0x0400011D RID: 285
		[SerializeField]
		private LogFilter.FilterLevel m_LogLevel = LogFilter.FilterLevel.Info;

		// Token: 0x0400011E RID: 286
		[SerializeField]
		private GameObject m_PlayerPrefab;

		// Token: 0x0400011F RID: 287
		[SerializeField]
		private bool m_AutoCreatePlayer = true;

		// Token: 0x04000120 RID: 288
		[SerializeField]
		private PlayerSpawnMethod m_PlayerSpawnMethod;

		// Token: 0x04000121 RID: 289
		[SerializeField]
		private string m_OfflineScene = string.Empty;

		// Token: 0x04000122 RID: 290
		[SerializeField]
		private string m_OnlineScene = string.Empty;

		// Token: 0x04000123 RID: 291
		[SerializeField]
		private List<GameObject> m_SpawnPrefabs = new List<GameObject>();

		// Token: 0x04000124 RID: 292
		[SerializeField]
		private bool m_CustomConfig;

		// Token: 0x04000125 RID: 293
		[SerializeField]
		private int m_MaxConnections = 4;

		// Token: 0x04000126 RID: 294
		[SerializeField]
		private ConnectionConfig m_ConnectionConfig;

		// Token: 0x04000127 RID: 295
		[SerializeField]
		private GlobalConfig m_GlobalConfig;

		// Token: 0x04000128 RID: 296
		[SerializeField]
		private List<QosType> m_Channels = new List<QosType>();

		// Token: 0x04000129 RID: 297
		[SerializeField]
		private bool m_UseWebSockets;

		// Token: 0x0400012A RID: 298
		[SerializeField]
		private bool m_UseSimulator;

		// Token: 0x0400012B RID: 299
		[SerializeField]
		private int m_SimulatedLatency = 1;

		// Token: 0x0400012C RID: 300
		[SerializeField]
		private float m_PacketLossPercentage;

		// Token: 0x0400012D RID: 301
		[SerializeField]
		private string m_MatchHost = "mm.unet.unity3d.com";

		// Token: 0x0400012E RID: 302
		[SerializeField]
		private int m_MatchPort = 443;

		// Token: 0x0400012F RID: 303
		private NetworkMigrationManager m_MigrationManager;

		// Token: 0x04000130 RID: 304
		private EndPoint m_EndPoint;

		// Token: 0x04000131 RID: 305
		private bool m_ClientLoadedScene;

		// Token: 0x04000132 RID: 306
		public static string networkSceneName = string.Empty;

		// Token: 0x04000133 RID: 307
		public bool isNetworkActive;

		// Token: 0x04000134 RID: 308
		public NetworkClient client;

		// Token: 0x04000135 RID: 309
		private static List<Transform> s_StartPositions = new List<Transform>();

		// Token: 0x04000136 RID: 310
		private static int s_StartPositionIndex;

		// Token: 0x04000137 RID: 311
		public MatchInfo matchInfo;

		// Token: 0x04000138 RID: 312
		public NetworkMatch matchMaker;

		// Token: 0x04000139 RID: 313
		public List<MatchDesc> matches;

		// Token: 0x0400013A RID: 314
		public string matchName = "default";

		// Token: 0x0400013B RID: 315
		public uint matchSize = 4U;

		// Token: 0x0400013C RID: 316
		public static NetworkManager singleton;

		// Token: 0x0400013D RID: 317
		private static AddPlayerMessage s_AddPlayerMessage = new AddPlayerMessage();

		// Token: 0x0400013E RID: 318
		private static RemovePlayerMessage s_RemovePlayerMessage = new RemovePlayerMessage();

		// Token: 0x0400013F RID: 319
		private static ErrorMessage s_ErrorMessage = new ErrorMessage();

		// Token: 0x04000140 RID: 320
		private static AsyncOperation s_LoadingSceneAsync;

		// Token: 0x04000141 RID: 321
		private static NetworkConnection s_ClientReadyConnection;

		// Token: 0x04000142 RID: 322
		private static string s_Address;
	}
}
