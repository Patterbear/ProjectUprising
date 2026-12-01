using System;
using System.Collections;
using System.Reflection;
using EB.GameTalk.RPC;
using EB.Net;
using UnityEngine;

namespace EB.GameTalk
{
	// Token: 0x020003EE RID: 1006
	public class Manager : IDisposable
	{
		// Token: 0x06001868 RID: 6248 RVA: 0x00067354 File Offset: 0x00065554
		public Manager(Config config)
		{
			if (this.Enabled)
			{
				this._config = config;
				this._rpcs = new Hashtable();
				this._deferred = new Deferred(8);
				this._updateHandle = Coroutines.SetUpdate(new Action(this._deferred.Dispatch));
				TcpClientFactory.LoadCertStore("Certs");
				Hashtable hashtable = new Hashtable();
				hashtable["_id"] = Version.GetMACAddress();
				hashtable["type"] = Application.platform.ToString();
				hashtable["game"] = this._config.game;
				hashtable["last"] = Time.Now;
				hashtable["algorithm"] = "hmac-sha1";
				string str = JSON.Stringify(hashtable);
				string str2 = SignedRequest.Stringify(Encoding.GetBytes(str), Hmac.Sha1(Encoding.GetBytes(this._config.serverKey)));
				string text = this._config.serverUrl + "?access_token=" + str2;
				this._wsUrl = new Uri(text);
				Debug.Log("GameTalk Url: " + text, new object[0]);
				this._socket = new TalkWebSocket();
				this._socket.OnError += this.OnError;
				this._socket.OnRPC += this.OnRPC;
				this.Bind(string.Empty, new Global());
				this.ConnectIfNeeded();
			}
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x000674D4 File Offset: 0x000656D4
		void IDisposable.Dispose()
		{
			if (this._updateHandle != null)
			{
				Coroutines.ClearUpdate(this._updateHandle);
				this._updateHandle = null;
			}
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0006751C File Offset: 0x0006571C
		private void ConnectIfNeeded()
		{
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._wsUrl, "io.sparx.gametalk", null);
			}
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x00067554 File Offset: 0x00065754
		private void OnError(string error)
		{
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x00067558 File Offset: 0x00065758
		private void OnRPC(string rpcName, ArrayList parameters, Action<string, object> callback)
		{
			this._deferred.Defer(new Action(delegate
			{
				Action<ArrayList, Action<string, object>> action = (Action<ArrayList, Action<string, object>>)this._rpcs[rpcName];
				if (action != null)
				{
					action(parameters, callback);
				}
				else
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"Missing RPC callback for RPC ",
						rpcName,
						" on socket ",
						this._wsUrl
					}), new object[0]);
				}
			}), new object[0]);
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x000675A4 File Offset: 0x000657A4
		public void RPC(string name, ArrayList args, Action<string, object> callback)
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

		// Token: 0x0600186E RID: 6254 RVA: 0x000675E4 File Offset: 0x000657E4
		public void Bind(string rpcName, Action<ArrayList, Action<string, object>> callback)
		{
			this._rpcs[rpcName] = callback;
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x000675F4 File Offset: 0x000657F4
		public void Bind(string ns, object instance)
		{
			Manager.<Bind>c__AnonStorey7C <Bind>c__AnonStorey7C = new Manager.<Bind>c__AnonStorey7C();
			<Bind>c__AnonStorey7C.instance = instance;
			if (string.IsNullOrEmpty(ns))
			{
				ns = string.Empty;
			}
			else
			{
				ns += ".";
			}
			MethodInfo[] methods = <Bind>c__AnonStorey7C.instance.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo method in methods)
			{
				if (method.GetCustomAttributes(typeof(GameTalkRPC), true).Length > 0)
				{
					this.Bind(ns + method.Name, delegate(ArrayList obj, Action<string, object> obj1)
					{
						<Bind>c__AnonStorey7C.instance.GetType().InvokeMember(method.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, <Bind>c__AnonStorey7C.instance, new object[]
						{
							obj,
							obj1
						});
					});
				}
			}
		}

		// Token: 0x04001022 RID: 4130
		private readonly bool Enabled;

		// Token: 0x04001023 RID: 4131
		private Config _config;

		// Token: 0x04001024 RID: 4132
		private TalkWebSocket _socket;

		// Token: 0x04001025 RID: 4133
		private Hashtable _rpcs;

		// Token: 0x04001026 RID: 4134
		private Uri _wsUrl;

		// Token: 0x04001027 RID: 4135
		private Deferred _deferred;

		// Token: 0x04001028 RID: 4136
		private object _updateHandle;
	}
}
