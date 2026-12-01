using System;
using Newtonsoft.Json;

namespace EB.Sparx
{
	// Token: 0x020007FB RID: 2043
	public interface IFusionCatalogReader
	{
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06003ADA RID: 15066
		string CatalogName { get; }

		// Token: 0x06003ADB RID: 15067
		void ParseJSON(JsonTextReader jsonTextReader);

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06003ADC RID: 15068
		// (set) Token: 0x06003ADD RID: 15069
		string DataHash { get; set; }

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06003ADE RID: 15070
		string CachedDataHash { get; }

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06003ADF RID: 15071
		bool UsingCachedData { get; }

		// Token: 0x06003AE0 RID: 15072
		void DumpCachedData();

		// Token: 0x06003AE1 RID: 15073
		void Save();

		// Token: 0x06003AE2 RID: 15074
		bool Load();

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06003AE3 RID: 15075
		// (set) Token: 0x06003AE4 RID: 15076
		bool IsLoaded { get; set; }
	}
}
