using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000575 RID: 1397
	public class ObjectivesManager : SubSystem, Updatable
	{
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060025C6 RID: 9670 RVA: 0x0009AB18 File Offset: 0x00098D18
		// (remove) Token: 0x060025C7 RID: 9671 RVA: 0x0009AB34 File Offset: 0x00098D34
		public event Action<List<ObjectiveItem>> OnFetchedObjectivesComplete;

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x0009AB50 File Offset: 0x00098D50
		public List<ObjectiveItem> Objectives
		{
			get
			{
				return this.objectives;
			}
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x0009AB58 File Offset: 0x00098D58
		public void Sync(Action<List<ObjectiveItem>> cb)
		{
			this._api.FetchObjectives(delegate(string error, Hashtable data)
			{
				this.OnFetchedObjectives(error, data);
				cb(this.objectives);
			});
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x0009AB90 File Offset: 0x00098D90
		public void Report(List<ObjectiveReport> updates, Action<List<ObjectiveItem>> cb)
		{
			this._api.ReportObjectives(updates, delegate(string error, Hashtable data)
			{
				this.OnFetchedObjectives(error, data);
				cb(this.objectives);
			});
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x0009ABCC File Offset: 0x00098DCC
		public void ResetObjectives()
		{
			this._api.ResetObjectives(delegate(string error, Hashtable data)
			{
				if (!string.IsNullOrEmpty(error))
				{
					Debug.LogError("Could not reset objectives: {0}", new object[]
					{
						error
					});
				}
				else
				{
					this.objectives.Clear();
				}
			});
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x0009ABE8 File Offset: 0x00098DE8
		private void OnFetchedObjectives(string error, Hashtable data)
		{
			this.objectives.Clear();
			if (!string.IsNullOrEmpty(error))
			{
				Debug.LogError("OnFetchedObjectives {0}", new object[]
				{
					error
				});
			}
			if (data != null)
			{
				foreach (object obj in data.Values)
				{
					Hashtable data2 = (Hashtable)obj;
					ObjectiveItem item = new ObjectiveItem(data2);
					this.objectives.Add(item);
				}
			}
			if (this.OnFetchedObjectivesComplete != null)
			{
				this.OnFetchedObjectivesComplete(this.objectives);
			}
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x0009ACB0 File Offset: 0x00098EB0
		public override void Initialize(Config config)
		{
			this._api = new ObjectivesAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x0009ACC8 File Offset: 0x00098EC8
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0009ACCC File Offset: 0x00098ECC
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("sobjs", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetchedObjectives(null, hashtable);
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.Sync(delegate(List<ObjectiveItem> objectives)
				{
					base.State = SubSystemState.Connected;
				});
			}
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x0009AD24 File Offset: 0x00098F24
		public void Update()
		{
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x0009AD28 File Offset: 0x00098F28
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x04001768 RID: 5992
		private List<ObjectiveItem> objectives = new List<ObjectiveItem>();

		// Token: 0x04001769 RID: 5993
		private ObjectivesAPI _api;
	}
}
