using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Networking.NetworkSystem;
using UnityEngine.SceneManagement;

namespace UnityEngine.Networking
{
	// Token: 0x02000020 RID: 32
	[AddComponentMenu("Network/NetworkLobbyManager")]
	public class NetworkLobbyManager : NetworkManager
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000A050 File Offset: 0x00008250
		// (set) Token: 0x0600018C RID: 396 RVA: 0x0000A058 File Offset: 0x00008258
		public bool showLobbyGUI
		{
			get
			{
				return this.m_ShowLobbyGUI;
			}
			set
			{
				this.m_ShowLobbyGUI = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000A064 File Offset: 0x00008264
		// (set) Token: 0x0600018E RID: 398 RVA: 0x0000A06C File Offset: 0x0000826C
		public int maxPlayers
		{
			get
			{
				return this.m_MaxPlayers;
			}
			set
			{
				this.m_MaxPlayers = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000A078 File Offset: 0x00008278
		// (set) Token: 0x06000190 RID: 400 RVA: 0x0000A080 File Offset: 0x00008280
		public int maxPlayersPerConnection
		{
			get
			{
				return this.m_MaxPlayersPerConnection;
			}
			set
			{
				this.m_MaxPlayersPerConnection = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000A08C File Offset: 0x0000828C
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000A094 File Offset: 0x00008294
		public int minPlayers
		{
			get
			{
				return this.m_MinPlayers;
			}
			set
			{
				this.m_MinPlayers = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000A0A0 File Offset: 0x000082A0
		// (set) Token: 0x06000194 RID: 404 RVA: 0x0000A0A8 File Offset: 0x000082A8
		public NetworkLobbyPlayer lobbyPlayerPrefab
		{
			get
			{
				return this.m_LobbyPlayerPrefab;
			}
			set
			{
				this.m_LobbyPlayerPrefab = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000A0B4 File Offset: 0x000082B4
		// (set) Token: 0x06000196 RID: 406 RVA: 0x0000A0BC File Offset: 0x000082BC
		public GameObject gamePlayerPrefab
		{
			get
			{
				return this.m_GamePlayerPrefab;
			}
			set
			{
				this.m_GamePlayerPrefab = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000A0C8 File Offset: 0x000082C8
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000A0D0 File Offset: 0x000082D0
		public string lobbyScene
		{
			get
			{
				return this.m_LobbyScene;
			}
			set
			{
				this.m_LobbyScene = value;
				base.offlineScene = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000A0E0 File Offset: 0x000082E0
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000A0E8 File Offset: 0x000082E8
		public string playScene
		{
			get
			{
				return this.m_PlayScene;
			}
			set
			{
				this.m_PlayScene = value;
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000A0F4 File Offset: 0x000082F4
		private void OnValidate()
		{
			if (this.m_MaxPlayers <= 0)
			{
				this.m_MaxPlayers = 1;
			}
			if (this.m_MaxPlayersPerConnection <= 0)
			{
				this.m_MaxPlayersPerConnection = 1;
			}
			if (this.m_MaxPlayersPerConnection > this.maxPlayers)
			{
				this.m_MaxPlayersPerConnection = this.maxPlayers;
			}
			if (this.m_MinPlayers < 0)
			{
				this.m_MinPlayers = 0;
			}
			if (this.m_MinPlayers > this.m_MaxPlayers)
			{
				this.m_MinPlayers = this.m_MaxPlayers;
			}
			if (this.m_LobbyPlayerPrefab != null)
			{
				NetworkIdentity component = this.m_LobbyPlayerPrefab.GetComponent<NetworkIdentity>();
				if (component == null)
				{
					this.m_LobbyPlayerPrefab = null;
					Debug.LogWarning("LobbyPlayer prefab must have a NetworkIdentity component.");
				}
			}
			if (this.m_GamePlayerPrefab != null)
			{
				NetworkIdentity component2 = this.m_GamePlayerPrefab.GetComponent<NetworkIdentity>();
				if (component2 == null)
				{
					this.m_GamePlayerPrefab = null;
					Debug.LogWarning("GamePlayer prefab must have a NetworkIdentity component.");
				}
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000A1E8 File Offset: 0x000083E8
		private byte FindSlot()
		{
			byte b = 0;
			while ((int)b < this.maxPlayers)
			{
				if (this.lobbySlots[(int)b] == null)
				{
					return b;
				}
				b += 1;
			}
			return byte.MaxValue;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000A228 File Offset: 0x00008428
		private void SceneLoadedForPlayer(NetworkConnection conn, GameObject lobbyPlayerGameObject)
		{
			NetworkLobbyPlayer component = lobbyPlayerGameObject.GetComponent<NetworkLobbyPlayer>();
			if (component == null)
			{
				return;
			}
			string name = SceneManager.GetSceneAt(0).name;
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"NetworkLobby SceneLoadedForPlayer scene:",
					name,
					" ",
					conn
				}));
			}
			if (name == this.m_LobbyScene)
			{
				NetworkLobbyManager.PendingPlayer item;
				item.conn = conn;
				item.lobbyPlayer = lobbyPlayerGameObject;
				this.m_PendingPlayers.Add(item);
				return;
			}
			short playerControllerId = lobbyPlayerGameObject.GetComponent<NetworkIdentity>().playerControllerId;
			GameObject gameObject = this.OnLobbyServerCreateGamePlayer(conn, playerControllerId);
			if (gameObject == null)
			{
				Transform startPosition = base.GetStartPosition();
				if (startPosition != null)
				{
					gameObject = (GameObject)Object.Instantiate(this.gamePlayerPrefab, startPosition.position, startPosition.rotation);
				}
				else
				{
					gameObject = (GameObject)Object.Instantiate(this.gamePlayerPrefab, Vector3.zero, Quaternion.identity);
				}
			}
			if (!this.OnLobbyServerSceneLoadedForPlayer(lobbyPlayerGameObject, gameObject))
			{
				return;
			}
			NetworkServer.ReplacePlayerForConnection(conn, gameObject, playerControllerId);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000A34C File Offset: 0x0000854C
		private static int CheckConnectionIsReadyToBegin(NetworkConnection conn)
		{
			int num = 0;
			foreach (PlayerController playerController in conn.playerControllers)
			{
				if (playerController.IsValid)
				{
					NetworkLobbyPlayer component = playerController.gameObject.GetComponent<NetworkLobbyPlayer>();
					if (component.readyToBegin)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000A3C8 File Offset: 0x000085C8
		public void CheckReadyToBegin()
		{
			string name = SceneManager.GetSceneAt(0).name;
			if (name != this.m_LobbyScene)
			{
				return;
			}
			int num = 0;
			foreach (NetworkConnection networkConnection in NetworkServer.connections)
			{
				if (networkConnection != null)
				{
					num += NetworkLobbyManager.CheckConnectionIsReadyToBegin(networkConnection);
				}
			}
			if (this.m_MinPlayers > 0 && num < this.m_MinPlayers)
			{
				return;
			}
			this.m_PendingPlayers.Clear();
			this.OnLobbyServerPlayersReady();
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000A47C File Offset: 0x0000867C
		public void ServerReturnToLobby()
		{
			if (!NetworkServer.active)
			{
				Debug.Log("ServerReturnToLobby called on client");
				return;
			}
			this.ServerChangeScene(this.m_LobbyScene);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000A4A0 File Offset: 0x000086A0
		private void CallOnClientEnterLobby()
		{
			this.OnLobbyClientEnter();
			foreach (NetworkLobbyPlayer networkLobbyPlayer in this.lobbySlots)
			{
				if (!(networkLobbyPlayer == null))
				{
					networkLobbyPlayer.readyToBegin = false;
					networkLobbyPlayer.OnClientEnterLobby();
				}
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000A4F0 File Offset: 0x000086F0
		private void CallOnClientExitLobby()
		{
			this.OnLobbyClientExit();
			foreach (NetworkLobbyPlayer networkLobbyPlayer in this.lobbySlots)
			{
				if (!(networkLobbyPlayer == null))
				{
					networkLobbyPlayer.OnClientExitLobby();
				}
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000A53C File Offset: 0x0000873C
		public bool SendReturnToLobby()
		{
			if (this.client == null || !this.client.isConnected)
			{
				return false;
			}
			EmptyMessage msg = new EmptyMessage();
			this.client.Send(46, msg);
			return true;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000A57C File Offset: 0x0000877C
		public override void OnServerConnect(NetworkConnection conn)
		{
			if (base.numPlayers >= this.maxPlayers)
			{
				conn.Disconnect();
				return;
			}
			string name = SceneManager.GetSceneAt(0).name;
			if (name != this.m_LobbyScene)
			{
				conn.Disconnect();
				return;
			}
			base.OnServerConnect(conn);
			this.OnLobbyServerConnect(conn);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000A5D8 File Offset: 0x000087D8
		public override void OnServerDisconnect(NetworkConnection conn)
		{
			base.OnServerDisconnect(conn);
			for (int i = 0; i < this.lobbySlots.Length; i++)
			{
				NetworkLobbyPlayer networkLobbyPlayer = this.lobbySlots[i];
				if (!(networkLobbyPlayer == null))
				{
					if (networkLobbyPlayer.connectionToClient == conn)
					{
						this.lobbySlots[i] = null;
						NetworkServer.Destroy(networkLobbyPlayer.gameObject);
					}
				}
			}
			this.OnLobbyServerDisconnect(conn);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000A648 File Offset: 0x00008848
		public override void OnServerAddPlayer(NetworkConnection conn, short playerControllerId)
		{
			string name = SceneManager.GetSceneAt(0).name;
			if (name != this.m_LobbyScene)
			{
				return;
			}
			int num = 0;
			foreach (PlayerController playerController in conn.playerControllers)
			{
				if (playerController.IsValid)
				{
					num++;
				}
			}
			if (num >= this.maxPlayersPerConnection)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("NetworkLobbyManager no more players for this connection.");
				}
				EmptyMessage msg = new EmptyMessage();
				conn.Send(45, msg);
				return;
			}
			byte b = this.FindSlot();
			if (b == 255)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("NetworkLobbyManager no space for more players");
				}
				EmptyMessage msg2 = new EmptyMessage();
				conn.Send(45, msg2);
				return;
			}
			GameObject gameObject = this.OnLobbyServerCreateLobbyPlayer(conn, playerControllerId);
			if (gameObject == null)
			{
				gameObject = (GameObject)Object.Instantiate(this.lobbyPlayerPrefab.gameObject, Vector3.zero, Quaternion.identity);
			}
			NetworkLobbyPlayer component = gameObject.GetComponent<NetworkLobbyPlayer>();
			component.slot = b;
			this.lobbySlots[(int)b] = component;
			NetworkServer.AddPlayerForConnection(conn, gameObject, playerControllerId);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000A79C File Offset: 0x0000899C
		public override void OnServerRemovePlayer(NetworkConnection conn, PlayerController player)
		{
			short playerControllerId = player.playerControllerId;
			byte slot = player.gameObject.GetComponent<NetworkLobbyPlayer>().slot;
			this.lobbySlots[(int)slot] = null;
			base.OnServerRemovePlayer(conn, player);
			foreach (NetworkLobbyPlayer networkLobbyPlayer in this.lobbySlots)
			{
				if (networkLobbyPlayer != null)
				{
					networkLobbyPlayer.GetComponent<NetworkLobbyPlayer>().readyToBegin = false;
					NetworkLobbyManager.s_LobbyReadyToBeginMessage.slotId = networkLobbyPlayer.slot;
					NetworkLobbyManager.s_LobbyReadyToBeginMessage.readyState = false;
					NetworkServer.SendToReady(null, 43, NetworkLobbyManager.s_LobbyReadyToBeginMessage);
				}
			}
			this.OnLobbyServerPlayerRemoved(conn, playerControllerId);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000A840 File Offset: 0x00008A40
		public override void ServerChangeScene(string sceneName)
		{
			if (sceneName == this.m_LobbyScene)
			{
				foreach (NetworkLobbyPlayer networkLobbyPlayer in this.lobbySlots)
				{
					if (!(networkLobbyPlayer == null))
					{
						NetworkIdentity component = networkLobbyPlayer.GetComponent<NetworkIdentity>();
						PlayerController playerController;
						if (component.connectionToClient.GetPlayerController(component.playerControllerId, out playerController))
						{
							NetworkServer.Destroy(playerController.gameObject);
						}
						if (NetworkServer.active)
						{
							networkLobbyPlayer.GetComponent<NetworkLobbyPlayer>().readyToBegin = false;
							NetworkServer.ReplacePlayerForConnection(component.connectionToClient, networkLobbyPlayer.gameObject, component.playerControllerId);
						}
					}
				}
			}
			base.ServerChangeScene(sceneName);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000A8F0 File Offset: 0x00008AF0
		public override void OnServerSceneChanged(string sceneName)
		{
			if (sceneName != this.m_LobbyScene)
			{
				foreach (NetworkLobbyManager.PendingPlayer pendingPlayer in this.m_PendingPlayers)
				{
					this.SceneLoadedForPlayer(pendingPlayer.conn, pendingPlayer.lobbyPlayer);
				}
				this.m_PendingPlayers.Clear();
			}
			this.OnLobbyServerSceneChanged(sceneName);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000A97C File Offset: 0x00008B7C
		private void OnServerReadyToBeginMessage(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkLobbyManager OnServerReadyToBeginMessage");
			}
			netMsg.ReadMessage<LobbyReadyToBeginMessage>(NetworkLobbyManager.s_ReadyToBeginMessage);
			PlayerController playerController;
			if (!netMsg.conn.GetPlayerController((short)NetworkLobbyManager.s_ReadyToBeginMessage.slotId, out playerController))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkLobbyManager OnServerReadyToBeginMessage invalid playerControllerId " + NetworkLobbyManager.s_ReadyToBeginMessage.slotId);
				}
				return;
			}
			NetworkLobbyPlayer component = playerController.gameObject.GetComponent<NetworkLobbyPlayer>();
			component.readyToBegin = NetworkLobbyManager.s_ReadyToBeginMessage.readyState;
			NetworkServer.SendToReady(null, 43, new LobbyReadyToBeginMessage
			{
				slotId = component.slot,
				readyState = NetworkLobbyManager.s_ReadyToBeginMessage.readyState
			});
			this.CheckReadyToBegin();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000AA3C File Offset: 0x00008C3C
		private void OnServerSceneLoadedMessage(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkLobbyManager OnSceneLoadedMessage");
			}
			netMsg.ReadMessage<IntegerMessage>(NetworkLobbyManager.s_SceneLoadedMessage);
			PlayerController playerController;
			if (!netMsg.conn.GetPlayerController((short)NetworkLobbyManager.s_SceneLoadedMessage.value, out playerController))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkLobbyManager OnServerSceneLoadedMessage invalid playerControllerId " + NetworkLobbyManager.s_SceneLoadedMessage.value);
				}
				return;
			}
			this.SceneLoadedForPlayer(netMsg.conn, playerController.gameObject);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000AAC0 File Offset: 0x00008CC0
		private void OnServerReturnToLobbyMessage(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkLobbyManager OnServerReturnToLobbyMessage");
			}
			this.ServerReturnToLobby();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000AADC File Offset: 0x00008CDC
		public override void OnStartServer()
		{
			if (string.IsNullOrEmpty(this.m_LobbyScene))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkLobbyManager LobbyScene is empty. Set the LobbyScene in the inspector for the NetworkLobbyMangaer");
				}
				return;
			}
			if (string.IsNullOrEmpty(this.m_PlayScene))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkLobbyManager PlayScene is empty. Set the PlayScene in the inspector for the NetworkLobbyMangaer");
				}
				return;
			}
			if (this.lobbySlots.Length == 0)
			{
				this.lobbySlots = new NetworkLobbyPlayer[this.maxPlayers];
			}
			NetworkServer.RegisterHandler(43, new NetworkMessageDelegate(this.OnServerReadyToBeginMessage));
			NetworkServer.RegisterHandler(44, new NetworkMessageDelegate(this.OnServerSceneLoadedMessage));
			NetworkServer.RegisterHandler(46, new NetworkMessageDelegate(this.OnServerReturnToLobbyMessage));
			this.OnLobbyStartServer();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000AB90 File Offset: 0x00008D90
		public override void OnStartHost()
		{
			this.OnLobbyStartHost();
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000AB98 File Offset: 0x00008D98
		public override void OnStopHost()
		{
			this.OnLobbyStopHost();
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000ABA0 File Offset: 0x00008DA0
		public override void OnStartClient(NetworkClient lobbyClient)
		{
			if (this.lobbySlots.Length == 0)
			{
				this.lobbySlots = new NetworkLobbyPlayer[this.maxPlayers];
			}
			if (this.m_LobbyPlayerPrefab == null || this.m_LobbyPlayerPrefab.gameObject == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkLobbyManager no LobbyPlayer prefab is registered. Please add a LobbyPlayer prefab.");
				}
			}
			else
			{
				ClientScene.RegisterPrefab(this.m_LobbyPlayerPrefab.gameObject);
			}
			if (this.m_GamePlayerPrefab == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkLobbyManager no GamePlayer prefab is registered. Please add a GamePlayer prefab.");
				}
			}
			else
			{
				ClientScene.RegisterPrefab(this.m_GamePlayerPrefab);
			}
			lobbyClient.RegisterHandler(43, new NetworkMessageDelegate(this.OnClientReadyToBegin));
			lobbyClient.RegisterHandler(45, new NetworkMessageDelegate(this.OnClientAddPlayerFailedMessage));
			this.OnLobbyStartClient(lobbyClient);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000AC80 File Offset: 0x00008E80
		public override void OnClientConnect(NetworkConnection conn)
		{
			this.OnLobbyClientConnect(conn);
			this.CallOnClientEnterLobby();
			base.OnClientConnect(conn);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000AC98 File Offset: 0x00008E98
		public override void OnClientDisconnect(NetworkConnection conn)
		{
			this.OnLobbyClientDisconnect(conn);
			base.OnClientDisconnect(conn);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000ACA8 File Offset: 0x00008EA8
		public override void OnStopClient()
		{
			this.OnLobbyStopClient();
			this.CallOnClientExitLobby();
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000ACB8 File Offset: 0x00008EB8
		public override void OnClientSceneChanged(NetworkConnection conn)
		{
			string name = SceneManager.GetSceneAt(0).name;
			if (name == this.m_LobbyScene)
			{
				if (this.client.isConnected)
				{
					this.CallOnClientEnterLobby();
				}
			}
			else
			{
				this.CallOnClientExitLobby();
			}
			base.OnClientSceneChanged(conn);
			this.OnLobbyClientSceneChanged(conn);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000AD14 File Offset: 0x00008F14
		private void OnClientReadyToBegin(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<LobbyReadyToBeginMessage>(NetworkLobbyManager.s_LobbyReadyToBeginMessage);
			if ((int)NetworkLobbyManager.s_LobbyReadyToBeginMessage.slotId >= this.lobbySlots.Count<NetworkLobbyPlayer>())
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkLobbyManager OnClientReadyToBegin invalid lobby slot " + NetworkLobbyManager.s_LobbyReadyToBeginMessage.slotId);
				}
				return;
			}
			NetworkLobbyPlayer networkLobbyPlayer = this.lobbySlots[(int)NetworkLobbyManager.s_LobbyReadyToBeginMessage.slotId];
			if (networkLobbyPlayer == null || networkLobbyPlayer.gameObject == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkLobbyManager OnClientReadyToBegin no player at lobby slot " + NetworkLobbyManager.s_LobbyReadyToBeginMessage.slotId);
				}
				return;
			}
			networkLobbyPlayer.readyToBegin = NetworkLobbyManager.s_LobbyReadyToBeginMessage.readyState;
			networkLobbyPlayer.OnClientReady(NetworkLobbyManager.s_LobbyReadyToBeginMessage.readyState);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		private void OnClientAddPlayerFailedMessage(NetworkMessage netMsg)
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkLobbyManager Add Player failed.");
			}
			this.OnLobbyClientAddPlayerFailed();
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000AE04 File Offset: 0x00009004
		public virtual void OnLobbyStartHost()
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000AE08 File Offset: 0x00009008
		public virtual void OnLobbyStopHost()
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000AE0C File Offset: 0x0000900C
		public virtual void OnLobbyStartServer()
		{
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000AE10 File Offset: 0x00009010
		public virtual void OnLobbyServerConnect(NetworkConnection conn)
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000AE14 File Offset: 0x00009014
		public virtual void OnLobbyServerDisconnect(NetworkConnection conn)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000AE18 File Offset: 0x00009018
		public virtual void OnLobbyServerSceneChanged(string sceneName)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000AE1C File Offset: 0x0000901C
		public virtual GameObject OnLobbyServerCreateLobbyPlayer(NetworkConnection conn, short playerControllerId)
		{
			return null;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000AE20 File Offset: 0x00009020
		public virtual GameObject OnLobbyServerCreateGamePlayer(NetworkConnection conn, short playerControllerId)
		{
			return null;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000AE24 File Offset: 0x00009024
		public virtual void OnLobbyServerPlayerRemoved(NetworkConnection conn, short playerControllerId)
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000AE28 File Offset: 0x00009028
		public virtual bool OnLobbyServerSceneLoadedForPlayer(GameObject lobbyPlayer, GameObject gamePlayer)
		{
			return true;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000AE2C File Offset: 0x0000902C
		public virtual void OnLobbyServerPlayersReady()
		{
			this.ServerChangeScene(this.m_PlayScene);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000AE3C File Offset: 0x0000903C
		public virtual void OnLobbyClientEnter()
		{
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000AE40 File Offset: 0x00009040
		public virtual void OnLobbyClientExit()
		{
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000AE44 File Offset: 0x00009044
		public virtual void OnLobbyClientConnect(NetworkConnection conn)
		{
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000AE48 File Offset: 0x00009048
		public virtual void OnLobbyClientDisconnect(NetworkConnection conn)
		{
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000AE4C File Offset: 0x0000904C
		public virtual void OnLobbyStartClient(NetworkClient lobbyClient)
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000AE50 File Offset: 0x00009050
		public virtual void OnLobbyStopClient()
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000AE54 File Offset: 0x00009054
		public virtual void OnLobbyClientSceneChanged(NetworkConnection conn)
		{
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000AE58 File Offset: 0x00009058
		public virtual void OnLobbyClientAddPlayerFailed()
		{
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000AE5C File Offset: 0x0000905C
		private void OnGUI()
		{
			if (!this.showLobbyGUI)
			{
				return;
			}
			string name = SceneManager.GetSceneAt(0).name;
			if (name != this.m_LobbyScene)
			{
				return;
			}
			Rect position = new Rect(90f, 180f, 500f, 150f);
			GUI.Box(position, "Players:");
			if (NetworkClient.active)
			{
				Rect position2 = new Rect(100f, 300f, 120f, 20f);
				if (GUI.Button(position2, "Add Player"))
				{
					this.TryToAddPlayer();
				}
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000AEF8 File Offset: 0x000090F8
		public void TryToAddPlayer()
		{
			if (NetworkClient.active)
			{
				short num = -1;
				List<PlayerController> playerControllers = NetworkClient.allClients[0].connection.playerControllers;
				if (playerControllers.Count < this.maxPlayers)
				{
					num = (short)playerControllers.Count;
				}
				else
				{
					short num2 = 0;
					while ((int)num2 < this.maxPlayers)
					{
						if (!playerControllers[(int)num2].IsValid)
						{
							num = num2;
							break;
						}
						num2 += 1;
					}
				}
				if (LogFilter.logDebug)
				{
					Debug.Log(string.Concat(new object[]
					{
						"NetworkLobbyManager TryToAddPlayer controllerId ",
						num,
						" ready:",
						ClientScene.ready
					}));
				}
				if (num == -1)
				{
					if (LogFilter.logDebug)
					{
						Debug.Log("NetworkLobbyManager No Space!");
					}
					return;
				}
				if (ClientScene.ready)
				{
					ClientScene.AddPlayer(num);
				}
				else
				{
					ClientScene.AddPlayer(NetworkClient.allClients[0].connection, num);
				}
			}
			else if (LogFilter.logDebug)
			{
				Debug.Log("NetworkLobbyManager NetworkClient not active!");
			}
		}

		// Token: 0x04000103 RID: 259
		[SerializeField]
		private bool m_ShowLobbyGUI = true;

		// Token: 0x04000104 RID: 260
		[SerializeField]
		private int m_MaxPlayers = 4;

		// Token: 0x04000105 RID: 261
		[SerializeField]
		private int m_MaxPlayersPerConnection = 1;

		// Token: 0x04000106 RID: 262
		[SerializeField]
		private int m_MinPlayers;

		// Token: 0x04000107 RID: 263
		[SerializeField]
		private NetworkLobbyPlayer m_LobbyPlayerPrefab;

		// Token: 0x04000108 RID: 264
		[SerializeField]
		private GameObject m_GamePlayerPrefab;

		// Token: 0x04000109 RID: 265
		[SerializeField]
		private string m_LobbyScene = string.Empty;

		// Token: 0x0400010A RID: 266
		[SerializeField]
		private string m_PlayScene = string.Empty;

		// Token: 0x0400010B RID: 267
		private List<NetworkLobbyManager.PendingPlayer> m_PendingPlayers = new List<NetworkLobbyManager.PendingPlayer>();

		// Token: 0x0400010C RID: 268
		public NetworkLobbyPlayer[] lobbySlots;

		// Token: 0x0400010D RID: 269
		private static LobbyReadyToBeginMessage s_ReadyToBeginMessage = new LobbyReadyToBeginMessage();

		// Token: 0x0400010E RID: 270
		private static IntegerMessage s_SceneLoadedMessage = new IntegerMessage();

		// Token: 0x0400010F RID: 271
		private static LobbyReadyToBeginMessage s_LobbyReadyToBeginMessage = new LobbyReadyToBeginMessage();

		// Token: 0x02000021 RID: 33
		private struct PendingPlayer
		{
			// Token: 0x04000110 RID: 272
			public NetworkConnection conn;

			// Token: 0x04000111 RID: 273
			public GameObject lobbyPlayer;
		}
	}
}
