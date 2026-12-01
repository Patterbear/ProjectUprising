using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020008AD RID: 2221
	public class FusionGlobalSettingsManager : AutoRefreshingManager
	{
		// Token: 0x060041D5 RID: 16853 RVA: 0x0015AA68 File Offset: 0x00158C68
		public FusionGlobalSettingsManager() : base("fusionGlobalSettings", 1)
		{
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060041D6 RID: 16854 RVA: 0x0015AA78 File Offset: 0x00158C78
		// (set) Token: 0x060041D7 RID: 16855 RVA: 0x0015AA80 File Offset: 0x00158C80
		public FusionGlobalSettingsData Settings { get; private set; }

		// Token: 0x060041D8 RID: 16856 RVA: 0x0015AA8C File Offset: 0x00158C8C
		public override void OnData(Hashtable data, Action<bool> callback)
		{
			this.Settings = new FusionGlobalSettingsData(data);
			callback(true);
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x0015AAA4 File Offset: 0x00158CA4
		public void Dump()
		{
			this.Settings.Dump();
		}
	}
}
