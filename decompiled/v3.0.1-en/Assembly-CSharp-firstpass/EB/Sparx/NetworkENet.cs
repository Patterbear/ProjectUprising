using System;
using System.Collections;
using System.Collections.Generic;
using EB.ENet;

namespace EB.Sparx
{
	// Token: 0x020003E6 RID: 998
	public class NetworkENet : Network
	{
		// Token: 0x06001847 RID: 6215 RVA: 0x000669F8 File Offset: 0x00064BF8
		public NetworkENet()
		{
			if (!NetworkENet._initialized)
			{
				NetworkENet._initialized = true;
				Plugin.Initialize();
			}
			this._sendBuffer = new Buffer(65536);
			this._dT = DateTime.Now;
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x00066A34 File Offset: 0x00064C34
		public override void Dispose()
		{
			if (this._peer != null)
			{
				this._peer.Dispose();
				this._peer = null;
			}
			if (this._host != null)
			{
				this._host.Dispose();
				this._host = null;
			}
			base.Dispose();
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x00066A84 File Offset: 0x00064C84
		public override void Update()
		{
			if (this._host != null)
			{
				Event @event = default(Event);
				int num;
				for (;;)
				{
					num = Plugin.SerivceHost(this._host, out @event, 0U);
					if (num <= 0)
					{
						break;
					}
					switch (@event.type)
					{
					case EventType.EVENT_TYPE_CONNECT:
						Debug.Log("Got connect!", new object[0]);
						base.DispatchConnect();
						break;
					case EventType.EVENT_TYPE_DISCONNECT:
						Debug.Log(string.Concat(new object[]
						{
							"Got disconnect!",
							@event.channelID,
							" ",
							@event.data
						}), new object[0]);
						base.DispatchDisconnect(string.Empty);
						break;
					case EventType.EVENT_TYPE_RECEIVE:
					{
						Packet packet = @event.Packet;
						Buffer buffer = new Buffer(packet.Data, false);
						this._in.Add(buffer.Capacity);
						if (this._hmac == null || buffer.Verify(this._hmac))
						{
							byte b = buffer.ReadByte();
							uint playerId = 0U;
							if ((b & 64) != 0)
							{
								playerId = buffer.ReadUInt32LE();
							}
							Buffer buffer2 = buffer.Remaining();
							Packet packet2 = new Packet((Channel)@event.channelID, buffer2);
							base.DispatchReceive(playerId, packet2);
						}
						else
						{
							Debug.LogError("Failed to verify packet!!!!!", new object[0]);
						}
						packet.Dispose();
						break;
					}
					}
				}
				if (num < 0)
				{
					base.DispatchError(Localizer.GetString("ID_SPARX_ERROR_LOST_CONNECT"));
				}
			}
			DateTime now = DateTime.Now;
			float dT = (float)(now - this._dT).TotalSeconds;
			this._in.Update(dT);
			this._out.Update(dT);
			this._dT = now;
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x00066C64 File Offset: 0x00064E64
		public override void Connect(string url, uint connId)
		{
			Uri uri = new Uri(url);
			this._host = Plugin.CreateHost(default(Address), 1U, 4U, 0U, 0U);
			Hashtable obj = QueryString.Parse(uri.Query);
			if (Dot.Integer("compressed", obj, 0) == 1)
			{
				Debug.Log("Using compression", new object[0]);
				Plugin.Compress(this._host);
			}
			string value = Dot.String("signed", obj, null);
			if (!string.IsNullOrEmpty(value))
			{
				List<byte> list = new List<byte>();
				list.AddRange(Hub.Instance.Config.ApiKey.Value);
				list.AddRange(Encoding.GetBytes(connId.ToString()));
				this._hmac = Hmac.MD5(list.ToArray());
				Debug.Log("Using signed packets", new object[0]);
			}
			Address addr = default(Address);
			Plugin.Lookup(uri.Host, out addr);
			addr.port = (ushort)uri.Port;
			this._peer = Plugin.Connect(this._host, addr, 4U, connId);
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x00066D74 File Offset: 0x00064F74
		public override void Disconnect(bool now)
		{
			if (this._peer != null)
			{
				if (now)
				{
					Debug.Log("Disconnect NOW!", new object[0]);
					Plugin.PeerDisconnectNow(this._peer, 2U);
					base.DispatchDisconnect(string.Empty);
				}
				else
				{
					Plugin.PeerDisconnect(this._peer, 1U);
				}
			}
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x00066DCC File Offset: 0x00064FCC
		public override void SendTo(uint playerId, Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = 0;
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
			if (this._hmac != null)
			{
				this._sendBuffer.Sign(this._hmac);
			}
			ArraySegment<byte> arraySegment = this._sendBuffer.ToArraySegment(false);
			PacketFlag flags = PacketFlag.PACKET_FLAG_NONE;
			if (packet.Channel != Channel.Game_UnReliable)
			{
				flags = PacketFlag.PACKET_FLAG_RELIABLE;
			}
			this._out.Add(arraySegment.Count);
			Packet packet2 = Plugin.CreatePacket(arraySegment.Array, arraySegment.Count, flags);
			Plugin.Send(this._peer, (int)packet.Channel, packet2);
			packet2.Dispose();
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x00066EA8 File Offset: 0x000650A8
		public override void Broadcast(Packet packet)
		{
			this._sendBuffer.Reset();
			byte value = 128;
			this._sendBuffer.WriteByte(value);
			this._sendBuffer.WriteBuffer(packet.Data);
			if (this._hmac != null)
			{
				this._sendBuffer.Sign(this._hmac);
			}
			ArraySegment<byte> arraySegment = this._sendBuffer.ToArraySegment(false);
			PacketFlag flags = PacketFlag.PACKET_FLAG_NONE;
			if (packet.Channel != Channel.Game_UnReliable)
			{
				flags = PacketFlag.PACKET_FLAG_RELIABLE;
			}
			this._out.Add(arraySegment.Count);
			Packet packet2 = Plugin.CreatePacket(arraySegment.Array, arraySegment.Count, flags);
			Plugin.Send(this._peer, (int)packet.Channel, packet2);
			packet2.Dispose();
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x00066F5C File Offset: 0x0006515C
		public override NetworkStats Stats
		{
			get
			{
				NetworkStats result = default(NetworkStats);
				result.bandwidthIn = (int)this._in.rate;
				result.bandwidthOut = (int)this._out.rate;
				if (this._peer != null)
				{
					result.packetLoss = this._peer.PeerPacketLoss;
					result.roundTripTimeVariance = this._peer.PeerRoundTripTimeVariance;
				}
				return result;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600184F RID: 6223 RVA: 0x00066FC8 File Offset: 0x000651C8
		public override bool IsLocal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000FFB RID: 4091
		private Host _host;

		// Token: 0x04000FFC RID: 4092
		private Peer _peer;

		// Token: 0x04000FFD RID: 4093
		private Buffer _sendBuffer;

		// Token: 0x04000FFE RID: 4094
		private Tracker _out;

		// Token: 0x04000FFF RID: 4095
		private Tracker _in;

		// Token: 0x04001000 RID: 4096
		private DateTime _dT;

		// Token: 0x04001001 RID: 4097
		private Hmac _hmac;

		// Token: 0x04001002 RID: 4098
		private static bool _initialized;

		// Token: 0x020003E7 RID: 999
		private enum PacketMask
		{
			// Token: 0x04001004 RID: 4100
			None,
			// Token: 0x04001005 RID: 4101
			Broadcast = 128,
			// Token: 0x04001006 RID: 4102
			Player = 64
		}

		// Token: 0x020003E8 RID: 1000
		private enum DisconnectReason
		{
			// Token: 0x04001008 RID: 4104
			Normal = 1,
			// Token: 0x04001009 RID: 4105
			Now
		}
	}
}
