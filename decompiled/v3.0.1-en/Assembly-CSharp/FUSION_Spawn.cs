using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006B1 RID: 1713
[ActionCategory("Fusion AI")]
[HutongGames.PlayMaker.Tooltip("Triggers the specified spawner.")]
public class FUSION_Spawn : FsmStateAction
{
	// Token: 0x06003443 RID: 13379 RVA: 0x00127B00 File Offset: 0x00125D00
	public override void OnEnter()
	{
		if (this.Spawner != null)
		{
			SpawnerComponent spawner = this.Spawner;
			spawner.onEnemiesSpawned += this.OnEnemiesSpawned;
			spawner.onSpawnEnemy += this.OnSpawnEnemy;
			spawner.SpawnEnemies();
		}
		base.Finish();
	}

	// Token: 0x06003444 RID: 13380 RVA: 0x00127B58 File Offset: 0x00125D58
	private void OnEnemiesSpawned(SpawnerComponent comp, int enemyCount)
	{
		comp.onEnemiesSpawned -= this.OnEnemiesSpawned;
		comp.onSpawnEnemy -= this.OnSpawnEnemy;
		base.Fsm.Event("FINISHED SPAWNING");
	}

	// Token: 0x06003445 RID: 13381 RVA: 0x00127B9C File Offset: 0x00125D9C
	private void OnSpawnEnemy(SpawnerComponent comp, GameObject enemy)
	{
		this.storeSpawned.Value = enemy;
	}

	// Token: 0x04003C58 RID: 15448
	[RequiredField]
	public SpawnerComponent Spawner;

	// Token: 0x04003C59 RID: 15449
	public FsmGameObject storeSpawned;
}
