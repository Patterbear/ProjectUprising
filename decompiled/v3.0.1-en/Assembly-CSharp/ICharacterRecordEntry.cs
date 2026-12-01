using System;
using System.Collections;

// Token: 0x020005F3 RID: 1523
public interface ICharacterRecordEntry
{
	// Token: 0x0600306A RID: 12394
	void Initialize();

	// Token: 0x0600306B RID: 12395
	void PrepareData();

	// Token: 0x0600306C RID: 12396
	void SaveUniqueData(Hashtable record);

	// Token: 0x0600306D RID: 12397
	void LoadUniqueData(Hashtable record);
}
