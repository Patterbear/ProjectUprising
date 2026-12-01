using System;

// Token: 0x020001E3 RID: 483
[AttributeUsage(AttributeTargets.Field)]
public class AbilityRequirementParameterAttribute : Attribute
{
	// Token: 0x06001097 RID: 4247 RVA: 0x00085ACC File Offset: 0x00083CCC
	public AbilityRequirementParameterAttribute(string name)
	{
		this.Name = name;
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x06001098 RID: 4248 RVA: 0x00085ADC File Offset: 0x00083CDC
	// (set) Token: 0x06001099 RID: 4249 RVA: 0x00085AE4 File Offset: 0x00083CE4
	public string Name { get; set; }
}
