using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007F5 RID: 2037
	public class QuestLocalizationAPI : SparxAPI
	{
		// Token: 0x06003AB8 RID: 15032 RVA: 0x00149AD4 File Offset: 0x00147CD4
		public QuestLocalizationAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x00149AEC File Offset: 0x00147CEC
		public void FetchCatalog(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/quest/localization");
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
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

		// Token: 0x040043E7 RID: 17383
		private EndPoint _api;

		// Token: 0x040043E8 RID: 17384
		public static readonly int QuestLocalizationAPIVersion = 1;
	}
}
