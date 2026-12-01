using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006C4 RID: 1732
[ActionCategory("Fusion Spawner Behaviour")]
public class FUSION_NPCSwitchTeam : FUSION_SpawnerBehaviour
{
	// Token: 0x06003477 RID: 13431 RVA: 0x00128A80 File Offset: 0x00126C80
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
				NPCStatsComponent component = enemyController.GetComponent<NPCStatsComponent>();
				DebugSystem.Log("Checking for stats component", LogType.Log);
				if (component == null)
				{
					Debug.LogWarning("Could not find npc stats component on target: " + enemyController);
				}
				else
				{
					FUSION_NPCSwitchTeam.eAllowedTeam eAllowedTeam = this.team;
					if (eAllowedTeam != FUSION_NPCSwitchTeam.eAllowedTeam.Interactable)
					{
						if (eAllowedTeam == FUSION_NPCSwitchTeam.eAllowedTeam.Enemy)
						{
							component.ChangeTeamToEnemy();
						}
					}
					else
					{
						component.ChangeTeamToInteractable();
					}
				}
				return true;
			});
		});
		base.Finish();
	}

	// Token: 0x04003C89 RID: 15497
	public FUSION_NPCSwitchTeam.eAllowedTeam team;

	// Token: 0x020006C5 RID: 1733
	public enum eAllowedTeam
	{
		// Token: 0x04003C8B RID: 15499
		Interactable,
		// Token: 0x04003C8C RID: 15500
		Enemy
	}
}
