using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004CC RID: 1228
	public class WalletAPI
	{
		// Token: 0x06001EEB RID: 7915 RVA: 0x00081710 File Offset: 0x0007F910
		public WalletAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x00081720 File Offset: 0x0007F920
		public void Fetch(Action<string, Hashtable> callback)
		{
			Coroutines.Run(this._Fetch(callback));
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x00081730 File Offset: 0x0007F930
		public int Credit(int value, string reason, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("credit", value, reason, callback));
			return next;
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x0008175C File Offset: 0x0007F95C
		public int Debit(int value, string reason, Action<int, string, Hashtable> callback)
		{
			int next = this._next;
			Coroutines.Run(this._Call("debit", value, reason, callback));
			return next;
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x00081788 File Offset: 0x0007F988
		public void FetchPayouts(string platform, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/store/payouts");
			request.AddData("platform", platform);
			request.AddData("version", Version.GetVersion());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x000817E8 File Offset: 0x0007F9E8
		public void FetchOfferUrl(string platform, string offerName, Action<string, string> callback)
		{
			Request request = this._api.Get("/store/offerurl");
			request.AddData("offer", offerName);
			request.AddData("platform", platform);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.str);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x00081844 File Offset: 0x0007FA44
		public void VerifyPayout(string platform, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/store/verify-payout");
			request.AddData("data", data);
			request.AddData("platform", platform);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x000818A0 File Offset: 0x0007FAA0
		private IEnumerator _Fetch(Action<string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			Request request = this._api.Get("/wallet/balance");
			this._api.Service(request, delegate(Response result)
			{
				this._done++;
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					callback("nsf", null);
				}
				else if (result.error != null && result.error.ToString() == "walletDisabled")
				{
					callback("walletDisabled", null);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
			yield break;
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x000818CC File Offset: 0x0007FACC
		private IEnumerator _Call(string type, int value, string reason, Action<int, string, Hashtable> callback)
		{
			int id = this._next++;
			while (id != this._done)
			{
				yield return 1;
			}
			string nonce = Nonce.Generate();
			Request request = this._api.Post("/wallet/" + type);
			if (value > 0)
			{
				request.AddData("value", value);
			}
			if (!string.IsNullOrEmpty(reason))
			{
				request.AddData("reason", reason);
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

		// Token: 0x04001428 RID: 5160
		private EndPoint _api;

		// Token: 0x04001429 RID: 5161
		private int _next;

		// Token: 0x0400142A RID: 5162
		private int _done;
	}
}
