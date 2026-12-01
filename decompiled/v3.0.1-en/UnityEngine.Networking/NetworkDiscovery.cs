using System;
using System.Collections.Generic;

namespace UnityEngine.Networking
{
	// Token: 0x0200001B RID: 27
	[DisallowMultipleComponent]
	[AddComponentMenu("Network/NetworkDiscovery")]
	public class NetworkDiscovery : MonoBehaviour
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00007CE0 File Offset: 0x00005EE0
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00007CE8 File Offset: 0x00005EE8
		public int broadcastPort
		{
			get
			{
				return this.m_BroadcastPort;
			}
			set
			{
				this.m_BroadcastPort = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00007CF4 File Offset: 0x00005EF4
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00007CFC File Offset: 0x00005EFC
		public int broadcastKey
		{
			get
			{
				return this.m_BroadcastKey;
			}
			set
			{
				this.m_BroadcastKey = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00007D08 File Offset: 0x00005F08
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00007D10 File Offset: 0x00005F10
		public int broadcastVersion
		{
			get
			{
				return this.m_BroadcastVersion;
			}
			set
			{
				this.m_BroadcastVersion = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00007D1C File Offset: 0x00005F1C
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00007D24 File Offset: 0x00005F24
		public int broadcastSubVersion
		{
			get
			{
				return this.m_BroadcastSubVersion;
			}
			set
			{
				this.m_BroadcastSubVersion = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00007D30 File Offset: 0x00005F30
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00007D38 File Offset: 0x00005F38
		public int broadcastInterval
		{
			get
			{
				return this.m_BroadcastInterval;
			}
			set
			{
				this.m_BroadcastInterval = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00007D44 File Offset: 0x00005F44
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00007D4C File Offset: 0x00005F4C
		public bool useNetworkManager
		{
			get
			{
				return this.m_UseNetworkManager;
			}
			set
			{
				this.m_UseNetworkManager = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00007D58 File Offset: 0x00005F58
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00007D60 File Offset: 0x00005F60
		public string broadcastData
		{
			get
			{
				return this.m_BroadcastData;
			}
			set
			{
				this.m_BroadcastData = value;
				this.m_MsgOutBuffer = NetworkDiscovery.StringToBytes(this.m_BroadcastData);
				if (this.m_UseNetworkManager && LogFilter.logWarn)
				{
					Debug.LogWarning("NetworkDiscovery broadcast data changed while using NetworkManager. This can prevent clients from finding the server. The format of the broadcast data must be 'NetworkManager:IPAddress:Port'.");
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00007D9C File Offset: 0x00005F9C
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00007DA4 File Offset: 0x00005FA4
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00007DB0 File Offset: 0x00005FB0
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00007DB8 File Offset: 0x00005FB8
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00007DC4 File Offset: 0x00005FC4
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00007DCC File Offset: 0x00005FCC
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00007DD8 File Offset: 0x00005FD8
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00007DE0 File Offset: 0x00005FE0
		public int hostId
		{
			get
			{
				return this.m_HostId;
			}
			set
			{
				this.m_HostId = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00007DEC File Offset: 0x00005FEC
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00007DF4 File Offset: 0x00005FF4
		public bool running
		{
			get
			{
				return this.m_Running;
			}
			set
			{
				this.m_Running = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00007E00 File Offset: 0x00006000
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00007E08 File Offset: 0x00006008
		public bool isServer
		{
			get
			{
				return this.m_IsServer;
			}
			set
			{
				this.m_IsServer = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00007E14 File Offset: 0x00006014
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00007E1C File Offset: 0x0000601C
		public bool isClient
		{
			get
			{
				return this.m_IsClient;
			}
			set
			{
				this.m_IsClient = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00007E28 File Offset: 0x00006028
		public Dictionary<string, NetworkBroadcastResult> broadcastsReceived
		{
			get
			{
				return this.m_BroadcastsReceived;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007E30 File Offset: 0x00006030
		private static byte[] StringToBytes(string str)
		{
			byte[] array = new byte[str.Length * 2];
			Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007E60 File Offset: 0x00006060
		private static string BytesToString(byte[] bytes)
		{
			char[] array = new char[bytes.Length / 2];
			Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			return new string(array);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007E8C File Offset: 0x0000608C
		public bool Initialize()
		{
			if (this.m_BroadcastData.Length >= 1024)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkDiscovery Initialize - data too large. max is " + 1024);
				}
				return false;
			}
			if (!NetworkTransport.IsStarted)
			{
				NetworkTransport.Init();
			}
			if (this.m_UseNetworkManager && NetworkManager.singleton != null)
			{
				this.m_BroadcastData = string.Concat(new object[]
				{
					"NetworkManager:",
					NetworkManager.singleton.networkAddress,
					":",
					NetworkManager.singleton.networkPort
				});
				if (LogFilter.logInfo)
				{
					Debug.Log("NetwrokDiscovery set broadbast data to:" + this.m_BroadcastData);
				}
			}
			this.m_MsgOutBuffer = NetworkDiscovery.StringToBytes(this.m_BroadcastData);
			this.m_MsgInBuffer = new byte[1024];
			this.m_BroadcastsReceived = new Dictionary<string, NetworkBroadcastResult>();
			ConnectionConfig connectionConfig = new ConnectionConfig();
			connectionConfig.AddChannel(QosType.Unreliable);
			this.m_DefaultTopology = new HostTopology(connectionConfig, 1);
			if (this.m_IsServer)
			{
				this.StartAsServer();
			}
			if (this.m_IsClient)
			{
				this.StartAsClient();
			}
			return true;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00007FC8 File Offset: 0x000061C8
		public bool StartAsClient()
		{
			if (this.m_HostId != -1 || this.m_Running)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("NetworkDiscovery StartAsClient already started");
				}
				return false;
			}
			this.m_HostId = NetworkTransport.AddHost(this.m_DefaultTopology, this.m_BroadcastPort);
			if (this.m_HostId == -1)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkDiscovery StartAsClient - addHost failed");
				}
				return false;
			}
			byte b;
			NetworkTransport.SetBroadcastCredentials(this.m_HostId, this.m_BroadcastKey, this.m_BroadcastVersion, this.m_BroadcastSubVersion, out b);
			this.m_Running = true;
			this.m_IsClient = true;
			if (LogFilter.logDebug)
			{
				Debug.Log("StartAsClient Discovery listening");
			}
			return true;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008080 File Offset: 0x00006280
		public bool StartAsServer()
		{
			if (this.m_HostId != -1 || this.m_Running)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("NetworkDiscovery StartAsServer already started");
				}
				return false;
			}
			this.m_HostId = NetworkTransport.AddHost(this.m_DefaultTopology, 0);
			if (this.m_HostId == -1)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkDiscovery StartAsServer - addHost failed");
				}
				return false;
			}
			byte b;
			if (!NetworkTransport.StartBroadcastDiscovery(this.m_HostId, this.m_BroadcastPort, this.m_BroadcastKey, this.m_BroadcastVersion, this.m_BroadcastSubVersion, this.m_MsgOutBuffer, this.m_MsgOutBuffer.Length, this.m_BroadcastInterval, out b))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkDiscovery StartBroadcast failed err: " + b);
				}
				return false;
			}
			this.m_Running = true;
			this.m_IsServer = true;
			if (LogFilter.logDebug)
			{
				Debug.Log("StartAsServer Discovery broadcasting");
			}
			Object.DontDestroyOnLoad(base.gameObject);
			return true;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000817C File Offset: 0x0000637C
		public void StopBroadcast()
		{
			if (this.m_HostId == -1)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkDiscovery StopBroadcast not initialized");
				}
				return;
			}
			if (!this.m_Running)
			{
				Debug.LogWarning("NetworkDiscovery StopBroadcast not started");
				return;
			}
			if (this.m_IsServer)
			{
				NetworkTransport.StopBroadcastDiscovery();
			}
			NetworkTransport.RemoveHost(this.m_HostId);
			this.m_HostId = -1;
			this.m_Running = false;
			this.m_IsServer = false;
			this.m_IsClient = false;
			this.m_MsgInBuffer = null;
			this.m_BroadcastsReceived = null;
			if (LogFilter.logDebug)
			{
				Debug.Log("Stopped Discovery broadcasting");
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000821C File Offset: 0x0000641C
		private void Update()
		{
			if (this.m_HostId == -1)
			{
				return;
			}
			if (this.m_IsServer)
			{
				return;
			}
			NetworkEventType networkEventType;
			do
			{
				int num;
				int num2;
				int num3;
				byte b;
				networkEventType = NetworkTransport.ReceiveFromHost(this.m_HostId, out num, out num2, this.m_MsgInBuffer, 1024, out num3, out b);
				if (networkEventType == NetworkEventType.BroadcastEvent)
				{
					NetworkTransport.GetBroadcastConnectionMessage(this.m_HostId, this.m_MsgInBuffer, 1024, out num3, out b);
					string text;
					int num4;
					NetworkTransport.GetBroadcastConnectionInfo(this.m_HostId, out text, out num4, out b);
					NetworkBroadcastResult value = default(NetworkBroadcastResult);
					value.serverAddress = text;
					value.broadcastData = new byte[num3];
					Buffer.BlockCopy(this.m_MsgInBuffer, 0, value.broadcastData, 0, num3);
					this.m_BroadcastsReceived[text] = value;
					this.OnReceivedBroadcast(text, NetworkDiscovery.BytesToString(this.m_MsgInBuffer));
				}
			}
			while (networkEventType != NetworkEventType.Nothing);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000082F0 File Offset: 0x000064F0
		private void OnDestroy()
		{
			if (this.m_IsServer && this.m_Running && this.m_HostId != -1)
			{
				NetworkTransport.StopBroadcastDiscovery();
				NetworkTransport.RemoveHost(this.m_HostId);
			}
			if (this.m_IsClient && this.m_Running && this.m_HostId != -1)
			{
				NetworkTransport.RemoveHost(this.m_HostId);
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00008360 File Offset: 0x00006560
		public virtual void OnReceivedBroadcast(string fromAddress, string data)
		{
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00008364 File Offset: 0x00006564
		private void OnGUI()
		{
			if (!this.m_ShowGUI)
			{
				return;
			}
			int num = 10 + this.m_OffsetX;
			int num2 = 40 + this.m_OffsetY;
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				GUI.Box(new Rect((float)num, (float)num2, 200f, 20f), "( WebGL cannot broadcast )");
				return;
			}
			if (this.m_MsgInBuffer == null)
			{
				if (GUI.Button(new Rect((float)num, (float)num2, 200f, 20f), "Initialize Broadcast"))
				{
					this.Initialize();
				}
				return;
			}
			string str = string.Empty;
			if (this.m_IsServer)
			{
				str = " (server)";
			}
			if (this.m_IsClient)
			{
				str = " (client)";
			}
			GUI.Label(new Rect((float)num, (float)num2, 200f, 20f), "initialized" + str);
			num2 += 24;
			if (this.m_Running)
			{
				if (GUI.Button(new Rect((float)num, (float)num2, 200f, 20f), "Stop"))
				{
					this.StopBroadcast();
				}
				num2 += 24;
				if (this.m_BroadcastsReceived != null)
				{
					foreach (string text in this.m_BroadcastsReceived.Keys)
					{
						NetworkBroadcastResult networkBroadcastResult = this.m_BroadcastsReceived[text];
						if (GUI.Button(new Rect((float)num, (float)(num2 + 20), 200f, 20f), "Game at " + text) && this.m_UseNetworkManager)
						{
							string text2 = NetworkDiscovery.BytesToString(networkBroadcastResult.broadcastData);
							string[] array = text2.Split(new char[]
							{
								':'
							});
							if (array.Length == 3 && array[0] == "NetworkManager" && NetworkManager.singleton != null && NetworkManager.singleton.client == null)
							{
								NetworkManager.singleton.networkAddress = array[1];
								NetworkManager.singleton.networkPort = Convert.ToInt32(array[2]);
								NetworkManager.singleton.StartClient();
							}
						}
						num2 += 24;
					}
				}
			}
			else
			{
				if (GUI.Button(new Rect((float)num, (float)num2, 200f, 20f), "Start Broadcasting"))
				{
					this.StartAsServer();
				}
				num2 += 24;
				if (GUI.Button(new Rect((float)num, (float)num2, 200f, 20f), "Listen for Broadcast"))
				{
					this.StartAsClient();
				}
				num2 += 24;
			}
		}

		// Token: 0x040000CA RID: 202
		private const int k_MaxBroadcastMsgSize = 1024;

		// Token: 0x040000CB RID: 203
		[SerializeField]
		private int m_BroadcastPort = 47777;

		// Token: 0x040000CC RID: 204
		[SerializeField]
		private int m_BroadcastKey = 2222;

		// Token: 0x040000CD RID: 205
		[SerializeField]
		private int m_BroadcastVersion = 1;

		// Token: 0x040000CE RID: 206
		[SerializeField]
		private int m_BroadcastSubVersion = 1;

		// Token: 0x040000CF RID: 207
		[SerializeField]
		private int m_BroadcastInterval = 1000;

		// Token: 0x040000D0 RID: 208
		[SerializeField]
		private bool m_UseNetworkManager = true;

		// Token: 0x040000D1 RID: 209
		[SerializeField]
		private string m_BroadcastData = "HELLO";

		// Token: 0x040000D2 RID: 210
		[SerializeField]
		private bool m_ShowGUI = true;

		// Token: 0x040000D3 RID: 211
		[SerializeField]
		private int m_OffsetX;

		// Token: 0x040000D4 RID: 212
		[SerializeField]
		private int m_OffsetY;

		// Token: 0x040000D5 RID: 213
		private int m_HostId = -1;

		// Token: 0x040000D6 RID: 214
		private bool m_Running;

		// Token: 0x040000D7 RID: 215
		private bool m_IsServer;

		// Token: 0x040000D8 RID: 216
		private bool m_IsClient;

		// Token: 0x040000D9 RID: 217
		private byte[] m_MsgOutBuffer;

		// Token: 0x040000DA RID: 218
		private byte[] m_MsgInBuffer;

		// Token: 0x040000DB RID: 219
		private HostTopology m_DefaultTopology;

		// Token: 0x040000DC RID: 220
		private Dictionary<string, NetworkBroadcastResult> m_BroadcastsReceived;
	}
}
