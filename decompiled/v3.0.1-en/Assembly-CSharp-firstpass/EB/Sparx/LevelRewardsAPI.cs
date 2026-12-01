using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004A3 RID: 1187
	public class LevelRewardsAPI
	{
		// Token: 0x06001DAF RID: 7599 RVA: 0x0007D6F0 File Offset: 0x0007B8F0
		public LevelRewardsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x0007D708 File Offset: 0x0007B908
		public void FetchStatus(Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/levelrewards/fetch");
			request.AddData("api", this.LevelRewardsAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteLevelRewardsFetchStatus Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x040013A2 RID: 5026
		private readonly int LevelRewardsAPIVersion = 1;

		// Token: 0x040013A3 RID: 5027
		private EndPoint _api;
	}
}
