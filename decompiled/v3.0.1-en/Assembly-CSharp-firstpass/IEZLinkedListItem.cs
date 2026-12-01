using System;

// Token: 0x0200060A RID: 1546
public interface IEZLinkedListItem<T>
{
	// Token: 0x17000754 RID: 1876
	// (get) Token: 0x06002B2B RID: 11051
	// (set) Token: 0x06002B2C RID: 11052
	T prev { get; set; }

	// Token: 0x17000755 RID: 1877
	// (get) Token: 0x06002B2D RID: 11053
	// (set) Token: 0x06002B2E RID: 11054
	T next { get; set; }
}
