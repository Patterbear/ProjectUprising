using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000493 RID: 1171
	public class GameEntitlementsAPI
	{
		// Token: 0x06001D1B RID: 7451 RVA: 0x0007B710 File Offset: 0x00079910
		public GameEntitlementsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x0007B728 File Offset: 0x00079928
		public void Refresh(Action<string, Hashtable> cb)
		{
			Request request = this._api.Get("/gameentitlements/refresh");
			request.AddData("api", GameEntitlementsAPI.GameEntitlementsAPIVersion);
			request.AddData("nonce", Nonce.Generate());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x04001369 RID: 4969
		public static readonly int GameEntitlementsAPIVersion = 1;

		// Token: 0x0400136A RID: 4970
		private EndPoint _api;
	}
}
