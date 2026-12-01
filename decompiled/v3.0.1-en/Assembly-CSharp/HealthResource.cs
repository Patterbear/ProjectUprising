using System;

// Token: 0x020008FA RID: 2298
public class HealthResource : CappedResource
{
	// Token: 0x060044F8 RID: 17656 RVA: 0x00167004 File Offset: 0x00165204
	public HealthResource(float maxValue) : base(eResourceType.Health, maxValue)
	{
	}

	// Token: 0x060044F9 RID: 17657 RVA: 0x00167010 File Offset: 0x00165210
	public HealthResource(float maxValue, float currentValue) : base(eResourceType.Health, maxValue, currentValue)
	{
	}

	// Token: 0x060044FA RID: 17658 RVA: 0x0016701C File Offset: 0x0016521C
	public HealthResource(Stat maxValue) : base(eResourceType.Health, maxValue)
	{
	}

	// Token: 0x060044FB RID: 17659 RVA: 0x00167028 File Offset: 0x00165228
	public HealthResource(Stat maxValue, float currentValue) : base(eResourceType.Health, maxValue, currentValue)
	{
	}
}
