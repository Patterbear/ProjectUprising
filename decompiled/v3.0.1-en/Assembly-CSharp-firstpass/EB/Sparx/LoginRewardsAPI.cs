using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004A9 RID: 1193
	public class LoginRewardsAPI
	{
		// Token: 0x06001DDA RID: 7642 RVA: 0x0007E16C File Offset: 0x0007C36C
		public LoginRewardsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x0007E184 File Offset: 0x0007C384
		public void ClaimReward(int x, int y, Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/loginrewards/claim");
			request.AddData("api", this.LoginRewardsAPIVersion);
			request.AddData("x", this.LoginRewardsAPIVersion);
			request.AddData("y", this.LoginRewardsAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteLoginRewardStep Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x0007E20C File Offset: 0x0007C40C
		public void FetchLoginRewardsStatus(Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/loginrewards/fetch");
			request.AddData("api", this.LoginRewardsAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteLoginRewardStep Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x040013BC RID: 5052
		private readonly int LoginRewardsAPIVersion = 1;

		// Token: 0x040013BD RID: 5053
		private EndPoint _api;
	}
}
