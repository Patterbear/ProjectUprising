using System;

// Token: 0x020001E2 RID: 482
[AttributeUsage(AttributeTargets.Class)]
public class AbilityRequirementAttribute : Attribute
{
	// Token: 0x06001092 RID: 4242 RVA: 0x00085A8C File Offset: 0x00083C8C
	public AbilityRequirementAttribute(string name, string description)
	{
		this.Name = name;
		this.Description = description;
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06001093 RID: 4243 RVA: 0x00085AA4 File Offset: 0x00083CA4
	// (set) Token: 0x06001094 RID: 4244 RVA: 0x00085AAC File Offset: 0x00083CAC
	public string Name { get; private set; }

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x06001095 RID: 4245 RVA: 0x00085AB8 File Offset: 0x00083CB8
	// (set) Token: 0x06001096 RID: 4246 RVA: 0x00085AC0 File Offset: 0x00083CC0
	public string Description { get; private set; }
}
