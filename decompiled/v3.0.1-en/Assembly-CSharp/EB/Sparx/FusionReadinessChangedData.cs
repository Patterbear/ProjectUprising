using System;

namespace EB.Sparx
{
	// Token: 0x02000849 RID: 2121
	public class FusionReadinessChangedData
	{
		// Token: 0x06003DAE RID: 15790 RVA: 0x0015033C File Offset: 0x0014E53C
		public FusionReadinessChangedData(int characterId, int originalReadiness, int newReadiness)
		{
			this.CharacterId = characterId;
			this.OriginalReadiness = originalReadiness;
			this.NewReadiness = newReadiness;
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06003DAF RID: 15791 RVA: 0x00150364 File Offset: 0x0014E564
		// (set) Token: 0x06003DB0 RID: 15792 RVA: 0x0015036C File Offset: 0x0014E56C
		public int CharacterId { get; set; }

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06003DB1 RID: 15793 RVA: 0x00150378 File Offset: 0x0014E578
		// (set) Token: 0x06003DB2 RID: 15794 RVA: 0x00150380 File Offset: 0x0014E580
		public int OriginalReadiness { get; set; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06003DB3 RID: 15795 RVA: 0x0015038C File Offset: 0x0014E58C
		// (set) Token: 0x06003DB4 RID: 15796 RVA: 0x00150394 File Offset: 0x0014E594
		public int NewReadiness { get; set; }
	}
}
