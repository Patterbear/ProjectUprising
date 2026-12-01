using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007E3 RID: 2019
	public class FusionArmoryAPI : SparxAPI
	{
		// Token: 0x06003A51 RID: 14929 RVA: 0x00147E38 File Offset: 0x00146038
		public FusionArmoryAPI(EndPoint endPoint)
		{
			this._endPoint = endPoint;
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x00147E48 File Offset: 0x00146048
		public void ClaimRewards(int characterId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/fusionarmory/claimRewards");
			request.AddData("characterId", characterId);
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

		// Token: 0x040043CE RID: 17358
		private EndPoint _endPoint;
	}
}
