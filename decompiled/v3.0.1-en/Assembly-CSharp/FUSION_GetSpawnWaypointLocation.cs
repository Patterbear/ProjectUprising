using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000650 RID: 1616
[ActionCategory("Fusion AI")]
public class FUSION_GetSpawnWaypointLocation : FsmStateAction
{
	// Token: 0x0600333D RID: 13117 RVA: 0x00123C4C File Offset: 0x00121E4C
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.spawnedObject);
		if (ownerDefaultTarget != null)
		{
			EnemyController component = ownerDefaultTarget.GetComponent<EnemyController>();
			if (component != null && component.ParentSpawnerLoc != null)
			{
				GameObject gameObject = component.ParentSpawnerLoc.SetIndexToNextWaypoint();
				if (gameObject != null)
				{
					this.waypointLocation.Value = gameObject.transform.position;
					base.Fsm.Event(this.validWaypoint);
					base.Finish();
					return;
				}
			}
		}
		base.Fsm.Event(this.noMoreWaypoints);
		base.Finish();
	}

	// Token: 0x04003B36 RID: 15158
	public FsmOwnerDefault spawnedObject;

	// Token: 0x04003B37 RID: 15159
	public FsmVector3 waypointLocation;

	// Token: 0x04003B38 RID: 15160
	public FsmEvent validWaypoint;

	// Token: 0x04003B39 RID: 15161
	public FsmEvent noMoreWaypoints;
}
