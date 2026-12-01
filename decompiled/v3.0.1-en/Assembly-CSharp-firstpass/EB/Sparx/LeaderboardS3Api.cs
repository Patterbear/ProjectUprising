using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004A2 RID: 1186
	public class LeaderboardS3Api
	{
		// Token: 0x06001DA7 RID: 7591 RVA: 0x0007D534 File Offset: 0x0007B734
		public LeaderboardS3Api(EndPoint endpoint)
		{
			this._endPoint = endpoint;
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x0007D54C File Offset: 0x0007B74C
		private void AddVersion(Request request)
		{
			request.AddData("api", LeaderboardS3Api.LeaderboardsS3ApiVersion);
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x0007D564 File Offset: 0x0007B764
		private Request Get(string path)
		{
			Request request = this._endPoint.Get(path);
			this.AddVersion(request);
			return request;
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x0007D588 File Offset: 0x0007B788
		private Request Post(string path)
		{
			Request request = this._endPoint.Post(path);
			this.AddVersion(request);
			return request;
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x0007D5AC File Offset: 0x0007B7AC
		public void GetFileForScore(string setId, int score, Action<string, Hashtable> callback)
		{
			string geoJoined = Hub.Instance.LoginManager.LocalUser.GeoJoined;
			Request request = this.Get(string.Format("/leaderboardss3/file-for-score/{0}/{1}/{2}", setId, score, geoJoined));
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x0007D610 File Offset: 0x0007B810
		public void GetFileForRank(string setId, int rank, Action<string, Hashtable> callback)
		{
			string geoJoined = Hub.Instance.LoginManager.LocalUser.GeoJoined;
			Request request = this.Get(string.Format("/leaderboardss3/file-for-rank/{0}/{1}/{2}", setId, rank, geoJoined));
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x0007D674 File Offset: 0x0007B874
		public void GetScoresByUserIds(string setId, List<Id> ids, Action<string, Hashtable> callback)
		{
			if (string.IsNullOrEmpty(setId) || ids == null)
			{
				callback("invalid params", null);
				return;
			}
			Request request = this.Post("/leaderboardss3/get-scores-by-userids");
			request.AddData("setId", setId);
			request.AddData("ids", ids);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x040013A0 RID: 5024
		public static readonly int LeaderboardsS3ApiVersion = 1;

		// Token: 0x040013A1 RID: 5025
		private EndPoint _endPoint;
	}
}
