using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007EA RID: 2026
	public class FusionMissionsAPI : SparxAPI
	{
		// Token: 0x06003A63 RID: 14947 RVA: 0x001482E8 File Offset: 0x001464E8
		public FusionMissionsAPI(EndPoint endPoint)
		{
			this._endpoint = endPoint;
		}

		// Token: 0x06003A64 RID: 14948 RVA: 0x001482F8 File Offset: 0x001464F8
		public void FetchQueue(int characterId, eMissionQueue queue, bool payingToReroll, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Post("/fusionmissions/refresh");
			request.AddData("characterId", characterId);
			request.AddData("payingToReroll", payingToReroll);
			if (queue != eMissionQueue.None)
			{
				request.AddData("queue", queue.ToString());
			}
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

		// Token: 0x06003A65 RID: 14949 RVA: 0x00148380 File Offset: 0x00146580
		public void Reroll(int characterId, eMissionQueue queue, Action<eResponseCode, Hashtable> callback)
		{
			this.FetchQueue(characterId, queue, true, callback);
		}

		// Token: 0x06003A66 RID: 14950 RVA: 0x0014838C File Offset: 0x0014658C
		public void Start(int characterId, string userMissionId, int[] spiritUids, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Post("/fusionmissions/start");
			request.AddData("characterId", characterId);
			request.AddData("userMissionId", userMissionId);
			request.AddData("spiritUids", spiritUids);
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

		// Token: 0x06003A67 RID: 14951 RVA: 0x00148400 File Offset: 0x00146600
		public void ClaimRewards(int characterId, string userMissionId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Post("/fusionmissions/claimRewards");
			request.AddData("characterId", characterId);
			request.AddData("userMissionId", userMissionId);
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

		// Token: 0x040043D6 RID: 17366
		private EndPoint _endpoint;
	}
}
