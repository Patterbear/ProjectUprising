using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007E6 RID: 2022
	public class FusionGameStatsAPI : SparxAPI
	{
		// Token: 0x06003A57 RID: 14935 RVA: 0x00147FE4 File Offset: 0x001461E4
		public FusionGameStatsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A58 RID: 14936 RVA: 0x00147FF4 File Offset: 0x001461F4
		public void UpdateStat(string statName, int statValue, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/fusiongamestats/update");
			request.AddData("stat", statName);
			request.AddData("value", statValue);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x040043D2 RID: 17362
		private EndPoint _api;
	}
}
