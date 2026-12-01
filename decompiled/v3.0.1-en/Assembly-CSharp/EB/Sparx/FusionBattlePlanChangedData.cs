using System;

namespace EB.Sparx
{
	// Token: 0x02000847 RID: 2119
	public class FusionBattlePlanChangedData
	{
		// Token: 0x06003DA0 RID: 15776 RVA: 0x00150274 File Offset: 0x0014E474
		public FusionBattlePlanChangedData(int characterId, int originalBattlePlan, int newBattlePlan)
		{
			this.CharacterId = characterId;
			this.OriginalBattlePlan = originalBattlePlan;
			this.NewBattlePlan = newBattlePlan;
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06003DA1 RID: 15777 RVA: 0x0015029C File Offset: 0x0014E49C
		// (set) Token: 0x06003DA2 RID: 15778 RVA: 0x001502A4 File Offset: 0x0014E4A4
		public int CharacterId { get; set; }

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06003DA3 RID: 15779 RVA: 0x001502B0 File Offset: 0x0014E4B0
		// (set) Token: 0x06003DA4 RID: 15780 RVA: 0x001502B8 File Offset: 0x0014E4B8
		public int OriginalBattlePlan { get; set; }

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06003DA5 RID: 15781 RVA: 0x001502C4 File Offset: 0x0014E4C4
		// (set) Token: 0x06003DA6 RID: 15782 RVA: 0x001502CC File Offset: 0x0014E4CC
		public int NewBattlePlan { get; set; }
	}
}
