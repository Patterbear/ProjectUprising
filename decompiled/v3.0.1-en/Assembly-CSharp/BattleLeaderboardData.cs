using System;
using EB.Sparx;

// Token: 0x0200079C RID: 1948
public struct BattleLeaderboardData
{
	// Token: 0x060038BF RID: 14527 RVA: 0x00140618 File Offset: 0x0013E818
	public BattleLeaderboardData(FusionStarSystem starSystem, FusionLeaderboardEntryData entryData, FusionSectorBattleInstance battle)
	{
		this.starSystem = starSystem;
		this.entryData = entryData;
		this.battle = battle;
	}

	// Token: 0x040041CE RID: 16846
	public FusionStarSystem starSystem;

	// Token: 0x040041CF RID: 16847
	public FusionLeaderboardEntryData entryData;

	// Token: 0x040041D0 RID: 16848
	public FusionSectorBattleInstance battle;
}
