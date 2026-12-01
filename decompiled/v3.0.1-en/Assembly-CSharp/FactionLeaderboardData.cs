using System;
using EB.Sparx;

// Token: 0x0200097C RID: 2428
public struct FactionLeaderboardData
{
	// Token: 0x0600496A RID: 18794 RVA: 0x0017BE30 File Offset: 0x0017A030
	public FactionLeaderboardData(eFaction faction, FusionLeaderboardEntryData entryData, eFactionDataTime time)
	{
		this.faction = faction;
		this.entryData = entryData;
		this.time = time;
	}

	// Token: 0x04004EB9 RID: 20153
	public eFaction faction;

	// Token: 0x04004EBA RID: 20154
	public FusionLeaderboardEntryData entryData;

	// Token: 0x04004EBB RID: 20155
	public eFactionDataTime time;
}
