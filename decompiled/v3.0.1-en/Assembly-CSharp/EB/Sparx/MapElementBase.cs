using System;

namespace EB.Sparx
{
	// Token: 0x02000839 RID: 2105
	public abstract class MapElementBase
	{
		// Token: 0x06003CBF RID: 15551 RVA: 0x0014E670 File Offset: 0x0014C870
		protected MapElementBase()
		{
			this.Id = string.Empty;
			this.DisplayName = string.Empty;
			this.Description = string.Empty;
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x0014E6A4 File Offset: 0x0014C8A4
		// (set) Token: 0x06003CC1 RID: 15553 RVA: 0x0014E6AC File Offset: 0x0014C8AC
		public string InternalName { get; set; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x0014E6B8 File Offset: 0x0014C8B8
		// (set) Token: 0x06003CC3 RID: 15555 RVA: 0x0014E6C0 File Offset: 0x0014C8C0
		public string Id { get; set; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x0014E6CC File Offset: 0x0014C8CC
		// (set) Token: 0x06003CC5 RID: 15557 RVA: 0x0014E6D4 File Offset: 0x0014C8D4
		public string DisplayName { get; set; }

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x0014E6E0 File Offset: 0x0014C8E0
		// (set) Token: 0x06003CC7 RID: 15559 RVA: 0x0014E6E8 File Offset: 0x0014C8E8
		public string Description { get; set; }
	}
}
