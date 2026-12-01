using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200049F RID: 1183
	public class InventoryAPI
	{
		// Token: 0x06001D92 RID: 7570 RVA: 0x0007D058 File Offset: 0x0007B258
		public InventoryAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0007D068 File Offset: 0x0007B268
		public int Sync(Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Sync(callback));
			return next;
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x0007D08C File Offset: 0x0007B28C
		public int Add(Hashtable items, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("add", items, -1, callback));
			return next;
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x0007D0B8 File Offset: 0x0007B2B8
		public int Use(Hashtable items, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("use", items, -1, callback));
			return next;
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x0007D0E4 File Offset: 0x0007B2E4
		public int Purchase(Hashtable items, int cost, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("purchase", items, cost, callback));
			return next;
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0007D110 File Offset: 0x0007B310
		public bool IsDone(int id)
		{
			return id < this._done;
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x0007D11C File Offset: 0x0007B31C
		public Coroutine Wait(int id)
		{
			return Coroutines.Run(this._Wait(id));
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x0007D12C File Offset: 0x0007B32C
		private IEnumerator _Wait(int id)
		{
			while (!this.IsDone(id))
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0007D158 File Offset: 0x0007B358
		private IEnumerator _Sync(Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			Request request = this._api.Get("/inventory");
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(result.id, null, result.hashtable);
				}
				else
				{
					callback(result.id, result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x0007D184 File Offset: 0x0007B384
		private IEnumerator _Call(string type, Hashtable items, int cost, Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			string nonce = Nonce.Generate();
			Request request = this._api.Post("/inventory/" + type);
			if (cost >= 0)
			{
				request.AddData("cost", cost);
			}
			if (items != null)
			{
				request.AddData("items", items);
			}
			request.AddData("nonce", nonce);
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(id, null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					callback(id, "nsf", null);
				}
				else
				{
					callback(id, result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x04001399 RID: 5017
		private EndPoint _api;

		// Token: 0x0400139A RID: 5018
		private int _next;

		// Token: 0x0400139B RID: 5019
		private int _done;
	}
}
