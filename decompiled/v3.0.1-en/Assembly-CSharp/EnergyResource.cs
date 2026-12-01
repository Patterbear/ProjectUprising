using System;

// Token: 0x020008F2 RID: 2290
public class EnergyResource : CappedResource
{
	// Token: 0x060044D0 RID: 17616 RVA: 0x0016677C File Offset: 0x0016497C
	public EnergyResource(float maxValue) : base(eResourceType.Energy, maxValue)
	{
	}

	// Token: 0x060044D1 RID: 17617 RVA: 0x00166788 File Offset: 0x00164988
	public EnergyResource(float maxValue, float currentValue) : base(eResourceType.Energy, maxValue, currentValue)
	{
	}

	// Token: 0x060044D2 RID: 17618 RVA: 0x00166794 File Offset: 0x00164994
	public EnergyResource(Stat maxValue) : base(eResourceType.Energy, maxValue)
	{
	}

	// Token: 0x060044D3 RID: 17619 RVA: 0x001667A0 File Offset: 0x001649A0
	public EnergyResource(Stat maxValue, float currentValue) : base(eResourceType.Energy, maxValue, currentValue)
	{
	}
}
