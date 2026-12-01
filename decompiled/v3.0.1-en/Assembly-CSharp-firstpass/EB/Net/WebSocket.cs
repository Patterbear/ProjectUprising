using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace EB.Net
{
	// Token: 0x02000414 RID: 1044
	public class WebSocket : IDisposable
	{
		// Token: 0x06001972 RID: 6514 RVA: 0x0006C6D4 File Offset: 0x0006A8D4
		public WebSocket()
		{
			this.PingTimeout = 10000;
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06001973 RID: 6515 RVA: 0x0006C6E8 File Offset: 0x0006A8E8
		// (remove) Token: 0x06001974 RID: 6516 RVA: 0x0006C704 File Offset: 0x0006A904
		public event Action OnConnect;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06001975 RID: 6517 RVA: 0x0006C720 File Offset: 0x0006A920
		// (remove) Token: 0x06001976 RID: 6518 RVA: 0x0006C73C File Offset: 0x0006A93C
		public event Action<string> OnError;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06001977 RID: 6519 RVA: 0x0006C758 File Offset: 0x0006A958
		// (remove) Token: 0x06001978 RID: 6520 RVA: 0x0006C774 File Offset: 0x0006A974
		public event Action<string> OnMessage;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06001979 RID: 6521 RVA: 0x0006C790 File Offset: 0x0006A990
		// (remove) Token: 0x0600197A RID: 6522 RVA: 0x0006C7AC File Offset: 0x0006A9AC
		public event Action<byte[]> OnData;

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x0006C7C8 File Offset: 0x0006A9C8
		public WebSocketState State
		{
			get
			{
				return (this._impl == null) ? WebSocketState.None : this._impl._state;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600197C RID: 6524 RVA: 0x0006C7E8 File Offset: 0x0006A9E8
		// (set) Token: 0x0600197D RID: 6525 RVA: 0x0006C7F0 File Offset: 0x0006A9F0
		public int PingTimeout { get; set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x0006C7FC File Offset: 0x0006A9FC
		// (set) Token: 0x0600197F RID: 6527 RVA: 0x0006C804 File Offset: 0x0006AA04
		public int ActivityTimeout { get; set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06001980 RID: 6528 RVA: 0x0006C810 File Offset: 0x0006AA10
		public int Ping
		{
			get
			{
				return (this._impl == null) ? 0 : this._impl._ping;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x0006C830 File Offset: 0x0006AA30
		public int TimeSinceLastPing
		{
			get
			{
				return (this._impl == null) ? 0 : this._impl.Since(this._impl._lastPing);
			}
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x0006C85C File Offset: 0x0006AA5C
		private void DisposeImpl()
		{
			if (this._impl != null)
			{
				this._impl._running = false;
				this._impl = null;
			}
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x0006C87C File Offset: 0x0006AA7C
		private void QueueFrame(WebSocket.WebSocketFrame frame)
		{
			if (this._impl != null)
			{
				this._impl.QueueFrame(frame);
			}
			else
			{
				this.Error("[NetWebSocket] sending without connecting");
			}
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x0006C8A8 File Offset: 0x0006AAA8
		public virtual void Dispose()
		{
			this.OnError = null;
			this.OnMessage = null;
			this.OnData = null;
			this.DisposeImpl();
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x0006C8C8 File Offset: 0x0006AAC8
		public virtual void Reset()
		{
			this.DisposeImpl();
			this._impl = new WebSocket.Impl(this);
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x0006C8DC File Offset: 0x0006AADC
		public void ConnectAsync(Uri uri, string protocol, byte[] key)
		{
			this.Reset();
			this._impl.Connect(uri, protocol, key);
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x0006C8F4 File Offset: 0x0006AAF4
		public void SendUTF8(string message)
		{
			this.QueueFrame(new WebSocket.WebSocketFrame
			{
				fin = true,
				opcode = 1,
				payload = Encoding.GetBytes(message)
			});
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x0006C928 File Offset: 0x0006AB28
		public void SendBinary(byte[] binary)
		{
			this.QueueFrame(new WebSocket.WebSocketFrame
			{
				fin = true,
				opcode = 2,
				payload = binary
			});
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x0006C958 File Offset: 0x0006AB58
		public void SendBinary(ArraySegment<byte> segment)
		{
			WebSocket.WebSocketFrame webSocketFrame = new WebSocket.WebSocketFrame();
			webSocketFrame.fin = true;
			webSocketFrame.opcode = 2;
			webSocketFrame.payload = new byte[segment.Count];
			Array.Copy(segment.Array, segment.Offset, webSocketFrame.payload, 0, segment.Count);
			this.QueueFrame(webSocketFrame);
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x0006C9B4 File Offset: 0x0006ABB4
		protected virtual void Error(string err)
		{
			Debug.LogError("[NetWebSocket] WebSocketError: " + err, new object[0]);
			this.DisposeImpl();
			if (this.OnError != null)
			{
				this.OnError(err);
			}
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x0006C9EC File Offset: 0x0006ABEC
		public void SendBinary(Buffer buffer)
		{
			this.SendBinary(buffer.ToArraySegment(false));
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x0006C9FC File Offset: 0x0006ABFC
		protected virtual void DidClose(WebSocket.Impl impl)
		{
		}

		// Token: 0x04001120 RID: 4384
		private WebSocket.Impl _impl;

		// Token: 0x02000415 RID: 1045
		public class WebSocketFrame
		{
			// Token: 0x04001127 RID: 4391
			public bool fin;

			// Token: 0x04001128 RID: 4392
			public bool rsv1;

			// Token: 0x04001129 RID: 4393
			public bool rsv2;

			// Token: 0x0400112A RID: 4394
			public bool rsv3;

			// Token: 0x0400112B RID: 4395
			public int opcode;

			// Token: 0x0400112C RID: 4396
			public int mask;

			// Token: 0x0400112D RID: 4397
			public byte[] payload;
		}

		// Token: 0x02000416 RID: 1046
		protected class Impl
		{
			// Token: 0x0600198E RID: 6542 RVA: 0x0006CA08 File Offset: 0x0006AC08
			public Impl(WebSocket parent)
			{
				this._parent = parent;
			}

			// Token: 0x0600198F RID: 6543 RVA: 0x0006CA44 File Offset: 0x0006AC44
			public void Connect(Uri uri, string protocol, byte[] key)
			{
				this.GenerateKeyAndAccept(key);
				this._uri = uri;
				this._protocol = protocol;
				this._state = WebSocketState.Connecting;
				this._running = true;
				this._thread = new Thread(new ParameterizedThreadStart(this.DoConnectSafe), 262144);
				this._thread.Start();
			}

			// Token: 0x06001990 RID: 6544 RVA: 0x0006CA9C File Offset: 0x0006AC9C
			public void QueueFrame(WebSocket.WebSocketFrame frame)
			{
				Queue<WebSocket.WebSocketFrame> writeQueue = this._writeQueue;
				lock (writeQueue)
				{
					this._writeQueue.Enqueue(frame);
				}
			}

			// Token: 0x06001991 RID: 6545 RVA: 0x0006CAEC File Offset: 0x0006ACEC
			private void Error(string err)
			{
				if (this.IsActive())
				{
					this._parent.Error(err);
				}
			}

			// Token: 0x06001992 RID: 6546 RVA: 0x0006CB08 File Offset: 0x0006AD08
			private bool IsActive()
			{
				return this._parent._impl == this;
			}

			// Token: 0x06001993 RID: 6547 RVA: 0x0006CB18 File Offset: 0x0006AD18
			private void OnConnect()
			{
				if (this.IsActive() && this._parent.OnConnect != null)
				{
					this._parent.OnConnect();
				}
			}

			// Token: 0x06001994 RID: 6548 RVA: 0x0006CB48 File Offset: 0x0006AD48
			private void OnMessage(string message)
			{
				if (this.IsActive() && this._parent.OnMessage != null)
				{
					this._parent.OnMessage(message);
				}
			}

			// Token: 0x06001995 RID: 6549 RVA: 0x0006CB84 File Offset: 0x0006AD84
			private void OnData(byte[] message)
			{
				if (this.IsActive() && this._parent.OnData != null)
				{
					this._parent.OnData(message);
				}
			}

			// Token: 0x06001996 RID: 6550 RVA: 0x0006CBC0 File Offset: 0x0006ADC0
			private void DoConnectSafe(object state)
			{
				try
				{
					Thread.CurrentThread.Name = "websocket";
				}
				catch
				{
				}
				try
				{
					if (this.DoConnect() && this.SendUpgradeRequest())
					{
						this.MainLoop();
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (Exception ex)
				{
					this.Error("[NetWebSocket] exception " + ex.ToString());
				}
				this._state = WebSocketState.None;
				Debug.Log("[NetWebSocket] Disconnecting from socket " + this._uri, new object[0]);
				try
				{
					if (this._client != null)
					{
						this.SendClose();
						this._client.Close();
					}
				}
				catch
				{
				}
				this._client = null;
				if (this._parent != null)
				{
					this._parent.DidClose(this);
				}
			}

			// Token: 0x06001997 RID: 6551 RVA: 0x0006CCF8 File Offset: 0x0006AEF8
			private bool DoConnect()
			{
				this._client = TcpClientFactory.Create(this._uri.Scheme == "wss");
				Debug.Log(string.Concat(new object[]
				{
					"[NetWebSocket] connect ",
					this._uri.Host,
					" ",
					this._uri.Port
				}), new object[0]);
				if (!this._client.Connect(this._uri.Host, this._uri.Port, 5000))
				{
					this._client.Close();
					this._client = null;
					this._state = WebSocketState.None;
					this.Error("failed to connect");
					return false;
				}
				this._client.ReadTimeout = ((this._parent.PingTimeout <= 0) ? 5000 : this._parent.PingTimeout);
				this._client.WriteTimeout = 5000;
				return this._running;
			}

			// Token: 0x06001998 RID: 6552 RVA: 0x0006CE0C File Offset: 0x0006B00C
			private void AddRange(List<byte> dst, byte[] src)
			{
				foreach (byte item in src)
				{
					dst.Add(item);
				}
			}

			// Token: 0x06001999 RID: 6553 RVA: 0x0006CE3C File Offset: 0x0006B03C
			private void GenerateKeyAndAccept(byte[] key)
			{
				if (key == null)
				{
					key = Crypto.RandomBytes(64);
				}
				this._key = Convert.ToBase64String(key);
				List<byte> list = new List<byte>();
				this.AddRange(list, Encoding.GetBytes(this._key));
				this.AddRange(list, Encoding.GetBytes("258EAFA5-E914-47DA-95CA-C5AB0DC85B11"));
				byte[] inArray = Digest.Sha1().Hash(list.ToArray());
				this._accept = Convert.ToBase64String(inArray);
			}

			// Token: 0x0600199A RID: 6554 RVA: 0x0006CEAC File Offset: 0x0006B0AC
			private string ReadLine(ITcpClient s)
			{
				List<byte> list = new List<byte>(64);
				byte[] array = new byte[1];
				for (;;)
				{
					int num = s.Read(array, 0, 1);
					if (num == 0)
					{
						Thread.Sleep(10);
					}
					else
					{
						if (num < 0)
						{
							break;
						}
						byte b = array[0];
						if (b == 10)
						{
							goto Block_3;
						}
						if (b != 13)
						{
							list.Add(b);
						}
					}
				}
				throw new IOException("Read Failed");
				Block_3:
				return Encoding.GetString(list.ToArray());
			}

			// Token: 0x0600199B RID: 6555 RVA: 0x0006CF28 File Offset: 0x0006B128
			private bool ParseHeader(string header)
			{
				int num = header.IndexOf(':');
				if (num < 0)
				{
					Debug.LogError("[NetWebSocket] Failed to parse header: " + header, new object[0]);
					return false;
				}
				string key = header.Substring(0, num).Trim().ToLower();
				string value = header.Substring(num + 1).Trim();
				this._responseHeaders[key] = value;
				return true;
			}

			// Token: 0x0600199C RID: 6556 RVA: 0x0006CF90 File Offset: 0x0006B190
			private string GetResponseHeader(string key)
			{
				string result;
				if (this._responseHeaders.TryGetValue(key.ToLower(), out result))
				{
					return result;
				}
				return string.Empty;
			}

			// Token: 0x0600199D RID: 6557 RVA: 0x0006CFBC File Offset: 0x0006B1BC
			private byte[] Read(int count)
			{
				byte[] array = new byte[count];
				int i = 0;
				while (i < count)
				{
					if (!this._running)
					{
						throw new Exception("Read aborted");
					}
					int num = this._client.Read(array, i, count - i);
					if (num < 0)
					{
						throw new Exception("Read Failed");
					}
					i += num;
					if (num == 0)
					{
						Thread.Sleep(10);
					}
				}
				return array;
			}

			// Token: 0x0600199E RID: 6558 RVA: 0x0006D02C File Offset: 0x0006B22C
			private ushort ReadUInt16()
			{
				byte[] array = this.Read(2);
				Array.Reverse(array);
				return BitConverter.ToUInt16(array, 0);
			}

			// Token: 0x0600199F RID: 6559 RVA: 0x0006D050 File Offset: 0x0006B250
			private int ReadInt32()
			{
				byte[] array = this.Read(4);
				Array.Reverse(array);
				return BitConverter.ToInt32(array, 0);
			}

			// Token: 0x060019A0 RID: 6560 RVA: 0x0006D074 File Offset: 0x0006B274
			private long ReadInt64()
			{
				byte[] array = this.Read(8);
				Array.Reverse(array);
				return BitConverter.ToInt64(array, 0);
			}

			// Token: 0x060019A1 RID: 6561 RVA: 0x0006D098 File Offset: 0x0006B298
			private byte[] WriteInt16(short value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060019A2 RID: 6562 RVA: 0x0006D0B4 File Offset: 0x0006B2B4
			private byte[] WriteInt32(int value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060019A3 RID: 6563 RVA: 0x0006D0D0 File Offset: 0x0006B2D0
			private byte[] WriteInt64(long value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060019A4 RID: 6564 RVA: 0x0006D0EC File Offset: 0x0006B2EC
			private WebSocket.WebSocketFrame ReadFrame()
			{
				WebSocket.WebSocketFrame webSocketFrame = new WebSocket.WebSocketFrame();
				byte[] array = this.Read(2);
				byte b = array[0];
				byte b2 = array[1];
				webSocketFrame.fin = ((b & 128) != 0);
				webSocketFrame.rsv1 = ((b & 64) != 0);
				webSocketFrame.rsv2 = ((b & 32) != 0);
				webSocketFrame.rsv3 = ((b & 16) != 0);
				webSocketFrame.opcode = (int)(b & 15);
				bool flag = (b2 & 128) != 0;
				int num = (int)(b2 & 127);
				if ((webSocketFrame.opcode & 8) != 0 && num > 125)
				{
					throw new Exception("Protocol error, control frame not allow to have payload > 125");
				}
				if (num == 126)
				{
					num = (int)this.ReadUInt16();
				}
				else if (num == 127)
				{
					num = (int)this.ReadInt64();
				}
				if (flag)
				{
					webSocketFrame.mask = this.ReadInt32();
				}
				webSocketFrame.payload = this.Read(num);
				return webSocketFrame;
			}

			// Token: 0x060019A5 RID: 6565 RVA: 0x0006D1DC File Offset: 0x0006B3DC
			private void WriteFrame(WebSocket.WebSocketFrame frame)
			{
				List<byte> list = new List<byte>();
				byte b = (byte)frame.opcode;
				if (frame.fin)
				{
					b |= 128;
				}
				list.Add(b);
				int num = (frame.payload == null) ? 0 : frame.payload.Length;
				if (num <= 125)
				{
					list.Add((byte)(128 | num));
				}
				else if (num < 32767)
				{
					list.Add(254);
					this.AddRange(list, this.WriteInt16((short)num));
				}
				else
				{
					list.Add(byte.MaxValue);
					this.AddRange(list, this.WriteInt64((long)num));
				}
				frame.mask = this._random.Next();
				byte[] array = this.WriteInt32(frame.mask);
				this.AddRange(list, array);
				if (frame.payload != null)
				{
					for (int i = 0; i < frame.payload.Length; i++)
					{
						list.Add(frame.payload[i] ^ array[i % 4]);
					}
				}
				if (this._client != null)
				{
					this._client.Write(list.ToArray(), 0, list.Count);
				}
			}

			// Token: 0x060019A6 RID: 6566 RVA: 0x0006D314 File Offset: 0x0006B514
			private bool SendUpgradeRequest()
			{
				string hostAndPort = this._uri.HostAndPort;
				string text = "http://" + hostAndPort;
				string str = string.Concat(new string[]
				{
					"GET ",
					this._uri.PathAndQuery,
					" HTTP/1.1\r\nUpgrade: WebSocket\r\nConnection: Upgrade\r\nHost: ",
					hostAndPort,
					"\r\nOrigin: ",
					text,
					"\r\nSec-WebSocket-Key: ",
					this._key,
					"\r\nSec-WebSocket-Protocol: ",
					this._protocol,
					"\r\nSec-WebSocket-Version: 13\r\n\r\n"
				});
				byte[] bytes = Encoding.GetBytes(str);
				this._client.Write(bytes, 0, bytes.Length);
				string text2 = this.ReadLine(this._client);
				if (text2 != "HTTP/1.1 101 Switching Protocols")
				{
					throw new IOException("Invalid handshake response: " + text2);
				}
				while (this._running)
				{
					string text3 = this.ReadLine(this._client);
					if (text3.Length != 0)
					{
						if (this.ParseHeader(text3))
						{
							continue;
						}
						Debug.LogError("[NetWebSocket] Failed to parse header: " + text3, new object[0]);
					}
					if (this.GetResponseHeader("connection").ToLower() != "upgrade")
					{
						throw new IOException("Unknow connection header: " + this.GetResponseHeader("connection"));
					}
					if (this.GetResponseHeader("upgrade").ToLower() != "websocket")
					{
						throw new IOException("Unknow upgrade header: " + this.GetResponseHeader("upgrade"));
					}
					if (this.GetResponseHeader("Sec-WebSocket-Accept") != this._accept)
					{
						throw new IOException("Unknow connection accpet key " + this.GetResponseHeader("Sec-WebSocket-Accept"));
					}
					this._state = WebSocketState.Open;
					this.OnConnect();
					return true;
				}
				return false;
			}

			// Token: 0x060019A7 RID: 6567 RVA: 0x0006D4FC File Offset: 0x0006B6FC
			public int Since(DateTime dt)
			{
				return (int)(DateTime.Now - dt).TotalMilliseconds;
			}

			// Token: 0x060019A8 RID: 6568 RVA: 0x0006D520 File Offset: 0x0006B720
			private bool NeedPing()
			{
				if (this._parent.PingTimeout == 0)
				{
					return false;
				}
				int num = this.Since(this._lastPing);
				int num2 = this._parent.PingTimeout / 2;
				return num > num2;
			}

			// Token: 0x060019A9 RID: 6569 RVA: 0x0006D564 File Offset: 0x0006B764
			private void CheckTimeout()
			{
				if (this._parent.PingTimeout > 0 && this.Since(this._lastRead) > this._parent.PingTimeout)
				{
					throw new IOException("connection timed out");
				}
				if (this._parent.ActivityTimeout > 0 && this.Since(this._lastActivity) > this._parent.ActivityTimeout)
				{
					Debug.Log("[NetWebSocket] Closing idle connection", new object[0]);
					this._running = false;
				}
			}

			// Token: 0x060019AA RID: 6570 RVA: 0x0006D5F0 File Offset: 0x0006B7F0
			private void SendPing()
			{
				this._lastPing = DateTime.Now;
				this.WriteFrame(new WebSocket.WebSocketFrame
				{
					fin = true,
					opcode = 9
				});
			}

			// Token: 0x060019AB RID: 6571 RVA: 0x0006D624 File Offset: 0x0006B824
			private void SendClose()
			{
				if (!this._client.Connected)
				{
					return;
				}
				this.WriteFrame(new WebSocket.WebSocketFrame
				{
					fin = true,
					opcode = 8
				});
			}

			// Token: 0x060019AC RID: 6572 RVA: 0x0006D660 File Offset: 0x0006B860
			private void MainLoop()
			{
				this._lastPing = DateTime.Now;
				this._lastActivity = DateTime.Now;
				this._lastRead = DateTime.Now;
				while (this._running)
				{
					WebSocket.WebSocketFrame webSocketFrame = null;
					Queue<WebSocket.WebSocketFrame> writeQueue = this._writeQueue;
					lock (writeQueue)
					{
						if (this._writeQueue.Count > 0)
						{
							webSocketFrame = this._writeQueue.Dequeue();
						}
					}
					if (!this._client.Connected)
					{
						this.Error("[NetWebSocket] Lost connection");
						return;
					}
					if (webSocketFrame != null)
					{
						this._lastActivity = DateTime.Now;
						this.WriteFrame(webSocketFrame);
					}
					else if (this._client.DataAvailable)
					{
						webSocketFrame = this.ReadFrame();
						switch (webSocketFrame.opcode)
						{
						case 1:
							this._lastActivity = DateTime.Now;
							this.OnMessage(Encoding.GetString(webSocketFrame.payload));
							break;
						case 2:
							this._lastActivity = DateTime.Now;
							this.OnData(webSocketFrame.payload);
							break;
						case 8:
							Debug.Log("Got close!", new object[0]);
							this.Error("[NetWebSocket] Connection Closed by Server");
							return;
						case 9:
							this.WriteFrame(new WebSocket.WebSocketFrame
							{
								fin = true,
								opcode = 10
							});
							break;
						case 10:
							this._ping = this.Since(this._lastPing);
							break;
						}
						this._lastPing = DateTime.Now;
						this._lastRead = DateTime.Now;
					}
					else if (this.NeedPing())
					{
						this.SendPing();
					}
					else
					{
						this.CheckTimeout();
						Thread.Sleep(5);
					}
				}
			}

			// Token: 0x0400112E RID: 4398
			public WebSocket _parent;

			// Token: 0x0400112F RID: 4399
			public ITcpClient _client;

			// Token: 0x04001130 RID: 4400
			public Uri _uri;

			// Token: 0x04001131 RID: 4401
			public bool _running;

			// Token: 0x04001132 RID: 4402
			public Thread _thread;

			// Token: 0x04001133 RID: 4403
			public Random _random = new Random();

			// Token: 0x04001134 RID: 4404
			public WebSocketState _state;

			// Token: 0x04001135 RID: 4405
			public string _protocol;

			// Token: 0x04001136 RID: 4406
			public int _ping;

			// Token: 0x04001137 RID: 4407
			public DateTime _lastPing;

			// Token: 0x04001138 RID: 4408
			public DateTime _lastRead;

			// Token: 0x04001139 RID: 4409
			public DateTime _lastActivity;

			// Token: 0x0400113A RID: 4410
			public string _key;

			// Token: 0x0400113B RID: 4411
			public string _accept;

			// Token: 0x0400113C RID: 4412
			public Dictionary<string, string> _responseHeaders = new Dictionary<string, string>();

			// Token: 0x0400113D RID: 4413
			public Queue<WebSocket.WebSocketFrame> _writeQueue = new Queue<WebSocket.WebSocketFrame>();
		}
	}
}
