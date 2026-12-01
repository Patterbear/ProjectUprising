using System;
using HutongGames.PlayMaker;

// Token: 0x020006CA RID: 1738
[ActionCategory("Fusion Spawner Behaviour")]
public class FUSION_SetTargetSearchEnabled : FUSION_SpawnerBehaviour
{
	// Token: 0x06003487 RID: 13447 RVA: 0x00128D34 File Offset: 0x00126F34
	public override void OnEnter()
	{
		base.OnEnter();
		if (this._spawnerComponent == null)
		{
			base.Finish();
			return;
		}
		this._spawnerComponent.ForEachLocation(delegate(SpawnerLocationComponent location)
		{
			location.ForEachSpawnedEnemyController(delegate(EnemyController enemyController)
			{
				enemyController.SetTargetSearchPaused(!this.enabled.Value);
				return true;
			});
		});
		base.Finish();
	}

	// Token: 0x04003C98 RID: 15512
	public FsmBool enabled;
}
