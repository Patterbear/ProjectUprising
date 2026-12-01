using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004C6 RID: 1222
	public class SkillTreesApi
	{
		// Token: 0x06001ECA RID: 7882 RVA: 0x00080FC4 File Offset: 0x0007F1C4
		public SkillTreesApi(EndPoint endpoint)
		{
			this._endPoint = endpoint;
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x00080FDC File Offset: 0x0007F1DC
		private void AddVersion(Request request)
		{
			request.AddData("api", SkillTreesApi.SkillTreesApiVersion);
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x00080FF4 File Offset: 0x0007F1F4
		private Request Get(string path)
		{
			Request request = this._endPoint.Get(path);
			this.AddVersion(request);
			return request;
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x00081018 File Offset: 0x0007F218
		private Request Post(string path)
		{
			Request request = this._endPoint.Post(path);
			this.AddVersion(request);
			return request;
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x0008103C File Offset: 0x0007F23C
		public void GetSkillTrees(Action<string, Hashtable> callback)
		{
			Request request = this.Get("/skilltrees/skilltrees-list");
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

		// Token: 0x06001ED0 RID: 7888 RVA: 0x0008107C File Offset: 0x0007F27C
		public void UnlockNodeLevel(string treeId, string nodeId, int level, Action<string, Hashtable> callback)
		{
			Request request = this.Post(string.Format("/skilltrees/unlock-node-level/{0}/{1}/{2}", treeId, nodeId, level.ToString()));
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

		// Token: 0x06001ED1 RID: 7889 RVA: 0x000810CC File Offset: 0x0007F2CC
		public void ActivateNodeLevel(string treeId, string nodeId, int level, Action<string, Hashtable> callback)
		{
			Request request = this.Post(string.Format("/skilltrees/activate-node-level/{0}/{1}/{2}", treeId, nodeId, level.ToString()));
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

		// Token: 0x06001ED2 RID: 7890 RVA: 0x0008111C File Offset: 0x0007F31C
		public void ResetTreeProgress(string treeId, bool useAlternatePricing, Action<string, Hashtable> callback)
		{
			Request request = this.Post(string.Format("/skilltrees/reset-tree-progress/{0}", treeId));
			request.AddData("alternatePricing", useAlternatePricing);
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

		// Token: 0x06001ED3 RID: 7891 RVA: 0x00081174 File Offset: 0x0007F374
		public void ActivateMultipleNodes(Hashtable activateData, Action<string, Hashtable> callback)
		{
			Request request = this.Post("/skilltrees/activate-multiple-nodes");
			request.AddData("activateData", activateData);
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

		// Token: 0x0400141C RID: 5148
		public static readonly int SkillTreesApiVersion = 1;

		// Token: 0x0400141D RID: 5149
		private EndPoint _endPoint;
	}
}
