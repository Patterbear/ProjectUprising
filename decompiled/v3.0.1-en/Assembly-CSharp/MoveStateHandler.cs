using System;
using UnityEngine;

// Token: 0x0200025D RID: 605
[CharacterStateHandler(eCharacterState.Move)]
public class MoveStateHandler : CharacterStateHandler
{
	// Token: 0x060013E6 RID: 5094 RVA: 0x00093A34 File Offset: 0x00091C34
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x00093A3C File Offset: 0x00091C3C
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.SetDesiredAnimationState(eCharacterStateCommand.Locomotion);
		if (null != base.Stats)
		{
			this._baseSpeed = ((GameStateManager.Instance.State != eGameState.Overworld) ? base.Stats.CharacterModel.speed : base.Stats.CharacterModel.overworldSpeed);
		}
		if (base.Character.UseAdvancedLocomotionAnimation)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.RunDistanceRemaining, 50f);
		}
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x00093AC8 File Offset: 0x00091CC8
	public override void Update()
	{
		base.Update();
		if (base.IsPlayer && base.Combat.IsMelee && base.Targeting.AttackTarget != null && base.Targeting.MovementTarget != null && (base.Targeting.MovementTarget.Value - base.Targeting.AttackTarget.transform.position).sqrMagnitude < 4f)
		{
			base.SetState(eCharacterState.ChaseTarget);
			return;
		}
		this._canInterruptMove = true;
		float remainingDistance = base.Locomotion.RemainingDistance;
		if (base.Locomotion.PathPending || remainingDistance > base.Locomotion.ArrivalThreshold)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, base.Locomotion.CurrentSpeed);
		}
		else
		{
			if (!base.IsPlayer)
			{
				EventManager.instance.Raise(new MovementCompleteEvent(base.Controller, new Vector3?(base.Locomotion.Destination)));
			}
			base.Targeting.SetMovementTarget(null, true, false);
			base.SetState(eCharacterState.Idle);
		}
		if (base.IsPlayer && base.Targeting.AttackTarget != null && base.Combat.CanMoveAndAttack)
		{
			base.SetState(eCharacterState.AttackTarget);
		}
		if (base.Character.UseAdvancedLocomotionAnimation && Time.time - base.Character.LastMoveCommandTimestamp > 0.1f)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.RunDistanceRemaining, remainingDistance);
		}
		float num = 1f;
		if (base.Stats != null)
		{
			num += base.Stats.BonusMovementSpeed.Value;
		}
		if (this._baseSpeed != 0f && null != base.Stats)
		{
			base.AnimController.SetPlaybackSpeed((base.Stats.MovementSpeed.Value + base.Stats.MovementSpeed.Value * base.Stats.BonusMovementSpeed.Value) / this._baseSpeed);
		}
		if (UIWindowingSystem.Instance != null && UIWindowingSystem.Instance.IsUIBlockingScreen)
		{
			base.StopMoving();
		}
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x00093D30 File Offset: 0x00091F30
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		base.AnimController.SetPlaybackSpeed(1f);
		if (base.Locomotion != null && !base.IsPlayer && newState != eCharacterState.ChaseTarget && newState != eCharacterState.ChaseTargetSlot)
		{
			base.Locomotion.Stop();
		}
	}

	// Token: 0x0400107C RID: 4220
	private float _baseSpeed;
}
