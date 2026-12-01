using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008AE RID: 2222
	public class FusionLeaderboardManager : SubSystem
	{
		// Token: 0x060041DB RID: 16859 RVA: 0x0015AABC File Offset: 0x00158CBC
		public override void Initialize(Config config)
		{
			this._api = new FusionLeaderboardAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x0015AAD4 File Offset: 0x00158CD4
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x0015AAE0 File Offset: 0x00158CE0
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x0015AAE4 File Offset: 0x00158CE4
		public Action<eResponseCode, Hashtable> LeaderboardResponseHandler(Action<eResponseCode, int, int, int, List<FusionLeaderboardEntryData>> callback)
		{
			return delegate(eResponseCode error, Hashtable data)
			{
				if (error != eResponseCode.Success)
				{
					callback(error, 0, 0, 0, null);
				}
				else
				{
					int obj = Dot.Integer("totalCount", data, 0);
					int obj2 = Dot.Integer("skip", data, 0);
					int obj3 = Dot.Integer("limit", data, 0);
					ArrayList arrayList = Dot.Array("data", data, null);
					List<FusionLeaderboardEntryData> list = new List<FusionLeaderboardEntryData>();
					if (arrayList != null)
					{
						for (int i = 0; i < arrayList.Count; i++)
						{
							list.Add(new FusionLeaderboardEntryData((Hashtable)arrayList[i]));
						}
					}
					callback(error, obj, obj2, obj3, list);
				}
			};
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x0015AB0C File Offset: 0x00158D0C
		public void GetLeaderboard(string leaderboardName, int page, Action<eResponseCode, int, int, int, List<FusionLeaderboardEntryData>> callback)
		{
			this._api.GetLeaderboard(leaderboardName, page, delegate(eResponseCode error, Hashtable data)
			{
				int obj = 0;
				int obj2 = 0;
				int obj3 = 0;
				List<FusionLeaderboardEntryData> list = null;
				if (error == eResponseCode.Success)
				{
					obj = Dot.Integer("totalCount", data, 0);
					obj2 = Dot.Integer("skip", data, 0);
					obj3 = Dot.Integer("limit", data, 0);
					ArrayList arrayList = Dot.Array("data", data, null);
					list = new List<FusionLeaderboardEntryData>();
					if (arrayList != null)
					{
						for (int i = 0; i < arrayList.Count; i++)
						{
							list.Add(new FusionLeaderboardEntryData((Hashtable)arrayList[i]));
						}
					}
				}
				if (callback != null)
				{
					callback(error, obj, obj2, obj3, list);
				}
			});
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x0015AB40 File Offset: 0x00158D40
		public void GetCharacterRank(int characterId, string leaderboardName, Action<eResponseCode, int> callback)
		{
			this._api.GetCharacterRank(characterId, leaderboardName, delegate(eResponseCode responseCode, Hashtable data)
			{
				int obj = -1;
				if (responseCode == eResponseCode.Success && data != null)
				{
					obj = Dot.Integer("rank", data, -1);
				}
				callback(responseCode, obj);
			});
		}

		// Token: 0x060041E1 RID: 16865 RVA: 0x0015AB74 File Offset: 0x00158D74
		public void GetGuildRank(string leaderboardName, string guildId, Action<eResponseCode, int> callback)
		{
			this._api.GetGuildRank(leaderboardName, guildId, delegate(eResponseCode responseCode, Hashtable data)
			{
				int obj = -1;
				if (responseCode == eResponseCode.Success && data != null)
				{
					obj = Dot.Integer("rank", data, -1);
				}
				callback(responseCode, obj);
			});
		}

		// Token: 0x040048E1 RID: 18657
		private FusionLeaderboardAPI _api;
	}
}
