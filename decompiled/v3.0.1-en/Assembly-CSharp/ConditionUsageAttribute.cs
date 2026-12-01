using System;

// Token: 0x0200037D RID: 893
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
public class ConditionUsageAttribute : Attribute
{
	// Token: 0x06001F8F RID: 8079 RVA: 0x000CAED8 File Offset: 0x000C90D8
	public ConditionUsageAttribute(string category)
	{
		this.category = category;
	}

	// Token: 0x0400180C RID: 6156
	public string category;
}
