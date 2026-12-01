using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008A3 RID: 2211
	public class SparxFusionArmoryManager : SubSystem
	{
		// Token: 0x06004170 RID: 16752 RVA: 0x00159318 File Offset: 0x00157518
		public void ClaimRewards(int characterId, Action<eResponseCode, Hashtable> callback)
		{
			this._api.ClaimRewards(characterId, delegate(eResponseCode responseCode, Hashtable data)
			{
				if (responseCode != eResponseCode.Success)
				{
					callback(responseCode, null);
					return;
				}
				callback(responseCode, data);
			});
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x0015934C File Offset: 0x0015754C
		public override void Initialize(Config config)
		{
			this._api = new FusionArmoryAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06004172 RID: 16754 RVA: 0x00159364 File Offset: 0x00157564
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x00159368 File Offset: 0x00157568
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x00159374 File Offset: 0x00157574
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040048A2 RID: 18594
		private FusionArmoryAPI _api;
	}
}
