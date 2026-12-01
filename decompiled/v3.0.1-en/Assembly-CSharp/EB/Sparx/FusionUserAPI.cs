using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007EE RID: 2030
	public class FusionUserAPI : SparxAPI
	{
		// Token: 0x06003A74 RID: 14964 RVA: 0x00148760 File Offset: 0x00146960
		public FusionUserAPI(EndPoint endpoint)
		{
			this._endpoint = endpoint;
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x00148770 File Offset: 0x00146970
		public void FetchUserData(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._endpoint.Get("/users");
			this._endpoint.Service(request, delegate(Response result)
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

		// Token: 0x040043DC RID: 17372
		private EndPoint _endpoint;
	}
}
