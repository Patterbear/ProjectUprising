using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200046F RID: 1135
	public class AlliancesAPI
	{
		// Token: 0x06001B4E RID: 6990 RVA: 0x0007557C File Offset: 0x0007377C
		public AlliancesAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x00075594 File Offset: 0x00073794
		public void Refresh(Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/refresh");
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

		// Token: 0x06001B50 RID: 6992 RVA: 0x000755D8 File Offset: 0x000737D8
		public void CreateAlliance(AllianceCreateData createData, GameStorePricing pricing, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/create");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("name", createData.name);
			request.AddData("tag", createData.tag);
			request.AddData("msg", createData.msg);
			request.AddData("pubType", createData.pubType);
			request.AddData("data", createData.data);
			if (pricing != null)
			{
				request.AddData("gsPrice", pricing.toHashTable());
			}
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

		// Token: 0x06001B51 RID: 6993 RVA: 0x000756A0 File Offset: 0x000738A0
		public void JoinAlliance(long aid, bool allowSwitchAlliance, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/join");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
			request.AddData("allowSwitchAlliance", allowSwitchAlliance);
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

		// Token: 0x06001B52 RID: 6994 RVA: 0x00075720 File Offset: 0x00073920
		public void LeaveAlliance(long aid, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/leave");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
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

		// Token: 0x06001B53 RID: 6995 RVA: 0x0007578C File Offset: 0x0007398C
		public void UpdateAlliance(long aid, AllianceCreateData createData, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/update");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
			if (createData.name != string.Empty)
			{
				request.AddData("name", createData.name);
			}
			if (createData.tag != string.Empty)
			{
				request.AddData("tag", createData.tag);
			}
			if (createData.msg != string.Empty)
			{
				request.AddData("msg", createData.msg);
			}
			request.AddData("pubType", createData.pubType);
			request.AddData("data", createData.data);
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

		// Token: 0x06001B54 RID: 6996 RVA: 0x0007588C File Offset: 0x00073A8C
		public void GetAllianceDetails(long aid, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/details");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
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

		// Token: 0x06001B55 RID: 6997 RVA: 0x000758F8 File Offset: 0x00073AF8
		public void FindAlliances(AllianceSearchData searchData, Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/find");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("name", searchData.name);
			request.AddData("tag", searchData.tag);
			request.AddData("maxResults", searchData.maxResults);
			if (searchData.pubType != null)
			{
				request.AddData("pub", searchData.pubType);
			}
			request.AddData("exact", searchData.exactMatch);
			request.AddData("excludeFull", searchData.excludeFull);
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

		// Token: 0x06001B56 RID: 6998 RVA: 0x000759D4 File Offset: 0x00073BD4
		public void FindRecommendedAlliances(Action<string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/find-recommended");
			request.AddData("api", this.AlliancesAPIVersion);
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

		// Token: 0x06001B57 RID: 6999 RVA: 0x00075A30 File Offset: 0x00073C30
		public void KickMember(long aid, long uid, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/kick");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
			request.AddData("targetUid", uid.ToString());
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

		// Token: 0x06001B58 RID: 7000 RVA: 0x00075AB8 File Offset: 0x00073CB8
		public void PromoteMember(long aid, long uid, string rank, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/promote");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
			request.AddData("targetUid", uid.ToString());
			request.AddData("rank", rank);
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

		// Token: 0x06001B59 RID: 7001 RVA: 0x00075B4C File Offset: 0x00073D4C
		public void DemoteMember(long aid, long uid, string rank, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/demote");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
			request.AddData("targetUid", uid.ToString());
			request.AddData("rank", rank);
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

		// Token: 0x06001B5A RID: 7002 RVA: 0x00075BE0 File Offset: 0x00073DE0
		public void AssignOwner(long aid, long uid, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/assignOwner");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
			request.AddData("targetUid", uid.ToString());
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

		// Token: 0x06001B5B RID: 7003 RVA: 0x00075C68 File Offset: 0x00073E68
		public void InviteJoinAlliance(long aid, long uid, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/invite");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
			request.AddData("target", uid.ToString());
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

		// Token: 0x06001B5C RID: 7004 RVA: 0x00075CF0 File Offset: 0x00073EF0
		public void RequestJoinAlliance(long aid, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/request-join");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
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

		// Token: 0x06001B5D RID: 7005 RVA: 0x00075D64 File Offset: 0x00073F64
		public void RequestMembers(long aid, string category, Hashtable data, Action<string, string, Hashtable> callback)
		{
			Request request = this.EndPoint.Post("/alliances/request-members");
			request.AddData("api", this.AlliancesAPIVersion);
			request.AddData("aid", aid.ToString());
			request.AddData("request_cat", category);
			request.AddData("data", data);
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

		// Token: 0x06001B5E RID: 7006 RVA: 0x00075DF0 File Offset: 0x00073FF0
		private string GetLocalizedError(Response response)
		{
			return (!response.isLocalized) ? null : response.localizedError;
		}

		// Token: 0x0400129B RID: 4763
		private readonly int AlliancesAPIVersion = 1;

		// Token: 0x0400129C RID: 4764
		private EndPoint EndPoint;
	}
}
