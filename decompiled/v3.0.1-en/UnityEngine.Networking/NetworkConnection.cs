using System;
using System.Collections.Generic;
using System.Text;

namespace UnityEngine.Networking
{
	// Token: 0x02000018 RID: 24
	public class NetworkConnection : IDisposable
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00006E70 File Offset: 0x00005070
		public NetworkConnection()
		{
			this.m_Writer = new NetworkWriter();
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006ED4 File Offset: 0x000050D4
		public List<PlayerController> playerControllers
		{
			get
			{
				return this.m_PlayerControllers;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00006EDC File Offset: 0x000050DC
		public HashSet<NetworkInstanceId> clientOwnedObjects
		{
			get
			{
				return this.m_ClientOwnedObjects;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006EE4 File Offset: 0x000050E4
		public virtual void Initialize(string networkAddress, int networkHostId, int networkConnectionId, HostTopology hostTopology)
		{
			this.m_Writer = new NetworkWriter();
			this.address = networkAddress;
			this.hostId = networkHostId;
			this.connectionId = networkConnectionId;
			int channelCount = hostTopology.DefaultConfig.ChannelCount;
			int packetSize = (int)hostTopology.DefaultConfig.PacketSize;
			if (hostTopology.DefaultConfig.UsePlatformSpecificProtocols && Application.platform != RuntimePlatform.PS4)
			{
				throw new ArgumentOutOfRangeException("Platform specific protocols are not supported on this platform");
			}
			this.m_Channels = new ChannelBuffer[channelCount];
			for (int i = 0; i < channelCount; i++)
			{
				ChannelQOS channelQOS = hostTopology.DefaultConfig.Channels[i];
				int bufferSize = packetSize;
				if (channelQOS.QOS == QosType.ReliableFragmented || channelQOS.QOS == QosType.UnreliableFragmented)
				{
					bufferSize = (int)(hostTopology.DefaultConfig.FragmentSize * 128);
				}
				this.m_Channels[i] = new ChannelBuffer(this, bufferSize, (byte)i, NetworkConnection.IsReliableQoS(channelQOS.QOS));
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006FD0 File Offset: 0x000051D0
		~NetworkConnection()
		{
			this.Dispose(false);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00007000 File Offset: 0x00005200
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00007010 File Offset: 0x00005210
		protected virtual void Dispose(bool disposing)
		{
			if (!this.m_Disposed && this.m_Channels != null)
			{
				for (int i = 0; i < this.m_Channels.Length; i++)
				{
					this.m_Channels[i].Dispose();
				}
			}
			this.m_Channels = null;
			if (this.m_ClientOwnedObjects != null)
			{
				foreach (NetworkInstanceId netId in this.m_ClientOwnedObjects)
				{
					GameObject gameObject = NetworkServer.FindLocalObject(netId);
					if (gameObject != null)
					{
						gameObject.GetComponent<NetworkIdentity>().ClearClientOwner();
					}
				}
			}
			this.m_ClientOwnedObjects = null;
			this.m_Disposed = true;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000070E0 File Offset: 0x000052E0
		private static bool IsReliableQoS(QosType qos)
		{
			return qos == QosType.Reliable || qos == QosType.ReliableFragmented || qos == QosType.ReliableSequenced || qos == QosType.ReliableStateUpdate;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00007100 File Offset: 0x00005300
		public void Disconnect()
		{
			this.address = string.Empty;
			this.isReady = false;
			ClientScene.HandleClientDisconnect(this);
			if (this.hostId == -1)
			{
				return;
			}
			byte b;
			NetworkTransport.Disconnect(this.hostId, this.connectionId, out b);
			this.RemoveObservers();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000714C File Offset: 0x0000534C
		internal void SetHandlers(NetworkMessageHandlers handlers)
		{
			this.m_MessageHandlers = handlers;
			this.m_MessageHandlersDict = handlers.GetHandlers();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007164 File Offset: 0x00005364
		public bool InvokeHandlerNoData(short msgType)
		{
			return this.InvokeHandler(msgType, null, 0);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007170 File Offset: 0x00005370
		public bool InvokeHandler(short msgType, NetworkReader reader, int channelId)
		{
			if (!this.m_MessageHandlersDict.ContainsKey(msgType))
			{
				return false;
			}
			this.m_MessageInfo.msgType = msgType;
			this.m_MessageInfo.conn = this;
			this.m_MessageInfo.reader = reader;
			this.m_MessageInfo.channelId = channelId;
			NetworkMessageDelegate networkMessageDelegate = this.m_MessageHandlersDict[msgType];
			if (networkMessageDelegate == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkConnection InvokeHandler no handler for " + msgType);
				}
				return false;
			}
			networkMessageDelegate(this.m_MessageInfo);
			return true;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00007204 File Offset: 0x00005404
		public bool InvokeHandler(NetworkMessage netMsg)
		{
			if (this.m_MessageHandlersDict.ContainsKey(netMsg.msgType))
			{
				NetworkMessageDelegate networkMessageDelegate = this.m_MessageHandlersDict[netMsg.msgType];
				networkMessageDelegate(netMsg);
				return true;
			}
			return false;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00007244 File Offset: 0x00005444
		internal void SetPlayerController(PlayerController player)
		{
			while ((int)player.playerControllerId >= this.m_PlayerControllers.Count)
			{
				this.m_PlayerControllers.Add(new PlayerController());
			}
			this.m_PlayerControllers[(int)player.playerControllerId] = player;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00007284 File Offset: 0x00005484
		internal void RemovePlayerController(short playerControllerId)
		{
			for (int i = this.m_PlayerControllers.Count; i >= 0; i--)
			{
				if ((int)playerControllerId == i && playerControllerId == this.m_PlayerControllers[i].playerControllerId)
				{
					this.m_PlayerControllers[i] = new PlayerController();
					return;
				}
			}
			if (LogFilter.logError)
			{
				Debug.LogError("RemovePlayer player at playerControllerId " + playerControllerId + " not found");
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00007304 File Offset: 0x00005504
		internal bool GetPlayerController(short playerControllerId, out PlayerController playerController)
		{
			playerController = null;
			if (this.playerControllers.Count > 0)
			{
				for (int i = 0; i < this.playerControllers.Count; i++)
				{
					if (this.playerControllers[i].IsValid && this.playerControllers[i].playerControllerId == playerControllerId)
					{
						playerController = this.playerControllers[i];
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00007384 File Offset: 0x00005584
		public void FlushChannels()
		{
			if (this.m_Channels == null)
			{
				return;
			}
			foreach (ChannelBuffer channelBuffer in this.m_Channels)
			{
				channelBuffer.CheckInternalBuffer();
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000073C4 File Offset: 0x000055C4
		public void SetMaxDelay(float seconds)
		{
			if (this.m_Channels == null)
			{
				return;
			}
			foreach (ChannelBuffer channelBuffer in this.m_Channels)
			{
				channelBuffer.maxDelay = seconds;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00007404 File Offset: 0x00005604
		public virtual bool Send(short msgType, MessageBase msg)
		{
			return this.SendByChannel(msgType, msg, 0);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00007410 File Offset: 0x00005610
		public virtual bool SendByChannel(short msgType, MessageBase msg, int channelId)
		{
			this.m_Writer.StartMessage(msgType);
			msg.Serialize(this.m_Writer);
			this.m_Writer.FinishMessage();
			return this.SendWriter(this.m_Writer, channelId);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00007444 File Offset: 0x00005644
		public virtual bool SendBytes(byte[] bytes, int numBytes, int channelId)
		{
			if (this.logNetworkMessages)
			{
				this.LogSend(bytes);
			}
			return this.CheckChannel(channelId) && this.m_Channels[channelId].SendBytes(bytes, numBytes);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007478 File Offset: 0x00005678
		public virtual bool SendWriter(NetworkWriter writer, int channelId)
		{
			if (this.logNetworkMessages)
			{
				this.LogSend(writer.ToArray());
			}
			return this.CheckChannel(channelId) && this.m_Channels[channelId].SendWriter(writer);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000074B0 File Offset: 0x000056B0
		private void LogSend(byte[] bytes)
		{
			NetworkReader networkReader = new NetworkReader(bytes);
			ushort num = networkReader.ReadUInt16();
			ushort num2 = networkReader.ReadUInt16();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 4; i < (int)(4 + num); i++)
			{
				stringBuilder.AppendFormat("{0:X2}", bytes[i]);
				if (i > 150)
				{
					break;
				}
			}
			Debug.Log(string.Concat(new object[]
			{
				"ConnectionSend con:",
				this.connectionId,
				" bytes:",
				num,
				" msgId:",
				num2,
				" ",
				stringBuilder
			}));
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00007570 File Offset: 0x00005770
		private bool CheckChannel(int channelId)
		{
			if (this.m_Channels == null)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("Channels not initialized sending on id '" + channelId);
				}
				return false;
			}
			if (channelId < 0 || channelId >= this.m_Channels.Length)
			{
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Invalid channel when sending buffered data, '",
						channelId,
						"'. Current channel count is ",
						this.m_Channels.Length
					}));
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007604 File Offset: 0x00005804
		public void ResetStats()
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00007608 File Offset: 0x00005808
		protected void HandleBytes(byte[] buffer, int receivedSize, int channelId)
		{
			NetworkReader reader = new NetworkReader(buffer);
			this.HandleReader(reader, receivedSize, channelId);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00007628 File Offset: 0x00005828
		protected void HandleReader(NetworkReader reader, int receivedSize, int channelId)
		{
			while ((ulong)reader.Position < (ulong)((long)receivedSize))
			{
				ushort num = reader.ReadUInt16();
				short num2 = reader.ReadInt16();
				byte[] array = reader.ReadBytes((int)num);
				NetworkReader reader2 = new NetworkReader(array);
				if (this.logNetworkMessages)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < (int)num; i++)
					{
						stringBuilder.AppendFormat("{0:X2}", array[i]);
						if (i > 150)
						{
							break;
						}
					}
					Debug.Log(string.Concat(new object[]
					{
						"ConnectionRecv con:",
						this.connectionId,
						" bytes:",
						num,
						" msgId:",
						num2,
						" ",
						stringBuilder
					}));
				}
				NetworkMessageDelegate networkMessageDelegate = null;
				if (this.m_MessageHandlersDict.ContainsKey(num2))
				{
					networkMessageDelegate = this.m_MessageHandlersDict[num2];
				}
				if (networkMessageDelegate == null)
				{
					if (LogFilter.logError)
					{
						Debug.LogError(string.Concat(new object[]
						{
							"Unknown message ID ",
							num2,
							" connId:",
							this.connectionId
						}));
					}
					break;
				}
				this.m_NetMsg.msgType = num2;
				this.m_NetMsg.reader = reader2;
				this.m_NetMsg.conn = this;
				this.m_NetMsg.channelId = channelId;
				networkMessageDelegate(this.m_NetMsg);
				this.lastMessageTime = Time.time;
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000077C8 File Offset: 0x000059C8
		public override string ToString()
		{
			return string.Format("hostId: {0} connectionId: {1} isReady: {2} channel count: {3}", new object[]
			{
				this.hostId,
				this.connectionId,
				this.isReady,
				(this.m_Channels == null) ? 0 : this.m_Channels.Length
			});
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00007830 File Offset: 0x00005A30
		internal void AddToVisList(NetworkIdentity uv)
		{
			this.m_VisList.Add(uv);
			NetworkServer.ShowForConnection(uv, this);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007848 File Offset: 0x00005A48
		internal void RemoveFromVisList(NetworkIdentity uv, bool isDestroyed)
		{
			this.m_VisList.Remove(uv);
			if (!isDestroyed)
			{
				NetworkServer.HideForConnection(uv, this);
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00007864 File Offset: 0x00005A64
		internal void RemoveObservers()
		{
			foreach (NetworkIdentity networkIdentity in this.m_VisList)
			{
				networkIdentity.RemoveObserverInternal(this);
			}
			this.m_VisList.Clear();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000078CC File Offset: 0x00005ACC
		public virtual void TransportRecieve(byte[] bytes, int numBytes, int channelId)
		{
			this.HandleBytes(bytes, numBytes, channelId);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000078D8 File Offset: 0x00005AD8
		public virtual bool TransportSend(byte[] bytes, int numBytes, int channelId, out byte error)
		{
			return NetworkTransport.Send(this.hostId, this.connectionId, channelId, bytes, numBytes, out error);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000078F0 File Offset: 0x00005AF0
		internal void AddOwnedObject(NetworkIdentity obj)
		{
			if (this.m_ClientOwnedObjects == null)
			{
				this.m_ClientOwnedObjects = new HashSet<NetworkInstanceId>();
			}
			this.m_ClientOwnedObjects.Add(obj.netId);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000791C File Offset: 0x00005B1C
		internal void RemoveOwnedObject(NetworkIdentity obj)
		{
			if (this.m_ClientOwnedObjects == null)
			{
				return;
			}
			this.m_ClientOwnedObjects.Remove(obj.netId);
		}

		// Token: 0x040000B2 RID: 178
		private const int k_MaxMessageLogSize = 150;

		// Token: 0x040000B3 RID: 179
		private ChannelBuffer[] m_Channels;

		// Token: 0x040000B4 RID: 180
		private List<PlayerController> m_PlayerControllers = new List<PlayerController>();

		// Token: 0x040000B5 RID: 181
		private NetworkMessage m_NetMsg = new NetworkMessage();

		// Token: 0x040000B6 RID: 182
		private HashSet<NetworkIdentity> m_VisList = new HashSet<NetworkIdentity>();

		// Token: 0x040000B7 RID: 183
		private NetworkWriter m_Writer;

		// Token: 0x040000B8 RID: 184
		private Dictionary<short, NetworkMessageDelegate> m_MessageHandlersDict;

		// Token: 0x040000B9 RID: 185
		private NetworkMessageHandlers m_MessageHandlers;

		// Token: 0x040000BA RID: 186
		private HashSet<NetworkInstanceId> m_ClientOwnedObjects;

		// Token: 0x040000BB RID: 187
		private NetworkMessage m_MessageInfo = new NetworkMessage();

		// Token: 0x040000BC RID: 188
		public int hostId = -1;

		// Token: 0x040000BD RID: 189
		public int connectionId = -1;

		// Token: 0x040000BE RID: 190
		public bool isReady;

		// Token: 0x040000BF RID: 191
		public string address;

		// Token: 0x040000C0 RID: 192
		public float lastMessageTime;

		// Token: 0x040000C1 RID: 193
		public bool logNetworkMessages;

		// Token: 0x040000C2 RID: 194
		private Dictionary<short, NetworkConnection.PacketStat> m_PacketStats = new Dictionary<short, NetworkConnection.PacketStat>();

		// Token: 0x040000C3 RID: 195
		private bool m_Disposed;

		// Token: 0x02000019 RID: 25
		public class PacketStat
		{
			// Token: 0x0600010F RID: 271 RVA: 0x0000793C File Offset: 0x00005B3C
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					MsgType.MsgTypeToString(this.msgType),
					": count=",
					this.count,
					" bytes=",
					this.bytes
				});
			}

			// Token: 0x040000C4 RID: 196
			public short msgType;

			// Token: 0x040000C5 RID: 197
			public int count;

			// Token: 0x040000C6 RID: 198
			public int bytes;
		}
	}
}
