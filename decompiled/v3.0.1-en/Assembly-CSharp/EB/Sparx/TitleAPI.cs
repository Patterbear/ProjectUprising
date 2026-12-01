using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007F9 RID: 2041
	public class TitleAPI : SparxAPI
	{
		// Token: 0x06003AC8 RID: 15048 RVA: 0x0014A1D8 File Offset: 0x001483D8
		public TitleAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x0014A1F0 File Offset: 0x001483F0
		public void FetchCatalog(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/fusiontitles/titles");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x040044A2 RID: 17570
		private EndPoint _api;

		// Token: 0x040044A3 RID: 17571
		public static readonly int TitleAPIVersion = 1;
	}
}
