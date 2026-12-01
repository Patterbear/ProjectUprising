using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000501 RID: 1281
	public class AutoRefreshingController : SubSystem, Updatable
	{
		// Token: 0x06002156 RID: 8534 RVA: 0x000876B4 File Offset: 0x000858B4
		public AutoRefreshingController()
		{
			this.Api = null;
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x000876F0 File Offset: 0x000858F0
		// (set) Token: 0x06002158 RID: 8536 RVA: 0x000876F8 File Offset: 0x000858F8
		public AutoRefreshAPI Api { get; private set; }

		// Token: 0x06002159 RID: 8537 RVA: 0x00087704 File Offset: 0x00085904
		public void AddAutoRefreshingManager(AutoRefreshingManager manager)
		{
			if (!this.Managers.ContainsKey(manager.Name))
			{
				this.Managers.Add(manager.Name, manager);
			}
			else
			{
				Debug.LogError("Duplicate AutoRefreshing Name '{0}'", new object[]
				{
					manager.Name
				});
			}
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x0008775C File Offset: 0x0008595C
		public void RefreshNow()
		{
			this.LastCheck = 0;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x00087768 File Offset: 0x00085968
		public override void Initialize(Config config)
		{
			this.Config = config.AutoRefreshingConfig;
			this.Api = new AutoRefreshAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600215C RID: 8540 RVA: 0x00087798 File Offset: 0x00085998
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x0008779C File Offset: 0x0008599C
		public void Update()
		{
			int now = Time.Now;
			int num = (this.Config.CheckInterval < 0) ? 0 : this.Config.CheckInterval;
			if (now <= this.LastCheck + num)
			{
				return;
			}
			if (this.Config.RefreshingAllowed != null && !this.Config.RefreshingAllowed())
			{
				return;
			}
			this.LastCheck = now;
			bool flag = false;
			this.refreshing.Clear();
			foreach (KeyValuePair<string, AutoRefreshingManager> keyValuePair in this.Managers)
			{
				if (keyValuePair.Value.CanStartRefresh)
				{
					if (now >= keyValuePair.Value.NextRefresh)
					{
						flag = true;
					}
					int num2 = (this.Config.GroupingWindow < 0) ? 0 : this.Config.GroupingWindow;
					if (now + num2 > keyValuePair.Value.NextRefresh)
					{
						this.refreshing.Add(keyValuePair.Value);
					}
				}
			}
			if (flag)
			{
				foreach (AutoRefreshingManager autoRefreshingManager in this.refreshing)
				{
					autoRefreshingManager.StartRefresh();
				}
				this.Api.GroupRefresh(this.refreshing, delegate(string err, Dictionary<string, AutoRefreshingUpdate> updates)
				{
					foreach (AutoRefreshingManager autoRefreshingManager2 in this.refreshing)
					{
						if (!string.IsNullOrEmpty(err))
						{
							Debug.LogError("AutoRefreshingController Error:{0}", new object[]
							{
								err
							});
						}
						AutoRefreshingUpdate update = null;
						if (updates != null && !updates.TryGetValue(autoRefreshingManager2.Name, out update))
						{
							update = null;
						}
						autoRefreshingManager2.CompleteRefresh(update);
					}
				});
			}
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x0008795C File Offset: 0x00085B5C
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x00087968 File Offset: 0x00085B68
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x0008796C File Offset: 0x00085B6C
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (AutoRefreshingController.<>f__switch$map9 == null)
				{
					AutoRefreshingController.<>f__switch$map9 = new Dictionary<string, int>(2)
					{
						{
							"refreshall",
							0
						},
						{
							"refreshdata",
							1
						}
					};
				}
				int num;
				if (AutoRefreshingController.<>f__switch$map9.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							Hashtable data = payload as Hashtable;
							AutoRefreshingUpdate autoRefreshingUpdate = new AutoRefreshingUpdate(data);
							string name = autoRefreshingUpdate.Name;
							if (!string.IsNullOrEmpty(name))
							{
								AutoRefreshingManager autoRefreshingManager = null;
								if (this.Managers.TryGetValue(name, out autoRefreshingManager))
								{
									autoRefreshingManager.CompleteRefresh(autoRefreshingUpdate);
								}
							}
						}
					}
					else
					{
						bool flag = false;
						Hashtable hashtable = payload as Hashtable;
						if (hashtable != null)
						{
							flag = Dot.Bool("immediate", hashtable, false);
						}
						foreach (KeyValuePair<string, AutoRefreshingManager> keyValuePair in this.Managers)
						{
							if (keyValuePair.Value != null)
							{
								keyValuePair.Value.RefreshNow(false);
							}
						}
						if (flag)
						{
							this.RefreshNow();
						}
					}
				}
			}
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x00087ACC File Offset: 0x00085CCC
		public void Refresh(AutoRefreshingManager manager, Action<bool> cb)
		{
			manager.StartRefresh();
			this.Api.Refresh(manager.Name, manager.Version, manager.CheckHash, delegate(string err, string updatedCheckHash, int nextRefresh, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					if (err != "'" + this.Name + "' unknown controller" || !manager.Optional)
					{
						Debug.LogError("Error Refreshing '{0}' -> {1}", new object[]
						{
							this.Name,
							err
						});
					}
					cb(false);
				}
				else
				{
					AutoRefreshingUpdate update = new AutoRefreshingUpdate(err, updatedCheckHash, nextRefresh, data);
					bool obj = manager.CompleteRefresh(update);
					cb(obj);
				}
			});
		}

		// Token: 0x04001531 RID: 5425
		private AutoRefreshingConfig Config = new AutoRefreshingConfig();

		// Token: 0x04001532 RID: 5426
		private Dictionary<string, AutoRefreshingManager> Managers = new Dictionary<string, AutoRefreshingManager>();

		// Token: 0x04001533 RID: 5427
		private int LastCheck;

		// Token: 0x04001534 RID: 5428
		private List<AutoRefreshingManager> refreshing = new List<AutoRefreshingManager>();
	}
}
