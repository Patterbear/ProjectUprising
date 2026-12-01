using System;
using UnityEngine.Networking.NetworkSystem;
using UnityEngine.SceneManagement;

namespace UnityEngine.Networking
{
	// Token: 0x02000022 RID: 34
	[DisallowMultipleComponent]
	[AddComponentMenu("Network/NetworkLobbyPlayer")]
	public class NetworkLobbyPlayer : NetworkBehaviour
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000B028 File Offset: 0x00009228
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000B030 File Offset: 0x00009230
		public byte slot
		{
			get
			{
				return this.m_Slot;
			}
			set
			{
				this.m_Slot = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000B03C File Offset: 0x0000923C
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000B044 File Offset: 0x00009244
		public bool readyToBegin
		{
			get
			{
				return this.m_ReadyToBegin;
			}
			set
			{
				this.m_ReadyToBegin = value;
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000B050 File Offset: 0x00009250
		private void Start()
		{
			Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000B060 File Offset: 0x00009260
		public override void OnStartClient()
		{
			NetworkLobbyManager networkLobbyManager = NetworkManager.singleton as NetworkLobbyManager;
			if (networkLobbyManager)
			{
				networkLobbyManager.lobbySlots[(int)this.m_Slot] = this;
				this.m_ReadyToBegin = false;
				this.OnClientEnterLobby();
			}
			else
			{
				Debug.LogError("LobbyPlayer could not find a NetworkLobbyManager. The LobbyPlayer requires a NetworkLobbyManager object to function. Make sure that there is one in the scene.");
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000B0B0 File Offset: 0x000092B0
		public void SendReadyToBeginMessage()
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkLobbyPlayer SendReadyToBeginMessage");
			}
			NetworkLobbyManager networkLobbyManager = NetworkManager.singleton as NetworkLobbyManager;
			if (networkLobbyManager)
			{
				LobbyReadyToBeginMessage lobbyReadyToBeginMessage = new LobbyReadyToBeginMessage();
				lobbyReadyToBeginMessage.slotId = (byte)base.playerControllerId;
				lobbyReadyToBeginMessage.readyState = true;
				networkLobbyManager.client.Send(43, lobbyReadyToBeginMessage);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000B110 File Offset: 0x00009310
		public void SendNotReadyToBeginMessage()
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkLobbyPlayer SendReadyToBeginMessage");
			}
			NetworkLobbyManager networkLobbyManager = NetworkManager.singleton as NetworkLobbyManager;
			if (networkLobbyManager)
			{
				LobbyReadyToBeginMessage lobbyReadyToBeginMessage = new LobbyReadyToBeginMessage();
				lobbyReadyToBeginMessage.slotId = (byte)base.playerControllerId;
				lobbyReadyToBeginMessage.readyState = false;
				networkLobbyManager.client.Send(43, lobbyReadyToBeginMessage);
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000B170 File Offset: 0x00009370
		public void SendSceneLoadedMessage()
		{
			if (LogFilter.logDebug)
			{
				Debug.Log("NetworkLobbyPlayer SendSceneLoadedMessage");
			}
			NetworkLobbyManager networkLobbyManager = NetworkManager.singleton as NetworkLobbyManager;
			if (networkLobbyManager)
			{
				IntegerMessage msg = new IntegerMessage((int)base.playerControllerId);
				networkLobbyManager.client.Send(44, msg);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000B1C4 File Offset: 0x000093C4
		private void OnLevelWasLoaded()
		{
			NetworkLobbyManager networkLobbyManager = NetworkManager.singleton as NetworkLobbyManager;
			if (networkLobbyManager)
			{
				string name = SceneManager.GetSceneAt(0).name;
				if (name == networkLobbyManager.lobbyScene)
				{
					return;
				}
			}
			if (base.isLocalPlayer)
			{
				this.SendSceneLoadedMessage();
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000B21C File Offset: 0x0000941C
		public void RemovePlayer()
		{
			if (base.isLocalPlayer && !this.m_ReadyToBegin)
			{
				if (LogFilter.logDebug)
				{
					Debug.Log("NetworkLobbyPlayer RemovePlayer");
				}
				ClientScene.RemovePlayer(base.GetComponent<NetworkIdentity>().playerControllerId);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000B25C File Offset: 0x0000945C
		public virtual void OnClientEnterLobby()
		{
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000B260 File Offset: 0x00009460
		public virtual void OnClientExitLobby()
		{
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000B264 File Offset: 0x00009464
		public virtual void OnClientReady(bool readyState)
		{
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000B268 File Offset: 0x00009468
		public override bool OnSerialize(NetworkWriter writer, bool initialState)
		{
			writer.WritePackedUInt32(1U);
			writer.Write(this.m_Slot);
			writer.Write(this.m_ReadyToBegin);
			return true;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000B28C File Offset: 0x0000948C
		public override void OnDeserialize(NetworkReader reader, bool initialState)
		{
			if (reader.ReadPackedUInt32() == 0U)
			{
				return;
			}
			this.m_Slot = reader.ReadByte();
			this.m_ReadyToBegin = reader.ReadBoolean();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000B2C0 File Offset: 0x000094C0
		private void OnGUI()
		{
			if (!this.ShowLobbyGUI)
			{
				return;
			}
			NetworkLobbyManager networkLobbyManager = NetworkManager.singleton as NetworkLobbyManager;
			if (networkLobbyManager)
			{
				if (!networkLobbyManager.showLobbyGUI)
				{
					return;
				}
				string name = SceneManager.GetSceneAt(0).name;
				if (name != networkLobbyManager.lobbyScene)
				{
					return;
				}
			}
			Rect position = new Rect((float)(100 + this.m_Slot * 100), 200f, 90f, 20f);
			if (base.isLocalPlayer)
			{
				string text;
				if (this.m_ReadyToBegin)
				{
					text = "(Ready)";
				}
				else
				{
					text = "(Not Ready)";
				}
				GUI.Label(position, text);
				if (this.m_ReadyToBegin)
				{
					position.y += 25f;
					if (GUI.Button(position, "STOP"))
					{
						this.SendNotReadyToBeginMessage();
					}
				}
				else
				{
					position.y += 25f;
					if (GUI.Button(position, "START"))
					{
						this.SendReadyToBeginMessage();
					}
					position.y += 25f;
					if (GUI.Button(position, "Remove"))
					{
						ClientScene.RemovePlayer(base.GetComponent<NetworkIdentity>().playerControllerId);
					}
				}
			}
			else
			{
				GUI.Label(position, "Player [" + base.netId + "]");
				position.y += 25f;
				GUI.Label(position, "Ready [" + this.m_ReadyToBegin + "]");
			}
		}

		// Token: 0x04000112 RID: 274
		[SerializeField]
		public bool ShowLobbyGUI = true;

		// Token: 0x04000113 RID: 275
		private byte m_Slot;

		// Token: 0x04000114 RID: 276
		private bool m_ReadyToBegin;
	}
}
