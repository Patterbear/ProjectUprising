using System;

// Token: 0x02000913 RID: 2323
public class TempHealthResource : CappedResource
{
	// Token: 0x06004622 RID: 17954 RVA: 0x00169084 File Offset: 0x00167284
	public TempHealthResource(float maxValue) : base(eResourceType.TempHealth, maxValue)
	{
	}

	// Token: 0x06004623 RID: 17955 RVA: 0x00169090 File Offset: 0x00167290
	public TempHealthResource(float maxValue, float currentValue) : base(eResourceType.TempHealth, maxValue, currentValue)
	{
	}

	// Token: 0x06004624 RID: 17956 RVA: 0x0016909C File Offset: 0x0016729C
	public TempHealthResource(Stat maxValue) : base(eResourceType.TempHealth, maxValue)
	{
	}

	// Token: 0x06004625 RID: 17957 RVA: 0x001690A8 File Offset: 0x001672A8
	public TempHealthResource(Stat maxValue, float currentValue) : base(eResourceType.TempHealth, maxValue, currentValue)
	{
	}
}
