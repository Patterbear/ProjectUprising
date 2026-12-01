using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004AB RID: 1195
	public class MOTDAPI
	{
		// Token: 0x06001DE2 RID: 7650 RVA: 0x0007E2CC File Offset: 0x0007C4CC
		public MOTDAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x0007E2E4 File Offset: 0x0007C4E4
		public void FetchStatus(bool templates, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/motd/status");
			request.AddData("api", MOTDAPI.MOTDAPIVersion);
			request.AddData("templates", templates);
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

		// Token: 0x040013BF RID: 5055
		public static readonly int MOTDAPIVersion = 3;

		// Token: 0x040013C0 RID: 5056
		private EndPoint _api;
	}
}
