using System;

namespace EB.Sparx
{
	// Token: 0x02000542 RID: 1346
	public class LeaderboardManager : Manager
	{
		// Token: 0x060023DF RID: 9183 RVA: 0x00093B2C File Offset: 0x00091D2C
		public override void Initialize(Config config)
		{
			this._ep = base.Hub.ApiEndPoint;
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x00093B40 File Offset: 0x00091D40
		public void ReportScore(int leaderboardId, string context, LeaderboardManager.UpdateType update, int score, params string[] info)
		{
			Request request = this._ep.Post("/leaderboards/" + leaderboardId);
			request.AddData("score", score);
			request.AddData("info", info);
			request.AddData("update", update.ToString().ToLower());
			request.AddData("nonce", Nonce.Generate());
			if (!string.IsNullOrEmpty(context))
			{
				request.AddData("context", context);
			}
			this._ep.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					score = Dot.Integer("global.score", result.hashtable, score);
					if (this.Hub.GameCenterManager != null)
					{
						this.Hub.GameCenterManager.ReportScore(leaderboardId.ToString(), score);
					}
					if (this.Hub.GooglePlayGamesManager != null)
					{
						this.Hub.GooglePlayGamesManager.ReportScore(leaderboardId.ToString(), score);
					}
				}
			});
		}

		// Token: 0x04001661 RID: 5729
		private EndPoint _ep;

		// Token: 0x02000543 RID: 1347
		public enum UpdateType
		{
			// Token: 0x04001663 RID: 5731
			Set,
			// Token: 0x04001664 RID: 5732
			Max,
			// Token: 0x04001665 RID: 5733
			Min,
			// Token: 0x04001666 RID: 5734
			Inc,
			// Token: 0x04001667 RID: 5735
			Dec
		}
	}
}
