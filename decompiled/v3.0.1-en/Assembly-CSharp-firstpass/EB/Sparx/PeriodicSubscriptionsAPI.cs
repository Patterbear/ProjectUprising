using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004B9 RID: 1209
	public class PeriodicSubscriptionsAPI
	{
		// Token: 0x06001E68 RID: 7784 RVA: 0x0007FC80 File Offset: 0x0007DE80
		public PeriodicSubscriptionsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x0007FC98 File Offset: 0x0007DE98
		public void ClaimSubscription(string subscription, int period, Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/periodic_subscriptions/claim");
			request.AddData("api", PeriodicSubscriptionsAPI.PeriodicSubscriptionsAPIVersion);
			request.AddData("subscription", subscription);
			request.AddData("period", period);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					cb(result.localizedError, result.hashtable);
				}
			});
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0007FD10 File Offset: 0x0007DF10
		public void ClaimAll(Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/periodic_subscriptions/claimall");
			request.AddData("api", PeriodicSubscriptionsAPI.PeriodicSubscriptionsAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					cb(result.localizedError, result.hashtable);
				}
			});
		}

		// Token: 0x040013F8 RID: 5112
		public static readonly int PeriodicSubscriptionsAPIVersion = 1;

		// Token: 0x040013F9 RID: 5113
		private EndPoint _api;
	}
}
