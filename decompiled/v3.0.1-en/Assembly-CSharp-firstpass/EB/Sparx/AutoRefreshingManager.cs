using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000500 RID: 1280
	public abstract class AutoRefreshingManager : SubSystem, Updatable
	{
		// Token: 0x0600213A RID: 8506 RVA: 0x000871F0 File Offset: 0x000853F0
		public AutoRefreshingManager(string name, int api)
		{
			this.NextRefresh = 0;
			this.IsRefreshing = false;
			this.CheckHash = string.Empty;
			this.APIName = name;
			this.APIVersion = api;
			Hub.Instance.AutoRefreshingController.AddAutoRefreshingManager(this);
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x0600213B RID: 8507 RVA: 0x0008724C File Offset: 0x0008544C
		// (remove) Token: 0x0600213C RID: 8508 RVA: 0x00087268 File Offset: 0x00085468
		public event Action DataChanged;

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x00087284 File Offset: 0x00085484
		// (set) Token: 0x0600213E RID: 8510 RVA: 0x0008728C File Offset: 0x0008548C
		public int NextRefresh { get; private set; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600213F RID: 8511 RVA: 0x00087298 File Offset: 0x00085498
		// (set) Token: 0x06002140 RID: 8512 RVA: 0x000872A0 File Offset: 0x000854A0
		public bool IsRefreshing { get; private set; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x000872AC File Offset: 0x000854AC
		// (set) Token: 0x06002142 RID: 8514 RVA: 0x000872B4 File Offset: 0x000854B4
		public string CheckHash { get; set; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x000872C0 File Offset: 0x000854C0
		public override int Version
		{
			get
			{
				return this.APIVersion;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x000872C8 File Offset: 0x000854C8
		public override string Name
		{
			get
			{
				return this.APIName;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x000872D0 File Offset: 0x000854D0
		public virtual bool Optional
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002146 RID: 8518
		public abstract void OnData(Hashtable data, Action<bool> cb);

		// Token: 0x06002147 RID: 8519 RVA: 0x000872D4 File Offset: 0x000854D4
		public void RefreshNow(bool immediate = false)
		{
			this.NextRefresh = Time.Now;
			if (immediate)
			{
				Hub.Instance.AutoRefreshingController.RefreshNow();
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x00087304 File Offset: 0x00085504
		public virtual bool IsRefreshAllowed
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x00087308 File Offset: 0x00085508
		public bool CanStartRefresh
		{
			get
			{
				return !this.IsRefreshing && base.State == SubSystemState.Connected && this.NextRefresh > 0 && this.IsRefreshAllowed;
			}
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x0008734C File Offset: 0x0008554C
		public void StartRefresh()
		{
			this.IsRefreshing = true;
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x00087358 File Offset: 0x00085558
		public bool CompleteRefresh(AutoRefreshingUpdate update)
		{
			bool valid = false;
			if (update == null)
			{
				Debug.LogError("Error No Update Returned For '{0}'", new object[]
				{
					this.Name
				});
			}
			else if (!string.IsNullOrEmpty(update.Error))
			{
				Debug.LogError("Error Refreshing '{0}' -> {1}", new object[]
				{
					this.Name,
					update.Error
				});
			}
			else if (this.CheckHash == update.CheckHash)
			{
				this.NextRefresh = update.NextRefresh;
			}
			else
			{
				this.OnData(update.Data, delegate(bool success)
				{
					if (success)
					{
						this.CheckHash = update.CheckHash;
						this.NextRefresh = update.NextRefresh;
						if (this.DataChanged != null)
						{
							this.DataChanged();
						}
						valid = true;
					}
				});
			}
			this.IsRefreshing = false;
			return valid;
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x00087448 File Offset: 0x00085648
		protected void TriggerDataChanged()
		{
			if (this.DataChanged != null)
			{
				this.DataChanged();
			}
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x00087460 File Offset: 0x00085660
		public override string ToString()
		{
			string text = string.Empty;
			text = text + "AutoRefreshing " + this.APIName + "\n";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"\tAPI Version ",
				this.APIVersion,
				"\n"
			});
			text = text + "\tHash: " + this.CheckHash + "\n";
			text2 = text;
			return string.Concat(new object[]
			{
				text2,
				"\tNext Refresh: ",
				Time.FromPosixTime(this.NextRefresh),
				"\n"
			});
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x00087508 File Offset: 0x00085708
		public override void Initialize(Config config)
		{
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x0008750C File Offset: 0x0008570C
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x00087510 File Offset: 0x00085710
		public virtual void Update()
		{
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x00087514 File Offset: 0x00085714
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object(this.Name, base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				AutoRefreshAPI.OnRefreshData(this.Name, hashtable, delegate(string err, string updatedCheckHash, int nextRefresh, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						Debug.LogError("AutoRefreshingManager (" + base.GetType().Name + ") had difficulty connecting.  Error: " + err, new object[0]);
					}
					this.OnData(data, delegate(bool success)
					{
						if (success)
						{
							this.CheckHash = updatedCheckHash;
							this.NextRefresh = nextRefresh;
							if (this.DataChanged != null)
							{
								this.DataChanged();
							}
						}
						this.State = SubSystemState.Connected;
					});
				});
			}
			else if (!this.Optional)
			{
				Hub.Instance.AutoRefreshingController.Refresh(this, delegate(bool updated)
				{
					base.State = SubSystemState.Connected;
				});
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x00087594 File Offset: 0x00085794
		public override void Disconnect(bool isLogout)
		{
			this.NextRefresh = 0;
			this.IsRefreshing = false;
			this.CheckHash = string.Empty;
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x000875B0 File Offset: 0x000857B0
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (AutoRefreshingManager.<>f__switch$map8 == null)
				{
					AutoRefreshingManager.<>f__switch$map8 = new Dictionary<string, int>(1)
					{
						{
							"refresh",
							0
						}
					};
				}
				int num;
				if (AutoRefreshingManager.<>f__switch$map8.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						bool immediate = false;
						Hashtable hashtable = payload as Hashtable;
						if (hashtable != null)
						{
							immediate = Dot.Bool("immediate", hashtable, false);
						}
						this.RefreshNow(immediate);
					}
				}
			}
		}

		// Token: 0x0400152A RID: 5418
		private string APIName = string.Empty;

		// Token: 0x0400152B RID: 5419
		private int APIVersion = 1;
	}
}
