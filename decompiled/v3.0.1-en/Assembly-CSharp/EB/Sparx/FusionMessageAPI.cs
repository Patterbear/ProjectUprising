using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007E9 RID: 2025
	public class FusionMessageAPI : SparxAPI
	{
		// Token: 0x06003A5F RID: 14943 RVA: 0x0014818C File Offset: 0x0014638C
		public FusionMessageAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003A60 RID: 14944 RVA: 0x0014819C File Offset: 0x0014639C
		public void Delete(string messageId, bool isMassMessage, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/messages/delete/" + messageId);
			request.AddData("isMassMessage", isMassMessage);
			this._api.Service(request, delegate(Response result)
			{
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

		// Token: 0x06003A61 RID: 14945 RVA: 0x001481F8 File Offset: 0x001463F8
		public void List(int skip, int limit, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/messages/list2");
			request.AddData("skip", skip);
			request.AddData("limit", limit);
			this._api.Service(request, delegate(Response result)
			{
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

		// Token: 0x06003A62 RID: 14946 RVA: 0x00148260 File Offset: 0x00146460
		public void Read(string messageId, bool isMassMessage, bool isMarkRead, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/messages/read/" + messageId);
			request.AddData("isMassMessage", (!isMassMessage) ? 0 : 1);
			request.AddData("isMarkRead", (!isMarkRead) ? 0 : 1);
			this._api.Service(request, delegate(Response result)
			{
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

		// Token: 0x040043D5 RID: 17365
		private EndPoint _api;
	}
}
