using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;

// Token: 0x020006D9 RID: 1753
[ActionCategory("Fusion Spawner Behaviour")]
public class FUSION_PlaySpecialIdleAnimation : FsmStateAction
{
	// Token: 0x060034B0 RID: 13488 RVA: 0x00129488 File Offset: 0x00127688
	public override void OnEnter()
	{
		base.OnEnter();
		SpawnerComponent component = base.Owner.GetComponent<SpawnerComponent>();
		component.ForEachLocation(delegate(SpawnerLocationComponent loc)
		{
			loc.ForEachSpawnedEnemyController(delegate(EnemyController enemy)
			{
				if (enemy.CharacterComponent.State == eCharacterState.Idle)
				{
					enemy.CharacterComponent.SetUseRandomIdleAnimations((this.specialAnimations != null && this.specialAnimations.Length != 0) ? new List<eSpecialAnimationVariety>(this.specialAnimations) : null);
				}
				return true;
			});
		});
		base.Finish();
	}

	// Token: 0x04003CBF RID: 15551
	public eSpecialAnimationVariety[] specialAnimations;
}
