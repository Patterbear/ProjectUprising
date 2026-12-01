using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007E8 RID: 2024
	public class SparxFusionLoginRewardsAPI : SparxAPI
	{
		// Token: 0x06003A5D RID: 14941 RVA: 0x00148130 File Offset: 0x00146330
		public SparxFusionLoginRewardsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x00148140 File Offset: 0x00146340
		public void FetchLoginRewardsStatuses(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/fusionloginrewards/fetch");
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				Debug.Log("ExecuteLoginRewardStep Error: {0}", new object[]
				{
					result.localizedError
				});
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x040043D4 RID: 17364
		private EndPoint _api;
	}
}
