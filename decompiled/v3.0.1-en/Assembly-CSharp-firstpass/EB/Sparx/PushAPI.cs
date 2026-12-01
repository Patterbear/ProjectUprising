using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004BF RID: 1215
	public class PushAPI
	{
		// Token: 0x06001E9C RID: 7836 RVA: 0x00080528 File Offset: 0x0007E728
		public PushAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x00080538 File Offset: 0x0007E738
		public void GetPushToken(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/push/token");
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

		// Token: 0x0400140A RID: 5130
		private EndPoint _api;
	}
}
