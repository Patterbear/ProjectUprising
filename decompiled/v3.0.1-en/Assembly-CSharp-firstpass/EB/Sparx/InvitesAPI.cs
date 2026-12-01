using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004A0 RID: 1184
	public class InvitesAPI
	{
		// Token: 0x06001D9C RID: 7580 RVA: 0x0007D1DC File Offset: 0x0007B3DC
		public InvitesAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x0007D1F4 File Offset: 0x0007B3F4
		public void Refresh(Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/invites/refresh");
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

		// Token: 0x06001D9E RID: 7582 RVA: 0x0007D238 File Offset: 0x0007B438
		public void Accept(List<Hashtable> invites, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/invites/accept");
			request.AddData("api", this.InvitesAPIVersion);
			request.AddData("invites", invites);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					callback(null, null, response.hashtable);
				}
				else
				{
					callback(response.error.ToString(), this.GetLocalizedError(response), null);
				}
			});
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x0007D2A8 File Offset: 0x0007B4A8
		public void Reject(List<Hashtable> invites, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/invites/reject");
			request.AddData("api", this.InvitesAPIVersion);
			request.AddData("invites", invites);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					callback(null, null, response.hashtable);
				}
				else
				{
					callback(response.error.ToString(), this.GetLocalizedError(response), null);
				}
			});
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x0007D318 File Offset: 0x0007B518
		public void UpdatePrivacy(string category, bool allowInv, bool allowReq, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/invites/privacy");
			request.AddData("api", this.InvitesAPIVersion);
			request.AddData("category", category);
			request.AddData("allowInv", allowInv);
			request.AddData("allowReq", allowReq);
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

		// Token: 0x06001DA1 RID: 7585 RVA: 0x0007D3A4 File Offset: 0x0007B5A4
		private string GetLocalizedError(Response response)
		{
			return (!response.isLocalized) ? null : response.localizedError;
		}

		// Token: 0x0400139C RID: 5020
		private readonly int InvitesAPIVersion = 2;

		// Token: 0x0400139D RID: 5021
		private EndPoint EndPoint;
	}
}
