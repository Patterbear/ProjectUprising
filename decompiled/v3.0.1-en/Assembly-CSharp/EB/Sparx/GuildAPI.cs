using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007EF RID: 2031
	public class GuildAPI : SparxAPI
	{
		// Token: 0x06003A76 RID: 14966 RVA: 0x001487B4 File Offset: 0x001469B4
		public GuildAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x001487C4 File Offset: 0x001469C4
		public void AcceptInvitation(string guildId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/acceptInvitation");
			request.AddData("guildId", guildId);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x001487FC File Offset: 0x001469FC
		public void ApproveJoin(long memberUid, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/approveJoin");
			request.AddData("memberUid", memberUid);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x0014883C File Offset: 0x00146A3C
		public void CheckNewGuildName(string name, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/checkNewGuildName");
			request.AddData("name", name);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x00148874 File Offset: 0x00146A74
		public void Create(string name, string description, Hashtable emblem, int recruitment, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/create");
			request.AddData("name", name);
			request.AddData("description", description);
			request.AddData("emblem", emblem);
			request.AddData("recruitment", recruitment);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x001488D8 File Offset: 0x00146AD8
		public void Current(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/guild/current");
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x00148904 File Offset: 0x00146B04
		public void Demote(long memberUid, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/demote");
			request.AddData("memberUid", memberUid);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A7D RID: 14973 RVA: 0x00148944 File Offset: 0x00146B44
		public void Find(string name, Action<eResponseCode, ArrayList> callback)
		{
			Request request = this._api.Post("/guild/find");
			request.AddData("name", name);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.arrayList);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x00148994 File Offset: 0x00146B94
		public void FindJoinable(int skip, int limit, Action<eResponseCode, ArrayList> callback)
		{
			Request request = this._api.Get(string.Concat(new object[]
			{
				"/guild/findJoinable/",
				skip,
				"/",
				limit
			}));
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.arrayList);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x00148A00 File Offset: 0x00146C00
		public void Get(string guildId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/guild/get/" + guildId);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x00148A34 File Offset: 0x00146C34
		public void GetApplications(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/guild/applications");
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x00148A60 File Offset: 0x00146C60
		public void GetApplicationCount(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/guild/applicationCount");
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A82 RID: 14978 RVA: 0x00148A8C File Offset: 0x00146C8C
		public void GetConfig(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/guild/config");
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A83 RID: 14979 RVA: 0x00148AB8 File Offset: 0x00146CB8
		public void GetInvitations(int skip, int limit, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get(string.Concat(new object[]
			{
				"/guild/invitations/",
				skip,
				"/",
				limit
			}));
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x00148B0C File Offset: 0x00146D0C
		public void GetLeaderboard(int page, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/guild/leaderBoard/" + page);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x00148B44 File Offset: 0x00146D44
		public void GetLeaderboardByGuildId(string guildId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/guild/leaderBoardByGuild/" + guildId);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x00148B78 File Offset: 0x00146D78
		public void InviteByUserName(string name, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/invite");
			request.AddData("inviteeName", name);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A87 RID: 14983 RVA: 0x00148BB0 File Offset: 0x00146DB0
		public void InviteByUid(long uid, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/invite");
			request.AddData("inviteeUid", uid);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A88 RID: 14984 RVA: 0x00148BF0 File Offset: 0x00146DF0
		public void Join(string guildId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/join");
			request.AddData("guildId", guildId);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A89 RID: 14985 RVA: 0x00148C28 File Offset: 0x00146E28
		public void Kick(long memberUid, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/kick");
			request.AddData("memberUid", memberUid);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A8A RID: 14986 RVA: 0x00148C68 File Offset: 0x00146E68
		public void Leave(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/guild/leave");
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A8B RID: 14987 RVA: 0x00148C94 File Offset: 0x00146E94
		public void Promote(long memberUid, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/promote");
			request.AddData("memberUid", memberUid);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A8C RID: 14988 RVA: 0x00148CD4 File Offset: 0x00146ED4
		public void RejectInvitation(string guildId, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/rejectInvitation");
			request.AddData("guildId", guildId);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A8D RID: 14989 RVA: 0x00148D0C File Offset: 0x00146F0C
		public void RejectJoin(long memberUid, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/rejectJoin");
			request.AddData("memberUid", memberUid);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A8E RID: 14990 RVA: 0x00148D4C File Offset: 0x00146F4C
		public void SetDescription(string description, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/setDescription");
			request.AddData("description", description);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A8F RID: 14991 RVA: 0x00148D84 File Offset: 0x00146F84
		public void SetEmblem(Hashtable emblem, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/setEmblem");
			request.AddData("emblem", emblem);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A90 RID: 14992 RVA: 0x00148DBC File Offset: 0x00146FBC
		public void SetRecruitment(int recruitment, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/setRecruitment");
			request.AddData("recruitment", recruitment);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A91 RID: 14993 RVA: 0x00148DFC File Offset: 0x00146FFC
		public void UpdateSetting(string description, Hashtable emblem, int recruitment, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/updateSetting");
			request.AddData("description", description);
			request.AddData("emblem", emblem);
			request.AddData("recruitment", recruitment);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x06003A92 RID: 14994 RVA: 0x00148E54 File Offset: 0x00147054
		public void SetMajordomo(string domoNameInput, string starSystemSelect, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/guild/setMajordomo");
			request.AddData("majordomoName", domoNameInput);
			request.AddData("majordomoTarget", starSystemSelect);
			base.ProcessRequest(this._api, request, callback);
		}

		// Token: 0x040043DD RID: 17373
		private EndPoint _api;
	}
}
