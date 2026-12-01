using System;

// Token: 0x02000385 RID: 901
[AttributeUsage(AttributeTargets.Class)]
public class ConditionEventAttribute : Attribute
{
	// Token: 0x06001F9E RID: 8094 RVA: 0x000CB948 File Offset: 0x000C9B48
	public ConditionEventAttribute(string name)
	{
		this.Name = name;
	}

	// Token: 0x17000481 RID: 1153
	// (get) Token: 0x06001F9F RID: 8095 RVA: 0x000CB958 File Offset: 0x000C9B58
	// (set) Token: 0x06001FA0 RID: 8096 RVA: 0x000CB960 File Offset: 0x000C9B60
	public string Name { get; set; }
}
