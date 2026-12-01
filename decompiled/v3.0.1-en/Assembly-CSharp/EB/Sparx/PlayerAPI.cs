using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007F2 RID: 2034
	public class PlayerAPI : SparxAPI
	{
		// Token: 0x06003AA5 RID: 15013 RVA: 0x0014957C File Offset: 0x0014777C
		public PlayerAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003AA6 RID: 15014 RVA: 0x0014958C File Offset: 0x0014778C
		public void BuyCharacterSlot(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/player/buyCharacterSlot");
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), result.hashtable);
			});
		}

		// Token: 0x06003AA7 RID: 15015 RVA: 0x001495D8 File Offset: 0x001477D8
		public void Get(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/player");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback(result.localizedError, null);
			});
		}

		// Token: 0x06003AA8 RID: 15016 RVA: 0x0014961C File Offset: 0x0014781C
		public void SetDataVersion(string versionId)
		{
			Request request = this._api.Post("/player/setDataVersion");
			request.AddData("versionId", versionId);
			this._api.Service(request, delegate(Response result)
			{
			});
		}

		// Token: 0x040043E1 RID: 17377
		private EndPoint _api;

		// Token: 0x040043E2 RID: 17378
		private Data _data;
	}
}
