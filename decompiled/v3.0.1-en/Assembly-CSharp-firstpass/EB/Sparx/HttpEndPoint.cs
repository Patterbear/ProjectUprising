using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;
using EB.Net;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005D7 RID: 1495
	public class HttpEndPoint : EndPoint
	{
		// Token: 0x0600295A RID: 10586 RVA: 0x000A839C File Offset: 0x000A659C
		public HttpEndPoint(string endPoint, EndPointOptions options) : base(endPoint, options)
		{
			if (options.Key != null)
			{
				this._hmac = Hmac.Sha1(options.Key);
			}
			this.AddData(string.Empty, "sver", 3);
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600295C RID: 10588 RVA: 0x000A8428 File Offset: 0x000A6628
		public override bool IsHavingNetworkProblems
		{
			get
			{
				return this._retryCount >= 2 || !base.HasInternetConnectivity;
			}
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x000A8444 File Offset: 0x000A6644
		public override void Dispose()
		{
			this.StopKeepAlive();
			base.Dispose();
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x000A8454 File Offset: 0x000A6654
		public override void StartKeepAlive()
		{
			this.StopKeepAlive();
			if (base.Options.KeepAlive && base.Options.KeepAliveInterval > 0 && !string.IsNullOrEmpty(base.Options.KeepAliveUrl))
			{
				this._interval = Coroutines.SetInterval(new Action(this.OnInterval), base.Options.KeepAliveInterval * 1000 / 4);
			}
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x000A84D4 File Offset: 0x000A66D4
		public override void StopKeepAlive()
		{
			Coroutines.ClearInterval(this._interval);
			this._interval = null;
			this._lastActivity = -1;
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x000A84F0 File Offset: 0x000A66F0
		private void OnInterval()
		{
			if (this._lastActivity > 0 && Time.Now - this._lastActivity > base.Options.KeepAliveInterval)
			{
				if (this._queue.Count > 0)
				{
					return;
				}
				Request request = this.Post(base.Options.KeepAliveUrl);
				request.retryNoNetwork = true;
				this.Service(request, delegate(Response r)
				{
					if (!r.sucessful && r.fatal)
					{
						Hub.Instance.FatalError(r.localizedError);
					}
				});
			}
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x000A857C File Offset: 0x000A677C
		public override void AddData(string uri, string name, object value)
		{
			Hashtable hashtable = null;
			if (!this._data.TryGetValue(uri, out hashtable))
			{
				hashtable = new Hashtable();
				this._data[uri] = hashtable;
			}
			hashtable[name] = value;
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x000A85BC File Offset: 0x000A67BC
		public override object GetData(string uri, string key)
		{
			Hashtable hashtable = null;
			if (!this._data.TryGetValue(uri, out hashtable))
			{
				return null;
			}
			return hashtable[key];
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x000A85E8 File Offset: 0x000A67E8
		private Request Prepare(Request r)
		{
			Hashtable hashtable = null;
			if (this._data.TryGetValue(string.Empty, out hashtable))
			{
				foreach (object obj in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					r.AddQuery(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
			}
			if (this._data.TryGetValue(r.uri.Path, out hashtable))
			{
				foreach (object obj2 in hashtable)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					r.AddQuery(dictionaryEntry2.Key.ToString(), dictionaryEntry2.Value);
				}
			}
			return r;
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x000A8710 File Offset: 0x000A6910
		public override int Service(Request request, Action<Response> callback)
		{
			request.userData = callback;
			request.id = this._nextId++;
			this._queue.Enqueue(request);
			this.ServiceNext();
			return request.id;
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x000A8754 File Offset: 0x000A6954
		public override bool IsDone(int requestId)
		{
			return this._doneId >= requestId;
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x000A8764 File Offset: 0x000A6964
		public override void Clear()
		{
			if (this._current != null)
			{
				Debug.LogError("Warning! Clearing queue while active!", new object[0]);
			}
			while (this._queue.Count > 0)
			{
				Request request = this._queue.Dequeue();
				Debug.Log("Clearing request {0}:{1}", new object[]
				{
					request.id,
					request.url
				});
				this._doneId = Mathf.Max(this._doneId, request.id);
			}
			this._retryCount = 0;
			this._qos = 0f;
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x000A8800 File Offset: 0x000A6A00
		private void ServiceNext()
		{
			if (this._current != null)
			{
				return;
			}
			if (this._queue.Count > 0)
			{
				this._current = this._queue.Dequeue();
				this.Prepare(this._current);
				Coroutines.Run(this.Fetch(this._current));
			}
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x000A885C File Offset: 0x000A6A5C
		private string Sign(Request r, string method, string data, byte[] postData)
		{
			if (base.Options.Key != null)
			{
				this._hmac.Reset();
				this._hmac.Update(method);
				this._hmac.Update(HttpEndPoint.sEndl);
				this._hmac.Update(r.uri.Host);
				this._hmac.Update(HttpEndPoint.sEndl);
				this._hmac.Update(r.uri.Path);
				this._hmac.Update(HttpEndPoint.sEndl);
				this._hmac.Update(data);
				if (postData != null)
				{
					this._hmac.Update(HttpEndPoint.sEndl);
					this._hmac.Update(postData);
				}
				this._hmac.Update(HttpEndPoint.sEndl);
				byte[] bytes = this._hmac.Final();
				return Encoding.ToBase64String(bytes);
			}
			return string.Empty;
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x000A8954 File Offset: 0x000A6B54
		private WebRequest Generate(Request r, Response res, int retry)
		{
			if (Time.Valid)
			{
				r.AddQuery("ts", Time.Now);
			}
			if (retry > 0)
			{
				r.AddQuery("retry", retry);
			}
			r.query.Remove("sig");
			string data = QueryString.StringifySorted(Dot.Flatten(r.query));
			WebRequest webRequest;
			if (r.isPost)
			{
				if (!r.data.ContainsKey("nonce"))
				{
					r.AddData("nonce", Nonce.Generate());
				}
				string text = JSON.Stringify(r.data);
				byte[] bytes = Encoding.GetBytes(text);
				string value = this.Sign(r, "POST", data, bytes);
				r.AddQuery("sig", value);
				Hashtable hashtable = new Hashtable();
				hashtable["Content-Type"] = "application/json";
				Debug.Log("HttpRequest: POST ({0}): {1}\n{2}", new object[]
				{
					r.id,
					r.url,
					text
				});
				webRequest = new WebRequest(r.url, bytes, hashtable);
			}
			else
			{
				string value2 = this.Sign(r, "GET", data, null);
				r.AddQuery("sig", value2);
				Debug.Log("HttpRequest: GET ({0}): {1}", new object[]
				{
					r.id,
					r.url
				});
				webRequest = new WebRequest(r.url);
			}
			webRequest.OnComplete = new Action<WebRequest>(res.Parse);
			webRequest.OnError = new Action<WebRequest>(res.Parse);
			webRequest.Start();
			return webRequest;
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x000A8AF0 File Offset: 0x000A6CF0
		private IEnumerator Fetch(Request req)
		{
			Response res = new Response(req);
			if ((DateTime.Now - HttpEndPoint._lastMemoryCheck).TotalSeconds > 2.0)
			{
				Memory.Update(10000);
				HttpEndPoint._lastMemoryCheck = DateTime.Now;
			}
			if (this._qos > 0f)
			{
				Debug.LogWarning("Waiting for QoS timer: {0}", new object[]
				{
					this._qos
				});
				DateTime wait = DateTime.Now + TimeSpan.FromSeconds((double)this._qos);
				while (DateTime.Now < wait)
				{
					yield return 1;
				}
			}
			int kNumRetries = req.numRetries;
			for (int i = 0; i <= kNumRetries; i++)
			{
				this._retryCount = Mathf.Max(i, this._retryCount);
				if (!base.HasInternetConnectivity && (!req.retryNoNetwork || i == kNumRetries))
				{
					Debug.Log("No internet connectivity", new object[0]);
					res.error = "ID_SPARX_ERROR_NOT_CONNECTED";
					res.fatal = true;
					break;
				}
				if (i > 1)
				{
					DateTime wait2 = DateTime.Now + TimeSpan.FromSeconds((double)Mathf.Pow(2f, (float)i));
					while (DateTime.Now < wait2)
					{
						yield return 1;
					}
				}
				if (SafeValue.Breach || Memory.Breach)
				{
					res.fatal = true;
					res.error = "ID_SPARX_ERROR_UNKNOWN";
					break;
				}
				WebRequest www = this.Generate(req, res, i);
				while (!www.isDone)
				{
					yield return 1;
				}
				int responseLength = 0;
				if (res.text != null)
				{
					responseLength = res.text.Length;
				}
				Debug.Log("HttpRequest: RESULT ({0}): Len {1} Content {2}", new object[]
				{
					req.id,
					responseLength,
					res.text
				});
				if (res.ts != 0)
				{
					Time.Now = res.ts;
				}
				this._lastActivity = Time.Now;
				if (res.sucessful || !res.retry)
				{
					if (i < 2)
					{
						this._retryCount = i;
					}
					break;
				}
			}
			this.OnComplete(res);
			yield break;
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x000A8B1C File Offset: 0x000A6D1C
		private void PrintError(Request r, WebRequest www)
		{
			Debug.LogError(string.Concat(new object[]
			{
				"Url: ",
				r.url,
				" Error: ",
				www.error ?? "null",
				" Status: ",
				www.statusCode
			}), new object[0]);
			if (www.responseHeaders != null && www.responseHeaders.Count > 0)
			{
				foreach (KeyValuePair<string, string> keyValuePair in www.responseHeaders)
				{
					Debug.LogError("Error Header: {0}:{1}", new object[]
					{
						keyValuePair.Key ?? string.Empty,
						keyValuePair.Value ?? string.Empty
					});
				}
			}
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x000A8C34 File Offset: 0x000A6E34
		private void OnComplete(Response result)
		{
			Request request = result.request;
			if (this._current != result.request)
			{
				Debug.LogError("Something went seriously wrong in the service queue", new object[0]);
				return;
			}
			this._doneId = Mathf.Max(this._doneId, this._current.id);
			this._current = null;
			if (result.fatal && Hub.Instance != null)
			{
				Hub.Instance.FatalError(result.localizedError, result);
			}
			else
			{
				if (result.qos >= 0f)
				{
					this._qos = result.qos;
					Debug.Log("Setting QoS to {0}", new object[]
					{
						this._qos
					});
				}
				ArrayList async = result.async;
				if (async != null && Hub.Instance != null)
				{
					foreach (object obj in async)
					{
						Hashtable obj2 = (Hashtable)obj;
						Hub.Instance.PushManager.OnMessage(obj2);
					}
				}
				if (request.userData != null && request.userData is Action<Response>)
				{
					Action<Response> action = (Action<Response>)request.userData;
					action(result);
				}
			}
			this.ServiceNext();
		}

		// Token: 0x04001942 RID: 6466
		private const string SessionKey = "stoken";

		// Token: 0x04001943 RID: 6467
		private const int kRetryProblemThreshold = 2;

		// Token: 0x04001944 RID: 6468
		private EB.Collections.Queue<Request> _queue = new EB.Collections.Queue<Request>();

		// Token: 0x04001945 RID: 6469
		private Dictionary<string, Hashtable> _data = new Dictionary<string, Hashtable>();

		// Token: 0x04001946 RID: 6470
		private Request _current;

		// Token: 0x04001947 RID: 6471
		private int _nextId = 1;

		// Token: 0x04001948 RID: 6472
		private int _doneId;

		// Token: 0x04001949 RID: 6473
		private float _qos;

		// Token: 0x0400194A RID: 6474
		private object _interval;

		// Token: 0x0400194B RID: 6475
		private int _lastActivity = -1;

		// Token: 0x0400194C RID: 6476
		private int _retryCount;

		// Token: 0x0400194D RID: 6477
		private Hmac _hmac;

		// Token: 0x0400194E RID: 6478
		private static DateTime _lastMemoryCheck = DateTime.Now;

		// Token: 0x0400194F RID: 6479
		private static byte[] sEndl = Encoding.GetBytes("\n");
	}
}
