using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004CA RID: 1226
	public class UserProfileAPI
	{
		// Token: 0x06001EE5 RID: 7909 RVA: 0x0008152C File Offset: 0x0007F72C
		public UserProfileAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x00081544 File Offset: 0x0007F744
		public void GetProfile(long uid, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/userprofile/");
			request.AddData("api", this.UserProfileAPIVersion);
			request.AddData("uid", uid.ToString());
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					callback(null, response.hashtable);
				}
				else
				{
					callback(response.error.ToString(), null);
				}
			});
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x000815B0 File Offset: 0x0007F7B0
		public void GetProfilesBulk(ArrayList uids, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/userprofile/bulk");
			request.AddData("api", this.UserProfileAPIVersion);
			request.AddData("uids", uids);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					callback(null, response.hashtable);
				}
				else
				{
					callback(response.error.ToString(), null);
				}
			});
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x00081618 File Offset: 0x0007F818
		public void FindProfiles(string name, int maxResults, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/userprofile/find");
			request.AddData("api", this.UserProfileAPIVersion);
			request.AddData("name", name);
			request.AddData("maxResults", maxResults);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					callback(null, response.hashtable);
				}
				else
				{
					callback(response.error.ToString(), null);
				}
			});
		}

		// Token: 0x04001424 RID: 5156
		private readonly int UserProfileAPIVersion = 1;

		// Token: 0x04001425 RID: 5157
		private EndPoint EndPoint;
	}
}
