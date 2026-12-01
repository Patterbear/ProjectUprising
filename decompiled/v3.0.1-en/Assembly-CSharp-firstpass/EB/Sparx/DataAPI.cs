using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000474 RID: 1140
	public class DataAPI
	{
		// Token: 0x06001B7B RID: 7035 RVA: 0x000765F4 File Offset: 0x000747F4
		public DataAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00076604 File Offset: 0x00074804
		public void Load(Id userId, string key, Action<string, Hashtable> callback)
		{
			Request request = this._api.Get(string.Format("/ds/{0}/{1}", userId, key));
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
					return;
				}
				callback(result.localizedError, null);
			});
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x00076650 File Offset: 0x00074850
		public void Save(Id userId, Hashtable data, Action<string> callback)
		{
			Request request = this._api.Post(string.Format("/ds/{0}", userId));
			request.AddData("data", data);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
					return;
				}
				callback(result.localizedError);
			});
		}

		// Token: 0x040012A7 RID: 4775
		private EndPoint _api;
	}
}
