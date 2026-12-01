using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000897 RID: 2199
	public class SpiritsChangedData
	{
		// Token: 0x060040E5 RID: 16613 RVA: 0x00157AE4 File Offset: 0x00155CE4
		public SpiritsChangedData(int characterId, Hashtable newSpiritsRecord, Hashtable newSpirit)
		{
			this.CharacterId = characterId;
			this.NewSpiritsRecord = newSpiritsRecord;
			this.NewSpirit = newSpirit;
			this.NewSpiritUID = Dot.Integer("uid", this.NewSpirit, 0);
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x060040E6 RID: 16614 RVA: 0x00157B24 File Offset: 0x00155D24
		// (set) Token: 0x060040E7 RID: 16615 RVA: 0x00157B2C File Offset: 0x00155D2C
		public int CharacterId { get; set; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x060040E8 RID: 16616 RVA: 0x00157B38 File Offset: 0x00155D38
		// (set) Token: 0x060040E9 RID: 16617 RVA: 0x00157B40 File Offset: 0x00155D40
		public Hashtable NewSpiritsRecord { get; set; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060040EA RID: 16618 RVA: 0x00157B4C File Offset: 0x00155D4C
		// (set) Token: 0x060040EB RID: 16619 RVA: 0x00157B54 File Offset: 0x00155D54
		public Hashtable NewSpirit { get; set; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x060040EC RID: 16620 RVA: 0x00157B60 File Offset: 0x00155D60
		// (set) Token: 0x060040ED RID: 16621 RVA: 0x00157B68 File Offset: 0x00155D68
		public int NewSpiritUID { get; set; }
	}
}
