using System;
using UnityEngine;

// Token: 0x02000226 RID: 550
[CharacterStateHandler(eCharacterState.AttackTarget)]
public class AttackTargetStateHandler : CharacterStateHandler
{
	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x060012A5 RID: 4773 RVA: 0x0008D338 File Offset: 0x0008B538
	// (set) Token: 0x060012A6 RID: 4774 RVA: 0x0008D340 File Offset: 0x0008B540
	public GameObject CurrentTarget { get; set; }

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x060012A7 RID: 4775 RVA: 0x0008D34C File Offset: 0x0008B54C
	private bool IsPlayingAttack
	{
		get
		{
			return base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
			{
				eCharacterAnimationState.Attack,
				eCharacterAnimationState.StrafeAttack
			});
		}
	}

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x060012A8 RID: 4776 RVA: 0x0008D368 File Offset: 0x0008B568
	private bool IsPlayingRandomAttack
	{
		get
		{
			return base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
			{
				eCharacterAnimationState.RandomAttack1,
				eCharacterAnimationState.RandomAttack2
			});
		}
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x0008D388 File Offset: 0x0008B588
	protected override void Reset()
	{
		base.Reset();
		this._shouldFaceTarget = false;
		this._hasStartedFirstAttack = false;
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x0008D3A0 File Offset: 0x0008B5A0
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.AnimController.OnHitEvent += this.OnHitEvent;
		base.Combat.AutoAttackChangedEvent += this.OnAutoAttackChanged;
		GameObject attackTarget = base.Targeting.AttackTarget;
		this.CurrentTarget = attackTarget;
		if (attackTarget != null && attackTarget.FusionGetComponent<BaseStatsComponent>().Team == eTeamId.Interactable)
		{
			return;
		}
		if (!this.IsPlayingAttack || previousState != eCharacterState.AttackTarget)
		{
			base.Combat.ResetAttackSequence();
			this.RefreshComboAttack();
			this._hasStartedFirstAttack = false;
			if (!base.Combat.CanMoveAndAttack)
			{
				this._canInterruptMove = false;
			}
		}
		base.Locomotion.ShouldIgnoreRotation = true;
		base.SetDesiredAnimationState(eCharacterStateCommand.Attack);
		if (this.IsPlayingRandomAttack)
		{
			base.AnimController.SetTrigger(eCharacterAnimationParameter.ResetCombo);
		}
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x0008D480 File Offset: 0x0008B680
	private bool HasValidTarget(GameObject target)
	{
		return target != null && target.FusionGetComponent<BaseStatsComponent>().IsAlive;
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x0008D49C File Offset: 0x0008B69C
	private bool CanCharacterPursueNext(GameObject target)
	{
		return base.Conditions.CanUseCombat && this.HasValidTarget(target) && base.Combat.IsInRangeOfTarget();
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x0008D4D4 File Offset: 0x0008B6D4
	private bool CanPlayerPursueNext(GameObject target)
	{
		return base.Combat.IsMelee && target != null && base.Combat.IsInCombatRange(target, (float)GlobalBalanceData.Instance.meleeRetargetRange);
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x0008D518 File Offset: 0x0008B718
	public override void Update()
	{
		base.Update();
		GameObject attackTarget = base.Targeting.AttackTarget;
		if (!this.CanCharacterPursueNext(attackTarget))
		{
			if (!base.IsPlayer || !this.CanPlayerPursueNext(attackTarget))
			{
				base.AnimController.SetTrigger(eCharacterAnimationParameter.NoTarget);
				base.SetState(eCharacterState.Idle);
				return;
			}
			if (!base.Combat.CanInterrupt())
			{
				return;
			}
		}
		this.CurrentTarget = attackTarget;
		eTeamId team = attackTarget.FusionGetComponent<BaseStatsComponent>().Team;
		if (base.IsPlayer && team == eTeamId.Interactable)
		{
			base.SetState(eCharacterState.ChaseTarget);
			return;
		}
		bool inRange = base.Combat.IsInRangeOfTarget();
		this.UpdateStandingAttack(inRange);
		this.ApplyAttackSpeed();
	}

	// Token: 0x060012AF RID: 4783 RVA: 0x0008D5CC File Offset: 0x0008B7CC
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		base.AnimController.OnHitEvent -= this.OnHitEvent;
		base.Combat.AutoAttackChangedEvent -= this.OnAutoAttackChanged;
		if (newState != eCharacterState.AttackTarget)
		{
			base.Locomotion.ShouldIgnoreRotation = false;
			base.Locomotion.MaxSpeed = base.Stats.MovementSpeed.Value;
			base.Combat.CancelAttack();
			base.AnimController.SetPlaybackSpeed(1f);
		}
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x0008D658 File Offset: 0x0008B858
	public override void OnAnimationEvent(eAnimationEvent animEvent)
	{
		base.OnAnimationEvent(animEvent);
		if (animEvent == eAnimationEvent.InterruptCombo)
		{
			this._shouldFaceTarget = true;
		}
		if (animEvent == eAnimationEvent.InterruptCombo && !base.AnimController.IsEventActive(eAnimationEvent.ResetCombo))
		{
			base.Combat.AllowCombo();
		}
		if (animEvent == eAnimationEvent.ResetCombo)
		{
			base.Combat.ResetAttackSequence();
			this.RefreshComboAttack();
			base.Combat.StartAttack(base.Targeting.AttackTarget);
		}
	}

	// Token: 0x060012B1 RID: 4785 RVA: 0x0008D6D0 File Offset: 0x0008B8D0
	public override void IssueMoveCommand(Vector3 position)
	{
		if (base.Combat.CanMoveAndAttack)
		{
			base.Locomotion.Destination = position;
		}
		else
		{
			base.IssueMoveCommand(position);
		}
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x0008D708 File Offset: 0x0008B908
	private void RefreshComboAttack()
	{
		base.AnimController.SetFloat(eCharacterAnimationParameter.AttackVariety, base.Combat.GetCurrentAttackIndex());
		base.AnimController.SetInteger(eCharacterAnimationParameter.AutoAttackType, base.Combat.AutoAttackType);
		base.AnimController.SetBool(eCharacterAnimationParameter.UseIdleToAim, base.Combat.UseIdleToAimAnimation);
		base.AnimController.SetBool(eCharacterAnimationParameter.UseAimToIdle, base.Combat.UseAimToIdleAnimation);
		this._shouldFaceTarget = true;
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x0008D77C File Offset: 0x0008B97C
	private void UpdateStandingAttack(bool inRange)
	{
		if (!inRange)
		{
			if (base.IsPlayer)
			{
				base.SetState(eCharacterState.ChaseTarget);
			}
			else
			{
				base.SetState(eCharacterState.Idle);
			}
			return;
		}
		GameObject attackTarget = base.Targeting.AttackTarget;
		if (!this._hasStartedFirstAttack && base.Combat.IsInRangeOfTarget() && !base.AnimController.IsInTransition())
		{
			base.Combat.StartAttack(base.Targeting.AttackTarget);
			this._hasStartedFirstAttack = true;
		}
		if (base.Combat.CanInterruptCombo)
		{
			if (!base.Combat.HasAttackHit)
			{
				base.Combat.TryAttack(attackTarget);
			}
			base.Combat.IncrementAttackSequence();
			base.Combat.StartAttack(attackTarget);
			this.RefreshComboAttack();
			this._canInterruptMove = true;
			if (base.CheckMovementInterrupts())
			{
				return;
			}
			this._canInterruptMove = false;
		}
		else if (base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Attack
		}) && base.AnimController.HasAnimationFinished(0) && !base.AnimController.IsInTransition())
		{
			base.Combat.IncrementAttackSequence();
			base.Combat.StartAttack(attackTarget);
			this.RefreshComboAttack();
			base.AnimController.RestartCurrentAnimation(0);
		}
		if (this._shouldFaceTarget && attackTarget != null)
		{
			base.FaceToward(attackTarget.transform.position, false);
		}
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x0008D8FC File Offset: 0x0008BAFC
	private void OnHitEvent()
	{
		if (base.Combat.CanInterruptCombo)
		{
			return;
		}
		if (base.Targeting.AttackTarget == null)
		{
			return;
		}
		if (base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Attack
		}) && base.AnimController.HasAnimationFinished(0) && !base.AnimController.IsInTransition())
		{
			return;
		}
		base.Combat.TryAttack(base.Targeting.AttackTarget);
		if (base.Combat.IsMelee)
		{
			this._shouldFaceTarget = false;
		}
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x0008D99C File Offset: 0x0008BB9C
	private void ApplyAttackSpeed()
	{
		base.AnimController.SetPlaybackSpeed(base.Stats.GetAttackRate());
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x0008D9C0 File Offset: 0x0008BBC0
	private void OnAutoAttackChanged()
	{
		this.RefreshComboAttack();
	}

	// Token: 0x04000E96 RID: 3734
	private const float BLEND_SPEED_STRAFE = 5f;

	// Token: 0x04000E97 RID: 3735
	private const float BLEND_SPEED_IDLE = 5f;

	// Token: 0x04000E98 RID: 3736
	private bool _shouldFaceTarget;

	// Token: 0x04000E99 RID: 3737
	private bool _hasStartedFirstAttack;
}
