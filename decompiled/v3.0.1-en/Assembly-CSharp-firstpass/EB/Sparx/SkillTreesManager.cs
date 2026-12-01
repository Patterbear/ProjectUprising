using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005B1 RID: 1457
	public class SkillTreesManager : AutoRefreshingManager
	{
		// Token: 0x06002822 RID: 10274 RVA: 0x000A3CAC File Offset: 0x000A1EAC
		public SkillTreesManager() : base("skilltrees", SkillTreesApi.SkillTreesApiVersion)
		{
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x000A3CCC File Offset: 0x000A1ECC
		public override bool Optional
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x000A3CD0 File Offset: 0x000A1ED0
		public SkillTreesDB db
		{
			get
			{
				return this._db;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x000A3CD8 File Offset: 0x000A1ED8
		// (set) Token: 0x06002826 RID: 10278 RVA: 0x000A3CE0 File Offset: 0x000A1EE0
		public static SkillTreesManager Instance { get; private set; }

		// Token: 0x06002827 RID: 10279 RVA: 0x000A3CE8 File Offset: 0x000A1EE8
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._api = new SkillTreesApi(base.Hub.ApiEndPoint);
			this._config = config.SkillTreesConfig;
			this.sendQueue = new SkillTreesSendQueue(this._api, this._db);
			base.Hub.URLManager.Register("/skilltrees", delegate(URLRequest req)
			{
				if (this._config.JumpToSkillTrees != null)
				{
					this._config.JumpToSkillTrees();
				}
			}, null);
			SkillTreesManager.Instance = this;
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x000A3D60 File Offset: 0x000A1F60
		public override void Async(string message, object payload)
		{
			base.Async(message, payload);
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x000A3D6C File Offset: 0x000A1F6C
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			this.status = Dot.Enum<SkillTreesManager.Status>("st_status", data, SkillTreesManager.Status.Disabled);
			cb(true);
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x000A3D88 File Offset: 0x000A1F88
		public override void Disconnect(bool isLogout)
		{
			this._db.Clear();
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x000A3D98 File Offset: 0x000A1F98
		public void FetchAll()
		{
			this.GetSkillTrees(delegate(string error, SkillTreesDB db)
			{
				if (!string.IsNullOrEmpty(error))
				{
					Debug.LogWarning("SkillTreesManager.Fetch: GetSkillTrees...Failed", new object[0]);
					base.FatalError(error);
					return;
				}
			});
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x000A3DAC File Offset: 0x000A1FAC
		public void GetSkillTrees(Action<string, SkillTreesDB> onComplete)
		{
			this._api.GetSkillTrees(delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					onComplete(err, null);
					return;
				}
				this._db.AddSkillTrees(result);
				SkillTreesManager.Status status = Dot.Enum<SkillTreesManager.Status>("st_status", result, SkillTreesManager.Status.Unknown);
				if (status != SkillTreesManager.Status.Unknown)
				{
					this.status = status;
				}
				onComplete(err, this._db);
			});
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x000A3DE4 File Offset: 0x000A1FE4
		public void UnlockNodeLevel(string treeId, string nodeId, int level, Action<string, SkillTreesDB> onComplete)
		{
			this._api.UnlockNodeLevel(treeId, nodeId, level, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					onComplete(err, null);
					return;
				}
				Hashtable hashtable = Dot.Object("progression", result, null);
				if (hashtable != null)
				{
					this._db.FullProgressionUpdate(hashtable);
				}
				onComplete(err, this._db);
			});
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x000A3E20 File Offset: 0x000A2020
		public void ActivateNodeLevel(string treeId, string nodeId, int level, Action<string, SkillTreesDB> onComplete)
		{
			this._api.ActivateNodeLevel(treeId, nodeId, level, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					onComplete(err, null);
					return;
				}
				Hashtable hashtable = Dot.Object("progression", result, null);
				if (hashtable != null)
				{
					this._db.FullProgressionUpdate(hashtable);
				}
				Hashtable hashtable2 = Dot.Object("respecCosts", result, null);
				if (hashtable2 != null)
				{
					this._db.RespecCostUpdate(hashtable2);
				}
				onComplete(err, this._db);
			});
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x000A3E5C File Offset: 0x000A205C
		public void ResetTreeProgress(string treeId, bool useAlternatePricing, Action<string, SkillTreesDB> onComplete)
		{
			this._api.ResetTreeProgress(treeId, useAlternatePricing, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					onComplete(err, null);
					return;
				}
				Hashtable hashtable = Dot.Object("progression", result, null);
				if (hashtable != null)
				{
					this._db.FullProgressionUpdate(hashtable);
				}
				Hashtable hashtable2 = Dot.Object("respecCosts", result, null);
				if (hashtable2 != null)
				{
					this._db.RespecCostUpdate(hashtable2);
				}
				onComplete(err, this._db);
			});
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x000A3E98 File Offset: 0x000A2098
		public bool AddNodeLevelToSendQueue(string treeId, string nodeId, int level)
		{
			return this.sendQueue.AddNodeLevel(treeId, nodeId, level);
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x000A3EA8 File Offset: 0x000A20A8
		public void RemoveNodeFromSendQueue(string treeId, string nodeId)
		{
			this.sendQueue.RemoveNode(treeId, nodeId);
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000A3EB8 File Offset: 0x000A20B8
		public void SendQueuedNodeActivations(Action<string, SkillTreesDB> onComplete)
		{
			this._api.ActivateMultipleNodes(this.sendQueue.SendData, delegate(string err, Hashtable result)
			{
				this.ClearQueuedNodeActivations();
				if (!string.IsNullOrEmpty(err))
				{
					onComplete(err, null);
					return;
				}
				Hashtable hashtable = Dot.Object("progression", result, null);
				if (hashtable != null)
				{
					this._db.FullProgressionUpdate(hashtable);
				}
				Hashtable hashtable2 = Dot.Object("respecCosts", result, null);
				if (hashtable2 != null)
				{
					this._db.RespecCostUpdate(hashtable2);
				}
				onComplete(err, this._db);
			});
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x000A3EFC File Offset: 0x000A20FC
		public void ClearQueuedNodeActivations()
		{
			this.sendQueue.Clear();
		}

		// Token: 0x040018B9 RID: 6329
		private SkillTreesApi _api;

		// Token: 0x040018BA RID: 6330
		private SkillTreesDB _db = new SkillTreesDB();

		// Token: 0x040018BB RID: 6331
		private SkillTreesConfig _config;

		// Token: 0x040018BC RID: 6332
		public SkillTreesSendQueue sendQueue;

		// Token: 0x040018BD RID: 6333
		public SkillTreesManager.Status status;

		// Token: 0x020005B2 RID: 1458
		public enum Status
		{
			// Token: 0x040018C0 RID: 6336
			Unknown,
			// Token: 0x040018C1 RID: 6337
			Enabled,
			// Token: 0x040018C2 RID: 6338
			Disabled,
			// Token: 0x040018C3 RID: 6339
			ComingSoon
		}
	}
}
