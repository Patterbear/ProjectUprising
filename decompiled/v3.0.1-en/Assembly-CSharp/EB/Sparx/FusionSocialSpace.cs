using System;

namespace EB.Sparx
{
	// Token: 0x0200083D RID: 2109
	public class FusionSocialSpace : MapElementBase
	{
		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06003D03 RID: 15619 RVA: 0x0014EA7C File Offset: 0x0014CC7C
		// (set) Token: 0x06003D04 RID: 15620 RVA: 0x0014EA84 File Offset: 0x0014CC84
		public string RegionId { get; set; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06003D05 RID: 15621 RVA: 0x0014EA90 File Offset: 0x0014CC90
		// (set) Token: 0x06003D06 RID: 15622 RVA: 0x0014EA98 File Offset: 0x0014CC98
		public string OverworldPOI { get; set; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06003D07 RID: 15623 RVA: 0x0014EAA4 File Offset: 0x0014CCA4
		// (set) Token: 0x06003D08 RID: 15624 RVA: 0x0014EAAC File Offset: 0x0014CCAC
		public FusionWorld Parent { get; set; }

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06003D09 RID: 15625 RVA: 0x0014EAB8 File Offset: 0x0014CCB8
		// (set) Token: 0x06003D0A RID: 15626 RVA: 0x0014EAC0 File Offset: 0x0014CCC0
		public ConditionSet Conditions { get; set; }
	}
}
