using System;

namespace EB.Sparx
{
	// Token: 0x020004C7 RID: 1223
	public class SodaAPI
	{
		// Token: 0x06001ED4 RID: 7892 RVA: 0x000811C0 File Offset: 0x0007F3C0
		public SodaAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x000811D8 File Offset: 0x0007F3D8
		public void GenerateCertificate(Action<string, string> cb)
		{
			Request request = this._api.Post("/wske/cert");
			request.AddData("api", this.SodaAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.str);
				}
				else
				{
					Debug.LogError("GenerateCertificate Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x0400141E RID: 5150
		private readonly int SodaAPIVersion = 1;

		// Token: 0x0400141F RID: 5151
		private EndPoint _api;
	}
}
