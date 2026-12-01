using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008BF RID: 2239
	public class PrizeManager : Manager
	{
		// Token: 0x060042E9 RID: 17129 RVA: 0x0015F2F8 File Offset: 0x0015D4F8
		public override void Initialize(Config config)
		{
			this._api = new PrizeAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060042EA RID: 17130 RVA: 0x0015F310 File Offset: 0x0015D510
		public void Claim(string prizeId, Action<eResponseCode, Hashtable> callback = null)
		{
			this._api.Claim(prizeId, delegate(eResponseCode response, Hashtable result)
			{
				if (response != eResponseCode.Success)
				{
					if (callback != null)
					{
						callback(response, result);
					}
					return;
				}
				if (callback != null)
				{
					callback(response, result);
				}
			});
		}

		// Token: 0x0400495C RID: 18780
		private PrizeAPI _api;
	}
}
