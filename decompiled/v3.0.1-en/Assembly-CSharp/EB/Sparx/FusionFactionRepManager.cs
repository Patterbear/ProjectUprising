using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008AB RID: 2219
	public class FusionFactionRepManager : SubSystem
	{
		// Token: 0x060041C9 RID: 16841 RVA: 0x0015A998 File Offset: 0x00158B98
		public void ChangePrimaryFaction(int characterId, string faction, Action<eResponseCode, Hashtable> callback)
		{
			this._api.ChangePrimaryFaction(characterId, faction, delegate(eResponseCode responseCode, Hashtable data)
			{
				if (responseCode != eResponseCode.Success)
				{
					callback(responseCode, null);
					return;
				}
				Hashtable obj = Dot.Object("factionRep", data, null);
				callback(responseCode, obj);
			});
		}

		// Token: 0x060041CA RID: 16842 RVA: 0x0015A9CC File Offset: 0x00158BCC
		public override void Initialize(Config config)
		{
			this._api = new FusionFactionRepAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060041CB RID: 16843 RVA: 0x0015A9E4 File Offset: 0x00158BE4
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060041CC RID: 16844 RVA: 0x0015A9E8 File Offset: 0x00158BE8
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060041CD RID: 16845 RVA: 0x0015A9F4 File Offset: 0x00158BF4
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040048DD RID: 18653
		private FusionFactionRepAPI _api;
	}
}
