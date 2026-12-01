using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004C0 RID: 1216
	public class RateMyAppAPI
	{
		// Token: 0x06001E9E RID: 7838 RVA: 0x0008057C File Offset: 0x0007E77C
		public RateMyAppAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x00080594 File Offset: 0x0007E794
		public void NotHappy(bool submittedEmail, string version, string set, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/ratemyapp/nothappy");
			request.AddData("api", RateMyAppAPI.RateMyAppAPIVersion);
			request.AddData("hash", version);
			request.AddData("set", set);
			request.AddData("email", submittedEmail);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("NotHappy Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x00080618 File Offset: 0x0007E818
		public void Happy(string version, string set, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/ratemyapp/happy");
			request.AddData("api", RateMyAppAPI.RateMyAppAPIVersion);
			request.AddData("hash", version);
			request.AddData("set", set);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("Happy Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x0008068C File Offset: 0x0007E88C
		public void RateLater(string version, string set, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/ratemyapp/rate/later");
			request.AddData("api", RateMyAppAPI.RateMyAppAPIVersion);
			request.AddData("hash", version);
			request.AddData("set", set);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("RateLater Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x00080700 File Offset: 0x0007E900
		public void RateNever(string version, string set, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/ratemyapp/rate/never");
			request.AddData("api", RateMyAppAPI.RateMyAppAPIVersion);
			request.AddData("hash", version);
			request.AddData("set", set);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("RateNever Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x00080774 File Offset: 0x0007E974
		public void RateComplete(string version, string set, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/ratemyapp/rate/complete");
			request.AddData("api", RateMyAppAPI.RateMyAppAPIVersion);
			request.AddData("hash", version);
			request.AddData("set", set);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("RateComplete Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x0400140B RID: 5131
		public static readonly int RateMyAppAPIVersion = 1;

		// Token: 0x0400140C RID: 5132
		private EndPoint EndPoint;
	}
}
