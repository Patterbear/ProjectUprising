using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007F3 RID: 2035
	public class PrizeAPI : SparxAPI
	{
		// Token: 0x06003AAA RID: 15018 RVA: 0x00149674 File Offset: 0x00147874
		public PrizeAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003AAB RID: 15019 RVA: 0x00149684 File Offset: 0x00147884
		public void Claim(string prizeId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/prize/claim/" + prizeId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x040043E4 RID: 17380
		private EndPoint _api;
	}
}
