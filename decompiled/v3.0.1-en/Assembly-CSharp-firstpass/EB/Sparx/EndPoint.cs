using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005F6 RID: 1526
	public abstract class EndPoint : IDisposable
	{
		// Token: 0x06002A56 RID: 10838 RVA: 0x000AB81C File Offset: 0x000A9A1C
		public EndPoint(string url, EndPointOptions options)
		{
			this.Url = url;
			this.Options = options;
			if (Hub.Instance != null)
			{
				Hub.Instance.OnUpdate += this.Update;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002A57 RID: 10839 RVA: 0x000AB864 File Offset: 0x000A9A64
		// (set) Token: 0x06002A58 RID: 10840 RVA: 0x000AB86C File Offset: 0x000A9A6C
		public EndPointOptions Options { get; private set; }

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002A59 RID: 10841 RVA: 0x000AB878 File Offset: 0x000A9A78
		// (set) Token: 0x06002A5A RID: 10842 RVA: 0x000AB880 File Offset: 0x000A9A80
		public string Url { get; private set; }

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06002A5B RID: 10843 RVA: 0x000AB88C File Offset: 0x000A9A8C
		protected bool HasInternetConnectivity
		{
			get
			{
				return Application.internetReachability != NetworkReachability.NotReachable;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06002A5C RID: 10844 RVA: 0x000AB89C File Offset: 0x000A9A9C
		public virtual bool IsHavingNetworkProblems
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x000AB8A0 File Offset: 0x000A9AA0
		public virtual void StartKeepAlive()
		{
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x000AB8A4 File Offset: 0x000A9AA4
		public virtual void StopKeepAlive()
		{
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x000AB8A8 File Offset: 0x000A9AA8
		public virtual void Clear()
		{
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x000AB8AC File Offset: 0x000A9AAC
		public virtual void Dispose()
		{
			try
			{
				if (Hub.Instance != null)
				{
					Hub.Instance.OnUpdate -= this.Update;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x000AB908 File Offset: 0x000A9B08
		public virtual void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x000AB910 File Offset: 0x000A9B10
		public virtual Request Get(string path)
		{
			return new Request(this.Url + path, false, null);
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x000AB928 File Offset: 0x000A9B28
		public virtual Request Get(string path, Dictionary<string, Request.ParseJSONDelegate> doParseJSON)
		{
			return new Request(this.Url + path, false, doParseJSON);
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x000AB940 File Offset: 0x000A9B40
		public virtual Request Post(string path)
		{
			return new Request(this.Url + path, true, null);
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x000AB958 File Offset: 0x000A9B58
		public virtual void AddData(string uri, string key, object value)
		{
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x000AB95C File Offset: 0x000A9B5C
		public virtual object GetData(string uri, string key)
		{
			return null;
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x000AB960 File Offset: 0x000A9B60
		public virtual void Update()
		{
		}

		// Token: 0x06002A68 RID: 10856
		public abstract int Service(Request request, Action<Response> callback);

		// Token: 0x06002A69 RID: 10857
		public abstract bool IsDone(int requestId);

		// Token: 0x06002A6A RID: 10858 RVA: 0x000AB964 File Offset: 0x000A9B64
		public Coroutine ServiceCoroutine(Request request, Action<Response> callback)
		{
			int requestId = this.Service(request, callback);
			return this.Wait(requestId);
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x000AB984 File Offset: 0x000A9B84
		public Coroutine Wait(int requestId)
		{
			return Coroutines.Run(this._Wait(requestId));
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x000AB994 File Offset: 0x000A9B94
		private IEnumerator _Wait(int requestId)
		{
			while (!this.IsDone(requestId))
			{
				yield return 1;
			}
			yield break;
		}
	}
}
