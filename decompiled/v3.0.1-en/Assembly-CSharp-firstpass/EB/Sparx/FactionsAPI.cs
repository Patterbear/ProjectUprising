using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000486 RID: 1158
	public class FactionsAPI
	{
		// Token: 0x06001C61 RID: 7265 RVA: 0x00079598 File Offset: 0x00077798
		public FactionsAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000795B0 File Offset: 0x000777B0
		public void SelectFaction(string factionId, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/factions/select");
			request.AddData("api", FactionsAPI.FactionsAPIVersion);
			request.AddData("f", factionId);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("Select Faction Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x04001312 RID: 4882
		public static readonly int FactionsAPIVersion = 1;

		// Token: 0x04001313 RID: 4883
		private EndPoint EndPoint;
	}
}
