using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007E7 RID: 2023
	public class FusionLeaderboardAPI : SparxAPI
	{
		// Token: 0x06003A59 RID: 14937 RVA: 0x00148040 File Offset: 0x00146240
		public FusionLeaderboardAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A5A RID: 14938 RVA: 0x00148050 File Offset: 0x00146250
		public void GetLeaderboard(string leaderboardName, int page, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get(string.Concat(new object[]
			{
				"/fusioncappedleaderboard/",
				leaderboardName,
				"/",
				page
			}));
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x001480A0 File Offset: 0x001462A0
		public void GetCharacterRank(int characterId, string leaderboardName, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/fusioncappedleaderboard/characterRank");
			request.AddData("characterId", characterId);
			request.AddData("leaderboardName", leaderboardName);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x001480EC File Offset: 0x001462EC
		public void GetGuildRank(string guildId, string leaderboardName, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/fusioncappedleaderboard/guildRank");
			request.AddData("leaderboardName", leaderboardName);
			request.AddData("guildId", guildId);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x040043D3 RID: 17363
		private EndPoint _api;
	}
}
