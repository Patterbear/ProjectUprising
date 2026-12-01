using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007E0 RID: 2016
	public class DynamicEventAPI : SparxAPI
	{
		// Token: 0x06003A3C RID: 14908 RVA: 0x0014730C File Offset: 0x0014550C
		public DynamicEventAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x0014731C File Offset: 0x0014551C
		public void Json(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/dynamicevent/json");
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

		// Token: 0x06003A3E RID: 14910 RVA: 0x00147360 File Offset: 0x00145560
		public void FetchStatus(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/dynamicevent/status");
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

		// Token: 0x040043C9 RID: 17353
		private EndPoint _api;
	}
}
