using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020008BD RID: 2237
	public class PlayerManager : Manager
	{
		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x060042DA RID: 17114 RVA: 0x0015F070 File Offset: 0x0015D270
		// (remove) Token: 0x060042DB RID: 17115 RVA: 0x0015F08C File Offset: 0x0015D28C
		public event Action<int> CharacterSlotsUpdateEvent;

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x060042DC RID: 17116 RVA: 0x0015F0A8 File Offset: 0x0015D2A8
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x0015F0AC File Offset: 0x0015D2AC
		public override void Initialize(Config config)
		{
			this._api = new PlayerAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x0015F0C4 File Offset: 0x0015D2C4
		public void BuyCharacterSlot(Action<bool> isSuccessful)
		{
			this._api.BuyCharacterSlot(delegate(eResponseCode response, Hashtable data)
			{
				if (response.CheckAndShowModal(null))
				{
					if (this.CharacterSlotsUpdateEvent != null)
					{
						this.CharacterSlotsUpdateEvent(Dot.Integer("characterSlots", data, 0));
					}
					isSuccessful(true);
				}
				else
				{
					isSuccessful(false);
				}
			});
		}

		// Token: 0x060042DF RID: 17119 RVA: 0x0015F0FC File Offset: 0x0015D2FC
		public void InitDataVersion()
		{
			if (!string.IsNullOrEmpty(UserData.CustomDataVersion))
			{
				DebugSystem.Log("Initialized data version to: " + UserData.CustomDataVersion, LogType.Log);
				this._api.SetDataVersion(UserData.CustomDataVersion);
			}
		}

		// Token: 0x04004952 RID: 18770
		private PlayerAPI _api;
	}
}
