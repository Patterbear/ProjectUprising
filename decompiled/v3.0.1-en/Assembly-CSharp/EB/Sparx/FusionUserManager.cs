using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008B8 RID: 2232
	public class FusionUserManager : SubSystem
	{
		// Token: 0x0600426E RID: 17006 RVA: 0x0015CF3C File Offset: 0x0015B13C
		public void FetchUserData(Action<eResponseCode, FusionUserData> callback)
		{
			this._api.FetchUserData(delegate(eResponseCode responseCode, Hashtable data)
			{
				if (responseCode == eResponseCode.Success && data != null)
				{
					callback(responseCode, new FusionUserData(data));
					return;
				}
				callback(responseCode, null);
			});
		}

		// Token: 0x0600426F RID: 17007 RVA: 0x0015CF70 File Offset: 0x0015B170
		public override void Initialize(Config config)
		{
			this._api = new FusionUserAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06004270 RID: 17008 RVA: 0x0015CF88 File Offset: 0x0015B188
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004271 RID: 17009 RVA: 0x0015CF8C File Offset: 0x0015B18C
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06004272 RID: 17010 RVA: 0x0015CF98 File Offset: 0x0015B198
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x04004919 RID: 18713
		private FusionUserAPI _api;
	}
}
