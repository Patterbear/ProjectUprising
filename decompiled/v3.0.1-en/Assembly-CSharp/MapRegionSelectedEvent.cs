using System;

// Token: 0x02000428 RID: 1064
public class MapRegionSelectedEvent : GameEvent
{
	// Token: 0x06002200 RID: 8704 RVA: 0x000D11C0 File Offset: 0x000CF3C0
	public MapRegionSelectedEvent(OverworldRegionModel regionModel)
	{
		this.regionModel = regionModel;
	}

	// Token: 0x040019AC RID: 6572
	public OverworldRegionModel regionModel;
}
