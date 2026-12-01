using System;

namespace EB.Sparx
{
	// Token: 0x02000850 RID: 2128
	public class GoldChangedData
	{
		// Token: 0x06003E0E RID: 15886 RVA: 0x00150E88 File Offset: 0x0014F088
		public GoldChangedData(int characterId, int originalGold, int newGold)
		{
			this.CharacterId = characterId;
			this.OriginalGold = originalGold;
			this.NewGold = newGold;
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06003E0F RID: 15887 RVA: 0x00150EB0 File Offset: 0x0014F0B0
		// (set) Token: 0x06003E10 RID: 15888 RVA: 0x00150EB8 File Offset: 0x0014F0B8
		public int CharacterId { get; set; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06003E11 RID: 15889 RVA: 0x00150EC4 File Offset: 0x0014F0C4
		// (set) Token: 0x06003E12 RID: 15890 RVA: 0x00150ECC File Offset: 0x0014F0CC
		public int OriginalGold { get; set; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06003E13 RID: 15891 RVA: 0x00150ED8 File Offset: 0x0014F0D8
		// (set) Token: 0x06003E14 RID: 15892 RVA: 0x00150EE0 File Offset: 0x0014F0E0
		public int NewGold { get; set; }
	}
}
