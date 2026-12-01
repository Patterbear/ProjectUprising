using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000473 RID: 1139
	public class ChatAPI
	{
		// Token: 0x06001B76 RID: 7030 RVA: 0x0007643C File Offset: 0x0007463C
		public ChatAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x00076454 File Offset: 0x00074654
		public void GetChatToken(Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/chat/token");
			request.AddData("api", this.ChatAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x000764B0 File Offset: 0x000746B0
		public void InviteToFriends(long uid, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/chat/inviteFriend");
			request.AddData("api", this.ChatAPIVersion);
			request.AddData("target", uid.ToString());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x0007651C File Offset: 0x0007471C
		public void InviteToFriends(long uid, Action<string, string, Hashtable> callback)
		{
			Request request = this._api.Post("/chat/inviteFriend");
			request.AddData("api", this.ChatAPIVersion);
			request.AddData("target", uid.ToString());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, null, result.hashtable);
				}
				else
				{
					callback(result.errorStr, result.localizedError, null);
				}
			});
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x00076588 File Offset: 0x00074788
		public void RemoveFromFriends(long uid, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/chat/removeFriend");
			request.AddData("api", this.ChatAPIVersion);
			request.AddData("target", uid.ToString());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x040012A5 RID: 4773
		private readonly int ChatAPIVersion = 1;

		// Token: 0x040012A6 RID: 4774
		private EndPoint _api;
	}
}
