using System;
using System.Collections;

// Token: 0x020005F1 RID: 1521
public class CharacterRecordEntryStatistics : ICharacterRecordEntry
{
	// Token: 0x06003061 RID: 12385 RVA: 0x00116614 File Offset: 0x00114814
	public void Initialize()
	{
		this.killCount = 0;
	}

	// Token: 0x06003062 RID: 12386 RVA: 0x00116620 File Offset: 0x00114820
	public void PrepareData()
	{
	}

	// Token: 0x06003063 RID: 12387 RVA: 0x00116624 File Offset: 0x00114824
	public void SaveUniqueData(Hashtable record)
	{
	}

	// Token: 0x06003064 RID: 12388 RVA: 0x00116628 File Offset: 0x00114828
	public void LoadUniqueData(Hashtable record)
	{
	}

	// Token: 0x04003921 RID: 14625
	public int killCount;
}
