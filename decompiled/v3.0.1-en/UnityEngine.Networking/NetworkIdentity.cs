using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Networking.NetworkSystem;

namespace UnityEngine.Networking
{
	// Token: 0x0200001D RID: 29
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[AddComponentMenu("Network/NetworkIdentity")]
	public sealed class NetworkIdentity : MonoBehaviour
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000087B8 File Offset: 0x000069B8
		public bool isClient
		{
			get
			{
				return this.m_IsClient;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000145 RID: 325 RVA: 0x000087C0 File Offset: 0x000069C0
		public bool isServer
		{
			get
			{
				return this.m_IsServer && NetworkServer.active && this.m_IsServer;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000087E4 File Offset: 0x000069E4
		public bool hasAuthority
		{
			get
			{
				return this.m_HasAuthority;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000087EC File Offset: 0x000069EC
		public NetworkInstanceId netId
		{
			get
			{
				return this.m_NetId;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000087F4 File Offset: 0x000069F4
		public NetworkSceneId sceneId
		{
			get
			{
				return this.m_SceneId;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000149 RID: 329 RVA: 0x000087FC File Offset: 0x000069FC
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00008804 File Offset: 0x00006A04
		public bool serverOnly
		{
			get
			{
				return this.m_ServerOnly;
			}
			set
			{
				this.m_ServerOnly = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00008810 File Offset: 0x00006A10
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00008818 File Offset: 0x00006A18
		public bool localPlayerAuthority
		{
			get
			{
				return this.m_LocalPlayerAuthority;
			}
			set
			{
				this.m_LocalPlayerAuthority = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00008824 File Offset: 0x00006A24
		public NetworkConnection clientAuthorityOwner
		{
			get
			{
				return this.m_ClientAuthorityOwner;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000882C File Offset: 0x00006A2C
		public NetworkHash128 assetId
		{
			get
			{
				return this.m_AssetId;
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00008834 File Offset: 0x00006A34
		internal void SetDynamicAssetId(NetworkHash128 newAssetId)
		{
			if (!this.m_AssetId.IsValid() || this.m_AssetId.Equals(newAssetId))
			{
				this.m_AssetId = newAssetId;
			}
			else if (LogFilter.logWarn)
			{
				Debug.LogWarning("SetDynamicAssetId object already has an assetId <" + this.m_AssetId + ">");
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000088A4 File Offset: 0x00006AA4
		internal void SetClientOwner(NetworkConnection conn)
		{
			if (this.m_ClientAuthorityOwner != null && LogFilter.logError)
			{
				Debug.LogError("SetClientOwner m_ClientAuthorityOwner already set!");
			}
			this.m_ClientAuthorityOwner = conn;
			this.m_ClientAuthorityOwner.AddOwnedObject(this);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000088D8 File Offset: 0x00006AD8
		internal void ClearClientOwner()
		{
			this.m_ClientAuthorityOwner = null;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000088E4 File Offset: 0x00006AE4
		internal void ForceAuthority(bool authority)
		{
			if (this.m_HasAuthority == authority)
			{
				return;
			}
			this.m_HasAuthority = authority;
			if (authority)
			{
				this.OnStartAuthority();
			}
			else
			{
				this.OnStopAuthority();
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00008914 File Offset: 0x00006B14
		public bool isLocalPlayer
		{
			get
			{
				return this.m_IsLocalPlayer;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000154 RID: 340 RVA: 0x0000891C File Offset: 0x00006B1C
		public short playerControllerId
		{
			get
			{
				return this.m_PlayerId;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00008924 File Offset: 0x00006B24
		public NetworkConnection connectionToServer
		{
			get
			{
				return this.m_ConnectionToServer;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000892C File Offset: 0x00006B2C
		public NetworkConnection connectionToClient
		{
			get
			{
				return this.m_ConnectionToClient;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00008934 File Offset: 0x00006B34
		public ReadOnlyCollection<NetworkConnection> observers
		{
			get
			{
				if (this.m_Observers == null)
				{
					return null;
				}
				return new ReadOnlyCollection<NetworkConnection>(this.m_Observers);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00008950 File Offset: 0x00006B50
		internal static NetworkInstanceId GetNextNetworkId()
		{
			uint value = NetworkIdentity.s_NextNetworkId;
			NetworkIdentity.s_NextNetworkId += 1U;
			return new NetworkInstanceId(value);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00008978 File Offset: 0x00006B78
		private void CacheBehaviours()
		{
			if (this.m_NetworkBehaviours == null)
			{
				this.m_NetworkBehaviours = base.GetComponents<NetworkBehaviour>();
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00008994 File Offset: 0x00006B94
		internal static void AddNetworkId(uint id)
		{
			if (id >= NetworkIdentity.s_NextNetworkId)
			{
				NetworkIdentity.s_NextNetworkId = id + 1U;
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000089AC File Offset: 0x00006BAC
		internal void SetNetworkInstanceId(NetworkInstanceId newNetId)
		{
			this.m_NetId = newNetId;
			if (newNetId.Value == 0U)
			{
				this.m_IsServer = false;
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000089C8 File Offset: 0x00006BC8
		public void ForceSceneId(int newSceneId)
		{
			this.m_SceneId = new NetworkSceneId((uint)newSceneId);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000089D8 File Offset: 0x00006BD8
		internal void UpdateClientServer(bool isClientFlag, bool isServerFlag)
		{
			this.m_IsClient = (this.m_IsClient || isClientFlag);
			this.m_IsServer = (this.m_IsServer || isServerFlag);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000089F8 File Offset: 0x00006BF8
		internal void SetNoServer()
		{
			this.m_IsServer = false;
			this.SetNetworkInstanceId(NetworkInstanceId.Zero);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00008A0C File Offset: 0x00006C0C
		internal void SetNotLocalPlayer()
		{
			this.m_IsLocalPlayer = false;
			if (NetworkServer.active && NetworkServer.localClientActive)
			{
				return;
			}
			this.m_HasAuthority = false;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00008A34 File Offset: 0x00006C34
		internal void RemoveObserverInternal(NetworkConnection conn)
		{
			if (this.m_Observers != null)
			{
				this.m_Observers.Remove(conn);
				this.m_ObserverConnections.Remove(conn.connectionId);
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00008A60 File Offset: 0x00006C60
		private void OnDestroy()
		{
			if (this.m_IsServer && NetworkServer.active)
			{
				NetworkServer.Destroy(base.gameObject);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00008A84 File Offset: 0x00006C84
		internal void OnStartServer(bool allowNonZeroNetId)
		{
			if (this.m_IsServer)
			{
				return;
			}
			this.m_IsServer = true;
			if (this.m_LocalPlayerAuthority)
			{
				this.m_HasAuthority = false;
			}
			else
			{
				this.m_HasAuthority = true;
			}
			this.m_Observers = new List<NetworkConnection>();
			this.m_ObserverConnections = new HashSet<int>();
			this.CacheBehaviours();
			if (this.netId.IsEmpty())
			{
				this.m_NetId = NetworkIdentity.GetNextNetworkId();
			}
			else if (!allowNonZeroNetId)
			{
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Object has non-zero netId ",
						this.netId,
						" for ",
						base.gameObject
					}));
				}
				return;
			}
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"OnStartServer ",
					base.gameObject,
					" GUID:",
					this.netId
				}));
			}
			NetworkServer.instance.SetLocalObjectOnServer(this.netId, base.gameObject);
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				try
				{
					networkBehaviour.OnStartServer();
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception in OnStartServer:" + ex.Message + " " + ex.StackTrace);
				}
			}
			if (NetworkClient.active && NetworkServer.localClientActive)
			{
				ClientScene.SetLocalObject(this.netId, base.gameObject);
				this.OnStartClient();
			}
			if (this.m_HasAuthority)
			{
				this.OnStartAuthority();
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00008C44 File Offset: 0x00006E44
		internal void OnStartClient()
		{
			if (!this.m_IsClient)
			{
				this.m_IsClient = true;
			}
			this.CacheBehaviours();
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"OnStartClient ",
					base.gameObject,
					" GUID:",
					this.netId,
					" localPlayerAuthority:",
					this.localPlayerAuthority
				}));
			}
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				try
				{
					networkBehaviour.PreStartClient();
					networkBehaviour.OnStartClient();
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception in OnStartClient:" + ex.Message + " " + ex.StackTrace);
				}
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00008D2C File Offset: 0x00006F2C
		internal void OnStartAuthority()
		{
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				try
				{
					networkBehaviour.OnStartAuthority();
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception in OnStartAuthority:" + ex.Message + " " + ex.StackTrace);
				}
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00008D9C File Offset: 0x00006F9C
		internal void OnStopAuthority()
		{
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				try
				{
					networkBehaviour.OnStopAuthority();
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception in OnStopAuthority:" + ex.Message + " " + ex.StackTrace);
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00008E0C File Offset: 0x0000700C
		internal void OnSetLocalVisibility(bool vis)
		{
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				try
				{
					networkBehaviour.OnSetLocalVisibility(vis);
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception in OnSetLocalVisibility:" + ex.Message + " " + ex.StackTrace);
				}
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00008E80 File Offset: 0x00007080
		internal bool OnCheckObserver(NetworkConnection conn)
		{
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				try
				{
					if (!networkBehaviour.OnCheckObserver(conn))
					{
						return false;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception in OnCheckObserver:" + ex.Message + " " + ex.StackTrace);
				}
			}
			return true;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00008F00 File Offset: 0x00007100
		internal void UNetSerializeAllVars(NetworkWriter writer)
		{
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				networkBehaviour.OnSerialize(writer, true);
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00008F38 File Offset: 0x00007138
		internal void HandleClientAuthority(bool authority)
		{
			if (!this.localPlayerAuthority)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleClientAuthority " + base.gameObject + " does not have localPlayerAuthority");
				}
				return;
			}
			this.ForceAuthority(authority);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00008F74 File Offset: 0x00007174
		private bool GetInvokeComponent(int cmdHash, Type invokeClass, out NetworkBehaviour invokeComponent)
		{
			NetworkBehaviour networkBehaviour = null;
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour2 = this.m_NetworkBehaviours[i];
				if (networkBehaviour2.GetType() == invokeClass || networkBehaviour2.GetType().IsSubclassOf(invokeClass))
				{
					networkBehaviour = networkBehaviour2;
					break;
				}
			}
			if (networkBehaviour == null)
			{
				string cmdHashHandlerName = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Found no behaviour for incoming [",
						cmdHashHandlerName,
						"] on ",
						base.gameObject,
						",  the server and client should have the same NetworkBehaviour instances [netId=",
						this.netId,
						"]."
					}));
				}
				invokeComponent = null;
				return false;
			}
			invokeComponent = networkBehaviour;
			return true;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000903C File Offset: 0x0000723C
		internal void HandleSyncEvent(int cmdHash, NetworkReader reader)
		{
			if (base.gameObject == null)
			{
				string cmdHashHandlerName = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logWarn)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"SyncEvent [",
						cmdHashHandlerName,
						"] received for deleted object [netId=",
						this.netId,
						"]"
					}));
				}
				return;
			}
			Type invokeClass;
			NetworkBehaviour.CmdDelegate cmdDelegate;
			if (!NetworkBehaviour.GetInvokerForHashSyncEvent(cmdHash, out invokeClass, out cmdDelegate))
			{
				string cmdHashHandlerName2 = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Found no receiver for incoming [",
						cmdHashHandlerName2,
						"] on ",
						base.gameObject,
						",  the server and client should have the same NetworkBehaviour instances [netId=",
						this.netId,
						"]."
					}));
				}
				return;
			}
			NetworkBehaviour obj;
			if (!this.GetInvokeComponent(cmdHash, invokeClass, out obj))
			{
				string cmdHashHandlerName3 = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logWarn)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"SyncEvent [",
						cmdHashHandlerName3,
						"] handler not found [netId=",
						this.netId,
						"]"
					}));
				}
				return;
			}
			cmdDelegate(obj, reader);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000917C File Offset: 0x0000737C
		internal void HandleSyncList(int cmdHash, NetworkReader reader)
		{
			if (base.gameObject == null)
			{
				string cmdHashHandlerName = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logWarn)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"SyncList [",
						cmdHashHandlerName,
						"] received for deleted object [netId=",
						this.netId,
						"]"
					}));
				}
				return;
			}
			Type invokeClass;
			NetworkBehaviour.CmdDelegate cmdDelegate;
			if (!NetworkBehaviour.GetInvokerForHashSyncList(cmdHash, out invokeClass, out cmdDelegate))
			{
				string cmdHashHandlerName2 = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Found no receiver for incoming [",
						cmdHashHandlerName2,
						"] on ",
						base.gameObject,
						",  the server and client should have the same NetworkBehaviour instances [netId=",
						this.netId,
						"]."
					}));
				}
				return;
			}
			NetworkBehaviour obj;
			if (!this.GetInvokeComponent(cmdHash, invokeClass, out obj))
			{
				string cmdHashHandlerName3 = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logWarn)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"SyncList [",
						cmdHashHandlerName3,
						"] handler not found [netId=",
						this.netId,
						"]"
					}));
				}
				return;
			}
			cmdDelegate(obj, reader);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000092BC File Offset: 0x000074BC
		internal void HandleCommand(int cmdHash, NetworkReader reader)
		{
			if (base.gameObject == null)
			{
				string cmdHashHandlerName = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logWarn)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"Command [",
						cmdHashHandlerName,
						"] received for deleted object [netId=",
						this.netId,
						"]"
					}));
				}
				return;
			}
			Type invokeClass;
			NetworkBehaviour.CmdDelegate cmdDelegate;
			if (!NetworkBehaviour.GetInvokerForHashCommand(cmdHash, out invokeClass, out cmdDelegate))
			{
				string cmdHashHandlerName2 = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Found no receiver for incoming [",
						cmdHashHandlerName2,
						"] on ",
						base.gameObject,
						",  the server and client should have the same NetworkBehaviour instances [netId=",
						this.netId,
						"]."
					}));
				}
				return;
			}
			NetworkBehaviour obj;
			if (!this.GetInvokeComponent(cmdHash, invokeClass, out obj))
			{
				string cmdHashHandlerName3 = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logWarn)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"Command [",
						cmdHashHandlerName3,
						"] handler not found [netId=",
						this.netId,
						"]"
					}));
				}
				return;
			}
			cmdDelegate(obj, reader);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000093FC File Offset: 0x000075FC
		internal void HandleRPC(int cmdHash, NetworkReader reader)
		{
			if (base.gameObject == null)
			{
				string cmdHashHandlerName = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logWarn)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"ClientRpc [",
						cmdHashHandlerName,
						"] received for deleted object [netId=",
						this.netId,
						"]"
					}));
				}
				return;
			}
			Type invokeClass;
			NetworkBehaviour.CmdDelegate cmdDelegate;
			if (!NetworkBehaviour.GetInvokerForHashClientRpc(cmdHash, out invokeClass, out cmdDelegate))
			{
				string cmdHashHandlerName2 = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logError)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Found no receiver for incoming [",
						cmdHashHandlerName2,
						"] on ",
						base.gameObject,
						",  the server and client should have the same NetworkBehaviour instances [netId=",
						this.netId,
						"]."
					}));
				}
				return;
			}
			NetworkBehaviour obj;
			if (!this.GetInvokeComponent(cmdHash, invokeClass, out obj))
			{
				string cmdHashHandlerName3 = NetworkBehaviour.GetCmdHashHandlerName(cmdHash);
				if (LogFilter.logWarn)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"ClientRpc [",
						cmdHashHandlerName3,
						"] handler not found [netId=",
						this.netId,
						"]"
					}));
				}
				return;
			}
			cmdDelegate(obj, reader);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000953C File Offset: 0x0000773C
		internal void UNetUpdate()
		{
			uint num = 0U;
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				int dirtyChannel = networkBehaviour.GetDirtyChannel();
				if (dirtyChannel != -1)
				{
					num |= 1U << dirtyChannel;
				}
			}
			if (num == 0U)
			{
				return;
			}
			for (int j = 0; j < NetworkServer.numChannels; j++)
			{
				if ((num & 1U << j) != 0U)
				{
					NetworkIdentity.s_UpdateWriter.StartMessage(8);
					NetworkIdentity.s_UpdateWriter.Write(this.netId);
					bool flag = false;
					for (int k = 0; k < this.m_NetworkBehaviours.Length; k++)
					{
						short position = NetworkIdentity.s_UpdateWriter.Position;
						NetworkBehaviour networkBehaviour2 = this.m_NetworkBehaviours[k];
						if (networkBehaviour2.GetDirtyChannel() != j)
						{
							networkBehaviour2.OnSerialize(NetworkIdentity.s_UpdateWriter, false);
						}
						else
						{
							if (networkBehaviour2.OnSerialize(NetworkIdentity.s_UpdateWriter, false))
							{
								networkBehaviour2.ClearAllDirtyBits();
								flag = true;
							}
							if (NetworkIdentity.s_UpdateWriter.Position - position > (short)NetworkServer.maxPacketSize && LogFilter.logWarn)
							{
								Debug.LogWarning(string.Concat(new object[]
								{
									"Large state update of ",
									(int)(NetworkIdentity.s_UpdateWriter.Position - position),
									" bytes for netId:",
									this.netId,
									" from script:",
									networkBehaviour2
								}));
							}
						}
					}
					if (flag)
					{
						NetworkIdentity.s_UpdateWriter.FinishMessage();
						NetworkServer.SendWriterToReady(base.gameObject, NetworkIdentity.s_UpdateWriter, j);
					}
				}
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000096DC File Offset: 0x000078DC
		internal void OnUpdateVars(NetworkReader reader, bool initialState)
		{
			if (initialState && this.m_NetworkBehaviours == null)
			{
				this.m_NetworkBehaviours = base.GetComponents<NetworkBehaviour>();
			}
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				networkBehaviour.OnDeserialize(reader, initialState);
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00009730 File Offset: 0x00007930
		internal void SetLocalPlayer(short localPlayerControllerId)
		{
			this.m_IsLocalPlayer = true;
			this.m_PlayerId = localPlayerControllerId;
			bool hasAuthority = this.m_HasAuthority;
			if (this.localPlayerAuthority)
			{
				this.m_HasAuthority = true;
			}
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				networkBehaviour.OnStartLocalPlayer();
				if (this.localPlayerAuthority && !hasAuthority)
				{
					networkBehaviour.OnStartAuthority();
				}
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000097A4 File Offset: 0x000079A4
		internal void SetConnectionToServer(NetworkConnection conn)
		{
			this.m_ConnectionToServer = conn;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000097B0 File Offset: 0x000079B0
		internal void SetConnectionToClient(NetworkConnection conn, short newPlayerControllerId)
		{
			this.m_PlayerId = newPlayerControllerId;
			this.m_ConnectionToClient = conn;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000097C0 File Offset: 0x000079C0
		internal void OnNetworkDestroy()
		{
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				networkBehaviour.OnNetworkDestroy();
			}
			this.m_IsServer = false;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000097FC File Offset: 0x000079FC
		internal void ClearObservers()
		{
			if (this.m_Observers != null)
			{
				int count = this.m_Observers.Count;
				for (int i = 0; i < count; i++)
				{
					NetworkConnection networkConnection = this.m_Observers[i];
					networkConnection.RemoveFromVisList(this, true);
				}
				this.m_Observers.Clear();
				this.m_ObserverConnections.Clear();
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00009860 File Offset: 0x00007A60
		internal void AddObserver(NetworkConnection conn)
		{
			if (this.m_Observers == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("AddObserver for " + base.gameObject + " observer list is null");
				}
				return;
			}
			if (this.m_ObserverConnections.Contains(conn.connectionId))
			{
				if (LogFilter.logDebug)
				{
					Debug.Log(string.Concat(new object[]
					{
						"Duplicate observer ",
						conn.address,
						" added for ",
						base.gameObject
					}));
				}
				return;
			}
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Added observer ",
					conn.address,
					" added for ",
					base.gameObject
				}));
			}
			this.m_Observers.Add(conn);
			this.m_ObserverConnections.Add(conn.connectionId);
			conn.AddToVisList(this);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00009954 File Offset: 0x00007B54
		internal void RemoveObserver(NetworkConnection conn)
		{
			if (this.m_Observers == null)
			{
				return;
			}
			this.m_Observers.Remove(conn);
			this.m_ObserverConnections.Remove(conn.connectionId);
			conn.RemoveFromVisList(this, false);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000998C File Offset: 0x00007B8C
		public void RebuildObservers(bool initialize)
		{
			if (this.m_Observers == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			HashSet<NetworkConnection> hashSet = new HashSet<NetworkConnection>();
			HashSet<NetworkConnection> hashSet2 = new HashSet<NetworkConnection>(this.m_Observers);
			for (int i = 0; i < this.m_NetworkBehaviours.Length; i++)
			{
				NetworkBehaviour networkBehaviour = this.m_NetworkBehaviours[i];
				flag2 |= networkBehaviour.OnRebuildObservers(hashSet, initialize);
			}
			if (!flag2)
			{
				if (initialize)
				{
					foreach (NetworkConnection networkConnection in NetworkServer.connections)
					{
						if (networkConnection != null)
						{
							if (networkConnection.isReady)
							{
								this.AddObserver(networkConnection);
							}
						}
					}
					foreach (NetworkConnection networkConnection2 in NetworkServer.localConnections)
					{
						if (networkConnection2 != null)
						{
							if (networkConnection2.isReady)
							{
								this.AddObserver(networkConnection2);
							}
						}
					}
				}
				return;
			}
			foreach (NetworkConnection networkConnection3 in hashSet)
			{
				if (networkConnection3 != null)
				{
					if (!networkConnection3.isReady)
					{
						if (LogFilter.logWarn)
						{
							Debug.LogWarning(string.Concat(new object[]
							{
								"Observer is not ready for ",
								base.gameObject,
								" ",
								networkConnection3
							}));
						}
					}
					else if (initialize || !hashSet2.Contains(networkConnection3))
					{
						networkConnection3.AddToVisList(this);
						if (LogFilter.logDebug)
						{
							Debug.Log(string.Concat(new object[]
							{
								"New Observer for ",
								base.gameObject,
								" ",
								networkConnection3
							}));
						}
						flag = true;
					}
				}
			}
			foreach (NetworkConnection networkConnection4 in hashSet2)
			{
				if (!hashSet.Contains(networkConnection4))
				{
					networkConnection4.RemoveFromVisList(this, false);
					if (LogFilter.logDebug)
					{
						Debug.Log(string.Concat(new object[]
						{
							"Removed Observer for ",
							base.gameObject,
							" ",
							networkConnection4
						}));
					}
					flag = true;
				}
			}
			if (initialize)
			{
				foreach (NetworkConnection item in NetworkServer.localConnections)
				{
					if (!hashSet.Contains(item))
					{
						this.OnSetLocalVisibility(false);
					}
				}
			}
			if (!flag)
			{
				return;
			}
			this.m_Observers = new List<NetworkConnection>(hashSet);
			this.m_ObserverConnections.Clear();
			foreach (NetworkConnection networkConnection5 in this.m_Observers)
			{
				this.m_ObserverConnections.Add(networkConnection5.connectionId);
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00009D18 File Offset: 0x00007F18
		public bool RemoveClientAuthority(NetworkConnection conn)
		{
			if (!this.isServer)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("RemoveClientAuthority can only be call on the server for spawned objects.");
				}
				return false;
			}
			if (this.connectionToClient != null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("RemoveClientAuthority cannot remove authority for a player object");
				}
				return false;
			}
			if (this.m_ClientAuthorityOwner == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("RemoveClientAuthority for " + base.gameObject + " has no clientAuthority owner.");
				}
				return false;
			}
			if (this.m_ClientAuthorityOwner != conn)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("RemoveClientAuthority for " + base.gameObject + " has different owner.");
				}
				return false;
			}
			this.m_ClientAuthorityOwner.RemoveOwnedObject(this);
			this.m_ClientAuthorityOwner = null;
			this.ForceAuthority(true);
			conn.Send(15, new ClientAuthorityMessage
			{
				netId = this.netId,
				authority = false
			});
			if (NetworkIdentity.clientAuthorityCallback != null)
			{
				NetworkIdentity.clientAuthorityCallback(conn, this, false);
			}
			return true;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00009E20 File Offset: 0x00008020
		public bool AssignClientAuthority(NetworkConnection conn)
		{
			if (!this.isServer)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("AssignClientAuthority can only be call on the server for spawned objects.");
				}
				return false;
			}
			if (!this.localPlayerAuthority)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("AssignClientAuthority can only be used for NetworkIdentity component with LocalPlayerAuthority set.");
				}
				return false;
			}
			if (this.m_ClientAuthorityOwner != null && conn != this.m_ClientAuthorityOwner)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("AssignClientAuthority for " + base.gameObject + " already has an owner. Use RemoveClientAuthority() first.");
				}
				return false;
			}
			if (conn == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("AssignClientAuthority for " + base.gameObject + " owner cannot be null. Use RemoveClientAuthority() instead.");
				}
				return false;
			}
			this.m_ClientAuthorityOwner = conn;
			this.m_ClientAuthorityOwner.AddOwnedObject(this);
			this.ForceAuthority(false);
			conn.Send(15, new ClientAuthorityMessage
			{
				netId = this.netId,
				authority = true
			});
			if (NetworkIdentity.clientAuthorityCallback != null)
			{
				NetworkIdentity.clientAuthorityCallback(conn, this, true);
			}
			return true;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00009F30 File Offset: 0x00008130
		internal static void UNetStaticUpdate()
		{
			NetworkServer.Update();
			NetworkClient.UpdateClients();
			NetworkManager.UpdateScene();
		}

		// Token: 0x040000ED RID: 237
		[SerializeField]
		private NetworkSceneId m_SceneId;

		// Token: 0x040000EE RID: 238
		[SerializeField]
		private NetworkHash128 m_AssetId;

		// Token: 0x040000EF RID: 239
		[SerializeField]
		private bool m_ServerOnly;

		// Token: 0x040000F0 RID: 240
		[SerializeField]
		private bool m_LocalPlayerAuthority;

		// Token: 0x040000F1 RID: 241
		private bool m_IsClient;

		// Token: 0x040000F2 RID: 242
		private bool m_IsServer;

		// Token: 0x040000F3 RID: 243
		private bool m_HasAuthority;

		// Token: 0x040000F4 RID: 244
		private NetworkInstanceId m_NetId;

		// Token: 0x040000F5 RID: 245
		private bool m_IsLocalPlayer;

		// Token: 0x040000F6 RID: 246
		private NetworkConnection m_ConnectionToServer;

		// Token: 0x040000F7 RID: 247
		private NetworkConnection m_ConnectionToClient;

		// Token: 0x040000F8 RID: 248
		private short m_PlayerId = -1;

		// Token: 0x040000F9 RID: 249
		private NetworkBehaviour[] m_NetworkBehaviours;

		// Token: 0x040000FA RID: 250
		private HashSet<int> m_ObserverConnections;

		// Token: 0x040000FB RID: 251
		private List<NetworkConnection> m_Observers;

		// Token: 0x040000FC RID: 252
		private NetworkConnection m_ClientAuthorityOwner;

		// Token: 0x040000FD RID: 253
		private static uint s_NextNetworkId = 1U;

		// Token: 0x040000FE RID: 254
		private static NetworkWriter s_UpdateWriter = new NetworkWriter();

		// Token: 0x040000FF RID: 255
		public static NetworkIdentity.ClientAuthorityCallback clientAuthorityCallback;

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x0600017D RID: 381
		public delegate void ClientAuthorityCallback(NetworkConnection conn, NetworkIdentity uv, bool authorityState);
	}
}
