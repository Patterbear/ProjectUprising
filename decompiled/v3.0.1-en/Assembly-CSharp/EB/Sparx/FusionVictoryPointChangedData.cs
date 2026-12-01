using System;

namespace EB.Sparx
{
	// Token: 0x02000848 RID: 2120
	public class FusionVictoryPointChangedData
	{
		// Token: 0x06003DA7 RID: 15783 RVA: 0x001502D8 File Offset: 0x0014E4D8
		public FusionVictoryPointChangedData(int characterId, int originalVictoryPoint, int newVictoryPoint)
		{
			this.CharacterId = characterId;
			this.OriginalVictoryPoint = originalVictoryPoint;
			this.NewVictoryPoint = newVictoryPoint;
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06003DA8 RID: 15784 RVA: 0x00150300 File Offset: 0x0014E500
		// (set) Token: 0x06003DA9 RID: 15785 RVA: 0x00150308 File Offset: 0x0014E508
		public int CharacterId { get; set; }

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06003DAA RID: 15786 RVA: 0x00150314 File Offset: 0x0014E514
		// (set) Token: 0x06003DAB RID: 15787 RVA: 0x0015031C File Offset: 0x0014E51C
		public int OriginalVictoryPoint { get; set; }

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06003DAC RID: 15788 RVA: 0x00150328 File Offset: 0x0014E528
		// (set) Token: 0x06003DAD RID: 15789 RVA: 0x00150330 File Offset: 0x0014E530
		public int NewVictoryPoint { get; set; }
	}
}
