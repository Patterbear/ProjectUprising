using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000679 RID: 1657
[ActionCategory("Fusion Spawner Behaviour")]
public class FUSION_ForceAttackTarget : FUSION_SpawnerBehaviour
{
	// Token: 0x060033AC RID: 13228 RVA: 0x00125744 File Offset: 0x00123944
	public override void OnEnter()
	{
		base.OnEnter();
		if (this._spawnerComponent == null)
		{
			base.Finish();
			return;
		}
		if (this.target.Value != null && this.target.Value.GetComponent<PlayerController>() == null)
		{
			DebugSystem.Log("PlayMaker error in FUSION_ForceAttackPlayer for " + base.Owner.name + ": player is not a valid player GameObject", LogType.Log);
			base.Finish();
			return;
		}
		this._spawnerComponent.ForEachLocation(delegate(SpawnerLocationComponent location)
		{
			location.ForEachSpawnedEnemyController(delegate(EnemyController enemyController)
			{
				if (enemyController.Targeting.AttackTarget == null || this.target.Value == null)
				{
					enemyController.SetBestTarget(this.target.Value);
				}
				return true;
			});
		});
		base.Finish();
	}

	// Token: 0x04003BAA RID: 15274
	public FsmGameObject target;
}
