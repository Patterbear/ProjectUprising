using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008A1 RID: 2209
	public class DynamicEventManager : SubSystem
	{
		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x06004141 RID: 16705 RVA: 0x001588C8 File Offset: 0x00156AC8
		// (remove) Token: 0x06004142 RID: 16706 RVA: 0x001588E4 File Offset: 0x00156AE4
		public event Action<DynamicEventData> onEventsFetch;

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06004143 RID: 16707 RVA: 0x00158900 File Offset: 0x00156B00
		// (set) Token: 0x06004144 RID: 16708 RVA: 0x00158908 File Offset: 0x00156B08
		public DynamicEventData EventData { get; private set; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06004145 RID: 16709 RVA: 0x00158914 File Offset: 0x00156B14
		public bool IsActive
		{
			get
			{
				return this.EventData != null && this.EventData.Count > 0;
			}
		}

		// Token: 0x06004146 RID: 16710 RVA: 0x00158940 File Offset: 0x00156B40
		public void AddEventsFetchCallback(Action<DynamicEventData> callback)
		{
			this.RemoveEventsFetchCallback(callback);
			this.onEventsFetch = (Action<DynamicEventData>)Delegate.Combine(this.onEventsFetch, callback);
		}

		// Token: 0x06004147 RID: 16711 RVA: 0x00158960 File Offset: 0x00156B60
		public void RemoveEventsFetchCallback(Action<DynamicEventData> callback)
		{
			this.onEventsFetch = (Action<DynamicEventData>)Delegate.Remove(this.onEventsFetch, callback);
		}

		// Token: 0x06004148 RID: 16712 RVA: 0x0015897C File Offset: 0x00156B7C
		public void FetchEvents()
		{
			if (!this._isRequestInProgress)
			{
				if (this.EventData == null || DateTime.Now > this._lastFetchTimeStamp.AddSeconds((double)DynamicEventManager.FetchPeriodSeconds))
				{
					this._lastFetchTimeStamp = DateTime.Now;
					this._isRequestInProgress = true;
					this._api.Json(delegate(eResponseCode response, Hashtable result)
					{
						this._isRequestInProgress = false;
						if (response != eResponseCode.Success)
						{
							if (this.onEventsFetch != null)
							{
								this.onEventsFetch(null);
							}
							return;
						}
						DynamicEventData dynamicEventData = new DynamicEventData(result);
						this.EventData = dynamicEventData;
						if (this.onEventsFetch != null)
						{
							this.onEventsFetch(dynamicEventData);
						}
					});
				}
				else if (this.EventData != null && this.onEventsFetch != null)
				{
					this.onEventsFetch(this.EventData);
				}
			}
		}

		// Token: 0x06004149 RID: 16713 RVA: 0x00158A14 File Offset: 0x00156C14
		public override void Initialize(Config config)
		{
			this._api = new DynamicEventAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x0600414A RID: 16714 RVA: 0x00158A2C File Offset: 0x00156C2C
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600414B RID: 16715 RVA: 0x00158A30 File Offset: 0x00156C30
		public override void Connect()
		{
			this._isRequestInProgress = false;
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x00158A40 File Offset: 0x00156C40
		public override void Disconnect(bool isLogout)
		{
			this._isRequestInProgress = false;
		}

		// Token: 0x0400488C RID: 18572
		private DynamicEventAPI _api;

		// Token: 0x0400488D RID: 18573
		private DateTime _lastFetchTimeStamp = DateTime.Now;

		// Token: 0x0400488E RID: 18574
		private bool _isRequestInProgress;

		// Token: 0x0400488F RID: 18575
		private static float FetchPeriodSeconds = 60f;
	}
}
