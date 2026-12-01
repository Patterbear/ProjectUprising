using System;

// Token: 0x02000374 RID: 884
[AttributeUsage(AttributeTargets.Field)]
public class CSVAttribute : Attribute
{
	// Token: 0x06001F77 RID: 8055 RVA: 0x000CA8B0 File Offset: 0x000C8AB0
	public CSVAttribute(int maxListLength)
	{
		this.maxListLength = maxListLength;
	}

	// Token: 0x040017FE RID: 6142
	public int maxListLength;
}
