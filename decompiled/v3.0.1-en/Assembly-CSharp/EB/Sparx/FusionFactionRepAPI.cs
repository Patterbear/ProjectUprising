using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007E5 RID: 2021
	public class FusionFactionRepAPI : SparxAPI
	{
		// Token: 0x06003A55 RID: 14933 RVA: 0x00147F6C File Offset: 0x0014616C
		public FusionFactionRepAPI(EndPoint endPoint)
		{
			this._endPoint = endPoint;
		}

		// Token: 0x06003A56 RID: 14934 RVA: 0x00147F7C File Offset: 0x0014617C
		public void ChangePrimaryFaction(int characterId, string faction, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/fusionfactionrep/primaryFaction/change");
			request.AddData("characterId", characterId);
			request.AddData("faction", faction);
			SparxAPI.ShowLoadingSpinner();
			this._endPoint.Service(request, delegate(Response result)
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

		// Token: 0x040043D1 RID: 17361
		private EndPoint _endPoint;
	}
}
