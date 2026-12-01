using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020007ED RID: 2029
	public class SpiritRealmAPI : SparxAPI
	{
		// Token: 0x06003A70 RID: 14960 RVA: 0x00148638 File Offset: 0x00146838
		public SpiritRealmAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A72 RID: 14962 RVA: 0x00148650 File Offset: 0x00146850
		public void FetchCatalog(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/spiritrealm/catalog");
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

		// Token: 0x06003A73 RID: 14963 RVA: 0x0014869C File Offset: 0x0014689C
		public void RequestTracks(int characterId, List<SpiritRealmTrack> tracks, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/spiritrealm/requestTracks");
			request.AddData("characterId", characterId);
			ArrayList arrayList = new ArrayList();
			foreach (SpiritRealmTrack spiritRealmTrack in tracks)
			{
				arrayList.Add(spiritRealmTrack.Id);
			}
			request.AddData("trackIds", arrayList);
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

		// Token: 0x040043DA RID: 17370
		private EndPoint _api;

		// Token: 0x040043DB RID: 17371
		public static readonly int SpiritRealmAPIVersion = 1;
	}
}
