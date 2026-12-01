using System;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020005E4 RID: 1508
	public class NetworkWS : Network
	{
		// Token: 0x060029E1 RID: 10721 RVA: 0x000AA414 File Offset: 0x000A8614
		public NetworkWS()
		{
			this._deferred = new Deferred(4);
			this._sendBuffer = new Buffer(65536);
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x000AA444 File Offset: 0x000A8644
		public override void Dispose()
		{
			this._deferred.Dispose();
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
			base.Dispose();
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000AA480 File Offset: 0x000A8680
		public override void Update()
		{
			this._deferred.Dispatch();
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x000AA490 File Offset: 0x000A8690
		public override void Connect(string url, uint connId)
		{
			Debug.Log("Connecting to " + url, new object[0]);
			byte[] bytes = BitConverter.GetBytes(connId);
			this._socket = new WebSocket();
			this._socket.OnData += this.OnSocketReceive;
			this._socket.OnConnect += this.OnSocketConnect;
			this._socket.OnError += this.OnSocketError;
			this._socket.PingTimeout = 5000;
			this._socket.ConnectAsync(new Uri(url), "io.sparx.game", bytes);
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x000AA534 File Offset: 0x000A8734
		public override void Disconnect(bool now)
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
			base.DispatchDisconnect(string.Empty);
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000AA56C File Offset: 0x000A876C
		public override void SendTo(uint playerId, Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = (byte)((Channel)15 & packet.Channel);
			if (playerId != 0U)
			{
				b |= 64;
				this._sendBuffer.WriteByte(b);
				this._sendBuffer.WriteUInt32LE(playerId);
			}
			else
			{
				this._sendBuffer.WriteByte(b);
			}
			this._sendBuffer.WriteBuffer(packet.Data);
			if (this._socket != null)
			{
				this._socket.SendBinary(this._sendBuffer);
			}
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000AA5F4 File Offset: 0x000A87F4
		public override void Broadcast(Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = (byte)((Channel)15 & packet.Channel);
			b |= 128;
			this._sendBuffer.WriteByte(b);
			this._sendBuffer.WriteBuffer(packet.Data);
			if (this._socket != null)
			{
				this._socket.SendBinary(this._sendBuffer);
			}
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000AA65C File Offset: 0x000A885C
		private void OnSocketError(string error)
		{
			Debug.LogError("Socket error!: " + error, new object[0]);
			this._deferred.Defer(new Action<string>(base.DispatchError), new object[]
			{
				"ID_SPARX_ERROR_LOST_CONNECT"
			});
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000AA69C File Offset: 0x000A889C
		private void OnSocketConnect()
		{
			Debug.Log("NetworkWS: Connected", new object[0]);
			this._deferred.Defer(new Action(base.DispatchConnect), new object[0]);
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000AA6CC File Offset: 0x000A88CC
		private void OnSocketReceive(byte[] data)
		{
			try
			{
				Buffer buffer = new Buffer(data, false);
				byte b = buffer.ReadByte();
				byte channel = b & 15;
				uint num = 0U;
				if ((b & 64) != 0)
				{
					num = buffer.ReadUInt32LE();
				}
				Buffer buffer2 = buffer.Remaining();
				Packet packet = new Packet((Channel)channel, buffer2);
				this._deferred.Defer(new Action<uint, Packet>(base.DispatchReceive), new object[]
				{
					num,
					packet
				});
			}
			catch (Exception ex)
			{
				this._deferred.Defer(new Action<string>(base.DispatchError), new object[]
				{
					"error occured decoding packet : " + ex.ToString()
				});
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060029EB RID: 10731 RVA: 0x000AA798 File Offset: 0x000A8998
		public override NetworkStats Stats
		{
			get
			{
				return default(NetworkStats);
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060029EC RID: 10732 RVA: 0x000AA7B0 File Offset: 0x000A89B0
		public override bool IsLocal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400198B RID: 6539
		private WebSocket _socket;

		// Token: 0x0400198C RID: 6540
		private Deferred _deferred;

		// Token: 0x0400198D RID: 6541
		private Buffer _sendBuffer;

		// Token: 0x020005E5 RID: 1509
		private enum PacketMask
		{
			// Token: 0x0400198F RID: 6543
			None,
			// Token: 0x04001990 RID: 6544
			Broadcast = 128,
			// Token: 0x04001991 RID: 6545
			Player = 64,
			// Token: 0x04001992 RID: 6546
			Channel = 15
		}
	}
}
