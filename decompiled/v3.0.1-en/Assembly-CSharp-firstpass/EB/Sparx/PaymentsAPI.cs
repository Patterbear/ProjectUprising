using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004B7 RID: 1207
	public class PaymentsAPI
	{
		// Token: 0x06001E61 RID: 7777 RVA: 0x0007FA28 File Offset: 0x0007DC28
		public PaymentsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0007FA38 File Offset: 0x0007DC38
		public void FetchPayouts(string platform, bool? promoEligible, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/payments/payouts");
			request.AddData("platform", platform);
			request.AddData("version", Version.GetVersion());
			if (promoEligible != null)
			{
				request.AddData("promo_eligible", promoEligible.Value);
			}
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

		// Token: 0x06001E63 RID: 7779 RVA: 0x0007FABC File Offset: 0x0007DCBC
		public void CheckPayout(string platform, string externalId, int payoutId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/payments/check-payout");
			request.AddData("platform", platform);
			request.AddData("externalTrkid", externalId);
			request.AddData("payoutId", payoutId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, result.hashtable);
				}
			});
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x0007FB2C File Offset: 0x0007DD2C
		public void VerifyPayout(string platform, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/payments/verify-payout");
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
					callback(result.localizedError, result.hashtable);
				}
			});
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x0007FB88 File Offset: 0x0007DD88
		public void FlagPromoEligible(bool eligible, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/payments/promo-eligible");
			request.AddData("eligible", eligible);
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

		// Token: 0x040013F6 RID: 5110
		private EndPoint _api;
	}
}
