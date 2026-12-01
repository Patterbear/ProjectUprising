using System;
using System.Collections.Generic;

// Token: 0x0200099B RID: 2459
public interface IGuildPaginatedDataSource
{
	// Token: 0x140000C7 RID: 199
	// (add) Token: 0x06004A72 RID: 19058
	// (remove) Token: 0x06004A73 RID: 19059
	event Action onDataSourceChanged;

	// Token: 0x17000C45 RID: 3141
	// (get) Token: 0x06004A74 RID: 19060
	int Count { get; }

	// Token: 0x17000C46 RID: 3142
	// (get) Token: 0x06004A75 RID: 19061
	string PrefabName { get; }

	// Token: 0x06004A76 RID: 19062
	void GetEntries(int start, int count, Action<List<object>> callback);
}
