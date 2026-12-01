using System;
using UnityEngine;

// Token: 0x02000254 RID: 596
[CharacterStateHandler(eCharacterState.Idle)]
public class IdleStateHandler : CharacterStateHandler
{
	// Token: 0x060013AC RID: 5036 RVA: 0x0009292C File Offset: 0x00090B2C
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x00092934 File Offset: 0x00090B34
	public override void Begin(eCharacterState previousState)
	{
		this.playerController = (base.Controller as PlayerController);
		base.Begin(previousState);
		base.SetDesiredAnimationState(eCharacterStateCommand.Idle);
		EnemyController enemyController = base.Controller as EnemyController;
		if (enemyController != null)
		{
			enemyController.PerformTargetSearch();
		}
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x00092980 File Offset: 0x00090B80
	public override void Update()
	{
		base.Update();
		if (base.Targeting != null && base.Targeting.AttackTarget != null)
		{
			if (base.IsPlayer)
			{
				if (base.Combat.IsInRangeOfTarget())
				{
					base.SetState(eCharacterState.AttackTarget);
				}
				else if (this.playerController != null)
				{
					this.playerController.FindNewTarget();
				}
			}
		}
		else if (base.Character.RandomAnimations != null && base.Character.RandomAnimations.Count > 0)
		{
			base.SetState(eCharacterState.SpecialAnimation);
			base.Character.GetStateHandler<SpecialAnimationStateHandler>().SetVariety(base.Character.RandomAnimations[UnityEngine.Random.Range(0, base.Character.RandomAnimations.Count)], false);
		}
	}

	// Token: 0x04001066 RID: 4198
	private PlayerController playerController;
}
