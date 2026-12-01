using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007EC RID: 2028
	public class FusionSectorBattleAPI : SparxAPI
	{
		// Token: 0x06003A6C RID: 14956 RVA: 0x00148584 File Offset: 0x00146784
		public FusionSectorBattleAPI(EndPoint endpoint)
		{
			this._endpoint = endpoint;
		}

		// Token: 0x06003A6E RID: 14958 RVA: 0x0014859C File Offset: 0x0014679C
		public void Fetch(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Get("/fusionsectorbattle/getConfig");
			SparxAPI.ShowLoadingSpinner();
			this._endpoint.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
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

		// Token: 0x06003A6F RID: 14959 RVA: 0x001485E8 File Offset: 0x001467E8
		public void FetchBattleInstance(string sectorBattleInstanceId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Get("/fusionsectorbattle/" + sectorBattleInstanceId);
			SparxAPI.ShowLoadingSpinner();
			this._endpoint.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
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

		// Token: 0x040043D8 RID: 17368
		public static readonly int VERSION = 1;

		// Token: 0x040043D9 RID: 17369
		private EndPoint _endpoint;
	}
}
