using System;

// Token: 0x02000565 RID: 1381
public struct POILocator
{
	// Token: 0x06002C53 RID: 11347 RVA: 0x001017D8 File Offset: 0x000FF9D8
	public POILocator(int regionId, int dynamicPOIId)
	{
		this.regionId = regionId;
		this.dynamicPOIId = dynamicPOIId;
	}

	// Token: 0x04003552 RID: 13650
	public int regionId;

	// Token: 0x04003553 RID: 13651
	public int dynamicPOIId;
}
