using System;
using EB.Sparx;

// Token: 0x02000569 RID: 1385
[GameState(eGameState.Town)]
public class GameStateTown : GameStateDungeon
{
	// Token: 0x06002CA0 RID: 11424 RVA: 0x00102B68 File Offset: 0x00100D68
	public override void End(GameState newState, Action onComplete)
	{
		base.End(newState, onComplete);
	}

	// Token: 0x06002CA1 RID: 11425 RVA: 0x00102B74 File Offset: 0x00100D74
	protected override void GoToOverworld(bool dungeonCompleted, OverworldRegionModel regionRequired, int spawnAtWaypoint, POILocator? travelTarget, FusionStarSystem mapStarSystem)
	{
		base.GoToOverworld(true, regionRequired, spawnAtWaypoint, travelTarget, mapStarSystem);
	}
}
