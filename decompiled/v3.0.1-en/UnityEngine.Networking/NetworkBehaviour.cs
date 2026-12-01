using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace UnityEngine.Networking
{
	// Token: 0x02000011 RID: 17
	[RequireComponent(typeof(NetworkIdentity))]
	[AddComponentMenu("")]
	public class NetworkBehaviour : MonoBehaviour
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000052C4 File Offset: 0x000034C4
		public bool localPlayerAuthority
		{
			get
			{
				return this.myView.localPlayerAuthority;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000052D4 File Offset: 0x000034D4
		public bool isServer
		{
			get
			{
				return this.myView.isServer;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000052E4 File Offset: 0x000034E4
		public bool isClient
		{
			get
			{
				return this.myView.isClient;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000052F4 File Offset: 0x000034F4
		public bool isLocalPlayer
		{
			get
			{
				return this.myView.isLocalPlayer;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00005304 File Offset: 0x00003504
		public bool hasAuthority
		{
			get
			{
				return this.myView.hasAuthority;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00005314 File Offset: 0x00003514
		public NetworkInstanceId netId
		{
			get
			{
				return this.myView.netId;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00005324 File Offset: 0x00003524
		public NetworkConnection connectionToServer
		{
			get
			{
				return this.myView.connectionToServer;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00005334 File Offset: 0x00003534
		public NetworkConnection connectionToClient
		{
			get
			{
				return this.myView.connectionToClient;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00005344 File Offset: 0x00003544
		public short playerControllerId
		{
			get
			{
				return this.myView.playerControllerId;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00005354 File Offset: 0x00003554
		protected uint syncVarDirtyBits
		{
			get
			{
				return this.m_SyncVarDirtyBits;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000535C File Offset: 0x0000355C
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00005364 File Offset: 0x00003564
		protected bool syncVarHookGuard
		{
			get
			{
				return this.m_SyncVarGuard;
			}
			set
			{
				this.m_SyncVarGuard = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00005370 File Offset: 0x00003570
		private NetworkIdentity myView
		{
			get
			{
				if (this.m_MyView == null)
				{
					this.m_MyView = base.GetComponent<NetworkIdentity>();
					if (this.m_MyView == null && LogFilter.logError)
					{
						Debug.LogError("There is no NetworkIdentity on this object. Please add one.");
					}
					return this.m_MyView;
				}
				return this.m_MyView;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000053CC File Offset: 0x000035CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void SendCommandInternal(NetworkWriter writer, int channelId, string cmdName)
		{
			if (!this.isLocalPlayer && !this.hasAuthority)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("Trying to send command for object without authority.");
				}
				return;
			}
			if (ClientScene.readyConnection == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("Send command attempted with no client running [client=" + this.connectionToServer + "].");
				}
				return;
			}
			writer.FinishMessage();
			ClientScene.readyConnection.SendWriter(writer, channelId);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005448 File Offset: 0x00003648
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool InvokeCommand(int cmdHash, NetworkReader reader)
		{
			return this.InvokeCommandDelegate(cmdHash, reader);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000545C File Offset: 0x0000365C
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void SendRPCInternal(NetworkWriter writer, int channelId, string rpcName)
		{
			if (!this.isServer)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("ClientRpc call on un-spawned object");
				}
				return;
			}
			writer.FinishMessage();
			NetworkServer.SendWriterToReady(base.gameObject, writer, channelId);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005494 File Offset: 0x00003694
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool InvokeRPC(int cmdHash, NetworkReader reader)
		{
			return this.InvokeRpcDelegate(cmdHash, reader);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000054A8 File Offset: 0x000036A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void SendEventInternal(NetworkWriter writer, int channelId, string eventName)
		{
			if (!NetworkServer.active)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("SendEvent no server?");
				}
				return;
			}
			writer.FinishMessage();
			NetworkServer.SendWriterToReady(base.gameObject, writer, channelId);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000054DC File Offset: 0x000036DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool InvokeSyncEvent(int cmdHash, NetworkReader reader)
		{
			return this.InvokeSyncEventDelegate(cmdHash, reader);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000054F0 File Offset: 0x000036F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual bool InvokeSyncList(int cmdHash, NetworkReader reader)
		{
			return this.InvokeSyncListDelegate(cmdHash, reader);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00005504 File Offset: 0x00003704
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected static void RegisterCommandDelegate(Type invokeClass, int cmdHash, NetworkBehaviour.CmdDelegate func)
		{
			if (NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return;
			}
			NetworkBehaviour.Invoker invoker = new NetworkBehaviour.Invoker();
			invoker.invokeType = NetworkBehaviour.UNetInvokeType.Command;
			invoker.invokeClass = invokeClass;
			invoker.invokeFunction = func;
			NetworkBehaviour.s_CmdHandlerDelegates[cmdHash] = invoker;
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"RegisterCommandDelegate hash:",
					cmdHash,
					" ",
					func.Method.Name
				}));
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000558C File Offset: 0x0000378C
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected static void RegisterRpcDelegate(Type invokeClass, int cmdHash, NetworkBehaviour.CmdDelegate func)
		{
			if (NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return;
			}
			NetworkBehaviour.Invoker invoker = new NetworkBehaviour.Invoker();
			invoker.invokeType = NetworkBehaviour.UNetInvokeType.ClientRpc;
			invoker.invokeClass = invokeClass;
			invoker.invokeFunction = func;
			NetworkBehaviour.s_CmdHandlerDelegates[cmdHash] = invoker;
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"RegisterRpcDelegate hash:",
					cmdHash,
					" ",
					func.Method.Name
				}));
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005614 File Offset: 0x00003814
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected static void RegisterEventDelegate(Type invokeClass, int cmdHash, NetworkBehaviour.CmdDelegate func)
		{
			if (NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return;
			}
			NetworkBehaviour.Invoker invoker = new NetworkBehaviour.Invoker();
			invoker.invokeType = NetworkBehaviour.UNetInvokeType.SyncEvent;
			invoker.invokeClass = invokeClass;
			invoker.invokeFunction = func;
			NetworkBehaviour.s_CmdHandlerDelegates[cmdHash] = invoker;
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"RegisterEventDelegate hash:",
					cmdHash,
					" ",
					func.Method.Name
				}));
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000569C File Offset: 0x0000389C
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected static void RegisterSyncListDelegate(Type invokeClass, int cmdHash, NetworkBehaviour.CmdDelegate func)
		{
			if (NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return;
			}
			NetworkBehaviour.Invoker invoker = new NetworkBehaviour.Invoker();
			invoker.invokeType = NetworkBehaviour.UNetInvokeType.SyncList;
			invoker.invokeClass = invokeClass;
			invoker.invokeFunction = func;
			NetworkBehaviour.s_CmdHandlerDelegates[cmdHash] = invoker;
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"RegisterSyncListDelegate hash:",
					cmdHash,
					" ",
					func.Method.Name
				}));
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005724 File Offset: 0x00003924
		internal static string GetInvoker(int cmdHash)
		{
			if (!NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return null;
			}
			NetworkBehaviour.Invoker invoker = NetworkBehaviour.s_CmdHandlerDelegates[cmdHash];
			return invoker.DebugString();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005758 File Offset: 0x00003958
		internal static bool GetInvokerForHashCommand(int cmdHash, out Type invokeClass, out NetworkBehaviour.CmdDelegate invokeFunction)
		{
			return NetworkBehaviour.GetInvokerForHash(cmdHash, NetworkBehaviour.UNetInvokeType.Command, out invokeClass, out invokeFunction);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005764 File Offset: 0x00003964
		internal static bool GetInvokerForHashClientRpc(int cmdHash, out Type invokeClass, out NetworkBehaviour.CmdDelegate invokeFunction)
		{
			return NetworkBehaviour.GetInvokerForHash(cmdHash, NetworkBehaviour.UNetInvokeType.ClientRpc, out invokeClass, out invokeFunction);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005770 File Offset: 0x00003970
		internal static bool GetInvokerForHashSyncList(int cmdHash, out Type invokeClass, out NetworkBehaviour.CmdDelegate invokeFunction)
		{
			return NetworkBehaviour.GetInvokerForHash(cmdHash, NetworkBehaviour.UNetInvokeType.SyncList, out invokeClass, out invokeFunction);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000577C File Offset: 0x0000397C
		internal static bool GetInvokerForHashSyncEvent(int cmdHash, out Type invokeClass, out NetworkBehaviour.CmdDelegate invokeFunction)
		{
			return NetworkBehaviour.GetInvokerForHash(cmdHash, NetworkBehaviour.UNetInvokeType.SyncEvent, out invokeClass, out invokeFunction);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005788 File Offset: 0x00003988
		private static bool GetInvokerForHash(int cmdHash, NetworkBehaviour.UNetInvokeType invokeType, out Type invokeClass, out NetworkBehaviour.CmdDelegate invokeFunction)
		{
			NetworkBehaviour.Invoker invoker = null;
			if (!NetworkBehaviour.s_CmdHandlerDelegates.TryGetValue(cmdHash, out invoker))
			{
				if (LogFilter.logDev)
				{
					Debug.Log("GetInvokerForHash hash:" + cmdHash + " not found");
				}
				invokeClass = null;
				invokeFunction = null;
				return false;
			}
			if (invoker == null)
			{
				if (LogFilter.logDev)
				{
					Debug.Log("GetInvokerForHash hash:" + cmdHash + " invoker null");
				}
				invokeClass = null;
				invokeFunction = null;
				return false;
			}
			if (invoker.invokeType != invokeType)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("GetInvokerForHash hash:" + cmdHash + " mismatched invokeType");
				}
				invokeClass = null;
				invokeFunction = null;
				return false;
			}
			invokeClass = invoker.invokeClass;
			invokeFunction = invoker.invokeFunction;
			return true;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005850 File Offset: 0x00003A50
		internal static void DumpInvokers()
		{
			Debug.Log("DumpInvokers size:" + NetworkBehaviour.s_CmdHandlerDelegates.Count);
			foreach (KeyValuePair<int, NetworkBehaviour.Invoker> keyValuePair in NetworkBehaviour.s_CmdHandlerDelegates)
			{
				Debug.Log(string.Concat(new object[]
				{
					"  Invoker:",
					keyValuePair.Value.invokeClass,
					":",
					keyValuePair.Value.invokeFunction.Method.Name,
					" ",
					keyValuePair.Value.invokeType,
					" ",
					keyValuePair.Key
				}));
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000593C File Offset: 0x00003B3C
		internal bool ContainsCommandDelegate(int cmdHash)
		{
			return NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000594C File Offset: 0x00003B4C
		internal bool InvokeCommandDelegate(int cmdHash, NetworkReader reader)
		{
			if (!NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return false;
			}
			NetworkBehaviour.Invoker invoker = NetworkBehaviour.s_CmdHandlerDelegates[cmdHash];
			if (invoker.invokeType != NetworkBehaviour.UNetInvokeType.Command)
			{
				return false;
			}
			if (base.GetType() != invoker.invokeClass)
			{
				if (!base.GetType().IsSubclassOf(invoker.invokeClass))
				{
					return false;
				}
			}
			invoker.invokeFunction(this, reader);
			return true;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000059C0 File Offset: 0x00003BC0
		internal bool InvokeRpcDelegate(int cmdHash, NetworkReader reader)
		{
			if (!NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return false;
			}
			NetworkBehaviour.Invoker invoker = NetworkBehaviour.s_CmdHandlerDelegates[cmdHash];
			if (invoker.invokeType != NetworkBehaviour.UNetInvokeType.ClientRpc)
			{
				return false;
			}
			if (base.GetType() != invoker.invokeClass)
			{
				if (!base.GetType().IsSubclassOf(invoker.invokeClass))
				{
					return false;
				}
			}
			invoker.invokeFunction(this, reader);
			return true;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00005A38 File Offset: 0x00003C38
		internal bool InvokeSyncEventDelegate(int cmdHash, NetworkReader reader)
		{
			if (!NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return false;
			}
			NetworkBehaviour.Invoker invoker = NetworkBehaviour.s_CmdHandlerDelegates[cmdHash];
			if (invoker.invokeType != NetworkBehaviour.UNetInvokeType.SyncEvent)
			{
				return false;
			}
			invoker.invokeFunction(this, reader);
			return true;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005A80 File Offset: 0x00003C80
		internal bool InvokeSyncListDelegate(int cmdHash, NetworkReader reader)
		{
			if (!NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return false;
			}
			NetworkBehaviour.Invoker invoker = NetworkBehaviour.s_CmdHandlerDelegates[cmdHash];
			if (invoker.invokeType != NetworkBehaviour.UNetInvokeType.SyncList)
			{
				return false;
			}
			if (base.GetType() != invoker.invokeClass)
			{
				return false;
			}
			invoker.invokeFunction(this, reader);
			return true;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005ADC File Offset: 0x00003CDC
		internal static string GetCmdHashHandlerName(int cmdHash)
		{
			if (!NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return cmdHash.ToString();
			}
			NetworkBehaviour.Invoker invoker = NetworkBehaviour.s_CmdHandlerDelegates[cmdHash];
			return invoker.invokeType + ":" + invoker.invokeFunction.Method.Name;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005B34 File Offset: 0x00003D34
		private static string GetCmdHashPrefixName(int cmdHash, string prefix)
		{
			if (!NetworkBehaviour.s_CmdHandlerDelegates.ContainsKey(cmdHash))
			{
				return cmdHash.ToString();
			}
			NetworkBehaviour.Invoker invoker = NetworkBehaviour.s_CmdHandlerDelegates[cmdHash];
			string text = invoker.invokeFunction.Method.Name;
			int num = text.IndexOf(prefix);
			if (num > -1)
			{
				text = text.Substring(prefix.Length);
			}
			return text;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005B94 File Offset: 0x00003D94
		internal static string GetCmdHashCmdName(int cmdHash)
		{
			return NetworkBehaviour.GetCmdHashPrefixName(cmdHash, "InvokeCmd");
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005BA4 File Offset: 0x00003DA4
		internal static string GetCmdHashRpcName(int cmdHash)
		{
			return NetworkBehaviour.GetCmdHashPrefixName(cmdHash, "InvokeRpc");
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005BB4 File Offset: 0x00003DB4
		internal static string GetCmdHashEventName(int cmdHash)
		{
			return NetworkBehaviour.GetCmdHashPrefixName(cmdHash, "InvokeSyncEvent");
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005BC4 File Offset: 0x00003DC4
		internal static string GetCmdHashListName(int cmdHash)
		{
			return NetworkBehaviour.GetCmdHashPrefixName(cmdHash, "InvokeSyncList");
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005BD4 File Offset: 0x00003DD4
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void SetSyncVarGameObject(GameObject newGameObject, ref GameObject gameObjectField, uint dirtyBit, ref NetworkInstanceId netIdField)
		{
			if (this.m_SyncVarGuard)
			{
				return;
			}
			NetworkInstanceId networkInstanceId = default(NetworkInstanceId);
			if (newGameObject != null)
			{
				NetworkIdentity component = newGameObject.GetComponent<NetworkIdentity>();
				if (component != null)
				{
					networkInstanceId = component.netId;
					if (networkInstanceId.IsEmpty() && LogFilter.logWarn)
					{
						Debug.LogWarning("SetSyncVarGameObject GameObject " + newGameObject + " has a zero netId. Maybe it is not spawned yet?");
					}
				}
			}
			NetworkInstanceId networkInstanceId2 = default(NetworkInstanceId);
			if (gameObjectField != null)
			{
				networkInstanceId2 = gameObjectField.GetComponent<NetworkIdentity>().netId;
			}
			if (networkInstanceId != networkInstanceId2)
			{
				if (LogFilter.logDev)
				{
					Debug.Log(string.Concat(new object[]
					{
						"SetSyncVar GameObject ",
						base.GetType().Name,
						" bit [",
						dirtyBit,
						"] netfieldId:",
						networkInstanceId2,
						"->",
						networkInstanceId
					}));
				}
				this.SetDirtyBit(dirtyBit);
				gameObjectField = newGameObject;
				netIdField = networkInstanceId;
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005CEC File Offset: 0x00003EEC
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void SetSyncVar<T>(T value, ref T fieldValue, uint dirtyBit)
		{
			if (!value.Equals(fieldValue))
			{
				if (LogFilter.logDev)
				{
					Debug.Log(string.Concat(new object[]
					{
						"SetSyncVar ",
						base.GetType().Name,
						" bit [",
						dirtyBit,
						"] ",
						fieldValue,
						"->",
						value
					}));
				}
				this.SetDirtyBit(dirtyBit);
				fieldValue = value;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005D8C File Offset: 0x00003F8C
		public void SetDirtyBit(uint dirtyBit)
		{
			this.m_SyncVarDirtyBits |= dirtyBit;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005D9C File Offset: 0x00003F9C
		public void ClearAllDirtyBits()
		{
			this.m_LastSendTime = Time.time;
			this.m_SyncVarDirtyBits = 0U;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005DB0 File Offset: 0x00003FB0
		internal int GetDirtyChannel()
		{
			if (Time.time - this.m_LastSendTime > this.GetNetworkSendInterval() && this.m_SyncVarDirtyBits != 0U)
			{
				return this.GetNetworkChannel();
			}
			return -1;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005DDC File Offset: 0x00003FDC
		public virtual bool OnSerialize(NetworkWriter writer, bool initialState)
		{
			if (!initialState)
			{
				writer.WritePackedUInt32(0U);
			}
			return false;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005DEC File Offset: 0x00003FEC
		public virtual void OnDeserialize(NetworkReader reader, bool initialState)
		{
			if (!initialState)
			{
				reader.ReadPackedUInt32();
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005DFC File Offset: 0x00003FFC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void PreStartClient()
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005E00 File Offset: 0x00004000
		public virtual void OnNetworkDestroy()
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00005E04 File Offset: 0x00004004
		public virtual void OnStartServer()
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005E08 File Offset: 0x00004008
		public virtual void OnStartClient()
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005E0C File Offset: 0x0000400C
		public virtual void OnStartLocalPlayer()
		{
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005E10 File Offset: 0x00004010
		public virtual void OnStartAuthority()
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005E14 File Offset: 0x00004014
		public virtual void OnStopAuthority()
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005E18 File Offset: 0x00004018
		public virtual bool OnRebuildObservers(HashSet<NetworkConnection> observers, bool initialize)
		{
			return false;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005E1C File Offset: 0x0000401C
		public virtual void OnSetLocalVisibility(bool vis)
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005E20 File Offset: 0x00004020
		public virtual bool OnCheckObserver(NetworkConnection conn)
		{
			return true;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005E24 File Offset: 0x00004024
		public virtual int GetNetworkChannel()
		{
			return 0;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005E28 File Offset: 0x00004028
		public virtual float GetNetworkSendInterval()
		{
			return 0.1f;
		}

		// Token: 0x04000085 RID: 133
		private const float k_DefaultSendInterval = 0.1f;

		// Token: 0x04000086 RID: 134
		private uint m_SyncVarDirtyBits;

		// Token: 0x04000087 RID: 135
		private float m_LastSendTime;

		// Token: 0x04000088 RID: 136
		private bool m_SyncVarGuard;

		// Token: 0x04000089 RID: 137
		private NetworkIdentity m_MyView;

		// Token: 0x0400008A RID: 138
		private static Dictionary<int, NetworkBehaviour.Invoker> s_CmdHandlerDelegates = new Dictionary<int, NetworkBehaviour.Invoker>();

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x060000C1 RID: 193
		public delegate void CmdDelegate(NetworkBehaviour obj, NetworkReader reader);

		// Token: 0x02000013 RID: 19
		protected class Invoker
		{
			// Token: 0x060000C5 RID: 197 RVA: 0x00005E38 File Offset: 0x00004038
			public string DebugString()
			{
				return string.Concat(new object[]
				{
					this.invokeType,
					":",
					this.invokeClass,
					":",
					this.invokeFunction.Method.Name
				});
			}

			// Token: 0x0400008B RID: 139
			public NetworkBehaviour.UNetInvokeType invokeType;

			// Token: 0x0400008C RID: 140
			public Type invokeClass;

			// Token: 0x0400008D RID: 141
			public NetworkBehaviour.CmdDelegate invokeFunction;
		}

		// Token: 0x02000014 RID: 20
		protected enum UNetInvokeType
		{
			// Token: 0x0400008F RID: 143
			Command,
			// Token: 0x04000090 RID: 144
			ClientRpc,
			// Token: 0x04000091 RID: 145
			SyncEvent,
			// Token: 0x04000092 RID: 146
			SyncList
		}
	}
}
