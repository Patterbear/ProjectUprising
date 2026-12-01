using System;
using HutongGames.PlayMaker;

// Token: 0x0200066A RID: 1642
[ActionCategory("Fusion")]
public class FUSION_DiscoverWaypoint : FsmStateAction
{
	// Token: 0x06003387 RID: 13191 RVA: 0x00124F20 File Offset: 0x00123120
	public override void OnEnter()
	{
		base.OnEnter();
		if (CharacterManager.Instance.CurrentCharacter != null && !CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.WaypointIsDiscovered(this.regionID, this.waypointID))
		{
			CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.DiscoverWaypoint(this.regionID, this.waypointID);
			if (GameStateManager.Instance.State == eGameState.Overworld && GameStateManager.Instance.GetGameState<GameStateOverworld>().Region.GetId() == this.regionID)
			{
				CharacterManager.Instance.SaveProperties(CharacterManager.Instance.CurrentCharacter, false);
				Waypoint waypoint = Waypoint.FindWaypoint(this.waypointID);
				if (waypoint != null)
				{
					waypoint.OnDiscover();
				}
			}
		}
		base.Finish();
	}

	// Token: 0x04003B81 RID: 15233
	public int regionID;

	// Token: 0x04003B82 RID: 15234
	public int waypointID = -1;
}
