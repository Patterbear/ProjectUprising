using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000475 RID: 1141
	public class DeepLinkingAPI
	{
		// Token: 0x06001B7E RID: 7038 RVA: 0x000766A8 File Offset: 0x000748A8
		public DeepLinkingAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000766C0 File Offset: 0x000748C0
		public void AddReferrer(ArrayList referrers, Action<string> cb)
		{
			Request request = this.EndPoint.Post("/deeplinking/referrers");
			request.AddData("api", DeepLinkingAPI.DeepLinkingAPIVersion);
			request.AddData("referrers", referrers);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null);
				}
				else
				{
					cb(result.localizedError);
				}
			});
		}

		// Token: 0x040012A8 RID: 4776
		public static readonly int DeepLinkingAPIVersion = 1;

		// Token: 0x040012A9 RID: 4777
		private EndPoint EndPoint;
	}
}
