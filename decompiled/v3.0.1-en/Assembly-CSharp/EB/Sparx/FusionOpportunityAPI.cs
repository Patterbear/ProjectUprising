using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007EB RID: 2027
	public class FusionOpportunityAPI : SparxAPI
	{
		// Token: 0x06003A68 RID: 14952 RVA: 0x00148468 File Offset: 0x00146668
		public FusionOpportunityAPI(EndPoint endPoint)
		{
			this._endpoint = endPoint;
		}

		// Token: 0x06003A69 RID: 14953 RVA: 0x00148478 File Offset: 0x00146678
		public void FetchCatalog(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Get("/opportunity/catalog");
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

		// Token: 0x06003A6A RID: 14954 RVA: 0x001484C4 File Offset: 0x001466C4
		public void RefreshOpportunities(int characterId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Get("/opportunity/refresh");
			request.AddData("characterId", characterId);
			this._endpoint.Service(request, delegate(Response result)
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

		// Token: 0x06003A6B RID: 14955 RVA: 0x0014851C File Offset: 0x0014671C
		public void Accept(int characterId, string opportunityId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Get("/opportunity/accept");
			request.AddData("characterId", characterId);
			request.AddData("opportunityId", opportunityId);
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

		// Token: 0x040043D7 RID: 17367
		private EndPoint _endpoint;
	}
}
