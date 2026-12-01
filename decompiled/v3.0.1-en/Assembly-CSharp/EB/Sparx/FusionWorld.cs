using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200083C RID: 2108
	public class FusionWorld : MapElementBase
	{
		// Token: 0x06003CF3 RID: 15603 RVA: 0x0014E9D4 File Offset: 0x0014CBD4
		public FusionWorld()
		{
			this.SocialSpaces = new List<FusionSocialSpace>();
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06003CF4 RID: 15604 RVA: 0x0014E9E8 File Offset: 0x0014CBE8
		// (set) Token: 0x06003CF5 RID: 15605 RVA: 0x0014E9F0 File Offset: 0x0014CBF0
		public string SocialSpaceMapPrefab { get; set; }

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06003CF6 RID: 15606 RVA: 0x0014E9FC File Offset: 0x0014CBFC
		// (set) Token: 0x06003CF7 RID: 15607 RVA: 0x0014EA04 File Offset: 0x0014CC04
		public string ActivatePrefab { get; set; }

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06003CF8 RID: 15608 RVA: 0x0014EA10 File Offset: 0x0014CC10
		// (set) Token: 0x06003CF9 RID: 15609 RVA: 0x0014EA18 File Offset: 0x0014CC18
		public string WorldIconPrefab { get; set; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06003CFA RID: 15610 RVA: 0x0014EA24 File Offset: 0x0014CC24
		// (set) Token: 0x06003CFB RID: 15611 RVA: 0x0014EA2C File Offset: 0x0014CC2C
		public eFusionWorldType WorldType { get; set; }

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06003CFC RID: 15612 RVA: 0x0014EA38 File Offset: 0x0014CC38
		// (set) Token: 0x06003CFD RID: 15613 RVA: 0x0014EA40 File Offset: 0x0014CC40
		public List<FusionSocialSpace> SocialSpaces { get; set; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06003CFE RID: 15614 RVA: 0x0014EA4C File Offset: 0x0014CC4C
		// (set) Token: 0x06003CFF RID: 15615 RVA: 0x0014EA54 File Offset: 0x0014CC54
		public FusionStarSystem Parent { get; set; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06003D00 RID: 15616 RVA: 0x0014EA60 File Offset: 0x0014CC60
		// (set) Token: 0x06003D01 RID: 15617 RVA: 0x0014EA68 File Offset: 0x0014CC68
		public ConditionSet Conditions { get; set; }
	}
}
