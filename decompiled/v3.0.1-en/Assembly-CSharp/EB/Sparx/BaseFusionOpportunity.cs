using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200082B RID: 2091
	public class BaseFusionOpportunity
	{
		// Token: 0x06003C88 RID: 15496 RVA: 0x0014E020 File Offset: 0x0014C220
		public BaseFusionOpportunity(Hashtable data)
		{
			this.Id = Dot.String("id", data, string.Empty);
			eFaction faction;
			SWATSpecificFactionExtensions.TryParseFaction(Dot.String("faction", data, string.Empty), out faction);
			this.Faction = faction;
			this.Rarity = (int)Dot.Enum<eOpportunityRarity>("rarity", data, eOpportunityRarity.Invalid);
			this._npcID = Dot.Integer("npc", data, 0);
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06003C89 RID: 15497 RVA: 0x0014E08C File Offset: 0x0014C28C
		// (set) Token: 0x06003C8A RID: 15498 RVA: 0x0014E094 File Offset: 0x0014C294
		public string Id { get; private set; }

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06003C8B RID: 15499 RVA: 0x0014E0A0 File Offset: 0x0014C2A0
		// (set) Token: 0x06003C8C RID: 15500 RVA: 0x0014E0A8 File Offset: 0x0014C2A8
		public eFaction Faction { get; private set; }

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06003C8D RID: 15501 RVA: 0x0014E0B4 File Offset: 0x0014C2B4
		// (set) Token: 0x06003C8E RID: 15502 RVA: 0x0014E0BC File Offset: 0x0014C2BC
		public int Rarity { get; private set; }

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06003C8F RID: 15503 RVA: 0x0014E0C8 File Offset: 0x0014C2C8
		public CharacterModel NPC
		{
			get
			{
				CharacterModel model = CharacterCatalog.Instance.GetModel(this._npcID);
				if (model == null)
				{
					DebugSystem.LogError("NPC not found in opportunity '{0}' for ID '{1}'", new object[]
					{
						this.Id,
						this._npcID
					});
				}
				return model;
			}
		}

		// Token: 0x040045D2 RID: 17874
		private int _npcID;
	}
}
