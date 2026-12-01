using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008AF RID: 2223
	public class FusionLootPacksManager : AutoRefreshingManager
	{
		// Token: 0x060041E2 RID: 16866 RVA: 0x0015ABA8 File Offset: 0x00158DA8
		public FusionLootPacksManager() : base("fusionLootPacks", 1)
		{
			this.Catalog = new FusionLootPackCatalog();
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060041E3 RID: 16867 RVA: 0x0015ABC4 File Offset: 0x00158DC4
		// (set) Token: 0x060041E4 RID: 16868 RVA: 0x0015ABCC File Offset: 0x00158DCC
		public FusionLootPackCatalog Catalog { get; private set; }

		// Token: 0x060041E5 RID: 16869 RVA: 0x0015ABD8 File Offset: 0x00158DD8
		public override void OnData(Hashtable data, Action<bool> callback)
		{
			this.Catalog.OnData(data);
			callback(true);
		}
	}
}
