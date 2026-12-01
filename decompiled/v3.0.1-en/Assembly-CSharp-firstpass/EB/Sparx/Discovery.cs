using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;

namespace EB.Sparx
{
	// Token: 0x02000603 RID: 1539
	public class Discovery : EventEmitter
	{
		// Token: 0x06002B03 RID: 11011 RVA: 0x000AD0A4 File Offset: 0x000AB2A4
		public Discovery(string gameId)
		{
			this._sendBytes = Encoding.GetBytes(gameId);
			int num = 20000;
			while (this._client == null)
			{
				try
				{
					this._client = new UdpClient(num, AddressFamily.InterNetwork);
				}
				catch
				{
					num++;
				}
			}
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x000AD11C File Offset: 0x000AB31C
		public void Start()
		{
			Debug.Log("Starting Discovery", new object[0]);
			this.Stop();
			this._receive = Coroutines.SetInterval(new Action(this.Recieve), 10);
			this._send = Coroutines.SetInterval(new Action(this.Send), 1000);
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x000AD174 File Offset: 0x000AB374
		public new void Dispose()
		{
			base.Dispose();
			this.Stop();
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x000AD184 File Offset: 0x000AB384
		public void Stop()
		{
			Coroutines.ClearInterval(this._receive);
			this._receive = null;
			Coroutines.ClearInterval(this._send);
			this._send = null;
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x000AD1B8 File Offset: 0x000AB3B8
		private void Send()
		{
			IPEndPoint endPoint = new IPEndPoint(IPAddress.Broadcast, 1132);
			this._client.Send(this._sendBytes, this._sendBytes.Length, endPoint);
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000AD1F0 File Offset: 0x000AB3F0
		private void AddServer(Discovery.Server s)
		{
			if (this._servers[s.Name] == null)
			{
				this._servers[s.Name] = s;
				base.Emit<Discovery.Server>("server", s);
			}
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000AD234 File Offset: 0x000AB434
		private void Recieve()
		{
			if (this._client.Available > 0)
			{
				try
				{
					IPEndPoint ipendPoint = null;
					byte[] bytes = this._client.Receive(ref ipendPoint);
					string @string = Encoding.GetString(bytes);
					Hashtable obj = (Hashtable)JSON.Parse(@string);
					string name = Dot.String("name", obj, string.Empty);
					int num = Dot.Integer("port", obj, 443);
					bool flag = Dot.Bool("ssl", obj, true);
					string url = string.Concat(new object[]
					{
						(!flag) ? "http" : "https",
						"://",
						ipendPoint.Address.ToString(),
						":",
						num
					});
					this.AddServer(new Discovery.Server(name, url));
				}
				catch
				{
				}
			}
		}

		// Token: 0x040019FA RID: 6650
		private UdpClient _client;

		// Token: 0x040019FB RID: 6651
		private object _receive;

		// Token: 0x040019FC RID: 6652
		private object _send;

		// Token: 0x040019FD RID: 6653
		private Hashtable _servers = new Hashtable();

		// Token: 0x040019FE RID: 6654
		private byte[] _sendBytes;

		// Token: 0x02000604 RID: 1540
		public class Server
		{
			// Token: 0x06002B0A RID: 11018 RVA: 0x000AD32C File Offset: 0x000AB52C
			public Server(string name, string url)
			{
				this.Name = name;
				this.Url = url;
			}

			// Token: 0x1700074F RID: 1871
			// (get) Token: 0x06002B0B RID: 11019 RVA: 0x000AD344 File Offset: 0x000AB544
			// (set) Token: 0x06002B0C RID: 11020 RVA: 0x000AD34C File Offset: 0x000AB54C
			public string Name { get; private set; }

			// Token: 0x17000750 RID: 1872
			// (get) Token: 0x06002B0D RID: 11021 RVA: 0x000AD358 File Offset: 0x000AB558
			// (set) Token: 0x06002B0E RID: 11022 RVA: 0x000AD360 File Offset: 0x000AB560
			public string Url { get; private set; }
		}
	}
}
