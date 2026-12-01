using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004C5 RID: 1221
	public class ResourcesAPI
	{
		// Token: 0x06001EC7 RID: 7879 RVA: 0x00080EC8 File Offset: 0x0007F0C8
		public ResourcesAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x00080EE0 File Offset: 0x0007F0E0
		public void FetchStatus(Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/resources/fetch");
			request.AddData("api", this.ResourcesAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteResourcesFetchStatus Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x00080F3C File Offset: 0x0007F13C
		public void DebugAddResource(string type, long amount, Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/resources/unittest-add-resource");
			request.AddData("api", this.ResourcesAPIVersion);
			request.AddData("type", type);
			request.AddData("amount", amount);
			request.AddData("reason", "game|debug");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteResourcesFetchStatus Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x0400141A RID: 5146
		private readonly int ResourcesAPIVersion = 1;

		// Token: 0x0400141B RID: 5147
		private EndPoint _api;
	}
}
