using System;

namespace EB.Sparx
{
	// Token: 0x020004B8 RID: 1208
	public class PerformanceAPI
	{
		// Token: 0x06001E66 RID: 7782 RVA: 0x0007FBE0 File Offset: 0x0007DDE0
		public PerformanceAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x0007FBF0 File Offset: 0x0007DDF0
		public void Fetch(string device, string CPU, string GPU, int platform, int memory, Action<string, object> callback)
		{
			Request request = this._api.Get("/performance/profile");
			request.AddData("device", device);
			request.AddData("cpu", CPU);
			request.AddData("gpu", GPU);
			request.AddData("platform", platform);
			request.AddData("mem", memory);
			this._api.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.result);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x040013F7 RID: 5111
		private EndPoint _api;
	}
}
