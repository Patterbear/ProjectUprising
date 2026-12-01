using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007F1 RID: 2033
	public class PartyAPI : SparxAPI
	{
		// Token: 0x06003A97 RID: 14999 RVA: 0x001490A4 File Offset: 0x001472A4
		public PartyAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A98 RID: 15000 RVA: 0x001490B4 File Offset: 0x001472B4
		public void AcceptInvitation(string partyId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/party/acceptInvitation");
			request.AddData("partyId", partyId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback((string)result.error, result.hashtable);
			});
		}

		// Token: 0x06003A99 RID: 15001 RVA: 0x0014910C File Offset: 0x0014730C
		public void AddInvitationByName(string inviteeName, string gameKey, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/party/addInvitation");
			request.AddData("inviteeName", inviteeName);
			request.AddData("gameKey", gameKey);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback((string)result.error, result.hashtable);
			});
		}

		// Token: 0x06003A9A RID: 15002 RVA: 0x00149170 File Offset: 0x00147370
		public void AddInvitationByUid(long inviteeId, string gameKey, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/party/addInvitation");
			request.AddData("invitee", inviteeId);
			request.AddData("gameKey", gameKey);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback((string)result.error, result.hashtable);
			});
		}

		// Token: 0x06003A9B RID: 15003 RVA: 0x001491D8 File Offset: 0x001473D8
		public void AssignLeader(long newLeaderId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/party/assignLeader");
			request.AddData("newLeaderId", newLeaderId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback((string)result.error, result.hashtable);
			});
		}

		// Token: 0x06003A9C RID: 15004 RVA: 0x00149230 File Offset: 0x00147430
		public void Create(Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/party/create");
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback((string)result.error, result.hashtable);
			});
		}

		// Token: 0x06003A9D RID: 15005 RVA: 0x0014927C File Offset: 0x0014747C
		public void FindInvitation(Action<string, ArrayList> callback)
		{
			Request request = this._api.Post("/party/findInvitation");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.arrayList);
					return;
				}
				callback((string)result.error, null);
			});
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x001492C0 File Offset: 0x001474C0
		public void GetInfo(Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/party/getInfo");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback((string)result.error, result.hashtable);
			});
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x00149304 File Offset: 0x00147504
		public void Kick(long memberId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/party/kick");
			request.AddData("memberId", memberId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback((string)result.error, result.hashtable);
			});
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x0014935C File Offset: 0x0014755C
		public void Leave(Action<string> callback)
		{
			Request request = this._api.Post("/party/leave");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
					return;
				}
				callback((string)result.error);
			});
		}

		// Token: 0x06003AA1 RID: 15009 RVA: 0x001493A0 File Offset: 0x001475A0
		public void RejectInvitation(string partyId, string reason, Action<bool> callback)
		{
			Request request = this._api.Post("/party/rejectInvitation");
			request.AddData("partyId", partyId);
			request.AddData("reason", reason);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(true);
					return;
				}
				callback(false);
			});
		}

		// Token: 0x06003AA2 RID: 15010 RVA: 0x00149404 File Offset: 0x00147604
		public void CancelInvitation(long inviteeId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/party/cancelInvitation");
			request.AddData("invitee", inviteeId);
			SparxAPI.ShowLoadingSpinner();
			this._api.Service(request, delegate(Response result)
			{
				SparxAPI.HideLoadingSpinner();
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback((string)result.error, result.hashtable);
			});
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x00149460 File Offset: 0x00147660
		public void StartGame(int characterId, int dungeonId, bool forceLocal, string masterHostname, int masterPort, string privateKey, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/party/startGame");
			request.AddData("characterId", characterId);
			request.AddData("forceLocal", forceLocal);
			request.AddData("dungeonId", dungeonId);
			request.AddData("masterHostname", masterHostname);
			request.AddData("masterPort", masterPort);
			request.AddData("privateKey", privateKey);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003AA4 RID: 15012 RVA: 0x00149504 File Offset: 0x00147704
		public void StartGame(int characterId, int dungeonId, bool forceLocal, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/party/startGame");
			request.AddData("characterId", characterId);
			request.AddData("forceLocal", forceLocal);
			request.AddData("dungeonId", dungeonId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x040043DF RID: 17375
		private EndPoint _api;

		// Token: 0x040043E0 RID: 17376
		private Data _data;
	}
}
