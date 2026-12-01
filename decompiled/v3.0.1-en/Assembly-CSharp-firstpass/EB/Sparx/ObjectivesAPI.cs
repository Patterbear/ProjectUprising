using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004B4 RID: 1204
	public class ObjectivesAPI
	{
		// Token: 0x06001E3B RID: 7739 RVA: 0x0007F1A0 File Offset: 0x0007D3A0
		public ObjectivesAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x0007F1B8 File Offset: 0x0007D3B8
		public void FetchObjectives(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/objectives/fetch");
			request.AddData("api", this.ObjectivesAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0007F214 File Offset: 0x0007D414
		public void ReportObjectives(List<ObjectiveReport> updates, Action<string, Hashtable> callback)
		{
			Hashtable hashtable = new Hashtable();
			foreach (ObjectiveReport objectiveReport in updates)
			{
				if (objectiveReport.IsValid)
				{
					Hashtable hashtable2 = new Hashtable();
					hashtable2["_id"] = objectiveReport.Id;
					hashtable2["n"] = objectiveReport.Increment;
					hashtable[objectiveReport.Category] = hashtable2;
				}
			}
			Request request = this._api.Post("/objectives/report");
			request.AddData("api", this.ObjectivesAPIVersion);
			request.AddData("updates", hashtable);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x0007F31C File Offset: 0x0007D51C
		public void ResetObjectives(Action<string, Hashtable> callback)
		{
			Request request = this._api.Get("/objectives/reset");
			request.AddData("api", this.ObjectivesAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x040013E2 RID: 5090
		private readonly int ObjectivesAPIVersion = 1;

		// Token: 0x040013E3 RID: 5091
		private EndPoint _api;
	}
}
