using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004C9 RID: 1225
	public class TutorialAPI
	{
		// Token: 0x06001EDC RID: 7900 RVA: 0x0008132C File Offset: 0x0007F52C
		public TutorialAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x00081344 File Offset: 0x0007F544
		private void AddData(Request request)
		{
			request.AddData("api", this.TutorialAPIVersion);
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x0008135C File Offset: 0x0007F55C
		private Request Get(string path)
		{
			Request request = this._endPoint.Get(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x00081380 File Offset: 0x0007F580
		private Request Post(string path)
		{
			Request request = this._endPoint.Post(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x000813A4 File Offset: 0x0007F5A4
		public void GetLoginData(Action<string, Hashtable> cb)
		{
			Request request = this.Post("/tutorial/get-login-data");
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					cb(null, res.hashtable);
				}
				else
				{
					cb(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x000813E4 File Offset: 0x0007F5E4
		public void StartTutorial(string tutorialId, Action<string, Hashtable> cb)
		{
			Request request = this.Post("/tutorial/start-tutorial");
			request.AddData("tid", tutorialId);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					cb(null, res.hashtable);
				}
				else
				{
					cb(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x00081430 File Offset: 0x0007F630
		public void EarlyStartBranch(string tutorialId, string branchId, Action<string, Hashtable> cb)
		{
			Request request = this.Post("/tutorial/early-start-branch");
			request.AddData("tid", tutorialId);
			request.AddData("bid", branchId);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					cb(null, res.hashtable);
				}
				else
				{
					cb(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x00081488 File Offset: 0x0007F688
		public void StartBranch(string tutorialId, string branchId, Action<string, Hashtable> cb)
		{
			Request request = this.Post("/tutorial/start-branch");
			request.AddData("tid", tutorialId);
			request.AddData("bid", branchId);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					cb(null, res.hashtable);
				}
				else
				{
					cb(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x000814E0 File Offset: 0x0007F6E0
		public void CompleteTutorial(string tutorialId, Action<string, Hashtable> cb)
		{
			Request request = this.Post("/tutorial/complete-tutorial");
			request.AddData("tid", tutorialId);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					cb(null, res.hashtable);
				}
				else
				{
					cb(res.localizedError, null);
				}
			});
		}

		// Token: 0x04001422 RID: 5154
		private readonly int TutorialAPIVersion = 1;

		// Token: 0x04001423 RID: 5155
		private EndPoint _endPoint;
	}
}
