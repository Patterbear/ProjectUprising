using System;

// Token: 0x020008FC RID: 2300
public class ManaResource : CappedResource
{
	// Token: 0x06004512 RID: 17682 RVA: 0x00167290 File Offset: 0x00165490
	public ManaResource(float maxValue) : base(eResourceType.Mana, maxValue)
	{
	}

	// Token: 0x06004513 RID: 17683 RVA: 0x0016729C File Offset: 0x0016549C
	public ManaResource(float maxValue, float currentValue) : base(eResourceType.Mana, maxValue, currentValue)
	{
	}

	// Token: 0x06004514 RID: 17684 RVA: 0x001672A8 File Offset: 0x001654A8
	public ManaResource(Stat maxValue) : base(eResourceType.Mana, maxValue)
	{
	}

	// Token: 0x06004515 RID: 17685 RVA: 0x001672B4 File Offset: 0x001654B4
	public ManaResource(Stat maxValue, float currentValue) : base(eResourceType.Mana, maxValue, currentValue)
	{
	}
}
