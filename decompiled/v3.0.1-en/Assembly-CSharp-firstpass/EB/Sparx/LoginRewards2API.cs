using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004A5 RID: 1189
	public class LoginRewards2API
	{
		// Token: 0x06001DC2 RID: 7618 RVA: 0x0007DDB4 File Offset: 0x0007BFB4
		public LoginRewards2API(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x0007DDC4 File Offset: 0x0007BFC4
		public void FetchLoginRewardsStatuses(Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/loginrewards2/fetch");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				Debug.Log("ExecuteLoginRewardStep Error: {0}", new object[]
				{
					result.localizedError
				});
				callback(result.error.ToString(), null);
			});
		}

		// Token: 0x040013A9 RID: 5033
		private EndPoint _api;
	}
}
