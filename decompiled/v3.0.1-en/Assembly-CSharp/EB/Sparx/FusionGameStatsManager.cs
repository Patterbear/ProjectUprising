using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008AC RID: 2220
	public class FusionGameStatsManager : SubSystem
	{
		// Token: 0x060041CF RID: 16847 RVA: 0x0015AA00 File Offset: 0x00158C00
		public void UpdateStat(string statName, int statValue)
		{
			this._api.UpdateStat(statName, statValue, delegate(eResponseCode responseCode, Hashtable data)
			{
			});
		}

		// Token: 0x060041D0 RID: 16848 RVA: 0x0015AA38 File Offset: 0x00158C38
		public override void Initialize(Config config)
		{
			this._api = new FusionGameStatsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060041D1 RID: 16849 RVA: 0x0015AA50 File Offset: 0x00158C50
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060041D2 RID: 16850 RVA: 0x0015AA54 File Offset: 0x00158C54
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060041D3 RID: 16851 RVA: 0x0015AA60 File Offset: 0x00158C60
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040048DE RID: 18654
		private FusionGameStatsAPI _api;
	}
}
