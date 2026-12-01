using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004C8 RID: 1224
	public class StatsAPI
	{
		// Token: 0x06001ED6 RID: 7894 RVA: 0x00081234 File Offset: 0x0007F434
		public StatsAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x0008124C File Offset: 0x0007F44C
		private void AddData(Request request)
		{
			request.AddData("api", this.APIVersion);
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x00081264 File Offset: 0x0007F464
		private Request Get(string path)
		{
			Request request = this._endPoint.Get(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x00081288 File Offset: 0x0007F488
		private Request Post(string path)
		{
			Request request = this._endPoint.Post(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x000812AC File Offset: 0x0007F4AC
		public void GetLoginData(Action<string, Hashtable> callback)
		{
			Request request = this.Get("/gamestats/get-login-data");
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x000812EC File Offset: 0x0007F4EC
		public void CheckLoginAchievements(Action<string> callback)
		{
			Request request = this.Get("/gamestats/check-login-achievements");
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null);
				}
				else
				{
					callback(res.localizedError);
				}
			});
		}

		// Token: 0x04001420 RID: 5152
		private readonly int APIVersion = 1;

		// Token: 0x04001421 RID: 5153
		private EndPoint _endPoint;
	}
}
