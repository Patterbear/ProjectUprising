using System;
using System.Collections.Generic;

namespace UnityEngine.Networking
{
	// Token: 0x02000009 RID: 9
	internal sealed class LocalClient : NetworkClient
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00003D98 File Offset: 0x00001F98
		public override void Disconnect()
		{
			ClientScene.HandleClientDisconnect(this.m_Connection);
			if (this.m_Connected)
			{
				this.PostInternalMessage(33);
				this.m_Connected = false;
			}
			this.m_AsyncConnect = NetworkClient.ConnectState.Disconnected;
			this.m_LocalServer.RemoveLocalClient(this.m_Connection);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003DD8 File Offset: 0x00001FD8
		internal void InternalConnectLocalServer(bool generateConnectMsg)
		{
			if (this.m_FreeMessages == null)
			{
				this.m_FreeMessages = new Stack<LocalClient.InternalMsg>();
				for (int i = 0; i < 64; i++)
				{
					LocalClient.InternalMsg t = default(LocalClient.InternalMsg);
					this.m_FreeMessages.Push(t);
				}
			}
			this.m_LocalServer = NetworkServer.instance;
			this.m_Connection = new ULocalConnectionToServer(this.m_LocalServer);
			base.SetHandlers(this.m_Connection);
			this.m_Connection.connectionId = this.m_LocalServer.AddLocalClient(this);
			this.m_AsyncConnect = NetworkClient.ConnectState.Connected;
			NetworkClient.SetActive(true);
			base.RegisterSystemHandlers(true);
			if (generateConnectMsg)
			{
				this.PostInternalMessage(32);
			}
			this.m_Connected = true;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003E8C File Offset: 0x0000208C
		internal override void Update()
		{
			this.ProcessInternalMessages();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003E94 File Offset: 0x00002094
		internal void AddLocalPlayer(PlayerController localPlayer)
		{
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Local client AddLocalPlayer ",
					localPlayer.gameObject.name,
					" conn=",
					this.m_Connection.connectionId
				}));
			}
			this.m_Connection.isReady = true;
			this.m_Connection.SetPlayerController(localPlayer);
			NetworkIdentity unetView = localPlayer.unetView;
			if (unetView != null)
			{
				ClientScene.SetLocalObject(unetView.netId, localPlayer.gameObject);
				unetView.SetConnectionToServer(this.m_Connection);
			}
			ClientScene.InternalAddPlayer(unetView, localPlayer.playerControllerId);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003F40 File Offset: 0x00002140
		private void PostInternalMessage(byte[] buffer, int channelId)
		{
			LocalClient.InternalMsg item;
			if (this.m_FreeMessages.Count == 0)
			{
				item = default(LocalClient.InternalMsg);
			}
			else
			{
				item = this.m_FreeMessages.Pop();
			}
			item.buffer = buffer;
			item.channelId = channelId;
			this.m_InternalMsgs.Add(item);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003F94 File Offset: 0x00002194
		private void PostInternalMessage(short msgType)
		{
			NetworkWriter networkWriter = new NetworkWriter();
			networkWriter.StartMessage(msgType);
			networkWriter.FinishMessage();
			this.PostInternalMessage(networkWriter.AsArray(), 0);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003FC4 File Offset: 0x000021C4
		private void ProcessInternalMessages()
		{
			if (this.m_InternalMsgs.Count == 0)
			{
				return;
			}
			List<LocalClient.InternalMsg> internalMsgs = this.m_InternalMsgs;
			this.m_InternalMsgs = this.m_InternalMsgs2;
			foreach (LocalClient.InternalMsg t in internalMsgs)
			{
				if (this.s_InternalMessage.reader == null)
				{
					this.s_InternalMessage.reader = new NetworkReader(t.buffer);
				}
				else
				{
					this.s_InternalMessage.reader.Replace(t.buffer);
				}
				this.s_InternalMessage.reader.ReadInt16();
				this.s_InternalMessage.channelId = t.channelId;
				this.s_InternalMessage.conn = base.connection;
				this.s_InternalMessage.msgType = this.s_InternalMessage.reader.ReadInt16();
				this.m_Connection.InvokeHandler(this.s_InternalMessage);
				this.m_FreeMessages.Push(t);
				base.connection.lastMessageTime = Time.time;
			}
			this.m_InternalMsgs = internalMsgs;
			this.m_InternalMsgs.Clear();
			foreach (LocalClient.InternalMsg item in this.m_InternalMsgs2)
			{
				this.m_InternalMsgs.Add(item);
			}
			this.m_InternalMsgs2.Clear();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00004164 File Offset: 0x00002364
		internal void InvokeHandlerOnClient(short msgType, MessageBase msg, int channelId)
		{
			NetworkWriter networkWriter = new NetworkWriter();
			networkWriter.StartMessage(msgType);
			msg.Serialize(networkWriter);
			networkWriter.FinishMessage();
			this.InvokeBytesOnClient(networkWriter.AsArray(), channelId);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004198 File Offset: 0x00002398
		internal void InvokeBytesOnClient(byte[] buffer, int channelId)
		{
			this.PostInternalMessage(buffer, channelId);
		}

		// Token: 0x04000030 RID: 48
		private const int k_InitialFreeMessagePoolSize = 64;

		// Token: 0x04000031 RID: 49
		private List<LocalClient.InternalMsg> m_InternalMsgs = new List<LocalClient.InternalMsg>();

		// Token: 0x04000032 RID: 50
		private List<LocalClient.InternalMsg> m_InternalMsgs2 = new List<LocalClient.InternalMsg>();

		// Token: 0x04000033 RID: 51
		private Stack<LocalClient.InternalMsg> m_FreeMessages;

		// Token: 0x04000034 RID: 52
		private NetworkServer m_LocalServer;

		// Token: 0x04000035 RID: 53
		private bool m_Connected;

		// Token: 0x04000036 RID: 54
		private NetworkMessage s_InternalMessage = new NetworkMessage();

		// Token: 0x0200000A RID: 10
		private struct InternalMsg
		{
			// Token: 0x04000037 RID: 55
			internal byte[] buffer;

			// Token: 0x04000038 RID: 56
			internal int channelId;
		}
	}
}
