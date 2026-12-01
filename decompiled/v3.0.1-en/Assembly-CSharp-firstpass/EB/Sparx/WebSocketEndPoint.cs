using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020005D8 RID: 1496
	public class WebSocketEndPoint : HttpEndPoint
	{
		// Token: 0x0600296E RID: 10606 RVA: 0x000A8DE8 File Offset: 0x000A6FE8
		public WebSocketEndPoint(string endPoint, EndPointOptions options) : base(WebSocketEndPoint.MakeHttpEndpoint(endPoint), options)
		{
			this._wsUrl = new Uri(endPoint);
			this._socket = new TalkWebSocket();
			this._socket.ActivityTimeout = options.ActivityTimeout;
			this._socket.OnError += this.OnError;
			if (options.KeepAlive)
			{
				this.ConnectIfNeeded();
			}
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x000A8E60 File Offset: 0x000A7060
		private static string MakeHttpEndpoint(string endPoint)
		{
			return endPoint.Replace("wss://", "https://").Replace("ws://", "http://");
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x000A8E84 File Offset: 0x000A7084
		public override void Dispose()
		{
			base.Dispose();
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000A8EAC File Offset: 0x000A70AC
		private void OnError(string error)
		{
			if (base.Options.KeepAlive)
			{
				this._deferred.Defer(new Action(delegate
				{
					Coroutines.SetTimeout(delegate
					{
						Debug.Log("Reconnecting", new object[0]);
						this.ConnectIfNeeded();
					}, 1000);
				}), new object[0]);
			}
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x000A8EEC File Offset: 0x000A70EC
		private void ConnectIfNeeded()
		{
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._wsUrl, base.Options.Protocol, base.Options.Key);
			}
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000A8F38 File Offset: 0x000A7138
		public override void Update()
		{
			base.Update();
			this._deferred.Dispatch();
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x000A8F4C File Offset: 0x000A714C
		public override void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			this.ConnectIfNeeded();
			this._socket.RPC(name, args, delegate(string err, object result)
			{
				this._deferred.Defer(callback, new object[]
				{
					err,
					result
				});
			});
		}

		// Token: 0x04001951 RID: 6481
		private TalkWebSocket _socket;

		// Token: 0x04001952 RID: 6482
		private Deferred _deferred = new Deferred(8);

		// Token: 0x04001953 RID: 6483
		private Uri _wsUrl;
	}
}
