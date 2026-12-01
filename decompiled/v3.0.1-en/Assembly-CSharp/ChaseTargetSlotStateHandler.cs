using System;
using UnityEngine;

// Token: 0x0200024A RID: 586
[CharacterStateHandler(eCharacterState.ChaseTargetSlot)]
public class ChaseTargetSlotStateHandler : CharacterStateHandler
{
	// Token: 0x06001372 RID: 4978 RVA: 0x00091284 File Offset: 0x0008F484
	protected override void Reset()
	{
		base.Reset();
		this._targetSlotComponent = null;
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x00091294 File Offset: 0x0008F494
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		this._isInLocomotionAnimationState = false;
		base.SetDesiredAnimationState(eCharacterStateCommand.Idle);
		base.Locomotion.Destination = base.Controller.transform.position;
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x000912D4 File Offset: 0x0008F4D4
	public override void Update()
	{
		base.Update();
		if (base.Targeting.AttackTarget == null)
		{
			base.SetState(eCharacterState.Idle);
			return;
		}
		base.AnimController.SetPlaybackSpeed(1f / base.Controller.SizeScale * (1f + base.Stats.BonusMovementSpeed.Value));
		if (base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Attack
		}) && !base.AnimController.HasAnimationFinished(0))
		{
			return;
		}
		if (this._targetSlotComponent == null || this._targetSlotComponent.gameObject != base.Targeting.AttackTarget)
		{
			this._targetSlotComponent = base.Targeting.AttackTarget.FusionGetComponent<AttackSlotComponent>();
		}
		SlotData slotForController = this._targetSlotComponent.GetSlotForController(base.Controller);
		if (slotForController == null || !base.Conditions.CanMove)
		{
			if (this._isInLocomotionAnimationState)
			{
				this._isInLocomotionAnimationState = false;
				base.Locomotion.Destination = base.Controller.transform.position;
				base.SetDesiredAnimationState(eCharacterStateCommand.Idle);
			}
			return;
		}
		if (!this._isInLocomotionAnimationState)
		{
			this._isInLocomotionAnimationState = true;
			base.SetDesiredAnimationState(eCharacterStateCommand.Locomotion);
		}
		GameObject attackTarget = base.Targeting.AttackTarget;
		float distSqXZ = GameUtils.GetDistSqXZ(base.Locomotion.Destination, slotForController.GetTargetSlotPosition(attackTarget));
		if (base.Conditions.CanMove && (distSqXZ > 1f || base.Locomotion.RemainingDistance == 0f))
		{
			float num = GameUtils.CalculateGroundHeight(slotForController.PositionFromPlayer + attackTarget.transform.position, 1 << GameEngine.Instance.groundLayer, 1f);
			float num2 = Mathf.Abs(num - attackTarget.transform.position.y);
			if (num2 < 2f)
			{
				base.Locomotion.Destination = slotForController.GetTargetSlotPosition(attackTarget);
				float magnitude = base.Locomotion.Velocity.magnitude;
				base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, magnitude);
			}
		}
		this._canInterruptMove = true;
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x0009150C File Offset: 0x0008F70C
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		if (base.Locomotion != null && !base.IsPlayer && newState != eCharacterState.Move)
		{
			base.Locomotion.Stop();
		}
		if (base.AnimController != null)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, 0f);
		}
	}

	// Token: 0x0400104D RID: 4173
	private const float MinDistForRepathSq = 1f;

	// Token: 0x0400104E RID: 4174
	private AttackSlotComponent _targetSlotComponent;

	// Token: 0x0400104F RID: 4175
	private bool _isInLocomotionAnimationState;
}
