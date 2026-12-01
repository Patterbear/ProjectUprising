using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007FC RID: 2044
	public class ShardsChangedData : GameEvent
	{
		// Token: 0x06003AE5 RID: 15077 RVA: 0x0014A418 File Offset: 0x00148618
		public ShardsChangedData(int characterId, Hashtable newShards)
		{
			this.NewShardsRecord = newShards;
			this.CharacterId = characterId;
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06003AE6 RID: 15078 RVA: 0x0014A430 File Offset: 0x00148630
		// (set) Token: 0x06003AE7 RID: 15079 RVA: 0x0014A438 File Offset: 0x00148638
		public int CharacterId { get; set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06003AE8 RID: 15080 RVA: 0x0014A444 File Offset: 0x00148644
		// (set) Token: 0x06003AE9 RID: 15081 RVA: 0x0014A44C File Offset: 0x0014864C
		public Hashtable NewShardsRecord { get; set; }
	}
}
