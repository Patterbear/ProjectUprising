using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007E2 RID: 2018
	public class FriendsAPI : SparxAPI
	{
		// Token: 0x06003A47 RID: 14919 RVA: 0x00147B00 File Offset: 0x00145D00
		public FriendsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x00147B10 File Offset: 0x00145D10
		public void AllFriends(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/friends/all");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x00147B54 File Offset: 0x00145D54
		public void MutualFriends(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/friends");
			request.AddData("status", "mutual");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x00147BA8 File Offset: 0x00145DA8
		public void SentFriendRequests(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/friends");
			request.AddData("status", "sent");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x00147BFC File Offset: 0x00145DFC
		public void ReceivedFriendRequests(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/friends");
			request.AddData("status", "received");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x00147C50 File Offset: 0x00145E50
		public void RequestFriend(long? inviteeId, string inviteeName, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/friends/request");
			if (inviteeId != null)
			{
				request.AddData("inviteeUid", inviteeId);
			}
			else
			{
				if (inviteeName == null)
				{
					throw new ArgumentException("Must pass either inviteeUid or inviteeName");
				}
				request.AddData("inviteeName", inviteeName);
			}
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x00147CD8 File Offset: 0x00145ED8
		public void AcceptFriendRequest(long inviterId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/friends/accept");
			request.AddData("inviterUid", inviterId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x00147D30 File Offset: 0x00145F30
		public void RejectFriendRequest(long inviterId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/friends/reject");
			request.AddData("inviterUid", inviterId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x06003A4F RID: 14927 RVA: 0x00147D88 File Offset: 0x00145F88
		public void CancelFriendRequest(long inviteeId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/friends/cancel");
			request.AddData("inviteeUid", inviteeId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x00147DE0 File Offset: 0x00145FE0
		public void RemoveFriend(long friendId, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/friends/remove");
			request.AddData("friendUid", friendId);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()).ToString(), null);
				}
			});
		}

		// Token: 0x040043CC RID: 17356
		private EndPoint _api;

		// Token: 0x040043CD RID: 17357
		private Data _data;
	}
}
